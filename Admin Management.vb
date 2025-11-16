Imports MySql.Data.MySqlClient
Imports System.Text.RegularExpressions

Public Class Admin_Management
    ' === Data Table & Selected User ===
    Private dtAdmins As New DataTable
    Private selectedAdminID As Integer = -1

    ' === FORM LOAD ===
    Private Sub Admin_Management_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' === ACCESS CONTROL ===
        If String.IsNullOrEmpty(LoggedInUserRole) OrElse LoggedInUserRole.Trim().ToLower() <> "owner" Then
            MessageBox.Show("Access denied! Only Owner can manage admins.", "Unauthorized", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Me.Close()
            Return
        End If

        cmbRole.Items.Clear()
        cmbRole.Items.AddRange(New String() {"Admin", "Staff"})
        cmbRole.SelectedIndex = 0

        LoadAdmins()
    End Sub

    ' === LOAD ADMINS & STAFF ONLY ===
    Private Sub LoadAdmins()
        Try
            dtAdmins.Clear()
            OpenConnection()
            Dim cmd As New MySqlCommand("SELECT UserID, Username, FullName, Role, DateCreated FROM users WHERE Role IN ('Admin','Staff')", conn)
            Dim da As New MySqlDataAdapter(cmd)
            da.Fill(dtAdmins)
            dgvAdmins.DataSource = dtAdmins
        Catch ex As Exception
            MessageBox.Show("Error loading users: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            CloseConnection()
        End Try
        ClearFields()
    End Sub

    ' === CLEAR INPUTS ===
    Private Sub ClearFields()
        txtID.Clear()
        txtUsername.Clear()
        txtFullName.Clear()
        txtPassword.Clear()
        cmbRole.SelectedIndex = 0
        selectedAdminID = -1
    End Sub

    ' === VALIDATION FUNCTION ===
    Private Function ValidateInputs(isAdding As Boolean) As Boolean
        ' Empty field check
        If txtUsername.Text.Trim = "" Or txtFullName.Text.Trim = "" Or cmbRole.SelectedItem Is Nothing Then
            MessageBox.Show("Please fill all required fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If

        ' Username validation
        If txtUsername.Text.Length < 3 OrElse Not Regex.IsMatch(txtUsername.Text, "^[A-Za-z0-9_]+$") Then
            MessageBox.Show("Username must be at least 3 characters and contain only letters, numbers, or underscore.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If

        ' Password validation on Add or when updating password
        If isAdding OrElse txtPassword.Text.Trim <> "" Then
            If txtPassword.Text.Length < 6 Then
                MessageBox.Show("Password must be at least 6 characters long.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return False
            End If
            If Not Regex.IsMatch(txtPassword.Text, "[A-Za-z]") OrElse Not Regex.IsMatch(txtPassword.Text, "\d") Then
                MessageBox.Show("Password must contain at least one letter and one number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return False
            End If
        End If

        ' Role restriction
        If cmbRole.SelectedItem.ToString().Trim().ToLower() = "owner" Then
            MessageBox.Show("You cannot assign the Owner role here.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If

        ' Unique username check
        Try
            OpenConnection()
            Dim cmd As New MySqlCommand("SELECT COUNT(*) FROM users WHERE Username=@username AND UserID<>@id", conn)
            cmd.Parameters.AddWithValue("@username", txtUsername.Text.Trim)
            cmd.Parameters.AddWithValue("@id", If(selectedAdminID = -1, 0, selectedAdminID))
            Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())
            If count > 0 Then
                MessageBox.Show("Username already exists!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return False
            End If
        Catch ex As Exception
            MessageBox.Show("Error checking username: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        Finally
            CloseConnection()
        End Try

        Return True
    End Function

    ' === ADD ADMIN/STAFF ===
    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If Not ValidateInputs(True) Then Exit Sub

        Try
            OpenConnection()
            Dim cmd As New MySqlCommand("INSERT INTO users (Username, FullName, Password, Role, Status, DateCreated) VALUES (@u,@f,@p,@r,'Inactive',NOW())", conn)
            cmd.Parameters.AddWithValue("@u", txtUsername.Text.Trim)
            cmd.Parameters.AddWithValue("@f", txtFullName.Text.Trim)
            cmd.Parameters.AddWithValue("@p", txtPassword.Text.Trim)
            cmd.Parameters.AddWithValue("@r", cmbRole.SelectedItem.ToString())
            cmd.ExecuteNonQuery()

            MessageBox.Show("User added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadAdmins()
        Catch ex As Exception
            MessageBox.Show("Error adding user: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            CloseConnection()
        End Try
    End Sub

    ' === UPDATE ADMIN/STAFF ===
    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        If selectedAdminID = -1 Then
            MessageBox.Show("Please select a user to update.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If Not ValidateInputs(False) Then Exit Sub

        Try
            OpenConnection()
            Dim sql As String = "UPDATE users SET Username=@u, FullName=@f, Role=@r"
            If txtPassword.Text.Trim <> "" Then sql &= ", Password=@p"
            sql &= " WHERE UserID=@id"

            Dim cmd As New MySqlCommand(sql, conn)
            cmd.Parameters.AddWithValue("@u", txtUsername.Text.Trim)
            cmd.Parameters.AddWithValue("@f", txtFullName.Text.Trim)
            cmd.Parameters.AddWithValue("@r", cmbRole.SelectedItem.ToString())
            If txtPassword.Text.Trim <> "" Then cmd.Parameters.AddWithValue("@p", txtPassword.Text.Trim)
            cmd.Parameters.AddWithValue("@id", selectedAdminID)
            cmd.ExecuteNonQuery()

            MessageBox.Show("User updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadAdmins()
        Catch ex As Exception
            MessageBox.Show("Error updating user: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            CloseConnection()
        End Try
    End Sub

    ' === DELETE ADMIN/STAFF ===
    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If selectedAdminID = -1 Then
            MessageBox.Show("Please select a user to delete.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' Prevent deleting Owner or self
        If dgvAdmins.CurrentRow IsNot Nothing AndAlso dgvAdmins.CurrentRow.Cells("Role").Value.ToString().Trim().ToLower() = "owner" Then
            MessageBox.Show("You cannot delete an Owner account.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        If selectedAdminID = LoggedInUserID Then
            MessageBox.Show("You cannot delete your own account while logged in.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Try
            OpenConnection()

            ' ✅ Check if user is currently active
            Dim checkStatus As New MySqlCommand("SELECT Status FROM users WHERE UserID=@id", conn)
            checkStatus.Parameters.AddWithValue("@id", selectedAdminID)
            Dim status As String = Convert.ToString(checkStatus.ExecuteScalar())

            ' ✅ Check if user is currently logged in (active session)
            If status = "Active" Then
                MessageBox.Show("Cannot delete this user while they are logged in (Active).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            ' ✅ Extra validation: Prevent Owner from deleting an Admin account currently open by another Owner/Admin session
            Dim checkOpenForm As Form = Application.OpenForms.Cast(Of Form)().FirstOrDefault(Function(f) f.Name.ToLower().Contains("adminfrm"))
            If checkOpenForm IsNot Nothing Then
                Dim currentAdminForm As AdminFrm = TryCast(checkOpenForm, AdminFrm)
                If currentAdminForm IsNot Nothing AndAlso currentAdminForm.Visible Then
                    MessageBox.Show("Cannot delete this account while the admin form is currently open.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If
            End If

            ' Confirm delete
            If MessageBox.Show("Are you sure you want to delete this user?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                Dim cmd As New MySqlCommand("DELETE FROM users WHERE UserID=@id", conn)
                cmd.Parameters.AddWithValue("@id", selectedAdminID)
                cmd.ExecuteNonQuery()

                MessageBox.Show("User deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                LoadAdmins()
            End If

        Catch ex As Exception
            MessageBox.Show("Error deleting user: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            CloseConnection()
        End Try
    End Sub


    ' === CLEAR BUTTON ===
    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        ClearFields()
    End Sub

    ' === DATAGRID CLICK ===
    Private Sub dgvAdmins_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvAdmins.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvAdmins.Rows(e.RowIndex)
            selectedAdminID = Convert.ToInt32(row.Cells("UserID").Value)
            txtID.Text = selectedAdminID.ToString()
            txtUsername.Text = row.Cells("Username").Value.ToString()
            txtFullName.Text = row.Cells("FullName").Value.ToString()
            cmbRole.SelectedItem = row.Cells("Role").Value.ToString()
            txtPassword.Clear()
        End If
    End Sub

    ' === OPTIONAL PANEL PAINT ===
    Private Sub pnlInputs_Paint(sender As Object, e As PaintEventArgs) Handles pnlInputs.Paint
    End Sub

    Private Sub dgvAdmins_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvAdmins.CellContentClick

    End Sub
End Class
