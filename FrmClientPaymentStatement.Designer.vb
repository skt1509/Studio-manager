<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmClientPaymentStatement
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmClientPaymentStatement))
        Me.dgvPayments = New System.Windows.Forms.DataGridView()
        Me.btnLoad = New System.Windows.Forms.Button()
        Me.cmbClient = New System.Windows.Forms.ComboBox()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.lblBalanceDue = New System.Windows.Forms.Label()
        Me.lblProjectAmount = New System.Windows.Forms.Label()
        Me.lblTotalReceived = New System.Windows.Forms.Label()
        Me.dtFrom = New System.Windows.Forms.DateTimePicker()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.dtTo = New System.Windows.Forms.DateTimePicker()
        Me.cmbMode = New System.Windows.Forms.ComboBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.btnApplyFilter = New System.Windows.Forms.Button()
        Me.lblClientName = New System.Windows.Forms.Label()
        Me.lblClientPhone = New System.Windows.Forms.Label()
        Me.lblClientEmail = New System.Windows.Forms.Label()
        Me.btnExportPDF = New System.Windows.Forms.Button()
        CType(Me.dgvPayments, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'dgvPayments
        '
        Me.dgvPayments.AllowUserToAddRows = False
        Me.dgvPayments.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvPayments.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvPayments.Location = New System.Drawing.Point(26, 276)
        Me.dgvPayments.Name = "dgvPayments"
        Me.dgvPayments.ReadOnly = True
        Me.dgvPayments.RowHeadersWidth = 62
        Me.dgvPayments.RowTemplate.Height = 28
        Me.dgvPayments.Size = New System.Drawing.Size(1800, 1040)
        Me.dgvPayments.TabIndex = 18
        '
        'btnLoad
        '
        Me.btnLoad.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnLoad.Font = New System.Drawing.Font("Poppins SemiBold", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnLoad.Location = New System.Drawing.Point(584, 160)
        Me.btnLoad.Name = "btnLoad"
        Me.btnLoad.Size = New System.Drawing.Size(88, 48)
        Me.btnLoad.TabIndex = 17
        Me.btnLoad.Text = "Load"
        Me.btnLoad.UseVisualStyleBackColor = True
        '
        'cmbClient
        '
        Me.cmbClient.FormattingEnabled = True
        Me.cmbClient.Location = New System.Drawing.Point(234, 172)
        Me.cmbClient.Name = "cmbClient"
        Me.cmbClient.Size = New System.Drawing.Size(328, 28)
        Me.cmbClient.TabIndex = 16
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), System.Drawing.Image)
        Me.PictureBox1.Location = New System.Drawing.Point(34, 28)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(457, 88)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 15
        Me.PictureBox1.TabStop = False
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Poppins", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(42, 164)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(170, 42)
        Me.Label2.TabIndex = 14
        Me.Label2.Text = "Client Name"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Poppins", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(1208, 168)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(199, 42)
        Me.Label1.TabIndex = 19
        Me.Label1.Text = "Total Recieved"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Poppins", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(1432, 168)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(210, 42)
        Me.Label3.TabIndex = 20
        Me.Label3.Text = "Project Amount"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Poppins", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(1656, 168)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(172, 42)
        Me.Label4.TabIndex = 21
        Me.Label4.Text = "Balance Due"
        '
        'lblBalanceDue
        '
        Me.lblBalanceDue.AutoSize = True
        Me.lblBalanceDue.Font = New System.Drawing.Font("Poppins", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblBalanceDue.Location = New System.Drawing.Point(1656, 216)
        Me.lblBalanceDue.Name = "lblBalanceDue"
        Me.lblBalanceDue.Size = New System.Drawing.Size(172, 42)
        Me.lblBalanceDue.TabIndex = 24
        Me.lblBalanceDue.Text = "Balance Due"
        '
        'lblProjectAmount
        '
        Me.lblProjectAmount.AutoSize = True
        Me.lblProjectAmount.Font = New System.Drawing.Font("Poppins", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblProjectAmount.Location = New System.Drawing.Point(1432, 216)
        Me.lblProjectAmount.Name = "lblProjectAmount"
        Me.lblProjectAmount.Size = New System.Drawing.Size(210, 42)
        Me.lblProjectAmount.TabIndex = 23
        Me.lblProjectAmount.Text = "Project Amount"
        '
        'lblTotalReceived
        '
        Me.lblTotalReceived.AutoSize = True
        Me.lblTotalReceived.Font = New System.Drawing.Font("Poppins", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotalReceived.Location = New System.Drawing.Point(1208, 216)
        Me.lblTotalReceived.Name = "lblTotalReceived"
        Me.lblTotalReceived.Size = New System.Drawing.Size(199, 42)
        Me.lblTotalReceived.TabIndex = 22
        Me.lblTotalReceived.Text = "Total Recieved"
        '
        'dtFrom
        '
        Me.dtFrom.Location = New System.Drawing.Point(120, 224)
        Me.dtFrom.Name = "dtFrom"
        Me.dtFrom.Size = New System.Drawing.Size(200, 26)
        Me.dtFrom.TabIndex = 25
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(56, 224)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(46, 20)
        Me.Label5.TabIndex = 26
        Me.Label5.Text = "From"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(336, 224)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(27, 20)
        Me.Label6.TabIndex = 28
        Me.Label6.Text = "To"
        '
        'dtTo
        '
        Me.dtTo.Location = New System.Drawing.Point(368, 224)
        Me.dtTo.Name = "dtTo"
        Me.dtTo.Size = New System.Drawing.Size(200, 26)
        Me.dtTo.TabIndex = 27
        '
        'cmbMode
        '
        Me.cmbMode.FormattingEnabled = True
        Me.cmbMode.Location = New System.Drawing.Point(664, 232)
        Me.cmbMode.Name = "cmbMode"
        Me.cmbMode.Size = New System.Drawing.Size(120, 28)
        Me.cmbMode.TabIndex = 29
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(608, 232)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(49, 20)
        Me.Label7.TabIndex = 30
        Me.Label7.Text = "Mode"
        '
        'btnApplyFilter
        '
        Me.btnApplyFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnApplyFilter.Font = New System.Drawing.Font("Poppins SemiBold", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnApplyFilter.Location = New System.Drawing.Point(800, 216)
        Me.btnApplyFilter.Name = "btnApplyFilter"
        Me.btnApplyFilter.Size = New System.Drawing.Size(88, 48)
        Me.btnApplyFilter.TabIndex = 31
        Me.btnApplyFilter.Text = "Filter"
        Me.btnApplyFilter.UseVisualStyleBackColor = True
        '
        'lblClientName
        '
        Me.lblClientName.AutoSize = True
        Me.lblClientName.Font = New System.Drawing.Font("Poppins", 12.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblClientName.Location = New System.Drawing.Point(1576, 24)
        Me.lblClientName.Name = "lblClientName"
        Me.lblClientName.Size = New System.Drawing.Size(171, 42)
        Me.lblClientName.TabIndex = 32
        Me.lblClientName.Text = "Client Name"
        '
        'lblClientPhone
        '
        Me.lblClientPhone.AutoSize = True
        Me.lblClientPhone.Font = New System.Drawing.Font("Poppins Medium", 10.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblClientPhone.Location = New System.Drawing.Point(1584, 64)
        Me.lblClientPhone.Name = "lblClientPhone"
        Me.lblClientPhone.Size = New System.Drawing.Size(150, 36)
        Me.lblClientPhone.TabIndex = 33
        Me.lblClientPhone.Text = "Client Name"
        '
        'lblClientEmail
        '
        Me.lblClientEmail.AutoSize = True
        Me.lblClientEmail.Font = New System.Drawing.Font("Poppins Medium", 10.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblClientEmail.Location = New System.Drawing.Point(1584, 96)
        Me.lblClientEmail.Name = "lblClientEmail"
        Me.lblClientEmail.Size = New System.Drawing.Size(150, 36)
        Me.lblClientEmail.TabIndex = 34
        Me.lblClientEmail.Text = "Client Name"
        '
        'btnExportPDF
        '
        Me.btnExportPDF.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnExportPDF.Font = New System.Drawing.Font("Poppins SemiBold", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnExportPDF.Location = New System.Drawing.Point(912, 216)
        Me.btnExportPDF.Name = "btnExportPDF"
        Me.btnExportPDF.Size = New System.Drawing.Size(232, 48)
        Me.btnExportPDF.TabIndex = 35
        Me.btnExportPDF.Text = "Export To PDF"
        Me.btnExportPDF.UseVisualStyleBackColor = True
        '
        'FrmClientPaymentStatement
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1852, 1345)
        Me.Controls.Add(Me.btnExportPDF)
        Me.Controls.Add(Me.lblClientEmail)
        Me.Controls.Add(Me.lblClientPhone)
        Me.Controls.Add(Me.lblClientName)
        Me.Controls.Add(Me.btnApplyFilter)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.cmbMode)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.dtTo)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.dtFrom)
        Me.Controls.Add(Me.lblBalanceDue)
        Me.Controls.Add(Me.lblProjectAmount)
        Me.Controls.Add(Me.lblTotalReceived)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.dgvPayments)
        Me.Controls.Add(Me.btnLoad)
        Me.Controls.Add(Me.cmbClient)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.Label2)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "FrmClientPaymentStatement"
        Me.Text = "Isometrix 3D - Client Payment Statement"
        CType(Me.dgvPayments, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents dgvPayments As DataGridView
    Friend WithEvents btnLoad As Button
    Friend WithEvents cmbClient As ComboBox
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents lblBalanceDue As Label
    Friend WithEvents lblProjectAmount As Label
    Friend WithEvents lblTotalReceived As Label
    Friend WithEvents dtFrom As DateTimePicker
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents dtTo As DateTimePicker
    Friend WithEvents cmbMode As ComboBox
    Friend WithEvents Label7 As Label
    Friend WithEvents btnApplyFilter As Button
    Friend WithEvents lblClientName As Label
    Friend WithEvents lblClientPhone As Label
    Friend WithEvents lblClientEmail As Label
    Friend WithEvents btnExportPDF As Button
End Class
