Imports System.Windows.Forms

Public Module DashboardAnimations

    Public Sub AnimateLabel(lbl As Label, target As Integer)
        Dim current As Integer = 0
        Dim t As New Timer With {.Interval = 15}

        AddHandler t.Tick,
            Sub()
                If current >= target Then
                    lbl.Text = target.ToString()
                    t.Stop()
                    t.Dispose()
                Else
                    current += 1
                    lbl.Text = current.ToString()
                End If
            End Sub

        t.Start()
    End Sub

End Module
