Imports System.Data.SQLite
Imports System.Drawing

Public Class FrmProjects
    Private Sub LoadStaticCombos()

        ' Project Type
        cmbProjectType.Items.Clear()
        cmbProjectType.Items.AddRange({
        "Exterior Modelling & Rendering",
        "Interior Modelling & Rendering",
        "Render Only",
        "Walkthrough",
        "2D Drafting"
    })

        ' Software
        cmbSoftware.Items.Clear()
        cmbSoftware.Items.AddRange({
        "SketchUp",
        "3ds Max",
        "Revit",
        "AutoCAD"
    })

        ' Renderer
        cmbRenderer.Items.Clear()
        cmbRenderer.Items.AddRange({
        "Vray",
        "Corona",
        "Twinmotion",
        "Lumion"
    })

        ' Status
        cmbStatus.Items.Clear()
        cmbStatus.Items.AddRange({
        "Working",
        "Completed",
        "Pending"
    })

        ' Payment Mode
        cmbMode.Items.Clear()
        cmbMode.Items.AddRange({
        "Cash",
        "UPI",
        "Bank Transfer"
    })

    End Sub

    Private SelectedProjectId As Integer = -1

    ' =========================
    ' FORM LOAD
    ' =========================
    Private Sub FrmProjects_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        If ThemeManager.CurrentTheme = AppTheme.Dark Then
            ThemeManager.ApplyDarkTheme(Me)
        Else
            ThemeManager.ApplyLightTheme(Me)
        End If

        LoadStaticCombos()
        LoadClients()
        LoadProjects()
    End Sub

    ' =========================
    ' LOAD CLIENTS INTO COMBO
    ' =========================
    Private Sub LoadClients()

        Using con = Database.GetConnection()

            Dim sql =
                "SELECT ClientId, ClientName 
                 FROM Clients 
                 ORDER BY ClientName"

            Dim dt As New DataTable

            Using da As New SQLiteDataAdapter(sql, con)
                da.Fill(dt)
            End Using

            cmbClient.DataSource = dt
            cmbClient.DisplayMember = "ClientName"
            cmbClient.ValueMember = "ClientId"

        End Using

    End Sub

    ' =========================
    ' LOAD PROJECTS (WITH SEARCH)
    ' =========================
    Private Sub LoadProjects(Optional search As String = "")

        Using con = Database.GetConnection()

            Dim sql =
                "SELECT 
                    p.ProjectId,
                    c.ClientName,
                    p.ProjectName,
                    p.Status,
                    p.Amount,
                    p.Received,
                    (p.Amount - IFNULL(p.Received,0)) AS Due
                 FROM Projects p
                 JOIN Clients c ON c.ClientId = p.ClientId
                 WHERE p.ProjectName LIKE @s
                 ORDER BY p.ProjectId DESC"

            Dim dt As New DataTable

            Using cmd As New SQLiteCommand(sql, con)
                cmd.Parameters.AddWithValue("@s", "%" & search & "%")

                Using da As New SQLiteDataAdapter(cmd)
                    da.Fill(dt)
                End Using
            End Using

            dgvProjects.DataSource = dt
            dgvProjects.Columns("ProjectId").Visible = False

        End Using

    End Sub

    ' =========================
    ' ADD PROJECT
    ' =========================
    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click

        Using con = Database.GetConnection()

            Dim sql =
                "INSERT INTO Projects
                (ClientId, ProjectName, ProjectType, Software, Renderer, Status,
                 StartDate, Deadline, SubmissionDate, Amount, Received, Mode, Colors)
                VALUES
                (@cid,@pn,@pt,@sw,@r,@st,@sd,@dl,@sub,@amt,@rec,@m,@c)"

            Using cmd As New SQLiteCommand(sql, con)

                cmd.Parameters.AddWithValue("@cid", cmbClient.SelectedValue)
                cmd.Parameters.AddWithValue("@pn", txtProjectName.Text)
                cmd.Parameters.AddWithValue("@pt", cmbProjectType.Text)
                cmd.Parameters.AddWithValue("@sw", cmbSoftware.Text)
                cmd.Parameters.AddWithValue("@r", cmbRenderer.Text)
                cmd.Parameters.AddWithValue("@st", cmbStatus.Text)
                cmd.Parameters.AddWithValue("@sd", dtStart.Value.ToShortDateString())
                cmd.Parameters.AddWithValue("@dl", dtDeadline.Value.ToShortDateString())
                cmd.Parameters.AddWithValue("@sub", dtSubmission.Value.ToShortDateString())
                cmd.Parameters.AddWithValue("@amt", Val(txtAmount.Text))
                cmd.Parameters.AddWithValue("@rec", Val(txtReceived.Text))
                cmd.Parameters.AddWithValue("@m", cmbMode.Text)
                cmd.Parameters.AddWithValue("@c", txtColors.Text)

                cmd.ExecuteNonQuery()

                ' 🔔 notify dashboard
                If AppState.Dashboard IsNot Nothing Then
                    AppState.Dashboard.RefreshDashboard()
                End If

            End Using
        End Using

        LoadProjects()
        ClearFields()

    End Sub

    ' =========================
    ' SEARCH PROJECT
    ' =========================
    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        LoadProjects(txtSearch.Text)
    End Sub

    ' =========================
    ' SELECT PROJECT (SINGLE HANDLER)
    ' =========================
    Private Sub dgvProjects_CellClick(
        sender As Object,
        e As DataGridViewCellEventArgs
    ) Handles dgvProjects.CellClick

        If e.RowIndex < 0 Then Exit Sub

        SelectedProjectId =
            Convert.ToInt32(dgvProjects.Rows(e.RowIndex).Cells("ProjectId").Value)

        Using con = Database.GetConnection()

            Dim sql = "SELECT * FROM Projects WHERE ProjectId=@id"

            Using cmd As New SQLiteCommand(sql, con)
                cmd.Parameters.AddWithValue("@id", SelectedProjectId)

                Using rd = cmd.ExecuteReader()
                    If rd.Read() Then
                        cmbClient.SelectedValue = rd("ClientId")
                        txtProjectName.Text = rd("ProjectName").ToString()
                        cmbProjectType.Text = rd("ProjectType").ToString()
                        cmbSoftware.Text = rd("Software").ToString()
                        cmbRenderer.Text = rd("Renderer").ToString()
                        cmbStatus.Text = rd("Status").ToString()
                        dtStart.Text = rd("StartDate").ToString()
                        dtDeadline.Text = rd("Deadline").ToString()
                        dtSubmission.Text = rd("SubmissionDate").ToString()
                        txtAmount.Text = rd("Amount").ToString()
                        txtReceived.Text = rd("Received").ToString()
                        cmbMode.Text = rd("Mode").ToString()
                        txtColors.Text = rd("Colors").ToString()
                    End If
                End Using
            End Using
        End Using

    End Sub

    ' =========================
    ' UPDATE PROJECT
    ' =========================
    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click

        If SelectedProjectId = -1 Then
            MessageBox.Show("Select a project first")
            Exit Sub
        End If

        Using con = Database.GetConnection()

            Dim sql =
                "UPDATE Projects SET
                    ClientId=@cid,
                    ProjectName=@pn,
                    ProjectType=@pt,
                    Software=@sw,
                    Renderer=@r,
                    Status=@st,
                    StartDate=@sd,
                    Deadline=@dl,
                    SubmissionDate=@sub,
                    Amount=@amt,
                    Received=@rec,
                    Mode=@m,
                    Colors=@c
                 WHERE ProjectId=@id"

            Using cmd As New SQLiteCommand(sql, con)

                cmd.Parameters.AddWithValue("@cid", cmbClient.SelectedValue)
                cmd.Parameters.AddWithValue("@pn", txtProjectName.Text)
                cmd.Parameters.AddWithValue("@pt", cmbProjectType.Text)
                cmd.Parameters.AddWithValue("@sw", cmbSoftware.Text)
                cmd.Parameters.AddWithValue("@r", cmbRenderer.Text)
                cmd.Parameters.AddWithValue("@st", cmbStatus.Text)
                cmd.Parameters.AddWithValue("@sd", dtStart.Value.ToShortDateString())
                cmd.Parameters.AddWithValue("@dl", dtDeadline.Value.ToShortDateString())
                cmd.Parameters.AddWithValue("@sub", dtSubmission.Value.ToShortDateString())
                cmd.Parameters.AddWithValue("@amt", Val(txtAmount.Text))
                cmd.Parameters.AddWithValue("@rec", Val(txtReceived.Text))
                cmd.Parameters.AddWithValue("@m", cmbMode.Text)
                cmd.Parameters.AddWithValue("@c", txtColors.Text)
                cmd.Parameters.AddWithValue("@id", SelectedProjectId)

                cmd.ExecuteNonQuery()

                If AppState.Dashboard IsNot Nothing Then
                    AppState.Dashboard.RefreshDashboard()
                End If

            End Using
        End Using

        MessageBox.Show("Project updated")

        LoadProjects()
        ClearFields()

    End Sub

    ' =========================
    ' DELETE PROJECT
    ' =========================
    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click

        If SelectedProjectId = -1 Then Exit Sub

        Using con = Database.GetConnection()
            Using cmd As New SQLiteCommand(
                "DELETE FROM Projects WHERE ProjectId=@id", con)

                cmd.Parameters.AddWithValue("@id", SelectedProjectId)
                cmd.ExecuteNonQuery()

                If AppState.Dashboard IsNot Nothing Then
                    AppState.Dashboard.RefreshDashboard()
                End If

            End Using
        End Using

        LoadProjects()
        ClearFields()

    End Sub

    ' =========================
    ' CALCULATE DUE
    ' =========================
    Private Sub txtReceived_TextChanged(sender As Object, e As EventArgs) Handles txtReceived.TextChanged
        Dim amt As Decimal = Val(txtAmount.Text)
        Dim rec As Decimal = Val(txtReceived.Text)
        lblDue.Text = (amt - rec).ToString()
    End Sub

    ' =========================
    ' STATUS COLORING
    ' =========================
    Private Sub dgvProjects_CellFormatting(
    sender As Object,
    e As DataGridViewCellFormattingEventArgs
) Handles dgvProjects.CellFormatting

        ' Status coloring
        If dgvProjects.Columns(e.ColumnIndex).Name = "Status" Then
            If e.Value IsNot Nothing Then
                Select Case e.Value.ToString()
                    Case "Working"
                        e.CellStyle.BackColor = Color.Gold
                    Case "Completed"
                        e.CellStyle.BackColor = Color.LightGreen
                    Case "Pending"
                        e.CellStyle.BackColor = Color.IndianRed
                        e.CellStyle.ForeColor = Color.White
                End Select
            End If
        End If

        ' Due amount coloring
        If dgvProjects.Columns(e.ColumnIndex).Name = "Due" Then
            If e.Value IsNot Nothing Then
                Dim due As Decimal = Convert.ToDecimal(e.Value)

                If due > 0 Then
                    e.CellStyle.ForeColor = Color.Red
                    e.CellStyle.Font = New Font(
                    dgvProjects.Font,
                    FontStyle.Bold
                )
                Else
                    e.CellStyle.ForeColor = Color.DarkGreen
                End If
            End If
        End If

    End Sub


    ' =========================
    ' CLEAR FORM
    ' =========================
    Private Sub ClearFields()

        ' Textboxes
        txtProjectName.Clear()
        txtAmount.Clear()
        txtReceived.Clear()
        txtColors.Clear()

        ' ComboBoxes
        cmbClient.SelectedIndex = -1
        cmbProjectType.SelectedIndex = -1
        cmbSoftware.SelectedIndex = -1
        cmbRenderer.SelectedIndex = -1
        cmbStatus.SelectedIndex = -1
        cmbMode.SelectedIndex = -1

        ' Date pickers (reset to today)
        dtStart.Value = Date.Today
        dtDeadline.Value = Date.Today
        dtSubmission.Value = Date.Today

        ' Labels
        lblDue.Text = "0"

        ' Grid selection
        dgvProjects.ClearSelection()

        ' Reset selected project
        SelectedProjectId = -1

    End Sub


    Private Sub btnClear_Click(
    sender As Object,
    e As EventArgs
) Handles btnClear.Click

        ClearFields()

    End Sub
    Private Sub UpdateButtons()
        btnUpdate.Enabled = (SelectedProjectId <> -1)
        btnDelete.Enabled = (SelectedProjectId <> -1)
    End Sub

End Class
