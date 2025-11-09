Imports MySql.Data.MySqlClient

Public Class Pcmanagement

    ' Form Load
    Private Sub Pcmanagement_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cmbPCStatus.SelectedIndex = 0
        LoadComputers()
        txtPCID.Enabled = False ' ID is auto-increment
    End Sub

    ' Load computers into DataGridView
    Private Sub LoadComputers()
        Try
            OpenConnection()
            Dim query As String = "SELECT * FROM computers"
            da = New MySqlDataAdapter(query, conn)
            dt = New DataTable()
            da.Fill(dt)
            dgvPC.DataSource = dt
        Catch ex As Exception
            MessageBox.Show("Error loading computers: " & ex.Message)
        Finally
            CloseConnection()
        End Try
    End Sub

    ' Clear input fields
    Private Sub ClearFields()
        txtPCID.Clear()
        txtPCName.Clear()
        cmbPCStatus.SelectedIndex = 0
    End Sub

    ' Add button
    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        ' Validate input
        If txtPCName.Text.Trim() = "" Or cmbPCStatus.SelectedIndex = -1 Then
            MessageBox.Show("Please fill in all fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Confirm add
        Dim confirm As DialogResult = MessageBox.Show("Are you sure you want to add this computer?", "Confirm Add", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If confirm = DialogResult.No Then Return

        Try
            OpenConnection()

            ' Check for duplicate name
            Dim checkQuery As String = "SELECT COUNT(*) FROM computers WHERE ComputerName=@name"
            cmd = New MySqlCommand(checkQuery, conn)
            cmd.Parameters.AddWithValue("@name", txtPCName.Text)
            Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())
            If count > 0 Then
                MessageBox.Show("A computer with this name already exists.", "Duplicate Name", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            ' Insert new record
            Dim query As String = "INSERT INTO computers (ComputerName, Status) VALUES (@name, @status)"
            cmd = New MySqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@name", txtPCName.Text)
            cmd.Parameters.AddWithValue("@status", cmbPCStatus.SelectedItem.ToString())
            cmd.ExecuteNonQuery()

            MessageBox.Show("Computer added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Catch ex As Exception
            MessageBox.Show("Error adding computer: " & ex.Message)
        Finally
            CloseConnection()
            LoadComputers()
            ClearFields()
        End Try
    End Sub

    ' Update button
    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        ' Validate
        If txtPCID.Text = "" Then
            MessageBox.Show("Select a computer to update.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        If txtPCName.Text.Trim() = "" Or cmbPCStatus.SelectedIndex = -1 Then
            MessageBox.Show("Please fill in all fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Confirm update
        Dim confirm As DialogResult = MessageBox.Show("Are you sure you want to update this computer?", "Confirm Update", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If confirm = DialogResult.No Then Return

        Try
            OpenConnection()

            ' Check for duplicate name (exclude current ID)
            Dim checkQuery As String = "SELECT COUNT(*) FROM computers WHERE ComputerName=@name AND ComputerID<>@id"
            cmd = New MySqlCommand(checkQuery, conn)
            cmd.Parameters.AddWithValue("@name", txtPCName.Text)
            cmd.Parameters.AddWithValue("@id", txtPCID.Text)
            Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())
            If count > 0 Then
                MessageBox.Show("A computer with this name already exists.", "Duplicate Name", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            ' Update record
            Dim query As String = "UPDATE computers SET ComputerName=@name, Status=@status WHERE ComputerID=@id"
            cmd = New MySqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@id", txtPCID.Text)
            cmd.Parameters.AddWithValue("@name", txtPCName.Text)
            cmd.Parameters.AddWithValue("@status", cmbPCStatus.SelectedItem.ToString())
            cmd.ExecuteNonQuery()

            MessageBox.Show("Computer updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Catch ex As Exception
            MessageBox.Show("Error updating computer: " & ex.Message)
        Finally
            CloseConnection()
            LoadComputers()
            ClearFields()
        End Try
    End Sub

    ' Delete button
    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        ' Validate selection
        If txtPCID.Text = "" Then
            MessageBox.Show("Select a computer to delete.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Check if computer is in use or linked
        Try
            OpenConnection()

            ' Check if computer is in use in sales
            Dim salesCheck As String = "SELECT COUNT(*) FROM sales WHERE ComputerID=@id AND PaymentStatus='Unpaid'"
            cmd = New MySqlCommand(salesCheck, conn)
            cmd.Parameters.AddWithValue("@id", txtPCID.Text)
            Dim inSales As Integer = Convert.ToInt32(cmd.ExecuteScalar())
            If inSales > 0 Then
                MessageBox.Show("Cannot delete: This computer has active sales.", "Delete Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            ' Check if computer is linked in replacements
            Dim replaceCheck As String = "SELECT COUNT(*) FROM replacements WHERE ComputerID=@id AND Status<>'Completed'"
            cmd = New MySqlCommand(replaceCheck, conn)
            cmd.Parameters.AddWithValue("@id", txtPCID.Text)
            Dim inReplacement As Integer = Convert.ToInt32(cmd.ExecuteScalar())
            If inReplacement > 0 Then
                MessageBox.Show("Cannot delete: This computer is linked to replacement requests.", "Delete Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            ' Confirm delete
            Dim confirm As DialogResult = MessageBox.Show("Are you sure you want to delete this computer?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            If confirm = DialogResult.No Then Return

            ' Delete record
            Dim query As String = "DELETE FROM computers WHERE ComputerID=@id"
            cmd = New MySqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@id", txtPCID.Text)
            cmd.ExecuteNonQuery()

            MessageBox.Show("Computer deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Catch ex As Exception
            MessageBox.Show("Error deleting computer: " & ex.Message)
        Finally
            CloseConnection()
            LoadComputers()
            ClearFields()
        End Try
    End Sub

    ' DataGridView row click to load data
    Private Sub dgvPC_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvPC.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvPC.Rows(e.RowIndex)
            txtPCID.Text = row.Cells("ComputerID").Value.ToString()
            txtPCName.Text = row.Cells("ComputerName").Value.ToString()
            cmbPCStatus.SelectedItem = row.Cells("Status").Value.ToString()
        End If
    End Sub

    Private Sub pnlInputs_Paint(sender As Object, e As PaintEventArgs) Handles pnlInputs.Paint

    End Sub
End Class
