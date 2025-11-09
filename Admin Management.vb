Imports MySql.Data.MySqlClient
Imports System.Text.RegularExpressions

Public Class Admin_Management
    ' === Data Table & Selected User ===
    Private dtAdmins As New DataTable
    Private selectedAdminID As Integer = -1

    ' === Form Load ===
    Private Sub Admin_Management_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' === ACCESS CONTROL ===
        If LoggedInUserRole <> "Owner" Then
            MessageBox.Show("Access denied! Only Owner can manage admins.", "Unauthorized", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Me.Close()
            Return
        End If

        cmbRole.SelectedIndex = 0
        LoadAdmins()
    End Sub

    ' === Load Admins & Staff Only (No Owners) ===
    Private Sub LoadAdmins()
        Try
            dtAdmins.Clear()
            Dbconnection.OpenConnection()
            Dim cmd As New MySqlCommand("SELECT UserID, Username, FullName, Role FROM Users WHERE Role <> 'Owner'", conn)
            Dim da As New MySqlDataAdapter(cmd)
            da.Fill(dtAdmins)
            dgvAdmins.DataSource = dtAdmins
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            Dbconnection.CloseConnection()
        End Try
        ClearFields()
    End Sub

    ' === Clear Inputs ===
    Private Sub ClearFields()
        txtID.Text = ""
        txtUsername.Text = ""
        txtFullName.Text = ""
        txtPassword.Text = ""
        cmbRole.SelectedIndex = 0
        selectedAdminID = -1
    End Sub

    ' === Validation Function ===
    Private Function ValidateInputs(isAdding As Boolean) As Boolean
        If txtUsername.Text.Trim = "" Or txtFullName.Text.Trim = "" Or cmbRole.SelectedItem Is Nothing Then
            MessageBox.Show("Please fill all required fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If

        ' Password validation on add or update if password entered
        If isAdding Or txtPassword.Text.Trim <> "" Then
            If txtPassword.Text.Length < 6 Then
                MessageBox.Show("Password must be at least 6 characters.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return False
            End If
            If Not Regex.IsMatch(txtPassword.Text, "[A-Za-z]") Or Not Regex.IsMatch(txtPassword.Text, "\d") Then
                MessageBox.Show("Password must contain at least one letter and one number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return False
            End If
        End If

        ' Role check: only Admin or Staff allowed
        If cmbRole.SelectedItem.ToString() = "Owner" Then
            MessageBox.Show("You cannot assign the Owner role here.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If

        ' Unique username check
        Dbconnection.OpenConnection()
        Dim cmd As New MySqlCommand("SELECT COUNT(*) FROM Users WHERE Username=@username AND UserID<>@id", conn)
        cmd.Parameters.AddWithValue("@username", txtUsername.Text.Trim)
        cmd.Parameters.AddWithValue("@id", If(selectedAdminID = -1, 0, selectedAdminID))
        Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())
        Dbconnection.CloseConnection()
        If count > 0 Then
            MessageBox.Show("Username already exists.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If

        Return True
    End Function

    ' === Add Admin/Staff ===
    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If Not ValidateInputs(True) Then Exit Sub

        Try
            Dbconnection.OpenConnection()
            Dim cmd As New MySqlCommand("INSERT INTO Users (Username, FullName, Password, Role) VALUES (@username,@fullname,@password,@role)", conn)
            cmd.Parameters.AddWithValue("@username", txtUsername.Text.Trim)
            cmd.Parameters.AddWithValue("@fullname", txtFullName.Text.Trim)
            cmd.Parameters.AddWithValue("@password", txtPassword.Text.Trim)
            cmd.Parameters.AddWithValue("@role", cmbRole.SelectedItem.ToString())
            cmd.ExecuteNonQuery()
            MessageBox.Show("User added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadAdmins()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            Dbconnection.CloseConnection()
        End Try
    End Sub

    ' === Update Admin/Staff ===
    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        If selectedAdminID = -1 Then
            MessageBox.Show("Please select a user to update.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        If Not ValidateInputs(False) Then Exit Sub

        Try
            Dbconnection.OpenConnection()
            Dim cmd As New MySqlCommand("UPDATE Users SET Username=@username, FullName=@fullname, Role=@role" &
                                        If(txtPassword.Text.Trim <> "", ", Password=@password", "") & " WHERE UserID=@id", conn)
            cmd.Parameters.AddWithValue("@username", txtUsername.Text.Trim)
            cmd.Parameters.AddWithValue("@fullname", txtFullName.Text.Trim)
            cmd.Parameters.AddWithValue("@role", cmbRole.SelectedItem.ToString())
            If txtPassword.Text.Trim <> "" Then cmd.Parameters.AddWithValue("@password", txtPassword.Text.Trim)
            cmd.Parameters.AddWithValue("@id", selectedAdminID)
            cmd.ExecuteNonQuery()
            MessageBox.Show("User updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadAdmins()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            Dbconnection.CloseConnection()
        End Try
    End Sub

    ' === Delete Admin/Staff ===
    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If selectedAdminID = -1 Then
            MessageBox.Show("Please select a user to delete.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' Prevent deleting Owner
        If dgvAdmins.CurrentRow.Cells("Role").Value.ToString() = "Owner" Then
            MessageBox.Show("You cannot delete an Owner.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' Confirm deletion
        If MessageBox.Show("Are you sure you want to delete this user?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Try
                Dbconnection.OpenConnection()
                Dim cmd As New MySqlCommand("DELETE FROM Users WHERE UserID=@id", conn)
                cmd.Parameters.AddWithValue("@id", selectedAdminID)
                cmd.ExecuteNonQuery()
                MessageBox.Show("User deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                LoadAdmins()
            Catch ex As Exception
                MessageBox.Show(ex.Message)
            Finally
                Dbconnection.CloseConnection()
            End Try
        End If
    End Sub

    ' === Clear Fields Button ===
    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        ClearFields()
    End Sub

    ' === DataGridView Row Click ===
    Private Sub dgvAdmins_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvAdmins.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvAdmins.Rows(e.RowIndex)
            selectedAdminID = Convert.ToInt32(row.Cells("UserID").Value)
            txtID.Text = selectedAdminID.ToString()
            txtUsername.Text = row.Cells("Username").Value.ToString()
            txtFullName.Text = row.Cells("FullName").Value.ToString()
            cmbRole.SelectedItem = row.Cells("Role").Value.ToString()
            txtPassword.Text = ""
        End If
    End Sub

    Private Sub cmbRole_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbRole.SelectedIndexChanged

    End Sub
End Class
