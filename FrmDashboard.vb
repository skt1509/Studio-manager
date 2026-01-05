Imports System.Data.SQLite
Imports System.IO
Imports System.Windows.Forms.DataVisualization.Charting

Public Class FrmDashboard
    Private pulseStep As Integer = 0
    Private pulseLabel As Label = Nothing

    ' =========================
    ' FORM LOAD
    ' =========================
    Private Sub FrmDashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        ThemeManager.ApplyDarkTheme(Me)
        MenuStrip1.BackColor = ThemeManager.PanelDark
        MenuStrip1.ForeColor = ThemeManager.TextLight

        For Each item As ToolStripMenuItem In MenuStrip1.Items
            item.ForeColor = ThemeManager.TextLight
            item.BackColor = ThemeManager.PanelDark
        Next
        AppState.Dashboard = Me
        Database.InitializeDatabase()
        LoadDashboard()
        LoadProjectStatusChart()
        ShowStartupAlerts()


    End Sub




    ' =========================
    ' MENU NAVIGATION
    ' =========================
    Private Sub ClientsToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ClientsToolStripMenuItem.Click
        Dim f As New FrmClients()
        f.ShowDialog()
    End Sub

    Private Sub ProjectsToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ProjectsToolStripMenuItem.Click
        Dim f As New FrmProjects()
        f.ShowDialog()
    End Sub

    Private Sub ExitToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ExitToolStripMenuItem.Click
        Application.Exit()
    End Sub

    ' =========================
    ' LOAD DASHBOARD
    ' =========================
    Private Sub LoadDashboard()

        Using con = Database.GetConnection()

            ' ---------- PROJECT STATUS COUNTS ----------
            Using cmd As New SQLiteCommand("
                SELECT 
                    SUM(CASE WHEN Status='Pending' THEN 1 ELSE 0 END) AS Pending,
                    SUM(CASE WHEN Status='Working' THEN 1 ELSE 0 END) AS Working,
                    SUM(CASE WHEN Status='Completed' THEN 1 ELSE 0 END) AS Completed,
                    SUM(CASE WHEN Status='Paid' THEN 1 ELSE 0 END) AS Paid
                FROM Projects", con)

                Using rd = cmd.ExecuteReader()
                    If rd.Read() Then
                        lblPending.Text = If(IsDBNull(rd("Pending")), "0", rd("Pending").ToString())
                        lblWorking.Text = If(IsDBNull(rd("Working")), "0", rd("Working").ToString())
                        lblCompleted.Text = If(IsDBNull(rd("Completed")), "0", rd("Completed").ToString())
                        lblPaid.Text = If(IsDBNull(rd("Paid")), "0", rd("Paid").ToString())
                    End If
                End Using
            End Using

            ' ---------- ACCOUNTS ----------
            Using cmd As New SQLiteCommand("
                SELECT 
                    IFNULL(SUM(Amount),0) AS TotalAmount,
                    IFNULL(SUM(Received),0) AS ReceivedAmount
                FROM Projects", con)

                Using rd = cmd.ExecuteReader()
                    If rd.Read() Then
                        Dim totalAmt As Decimal = rd("TotalAmount")
                        Dim received As Decimal = rd("ReceivedAmount")
                        Dim pending As Decimal = totalAmt - received

                        lblTotalAmount.Text = "Rs. " & totalAmt
                        lblReceivedAmount.Text = "Rs. " & received
                        lblPendingPayment.Text = "Rs. " & pending
                    End If
                End Using
            End Using

            ' ---------- PROJECT TYPE OVERVIEW ----------
            Using cmd As New SQLiteCommand("
                SELECT ProjectType, COUNT(*) AS Total
                FROM Projects
                GROUP BY ProjectType", con)

                Using rd = cmd.ExecuteReader()
                    While rd.Read()
                        Select Case rd("ProjectType").ToString()
                            Case "Exterior Modelling & Rendering"
                                lblExterior.Text = rd("Total").ToString()
                            Case "Render Only"
                                lblRenderOnly.Text = rd("Total").ToString()
                            Case "Interior"
                                lblInterior.Text = rd("Total").ToString()
                            Case "Walkthrough"
                                lblWalkthrough.Text = rd("Total").ToString()
                        End Select
                    End While
                End Using
            End Using

        End Using

        ' ---------- COLORS ----------
        lblPendingPayment.ForeColor = Color.Red
        lblReceivedAmount.ForeColor = Color.Gold
        lblTotalAmount.ForeColor = Color.LightGreen

        ' ---------- DATE ----------
        lblDate.Text = DateTime.Now.ToString("dd MMM")
        lblYear.Text = DateTime.Now.Year.ToString()
        lblDay.Text = DateTime.Now.ToString("dddd")

        ' ---------- GRID ----------
        LoadDashboardProjects()
        LoadAlerts()
        StartPulse(lblPending)
        StartPulse(lblWorking)
        StartPulse(lblCompleted)

    End Sub

    ' =========================
    ' LOAD DASHBOARD PROJECTS
    ' =========================
    Private Sub LoadDashboardProjects()

        Using con = Database.GetConnection()

            Dim sql As String = "
                SELECT 
                    c.ClientName,
                    p.ProjectName,
                    p.Deadline,
                    p.Status
                FROM Projects p
                JOIN Clients c ON c.ClientId = p.ClientId
                ORDER BY p.Deadline
                LIMIT 5"

            Dim dt As New DataTable
            Using da As New SQLiteDataAdapter(sql, con)
                da.Fill(dt)
            End Using

            dgvDashboardProjects.AutoGenerateColumns = True
            dgvDashboardProjects.DataSource = dt
            dgvDashboardProjects.ClearSelection()
        End Using

    End Sub

    ' =========================
    ' GRID STATUS COLORS
    ' =========================
    Private Sub dgvDashboardProjects_CellFormatting(
        sender As Object,
        e As DataGridViewCellFormattingEventArgs
    ) Handles dgvDashboardProjects.CellFormatting

        If dgvDashboardProjects.Columns(e.ColumnIndex).Name <> "Status" Then Exit Sub
        If e.Value Is Nothing OrElse IsDBNull(e.Value) Then Exit Sub

        Select Case e.Value.ToString()
            Case "Working"
                e.CellStyle.BackColor = Color.Gold
            Case "Completed"
                e.CellStyle.BackColor = Color.LightGreen
            Case "Pending"
                e.CellStyle.BackColor = Color.Red
                e.CellStyle.ForeColor = Color.White
            Case "Paid"
                e.CellStyle.BackColor = Color.DarkGreen
                e.CellStyle.ForeColor = Color.White
        End Select

    End Sub

    Private Sub ClientStatementToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ClientStatementToolStripMenuItem.Click
        Dim f As New FrmClientPaymentStatement()
        f.ShowDialog()
    End Sub

    Private Sub AddPaymentToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AddPaymentToolStripMenuItem.Click
        Dim f As New FrmAddPayment()
        f.ShowDialog()
    End Sub

    Private Sub PaymentManagerToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles PaymentManagerToolStripMenuItem.Click
        Dim f As New FrmPaymentManager()
        f.ShowDialog()
    End Sub
    Private Sub mnuBackup_Click(sender As Object, e As EventArgs) Handles mnuBackup.Click

        Dim sfd As New SaveFileDialog With {
        .Filter = "SQLite Database (*.db)|*.db",
        .FileName = "studiomanager_backup_" &
                    DateTime.Now.ToString("yyyyMMdd_HHmm") & ".db"
    }

        If sfd.ShowDialog() <> DialogResult.OK Then Exit Sub

        Try
            File.Copy(Database.DbPath, sfd.FileName, True)

            MessageBox.Show(
            "Backup completed successfully",
            "Backup",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information
        )

        Catch ex As Exception
            MessageBox.Show("Backup failed: " & ex.Message)
        End Try

    End Sub
    Private Sub mnuRestore_Click(sender As Object, e As EventArgs) Handles mnuRestore.Click

        Dim ofd As New OpenFileDialog With {
        .Filter = "SQLite Database (*.db)|*.db"
    }

        If ofd.ShowDialog() <> DialogResult.OK Then Exit Sub

        If MessageBox.Show(
        "This will overwrite current data." & vbCrLf &
        "Are you sure you want to continue?",
        "Confirm Restore",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Warning
    ) = DialogResult.No Then Exit Sub

        Try
            ' Release DB file
            GC.Collect()
            GC.WaitForPendingFinalizers()

            File.Copy(ofd.FileName, Database.DbPath, True)

            MessageBox.Show(
            "Restore completed successfully." & vbCrLf &
            "Application will restart now.",
            "Restore",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information
        )

            Application.Restart()

        Catch ex As Exception
            MessageBox.Show("Restore failed: " & ex.Message)
        End Try

    End Sub

    Private Sub mnuReset_Click(sender As Object, e As EventArgs) Handles mnuReset.Click

        ' ===============================
        ' PASSWORD PROMPT
        ' ===============================
        Dim pwdForm As New FrmPasswordPrompt()

        If pwdForm.ShowDialog() <> DialogResult.OK Then Exit Sub

        ' 🔐 SIMPLE PASSWORD (CHANGE THIS)
        If pwdForm.Password <> "Isometrix@1509" Then
            MessageBox.Show(
                "Wrong password",
                "Access Denied",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            )
            Exit Sub
        End If

        ' ===============================
        ' TYPE RESET CONFIRMATION
        ' ===============================
        If InputBox("Type RESET to confirm", "Final Confirmation") <> "RESET" Then Exit Sub

        ' ===============================
        ' FINAL WARNING
        ' ===============================
        If MessageBox.Show(
            "This will permanently delete ALL data." & vbCrLf &
            "Clients, Projects, Payments." & vbCrLf & vbCrLf &
            "Continue?",
            "Reset Application",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning
        ) = DialogResult.No Then Exit Sub

        Try
            GC.Collect()
            GC.WaitForPendingFinalizers()

            If File.Exists(Database.DbPath) Then
                File.Delete(Database.DbPath)
            End If

            Database.InitializeDatabase()

            MessageBox.Show(
                "Application reset successful." & vbCrLf &
                "The app will restart now.",
                "Reset Completed",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            )

            Application.Restart()

        Catch ex As Exception
            MessageBox.Show("Reset failed: " & ex.Message)
        End Try

    End Sub

    Private Sub ReportsToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles ReportsToolStripMenuItem1.Click
        Dim f As New FrmReports()
        f.ShowDialog()
    End Sub
    Private Sub mnuDarkTheme_Click(sender As Object, e As EventArgs) Handles mnuDarkTheme.Click
        ThemeManager.ApplyDarkTheme(Me)
        StyleMenuDark()
    End Sub

    Private Sub mnuLightTheme_Click(sender As Object, e As EventArgs) Handles mnuLightTheme.Click
        ThemeManager.ApplyLightTheme(Me)
        StyleMenuLight()
    End Sub
    ' =========================
    ' MENU STYLING – DARK
    ' =========================
    Private Sub StyleMenuDark()

        MenuStrip1.BackColor = ThemeManager.PanelDark
        MenuStrip1.ForeColor = ThemeManager.TextLight

        For Each item As ToolStripMenuItem In MenuStrip1.Items
            item.BackColor = ThemeManager.PanelDark
            item.ForeColor = ThemeManager.TextLight
        Next

    End Sub

    ' =========================
    ' MENU STYLING – LIGHT
    ' =========================
    Private Sub StyleMenuLight()

        MenuStrip1.BackColor = ThemeManager.PanelLight
        MenuStrip1.ForeColor = ThemeManager.TextDark

        For Each item As ToolStripMenuItem In MenuStrip1.Items
            item.BackColor = ThemeManager.PanelLight
            item.ForeColor = ThemeManager.TextDark
        Next

    End Sub
    Public Sub RefreshDashboard()
        LoadDashboard()
    End Sub
    Private Sub LoadProjectStatusChart()

        ' ===== FIX WHITE BACKGROUND (ADD THIS FIRST) =====
        chartProjectStatus.BackColor = ThemeManager.PanelDark

        Dim area = chartProjectStatus.ChartAreas(0)
        area.BackColor = ThemeManager.PanelDark
        area.BorderColor = ThemeManager.PanelDark

        chartProjectStatus.Legends(0).BackColor = ThemeManager.PanelDark
        chartProjectStatus.Legends(0).ForeColor = ThemeManager.TextLight

        ' ===== CLEAR OLD DATA =====
        chartProjectStatus.Series.Clear()

        ' ===== CREATE SERIES =====
        Dim series As New Series("Project Status")
        series.ChartType = SeriesChartType.Pie
        series.IsValueShownAsLabel = True
        series.LabelForeColor = Color.White
        series.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        series.BorderWidth = 0

        ' ===== ADD DATA (EXAMPLE) =====
        series.Points.AddXY("Completed", 5)
        series.Points.AddXY("Working", 2)
        series.Points.AddXY("Pending", 1)

        chartProjectStatus.Series.Add(series)

    End Sub


    Private Sub LoadOverdueAlerts()

        Using con = Database.GetConnection()

            Using cmd As New SQLiteCommand("
            SELECT COUNT(*)
            FROM Projects
            WHERE Deadline IS NOT NULL
              AND date(Deadline) < date('now')
              AND Status NOT IN ('Completed','Paid')
        ", con)

                lblOverdueProjects.Text =
                "Overdue Projects: " & cmd.ExecuteScalar().ToString()

            End Using

        End Using

    End Sub
    Private Sub LoadPendingPaymentAlert()

        Using con = Database.GetConnection()

            Using cmd As New SQLiteCommand("
            SELECT IFNULL(SUM(Amount - IFNULL(Received,0)),0)
            FROM Projects
        ", con)

                Dim due As Decimal = Convert.ToDecimal(cmd.ExecuteScalar())
                lblPendingPayments.Text = "Pending Payments: Rs. " & due

            End Using

        End Using

    End Sub
    Private Sub LoadUpcomingDeadlineAlert()

        Using con = Database.GetConnection()

            Using cmd As New SQLiteCommand("
            SELECT COUNT(*)
            FROM Projects
            WHERE Deadline IS NOT NULL
              AND date(Deadline) BETWEEN date('now') AND date('now','+7 day')
              AND Status NOT IN ('Completed','Paid')
        ", con)

                lblUpcomingDeadlines.Text =
                "Upcoming Deadlines: " & cmd.ExecuteScalar().ToString()

            End Using

        End Using

    End Sub

    Private Sub LoadAlerts()

        ' 🔴 Overdue projects
        LoadOverdueAlerts()

        ' 🟠 Pending payments
        LoadPendingPaymentAlert()

        ' 🟡 Upcoming deadlines
        LoadUpcomingDeadlineAlert()

    End Sub

    Private Sub StartPulse(lbl As Label)
        pulseLabel = lbl
        pulseStep = 0
        tmrAlertPulse.Start()
    End Sub

    Private Sub tmrAlertPulse_Tick(
    sender As Object,
    e As EventArgs
) Handles tmrAlertPulse.Tick

        If pulseLabel Is Nothing Then
            tmrAlertPulse.Stop()
            Exit Sub
        End If

        pulseStep += 1

        ' Pulse effect
        If pulseStep Mod 2 = 0 Then
            pulseLabel.BackColor = Color.FromArgb(80, 80, 80)
        Else
            pulseLabel.BackColor = ThemeManager.PanelDark
        End If

        ' Stop after few pulses
        If pulseStep >= 6 Then
            pulseLabel.BackColor = ThemeManager.PanelDark
            tmrAlertPulse.Stop()
            pulseLabel = Nothing
        End If

    End Sub
    Private Sub ShowStartupAlerts()

        If Val(lblPending.Text) > 0 Then
            MessageBox.Show(
            "⚠ You have pending projects!",
            "Attention",
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning
        )
        End If

        If Val(lblPendingPayment.Text.Replace("Rs.", "")) > 0 Then
            MessageBox.Show(
            "💰 Pending payments detected.",
            "Payment Alert",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information
        )
        End If

    End Sub

End Class
