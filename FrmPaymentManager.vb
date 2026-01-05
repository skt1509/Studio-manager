Imports System.Data.SQLite

Public Class FrmPaymentManager

    Private SelectedPaymentId As Integer = -1

    ' ===============================
    ' FORM LOAD
    ' ===============================
    Private Sub FrmPaymentManager_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        If ThemeManager.CurrentTheme = AppTheme.Dark Then
            ThemeManager.ApplyDarkTheme(Me)
        Else
            ThemeManager.ApplyLightTheme(Me)
        End If

        LoadClients()
        LoadModes()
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
    ' LOAD MODES
    ' ===============================
    Private Sub LoadModes()
        cmbMode.Items.Clear()
        cmbMode.Items.AddRange({"Cash", "UPI", "Bank Transfer", "Cheque"})
        cmbMode.SelectedIndex = 0
    End Sub

    ' ===============================
    ' LOAD PAYMENTS
    ' ===============================
    Private Sub btnLoad_Click(sender As Object, e As EventArgs) Handles btnLoad.Click

        If cmbClient.SelectedIndex = -1 Then
            MessageBox.Show("Select a client")
            Exit Sub
        End If

        Using con = Database.GetConnection()

            Dim sql =
            "SELECT 
                PaymentId,
                PaymentDate,
                Amount,
                Mode,
                Notes
             FROM ClientPayments
             WHERE ClientId=@cid
             ORDER BY PaymentDate DESC"

            Dim dt As New DataTable

            Using cmd As New SQLiteCommand(sql, con)
                cmd.Parameters.AddWithValue("@cid", cmbClient.SelectedValue)

                Using da As New SQLiteDataAdapter(cmd)
                    da.Fill(dt)
                End Using
            End Using

            dgvPayments.DataSource = dt
            dgvPayments.Columns("PaymentId").Visible = False

        End Using

    End Sub

    ' ===============================
    ' SELECT PAYMENT
    ' ===============================
    Private Sub dgvPayments_CellClick(
    sender As Object,
    e As DataGridViewCellEventArgs
) Handles dgvPayments.CellClick

        If e.RowIndex < 0 Then Exit Sub

        Dim row = dgvPayments.Rows(e.RowIndex)

        ' 🔒 VERY IMPORTANT: check DBNull
        If IsDBNull(row.Cells("PaymentId").Value) Then Exit Sub

        SelectedPaymentId = Convert.ToInt32(row.Cells("PaymentId").Value)

        ' Payment Date
        If Not IsDBNull(row.Cells("PaymentDate").Value) Then
            dtPaymentDate.Value =
            Date.Parse(row.Cells("PaymentDate").Value.ToString())
        End If

        ' Amount
        txtAmount.Text =
        If(IsDBNull(row.Cells("Amount").Value),
           "",
           row.Cells("Amount").Value.ToString())

        ' Mode
        cmbMode.Text =
        If(IsDBNull(row.Cells("Mode").Value),
           "",
           row.Cells("Mode").Value.ToString())

        ' Notes
        txtNotes.Text =
        If(IsDBNull(row.Cells("Notes").Value),
           "",
           row.Cells("Notes").Value.ToString())

    End Sub


    ' ===============================
    ' UPDATE PAYMENT
    ' ===============================
    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click

        If SelectedPaymentId = -1 Then
            MessageBox.Show("Select a payment")
            Exit Sub
        End If

        Using con = Database.GetConnection()

            Dim sql =
            "UPDATE ClientPayments
             SET PaymentDate=@dt, Amount=@amt, Mode=@mode, Notes=@notes
             WHERE PaymentId=@id"

            Using cmd As New SQLiteCommand(sql, con)

                cmd.Parameters.AddWithValue("@dt", dtPaymentDate.Value.ToString("yyyy-MM-dd"))
                cmd.Parameters.AddWithValue("@amt", Val(txtAmount.Text))
                cmd.Parameters.AddWithValue("@mode", cmbMode.Text)
                cmd.Parameters.AddWithValue("@notes", txtNotes.Text)
                cmd.Parameters.AddWithValue("@id", SelectedPaymentId)

                cmd.ExecuteNonQuery()

            End Using
        End Using

        MessageBox.Show("Payment updated")
        btnLoad.PerformClick()

    End Sub

    ' ===============================
    ' DELETE PAYMENT
    ' ===============================
    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click

        If SelectedPaymentId = -1 Then
            MessageBox.Show("Select a payment")
            Exit Sub
        End If

        If MessageBox.Show(
            "Delete selected payment?",
            "Confirm",
            MessageBoxButtons.YesNo
        ) = DialogResult.No Then Exit Sub

        Using con = Database.GetConnection()

            Using cmd As New SQLiteCommand(
                "DELETE FROM ClientPayments WHERE PaymentId=@id", con)

                cmd.Parameters.AddWithValue("@id", SelectedPaymentId)
                cmd.ExecuteNonQuery()

            End Using
        End Using

        MessageBox.Show("Payment deleted")
        btnLoad.PerformClick()
        ClearFields()

    End Sub

    ' ===============================
    ' CLEAR
    ' ===============================
    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        ClearFields()
    End Sub

    Private Sub ClearFields()
        SelectedPaymentId = -1
        txtAmount.Clear()
        txtNotes.Clear()
        cmbMode.SelectedIndex = 0
        dtPaymentDate.Value = Date.Today
    End Sub

End Class
