Imports System.Data.SQLite

Public Class FrmClients

    Private SelectedClientId As Integer = -1

    ' ===============================
    ' FORM LOAD
    ' ===============================
    Private Sub FrmClients_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        If ThemeManager.CurrentTheme = AppTheme.Dark Then
            ThemeManager.ApplyDarkTheme(Me)
        Else
            ThemeManager.ApplyLightTheme(Me)
        End If

        LoadClients()
    End Sub

    ' ===============================
    ' LOAD CLIENT LIST
    ' ===============================
    Private Sub LoadClients()

        Using con As New SQLiteConnection(ConnString)
            con.Open()

            Dim sql As String =
            "SELECT ClientId, ClientName FROM Clients ORDER BY ClientName"

            Dim da As New SQLiteDataAdapter(sql, con)
            Dim dt As New DataTable
            da.Fill(dt)

            lstClients.DataSource = dt
            lstClients.DisplayMember = "ClientName"
            lstClients.ValueMember = "ClientId"
        End Using

    End Sub


    ' ===============================
    ' ADD CLIENT
    ' ===============================
    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click

        If txtClientName.Text.Trim = "" Then
            MessageBox.Show("Client name required")
            Exit Sub
        End If

        Using con = Database.GetConnection()

            Dim sql As String =
                "INSERT INTO Clients (ClientName, Phone, Email, Address)
                 VALUES (@n,@p,@e,@a)"

            Using cmd As New SQLiteCommand(sql, con)
                cmd.Parameters.AddWithValue("@n", txtClientName.Text)
                cmd.Parameters.AddWithValue("@p", txtPhone.Text)
                cmd.Parameters.AddWithValue("@e", txtEmail.Text)
                cmd.Parameters.AddWithValue("@a", txtAddress.Text)
                cmd.ExecuteNonQuery()
            End Using

        End Using

        LoadClients()
        ClearFields()

    End Sub

    ' ===============================
    ' CLIENT SELECTED
    ' ===============================
    Private Sub lstClients_SelectedIndexChanged(
    sender As Object,
    e As EventArgs
) Handles lstClients.SelectedIndexChanged

        If lstClients.SelectedIndex = -1 Then Exit Sub

        ' Get DataRowView safely
        Dim drv As DataRowView =
        TryCast(lstClients.SelectedItem, DataRowView)

        If drv Is Nothing Then Exit Sub

        ' Read ClientId from DataRowView
        SelectedClientId = Convert.ToInt32(drv("ClientId"))

        ' Load related data
        LoadClientDetails(SelectedClientId)
        LoadProjects(SelectedClientId)
        LoadClientSummary(SelectedClientId)

    End Sub


    ' ===============================
    ' LOAD CLIENT DETAILS
    ' ===============================
    Private Sub LoadClientDetails(clientId As Integer)

        Using con = Database.GetConnection()

            Dim sql As String =
                "SELECT ClientName, Phone, Email, Address
                 FROM Clients
                 WHERE ClientId=@id"

            Using cmd As New SQLiteCommand(sql, con)
                cmd.Parameters.AddWithValue("@id", clientId)

                Using rd = cmd.ExecuteReader()
                    If rd.Read() Then
                        txtClientName.Text = rd("ClientName").ToString()
                        txtPhone.Text = rd("Phone").ToString()
                        txtEmail.Text = rd("Email").ToString()
                        txtAddress.Text = rd("Address").ToString()
                    End If
                End Using

            End Using

        End Using

    End Sub

    ' ===============================
    ' LOAD PROJECTS OF CLIENT
    ' ===============================
    Private Sub LoadProjects(clientId As Integer)

        Using con = Database.GetConnection()

            Dim sql As String =
                "SELECT 
                    ProjectName,
                    ProjectType,
                    Software,
                    Renderer,
                    Status,
                    StartDate,
                    Deadline,
                    SubmissionDate,
                    Amount,
                    Received,
                    (Amount - IFNULL(Received,0)) AS Due
                 FROM Projects
                 WHERE ClientId=@cid
                 ORDER BY StartDate DESC"

            Dim dt As New DataTable

            Using cmd As New SQLiteCommand(sql, con)
                cmd.Parameters.AddWithValue("@cid", clientId)

                Using da As New SQLiteDataAdapter(cmd)
                    da.Fill(dt)
                End Using
            End Using

            dgvProjects.DataSource = dt

        End Using

    End Sub

    ' ===============================
    ' LOAD CLIENT SUMMARY
    ' ===============================
    Private Sub LoadClientSummary(clientId As Integer)

        Using con = Database.GetConnection()

            Dim sql As String =
                "SELECT 
                    COUNT(*) AS TotalProjects,
                    SUM(CASE WHEN Status='Completed' THEN 1 ELSE 0 END) AS Completed,
                    SUM(CASE WHEN Status<>'Completed' THEN 1 ELSE 0 END) AS Pending,
                    IFNULL(SUM(Amount),0) AS TotalAmount,
                    IFNULL(SUM(Received),0) AS TotalReceived
                 FROM Projects
                 WHERE ClientId=@cid"

            Using cmd As New SQLiteCommand(sql, con)
                cmd.Parameters.AddWithValue("@cid", clientId)

                Using rd = cmd.ExecuteReader()
                    If rd.Read() Then
                        lblTotalProjects.Text = rd("TotalProjects").ToString()
                        lblCompletedProjects.Text = rd("Completed").ToString()
                        lblPendingProjects.Text = rd("Pending").ToString()
                        lblTotalAmount.Text = rd("TotalAmount").ToString()
                        lblTotalReceived.Text = rd("TotalReceived").ToString()

                        Dim due As Decimal =
                            Convert.ToDecimal(rd("TotalAmount")) -
                            Convert.ToDecimal(rd("TotalReceived"))

                        lblTotalDue.Text = due.ToString()
                    End If
                End Using

            End Using

        End Using

    End Sub

    ' ===============================
    ' UPDATE CLIENT
    ' ===============================
    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click

        If SelectedClientId = -1 Then
            MessageBox.Show("Select a client first")
            Exit Sub
        End If

        Using con = Database.GetConnection()

            Dim sql As String =
                "UPDATE Clients
                 SET ClientName=@n, Phone=@p, Email=@e, Address=@a
                 WHERE ClientId=@id"

            Using cmd As New SQLiteCommand(sql, con)
                cmd.Parameters.AddWithValue("@n", txtClientName.Text)
                cmd.Parameters.AddWithValue("@p", txtPhone.Text)
                cmd.Parameters.AddWithValue("@e", txtEmail.Text)
                cmd.Parameters.AddWithValue("@a", txtAddress.Text)
                cmd.Parameters.AddWithValue("@id", SelectedClientId)
                cmd.ExecuteNonQuery()
            End Using

        End Using

        MessageBox.Show("Client updated")
        LoadClients()

    End Sub

    ' ===============================
    ' DELETE CLIENT
    ' ===============================
    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click

        If SelectedClientId = -1 Then
            MessageBox.Show("Select a client first")
            Exit Sub
        End If

        If MessageBox.Show(
            "Delete this client?",
            "Confirm",
            MessageBoxButtons.YesNo
        ) = DialogResult.No Then Exit Sub

        Using con = Database.GetConnection()

            ' Check projects
            Dim checkSql As String =
                "SELECT COUNT(*) FROM Projects WHERE ClientId=@id"

            Using checkCmd As New SQLiteCommand(checkSql, con)
                checkCmd.Parameters.AddWithValue("@id", SelectedClientId)
                If Convert.ToInt32(checkCmd.ExecuteScalar()) > 0 Then
                    MessageBox.Show("Cannot delete client. Projects exist.")
                    Exit Sub
                End If
            End Using

            ' Delete client
            Dim deleteSql As String =
                "DELETE FROM Clients WHERE ClientId=@id"

            Using delCmd As New SQLiteCommand(deleteSql, con)
                delCmd.Parameters.AddWithValue("@id", SelectedClientId)
                delCmd.ExecuteNonQuery()
            End Using

        End Using

        MessageBox.Show("Client deleted")
        SelectedClientId = -1
        LoadClients()
        ClearFields()

    End Sub

    ' ===============================
    ' CLEAR INPUTS
    ' ===============================
    Private Sub ClearFields()
        txtClientName.Clear()
        txtPhone.Clear()
        txtEmail.Clear()
        txtAddress.Clear()
    End Sub

End Class
