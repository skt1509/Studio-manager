<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmProjects
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmProjects))
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.btnDelete = New System.Windows.Forms.Button()
        Me.btnUpdate = New System.Windows.Forms.Button()
        Me.btnAdd = New System.Windows.Forms.Button()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.txtColors = New System.Windows.Forms.TextBox()
        Me.lblDue = New System.Windows.Forms.Label()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.cmbMode = New System.Windows.Forms.ComboBox()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.txtReceived = New System.Windows.Forms.TextBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.txtAmount = New System.Windows.Forms.TextBox()
        Me.dtSubmission = New System.Windows.Forms.DateTimePicker()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.dtDeadline = New System.Windows.Forms.DateTimePicker()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.dtStart = New System.Windows.Forms.DateTimePicker()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.cmbStatus = New System.Windows.Forms.ComboBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.cmbRenderer = New System.Windows.Forms.ComboBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.cmbSoftware = New System.Windows.Forms.ComboBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.cmbProjectType = New System.Windows.Forms.ComboBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.cmbClient = New System.Windows.Forms.ComboBox()
        Me.txtProjectName = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.dgvProjects = New System.Windows.Forms.DataGridView()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.txtSearch = New System.Windows.Forms.TextBox()
        Me.btnSearch = New System.Windows.Forms.Button()
        Me.Label16 = New System.Windows.Forms.Label()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        CType(Me.dgvProjects, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), System.Drawing.Image)
        Me.PictureBox1.Location = New System.Drawing.Point(8, 8)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(457, 88)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 1
        Me.PictureBox1.TabStop = False
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.Label16)
        Me.GroupBox1.Controls.Add(Me.btnClear)
        Me.GroupBox1.Controls.Add(Me.btnDelete)
        Me.GroupBox1.Controls.Add(Me.btnUpdate)
        Me.GroupBox1.Controls.Add(Me.btnAdd)
        Me.GroupBox1.Controls.Add(Me.Label14)
        Me.GroupBox1.Controls.Add(Me.txtColors)
        Me.GroupBox1.Controls.Add(Me.lblDue)
        Me.GroupBox1.Controls.Add(Me.Label13)
        Me.GroupBox1.Controls.Add(Me.cmbMode)
        Me.GroupBox1.Controls.Add(Me.Label12)
        Me.GroupBox1.Controls.Add(Me.Label11)
        Me.GroupBox1.Controls.Add(Me.txtReceived)
        Me.GroupBox1.Controls.Add(Me.Label10)
        Me.GroupBox1.Controls.Add(Me.txtAmount)
        Me.GroupBox1.Controls.Add(Me.dtSubmission)
        Me.GroupBox1.Controls.Add(Me.Label9)
        Me.GroupBox1.Controls.Add(Me.dtDeadline)
        Me.GroupBox1.Controls.Add(Me.Label8)
        Me.GroupBox1.Controls.Add(Me.dtStart)
        Me.GroupBox1.Controls.Add(Me.Label7)
        Me.GroupBox1.Controls.Add(Me.cmbStatus)
        Me.GroupBox1.Controls.Add(Me.Label6)
        Me.GroupBox1.Controls.Add(Me.cmbRenderer)
        Me.GroupBox1.Controls.Add(Me.Label5)
        Me.GroupBox1.Controls.Add(Me.cmbSoftware)
        Me.GroupBox1.Controls.Add(Me.Label4)
        Me.GroupBox1.Controls.Add(Me.cmbProjectType)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.cmbClient)
        Me.GroupBox1.Controls.Add(Me.txtProjectName)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Font = New System.Drawing.Font("Poppins", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox1.Location = New System.Drawing.Point(16, 120)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(1816, 400)
        Me.GroupBox1.TabIndex = 2
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Add Project"
        '
        'btnClear
        '
        Me.btnClear.FlatAppearance.BorderSize = 0
        Me.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnClear.Location = New System.Drawing.Point(1568, 248)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(155, 48)
        Me.btnClear.TabIndex = 31
        Me.btnClear.Text = "Clear"
        Me.btnClear.UseVisualStyleBackColor = True
        '
        'btnDelete
        '
        Me.btnDelete.FlatAppearance.BorderSize = 0
        Me.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnDelete.Location = New System.Drawing.Point(1568, 184)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(155, 48)
        Me.btnDelete.TabIndex = 30
        Me.btnDelete.Text = "Delete"
        Me.btnDelete.UseVisualStyleBackColor = True
        '
        'btnUpdate
        '
        Me.btnUpdate.FlatAppearance.BorderSize = 0
        Me.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnUpdate.Location = New System.Drawing.Point(1568, 120)
        Me.btnUpdate.Name = "btnUpdate"
        Me.btnUpdate.Size = New System.Drawing.Size(155, 48)
        Me.btnUpdate.TabIndex = 29
        Me.btnUpdate.Text = "Update"
        Me.btnUpdate.UseVisualStyleBackColor = True
        '
        'btnAdd
        '
        Me.btnAdd.FlatAppearance.BorderSize = 0
        Me.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnAdd.Location = New System.Drawing.Point(1568, 56)
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New System.Drawing.Size(155, 48)
        Me.btnAdd.TabIndex = 28
        Me.btnAdd.Text = "Save"
        Me.btnAdd.UseVisualStyleBackColor = True
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Font = New System.Drawing.Font("Poppins", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label14.Location = New System.Drawing.Point(56, 328)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(82, 36)
        Me.Label14.TabIndex = 27
        Me.Label14.Text = "Colors"
        '
        'txtColors
        '
        Me.txtColors.Font = New System.Drawing.Font("Poppins", 10.0!, System.Drawing.FontStyle.Italic)
        Me.txtColors.Location = New System.Drawing.Point(152, 320)
        Me.txtColors.Multiline = True
        Me.txtColors.Name = "txtColors"
        Me.txtColors.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtColors.Size = New System.Drawing.Size(832, 64)
        Me.txtColors.TabIndex = 26
        '
        'lblDue
        '
        Me.lblDue.AutoSize = True
        Me.lblDue.Font = New System.Drawing.Font("Poppins", 15.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDue.ForeColor = System.Drawing.Color.OrangeRed
        Me.lblDue.Location = New System.Drawing.Point(1312, 328)
        Me.lblDue.Name = "lblDue"
        Me.lblDue.Size = New System.Drawing.Size(43, 53)
        Me.lblDue.TabIndex = 25
        Me.lblDue.Text = "0"
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Font = New System.Drawing.Font("Poppins", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label13.Location = New System.Drawing.Point(1112, 336)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(55, 36)
        Me.Label13.TabIndex = 24
        Me.Label13.Text = "Due"
        '
        'cmbMode
        '
        Me.cmbMode.Font = New System.Drawing.Font("Poppins", 10.0!, System.Drawing.FontStyle.Italic)
        Me.cmbMode.FormattingEnabled = True
        Me.cmbMode.Location = New System.Drawing.Point(1216, 264)
        Me.cmbMode.Name = "cmbMode"
        Me.cmbMode.Size = New System.Drawing.Size(296, 44)
        Me.cmbMode.TabIndex = 23
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Font = New System.Drawing.Font("Poppins", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label12.Location = New System.Drawing.Point(1112, 272)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(72, 36)
        Me.Label12.TabIndex = 22
        Me.Label12.Text = "Mode"
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Poppins", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.Location = New System.Drawing.Point(512, 264)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(109, 36)
        Me.Label11.TabIndex = 21
        Me.Label11.Text = "Recieved"
        '
        'txtReceived
        '
        Me.txtReceived.Font = New System.Drawing.Font("Poppins", 10.0!, System.Drawing.FontStyle.Italic)
        Me.txtReceived.Location = New System.Drawing.Point(664, 264)
        Me.txtReceived.Name = "txtReceived"
        Me.txtReceived.Size = New System.Drawing.Size(320, 37)
        Me.txtReceived.TabIndex = 20
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Poppins", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.Location = New System.Drawing.Point(48, 256)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(98, 36)
        Me.Label10.TabIndex = 19
        Me.Label10.Text = "Amount"
        '
        'txtAmount
        '
        Me.txtAmount.Font = New System.Drawing.Font("Poppins", 10.0!, System.Drawing.FontStyle.Italic)
        Me.txtAmount.Location = New System.Drawing.Point(152, 256)
        Me.txtAmount.Name = "txtAmount"
        Me.txtAmount.Size = New System.Drawing.Size(288, 37)
        Me.txtAmount.TabIndex = 18
        '
        'dtSubmission
        '
        Me.dtSubmission.Font = New System.Drawing.Font("Poppins", 10.0!, System.Drawing.FontStyle.Italic)
        Me.dtSubmission.Location = New System.Drawing.Point(1216, 200)
        Me.dtSubmission.Name = "dtSubmission"
        Me.dtSubmission.Size = New System.Drawing.Size(296, 37)
        Me.dtSubmission.TabIndex = 17
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Poppins", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.Location = New System.Drawing.Point(1080, 200)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(135, 36)
        Me.Label9.TabIndex = 16
        Me.Label9.Text = "Submission"
        '
        'dtDeadline
        '
        Me.dtDeadline.Font = New System.Drawing.Font("Poppins", 10.0!, System.Drawing.FontStyle.Italic)
        Me.dtDeadline.Location = New System.Drawing.Point(664, 200)
        Me.dtDeadline.Name = "dtDeadline"
        Me.dtDeadline.Size = New System.Drawing.Size(320, 37)
        Me.dtDeadline.TabIndex = 15
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Poppins", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.Location = New System.Drawing.Point(520, 200)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(107, 36)
        Me.Label8.TabIndex = 14
        Me.Label8.Text = "Deadline"
        '
        'dtStart
        '
        Me.dtStart.Font = New System.Drawing.Font("Poppins", 10.0!, System.Drawing.FontStyle.Italic)
        Me.dtStart.Location = New System.Drawing.Point(152, 192)
        Me.dtStart.Name = "dtStart"
        Me.dtStart.Size = New System.Drawing.Size(296, 37)
        Me.dtStart.TabIndex = 13
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Poppins", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(32, 192)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(119, 36)
        Me.Label7.TabIndex = 12
        Me.Label7.Text = "Start Date"
        '
        'cmbStatus
        '
        Me.cmbStatus.Font = New System.Drawing.Font("Poppins", 10.0!, System.Drawing.FontStyle.Italic)
        Me.cmbStatus.FormattingEnabled = True
        Me.cmbStatus.Location = New System.Drawing.Point(1216, 120)
        Me.cmbStatus.Name = "cmbStatus"
        Me.cmbStatus.Size = New System.Drawing.Size(296, 44)
        Me.cmbStatus.TabIndex = 11
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Poppins", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(1096, 128)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(81, 36)
        Me.Label6.TabIndex = 10
        Me.Label6.Text = "Status"
        '
        'cmbRenderer
        '
        Me.cmbRenderer.Font = New System.Drawing.Font("Poppins", 10.0!, System.Drawing.FontStyle.Italic)
        Me.cmbRenderer.FormattingEnabled = True
        Me.cmbRenderer.Location = New System.Drawing.Point(664, 120)
        Me.cmbRenderer.Name = "cmbRenderer"
        Me.cmbRenderer.Size = New System.Drawing.Size(320, 44)
        Me.cmbRenderer.TabIndex = 9
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Poppins", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(512, 128)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(109, 36)
        Me.Label5.TabIndex = 8
        Me.Label5.Text = "Renderer"
        '
        'cmbSoftware
        '
        Me.cmbSoftware.Font = New System.Drawing.Font("Poppins", 10.0!, System.Drawing.FontStyle.Italic)
        Me.cmbSoftware.FormattingEnabled = True
        Me.cmbSoftware.Location = New System.Drawing.Point(152, 112)
        Me.cmbSoftware.Name = "cmbSoftware"
        Me.cmbSoftware.Size = New System.Drawing.Size(296, 44)
        Me.cmbSoftware.TabIndex = 7
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Poppins", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(48, 120)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(107, 36)
        Me.Label4.TabIndex = 6
        Me.Label4.Text = "Software"
        '
        'cmbProjectType
        '
        Me.cmbProjectType.Font = New System.Drawing.Font("Poppins", 10.0!, System.Drawing.FontStyle.Italic)
        Me.cmbProjectType.FormattingEnabled = True
        Me.cmbProjectType.Location = New System.Drawing.Point(1216, 56)
        Me.cmbProjectType.Name = "cmbProjectType"
        Me.cmbProjectType.Size = New System.Drawing.Size(296, 44)
        Me.cmbProjectType.TabIndex = 5
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Poppins", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(1064, 64)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(142, 36)
        Me.Label3.TabIndex = 4
        Me.Label3.Text = "Project Type"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Poppins", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(496, 56)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(153, 36)
        Me.Label2.TabIndex = 3
        Me.Label2.Text = "Project Name"
        '
        'cmbClient
        '
        Me.cmbClient.Font = New System.Drawing.Font("Poppins", 10.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbClient.FormattingEnabled = True
        Me.cmbClient.Location = New System.Drawing.Point(152, 48)
        Me.cmbClient.Name = "cmbClient"
        Me.cmbClient.Size = New System.Drawing.Size(296, 44)
        Me.cmbClient.TabIndex = 2
        '
        'txtProjectName
        '
        Me.txtProjectName.Font = New System.Drawing.Font("Poppins", 10.0!, System.Drawing.FontStyle.Italic)
        Me.txtProjectName.Location = New System.Drawing.Point(664, 56)
        Me.txtProjectName.Name = "txtProjectName"
        Me.txtProjectName.Size = New System.Drawing.Size(320, 37)
        Me.txtProjectName.TabIndex = 1
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Poppins", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(64, 56)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(75, 36)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Client"
        '
        'dgvProjects
        '
        Me.dgvProjects.AllowUserToAddRows = False
        Me.dgvProjects.AllowUserToDeleteRows = False
        Me.dgvProjects.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvProjects.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvProjects.Location = New System.Drawing.Point(16, 528)
        Me.dgvProjects.MultiSelect = False
        Me.dgvProjects.Name = "dgvProjects"
        Me.dgvProjects.ReadOnly = True
        Me.dgvProjects.RowHeadersWidth = 62
        Me.dgvProjects.RowTemplate.Height = 28
        Me.dgvProjects.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvProjects.Size = New System.Drawing.Size(1816, 792)
        Me.dgvProjects.TabIndex = 3
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Font = New System.Drawing.Font("Poppins", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label15.Location = New System.Drawing.Point(1320, 72)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(87, 36)
        Me.Label15.TabIndex = 33
        Me.Label15.Text = "Search"
        '
        'txtSearch
        '
        Me.txtSearch.Location = New System.Drawing.Point(1424, 80)
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.Size = New System.Drawing.Size(264, 26)
        Me.txtSearch.TabIndex = 32
        '
        'btnSearch
        '
        Me.btnSearch.FlatAppearance.BorderSize = 0
        Me.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSearch.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSearch.Location = New System.Drawing.Point(1696, 72)
        Me.btnSearch.Name = "btnSearch"
        Me.btnSearch.Size = New System.Drawing.Size(120, 32)
        Me.btnSearch.TabIndex = 32
        Me.btnSearch.Text = "Search"
        Me.btnSearch.UseVisualStyleBackColor = True
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Font = New System.Drawing.Font("Poppins", 15.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label16.ForeColor = System.Drawing.Color.OrangeRed
        Me.Label16.Location = New System.Drawing.Point(1216, 328)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(41, 53)
        Me.Label16.TabIndex = 32
        Me.Label16.Text = "₹"
        '
        'FrmProjects
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1841, 1337)
        Me.Controls.Add(Me.btnSearch)
        Me.Controls.Add(Me.txtSearch)
        Me.Controls.Add(Me.Label15)
        Me.Controls.Add(Me.dgvProjects)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.PictureBox1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "FrmProjects"
        Me.Text = "Isometrix 3D - Projects"
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.dgvProjects, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents cmbRenderer As ComboBox
    Friend WithEvents Label5 As Label
    Friend WithEvents cmbSoftware As ComboBox
    Friend WithEvents Label4 As Label
    Friend WithEvents cmbProjectType As ComboBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents cmbClient As ComboBox
    Friend WithEvents txtProjectName As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents cmbMode As ComboBox
    Friend WithEvents Label12 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents txtReceived As TextBox
    Friend WithEvents Label10 As Label
    Friend WithEvents txtAmount As TextBox
    Friend WithEvents dtSubmission As DateTimePicker
    Friend WithEvents Label9 As Label
    Friend WithEvents dtDeadline As DateTimePicker
    Friend WithEvents Label8 As Label
    Friend WithEvents dtStart As DateTimePicker
    Friend WithEvents Label7 As Label
    Friend WithEvents cmbStatus As ComboBox
    Friend WithEvents Label6 As Label
    Friend WithEvents btnClear As Button
    Friend WithEvents btnDelete As Button
    Friend WithEvents btnUpdate As Button
    Friend WithEvents btnAdd As Button
    Friend WithEvents Label14 As Label
    Friend WithEvents txtColors As TextBox
    Friend WithEvents lblDue As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents dgvProjects As DataGridView
    Friend WithEvents Label15 As Label
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents btnSearch As Button
    Friend WithEvents Label16 As Label
End Class
