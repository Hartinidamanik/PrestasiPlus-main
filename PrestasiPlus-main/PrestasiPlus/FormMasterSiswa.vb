Imports System.IO
Imports ClosedXML.Excel
Imports MySql.Data.MySqlClient
Imports System.Text


Public Class FormMasterSiswa
    Private siswaDAL As New SiswaDAL()
    Private isEdit As Boolean = False
    Private currentId As Integer = 0

    Private Sub FormMasterSiswa_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.WindowState = FormWindowState.Maximized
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
    ' =========================================
    ' IMPORT EXCEL TANPA OLEDB (ClosedXML)
    ' =========================================
    Private Sub btnImportExcel_Click(sender As Object, e As EventArgs) Handles btnImportExcel.Click
        Dim ofd As New OpenFileDialog()
        ofd.Filter = "Excel Files|*.xlsx;*.xls"
        ofd.Title = "Pilih file Excel untuk diimport"

        If ofd.ShowDialog() <> DialogResult.OK Then Return

        Dim filePath = ofd.FileName
        If Not File.Exists(filePath) Then
            MessageBox.Show("File tidak ditemukan.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        Dim updateDuplicates As Boolean =
        (MessageBox.Show("Jika NISN duplikat ditemukan: update record yang ada? (No = skip)",
                         "Duplikat", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes)

        btnImportExcel.Enabled = False
        Try
            Dim dtExcel As DataTable = ReadExcelToDataTable(filePath)
            If dtExcel Is Nothing OrElse dtExcel.Rows.Count = 0 Then
                MessageBox.Show("File kosong atau format salah.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If

            ' Map kolom
            Dim colMap As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase)
            For Each c As DataColumn In dtExcel.Columns
                Dim key = c.ColumnName.Trim()
                If Not colMap.ContainsKey(key) Then colMap(key) = c.ColumnName
            Next

            ' Kandidat nama kolom
            Dim colNISN As String = FindColumnName(colMap.Keys, {"nisn"})
            Dim colNama As String = FindColumnName(colMap.Keys, {"nama", "nama siswa", "nama_siswa"})
            Dim colKelas As String = FindColumnName(colMap.Keys, {"kelas"})
            Dim colJurusan As String = FindColumnName(colMap.Keys, {"jurusan"})
            Dim colTahun As String = FindColumnName(colMap.Keys, {"tahun", "tahun ajaran", "tahun_ajaran"})

            If String.IsNullOrEmpty(colNISN) OrElse String.IsNullOrEmpty(colNama) Then
                MessageBox.Show("File harus memiliki kolom NISN dan Nama.", "Format Salah", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            ' Proses import
            Dim inserted As Integer = 0
            Dim updated As Integer = 0
            Dim skipped As Integer = 0

            For Each row As DataRow In dtExcel.Rows
                Try
                    Dim nisn = row(colMap(colNISN)).ToString().Trim()
                    If String.IsNullOrWhiteSpace(nisn) Then
                        skipped += 1
                        Continue For
                    End If

                    Dim nama = If(Not String.IsNullOrEmpty(colNama), row(colMap(colNama)).ToString().Trim(), "")
                    Dim kelas = If(Not String.IsNullOrEmpty(colKelas), row(colMap(colKelas)).ToString().Trim(), "")
                    Dim jurusan = If(Not String.IsNullOrEmpty(colJurusan), row(colMap(colJurusan)).ToString().Trim(), "")
                    Dim tahun = If(Not String.IsNullOrEmpty(colTahun), row(colMap(colTahun)).ToString().Trim(),
                               DateTime.Now.Year.ToString() & "/" & (DateTime.Now.Year + 1).ToString())

                    If siswaDAL.IsNISNExists(nisn) Then
                        If updateDuplicates Then
                            Dim existing = siswaDAL.Search(nisn).FirstOrDefault()
                            If existing IsNot Nothing Then
                                existing.NamaSiswa = nama
                                existing.Kelas = kelas
                                existing.Jurusan = jurusan
                                existing.TahunAjaran = tahun
                                If siswaDAL.Update(existing) Then updated += 1 Else skipped += 1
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
                    .TahunAjaran = tahun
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
            MessageBox.Show($"Import selesai!" & vbCrLf &
                        $"Inserted: {inserted}" & vbCrLf &
                        $"Updated: {updated}" & vbCrLf &
                        $"Skipped: {skipped}",
                        "Selesai", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Catch ex As Exception
            MessageBox.Show("Error saat import: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            btnImportExcel.Enabled = True
        End Try
    End Sub


    Private Function ReadExcelToDataTable(filePath As String) As DataTable
        Dim dt As New DataTable()
        Try
            Using workbook As New XLWorkbook(filePath)
                Dim ws = workbook.Worksheet(1)
                Dim firstRowUsed = ws.FirstRowUsed()

                ' Ambil kolom dari baris pertama
                For Each cell In firstRowUsed.CellsUsed()
                    dt.Columns.Add(cell.GetString().Trim())
                Next

                ' Ambil semua baris data setelah header
                Dim firstDataRow = firstRowUsed.RowBelow()
                For Each row In ws.RowsUsed()
                    ' Lewati header row
                    If row.RowNumber() <= firstRowUsed.RowNumber() Then Continue For

                    Dim dr As DataRow = dt.NewRow()
                    Dim i As Integer = 0
                    For Each cell In row.Cells(1, dt.Columns.Count)
                        dr(i) = cell.GetValue(Of String)().Trim()
                        i += 1
                    Next
                    dt.Rows.Add(dr)
                Next
            End Using
        Catch ex As Exception
            Throw New Exception("Gagal membaca Excel: " & ex.Message)
        End Try
        Return dt
    End Function


    Private Function FindColumnName(columns As ICollection(Of String), candidates As String()) As String
        For Each c In candidates
            For Each actual In columns
                If String.Equals(actual.Trim(), c.Trim(), StringComparison.OrdinalIgnoreCase) Then
                    Return actual
                End If
            Next
        Next
        ' fallback: cari yang mirip sebagian
        For Each actual In columns
            For Each c In candidates
                If actual.IndexOf(c, StringComparison.OrdinalIgnoreCase) >= 0 Then
                    Return actual
                End If
            Next
        Next
        Return Nothing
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

    Private Sub Label6_Click(sender As Object, e As EventArgs)
        Me.Close()
    End Sub


    Private Sub InputPenilaianToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles InputPenilaianToolStripMenuItem.Click
        FormPenilaian.Show()
    End Sub

    Private Sub HitungTOPSISToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles HitungTOPSISToolStripMenuItem.Click
        FormHitung.Show()
    End Sub

    Private Sub LihatHasilToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles LihatHasilToolStripMenuItem.Click
        FormHasil.Show()
    End Sub

    Private Sub LogoutToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles LogoutToolStripMenuItem.Click
        FormMain.Show()
    End Sub
    Private Sub BackupToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles BackupToolStripMenuItem.Click
        Try
            Dim downloadsPath As String = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads")
            Dim backupFile As String = Path.Combine(downloadsPath, $"Backup_PrestasiPlus_{DateTime.Now:yyyyMMdd_HHmmss}.sql")

            Dim laragonPath As String = "C:\laragon\bin\mysql"
            Dim dumpExe As String = ""
            If Directory.Exists(laragonPath) Then
                For Each d In Directory.GetDirectories(laragonPath)
                    Dim possiblePath = Path.Combine(d, "bin\mysqldump.exe")
                    If File.Exists(possiblePath) Then
                        dumpExe = possiblePath
                        Exit For
                    End If
                Next
            End If

            If dumpExe = "" Then
                MessageBox.Show("mysqldump.exe tidak ditemukan di Laragon.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            Dim psi As New ProcessStartInfo()
            psi.FileName = dumpExe
            psi.Arguments = "-u root --databases prestasi_plus"
            psi.RedirectStandardOutput = True
            psi.UseShellExecute = False
            psi.CreateNoWindow = True

            Dim process As New Process()
            process.StartInfo = psi
            process.Start()

            Dim output As String = process.StandardOutput.ReadToEnd()
            process.WaitForExit()

            File.WriteAllText(backupFile, output)

            If process.ExitCode = 0 AndAlso File.Exists(backupFile) Then
                MessageBox.Show($"Backup berhasil!{vbCrLf}File: {backupFile}", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                Throw New Exception("mysqldump gagal.")
            End If

        Catch ex As Exception
            MessageBox.Show("Backup gagal: " & ex.Message)
        End Try
    End Sub

    Private Sub AboutToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AboutToolStripMenuItem.Click
        Dim info As String =
            "Sistem Pendukung Keputusan (SPK) Penentuan Siswa Berprestasi" & vbCrLf &
            "Metode: TOPSIS" & vbCrLf &
            "Versi: 1.0.0" & vbCrLf &
            "Database: MySQL (Laragon)" & vbCrLf &
            "Pengembang: Kelompok 2 Bahasa Pemrogramman II" & vbCrLf &
            "Visual Basic .NET 2022" & vbCrLf &
            "© 2025 Semua Hak Dilindungi."

        MessageBox.Show(info, "Tentang Aplikasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub
End Class