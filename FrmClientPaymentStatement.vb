Imports System.Data.SQLite
Imports System.IO
Imports iTextSharp.text
Imports iTextSharp.text.pdf

Public Class FrmClientPaymentStatement

    ' ============================
    ' GLOBAL STATE
    ' ============================
    Private SelectedClientId As Integer = -1

    ' ============================
    ' FORM LOAD
    ' ============================
    Private Sub FrmClientPaymentStatement_Load(
        sender As Object,
        e As EventArgs
    ) Handles MyBase.Load

        If ThemeManager.CurrentTheme = AppTheme.Dark Then
            ThemeManager.ApplyDarkTheme(Me)
        Else
            ThemeManager.ApplyLightTheme(Me)
        End If

        AppState.ClientStatement = Me

        LoadClients()
        LoadModes()

        dtFrom.Value = Date.Today.AddMonths(-1)
        dtTo.Value = Date.Today

        ResetTotals()

    End Sub

    ' ============================
    ' LOAD CLIENTS
    ' ============================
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

    ' ============================
    ' LOAD PAYMENT MODES
    ' ============================
    Private Sub LoadModes()
        cmbMode.Items.Clear()
        cmbMode.Items.AddRange({"All", "Cash", "UPI", "Bank Transfer", "Cheque"})
        cmbMode.SelectedIndex = 0
    End Sub

    ' ============================
    ' APPLY FILTER
    ' ============================
    Private Sub btnApplyFilter_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnApplyFilter.Click

        If cmbClient.SelectedIndex = -1 Then
            MessageBox.Show("Select a client first")
            Exit Sub
        End If

        SelectedClientId = Convert.ToInt32(cmbClient.SelectedValue)

        LoadClientInfo(SelectedClientId)
        LoadPayments(SelectedClientId)
        LoadTotals(SelectedClientId)

    End Sub

    ' ============================
    ' LOAD CLIENT INFO
    ' ============================
    Private Sub LoadClientInfo(clientId As Integer)

        Using con = Database.GetConnection()

            Using cmd As New SQLiteCommand(
                "SELECT ClientName, Phone, Email FROM Clients WHERE ClientId=@id", con)

                cmd.Parameters.AddWithValue("@id", clientId)

                Using rd = cmd.ExecuteReader()
                    If rd.Read() Then
                        lblClientName.Text = rd("ClientName").ToString()
                        lblClientPhone.Text = rd("Phone").ToString()
                        lblClientEmail.Text = rd("Email").ToString()
                    End If
                End Using

            End Using
        End Using

    End Sub

    ' ============================
    ' LOAD PAYMENTS
    ' ============================
    Private Sub LoadPayments(clientId As Integer)

        Using con = Database.GetConnection()

            Dim sql As String =
            "SELECT 
                PaymentDate,
                Amount,
                Mode,
                Notes
             FROM ClientPayments
             WHERE ClientId=@cid
               AND date(PaymentDate) BETWEEN date(@from) AND date(@to)"

            If cmbMode.Text <> "All" Then
                sql &= " AND Mode=@mode"
            End If

            sql &= " ORDER BY PaymentDate"

            Using cmd As New SQLiteCommand(sql, con)

                cmd.Parameters.AddWithValue("@cid", clientId)
                cmd.Parameters.AddWithValue("@from", dtFrom.Value.ToString("yyyy-MM-dd"))
                cmd.Parameters.AddWithValue("@to", dtTo.Value.ToString("yyyy-MM-dd"))

                If cmbMode.Text <> "All" Then
                    cmd.Parameters.AddWithValue("@mode", cmbMode.Text)
                End If

                Dim dt As New DataTable
                Using da As New SQLiteDataAdapter(cmd)
                    da.Fill(dt)
                End Using

                dgvPayments.DataSource = dt

            End Using
        End Using

    End Sub

    ' ============================
    ' LOAD TOTALS
    ' ============================
    Private Sub LoadTotals(clientId As Integer)

        Using con = Database.GetConnection()

            Dim received As Decimal
            Dim projectAmount As Decimal

            ' Total received
            Using cmd As New SQLiteCommand(
                "SELECT IFNULL(SUM(Amount),0) FROM ClientPayments WHERE ClientId=@cid", con)

                cmd.Parameters.AddWithValue("@cid", clientId)
                received = Convert.ToDecimal(cmd.ExecuteScalar())
            End Using

            ' Total project amount
            Using cmd As New SQLiteCommand(
                "SELECT IFNULL(SUM(Amount),0) FROM Projects WHERE ClientId=@cid", con)

                cmd.Parameters.AddWithValue("@cid", clientId)
                projectAmount = Convert.ToDecimal(cmd.ExecuteScalar())
            End Using

            lblTotalReceived.Text = "Rs. " & received
            lblProjectAmount.Text = "Rs. " & projectAmount
            lblBalanceDue.Text = "Rs. " & (projectAmount - received)

            lblTotalReceived.ForeColor = Color.Green
            lblBalanceDue.ForeColor = Color.Red

        End Using

    End Sub

    ' ============================
    ' RESET TOTALS
    ' ============================
    Private Sub ResetTotals()
        lblTotalReceived.Text = "Rs. 0"
        lblProjectAmount.Text = "Rs. 0"
        lblBalanceDue.Text = "Rs. 0"
    End Sub

    ' ============================
    ' PDF EXPORT
    ' ============================
    Private Sub btnExportPDF_Click(sender As Object, e As EventArgs) Handles btnExportPDF.Click

        If dgvPayments.Rows.Count = 0 Then
            MessageBox.Show("No payment data to export")
            Exit Sub
        End If

        Dim sfd As New SaveFileDialog With {
            .Filter = "PDF Files (*.pdf)|*.pdf",
            .FileName = "Client_Payment_Statement.pdf"
        }

        If sfd.ShowDialog() <> DialogResult.OK Then Exit Sub

        Dim doc As New Document(PageSize.A4, 30, 30, 80, 60)

        Using fs As New FileStream(sfd.FileName, FileMode.Create)

            Dim writer = PdfWriter.GetInstance(doc, fs)
            writer.PageEvent = New PdfFooter()

            doc.Open()

            ' LOGO
            Dim logoPath As String =
                "D:\script\soft\StudioManager\StudioManager\Assets\isometrixvb.png"

            If File.Exists(logoPath) Then
                Dim logo = Image.GetInstance(logoPath)
                logo.ScaleToFit(140, 60)
                logo.Alignment = Element.ALIGN_LEFT
                doc.Add(logo)
            End If

            ' TITLE
            Dim title As New Paragraph(
                "CLIENT PAYMENT STATEMENT",
                FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 16))
            title.Alignment = Element.ALIGN_CENTER
            title.SpacingAfter = 15
            doc.Add(title)

            ' CLIENT INFO
            doc.Add(New Paragraph(
                "Client : " & cmbClient.Text & vbCrLf &
                "Period : " & dtFrom.Text & " to " & dtTo.Text,
                FontFactory.GetFont(FontFactory.HELVETICA, 10)))

            doc.Add(New Paragraph(" "))

            ' TABLE
            Dim table As New PdfPTable(dgvPayments.Columns.Count)
            table.WidthPercentage = 100

            For Each col As DataGridViewColumn In dgvPayments.Columns
                table.AddCell(New Phrase(col.HeaderText,
                    FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10)))
            Next

            For Each r As DataGridViewRow In dgvPayments.Rows
                If r.IsNewRow Then Continue For
                For Each c As DataGridViewCell In r.Cells
                    table.AddCell(New Phrase(c.Value?.ToString(),
                        FontFactory.GetFont(FontFactory.HELVETICA, 9)))
                Next
            Next

            doc.Add(table)
            doc.Close()
        End Using

        MessageBox.Show("Payment statement exported")

    End Sub

    ' ============================
    ' LIVE REFRESH (USED BY OTHER FORMS)
    ' ============================
    Public Sub RefreshStatement()

        If SelectedClientId = -1 Then Exit Sub

        LoadPayments(SelectedClientId)
        LoadTotals(SelectedClientId)

    End Sub

End Class
