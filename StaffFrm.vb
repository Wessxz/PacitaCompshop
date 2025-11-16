Imports MySql.Data.MySqlClient

Public Class StaffFrm
    ' === SINGLE INSTANCE PER CHILD FORM ===
    Private sessionFormInstance As sessionfrm
    Private pcStatusFormInstance As Frmpcstatus
    Private salesTrackerFormInstance As frmsalestracker
    Private billingFormInstance As frmBillingRequest


    ' ====== DOUBLE BUFFER HELPER ======
    Private Sub SetDoubleBuffered(ctrl As Control)
        If SystemInformation.TerminalServerSession Then Return
        Dim prop = ctrl.GetType().GetProperty("DoubleBuffered", Reflection.BindingFlags.Instance Or Reflection.BindingFlags.NonPublic)
        prop.SetValue(ctrl, True, Nothing)
    End Sub

    ' ====== LOAD CHILD FORM ======
    Private Sub LoadChildForm(childForm As Form)
        pnlMain.Controls.Clear()
        childForm.TopLevel = False
        childForm.FormBorderStyle = FormBorderStyle.None
        childForm.Dock = DockStyle.Fill
        pnlMain.Controls.Add(childForm)
        childForm.Show()
    End Sub

    ' ====== BUTTONS ======
    Private Sub btnSession_Click(sender As Object, e As EventArgs) Handles btnSession.Click
        LoadChildForm(sessionFormInstance)
    End Sub

    Private Sub btnPCStatus_Click(sender As Object, e As EventArgs) Handles btnPCStatus.Click
        LoadChildForm(pcStatusFormInstance)
    End Sub

    Private Sub btnSales_Click(sender As Object, e As EventArgs) Handles btnSales.Click
        LoadChildForm(salesTrackerFormInstance)
    End Sub

    Private Sub btnBilling_Click(sender As Object, e As EventArgs) Handles btnBilling.Click
        LoadChildForm(billingFormInstance)
    End Sub

    ' ====== LOGOUT ======
    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        ' Confirm logout
        If MsgBox("Are you sure you want to logout?", vbQuestion + vbYesNo, "Logout Confirmation") = vbNo Then
            Return
        End If

        Try
            Dbconnection.OpenConnection()

            ' 1️⃣ Update staff_sessions
            Dim updateSession As String = "
                UPDATE staff_sessions
                SET LogoutTime = NOW()
                WHERE UserID = @userID AND LogoutTime IS NULL
            "
            Dbconnection.cmd = New MySqlCommand(updateSession, Dbconnection.conn)
            Dbconnection.cmd.Parameters.AddWithValue("@userID", LoggedInUserID)
            Dbconnection.cmd.ExecuteNonQuery()

            ' 2️⃣ Update users table
            Dim updateStatus As String = "
                UPDATE users
                SET Status = 'Inactive'
                WHERE UserID = @userID
            "
            Dbconnection.cmd = New MySqlCommand(updateStatus, Dbconnection.conn)
            Dbconnection.cmd.Parameters.AddWithValue("@userID", LoggedInUserID)
            Dbconnection.cmd.ExecuteNonQuery()



        Catch ex As Exception
            MessageBox.Show("Error updating logout: " & ex.Message)
        Finally
            Dbconnection.CloseConnection()
        End Try

        Me.Close()
    End Sub

    ' ====== CHECK IF CAN LOGOUT ======
    Public ReadOnly Property CanLogout As Boolean
        Get
            Try
                OpenConnection()
                Dim query As String = "SELECT COUNT(*) FROM sales WHERE EndTime IS NULL OR PaymentStatus='Unpaid'"
                Using cmd As New MySqlCommand(query, conn)
                    Dim activeSessions As Integer = Convert.ToInt32(cmd.ExecuteScalar())
                    Return activeSessions = 0
                End Using
            Catch ex As Exception
                MessageBox.Show("Error checking active sessions: " & ex.Message)
                Return False
            Finally
                CloseConnection()
            End Try
        End Get
    End Property


    ' ====== OPTIONAL EVENTS ======
    Private Sub pnlMain_Paint(sender As Object, e As PaintEventArgs) Handles pnlMain.Paint
    End Sub

    Private Sub pnlHeader_Paint(sender As Object, e As PaintEventArgs) Handles pnlHeader.Paint
    End Sub

    Private Sub lblStaffName_Click(sender As Object, e As EventArgs) Handles lblStaffName.Click
    End Sub

    Private Sub pnlSidebar_Paint(sender As Object, e As PaintEventArgs) Handles pnlSidebar.Paint

    End Sub
    Private Sub StaffFrm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            ' Display logged-in staff
            If Not String.IsNullOrEmpty(LoggedInFullName) Then
                lblStaffName.Text = "Welcome, " & LoggedInFullName
            ElseIf Not String.IsNullOrEmpty(loginusername) Then
                lblStaffName.Text = "Welcome, " & loginusername
            Else
                lblStaffName.Text = "Welcome, Staff"
            End If

            ' Initialize child forms
            sessionFormInstance = New sessionfrm()
            pcStatusFormInstance = New Frmpcstatus()
            salesTrackerFormInstance = New frmsalestracker()
            billingFormInstance = New frmBillingRequest()

            ' Enable double buffering
            Me.DoubleBuffered = True
            SetDoubleBuffered(pnlMain)

            ' ✅ Auto-load Session form when StaffFrm opens
            LoadChildForm(sessionFormInstance)

        Catch ex As Exception
            MessageBox.Show("Error during StaffFrm load: " & ex.Message)
        End Try
    End Sub

End Class
