Imports System.Data.SQLite
Imports System.IO
Imports iTextSharp.text
Imports iTextSharp.text.pdf

Public Class FrmReports

    ' ===============================
    ' FORM LOAD
    ' ===============================
    Private Sub FrmReports_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        ' ---- THEME ----
        If ThemeManager.CurrentTheme = AppTheme.Dark Then
            ThemeManager.ApplyDarkTheme(Me)
        Else
            ThemeManager.ApplyLightTheme(Me)
        End If

        ' ---- REGISTER FOR LIVE REFRESH ----
        AppState.Reports = Me

        LoadClients()
        LoadStatus()
        LoadOverallReport()

    End Sub

    ' ===============================
    ' LOAD CLIENTS
    ' ===============================
    Private Sub LoadClients()

        Using con = Database.GetConnection()

            Dim dt As New DataTable
            Using da As New SQLiteDataAdapter(
                "SELECT ClientId, ClientName FROM Clients ORDER BY ClientName", con)
                da.Fill(dt)
            End Using

            cmbClient.DataSource = dt
            cmbClient.DisplayMember = "ClientName"
            cmbClient.ValueMember = "ClientId"
            cmbClient.SelectedIndex = -1

        End Using

    End Sub

    ' ===============================
    ' LOAD STATUS
    ' ===============================
    Private Sub LoadStatus()
        cmbStatus.Items.Clear()
        cmbStatus.Items.AddRange({"All", "Pending", "Working", "Completed", "Paid"})
        cmbStatus.SelectedIndex = 0
    End Sub

    ' =====================================================
    ' OVERALL CLIENT REPORT (SUMMARY)
    ' =====================================================
    Public Sub LoadOverallReport()

        Using con = Database.GetConnection()

            Dim sql As String =
            "SELECT 
                c.ClientName,
                COUNT(p.ProjectId) AS TotalProjects,
                IFNULL(SUM(p.Amount),0) AS TotalAmount,
                IFNULL(SUM(p.Received),0) AS TotalReceived,
                IFNULL(SUM(p.Amount - IFNULL(p.Received,0)),0) AS TotalDue
             FROM Clients c
             LEFT JOIN Projects p ON p.ClientId = c.ClientId
             WHERE 1=1"

            If cmbClient.SelectedIndex <> -1 Then
                sql &= " AND c.ClientId=@cid"
            End If

            If cmbStatus.Text <> "All" Then
                sql &= " AND p.Status=@st"
            End If

            sql &= " GROUP BY c.ClientId ORDER BY c.ClientName"

            Using cmd As New SQLiteCommand(sql, con)

                If cmbClient.SelectedIndex <> -1 Then
                    cmd.Parameters.AddWithValue("@cid", cmbClient.SelectedValue)
                End If

                If cmbStatus.Text <> "All" Then
                    cmd.Parameters.AddWithValue("@st", cmbStatus.Text)
                End If

                Dim dt As New DataTable
                Using da As New SQLiteDataAdapter(cmd)
                    da.Fill(dt)
                End Using

                dgvReports.DataSource = dt

            End Using

        End Using

        CalculateTotals()

    End Sub

    ' =====================================================
    ' CLIENT DETAILED REPORT
    ' =====================================================
    Private Sub LoadClientDetailedReport()

        Using con = Database.GetConnection()

            Dim sql As String =
            "SELECT 
                c.ClientName,
                p.ProjectName,
                p.ProjectType,
                p.Status,
                p.StartDate,
                p.Deadline,
                p.Amount,
                p.Received,
                (p.Amount - IFNULL(p.Received,0)) AS Due
             FROM Projects p
             JOIN Clients c ON c.ClientId = p.ClientId
             WHERE 1=1"

            If cmbClient.SelectedIndex <> -1 Then
                sql &= " AND p.ClientId=@cid"
            End If

            If cmbStatus.Text <> "All" Then
                sql &= " AND p.Status=@st"
            End If

            sql &= " ORDER BY p.Deadline"

            Using cmd As New SQLiteCommand(sql, con)

                If cmbClient.SelectedIndex <> -1 Then
                    cmd.Parameters.AddWithValue("@cid", cmbClient.SelectedValue)
                End If

                If cmbStatus.Text <> "All" Then
                    cmd.Parameters.AddWithValue("@st", cmbStatus.Text)
                End If

                Dim dt As New DataTable
                Using da As New SQLiteDataAdapter(cmd)
                    da.Fill(dt)
                End Using

                dgvReports.DataSource = dt

            End Using
        End Using

    End Sub

    ' ===============================
    ' TOTALS
    ' ===============================
    Private Sub CalculateTotals()

        Dim amt As Decimal = 0
        Dim rec As Decimal = 0
        Dim due As Decimal = 0

        For Each r As DataGridViewRow In dgvReports.Rows
            If r.IsNewRow Then Continue For

            If dgvReports.Columns.Contains("TotalAmount") Then
                amt += Val(r.Cells("TotalAmount").Value)
                rec += Val(r.Cells("TotalReceived").Value)
                due += Val(r.Cells("TotalDue").Value)
            End If
        Next

        lblTotalAmount.Text = "Rs. " & amt
        lblTotalReceived.Text = "Rs. " & rec
        lblTotalDue.Text = "Rs. " & due

    End Sub

    ' ===============================
    ' BUTTONS
    ' ===============================
    Private Sub btnFilter_Click(sender As Object, e As EventArgs) Handles btnFilter.Click
        LoadOverallReport()
    End Sub

    Private Sub btnClientDetailReport_Click(sender As Object, e As EventArgs) Handles btnClientDetailReport.Click

        If cmbClient.SelectedIndex = -1 Then
            MessageBox.Show("Select a client first")
            Exit Sub
        End If

        LoadClientDetailedReport()

    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        cmbClient.SelectedIndex = -1
        cmbStatus.SelectedIndex = 0
        LoadOverallReport()
    End Sub

    ' ===============================
    ' LIVE REFRESH ENTRY POINT
    ' ===============================
    Public Sub RefreshReports()
        LoadOverallReport()
    End Sub

End Class
