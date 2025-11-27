Imports System.Data
Imports System.IO
Imports MySql.Data.MySqlClient

Public Class FormPenilaian
    ' DAL
    Private siswaDAL As New SiswaDAL()
    Private penilaianDAL As New PenilaianDAL()

    ' State
    Private isEdit As Boolean = False
    Private currentId As Integer = 0
    Private selectedSiswaId As Integer = 0

    ' ============================================
    ' FORM LOAD
    ' ============================================
    Private Sub FormPenilaian_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.WindowState = FormWindowState.Maximized
        InitializeForm()
        LoadSiswaComboBox()
        LoadDataPenilaian()
        ClearForm()

    End Sub

    Private Sub InitializeForm()
        ' Setup NumericUpDown agar bisa presisi desimal 6 digit
        For Each nud In {nudAkademik, nudKeaktifan, nudDisiplin}
            nud.Minimum = 0D
            nud.Maximum = 100D
            nud.DecimalPlaces = 6
            nud.Increment = 0.001D
        Next

        ' Setup DateTimePicker
        dtpTanggal.Value = Date.Today
        dtpTanggal.Format = DateTimePickerFormat.Short
    End Sub

    ' ============================================
    ' LOAD DATA
    ' ============================================
    Private Sub LoadSiswaComboBox()
        cmbSiswa.Items.Clear()
        cmbSiswa.Items.Add("-- Pilih Siswa --")

        Dim listSiswa = siswaDAL.GetAll()
        For Each s As Siswa In listSiswa
            cmbSiswa.Items.Add(s)
        Next

        cmbSiswa.DisplayMember = "NamaSiswa"
        cmbSiswa.ValueMember = "IdSiswa"
        cmbSiswa.SelectedIndex = 0
    End Sub

    Private Sub LoadDataPenilaian()
        dgvPenilaian.DataSource = Nothing
        Dim dt As New DataTable()
        dt.Columns.Add("ID", GetType(Integer))
        dt.Columns.Add("ID Siswa", GetType(Integer))
        dt.Columns.Add("NISN")
        dt.Columns.Add("Nama Siswa")
        dt.Columns.Add("Kelas")
        dt.Columns.Add("Akademik", GetType(Decimal))
        dt.Columns.Add("Keaktifan", GetType(Decimal))
        dt.Columns.Add("Disiplin", GetType(Decimal))
        dt.Columns.Add("Tanggal", GetType(Date))

        Dim listPenilaian = penilaianDAL.GetAll()
        For Each p As Penilaian In listPenilaian
            dt.Rows.Add(
                p.IdPenilaian,
                p.IdSiswa,
                p.NISN,
                p.NamaSiswa,
                p.Kelas,
                Math.Round(p.NilaiAkademik, 6, MidpointRounding.AwayFromZero),
                Math.Round(p.NilaiKeaktifan, 6, MidpointRounding.AwayFromZero),
                Math.Round(p.NilaiDisiplin, 6, MidpointRounding.AwayFromZero),
                p.TanggalPenilaian
            )
        Next

        dgvPenilaian.DataSource = dt
        dgvPenilaian.Columns("ID").Visible = False
        dgvPenilaian.Columns("ID Siswa").Visible = False

        dgvPenilaian.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

        lblTotal.Text = $"Total Penilaian: {listPenilaian.Count}"

        ' Format tampilan agar sesuai dengan DECIMAL(20,6)
        With dgvPenilaian
            .Columns("Akademik").DefaultCellStyle.Format = "N13"
            .Columns("Keaktifan").DefaultCellStyle.Format = "N13"
            .Columns("Disiplin").DefaultCellStyle.Format = "N13"
        End With
    End Sub

    ' ============================================
    ' COMBOBOX SELECTION
    ' ============================================
    Private Sub cmbSiswa_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbSiswa.SelectedIndexChanged
        If cmbSiswa.SelectedIndex > 0 Then
            Dim siswa As Siswa = CType(cmbSiswa.SelectedItem, Siswa)
            selectedSiswaId = siswa.IdSiswa
            lblSiswaInfo.Text = $"NISN: {siswa.NISN} | Kelas: {siswa.Kelas} | Jurusan: {siswa.Jurusan}"

            Dim existingPenilaian = penilaianDAL.GetBySiswaId(siswa.IdSiswa)
            If existingPenilaian IsNot Nothing AndAlso Not isEdit Then
                MessageBox.Show("Siswa ini sudah memiliki penilaian! Klik baris untuk edit.",
                                "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        Else
            selectedSiswaId = 0
            lblSiswaInfo.Text = ""
        End If
    End Sub

    ' ============================================
    ' DATAGRIDVIEW CELL CLICK
    ' ============================================
    Private Sub dgvPenilaian_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvPenilaian.CellClick
        If e.RowIndex >= 0 Then
            isEdit = True
            currentId = CInt(dgvPenilaian.Rows(e.RowIndex).Cells("ID").Value)
            selectedSiswaId = CInt(dgvPenilaian.Rows(e.RowIndex).Cells("ID Siswa").Value)

            nudAkademik.Value = Convert.ToDecimal(dgvPenilaian.Rows(e.RowIndex).Cells("Akademik").Value)
            nudKeaktifan.Value = Convert.ToDecimal(dgvPenilaian.Rows(e.RowIndex).Cells("Keaktifan").Value)
            nudDisiplin.Value = Convert.ToDecimal(dgvPenilaian.Rows(e.RowIndex).Cells("Disiplin").Value)

            Dim siswa = siswaDAL.GetById(selectedSiswaId)
            If siswa IsNot Nothing Then
                For i As Integer = 0 To cmbSiswa.Items.Count - 1
                    If TypeOf cmbSiswa.Items(i) Is Siswa Then
                        Dim s As Siswa = CType(cmbSiswa.Items(i), Siswa)
                        If s.IdSiswa = siswa.IdSiswa Then
                            cmbSiswa.SelectedIndex = i
                            Exit For
                        End If
                    End If
                Next
            End If

            btnSimpan.Text = "Update"
        End If
    End Sub

    ' ============================================
    ' BUTTON SIMPAN CLICK - FIXED
    ' ============================================
    Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
        If Not ValidateInput() Then Return

        Dim penilaian As New Penilaian() With {
            .IdSiswa = selectedSiswaId,
            .NilaiAkademik = Math.Round(nudAkademik.Value, 6, MidpointRounding.AwayFromZero),
            .NilaiKeaktifan = Math.Round(nudKeaktifan.Value, 6, MidpointRounding.AwayFromZero),
            .NilaiDisiplin = Math.Round(nudDisiplin.Value, 6, MidpointRounding.AwayFromZero),
            .TanggalPenilaian = dtpTanggal.Value
        }

        Dim sukses As Boolean = False

        If isEdit Then
            penilaian.IdPenilaian = currentId
            sukses = penilaianDAL.Update(penilaian)
        Else
            If penilaianDAL.IsPenilaianExists(selectedSiswaId) Then
                MessageBox.Show("Siswa ini sudah memiliki penilaian! Gunakan tombol Edit untuk mengubah.",
                                "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
            sukses = penilaianDAL.Insert(penilaian)
        End If

        If sukses Then
            MessageBox.Show("Penilaian berhasil disimpan!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadDataPenilaian()
            ClearForm()
        Else
            MessageBox.Show("Gagal menyimpan penilaian!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub

    ' ============================================
    ' BUTTON BATAL
    ' ============================================
    Private Sub btnBatal_Click(sender As Object, e As EventArgs) Handles btnBatal.Click
        ClearForm()
    End Sub

    ' ============================================
    ' BUTTON HAPUS
    ' ============================================
    Private Sub btnHapus_Click(sender As Object, e As EventArgs) Handles btnHapus.Click
        If Not isEdit Then
            MessageBox.Show("Pilih data yang akan dihapus!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If MessageBox.Show("Hapus penilaian siswa ini?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            If penilaianDAL.Delete(currentId) Then
                MessageBox.Show("Penilaian berhasil dihapus!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                LoadDataPenilaian()
                ClearForm()
            Else
                MessageBox.Show("Gagal menghapus penilaian!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        End If
    End Sub

    ' ============================================
    ' VALIDATION - FIXED untuk Decimal
    ' ============================================
    Private Function ValidateInput() As Boolean
        If cmbSiswa.SelectedIndex = 0 Then
            MessageBox.Show("Pilih siswa terlebih dahulu!", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If

        ' ✅ Validasi range untuk Decimal
        For Each nud In {nudAkademik, nudKeaktifan, nudDisiplin}
            If nud.Value < 0D OrElse nud.Value > 100D Then
                MessageBox.Show($"Nilai harus antara 0-100!{vbCrLf}Nilai sekarang: {nud.Value:N13}",
                              "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return False
            End If
        Next

        Return True
    End Function

    ' ============================================
    ' CLEAR FORM
    ' ============================================
    Private Sub ClearForm()
        cmbSiswa.SelectedIndex = 0
        nudAkademik.Value = 0D
        nudKeaktifan.Value = 0D
        nudDisiplin.Value = 0D
        dtpTanggal.Value = Date.Today
        lblSiswaInfo.Text = ""
        isEdit = False
        currentId = 0
        selectedSiswaId = 0
        btnSimpan.Text = "Simpan"
    End Sub

    ' ============================================
    ' SEARCH
    ' ============================================
    Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
        If String.IsNullOrWhiteSpace(txtSearch.Text) Then
            LoadDataPenilaian()
        Else
            SearchPenilaian(txtSearch.Text)
        End If
    End Sub

    Private Sub SearchPenilaian(keyword As String)
        dgvPenilaian.DataSource = Nothing
        Dim dt As New DataTable()
        dt.Columns.Add("ID", GetType(Integer))
        dt.Columns.Add("ID Siswa", GetType(Integer))
        dt.Columns.Add("NISN")
        dt.Columns.Add("Nama Siswa")
        dt.Columns.Add("Kelas")
        dt.Columns.Add("Akademik", GetType(Decimal))
        dt.Columns.Add("Keaktifan", GetType(Decimal))
        dt.Columns.Add("Disiplin", GetType(Decimal))
        dt.Columns.Add("Tanggal", GetType(Date))

        Dim listPenilaian = penilaianDAL.GetAll()
        For Each p As Penilaian In listPenilaian
            If p.NISN.Contains(keyword) OrElse p.NamaSiswa.ToLower().Contains(keyword.ToLower()) Then
                dt.Rows.Add(
                    p.IdPenilaian, p.IdSiswa, p.NISN, p.NamaSiswa, p.Kelas,
                    Math.Round(p.NilaiAkademik, 6, MidpointRounding.AwayFromZero),
                    Math.Round(p.NilaiKeaktifan, 6, MidpointRounding.AwayFromZero),
                    Math.Round(p.NilaiDisiplin, 6, MidpointRounding.AwayFromZero),
                    p.TanggalPenilaian
                )
            End If
        Next

        dgvPenilaian.DataSource = dt
        dgvPenilaian.Columns("ID").Visible = False
        dgvPenilaian.Columns("ID Siswa").Visible = False
        With dgvPenilaian
            .Columns("Akademik").DefaultCellStyle.Format = "N13"
            .Columns("Keaktifan").DefaultCellStyle.Format = "N13"
            .Columns("Disiplin").DefaultCellStyle.Format = "N13"
        End With
    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub

    Private Sub lblSiswaInfo_Click(sender As Object, e As EventArgs) Handles lblSiswaInfo.Click

    End Sub

    Private Sub nudAkademik_ValueChanged(sender As Object, e As EventArgs) Handles nudAkademik.ValueChanged

    End Sub

    Private Sub nudKeaktifan_ValueChanged(sender As Object, e As EventArgs) Handles nudKeaktifan.ValueChanged

    End Sub

    Private Sub nudDisiplin_ValueChanged(sender As Object, e As EventArgs) Handles nudDisiplin.ValueChanged

    End Sub

    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles Label2.Click

    End Sub

    Private Sub Label3_Click(sender As Object, e As EventArgs) Handles Label3.Click

    End Sub

    Private Sub Label4_Click(sender As Object, e As EventArgs) Handles Label4.Click

    End Sub

    Private Sub Panel2_Paint(sender As Object, e As PaintEventArgs)

    End Sub

    Private Sub dtpTanggal_ValueChanged(sender As Object, e As EventArgs) Handles dtpTanggal.ValueChanged

    End Sub

    Private Sub lblTotal_Click(sender As Object, e As EventArgs) Handles lblTotal.Click

    End Sub

    Private Sub Label5_Click(sender As Object, e As EventArgs) Handles Label5.Click

    End Sub

    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Panel1.Paint

    End Sub

    Private Sub dgvPenilaian_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvPenilaian.CellContentClick

    End Sub

    Private Sub Label6_Click(sender As Object, e As EventArgs)
        Me.Close()
    End Sub



    Private Sub LihatHasilToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles LihatHasilToolStripMenuItem.Click
        FormHasil.Show()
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

    Private Sub LogoutToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles LogoutToolStripMenuItem.Click
        FormMain.Show()
    End Sub

    Private Sub HitungTOPSISToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles HitungTOPSISToolStripMenuItem.Click
        FormHitung.Show()
    End Sub

    Private Sub InputPenilaianToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles InputPenilaianToolStripMenuItem.Click
        Me.Show()
    End Sub

    Private Sub SiswaToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SiswaToolStripMenuItem.Click

    End Sub
End Class