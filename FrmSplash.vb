Imports System.IO

Public Class FrmSplash

    Private fadeIn As Boolean = True

    ' =========================
    ' FORM LOAD
    ' =========================
    Private Sub FrmSplash_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Me.Opacity = 0
        Me.DoubleBuffered = True

        prgLoad.Minimum = 0
        prgLoad.Maximum = 100
        prgLoad.Value = 0

        lblStatus.Text = "Initializing application..."

        tmrFade.Start()   ' Start fade-in first

    End Sub

    ' =========================
    ' FADE IN / OUT
    ' =========================
    Private Sub tmrFade_Tick(sender As Object, e As EventArgs) Handles tmrFade.Tick

        If fadeIn Then
            Me.Opacity += 0.05

            If Me.Opacity >= 1 Then
                Me.Opacity = 1
                tmrFade.Stop()
                tmrLoader.Start()   ' Start loading after fade-in
            End If

        Else
            Me.Opacity -= 0.05

            If Me.Opacity <= 0 Then
                tmrFade.Stop()
                Me.Hide()
            End If
        End If

    End Sub

    ' =========================
    ' LOADER TIMER
    ' =========================
    Private Sub tmrLoader_Tick(sender As Object, e As EventArgs) Handles tmrLoader.Tick

        If prgLoad.Value < 100 Then
            prgLoad.Value += 1

        End If

        Select Case prgLoad.Value

            Case 5
                lblStatus.Text = "Checking database..."
                CheckDatabase()

            Case 25
                lblStatus.Text = "Loading clients..."

            Case 45
                lblStatus.Text = "Loading projects..."

            Case 65
                lblStatus.Text = "Loading payments..."

            Case 75
                lblStatus.Text = "Checking assets..."
                CheckAssets()

            Case 85
                lblStatus.Text = "Preparing dashboard..."

        End Select

        ' =========================
        ' FINISH
        ' =========================
        If prgLoad.Value >= 100 Then

            tmrLoader.Stop()

            ' Open dashboard BEFORE fade-out
            Dim dash As New FrmDashboard()
            dash.Show()

            fadeIn = False
            tmrFade.Start()   ' Start fade-out

        End If

    End Sub

    ' =========================
    ' SAFE DB INIT
    ' =========================
    Private Sub CheckDatabase()
        Try
            Database.InitializeDatabase()
        Catch
            ' Silent fail (never crash splash)
        End Try
    End Sub

    ' =========================
    ' SAFE ASSET CHECK
    ' =========================
    Private Sub CheckAssets()

        Try
            Dim logoPath As String =
                Path.Combine(Application.StartupPath, "Assets", "isometrixvb.png")

            Dim exists As Boolean = File.Exists(logoPath)
        Catch
            ' Silent
        End Try

    End Sub

End Class
