Imports MySql.Data.MySqlClient

Public Class Form1

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        OpenConnection()
    End Sub

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        If txtUsername.Text = "" Or txtPassword.Text = "" Then
            MessageBox.Show("Please enter username and password.", "Login", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            OpenConnection()

            ' Authenticate user
            Dim query As String = "SELECT * FROM users WHERE Username=@user AND Password=@pass"
            cmd = New MySqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@user", txtUsername.Text)
            cmd.Parameters.AddWithValue("@pass", txtPassword.Text)
            dr = cmd.ExecuteReader()

            If dr.Read() Then
                ' ✅ Store global login info
                LoggedInUserID = dr("UserID")
                LoggedInUserRole = dr("Role").ToString()
                LoggedInFullName = dr("FullName").ToString()

                dr.Close() ' Close reader before next command

                ' ✅ Set Status = Active
                cmd = New MySqlCommand("UPDATE users SET `Status`='Active' WHERE UserID=@id", conn)
                cmd.Parameters.AddWithValue("@id", LoggedInUserID)
                cmd.ExecuteNonQuery()

                ' ✅ Create staff session if role is staff
                If LoggedInUserRole.ToLower() = "staff" Then
                    cmd = New MySqlCommand("
                        INSERT INTO staff_sessions (UserID, ComputerID, LoginTime)
                        VALUES (@userID, @computerID, NOW())", conn)
                    cmd.Parameters.AddWithValue("@userID", LoggedInUserID)
                    cmd.Parameters.AddWithValue("@computerID", DBNull.Value) ' or CurrentComputerID if tracking PC
                    cmd.ExecuteNonQuery()
                End If

                ' ✅ Log login activity
                LogActivity(LoggedInUserID, LoggedInFullName, LoggedInUserRole, "Login", "User logged in")

                MessageBox.Show("Welcome, " & LoggedInFullName & " (" & LoggedInUserRole & ")!", "Login Successful", MessageBoxButtons.OK, MessageBoxIcon.Information)

                ' ✅ Redirect based on role
                Select Case LoggedInUserRole.ToLower()
                    Case "owner"
                        Dim ownerForm As New ownerfrm()
                        ownerForm.Show()
                    Case "admin"
                        Dim adminForm As New AdminFrm()
                        adminForm.Show()
                    Case "staff"
                        Dim staffForm As New StaffFrm()
                        staffForm.Show()
                        AddHandler staffForm.FormClosing, AddressOf StaffForm_Closing
                End Select

                Me.Hide()
            Else
                dr.Close()
                MessageBox.Show("Invalid username or password!", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message, "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            CloseConnection()
        End Try
    End Sub

    ' ====== Logout function ======
    Private Sub Logout()
        Try
            OpenConnection()

            ' ✅ Update staff session logout
            Dim updateSession As String = "UPDATE staff_sessions SET LogoutTime=NOW() WHERE UserID=@uid AND LogoutTime IS NULL"
            cmd = New MySqlCommand(updateSession, conn)
            cmd.Parameters.AddWithValue("@uid", LoggedInUserID)
            cmd.ExecuteNonQuery()

            ' ✅ Mark user as inactive
            cmd = New MySqlCommand("UPDATE users SET `Status`='Inactive' WHERE UserID=@id", conn)
            cmd.Parameters.AddWithValue("@id", LoggedInUserID)
            cmd.ExecuteNonQuery()

            ' ✅ Log logout activity
            LogActivity(LoggedInUserID, LoggedInFullName, LoggedInUserRole, "Logout", "User logged out")

        Catch ex As Exception
            MessageBox.Show("Error logging out: " & ex.Message, "Logout Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            CloseConnection()
        End Try
    End Sub

    ' ====== Staff form closing event ======
    Private Sub StaffForm_Closing(sender As Object, e As FormClosingEventArgs)
        Logout()
    End Sub

    ' ====== Activity logging ======
    Public Sub LogActivity(userID As Integer, fullName As String, role As String, actionType As String, description As String)
        Try
            OpenConnection()
            Dim query As String = "
                INSERT INTO system_logs (UserID, FullName, Role, Message, LogDate)
                VALUES (@uid, @fname, @role, @msg, NOW())"
            cmd = New MySqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@uid", userID)
            cmd.Parameters.AddWithValue("@fname", fullName)
            cmd.Parameters.AddWithValue("@role", role)
            cmd.Parameters.AddWithValue("@msg", $"{actionType}: {description}")
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            MessageBox.Show("Error logging activity: " & ex.Message, "Logging Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            CloseConnection()
        End Try
    End Sub

End Class
