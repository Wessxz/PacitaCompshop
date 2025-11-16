Imports MySql.Data.MySqlClient

Public Class ownerfrm

    Public Sub New()
        InitializeComponent()
        ' Turn on double buffering to prevent flicker
        Me.DoubleBuffered = True
        SetDoubleBuffered(pnlMain)
    End Sub

    Private Sub LoadChildForm(childForm As Form)
        pnlMain.Controls.Clear()
        childForm.TopLevel = False
        childForm.FormBorderStyle = FormBorderStyle.None
        childForm.Dock = DockStyle.Fill
        pnlMain.Controls.Add(childForm)
        childForm.Show()
    End Sub

    Private Sub btnDashboard_Click(sender As Object, e As EventArgs) Handles btnDashboard.Click
        LoadChildForm(New ownerdashboardfrm())
    End Sub

    Private Sub SetDoubleBuffered(ByVal c As Control)
        ' Enable double buffering via reflection
        Dim pi As System.Reflection.PropertyInfo = c.GetType().GetProperty("DoubleBuffered",
            System.Reflection.BindingFlags.Instance Or System.Reflection.BindingFlags.NonPublic)
        If pi IsNot Nothing Then
            pi.SetValue(c, True, Nothing)
        End If
    End Sub

    Private Sub btnSalesAnalytics_Click(sender As Object, e As EventArgs) Handles btnSalesAnalytics.Click
        LoadChildForm(New frmanalytics())
    End Sub

    Private Sub pnlMain_Paint(sender As Object, e As PaintEventArgs) Handles pnlMain.Paint

    End Sub

    Private Sub btnApprovals_Click(sender As Object, e As EventArgs) Handles btnApprovals.Click
        LoadChildForm(New frmBillingApproval())
    End Sub

    Private Sub btnMonitoring_Click(sender As Object, e As EventArgs) Handles btnMonitoring.Click
        LoadChildForm(New frmSystemMonitor())
    End Sub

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

    Private Sub ownerfrm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            ' Display the currently logged-in staff name
            If Not String.IsNullOrEmpty(LoggedInFullName) Then
                lblOwnerName.Text = "Welcome, " & LoggedInFullName
            ElseIf Not String.IsNullOrEmpty(loginusername) Then
                lblOwnerName.Text = "Welcome, " & loginusername
            Else
                lblOwnerName.Text = "Welcome, Staff"
            End If
        Catch ex As Exception
            lblOwnerName.Text = "Welcome, Staff"
        End Try
        LoadChildForm(New ownerdashboardfrm())
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        LoadChildForm(New Admin_Management())
    End Sub
End Class
