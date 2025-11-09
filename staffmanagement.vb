Imports System.Data.SqlClient
Imports MySql.Data.MySqlClient

Public Class StaffManagement

    ' ====== HELPER FUNCTIONS ======
    Private Function GetDataTable(query As String) As DataTable
        Dim dt As New DataTable
        Try
            OpenConnection()
            cmd = New MySqlCommand(query, conn)
            da = New MySqlDataAdapter(cmd)
            da.Fill(dt)
        Catch ex As Exception
            MessageBox.Show("Error fetching data: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            CloseConnection()
        End Try
        Return dt
    End Function

    Private Sub LoadStaffData()
        Dim query As String = "SELECT UserID, Username, FullName, Status, DateCreated FROM users WHERE Role='Staff'"
        dgvStaff.DataSource = GetDataTable(query)
        dgvStaff.ClearSelection()
        ClearInputs()
    End Sub

    Private Sub ClearInputs()
        txtID.Clear()
        txtUsername.Clear()
        txtFullName.Clear()
        txtPassword.Clear()
    End Sub

    ' ====== VALIDATIONS ======
    Private Function IsValidPassword(password As String) As Boolean
        If password.Length < 6 Then Return False
        If Not password.Any(AddressOf Char.IsDigit) Then Return False
        If Not password.Any(AddressOf Char.IsLetter) Then Return False
        Return True
    End Function

    Private Function IsValidUsername(username As String) As Boolean
        If username.Length < 3 Then Return False
        If username.Any(Function(c) Not Char.IsLetterOrDigit(c) AndAlso c <> "_"c) Then Return False
        Return True
    End Function

    Private Function IsProtectedUser(userID As Integer) As Boolean
        Return userID = 1
    End Function

    ' ====== FORM LOAD ======
    Private Sub StaffManagement_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadStaffData()
    End Sub

    ' ====== ADD STAFF ======
    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If txtUsername.Text = "" Or txtFullName.Text = "" Or txtPassword.Text = "" Then
            MessageBox.Show("Please fill all fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If Not IsValidUsername(txtUsername.Text) Then
            MessageBox.Show("Username must be at least 3 characters and contain only letters, numbers, or _.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If Not IsValidPassword(txtPassword.Text) Then
            MessageBox.Show("Password must be at least 6 characters and contain both letters and numbers.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim confirm As DialogResult = MessageBox.Show("Are you sure you want to add this staff?", "Confirm Add", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If confirm = DialogResult.No Then Return

        Try
            OpenConnection()

            ' Duplicate username check
            cmd = New MySqlCommand("SELECT COUNT(*) FROM users WHERE Username=@username", conn)
            cmd.Parameters.AddWithValue("@username", txtUsername.Text)
            Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())
            If count > 0 Then
                MessageBox.Show("Username already exists! Please choose a different username.", "Duplicate Username", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            ' Insert user as Staff
            cmd = New MySqlCommand(
                "INSERT INTO users (Username, FullName, Role, Password, DateCreated) VALUES (@username, @fullname, 'Staff', @password, NOW())",
                conn)
            cmd.Parameters.AddWithValue("@username", txtUsername.Text)
            cmd.Parameters.AddWithValue("@fullname", txtFullName.Text)
            cmd.Parameters.AddWithValue("@password", txtPassword.Text)
            cmd.ExecuteNonQuery()

            MessageBox.Show("Staff added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadStaffData()
            ClearInputs()

        Catch ex As Exception
            MessageBox.Show("Error adding user: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            CloseConnection()
        End Try
    End Sub

    ' ====== UPDATE STAFF ======
    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        If txtID.Text = "" Then
            MessageBox.Show("Select a staff to update.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim userID As Integer = Convert.ToInt32(txtID.Text)
        If IsProtectedUser(userID) Then
            MessageBox.Show("Owner account cannot be updated.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If txtUsername.Text = "" Or txtFullName.Text = "" Then
            MessageBox.Show("Please fill all fields before updating.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If Not IsValidUsername(txtUsername.Text) Then
            MessageBox.Show("Username must be at least 3 characters and contain only letters, numbers, or _.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If txtPassword.Text <> "" AndAlso Not IsValidPassword(txtPassword.Text) Then
            MessageBox.Show("Password must be at least 6 characters and contain both letters and numbers.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim confirm As DialogResult = MessageBox.Show("Are you sure you want to update this staff?", "Confirm Update", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If confirm = DialogResult.No Then Return

        Try
            OpenConnection()
            cmd = New MySqlCommand(
                "UPDATE users SET Username=@username, FullName=@fullname" & If(txtPassword.Text <> "", ", Password=@password", "") & " WHERE UserID=@id",
                conn)
            cmd.Parameters.AddWithValue("@username", txtUsername.Text)
            cmd.Parameters.AddWithValue("@fullname", txtFullName.Text)
            If txtPassword.Text <> "" Then
                cmd.Parameters.AddWithValue("@password", txtPassword.Text)
            End If
            cmd.Parameters.AddWithValue("@id", userID)
            cmd.ExecuteNonQuery()

            MessageBox.Show("Staff updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadStaffData()
            ClearInputs()
        Catch ex As Exception
            MessageBox.Show("Error updating staff: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            CloseConnection()
        End Try
    End Sub

    ' ====== DELETE STAFF ======
    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If txtID.Text = "" Then
            MessageBox.Show("Select a staff to delete.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim userID As Integer = Convert.ToInt32(txtID.Text)
        If userID = LoggedInUserID Then
            MessageBox.Show("You cannot delete your own account while logged in.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            OpenConnection()
            cmd = New MySqlCommand("SELECT Status FROM users WHERE UserID=@id", conn)
            cmd.Parameters.AddWithValue("@id", userID)
            Dim status As String = Convert.ToString(cmd.ExecuteScalar())

            If status = "Active" Then
                MessageBox.Show("Cannot delete this user because they are currently logged in.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim confirm As DialogResult = MessageBox.Show("Are you sure you want to delete this staff?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            If confirm = DialogResult.No Then Return

            cmd = New MySqlCommand("DELETE FROM users WHERE UserID=@id", conn)
            cmd.Parameters.AddWithValue("@id", userID)
            cmd.ExecuteNonQuery()

            MessageBox.Show("Staff deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadStaffData()
            ClearInputs()
        Catch ex As Exception
            MessageBox.Show("Error deleting staff: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            CloseConnection()
        End Try
    End Sub

    ' ====== CLEAR INPUTS ======
    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        ClearInputs()
    End Sub

    ' ====== DATAGRIDVIEW CLICK ======
    Private Sub dgvStaff_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvStaff.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvStaff.Rows(e.RowIndex)
            txtID.Text = row.Cells("UserID").Value.ToString()
            txtUsername.Text = row.Cells("Username").Value.ToString()
            txtFullName.Text = row.Cells("FullName").Value.ToString()
            txtPassword.Clear()
        End If
    End Sub

    Private Sub dgvStaff_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvStaff.CellContentClick

    End Sub

    Private Sub pnlInputs_Paint(sender As Object, e As PaintEventArgs) Handles pnlInputs.Paint

    End Sub
End Class
