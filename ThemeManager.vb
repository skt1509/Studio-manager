Imports System.Drawing
Imports System.Windows.Forms

Public Module ThemeManager

    ' =========================
    ' GLOBAL THEME STATE
    ' =========================
    Public Enum AppTheme
        Dark
        Light
    End Enum

    Public CurrentTheme As AppTheme = AppTheme.Dark

    ' =========================
    ' DARK THEME COLORS
    ' =========================
    Public ReadOnly BackDark As Color = Color.FromArgb(32, 32, 32)
    Public ReadOnly PanelDark As Color = Color.FromArgb(45, 45, 45)
    Public ReadOnly ControlDark As Color = Color.FromArgb(60, 60, 60)
    Public ReadOnly TextLight As Color = Color.Gainsboro
    Public ReadOnly Accent As Color = Color.FromArgb(0, 120, 215)

    ' =========================
    ' LIGHT THEME COLORS
    ' =========================
    Public ReadOnly BackLight As Color = Color.White
    Public ReadOnly PanelLight As Color = Color.FromArgb(245, 245, 245)
    Public ReadOnly ControlLight As Color = Color.White
    Public ReadOnly TextDark As Color = Color.Black

    ' =========================
    ' APPLY DARK THEME
    ' =========================
    Public Sub ApplyDarkTheme(parent As Control)

        CurrentTheme = AppTheme.Dark

        parent.BackColor = BackDark
        parent.ForeColor = TextLight

        For Each c As Control In parent.Controls

            If TypeOf c Is Panel OrElse TypeOf c Is GroupBox Then
                c.BackColor = PanelDark
                c.ForeColor = TextLight

            ElseIf TypeOf c Is Button Then
                c.BackColor = Accent
                c.ForeColor = Color.White
                CType(c, Button).FlatStyle = FlatStyle.Flat
                CType(c, Button).FlatAppearance.BorderSize = 0

            ElseIf TypeOf c Is TextBox Then
                c.BackColor = ControlDark
                c.ForeColor = TextLight
                CType(c, TextBox).BorderStyle = BorderStyle.FixedSingle

            ElseIf TypeOf c Is ComboBox Then
                c.BackColor = ControlDark
                c.ForeColor = TextLight
                CType(c, ComboBox).FlatStyle = FlatStyle.Flat

            ElseIf TypeOf c Is DateTimePicker Then
                c.BackColor = ControlDark
                c.ForeColor = TextLight

            ElseIf TypeOf c Is Label Then
                c.ForeColor = TextLight

            ElseIf TypeOf c Is DataGridView Then
                ApplyDarkGrid(CType(c, DataGridView))
            End If

            ' RECURSIVE (VERY IMPORTANT)
            If c.HasChildren Then
                ApplyDarkTheme(c)
            End If

        Next

    End Sub

    ' =========================
    ' DARK GRID STYLE
    ' =========================
    Private Sub ApplyDarkGrid(dgv As DataGridView)

        dgv.BackgroundColor = BackDark
        dgv.BorderStyle = BorderStyle.None
        dgv.EnableHeadersVisualStyles = False
        dgv.GridColor = ControlDark

        dgv.ColumnHeadersDefaultCellStyle.BackColor = PanelDark
        dgv.ColumnHeadersDefaultCellStyle.ForeColor = TextLight
        dgv.ColumnHeadersDefaultCellStyle.Font =
            New Font("Segoe UI", 9, FontStyle.Bold)

        dgv.DefaultCellStyle.BackColor = ControlDark
        dgv.DefaultCellStyle.ForeColor = TextLight
        dgv.DefaultCellStyle.SelectionBackColor = Accent
        dgv.DefaultCellStyle.SelectionForeColor = Color.White

        dgv.AlternatingRowsDefaultCellStyle.BackColor =
            Color.FromArgb(50, 50, 50)

        dgv.RowHeadersVisible = False

    End Sub

    ' =========================
    ' APPLY LIGHT THEME
    ' =========================
    Public Sub ApplyLightTheme(parent As Control)

        CurrentTheme = AppTheme.Light

        parent.BackColor = BackLight
        parent.ForeColor = TextDark

        For Each c As Control In parent.Controls

            If TypeOf c Is Panel OrElse TypeOf c Is GroupBox Then
                c.BackColor = PanelLight
                c.ForeColor = TextDark

            ElseIf TypeOf c Is Button Then
                c.BackColor = Color.Silver
                c.ForeColor = TextDark
                CType(c, Button).FlatStyle = FlatStyle.Flat

            ElseIf TypeOf c Is TextBox OrElse TypeOf c Is ComboBox Then
                c.BackColor = ControlLight
                c.ForeColor = TextDark

            ElseIf TypeOf c Is Label Then
                c.ForeColor = TextDark

            ElseIf TypeOf c Is DataGridView Then
                ApplyLightGrid(CType(c, DataGridView))
            End If

            ' RECURSIVE
            If c.HasChildren Then
                ApplyLightTheme(c)
            End If

        Next

    End Sub

    ' =========================
    ' LIGHT GRID STYLE
    ' =========================
    Private Sub ApplyLightGrid(dgv As DataGridView)

        dgv.BackgroundColor = Color.White
        dgv.BorderStyle = BorderStyle.FixedSingle
        dgv.EnableHeadersVisualStyles = False

        dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.Gainsboro
        dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black

        dgv.DefaultCellStyle.BackColor = Color.White
        dgv.DefaultCellStyle.ForeColor = Color.Black
        dgv.DefaultCellStyle.SelectionBackColor = Color.LightBlue
        dgv.DefaultCellStyle.SelectionForeColor = Color.Black

        dgv.RowHeadersVisible = False

    End Sub

End Module
