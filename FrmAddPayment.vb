Imports System.Data.SQLite

Public Class FrmAddPayment

    Private SelectedPaymentId As Integer = -1

    ' ===============================
    ' FORM LOAD
    ' ===============================
    Private Sub FrmAddPayment_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        If ThemeManager.CurrentTheme = AppTheme.Dark Then
            ThemeManager.ApplyDarkTheme(Me)
        Else
            ThemeManager.ApplyLightTheme(Me)
        End If

        LoadClients()
        LoadModes()
        dtPaymentDate.Value = Date.Today
    End Sub

    ' ===============================
    ' LOAD CLIENTS
    ' ===============================
    Private Sub LoadClients()

        Using con = Database.GetConnection()

            Dim dt As New DataTable
            Dim sql = "SELECT ClientId, ClientName FROM Clients ORDER BY ClientName"

            Using da As New SQLiteDataAdapter(sql, con)
                da.Fill(dt)
            End Using

            cmbClient.DataSource = dt
            cmbClient.DisplayMember = "ClientName"
            cmbClient.ValueMember = "ClientId"
            cmbClient.SelectedIndex = -1

        End Using

    End Sub

    ' ===============================
    ' LOAD PAYMENT MODES
    ' ===============================
    Private Sub LoadModes()
        cmbMode.Items.Clear()
        cmbMode.Items.AddRange({"Cash", "UPI", "Bank Transfer", "Cheque"})
        cmbMode.SelectedIndex = 0
    End Sub

    ' ===============================
    ' LOAD PAYMENTS FOR CLIENT
    ' ===============================
    Private Sub LoadPayments()

        If cmbClient.SelectedIndex = -1 Then
            dgvPayments.DataSource = Nothing
            Exit Sub
        End If

        Using con = Database.GetConnection()

            Dim dt As New DataTable

            Using da As New SQLiteDataAdapter(
                "SELECT 
                    PaymentId,
                    PaymentDate,
                    Amount,
                    Mode,
                    Notes
                 FROM ClientPayments
                 WHERE ClientId = @cid
                 ORDER BY PaymentDate DESC", con)

                da.SelectCommand.Parameters.AddWithValue(
                    "@cid", cmbClient.SelectedValue)

                da.Fill(dt)
            End Using

            dgvPayments.DataSource = dt
            dgvPayments.Columns("PaymentId").Visible = False

        End Using

    End Sub

    ' ===============================
    ' CLIENT CHANGE
    ' ===============================
    Private Sub cmbClient_SelectedIndexChanged(
        sender As Object,
        e As EventArgs
    ) Handles cmbClient.SelectedIndexChanged

        LoadPayments()
        ClearFields(False)

    End Sub

    ' ===============================
    ' SAVE PAYMENT
    ' ===============================
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click

        If cmbClient.SelectedIndex = -1 Then
            MessageBox.Show("Please select a client")
            Exit Sub
        End If

        If Val(txtAmount.Text) <= 0 Then
            MessageBox.Show("Enter valid amount")
            Exit Sub
        End If

        Using con = Database.GetConnection()

            Dim sql =
            "INSERT INTO ClientPayments
            (ClientId, PaymentDate, Amount, Mode, Notes)
            VALUES
            (@cid, @dt, @amt, @mode, @notes)"

            Using cmd As New SQLiteCommand(sql, con)

                cmd.Parameters.AddWithValue("@cid", cmbClient.SelectedValue)
                cmd.Parameters.AddWithValue("@dt", dtPaymentDate.Value.ToString("yyyy-MM-dd"))
                cmd.Parameters.AddWithValue("@amt", Val(txtAmount.Text))
                cmd.Parameters.AddWithValue("@mode", cmbMode.Text)
                cmd.Parameters.AddWithValue("@notes", txtNotes.Text)

                cmd.ExecuteNonQuery()

                MessageBox.Show("Payment saved successfully")

                ' 🔥 LIVE UPDATE ALL FORMS
                AppState.NotifyDataChanged()

            End Using
        End Using

        MessageBox.Show("Payment saved successfully")

        LoadPayments()
        ClearFields(False)

    End Sub

    ' ===============================
    ' GRID CLICK → LOAD FOR UPDATE
    ' ===============================
    Private Sub dgvPayments_CellClick(
        sender As Object,
        e As DataGridViewCellEventArgs
    ) Handles dgvPayments.CellClick

        If e.RowIndex < 0 Then Exit Sub

        SelectedPaymentId =
            dgvPayments.Rows(e.RowIndex).Cells("PaymentId").Value

        dtPaymentDate.Value =
            Date.Parse(dgvPayments.Rows(e.RowIndex).Cells("PaymentDate").Value)

        txtAmount.Text =
            dgvPayments.Rows(e.RowIndex).Cells("Amount").Value.ToString()

        cmbMode.Text =
            dgvPayments.Rows(e.RowIndex).Cells("Mode").Value.ToString()

        txtNotes.Text =
            dgvPayments.Rows(e.RowIndex).Cells("Notes").Value.ToString()

    End Sub

    ' ===============================
    ' UPDATE PAYMENT
    ' ===============================
    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click

        If SelectedPaymentId = -1 Then
            MessageBox.Show("Select a payment to update")
            Exit Sub
        End If

        Using con = Database.GetConnection()

            Dim sql =
            "UPDATE ClientPayments SET
                PaymentDate = @dt,
                Amount = @amt,
                Mode = @mode,
                Notes = @notes
             WHERE PaymentId = @id"

            Using cmd As New SQLiteCommand(sql, con)

                cmd.Parameters.AddWithValue("@dt", dtPaymentDate.Value.ToString("yyyy-MM-dd"))
                cmd.Parameters.AddWithValue("@amt", Val(txtAmount.Text))
                cmd.Parameters.AddWithValue("@mode", cmbMode.Text)
                cmd.Parameters.AddWithValue("@notes", txtNotes.Text)
                cmd.Parameters.AddWithValue("@id", SelectedPaymentId)

                cmd.ExecuteNonQuery()

                AppState.NotifyDataChanged()
            End Using
        End Using

        MessageBox.Show("Payment updated successfully")

        LoadPayments()
        ClearFields(False)

    End Sub

    ' ===============================
    ' CLEAR
    ' ===============================
    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        ClearFields(True)
    End Sub

    Private Sub ClearFields(resetClient As Boolean)

        If resetClient Then cmbClient.SelectedIndex = -1

        txtAmount.Clear()
        txtNotes.Clear()
        cmbMode.SelectedIndex = 0
        dtPaymentDate.Value = Date.Today
        SelectedPaymentId = -1

    End Sub

End Class
