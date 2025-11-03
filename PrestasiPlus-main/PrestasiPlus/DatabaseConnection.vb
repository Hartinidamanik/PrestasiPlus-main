Imports MySql.Data.MySqlClient
Imports System.Configuration

Public Class DatabaseConnection
    Private Shared _connectionString As String = ""
    Private Shared _instance As DatabaseConnection

    ' Singleton Pattern
    Public Shared ReadOnly Property Instance As DatabaseConnection
        Get
            If _instance Is Nothing Then
                _instance = New DatabaseConnection()
            End If
            Return _instance
        End Get
    End Property

    Private Sub New()
        ' Connection String untuk MySQL di Laragon
        ' Default Laragon MySQL: Host=localhost, Port=3306, User=root, Password=kosong
        _connectionString = "Server=localhost;Port=3306;Database=prestasi_plus;Uid=root;Pwd=;"

        ' Alternatif dengan password
        ' _connectionString = "Server=localhost;Port=3306;Database=prestasi_plus;Uid=root;Pwd=yourpassword;"

        ' Alternatif: Baca dari App.config
        ' _connectionString = ConfigurationManager.ConnectionStrings("PrestasiPlusDB").ConnectionString
    End Sub

    Public Function GetConnection() As MySqlConnection
        Return New MySqlConnection(_connectionString)
    End Function

    ' Test Koneksi
    Public Function TestConnection() As Boolean
        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()
                MessageBox.Show("Koneksi ke MySQL berhasil!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return True
            End Using
        Catch ex As Exception
            MessageBox.Show("Koneksi Database Gagal: " & ex.Message & vbCrLf & vbCrLf &
                          "Pastikan:" & vbCrLf &
                          "1. Laragon sudah running" & vbCrLf &
                          "2. MySQL service aktif" & vbCrLf &
                          "3. Database 'prestasi_plus' sudah dibuat",
                          "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End Try
    End Function

    ' Execute Non-Query (INSERT, UPDATE, DELETE)
    Public Function ExecuteNonQuery(query As String, ParamArray parameters() As MySqlParameter) As Integer
        Try
            Using conn As MySqlConnection = GetConnection()
                Using cmd As New MySqlCommand(query, conn)
                    If parameters IsNot Nothing Then
                        cmd.Parameters.AddRange(parameters)
                    End If
                    conn.Open()
                    Return cmd.ExecuteNonQuery()
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error Execute Query: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return 0
        End Try
    End Function

    ' Execute Scalar (COUNT, MAX, etc)
    Public Function ExecuteScalar(query As String, ParamArray parameters() As MySqlParameter) As Object
        Try
            Using conn As MySqlConnection = GetConnection()
                Using cmd As New MySqlCommand(query, conn)
                    If parameters IsNot Nothing Then
                        cmd.Parameters.AddRange(parameters)
                    End If
                    conn.Open()
                    Return cmd.ExecuteScalar()
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error Execute Scalar: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function

    ' Execute Reader (SELECT)
    Public Function ExecuteReader(query As String, ParamArray parameters() As MySqlParameter) As DataTable
        Dim dt As New DataTable()
        Try
            Using conn As MySqlConnection = GetConnection()
                Using cmd As New MySqlCommand(query, conn)
                    If parameters IsNot Nothing Then
                        cmd.Parameters.AddRange(parameters)
                    End If
                    Using adapter As New MySqlDataAdapter(cmd)
                        adapter.Fill(dt)
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error Execute Reader: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Return dt
    End Function

    ' Get All Data from Table
    Public Function GetAllData(tableName As String) As DataTable
        Dim query As String = $"SELECT * FROM {tableName}"
        Return ExecuteReader(query)
    End Function

    ' Execute Stored Procedure
    Public Function ExecuteStoredProcedure(procedureName As String, ParamArray parameters() As MySqlParameter) As Integer
        Try
            Using conn As MySqlConnection = GetConnection()
                Using cmd As New MySqlCommand(procedureName, conn)
                    cmd.CommandType = CommandType.StoredProcedure
                    If parameters IsNot Nothing Then
                        cmd.Parameters.AddRange(parameters)
                    End If
                    conn.Open()
                    Return cmd.ExecuteNonQuery()
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error Execute SP: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return 0
        End Try
    End Function

    ' Backup Database (MySQL)
    Public Function BackupDatabase(backupPath As String) As Boolean
        Try
            ' MySQL backup harus menggunakan mysqldump via command line
            Dim process As New Process()
            process.StartInfo.FileName = "mysqldump"
            process.StartInfo.Arguments = $"-u root prestasi_plus > {backupPath}"
            process.StartInfo.UseShellExecute = False
            process.StartInfo.RedirectStandardOutput = True
            process.StartInfo.CreateNoWindow = True
            process.Start()
            process.WaitForExit()

            If process.ExitCode = 0 Then
                MessageBox.Show("Backup berhasil!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return True
            Else
                Throw New Exception("Backup failed with exit code: " & process.ExitCode)
            End If
        Catch ex As Exception
            MessageBox.Show("Backup Gagal: " & ex.Message & vbCrLf & vbCrLf &
                          "Alternatif: Export manual dari phpMyAdmin",
                          "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End Try
    End Function

    ' Get Database Info
    Public Function GetDatabaseInfo() As Dictionary(Of String, String)
        Dim info As New Dictionary(Of String, String)
        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()
                info("Server") = conn.ServerVersion
                info("Database") = conn.Database
                info("ConnectionString") = conn.ConnectionString
                info("State") = conn.State.ToString()
            End Using
        Catch ex As Exception
            info("Error") = ex.Message
        End Try
        Return info
    End Function

    ' Get Last Insert ID
    Public Function GetLastInsertId() As Long
        Try
            Dim query As String = "SELECT LAST_INSERT_ID()"
            Dim result = ExecuteScalar(query)
            Return If(IsDBNull(result), 0, CLng(result))
        Catch
            Return 0
        End Try
    End Function

End Class