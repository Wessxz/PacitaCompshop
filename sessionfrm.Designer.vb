<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class sessionfrm
    Inherits System.Windows.Forms.Form

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.pnlHeader = New System.Windows.Forms.Panel()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.pnlComputers = New System.Windows.Forms.FlowLayoutPanel()
        Me.pnlInfo = New System.Windows.Forms.Panel()
        Me.lblPCName = New System.Windows.Forms.Label()
        Me.lblStatus = New System.Windows.Forms.Label()
        Me.lblTimer = New System.Windows.Forms.Label()
        Me.lblSessionType = New System.Windows.Forms.Label()
        Me.cmbSessionType = New System.Windows.Forms.ComboBox()
        Me.lblSales = New System.Windows.Forms.Label()
        Me.txtSales = New System.Windows.Forms.TextBox()
        Me.lblExtraMinutes = New System.Windows.Forms.Label()
        Me.txtExtraMinutes = New System.Windows.Forms.TextBox()
        Me.btnAddMinutes = New System.Windows.Forms.Button()
        Me.lblMessage = New System.Windows.Forms.Label()
        Me.txtMessage = New System.Windows.Forms.TextBox()
        Me.btnSendMsg = New System.Windows.Forms.Button()
        Me.btnShutdown = New System.Windows.Forms.Button()
        Me.btnOpenPC = New System.Windows.Forms.Button()
        Me.btnStart = New System.Windows.Forms.Button()
        Me.btnEnd = New System.Windows.Forms.Button()
        Me.sessionTimer = New System.Windows.Forms.Timer(Me.components)
        Me.pnlHeader.SuspendLayout()
        Me.pnlInfo.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlHeader
        '
        Me.pnlHeader.BackColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(90, Byte), Integer), CType(CType(164, Byte), Integer))
        Me.pnlHeader.Controls.Add(Me.lblTitle)
        Me.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlHeader.Location = New System.Drawing.Point(0, 0)
        Me.pnlHeader.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.pnlHeader.Name = "pnlHeader"
        Me.pnlHeader.Size = New System.Drawing.Size(1275, 48)
        Me.pnlHeader.TabIndex = 2
        '
        'lblTitle
        '
        Me.lblTitle.AutoSize = True
        Me.lblTitle.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold)
        Me.lblTitle.ForeColor = System.Drawing.Color.White
        Me.lblTitle.Location = New System.Drawing.Point(20, 6)
        Me.lblTitle.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(280, 37)
        Me.lblTitle.TabIndex = 0
        Me.lblTitle.Text = "💻 Manage Sessions"
        '
        'pnlComputers
        '
        Me.pnlComputers.AutoScroll = True
        Me.pnlComputers.BackColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(245, Byte), Integer))
        Me.pnlComputers.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlComputers.Location = New System.Drawing.Point(0, 48)
        Me.pnlComputers.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.pnlComputers.Name = "pnlComputers"
        Me.pnlComputers.Padding = New System.Windows.Forms.Padding(20, 16, 20, 16)
        Me.pnlComputers.Size = New System.Drawing.Size(975, 667)
        Me.pnlComputers.TabIndex = 0
        '
        'pnlInfo
        '
        Me.pnlInfo.BackColor = System.Drawing.Color.White
        Me.pnlInfo.Controls.Add(Me.lblPCName)
        Me.pnlInfo.Controls.Add(Me.lblStatus)
        Me.pnlInfo.Controls.Add(Me.lblTimer)
        Me.pnlInfo.Controls.Add(Me.lblSessionType)
        Me.pnlInfo.Controls.Add(Me.cmbSessionType)
        Me.pnlInfo.Controls.Add(Me.lblSales)
        Me.pnlInfo.Controls.Add(Me.txtSales)
        Me.pnlInfo.Controls.Add(Me.lblExtraMinutes)
        Me.pnlInfo.Controls.Add(Me.txtExtraMinutes)
        Me.pnlInfo.Controls.Add(Me.btnAddMinutes)
        Me.pnlInfo.Controls.Add(Me.lblMessage)
        Me.pnlInfo.Controls.Add(Me.txtMessage)
        Me.pnlInfo.Controls.Add(Me.btnSendMsg)
        Me.pnlInfo.Controls.Add(Me.btnShutdown)
        Me.pnlInfo.Controls.Add(Me.btnOpenPC)
        Me.pnlInfo.Controls.Add(Me.btnStart)
        Me.pnlInfo.Controls.Add(Me.btnEnd)
        Me.pnlInfo.Dock = System.Windows.Forms.DockStyle.Right
        Me.pnlInfo.Location = New System.Drawing.Point(975, 48)
        Me.pnlInfo.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.pnlInfo.Name = "pnlInfo"
        Me.pnlInfo.Padding = New System.Windows.Forms.Padding(20, 16, 20, 16)
        Me.pnlInfo.Size = New System.Drawing.Size(300, 667)
        Me.pnlInfo.TabIndex = 1
        '
        'lblPCName
        '
        Me.lblPCName.AutoSize = True
        Me.lblPCName.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblPCName.Location = New System.Drawing.Point(31, 28)
        Me.lblPCName.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblPCName.Name = "lblPCName"
        Me.lblPCName.Size = New System.Drawing.Size(142, 32)
        Me.lblPCName.TabIndex = 0
        Me.lblPCName.Text = "PC Name: -"
        '
        'lblStatus
        '
        Me.lblStatus.AutoSize = True
        Me.lblStatus.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.lblStatus.Location = New System.Drawing.Point(31, 65)
        Me.lblStatus.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Size = New System.Drawing.Size(82, 28)
        Me.lblStatus.TabIndex = 1
        Me.lblStatus.Text = "Status: -"
        '
        'lblTimer
        '
        Me.lblTimer.AutoSize = True
        Me.lblTimer.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.lblTimer.Location = New System.Drawing.Point(31, 102)
        Me.lblTimer.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblTimer.Name = "lblTimer"
        Me.lblTimer.Size = New System.Drawing.Size(234, 28)
        Me.lblTimer.TabIndex = 2
        Me.lblTimer.Text = "Usage Time: 00:00 | ₱0.00"
        '
        'lblSessionType
        '
        Me.lblSessionType.AutoSize = True
        Me.lblSessionType.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.lblSessionType.Location = New System.Drawing.Point(29, 142)
        Me.lblSessionType.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblSessionType.Name = "lblSessionType"
        Me.lblSessionType.Size = New System.Drawing.Size(127, 28)
        Me.lblSessionType.TabIndex = 3
        Me.lblSessionType.Text = "Session Type:"
        '
        'cmbSessionType
        '
        Me.cmbSessionType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbSessionType.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.cmbSessionType.Items.AddRange(New Object() {"Open", "Fixed"})
        Me.cmbSessionType.Location = New System.Drawing.Point(11, 154)
        Me.cmbSessionType.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.cmbSessionType.Name = "cmbSessionType"
        Me.cmbSessionType.Size = New System.Drawing.Size(249, 36)
        Me.cmbSessionType.TabIndex = 4
        '
        'lblSales
        '
        Me.lblSales.AutoSize = True
        Me.lblSales.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.lblSales.Location = New System.Drawing.Point(29, 201)
        Me.lblSales.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblSales.Name = "lblSales"
        Me.lblSales.Size = New System.Drawing.Size(116, 28)
        Me.lblSales.TabIndex = 5
        Me.lblSales.Text = "Amount (₱):"
        '
        'txtSales
        '
        Me.txtSales.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.txtSales.Location = New System.Drawing.Point(11, 228)
        Me.txtSales.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.txtSales.Name = "txtSales"
        Me.txtSales.Size = New System.Drawing.Size(249, 34)
        Me.txtSales.TabIndex = 6
        '
        'lblExtraMinutes
        '
        Me.lblExtraMinutes.AutoSize = True
        Me.lblExtraMinutes.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.lblExtraMinutes.Location = New System.Drawing.Point(11, 271)
        Me.lblExtraMinutes.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblExtraMinutes.Name = "lblExtraMinutes"
        Me.lblExtraMinutes.Size = New System.Drawing.Size(125, 28)
        Me.lblExtraMinutes.TabIndex = 13
        Me.lblExtraMinutes.Text = "Add Amount"
        '
        'txtExtraMinutes
        '
        Me.txtExtraMinutes.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.txtExtraMinutes.Location = New System.Drawing.Point(11, 302)
        Me.txtExtraMinutes.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.txtExtraMinutes.Name = "txtExtraMinutes"
        Me.txtExtraMinutes.Size = New System.Drawing.Size(132, 34)
        Me.txtExtraMinutes.TabIndex = 14
        '
        'btnAddMinutes
        '
        Me.btnAddMinutes.BackColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(90, Byte), Integer), CType(CType(164, Byte), Integer))
        Me.btnAddMinutes.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnAddMinutes.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.btnAddMinutes.ForeColor = System.Drawing.Color.White
        Me.btnAddMinutes.Location = New System.Drawing.Point(153, 302)
        Me.btnAddMinutes.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.btnAddMinutes.Name = "btnAddMinutes"
        Me.btnAddMinutes.Size = New System.Drawing.Size(108, 36)
        Me.btnAddMinutes.TabIndex = 15
        Me.btnAddMinutes.Text = "Add"
        Me.btnAddMinutes.UseVisualStyleBackColor = False
        '
        'lblMessage
        '
        Me.lblMessage.AutoSize = True
        Me.lblMessage.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.lblMessage.Location = New System.Drawing.Point(11, 345)
        Me.lblMessage.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblMessage.Name = "lblMessage"
        Me.lblMessage.Size = New System.Drawing.Size(92, 28)
        Me.lblMessage.TabIndex = 16
        Me.lblMessage.Text = "Message:"
        '
        'txtMessage
        '
        Me.txtMessage.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.txtMessage.Location = New System.Drawing.Point(11, 373)
        Me.txtMessage.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.txtMessage.Name = "txtMessage"
        Me.txtMessage.Size = New System.Drawing.Size(249, 34)
        Me.txtMessage.TabIndex = 17
        '
        'btnSendMsg
        '
        Me.btnSendMsg.BackColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(90, Byte), Integer), CType(CType(164, Byte), Integer))
        Me.btnSendMsg.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSendMsg.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.btnSendMsg.ForeColor = System.Drawing.Color.White
        Me.btnSendMsg.Location = New System.Drawing.Point(11, 416)
        Me.btnSendMsg.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.btnSendMsg.Name = "btnSendMsg"
        Me.btnSendMsg.Size = New System.Drawing.Size(251, 50)
        Me.btnSendMsg.TabIndex = 18
        Me.btnSendMsg.Text = "✉ Send Message"
        Me.btnSendMsg.UseVisualStyleBackColor = False
        '
        'btnShutdown
        '
        Me.btnShutdown.BackColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.btnShutdown.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnShutdown.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.btnShutdown.ForeColor = System.Drawing.Color.White
        Me.btnShutdown.Location = New System.Drawing.Point(11, 474)
        Me.btnShutdown.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.btnShutdown.Name = "btnShutdown"
        Me.btnShutdown.Size = New System.Drawing.Size(251, 50)
        Me.btnShutdown.TabIndex = 19
        Me.btnShutdown.Text = "⏻ Shutdown PC"
        Me.btnShutdown.UseVisualStyleBackColor = False
        '
        'btnOpenPC
        '
        Me.btnOpenPC.BackColor = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(180, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.btnOpenPC.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnOpenPC.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.btnOpenPC.ForeColor = System.Drawing.Color.White
        Me.btnOpenPC.Location = New System.Drawing.Point(11, 532)
        Me.btnOpenPC.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.btnOpenPC.Name = "btnOpenPC"
        Me.btnOpenPC.Size = New System.Drawing.Size(251, 50)
        Me.btnOpenPC.TabIndex = 20
        Me.btnOpenPC.Text = "🟢 Open PC"
        Me.btnOpenPC.UseVisualStyleBackColor = False
        '
        'btnStart
        '
        Me.btnStart.BackColor = System.Drawing.Color.FromArgb(CType(CType(58, Byte), Integer), CType(CType(90, Byte), Integer), CType(CType(164, Byte), Integer))
        Me.btnStart.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnStart.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.btnStart.ForeColor = System.Drawing.Color.White
        Me.btnStart.Location = New System.Drawing.Point(11, 590)
        Me.btnStart.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.btnStart.Name = "btnStart"
        Me.btnStart.Size = New System.Drawing.Size(251, 50)
        Me.btnStart.TabIndex = 7
        Me.btnStart.Text = "▶ Start Session"
        Me.btnStart.UseVisualStyleBackColor = False
        '
        'btnEnd
        '
        Me.btnEnd.BackColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.btnEnd.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnEnd.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.btnEnd.ForeColor = System.Drawing.Color.White
        Me.btnEnd.Location = New System.Drawing.Point(11, 647)
        Me.btnEnd.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.btnEnd.Name = "btnEnd"
        Me.btnEnd.Size = New System.Drawing.Size(251, 50)
        Me.btnEnd.TabIndex = 8
        Me.btnEnd.Text = "⏹ End Session"
        Me.btnEnd.UseVisualStyleBackColor = False
        '
        'sessionTimer
        '
        Me.sessionTimer.Interval = 1000
        '
        'sessionfrm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1275, 715)
        Me.Controls.Add(Me.pnlComputers)
        Me.Controls.Add(Me.pnlInfo)
        Me.Controls.Add(Me.pnlHeader)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.Name = "sessionfrm"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Manage Sessions"
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlHeader.PerformLayout()
        Me.pnlInfo.ResumeLayout(False)
        Me.pnlInfo.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblTitle As Label
    Friend WithEvents pnlComputers As FlowLayoutPanel
    Friend WithEvents pnlInfo As Panel
    Friend WithEvents lblPCName As Label
    Friend WithEvents lblStatus As Label
    Friend WithEvents lblTimer As Label
    Friend WithEvents lblSales As Label
    Friend WithEvents txtSales As TextBox
    Friend WithEvents lblExtraMinutes As Label
    Friend WithEvents txtExtraMinutes As TextBox
    Friend WithEvents btnAddMinutes As Button
    Friend WithEvents btnStart As Button
    Friend WithEvents btnEnd As Button
    Friend WithEvents sessionTimer As Timer
    Friend WithEvents lblSessionType As Label
    Friend WithEvents cmbSessionType As ComboBox
    Friend WithEvents lblMessage As Label
    Friend WithEvents txtMessage As TextBox
    Friend WithEvents btnSendMsg As Button
    Friend WithEvents btnShutdown As Button
    Friend WithEvents btnOpenPC As Button  ' <-- NEW BUTTON
End Class
