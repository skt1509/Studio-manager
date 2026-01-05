Public Class FrmPasswordPrompt

    Public Property Password As String = ""

    Private Sub btnOK_Click(sender As Object, e As EventArgs) Handles btnOK.Click
        Password = txtPassword.Text
        Me.DialogResult = DialogResult.OK
        Me.Close()
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub

End Class
