Imports MySql.Data.MySqlClient

Module Dbconnection
    Public conn As New MySqlConnection("server=localhost;user id=root;password=;database=pacitacmpdb#;")
    Public cmd As MySqlCommand
    Public dr As MySqlDataReader
    Public da As MySqlDataAdapter
    Public LoggedInUserID As Integer
    Public LoggedInUserRole As String
    Public LoggedInFullName As String
    Public loginusername As String
    Public dt As DataTable

    ' ✅ Function to open the connection safely
    Public Sub OpenConnection()
        If conn.State = ConnectionState.Closed Then
            conn.Open()
        End If
    End Sub

    ' ✅ Function to close the connection
    Public Sub CloseConnection()
        If conn.State = ConnectionState.Open Then
            conn.Close()
        End If
    End Sub

    ' =========================
    ' ✅ Central Logging Function
    ' =========================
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
            ' Optional: show a message or silently ignore
            MessageBox.Show("Error logging activity: " & ex.Message, "Logging Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            CloseConnection()
        End Try
    End Sub
End Module
