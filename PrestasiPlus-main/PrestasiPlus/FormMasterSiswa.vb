Imports System.IO
Imports System.Data.OleDb
Imports System.Text

Public Class FormMasterSiswa
    Private siswaDAL As New SiswaDAL()
    Private isEdit As Boolean = False
    Private currentId As Integer = 0

    Private Sub FormMasterSiswa_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadData()
        ClearForm()
    End Sub

    Private Sub LoadData()
        dgvSiswa.DataSource = Nothing
        Dim dt As New DataTable()
        dt.Columns.Add("ID")
        dt.Columns.Add("NISN")
        dt.Columns.Add("Nama Siswa")
        dt.Columns.Add("Kelas")
        dt.Columns.Add("Jurusan")
        dt.Columns.Add("Tahun Ajaran")

        For Each s As Siswa In siswaDAL.GetAll()
            dt.Rows.Add(s.IdSiswa, s.NISN, s.NamaSiswa, s.Kelas, s.Jurusan, s.TahunAjaran)
        Next

        dgvSiswa.DataSource = dt
        If dgvSiswa.Columns.Contains("ID") Then
            dgvSiswa.Columns("ID").Visible = False
        End If
    End Sub

    Private Sub FillDataGridFromList(list As List(Of Siswa))
        Dim dt As New DataTable()
        dt.Columns.Add("ID")
        dt.Columns.Add("NISN")
        dt.Columns.Add("Nama Siswa")
        dt.Columns.Add("Kelas")
        dt.Columns.Add("Jurusan")
        dt.Columns.Add("Tahun Ajaran")

        For Each s As Siswa In list
            dt.Rows.Add(s.IdSiswa, s.NISN, s.NamaSiswa, s.Kelas, s.Jurusan, s.TahunAjaran)
        Next

        dgvSiswa.DataSource = dt
        If dgvSiswa.Columns.Contains("ID") Then
            dgvSiswa.Columns("ID").Visible = False
        End If
    End Sub

    Private Sub btnTambah_Click(sender As Object, e As EventArgs) Handles btnTambah.Click
        If Not ValidateInput() Then Return

        If siswaDAL.IsNISNExists(txtNISN.Text) Then
            MessageBox.Show("NISN sudah terdaftar!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim siswa As New Siswa() With {
            .NISN = txtNISN.Text,
            .NamaSiswa = txtNama.Text,
            .Kelas = txtKelas.Text,
            .Jurusan = txtJurusan.Text,
            .TahunAjaran = txtTahun.Text
        }

        If siswaDAL.Insert(siswa) Then
            MessageBox.Show("Data berhasil ditambahkan!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadData()
            ClearForm()
        End If
    End Sub

    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        If Not isEdit Then
            MessageBox.Show("Pilih data yang akan diedit!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If Not ValidateInput() Then Return

        Dim siswa As New Siswa() With {
            .IdSiswa = currentId,
            .NISN = txtNISN.Text,
            .NamaSiswa = txtNama.Text,
            .Kelas = txtKelas.Text,
            .Jurusan = txtJurusan.Text,
            .TahunAjaran = txtTahun.Text
        }

        If siswaDAL.Update(siswa) Then
            MessageBox.Show("Data berhasil diupdate!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadData()
            ClearForm()
        End If
    End Sub

    Private Sub btnHapus_Click(sender As Object, e As EventArgs) Handles btnHapus.Click
        If Not isEdit Then
            MessageBox.Show("Pilih data yang akan dihapus!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If MessageBox.Show("Hapus data siswa ini?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            If siswaDAL.Delete(currentId) Then
                MessageBox.Show("Data berhasil dihapus!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                LoadData()
                ClearForm()
            End If
        End If
    End Sub

    Private Sub dgvSiswa_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvSiswa.CellClick
        If e.RowIndex >= 0 Then
            isEdit = True
            currentId = CInt(dgvSiswa.Rows(e.RowIndex).Cells("ID").Value)
            txtNISN.Text = dgvSiswa.Rows(e.RowIndex).Cells("NISN").Value.ToString()
            txtNama.Text = dgvSiswa.Rows(e.RowIndex).Cells("Nama Siswa").Value.ToString()
            txtKelas.Text = dgvSiswa.Rows(e.RowIndex).Cells("Kelas").Value.ToString()
            txtJurusan.Text = dgvSiswa.Rows(e.RowIndex).Cells("Jurusan").Value.ToString()
            txtTahun.Text = dgvSiswa.Rows(e.RowIndex).Cells("Tahun Ajaran").Value.ToString()
        End If
    End Sub

    Private Sub ClearForm()
        txtNISN.Clear()
        txtNama.Clear()
        txtKelas.Clear()
        txtJurusan.Clear()
        txtTahun.Text = DateTime.Now.Year.ToString() & "/" & (DateTime.Now.Year + 1).ToString()
        isEdit = False
        currentId = 0
    End Sub

    Private Function ValidateInput() As Boolean
        If String.IsNullOrWhiteSpace(txtNISN.Text) Then
            MessageBox.Show("NISN harus diisi!", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtNISN.Focus()
            Return False
        End If

        If String.IsNullOrWhiteSpace(txtNama.Text) Then
            MessageBox.Show("Nama siswa harus diisi!", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtNama.Focus()
            Return False
        End If

        Return True
    End Function

    Private Sub dgvSiswa_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvSiswa.CellContentClick

    End Sub

    ' =========================================
    ' IMPORT EXCEL / CSV
    ' Supports .xlsx, .xls via OLEDB and .csv via built-in parser.
    ' Expected headers (case-insensitive): NISN, Nama (or Nama Siswa), Kelas, Jurusan, Tahun (or Tahun Ajaran)
    ' =========================================
    Private Sub btnImportExcel_Click(sender As Object, e As EventArgs) Handles btnImportExcel.Click
        Dim ofd As New OpenFileDialog()
        ofd.Filter = "Excel/CSV Files|*.xlsx;*.xls;*.csv"
        ofd.Title = "Pilih file untuk diimport"

        If ofd.ShowDialog() <> DialogResult.OK Then
            Return
        End If

        Dim filePath = ofd.FileName
        If Not File.Exists(filePath) Then
            MessageBox.Show("File tidak ditemukan.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        ' Ask user whether to update existing NISN or skip duplicates
        Dim updateDuplicates As Boolean = (MessageBox.Show("Jika NISN duplikat ditemukan: update record yang ada? (Pilihan 'No' = skip duplicates)", "Duplikat", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes)

        btnImportExcel.Enabled = False
        Try
            Dim dtExcel As DataTable = ReadExcelToDataTable(filePath)
            If dtExcel Is Nothing OrElse dtExcel.Rows.Count = 0 Then
                MessageBox.Show("File tidak berisi data atau tidak dapat dibaca.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If

            ' Map columns (case-insensitive)
            Dim colMap As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase)
            For Each c As DataColumn In dtExcel.Columns
                Dim key = c.ColumnName.Trim()
                If Not colMap.ContainsKey(key) Then
                    colMap(key) = c.ColumnName
                End If
            Next

            ' Candidate header names
            Dim candidatesNISN = New String() {"nisn"}
            Dim candidatesNama = New String() {"nama", "nama siswa", "nama_siswa"}
            Dim candidatesKelas = New String() {"kelas"}
            Dim candidatesJurusan = New String() {"jurusan"}
            Dim candidatesTahun = New String() {"tahun", "tahun ajaran", "tahun_ajaran"}

            Dim colNISN As String = FindColumnName(colMap.Keys, candidatesNISN)
            Dim colNama As String = FindColumnName(colMap.Keys, candidatesNama)
            Dim colKelas As String = FindColumnName(colMap.Keys, candidatesKelas)
            Dim colJurusan As String = FindColumnName(colMap.Keys, candidatesJurusan)
            Dim colTahun As String = FindColumnName(colMap.Keys, candidatesTahun)

            If String.IsNullOrEmpty(colNISN) OrElse String.IsNullOrEmpty(colNama) Then
                MessageBox.Show("File harus memiliki kolom header NISN dan Nama.", "Format Salah", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            ' Import rows
            Dim inserted As Integer = 0
            Dim skipped As Integer = 0
            Dim updated As Integer = 0

            For Each row As DataRow In dtExcel.Rows
                Try
                    Dim nisn = row(colMap(colNISN)).ToString().Trim()
                    If String.IsNullOrWhiteSpace(nisn) Then
                        skipped += 1
                        Continue For
                    End If

                    Dim nama = If(Not String.IsNullOrEmpty(colNama) AndAlso colMap.ContainsKey(colNama), row(colMap(colNama)).ToString().Trim(), String.Empty)
                    Dim kelas = If(Not String.IsNullOrEmpty(colKelas) AndAlso colMap.ContainsKey(colKelas), row(colMap(colKelas)).ToString().Trim(), String.Empty)
                    Dim jurusan = If(Not String.IsNullOrEmpty(colJurusan) AndAlso colMap.ContainsKey(colJurusan), row(colMap(colJurusan)).ToString().Trim(), String.Empty)
                    Dim tahun = If(Not String.IsNullOrEmpty(colTahun) AndAlso colMap.ContainsKey(colTahun), row(colMap(colTahun)).ToString().Trim(), String.Empty)

                    If siswaDAL.IsNISNExists(nisn) Then
                        If updateDuplicates Then
                            ' Find existing siswa and update
                            Dim existing = siswaDAL.Search(nisn).FirstOrDefault()
                            If existing IsNot Nothing Then
                                existing.NamaSiswa = nama
                                existing.Kelas = kelas
                                existing.Jurusan = jurusan
                                existing.TahunAjaran = If(String.IsNullOrWhiteSpace(tahun), DateTime.Now.Year.ToString() & "/" & (DateTime.Now.Year + 1).ToString(), tahun)
                                If siswaDAL.Update(existing) Then
                                    updated += 1
                                Else
                                    skipped += 1
                                End If
                            Else
                                skipped += 1
                            End If
                        Else
                            skipped += 1
                        End If
                        Continue For
                    End If

                    Dim siswa As New Siswa() With {
                        .NISN = nisn,
                        .NamaSiswa = nama,
                        .Kelas = kelas,
                        .Jurusan = jurusan,
                        .TahunAjaran = If(String.IsNullOrWhiteSpace(tahun), DateTime.Now.Year.ToString() & "/" & (DateTime.Now.Year + 1).ToString(), tahun)
                    }

                    If siswaDAL.Insert(siswa) Then
                        inserted += 1
                    Else
                        skipped += 1
                    End If

                Catch exRow As Exception
                    skipped += 1
                End Try
            Next

            LoadData()
            MessageBox.Show($"Import selesai. Inserted: {inserted}, Updated: {updated}, Skipped: {skipped}", "Selesai", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Catch oleEx As OleDbException
            MessageBox.Show("Error reading Excel: " & oleEx.Message & vbCrLf & "Pastikan provider OLEDB (ACE) terpasang untuk .xlsx, atau gunakan file .csv.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            MessageBox.Show("Error import: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            btnImportExcel.Enabled = True
        End Try
    End Sub

    Private Function FindColumnName(columns As ICollection(Of String), candidates As String()) As String
        For Each c In candidates
            For Each actual In columns
                If String.Equals(actual.Trim(), c.Trim(), StringComparison.OrdinalIgnoreCase) Then
                    Return actual
                End If
            Next
        Next
        ' fallback: try find partial matches
        For Each actual In columns
            For Each c In candidates
                If actual.IndexOf(c, StringComparison.OrdinalIgnoreCase) >= 0 Then
                    Return actual
                End If
            Next
        Next
        Return Nothing
    End Function

    Private Function ReadExcelToDataTable(filePath As String) As DataTable
        Dim ext = Path.GetExtension(filePath).ToLowerInvariant()

        If ext = ".csv" Then
            Return ReadCsvToDataTable(filePath)
        End If

        Dim connString As String = String.Empty

        If ext = ".xlsx" Then
            connString = $"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={filePath};Extended Properties=""Excel 12.0 Xml;HDR=YES;IMEX=1"";"
        ElseIf ext = ".xls" Then
            connString = $"Provider=Microsoft.Jet.OLEDB.4.0;Data Source={filePath};Extended Properties=""Excel 8.0;HDR=YES;IMEX=1"";"
        Else
            Throw New Exception("Format file tidak didukung.")
        End If

        Dim dt As New DataTable()
        Using conn As New OleDbConnection(connString)
            conn.Open()
            Dim schemaTable As DataTable = conn.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, Nothing)
            If schemaTable Is Nothing OrElse schemaTable.Rows.Count = 0 Then
                Throw New Exception("Tidak ditemukan sheet pada file Excel.")
            End If

            ' Take first sheet name and clean quotes if present
            Dim sheetNameRaw As String = schemaTable.Rows(0)("TABLE_NAME").ToString()
            Dim sheetName As String = sheetNameRaw
            If sheetName.StartsWith("'") AndAlso sheetName.EndsWith("'") Then
                sheetName = sheetName.Substring(1, sheetName.Length - 2)
            End If

            Dim query As String = $"SELECT * FROM [{sheetName}]"
            Using cmd As New OleDbCommand(query, conn)
                Using adapter As New OleDbDataAdapter(cmd)
                    adapter.Fill(dt)
                End Using
            End Using
        End Using

        Return dt
    End Function

    Private Function ReadCsvToDataTable(filePath As String) As DataTable
        Dim dt As New DataTable()
        Using sr As New StreamReader(filePath, Encoding.Default)
            Dim headerLine As String = Nothing
            While Not sr.EndOfStream
                headerLine = sr.ReadLine()
                If Not String.IsNullOrWhiteSpace(headerLine) Then Exit While
            End While

            If headerLine Is Nothing Then Return dt

            Dim headers = ParseCsvLine(headerLine)
            For Each h In headers
                dt.Columns.Add(h.Trim())
            Next

            While Not sr.EndOfStream
                Dim line = sr.ReadLine()
                If String.IsNullOrWhiteSpace(line) Then Continue While
                Dim fields = ParseCsvLine(line)
                Dim row As DataRow = dt.NewRow()
                For i As Integer = 0 To Math.Min(fields.Count - 1, dt.Columns.Count - 1)
                    row(i) = fields(i)
                Next
                dt.Rows.Add(row)
            End While
        End Using
        Return dt
    End Function

    ' Simple CSV parser supporting quoted fields
    Private Function ParseCsvLine(line As String) As List(Of String)
        Dim result As New List(Of String)()
        Dim cur As New StringBuilder()
        Dim inQuotes As Boolean = False
        Dim i As Integer = 0

        While i < line.Length
            Dim ch As Char = line(i)
            If ch = """"c Then
                If inQuotes AndAlso i + 1 < line.Length AndAlso line(i + 1) = """"c Then
                    ' escaped quote
                    cur.Append(""""c)
                    i += 1
                Else
                    inQuotes = Not inQuotes
                End If
            ElseIf ch = ","c AndAlso Not inQuotes Then
                result.Add(cur.ToString())
                cur.Clear()
            Else
                cur.Append(ch)
            End If
            i += 1
        End While

        result.Add(cur.ToString())
        Return result
    End Function

    Private Sub btnBatal_Click(sender As Object, e As EventArgs) Handles btnBatal.Click
        ClearForm()
    End Sub

    Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
        Dim keyword = txtSearch.Text.Trim()
        If String.IsNullOrWhiteSpace(keyword) Then
            LoadData()
        Else
            Dim list = siswaDAL.Search(keyword)
            FillDataGridFromList(list)
        End If
    End Sub
End Class