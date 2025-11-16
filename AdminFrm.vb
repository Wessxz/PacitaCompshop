Imports MySql.Data.MySqlClient

Public Class AdminFrm
    Private Sub LoadChildForm(childForm As Form)
        pnlMain.Controls.Clear()
        childForm.TopLevel = False
        childForm.FormBorderStyle = FormBorderStyle.None
        childForm.Dock = DockStyle.Fill
        pnlMain.Controls.Add(childForm)
        childForm.Show()
    End Sub

    Public Sub New()
        InitializeComponent()

        ' Turn on double buffering to prevent flicker
        Me.DoubleBuffered = True
        SetDoubleBuffered(pnlMain)
    End Sub

    Private Sub SetDoubleBuffered(ctrl As Control)
        If SystemInformation.TerminalServerSession Then Return
        Dim prop = ctrl.GetType().GetProperty("DoubleBuffered", Reflection.BindingFlags.Instance Or Reflection.BindingFlags.NonPublic)
        prop.SetValue(ctrl, True, Nothing)
    End Sub

    Private Sub btnStaffManagement_Click(sender As Object, e As EventArgs) Handles btnStaffManagement.Click
        LoadChildForm(New StaffManagement())
    End Sub

    Private Sub pnlTop_Paint(sender As Object, e As PaintEventArgs)

    End Sub

    Private Sub btnPCManagement_Click(sender As Object, e As EventArgs) Handles btnPCManagement.Click
        LoadChildForm(New Pcmanagement())
    End Sub

    Private Sub btnMonitoring_Click(sender As Object, e As EventArgs) Handles btnMonitoring.Click
        LoadChildForm(New MonitorLogs())
    End Sub

    Private Sub pnlMain_Paint(sender As Object, e As PaintEventArgs) Handles pnlMain.Paint

    End Sub


    Private Sub pnlSidebar_Paint(sender As Object, e As PaintEventArgs) Handles pnlSidebar.Paint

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

    Private Sub AdminFrm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Load StaffManagement form inside the main panel when AdminFrm opens
        LoadChildForm(New StaffManagement())
    End Sub

End Class