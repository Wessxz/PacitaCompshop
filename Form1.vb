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

            Dim query As String = "SELECT * FROM users WHERE Username=@user AND Password=@pass"
            cmd = New MySqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@user", txtUsername.Text.Trim)
            cmd.Parameters.AddWithValue("@pass", txtPassword.Text.Trim)
            dr = cmd.ExecuteReader()

            If dr.Read() Then
                Dim userID As Integer = dr("UserID")
                Dim fullName As String = dr("FullName").ToString()
                Dim role As String = dr("Role").ToString().Trim() ' ✅ make sure we read role correctly
                Dim status As String = dr("Status").ToString()
                dr.Close()

                ' === Prevent duplicate login ===
                If status = "Active" Then
                    MessageBox.Show("This account is already logged in from another device.", "Active Session", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    CloseConnection()
                    Return
                End If

                ' === Update status to Active ===
                cmd = New MySqlCommand("UPDATE users SET `Status`='Active' WHERE UserID=@id", conn)
                cmd.Parameters.AddWithValue("@id", userID)
                cmd.ExecuteNonQuery()

                ' === If Staff, create a staff session only ===
                If role.ToLower() = "staff" Then
                    cmd = New MySqlCommand("
                    INSERT INTO staff_sessions (UserID, ComputerID, LoginTime)
                    VALUES (@userID, @computerID, NOW())", conn)
                    cmd.Parameters.AddWithValue("@userID", userID)
                    cmd.Parameters.AddWithValue("@computerID", DBNull.Value)
                    cmd.ExecuteNonQuery()
                End If

                ' === Log activity ===
                LogActivity(userID, fullName, role, "Login", "User logged in")

                ' === Save to globals ===
                LoggedInUserID = userID
                LoggedInUserRole = role
                LoggedInFullName = fullName

                ' === Open form by role ===
                MessageBox.Show($"Welcome, {fullName} ({role})!", "Login Successful", MessageBoxButtons.OK, MessageBoxIcon.Information)

                Select Case role.ToLower()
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
                    Case Else
                        MessageBox.Show("Unrecognized role. Please check your database entry.", "Role Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        CloseConnection()
                        Return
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
