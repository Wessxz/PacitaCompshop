Imports MySql.Data.MySqlClient

Public Class MonitorLogs

    Private Sub MonitorLogs_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadActivePCs()
        LoadStaffSessions()
        LoadSystemLogs()
        ' Default date range (today)
        dtpFrom.Value = DateTime.Today
        dtpTo.Value = DateTime.Today
    End Sub

    ' =========================
    ' Load Active PCs
    ' =========================
    Private Sub LoadActivePCs()
        Try
            OpenConnection()
            Dim query As String = "SELECT ComputerID, ComputerName, Status FROM computers WHERE Status='In Use'"
            da = New MySqlDataAdapter(query, conn)
            dt = New DataTable()
            da.Fill(dt)
            dgvActivePCs.DataSource = dt
        Catch ex As Exception
            MessageBox.Show("Error loading active PCs: " & ex.Message)
        Finally
            CloseConnection()
        End Try
    End Sub

    ' =========================
    ' Load Staff Sessions (with filters)
    ' =========================
    Private Sub LoadStaffSessions(Optional selectedPC As String = "All PCs", Optional fromDate As Date? = Nothing, Optional toDate As Date? = Nothing)
        Try
            OpenConnection()

            Dim query As String = "
            SELECT 
                u.UserID AS 'Staff ID',
                u.Username AS 'Username',
                u.FullName AS 'Full Name',
                s.LoginTime AS 'Login Time',
                s.LogoutTime AS 'Logout Time',
                TIMEDIFF(IFNULL(s.LogoutTime, NOW()), s.LoginTime) AS 'Duration',
                CASE WHEN s.LogoutTime IS NULL THEN 'Active' ELSE 'Offline' END AS 'Status'
            FROM users u
            LEFT JOIN staff_sessions s ON u.UserID = s.UserID
            LEFT JOIN computers c ON s.ComputerID = c.ComputerID
            WHERE u.Role = 'Staff'
        "

            ' Apply filters
            If selectedPC <> "All PCs" Then
                query &= " AND c.ComputerName = @pcName"
            End If
            If fromDate.HasValue AndAlso toDate.HasValue Then
                ' Use >= and < to cover full days
                query &= " AND s.LoginTime >= @fromDate AND s.LoginTime < @toDatePlus1"
            End If

            query &= " ORDER BY s.LoginTime DESC;"

            cmd = New MySqlCommand(query, conn)

            If selectedPC <> "All PCs" Then
                cmd.Parameters.AddWithValue("@pcName", selectedPC)
            End If
            If fromDate.HasValue AndAlso toDate.HasValue Then
                ' fromDate = start of the day
                cmd.Parameters.AddWithValue("@fromDate", fromDate.Value.Date)
                ' toDatePlus1 = start of the next day
                cmd.Parameters.AddWithValue("@toDatePlus1", toDate.Value.Date.AddDays(1))
            End If

            da = New MySqlDataAdapter(cmd)
            dt = New DataTable()
            da.Fill(dt)
            dgvStaffSessions.DataSource = dt

        Catch ex As Exception
            MessageBox.Show("Error loading staff sessions: " & ex.Message)
        Finally
            CloseConnection()
        End Try
    End Sub



    ' =========================
    ' Load System Logs (STAFF ONLY, with filters)
    ' =========================
    Private Sub LoadSystemLogs(Optional selectedPC As String = "All PCs", Optional fromDate As Date? = Nothing, Optional toDate As Date? = Nothing)
        Try
            OpenConnection()

            Dim query As String = "
            SELECT 
                LogID AS 'Log ID',
                FullName AS 'Staff Name',
                Role AS 'Role',
                Message AS 'Activity',
                LogDate AS 'Timestamp'
            FROM system_logs
            WHERE Role = 'Staff'
        "

            ' Add PC filter (if message or computer field has PC info)
            If selectedPC <> "All PCs" Then
                query &= " AND Message LIKE CONCAT('%', @pcName, '%')"
            End If

            ' Add date filter
            If fromDate.HasValue AndAlso toDate.HasValue Then
                query &= " AND DATE(LogDate) BETWEEN @fromDate AND @toDate"
            End If

            query &= " ORDER BY LogDate DESC;"

            cmd = New MySqlCommand(query, conn)

            If selectedPC <> "All PCs" Then
                cmd.Parameters.AddWithValue("@pcName", selectedPC)
            End If
            If fromDate.HasValue AndAlso toDate.HasValue Then
                cmd.Parameters.AddWithValue("@fromDate", fromDate.Value.ToString("yyyy-MM-dd"))
                cmd.Parameters.AddWithValue("@toDate", toDate.Value.ToString("yyyy-MM-dd"))
            End If

            da = New MySqlDataAdapter(cmd)
            dt = New DataTable()
            da.Fill(dt)
            dgvSystemLogs.DataSource = dt

            ' UI Formatting
            dgvSystemLogs.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            dgvSystemLogs.Columns("Timestamp").DefaultCellStyle.Format = "yyyy-MM-dd HH:mm:ss"
            dgvSystemLogs.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 10, FontStyle.Bold)
            dgvSystemLogs.DefaultCellStyle.Font = New Font("Segoe UI", 10)

        Catch ex As Exception
            MessageBox.Show("Error loading system logs: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            CloseConnection()
        End Try
    End Sub




    Private Sub pnlData_Paint(sender As Object, e As PaintEventArgs) Handles pnlData.Paint
    End Sub

    Private Sub dgvStaffSessions_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvStaffSessions.CellContentClick

    End Sub

    Private Sub dgvSystemLogs_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvSystemLogs.CellContentClick

    End Sub

    Private Sub lblActivePCs_Click(sender As Object, e As EventArgs) Handles lblActivePCs.Click

    End Sub

    Private Sub pnlFilters_Paint(sender As Object, e As PaintEventArgs) Handles pnlFilters.Paint

    End Sub

    Private Sub lblTitle_Click(sender As Object, e As EventArgs) Handles lblTitle.Click

    End Sub

    Private Sub dgvActivePCs_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvActivePCs.CellContentClick

    End Sub

    Private Sub btnExport_Click(sender As Object, e As EventArgs)

    End Sub
End Class
