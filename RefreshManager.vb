Module RefreshManager

    Public Sub RefreshAll()

        ' Refresh dashboard
        If AppState.Dashboard IsNot Nothing Then
            AppState.Dashboard.RefreshDashboard()
        End If

        ' Refresh reports
        If AppState.Reports IsNot Nothing Then
            AppState.Reports.RefreshReports()
        End If

    End Sub

End Module
