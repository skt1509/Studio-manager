Imports System.Data.SQLite
Imports System.IO

Module Database

    ' ==========================================
    ' DATABASE PATH (PORTABLE – BESIDE EXE)
    ' ==========================================
    Public ReadOnly DbPath As String =
        Path.Combine(Application.StartupPath, "studiomanager.db")

    Public ReadOnly ConnString As String =
        $"Data Source={DbPath};Version=3;"

    ' ==========================================
    ' GET OPEN CONNECTION
    ' ==========================================
    Public Function GetConnection() As SQLiteConnection
        Dim con As New SQLiteConnection(ConnString)
        con.Open()
        Return con
    End Function

    ' ==========================================
    ' INITIALIZE DATABASE & TABLES
    ' ==========================================
    Public Sub InitializeDatabase()

        ' Create DB file if missing
        If Not File.Exists(DbPath) Then
            SQLiteConnection.CreateFile(DbPath)
        End If

        Using con = GetConnection()

            ' ---------- CLIENTS ----------
            Dim clientsSql As String =
            "CREATE TABLE IF NOT EXISTS Clients (
                ClientId INTEGER PRIMARY KEY AUTOINCREMENT,
                ClientName TEXT NOT NULL,
                Phone TEXT,
                Email TEXT,
                Address TEXT
            );"

            Using cmd As New SQLiteCommand(clientsSql, con)
                cmd.ExecuteNonQuery()
            End Using

            ' ---------- PROJECTS ----------
            Dim projectsSql As String =
            "CREATE TABLE IF NOT EXISTS Projects (
                ProjectId INTEGER PRIMARY KEY AUTOINCREMENT,
                ClientId INTEGER NOT NULL,
                ProjectName TEXT,
                ProjectType TEXT,
                Software TEXT,
                Renderer TEXT,
                Status TEXT,
                StartDate TEXT,
                Deadline TEXT,
                SubmissionDate TEXT,
                Amount REAL,
                Received REAL,
                Due REAL,
                Mode TEXT,
                Colors TEXT,
                FOREIGN KEY(ClientId) REFERENCES Clients(ClientId)
            );"

            Using cmd As New SQLiteCommand(projectsSql, con)
                cmd.ExecuteNonQuery()
            End Using

            ' ---------- CLIENT PAYMENTS ----------
            Dim paymentsSql As String =
            "CREATE TABLE IF NOT EXISTS ClientPayments (
                PaymentId INTEGER PRIMARY KEY AUTOINCREMENT,
                ClientId INTEGER NOT NULL,
                PaymentDate TEXT,
                Amount REAL,
                Mode TEXT,
                Notes TEXT,
                FOREIGN KEY(ClientId) REFERENCES Clients(ClientId)
            );"

            Using cmd As New SQLiteCommand(paymentsSql, con)
                cmd.ExecuteNonQuery()
            End Using

        End Using

    End Sub

End Module
