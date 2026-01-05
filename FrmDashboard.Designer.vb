<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmDashboard
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmDashboard))
        Dim ChartArea2 As System.Windows.Forms.DataVisualization.Charting.ChartArea = New System.Windows.Forms.DataVisualization.Charting.ChartArea()
        Dim Legend2 As System.Windows.Forms.DataVisualization.Charting.Legend = New System.Windows.Forms.DataVisualization.Charting.Legend()
        Dim Series2 As System.Windows.Forms.DataVisualization.Charting.Series = New System.Windows.Forms.DataVisualization.Charting.Series()
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.FileToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuBackup = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuRestore = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuReset = New System.Windows.Forms.ToolStripMenuItem()
        Me.ExitToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.MastersToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ClientsToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ProjectsToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ReportsToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ReportsToolStripMenuItem1 = New System.Windows.Forms.ToolStripMenuItem()
        Me.ClientStatementToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.PaymentsToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.AddPaymentToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.PaymentManagerToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.HelpToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.AboutToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.SettingsToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ThemeToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuDarkTheme = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuLightTheme = New System.Windows.Forms.ToolStripMenuItem()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.lblPaid = New System.Windows.Forms.Label()
        Me.lblCompleted = New System.Windows.Forms.Label()
        Me.lblWorking = New System.Windows.Forms.Label()
        Me.lblPending = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.lblTotalAmount = New System.Windows.Forms.Label()
        Me.lblReceivedAmount = New System.Windows.Forms.Label()
        Me.lblPendingPayment = New System.Windows.Forms.Label()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.lblDay = New System.Windows.Forms.Label()
        Me.lblYear = New System.Windows.Forms.Label()
        Me.lblDate = New System.Windows.Forms.Label()
        Me.dgvDashboardProjects = New System.Windows.Forms.DataGridView()
        Me.GroupBox4 = New System.Windows.Forms.GroupBox()
        Me.lblWalkthrough = New System.Windows.Forms.Label()
        Me.lblInterior = New System.Windows.Forms.Label()
        Me.lblRenderOnly = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.lblExterior = New System.Windows.Forms.Label()
        Me.Interior = New System.Windows.Forms.Label()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.Timer = New System.Windows.Forms.Timer(Me.components)
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.chartProjectStatus = New System.Windows.Forms.DataVisualization.Charting.Chart()
        Me.GroupBox5 = New System.Windows.Forms.GroupBox()
        Me.lblPendingPayments = New System.Windows.Forms.Label()
        Me.lblUpcomingDeadlines = New System.Windows.Forms.Label()
        Me.lblOverdueProjects = New System.Windows.Forms.Label()
        Me.tmrAlertPulse = New System.Windows.Forms.Timer(Me.components)
        Me.MenuStrip1.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        CType(Me.dgvDashboardProjects, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox4.SuspendLayout()
        CType(Me.chartProjectStatus, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox5.SuspendLayout()
        Me.SuspendLayout()
        '
        'MenuStrip1
        '
        Me.MenuStrip1.GripMargin = New System.Windows.Forms.Padding(2, 2, 0, 2)
        Me.MenuStrip1.ImageScalingSize = New System.Drawing.Size(24, 24)
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.FileToolStripMenuItem, Me.MastersToolStripMenuItem, Me.ReportsToolStripMenuItem, Me.PaymentsToolStripMenuItem, Me.HelpToolStripMenuItem, Me.SettingsToolStripMenuItem})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Size = New System.Drawing.Size(1848, 33)
        Me.MenuStrip1.TabIndex = 0
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        'FileToolStripMenuItem
        '
        Me.FileToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuBackup, Me.mnuRestore, Me.mnuReset, Me.ExitToolStripMenuItem})
        Me.FileToolStripMenuItem.Name = "FileToolStripMenuItem"
        Me.FileToolStripMenuItem.Size = New System.Drawing.Size(54, 29)
        Me.FileToolStripMenuItem.Text = "File"
        '
        'mnuBackup
        '
        Me.mnuBackup.Name = "mnuBackup"
        Me.mnuBackup.Size = New System.Drawing.Size(270, 34)
        Me.mnuBackup.Text = "Backup Data"
        '
        'mnuRestore
        '
        Me.mnuRestore.Name = "mnuRestore"
        Me.mnuRestore.Size = New System.Drawing.Size(270, 34)
        Me.mnuRestore.Text = "Restore Data"
        '
        'mnuReset
        '
        Me.mnuReset.Name = "mnuReset"
        Me.mnuReset.Size = New System.Drawing.Size(270, 34)
        Me.mnuReset.Text = "Reset App"
        '
        'ExitToolStripMenuItem
        '
        Me.ExitToolStripMenuItem.Name = "ExitToolStripMenuItem"
        Me.ExitToolStripMenuItem.Size = New System.Drawing.Size(270, 34)
        Me.ExitToolStripMenuItem.Text = "Exit"
        '
        'MastersToolStripMenuItem
        '
        Me.MastersToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ClientsToolStripMenuItem, Me.ProjectsToolStripMenuItem})
        Me.MastersToolStripMenuItem.Name = "MastersToolStripMenuItem"
        Me.MastersToolStripMenuItem.Size = New System.Drawing.Size(90, 29)
        Me.MastersToolStripMenuItem.Text = "Masters"
        '
        'ClientsToolStripMenuItem
        '
        Me.ClientsToolStripMenuItem.Name = "ClientsToolStripMenuItem"
        Me.ClientsToolStripMenuItem.Size = New System.Drawing.Size(176, 34)
        Me.ClientsToolStripMenuItem.Text = "Clients"
        '
        'ProjectsToolStripMenuItem
        '
        Me.ProjectsToolStripMenuItem.Name = "ProjectsToolStripMenuItem"
        Me.ProjectsToolStripMenuItem.Size = New System.Drawing.Size(176, 34)
        Me.ProjectsToolStripMenuItem.Text = "Projects"
        '
        'ReportsToolStripMenuItem
        '
        Me.ReportsToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ReportsToolStripMenuItem1, Me.ClientStatementToolStripMenuItem})
        Me.ReportsToolStripMenuItem.Name = "ReportsToolStripMenuItem"
        Me.ReportsToolStripMenuItem.Size = New System.Drawing.Size(89, 29)
        Me.ReportsToolStripMenuItem.Text = "Reports"
        '
        'ReportsToolStripMenuItem1
        '
        Me.ReportsToolStripMenuItem1.Name = "ReportsToolStripMenuItem1"
        Me.ReportsToolStripMenuItem1.Size = New System.Drawing.Size(243, 34)
        Me.ReportsToolStripMenuItem1.Text = "Reports"
        '
        'ClientStatementToolStripMenuItem
        '
        Me.ClientStatementToolStripMenuItem.Name = "ClientStatementToolStripMenuItem"
        Me.ClientStatementToolStripMenuItem.Size = New System.Drawing.Size(243, 34)
        Me.ClientStatementToolStripMenuItem.Text = "Client Statement"
        '
        'PaymentsToolStripMenuItem
        '
        Me.PaymentsToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.AddPaymentToolStripMenuItem, Me.PaymentManagerToolStripMenuItem})
        Me.PaymentsToolStripMenuItem.Name = "PaymentsToolStripMenuItem"
        Me.PaymentsToolStripMenuItem.Size = New System.Drawing.Size(104, 29)
        Me.PaymentsToolStripMenuItem.Text = "Payments"
        '
        'AddPaymentToolStripMenuItem
        '
        Me.AddPaymentToolStripMenuItem.Name = "AddPaymentToolStripMenuItem"
        Me.AddPaymentToolStripMenuItem.Size = New System.Drawing.Size(257, 34)
        Me.AddPaymentToolStripMenuItem.Text = "Add Payment"
        '
        'PaymentManagerToolStripMenuItem
        '
        Me.PaymentManagerToolStripMenuItem.Name = "PaymentManagerToolStripMenuItem"
        Me.PaymentManagerToolStripMenuItem.Size = New System.Drawing.Size(257, 34)
        Me.PaymentManagerToolStripMenuItem.Text = "Payment Manager"
        '
        'HelpToolStripMenuItem
        '
        Me.HelpToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.AboutToolStripMenuItem})
        Me.HelpToolStripMenuItem.Name = "HelpToolStripMenuItem"
        Me.HelpToolStripMenuItem.Size = New System.Drawing.Size(65, 29)
        Me.HelpToolStripMenuItem.Text = "Help"
        '
        'AboutToolStripMenuItem
        '
        Me.AboutToolStripMenuItem.Name = "AboutToolStripMenuItem"
        Me.AboutToolStripMenuItem.Size = New System.Drawing.Size(164, 34)
        Me.AboutToolStripMenuItem.Text = "About"
        '
        'SettingsToolStripMenuItem
        '
        Me.SettingsToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ThemeToolStripMenuItem})
        Me.SettingsToolStripMenuItem.Name = "SettingsToolStripMenuItem"
        Me.SettingsToolStripMenuItem.Size = New System.Drawing.Size(92, 29)
        Me.SettingsToolStripMenuItem.Text = "Settings"
        '
        'ThemeToolStripMenuItem
        '
        Me.ThemeToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuDarkTheme, Me.mnuLightTheme})
        Me.ThemeToolStripMenuItem.Name = "ThemeToolStripMenuItem"
        Me.ThemeToolStripMenuItem.Size = New System.Drawing.Size(270, 34)
        Me.ThemeToolStripMenuItem.Text = "Theme"
        '
        'mnuDarkTheme
        '
        Me.mnuDarkTheme.Name = "mnuDarkTheme"
        Me.mnuDarkTheme.Size = New System.Drawing.Size(270, 34)
        Me.mnuDarkTheme.Text = "Dark"
        '
        'mnuLightTheme
        '
        Me.mnuLightTheme.Name = "mnuLightTheme"
        Me.mnuLightTheme.Size = New System.Drawing.Size(270, 34)
        Me.mnuLightTheme.Text = "Light"
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), System.Drawing.Image)
        Me.PictureBox1.Location = New System.Drawing.Point(640, 48)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(457, 88)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 2
        Me.PictureBox1.TabStop = False
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.lblPaid)
        Me.GroupBox1.Controls.Add(Me.lblCompleted)
        Me.GroupBox1.Controls.Add(Me.lblWorking)
        Me.GroupBox1.Controls.Add(Me.lblPending)
        Me.GroupBox1.Controls.Add(Me.Label4)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Font = New System.Drawing.Font("Poppins", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox1.Location = New System.Drawing.Point(56, 168)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(640, 688)
        Me.GroupBox1.TabIndex = 3
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Project Overview"
        '
        'lblPaid
        '
        Me.lblPaid.AutoSize = True
        Me.lblPaid.Location = New System.Drawing.Point(544, 120)
        Me.lblPaid.Name = "lblPaid"
        Me.lblPaid.Size = New System.Drawing.Size(72, 42)
        Me.lblPaid.TabIndex = 7
        Me.lblPaid.Text = "Paid"
        '
        'lblCompleted
        '
        Me.lblCompleted.AutoSize = True
        Me.lblCompleted.Location = New System.Drawing.Point(336, 120)
        Me.lblCompleted.Name = "lblCompleted"
        Me.lblCompleted.Size = New System.Drawing.Size(155, 42)
        Me.lblCompleted.TabIndex = 6
        Me.lblCompleted.Text = "Completed"
        '
        'lblWorking
        '
        Me.lblWorking.AutoSize = True
        Me.lblWorking.Location = New System.Drawing.Point(176, 120)
        Me.lblWorking.Name = "lblWorking"
        Me.lblWorking.Size = New System.Drawing.Size(122, 42)
        Me.lblWorking.TabIndex = 5
        Me.lblWorking.Text = "Working"
        '
        'lblPending
        '
        Me.lblPending.AutoSize = True
        Me.lblPending.Location = New System.Drawing.Point(24, 120)
        Me.lblPending.Name = "lblPending"
        Me.lblPending.Size = New System.Drawing.Size(119, 42)
        Me.lblPending.TabIndex = 4
        Me.lblPending.Text = "Pending"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(544, 56)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(72, 42)
        Me.Label4.TabIndex = 3
        Me.Label4.Text = "Paid"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(336, 56)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(155, 42)
        Me.Label3.TabIndex = 2
        Me.Label3.Text = "Completed"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(176, 56)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(122, 42)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Working"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(24, 56)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(119, 42)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Pending"
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.lblTotalAmount)
        Me.GroupBox2.Controls.Add(Me.lblReceivedAmount)
        Me.GroupBox2.Controls.Add(Me.lblPendingPayment)
        Me.GroupBox2.Controls.Add(Me.Label10)
        Me.GroupBox2.Controls.Add(Me.Label11)
        Me.GroupBox2.Controls.Add(Me.Label12)
        Me.GroupBox2.Font = New System.Drawing.Font("Poppins", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox2.Location = New System.Drawing.Point(720, 168)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(640, 216)
        Me.GroupBox2.TabIndex = 8
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Account Overview"
        '
        'lblTotalAmount
        '
        Me.lblTotalAmount.AutoSize = True
        Me.lblTotalAmount.Location = New System.Drawing.Point(408, 120)
        Me.lblTotalAmount.Name = "lblTotalAmount"
        Me.lblTotalAmount.Size = New System.Drawing.Size(155, 42)
        Me.lblTotalAmount.TabIndex = 6
        Me.lblTotalAmount.Text = "Completed"
        '
        'lblReceivedAmount
        '
        Me.lblReceivedAmount.AutoSize = True
        Me.lblReceivedAmount.Location = New System.Drawing.Point(224, 120)
        Me.lblReceivedAmount.Name = "lblReceivedAmount"
        Me.lblReceivedAmount.Size = New System.Drawing.Size(122, 42)
        Me.lblReceivedAmount.TabIndex = 5
        Me.lblReceivedAmount.Text = "Working"
        '
        'lblPendingPayment
        '
        Me.lblPendingPayment.AutoSize = True
        Me.lblPendingPayment.Location = New System.Drawing.Point(24, 120)
        Me.lblPendingPayment.Name = "lblPendingPayment"
        Me.lblPendingPayment.Size = New System.Drawing.Size(119, 42)
        Me.lblPendingPayment.TabIndex = 4
        Me.lblPendingPayment.Text = "Pending"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(440, 56)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(80, 42)
        Me.Label10.TabIndex = 2
        Me.Label10.Text = "Total"
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Location = New System.Drawing.Point(224, 56)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(132, 42)
        Me.Label11.TabIndex = 1
        Me.Label11.Text = "Recieved"
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Location = New System.Drawing.Point(24, 56)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(124, 42)
        Me.Label12.TabIndex = 0
        Me.Label12.Text = "Pending "
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.lblDay)
        Me.GroupBox3.Controls.Add(Me.lblYear)
        Me.GroupBox3.Controls.Add(Me.lblDate)
        Me.GroupBox3.Font = New System.Drawing.Font("Poppins", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox3.Location = New System.Drawing.Point(1440, 168)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(360, 280)
        Me.GroupBox3.TabIndex = 9
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "Today"
        '
        'lblDay
        '
        Me.lblDay.AutoSize = True
        Me.lblDay.Font = New System.Drawing.Font("Poppins", 20.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDay.Location = New System.Drawing.Point(96, 48)
        Me.lblDay.Name = "lblDay"
        Me.lblDay.Size = New System.Drawing.Size(160, 70)
        Me.lblDay.TabIndex = 5
        Me.lblDay.Text = "Friday"
        '
        'lblYear
        '
        Me.lblYear.AutoSize = True
        Me.lblYear.Font = New System.Drawing.Font("Poppins", 20.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblYear.Location = New System.Drawing.Point(104, 192)
        Me.lblYear.Name = "lblYear"
        Me.lblYear.Size = New System.Drawing.Size(127, 70)
        Me.lblYear.TabIndex = 4
        Me.lblYear.Text = "2026"
        '
        'lblDate
        '
        Me.lblDate.AutoSize = True
        Me.lblDate.Font = New System.Drawing.Font("Poppins", 20.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDate.Location = New System.Drawing.Point(88, 120)
        Me.lblDate.Name = "lblDate"
        Me.lblDate.Size = New System.Drawing.Size(161, 70)
        Me.lblDate.TabIndex = 0
        Me.lblDate.Text = "01 JAN"
        '
        'dgvDashboardProjects
        '
        Me.dgvDashboardProjects.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvDashboardProjects.Location = New System.Drawing.Point(720, 400)
        Me.dgvDashboardProjects.Name = "dgvDashboardProjects"
        Me.dgvDashboardProjects.RowHeadersWidth = 62
        Me.dgvDashboardProjects.RowTemplate.Height = 28
        Me.dgvDashboardProjects.Size = New System.Drawing.Size(608, 848)
        Me.dgvDashboardProjects.TabIndex = 10
        '
        'GroupBox4
        '
        Me.GroupBox4.Controls.Add(Me.lblWalkthrough)
        Me.GroupBox4.Controls.Add(Me.lblInterior)
        Me.GroupBox4.Controls.Add(Me.lblRenderOnly)
        Me.GroupBox4.Controls.Add(Me.Label6)
        Me.GroupBox4.Controls.Add(Me.Label7)
        Me.GroupBox4.Controls.Add(Me.lblExterior)
        Me.GroupBox4.Controls.Add(Me.Interior)
        Me.GroupBox4.Controls.Add(Me.Label13)
        Me.GroupBox4.Font = New System.Drawing.Font("Poppins", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox4.Location = New System.Drawing.Point(1344, 480)
        Me.GroupBox4.Name = "GroupBox4"
        Me.GroupBox4.Size = New System.Drawing.Size(480, 296)
        Me.GroupBox4.TabIndex = 9
        Me.GroupBox4.TabStop = False
        Me.GroupBox4.Text = "Overview"
        '
        'lblWalkthrough
        '
        Me.lblWalkthrough.AutoSize = True
        Me.lblWalkthrough.Location = New System.Drawing.Point(360, 248)
        Me.lblWalkthrough.Name = "lblWalkthrough"
        Me.lblWalkthrough.Size = New System.Drawing.Size(34, 42)
        Me.lblWalkthrough.TabIndex = 8
        Me.lblWalkthrough.Text = "0"
        '
        'lblInterior
        '
        Me.lblInterior.AutoSize = True
        Me.lblInterior.Location = New System.Drawing.Point(360, 184)
        Me.lblInterior.Name = "lblInterior"
        Me.lblInterior.Size = New System.Drawing.Size(34, 42)
        Me.lblInterior.TabIndex = 7
        Me.lblInterior.Text = "0"
        '
        'lblRenderOnly
        '
        Me.lblRenderOnly.AutoSize = True
        Me.lblRenderOnly.Location = New System.Drawing.Point(360, 120)
        Me.lblRenderOnly.Name = "lblRenderOnly"
        Me.lblRenderOnly.Size = New System.Drawing.Size(34, 42)
        Me.lblRenderOnly.TabIndex = 6
        Me.lblRenderOnly.Text = "0"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(32, 240)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(180, 42)
        Me.Label6.TabIndex = 5
        Me.Label6.Text = "Walkthrough"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(24, 120)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(164, 42)
        Me.Label7.TabIndex = 4
        Me.Label7.Text = "Render only"
        '
        'lblExterior
        '
        Me.lblExterior.AutoSize = True
        Me.lblExterior.Location = New System.Drawing.Point(360, 56)
        Me.lblExterior.Name = "lblExterior"
        Me.lblExterior.Size = New System.Drawing.Size(34, 42)
        Me.lblExterior.TabIndex = 2
        Me.lblExterior.Text = "0"
        '
        'Interior
        '
        Me.Interior.AutoSize = True
        Me.Interior.Location = New System.Drawing.Point(32, 184)
        Me.Interior.Name = "Interior"
        Me.Interior.Size = New System.Drawing.Size(108, 42)
        Me.Interior.TabIndex = 1
        Me.Interior.Text = "Interior"
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Location = New System.Drawing.Point(16, 56)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(284, 42)
        Me.Label13.TabIndex = 0
        Me.Label13.Text = "Extreior Model & render"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(1664, 40)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(170, 20)
        Me.Label5.TabIndex = 11
        Me.Label5.Text = "(c) Isometrix 3D Studio"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Poppins SemiBold", 8.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.Location = New System.Drawing.Point(1656, 64)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(181, 28)
        Me.Label8.TabIndex = 12
        Me.Label8.Text = "Suraj Kailas Tanpure"
        '
        'chartProjectStatus
        '
        Me.chartProjectStatus.BackColor = System.Drawing.Color.Transparent
        Me.chartProjectStatus.BorderlineColor = System.Drawing.Color.Transparent
        ChartArea2.BackColor = System.Drawing.Color.Transparent
        ChartArea2.BackSecondaryColor = System.Drawing.Color.Transparent
        ChartArea2.BorderColor = System.Drawing.Color.Transparent
        ChartArea2.Name = "ChartArea1"
        Me.chartProjectStatus.ChartAreas.Add(ChartArea2)
        Legend2.Name = "Legend1"
        Me.chartProjectStatus.Legends.Add(Legend2)
        Me.chartProjectStatus.Location = New System.Drawing.Point(64, 392)
        Me.chartProjectStatus.Name = "chartProjectStatus"
        Series2.ChartArea = "ChartArea1"
        Series2.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie
        Series2.IsValueShownAsLabel = True
        Series2.Legend = "Legend1"
        Series2.Name = "StatusSeries"
        Me.chartProjectStatus.Series.Add(Series2)
        Me.chartProjectStatus.Size = New System.Drawing.Size(624, 456)
        Me.chartProjectStatus.TabIndex = 13
        Me.chartProjectStatus.Text = "Chart1"
        '
        'GroupBox5
        '
        Me.GroupBox5.Controls.Add(Me.lblPendingPayments)
        Me.GroupBox5.Controls.Add(Me.lblUpcomingDeadlines)
        Me.GroupBox5.Controls.Add(Me.lblOverdueProjects)
        Me.GroupBox5.Font = New System.Drawing.Font("Poppins", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox5.Location = New System.Drawing.Point(1344, 800)
        Me.GroupBox5.Name = "GroupBox5"
        Me.GroupBox5.Size = New System.Drawing.Size(480, 240)
        Me.GroupBox5.TabIndex = 10
        Me.GroupBox5.TabStop = False
        Me.GroupBox5.Text = "Alerts"
        '
        'lblPendingPayments
        '
        Me.lblPendingPayments.AutoSize = True
        Me.lblPendingPayments.ForeColor = System.Drawing.Color.DarkOrange
        Me.lblPendingPayments.Location = New System.Drawing.Point(15, 120)
        Me.lblPendingPayments.Name = "lblPendingPayments"
        Me.lblPendingPayments.Size = New System.Drawing.Size(318, 42)
        Me.lblPendingPayments.TabIndex = 4
        Me.lblPendingPayments.Text = "Pending Payments: Rs. 0"
        '
        'lblUpcomingDeadlines
        '
        Me.lblUpcomingDeadlines.AutoSize = True
        Me.lblUpcomingDeadlines.ForeColor = System.Drawing.Color.Gold
        Me.lblUpcomingDeadlines.Location = New System.Drawing.Point(17, 185)
        Me.lblUpcomingDeadlines.Name = "lblUpcomingDeadlines"
        Me.lblUpcomingDeadlines.Size = New System.Drawing.Size(300, 42)
        Me.lblUpcomingDeadlines.TabIndex = 1
        Me.lblUpcomingDeadlines.Text = "Upcoming Deadlines: 0"
        '
        'lblOverdueProjects
        '
        Me.lblOverdueProjects.AutoSize = True
        Me.lblOverdueProjects.ForeColor = System.Drawing.Color.OrangeRed
        Me.lblOverdueProjects.Location = New System.Drawing.Point(16, 56)
        Me.lblOverdueProjects.Name = "lblOverdueProjects"
        Me.lblOverdueProjects.Size = New System.Drawing.Size(257, 42)
        Me.lblOverdueProjects.TabIndex = 0
        Me.lblOverdueProjects.Text = "Overdue Projects: 0"
        '
        'tmrAlertPulse
        '
        Me.tmrAlertPulse.Interval = 80
        '
        'FrmDashboard
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1848, 1342)
        Me.Controls.Add(Me.GroupBox5)
        Me.Controls.Add(Me.chartProjectStatus)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.GroupBox4)
        Me.Controls.Add(Me.dgvDashboardProjects)
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.MenuStrip1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MainMenuStrip = Me.MenuStrip1
        Me.Name = "FrmDashboard"
        Me.Text = "Isometrix 3D - Dashboard"
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        CType(Me.dgvDashboardProjects, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox4.ResumeLayout(False)
        Me.GroupBox4.PerformLayout()
        CType(Me.chartProjectStatus, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox5.ResumeLayout(False)
        Me.GroupBox5.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents FileToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ExitToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents MastersToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ClientsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ProjectsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ReportsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ReportsToolStripMenuItem1 As ToolStripMenuItem
    Friend WithEvents HelpToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents AboutToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents lblPaid As Label
    Friend WithEvents lblCompleted As Label
    Friend WithEvents lblWorking As Label
    Friend WithEvents lblPending As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents lblTotalAmount As Label
    Friend WithEvents lblReceivedAmount As Label
    Friend WithEvents lblPendingPayment As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents lblYear As Label
    Friend WithEvents lblDate As Label
    Friend WithEvents lblDay As Label
    Friend WithEvents dgvDashboardProjects As DataGridView
    Friend WithEvents GroupBox4 As GroupBox
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents lblExterior As Label
    Friend WithEvents Interior As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents lblWalkthrough As Label
    Friend WithEvents lblInterior As Label
    Friend WithEvents lblRenderOnly As Label
    Friend WithEvents ClientStatementToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents PaymentsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents AddPaymentToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents PaymentManagerToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents mnuBackup As ToolStripMenuItem
    Friend WithEvents mnuRestore As ToolStripMenuItem
    Friend WithEvents mnuReset As ToolStripMenuItem
    Friend WithEvents SettingsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ThemeToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents mnuDarkTheme As ToolStripMenuItem
    Friend WithEvents mnuLightTheme As ToolStripMenuItem
    Friend WithEvents Timer As Timer
    Friend WithEvents Label5 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents chartProjectStatus As DataVisualization.Charting.Chart
    Friend WithEvents GroupBox5 As GroupBox
    Friend WithEvents lblPendingPayments As Label
    Friend WithEvents lblUpcomingDeadlines As Label
    Friend WithEvents lblOverdueProjects As Label
    Friend WithEvents tmrAlertPulse As Timer
End Class
