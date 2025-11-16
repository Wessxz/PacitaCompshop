Imports MySql.Data.MySqlClient

Public Class sessionfrm
    ' ====== CONFIG ======
    Private ratePerHour As Decimal = 20D
    Private SelectedPCID As Integer = -1
    Private SelectedPCName As String = ""
    Private PCStatus As New Dictionary(Of Integer, String)
    Private lastComputerLoad As DateTime = DateTime.MinValue

    ' ====== FORM LOAD ======
    Private Sub sessionfrm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            lblTimer.Text = "Usage Time: 00:00 | ₱0.00"
            txtSales.Enabled = False

            AddHandler cmbSessionType.SelectedIndexChanged, AddressOf cmbSessionType_SelectedIndexChanged
            AddHandler btnAddMinutes.Click, AddressOf btnAddMinutes_Click

            sessionTimer.Interval = 1000
            sessionTimer.Start()

            LoadComputers()
        Catch ex As Exception
            MessageBox.Show("Error during form load: " & ex.Message)
        End Try
    End Sub

    ' ====== SESSION TYPE CHANGED ======
    Private Sub cmbSessionType_SelectedIndexChanged(sender As Object, e As EventArgs)
        txtSales.Enabled = (cmbSessionType.SelectedItem?.ToString() = "Fixed")
    End Sub

    ' ====== LOAD COMPUTERS ======
    Private Sub LoadComputers()
        Try
            pnlComputers.Controls.Clear()
            PCStatus.Clear()
            Dim pcButtons As New List(Of Button)

            OpenConnection()

            Dim query As String = "
                SELECT c.ComputerID, c.ComputerName, c.Status,
                       s.SaleID, s.StartTime, s.EndTime, s.TotalAmount, s.PaymentStatus
                FROM computers c
                LEFT JOIN sales s ON c.ComputerID = s.ComputerID AND s.PaymentStatus='Unpaid'
            "

            Using cmd As New MySqlCommand(query, conn)
                Using dr As MySqlDataReader = cmd.ExecuteReader()
                    While dr.Read()
                        Dim pcID As Integer = dr("ComputerID")
                        Dim pcName As String = dr("ComputerName").ToString()
                        Dim isInUse As Boolean = dr("SaleID") IsNot DBNull.Value
                        Dim status As String = If(isInUse, "In Use", dr("Status").ToString())
                        Dim saleStart As DateTime = If(isInUse, CDate(dr("StartTime")), DateTime.MinValue)
                        Dim totalAmount As Decimal = If(isInUse AndAlso dr("TotalAmount") IsNot DBNull.Value, CDec(dr("TotalAmount")), 0D)
                        Dim fixedSession As Boolean = (totalAmount > 0)

                        ' Display text
                        Dim displayText As String = pcName
                        If isInUse Then
                            Dim elapsed As TimeSpan = DateTime.Now - saleStart
                            If fixedSession Then
                                Dim totalMinutes As Double = (totalAmount / ratePerHour) * 60
                                Dim remaining As TimeSpan = TimeSpan.FromMinutes(totalMinutes) - elapsed
                                If remaining.TotalSeconds < 0 Then remaining = TimeSpan.Zero
                                displayText &= vbLf & $"Remaining: {remaining:hh\:mm\:ss} | ₱{totalAmount:F2}"
                            Else
                                Dim amount As Decimal = Math.Round(elapsed.TotalHours * ratePerHour, 2)
                                displayText &= vbLf & $"{elapsed:hh\:mm\:ss} | ₱{amount:F2}"
                            End If
                        End If

                        ' Create button
                        Dim btnPC As New Button() With {
                            .Text = displayText,
                            .Tag = pcID,
                            .Width = 150,
                            .Height = 100,
                            .Margin = New Padding(10),
                            .Font = New Font("Segoe UI", 9, FontStyle.Bold),
                            .FlatStyle = FlatStyle.Flat,
                            .BackColor = If(status = "In Use", Color.LightGreen,
                                            If(status = "Available", Color.LightGray,
                                            If(status = "Maintenance", Color.IndianRed,
                                            If(status = "Shutting Down", Color.Orange, Color.LightGray))))
                        }
                        AddHandler btnPC.Click, AddressOf PC_Click
                        pcButtons.Add(btnPC)
                        PCStatus(pcID) = status
                    End While
                End Using
            End Using

            pnlComputers.Controls.AddRange(pcButtons.ToArray())
            lastComputerLoad = DateTime.Now
        Catch ex As Exception
            MessageBox.Show("Error loading computers: " & ex.Message)
        Finally
            CloseConnection()
        End Try
    End Sub

    ' ====== PC BUTTON CLICK ======
    Private Sub PC_Click(sender As Object, e As EventArgs)
        Dim btn As Button = TryCast(sender, Button)
        If btn Is Nothing Then Return

        SelectedPCID = CInt(btn.Tag)
        SelectedPCName = btn.Text.Split(vbLf)(0)

        lblPCName.Text = "PC Name: " & SelectedPCName
        lblStatus.Text = "Status: " & If(PCStatus.ContainsKey(SelectedPCID), PCStatus(SelectedPCID), "Unknown")

        Dim currentStatus As String = PCStatus(SelectedPCID)

        ' 🛑 Validation: Maintenance PCs can only be managed by Admins
        If currentStatus = "Maintenance" AndAlso LoggedInUserRole <> "Admin" Then
            btnStart.Enabled = False
            btnOpenPC.Enabled = False
            btnEnd.Enabled = False
            btnShutdown.Enabled = False
            btnAddMinutes.Enabled = False
            MessageBox.Show("This PC is under Maintenance. Only Admins can manage it.", "Access Restricted", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Else
            btnStart.Enabled = (currentStatus <> "In Use" AndAlso currentStatus <> "Shutting Down")
            btnOpenPC.Enabled = True
            btnEnd.Enabled = True
            btnShutdown.Enabled = (currentStatus <> "Shutting Down")
            btnSendMsg.Enabled = (currentStatus <> "Shutting Down")
        End If

        UpdateTimerLabel(SelectedPCID)
    End Sub

    ' ====== VALIDATE AMOUNT ======
    Private Function ValidateAmount(amount As Decimal, Optional currentAmount As Decimal = 0D) As Boolean
        Dim maxAmount As Decimal = 500D
        Dim minAmount As Decimal = 1D

        If amount <= 0 Then
            MessageBox.Show("Amount must be greater than zero.")
            Return False
        End If
        If amount < minAmount Then
            MessageBox.Show($"Minimum amount is ₱{minAmount}.")
            Return False
        End If
        If (currentAmount + amount) > maxAmount Then
            MessageBox.Show($"Total session amount cannot exceed ₱{maxAmount}.")
            Return False
        End If

        Return True
    End Function

    ' ====== START SESSION ======
    Private Sub btnStart_Click(sender As Object, e As EventArgs) Handles btnStart.Click
        If SelectedPCID = -1 Then
            MessageBox.Show("Please select a PC first.")
            Return
        End If

        If PCStatus(SelectedPCID) = "Maintenance" Then
            MessageBox.Show("This PC is under maintenance and cannot start a session.", "Access Restricted", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If PCStatus(SelectedPCID) = "Shutting Down" Then
            MessageBox.Show("Cannot start session: PC is shutting down.")
            Return
        End If

        sessionTimer.Stop()
        Try
            OpenConnection()
            Dim checkQuery As String = "SELECT COUNT(*) FROM sales WHERE ComputerID=@PCID AND PaymentStatus='Unpaid'"
            Using cmd As New MySqlCommand(checkQuery, conn)
                cmd.Parameters.AddWithValue("@PCID", SelectedPCID)
                If CInt(cmd.ExecuteScalar()) > 0 Then
                    MessageBox.Show("This PC is already in use by another user.")
                    Return
                End If
            End Using

            Dim sessionType As String = cmbSessionType.SelectedItem?.ToString()
            If String.IsNullOrEmpty(sessionType) Then
                MessageBox.Show("Please select a session type.")
                Return
            End If

            Dim startTime As DateTime = DateTime.Now
            Dim insertQuery As String

            If sessionType = "Fixed" Then
                Dim fixedAmount As Decimal
                If Not Decimal.TryParse(txtSales.Text, fixedAmount) OrElse Not ValidateAmount(fixedAmount) Then Return

                insertQuery = "INSERT INTO sales (ComputerID, UserID, StartTime, RatePerHour, TotalAmount, PaymentStatus, EndTime) " &
                              "VALUES (@ComputerID,@UserID,@StartTime,@RatePerHour,@TotalAmount,'Unpaid',DATE_ADD(@StartTime, INTERVAL @Minutes MINUTE))"
                Using cmd As New MySqlCommand(insertQuery, conn)
                    cmd.Parameters.AddWithValue("@TotalAmount", fixedAmount)
                    cmd.Parameters.AddWithValue("@Minutes", CInt((fixedAmount / ratePerHour) * 60))
                    cmd.Parameters.AddWithValue("@ComputerID", SelectedPCID)
                    cmd.Parameters.AddWithValue("@UserID", LoggedInUserID)
                    cmd.Parameters.AddWithValue("@StartTime", startTime)
                    cmd.Parameters.AddWithValue("@RatePerHour", ratePerHour)
                    cmd.ExecuteNonQuery()
                End Using
            Else
                insertQuery = "INSERT INTO sales (ComputerID, UserID, StartTime, RatePerHour, PaymentStatus) " &
                              "VALUES (@ComputerID,@UserID,@StartTime,@RatePerHour,'Unpaid')"
                Using cmd As New MySqlCommand(insertQuery, conn)
                    cmd.Parameters.AddWithValue("@ComputerID", SelectedPCID)
                    cmd.Parameters.AddWithValue("@UserID", LoggedInUserID)
                    cmd.Parameters.AddWithValue("@StartTime", startTime)
                    cmd.Parameters.AddWithValue("@RatePerHour", ratePerHour)
                    cmd.ExecuteNonQuery()
                End Using
            End If

            Using cmdPC As New MySqlCommand("UPDATE computers SET Status='In Use' WHERE ComputerID=@PCID", conn)
                cmdPC.Parameters.AddWithValue("@PCID", SelectedPCID)
                cmdPC.ExecuteNonQuery()
            End Using

            LogActivity(LoggedInUserID, LoggedInFullName, LoggedInUserRole, "Start Session", $"Started session on {SelectedPCName}")

            MessageBox.Show("Session started for " & SelectedPCName)
        Catch ex As Exception
            MessageBox.Show("Error starting session: " & ex.Message)
        Finally
            LoadComputers()
            sessionTimer.Start()
            CloseConnection()
        End Try
    End Sub

    ' ====== END SESSION ======
    Private Sub btnEnd_Click(sender As Object, e As EventArgs) Handles btnEnd.Click
        If SelectedPCID = -1 Then
            MessageBox.Show("Please select a PC first.")
            Return
        End If

        If PCStatus(SelectedPCID) = "Maintenance" Then
            MessageBox.Show("Cannot end session. This PC is under maintenance.")
            Return
        End If

        sessionTimer.Stop()
        Try
            OpenConnection()
            Dim query As String = "SELECT SaleID, StartTime, TotalAmount FROM sales WHERE ComputerID=@PCID AND PaymentStatus='Unpaid' ORDER BY StartTime DESC LIMIT 1"
            Dim saleID As Integer = -1
            Dim startTime As DateTime = DateTime.MinValue
            Dim totalAmount As Decimal = 0D

            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@PCID", SelectedPCID)
                Using dr As MySqlDataReader = cmd.ExecuteReader()
                    If dr.Read() Then
                        saleID = dr("SaleID")
                        startTime = dr("StartTime")
                        totalAmount = If(dr("TotalAmount") IsNot DBNull.Value, CDec(dr("TotalAmount")), 0D)
                    Else
                        MessageBox.Show("This PC has no active session.")
                        Return
                    End If
                End Using
            End Using

            If totalAmount > 0 Then
                Dim input = InputBox("This is a Fixed session. Type 'CONFIRM' to end this session.", "Confirm End Fixed Session")
                If input.ToUpper() <> "CONFIRM" Then
                    MessageBox.Show("Fixed session not ended.")
                    Return
                End If
            Else
                If MsgBox("Do you want to end the session?", MsgBoxStyle.YesNo, "Confirm") = MsgBoxResult.No Then
                    Return
                End If
            End If

            Dim finalAmount As Decimal = If(totalAmount > 0, totalAmount, Math.Round((DateTime.Now - startTime).TotalHours * ratePerHour, 2))

            Using cmdUpdate As New MySqlCommand("UPDATE sales SET EndTime=@EndTime, TotalAmount=@TotalAmount, PaymentStatus='Paid' WHERE SaleID=@SaleID", conn)
                cmdUpdate.Parameters.AddWithValue("@EndTime", DateTime.Now)
                cmdUpdate.Parameters.AddWithValue("@TotalAmount", finalAmount)
                cmdUpdate.Parameters.AddWithValue("@SaleID", saleID)
                cmdUpdate.ExecuteNonQuery()
            End Using

            Using cmdPC As New MySqlCommand("UPDATE computers SET Status='Available' WHERE ComputerID=@PCID", conn)
                cmdPC.Parameters.AddWithValue("@PCID", SelectedPCID)
                cmdPC.ExecuteNonQuery()
            End Using

            LogActivity(LoggedInUserID, LoggedInFullName, LoggedInUserRole, "End Session", $"Ended session on {SelectedPCName}. Total: ₱{finalAmount:F2}")

            MessageBox.Show($"Session ended. Total Amount: ₱{finalAmount:F2}")
            LoadComputers()
        Catch ex As Exception
            MessageBox.Show("Error ending session: " & ex.Message)
        Finally
            sessionTimer.Start()
            CloseConnection()
        End Try
    End Sub

    ' ====== ADD EXTRA AMOUNT ======
    Private Sub btnAddMinutes_Click(sender As Object, e As EventArgs)
        If SelectedPCID = -1 Then
            MessageBox.Show("Please select a PC first.")
            Return
        End If

        If PCStatus(SelectedPCID) = "Maintenance" Then
            MessageBox.Show("Cannot add minutes. This PC is under maintenance.")
            Return
        End If

        Dim isFixed As Boolean = False
        Try
            OpenConnection()
            Using cmd As New MySqlCommand("SELECT TotalAmount FROM sales WHERE ComputerID=@PCID AND PaymentStatus='Unpaid' ORDER BY StartTime DESC LIMIT 1", conn)
                cmd.Parameters.AddWithValue("@PCID", SelectedPCID)
                Dim result = cmd.ExecuteScalar()
                isFixed = (result IsNot DBNull.Value AndAlso CDec(result) > 0)
            End Using
        Finally
            CloseConnection()
        End Try

        If Not isFixed Then
            MessageBox.Show("You can only add minutes to a Fixed session.")
            Return
        End If

        Dim extraAmount As Decimal
        If Not Decimal.TryParse(txtSales.Text, extraAmount) Then
            MessageBox.Show("Enter a valid numeric amount.")
            Return
        End If

        Dim currentAmount As Decimal = 0D
        Try
            OpenConnection()
            Using cmd As New MySqlCommand("SELECT TotalAmount FROM sales WHERE ComputerID=@PCID AND PaymentStatus='Unpaid' ORDER BY StartTime DESC LIMIT 1", conn)
                cmd.Parameters.AddWithValue("@PCID", SelectedPCID)
                Dim result = cmd.ExecuteScalar()
                If result IsNot DBNull.Value Then currentAmount = CDec(result)
            End Using
        Finally
            CloseConnection()
        End Try

        If Not ValidateAmount(extraAmount, currentAmount) Then Return

        Dim confirm = MessageBox.Show($"Are you sure you want to add ₱{extraAmount:F2} to this session?", "Confirm Add Amount", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If confirm = DialogResult.No Then Return

        sessionTimer.Stop()
        Try
            OpenConnection()
            Dim updateQuery As String = "UPDATE sales SET TotalAmount=@TotalAmount, EndTime=DATE_ADD(EndTime, INTERVAL @Minutes MINUTE) WHERE ComputerID=@PCID AND PaymentStatus='Unpaid' ORDER BY StartTime DESC LIMIT 1"
            Using cmdUpdate As New MySqlCommand(updateQuery, conn)
                cmdUpdate.Parameters.AddWithValue("@TotalAmount", currentAmount + extraAmount)
                cmdUpdate.Parameters.AddWithValue("@Minutes", CInt((extraAmount / ratePerHour) * 60))
                cmdUpdate.Parameters.AddWithValue("@PCID", SelectedPCID)
                cmdUpdate.ExecuteNonQuery()
            End Using

            LogActivity(LoggedInUserID, LoggedInFullName, LoggedInUserRole, "Add Amount", $"Added ₱{extraAmount:F2} to session on {SelectedPCName}")

            MessageBox.Show($"Added ₱{extraAmount:F2} to the session. Total amount: ₱{currentAmount + extraAmount:F2}")
            LoadComputers()
        Catch ex As Exception
            MessageBox.Show("Error adding amount: " & ex.Message)
        Finally
            sessionTimer.Start()
            CloseConnection()
        End Try
    End Sub

    ' ====== SHUTDOWN ======
    Private Sub btnShutdown_Click(sender As Object, e As EventArgs) Handles btnShutdown.Click
        If SelectedPCID = -1 Then
            MessageBox.Show("Please select a PC first.")
            Return
        End If

        If PCStatus(SelectedPCID) = "Maintenance" Then
            MessageBox.Show("Cannot shutdown a PC under maintenance.", "Access Restricted", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If PCStatus.ContainsKey(SelectedPCID) AndAlso PCStatus(SelectedPCID) = "In Use" Then
            MessageBox.Show($"{SelectedPCName} is currently in use and cannot be shutdown.", "Cannot Shutdown", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim confirm = MessageBox.Show($"Are you sure you want to shutdown {SelectedPCName}?", "Confirm Shutdown", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
        If confirm = DialogResult.No Then Return

        Try
            OpenConnection()

            Using cmd As New MySqlCommand("INSERT INTO commands (PCID, CommandType, Executed) VALUES (@PCID, 'shutdown', 0)", conn)
                cmd.Parameters.AddWithValue("@PCID", SelectedPCID)
                cmd.ExecuteNonQuery()
            End Using

            Using cmdUpdate As New MySqlCommand("UPDATE computers SET Status='Shutting Down' WHERE ComputerID=@PCID", conn)
                cmdUpdate.Parameters.AddWithValue("@PCID", SelectedPCID)
                cmdUpdate.ExecuteNonQuery()
            End Using

            LogActivity(LoggedInUserID, LoggedInFullName, LoggedInUserRole, "Shutdown", $"Sent shutdown command to {SelectedPCName}")

            MessageBox.Show($"Shutdown command sent to {SelectedPCName}.")
            LoadComputers()
        Catch ex As Exception
            MessageBox.Show("Error sending shutdown command: " & ex.Message)
        Finally
            CloseConnection()
        End Try
    End Sub

    ' ====== TIMER ======
    Private Sub sessionTimer_Tick(sender As Object, e As EventArgs) Handles sessionTimer.Tick
        If SelectedPCID <> -1 Then
            UpdateTimerLabel(SelectedPCID)

            ' ====== AUTO END FIXED SESSION ======
            Try
                OpenConnection()
                Dim query As String = "
                SELECT SaleID, StartTime, TotalAmount 
                FROM sales 
                WHERE ComputerID=@PCID AND PaymentStatus='Unpaid' AND TotalAmount>0
                ORDER BY StartTime DESC LIMIT 1
            "
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@PCID", SelectedPCID)
                    Using dr As MySqlDataReader = cmd.ExecuteReader()
                        If dr.Read() Then
                            Dim saleID As Integer = dr("SaleID")
                            Dim startTime As DateTime = dr("StartTime")
                            Dim totalAmount As Decimal = CDec(dr("TotalAmount"))
                            Dim elapsed As TimeSpan = DateTime.Now - startTime
                            Dim sessionMinutes As Double = (totalAmount / ratePerHour) * 60

                            If elapsed.TotalMinutes >= sessionMinutes Then
                                ' End session automatically
                                dr.Close() ' Close reader before running update
                                Dim finalAmount As Decimal = totalAmount
                                Using cmdUpdate As New MySqlCommand("UPDATE sales SET EndTime=@EndTime, PaymentStatus='Paid' WHERE SaleID=@SaleID", conn)
                                    cmdUpdate.Parameters.AddWithValue("@EndTime", DateTime.Now)
                                    cmdUpdate.Parameters.AddWithValue("@SaleID", saleID)
                                    cmdUpdate.ExecuteNonQuery()
                                End Using

                                Using cmdPC As New MySqlCommand("UPDATE computers SET Status='Available' WHERE ComputerID=@PCID", conn)
                                    cmdPC.Parameters.AddWithValue("@PCID", SelectedPCID)
                                    cmdPC.ExecuteNonQuery()
                                End Using

                                LogActivity(LoggedInUserID, LoggedInFullName, LoggedInUserRole, "Auto End Fixed Session", $"Fixed session on {SelectedPCName} ended automatically. Total: ₱{finalAmount:F2}")
                                MessageBox.Show($"Fixed session on {SelectedPCName} ended automatically. Total: ₱{finalAmount:F2}")

                                LoadComputers()
                            End If
                        End If
                    End Using
                End Using
            Catch ex As Exception
                ' Optional: handle exceptions silently or log
            Finally
                CloseConnection()
            End Try
        End If

        ' Refresh computer buttons every 5 seconds
        If DateTime.Now.Subtract(lastComputerLoad).TotalSeconds >= 5 Then
            LoadComputers()
        End If
    End Sub


    ' ====== UPDATE TIMER LABEL ======
    Private Sub UpdateTimerLabel(pcID As Integer)
        Try
            OpenConnection()

            Dim query As String = "
                SELECT StartTime, TotalAmount 
                FROM sales 
                WHERE ComputerID=@PCID AND PaymentStatus='Unpaid' 
                ORDER BY StartTime DESC LIMIT 1
            "

            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@PCID", pcID)

                Using dr As MySqlDataReader = cmd.ExecuteReader()
                    If dr.Read() Then
                        Dim startTime As DateTime = dr("StartTime")
                        Dim totalAmount As Decimal = If(dr("TotalAmount") IsNot DBNull.Value, CDec(dr("TotalAmount")), 0D)
                        Dim elapsed As TimeSpan = DateTime.Now - startTime

                        If totalAmount > 0 Then
                            ' Fixed session
                            Dim remainingMinutes As Double = (totalAmount / ratePerHour) * 60
                            Dim remaining As TimeSpan = TimeSpan.FromMinutes(remainingMinutes) - elapsed
                            If remaining.TotalSeconds < 0 Then remaining = TimeSpan.Zero
                            lblTimer.Text = $"Remaining: {remaining:hh\:mm\:ss} | ₱{totalAmount:F2}"
                        Else
                            ' Open session
                            Dim amount As Decimal = Math.Round(elapsed.TotalHours * ratePerHour, 2)
                            lblTimer.Text = $"Usage Time: {elapsed:hh\:mm\:ss} | ₱{amount:F2}"
                        End If
                    Else
                        lblTimer.Text = "Usage Time: 00:00 | ₱0.00"
                    End If
                End Using
            End Using

        Catch ex As Exception
            lblTimer.Text = "Error updating timer"
        Finally
            CloseConnection()
        End Try
    End Sub
End Class
