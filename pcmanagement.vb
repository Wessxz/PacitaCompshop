Imports MySql.Data.MySqlClient

Public Class Pcmanagement

    ' === FORM LOAD ===
    Private Sub Pcmanagement_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cmbPCStatus.SelectedIndex = 0
        LoadComputers()
        txtPCID.Enabled = False ' ID is auto-increment
    End Sub

    ' === LOAD COMPUTERS INTO DATAGRIDVIEW ===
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

    ' === CLEAR INPUT FIELDS ===
    Private Sub ClearFields()
        txtPCID.Clear()
        txtPCName.Clear()
        cmbPCStatus.SelectedIndex = 0
    End Sub

    ' === ADD BUTTON ===
    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If txtPCName.Text.Trim() = "" Or cmbPCStatus.SelectedIndex = -1 Then
            MessageBox.Show("Please fill in all fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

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

            ' Prevent setting to Maintenance if currently active in sales
            If cmbPCStatus.SelectedItem.ToString() = "Maintenance" Then
                Dim sessionCheck As String = "SELECT COUNT(*) FROM sales WHERE ComputerID=(SELECT ComputerID FROM computers WHERE ComputerName=@name) AND EndTime IS NULL"
                cmd = New MySqlCommand(sessionCheck, conn)
                cmd.Parameters.AddWithValue("@name", txtPCName.Text)
                Dim activeSessions As Integer = Convert.ToInt32(cmd.ExecuteScalar())
                If activeSessions > 0 Then
                    MessageBox.Show("This computer is currently in session and cannot be set to Maintenance.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return
                End If
            End If

            ' Insert computer
            Dim insertQuery As String = "INSERT INTO computers (ComputerName, Status) VALUES (@name, @status)"
            cmd = New MySqlCommand(insertQuery, conn)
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

    ' === UPDATE BUTTON ===
    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        If txtPCID.Text = "" Then
            MessageBox.Show("Select a computer to update.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If txtPCName.Text.Trim() = "" Or cmbPCStatus.SelectedIndex = -1 Then
            MessageBox.Show("Please fill in all fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim confirm As DialogResult = MessageBox.Show("Are you sure you want to update this computer?", "Confirm Update", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If confirm = DialogResult.No Then Return

        Try
            OpenConnection()

            ' Check for duplicate name excluding current ID
            Dim checkQuery As String = "SELECT COUNT(*) FROM computers WHERE ComputerName=@name AND ComputerID<>@id"
            cmd = New MySqlCommand(checkQuery, conn)
            cmd.Parameters.AddWithValue("@name", txtPCName.Text)
            cmd.Parameters.AddWithValue("@id", txtPCID.Text)
            Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())
            If count > 0 Then
                MessageBox.Show("A computer with this name already exists.", "Duplicate Name", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            ' Prevent setting to Maintenance if currently active in sales
            If cmbPCStatus.SelectedItem.ToString() = "Maintenance" Then
                Dim sessionCheck As String = "SELECT COUNT(*) FROM sales WHERE ComputerID=@id AND EndTime IS NULL"
                cmd = New MySqlCommand(sessionCheck, conn)
                cmd.Parameters.AddWithValue("@id", txtPCID.Text)
                Dim activeSessions As Integer = Convert.ToInt32(cmd.ExecuteScalar())
                If activeSessions > 0 Then
                    MessageBox.Show("This computer is currently in session and cannot be set to Maintenance.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return
                End If
            End If

            ' Prevent setting to Available if currently Shutting Down
            If cmbPCStatus.SelectedItem.ToString() = "Available" Then
                Dim statusQuery As String = "SELECT Status FROM computers WHERE ComputerID=@id"
                cmd = New MySqlCommand(statusQuery, conn)
                cmd.Parameters.AddWithValue("@id", txtPCID.Text)
                Dim currentStatus As String = Convert.ToString(cmd.ExecuteScalar())

                If currentStatus = "Shutting Down" Then
                    MessageBox.Show("This computer is currently Shutting Down and cannot be set to Available. You can set it to Maintenance instead.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return
                End If
            End If

            ' Update computer
            Dim updateQuery As String = "UPDATE computers SET ComputerName=@name, Status=@status WHERE ComputerID=@id"
            cmd = New MySqlCommand(updateQuery, conn)
            cmd.Parameters.AddWithValue("@name", txtPCName.Text)
            cmd.Parameters.AddWithValue("@status", cmbPCStatus.SelectedItem.ToString())
            cmd.Parameters.AddWithValue("@id", txtPCID.Text)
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

    ' === DELETE BUTTON ===
    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If txtPCID.Text = "" Then
            MessageBox.Show("Select a computer to delete.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim confirm As DialogResult = MessageBox.Show("Are you sure you want to delete this computer?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If confirm = DialogResult.No Then Return

        Try
            OpenConnection()

            ' Check if computer is in an active session
            Dim sessionCheck As String = "SELECT COUNT(*) FROM sales WHERE ComputerID=@id AND EndTime IS NULL"
            cmd = New MySqlCommand(sessionCheck, conn)
            cmd.Parameters.AddWithValue("@id", txtPCID.Text)
            Dim activeSessions As Integer = Convert.ToInt32(cmd.ExecuteScalar())
            If activeSessions > 0 Then
                MessageBox.Show("This computer is currently in session and cannot be deleted.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            ' Delete
            Dim deleteQuery As String = "DELETE FROM computers WHERE ComputerID=@id"
            cmd = New MySqlCommand(deleteQuery, conn)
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

    ' === DATAGRIDVIEW ROW CLICK ===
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
