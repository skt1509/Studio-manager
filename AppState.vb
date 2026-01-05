Public Module AppState

    Public Dashboard As FrmDashboard
    Public Reports As FrmReports
    Public Payments As FrmAddPayment
    Public ClientStatement As FrmClientPaymentStatement

    ' ===============================
    ' NOTIFY ALL OPEN FORMS
    ' ===============================
    Public Sub NotifyDataChanged()

        If Dashboard IsNot Nothing AndAlso Not Dashboard.IsDisposed Then
            Dashboard.RefreshDashboard()
        End If

        If Reports IsNot Nothing AndAlso Not Reports.IsDisposed Then
            Reports.RefreshReports()
        End If

        If ClientStatement IsNot Nothing AndAlso Not ClientStatement.IsDisposed Then
            ClientStatement.RefreshStatement()
        End If

    End Sub

End Module
