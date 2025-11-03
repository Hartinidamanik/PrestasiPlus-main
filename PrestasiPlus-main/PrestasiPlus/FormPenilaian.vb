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
        InitializeForm()
        LoadSiswaComboBox()
        LoadDataPenilaian()
        ClearForm()
    End Sub

    Private Sub InitializeForm()
        ' Setup NumericUpDown
        nudAkademik.Minimum = 0
        nudAkademik.Maximum = 100
        nudAkademik.Value = 0

        nudKeaktifan.Minimum = 0
        nudKeaktifan.Maximum = 100
        nudKeaktifan.Value = 0

        nudDisiplin.Minimum = 0
        nudDisiplin.Maximum = 100
        nudDisiplin.Value = 0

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
        dt.Columns.Add("Akademik", GetType(Integer))
        dt.Columns.Add("Keaktifan", GetType(Integer))
        dt.Columns.Add("Disiplin", GetType(Integer))
        dt.Columns.Add("Tanggal", GetType(Date))

        Dim listPenilaian = penilaianDAL.GetAll()
        For Each p As Penilaian In listPenilaian
            dt.Rows.Add(p.IdPenilaian, p.IdSiswa, p.NISN, p.NamaSiswa, p.Kelas,
                       p.NilaiAkademik, p.NilaiKeaktifan, p.NilaiDisiplin, p.TanggalPenilaian)
        Next

        dgvPenilaian.DataSource = dt
        dgvPenilaian.Columns("ID").Visible = False
        dgvPenilaian.Columns("ID Siswa").Visible = False

        ' Auto resize columns
        dgvPenilaian.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

        lblTotal.Text = $"Total Penilaian: {listPenilaian.Count}"
    End Sub

    ' ============================================
    ' COMBOBOX SELECTION CHANGED
    ' ============================================
    Private Sub cmbSiswa_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbSiswa.SelectedIndexChanged
        If cmbSiswa.SelectedIndex > 0 Then
            Dim siswa As Siswa = CType(cmbSiswa.SelectedItem, Siswa)
            selectedSiswaId = siswa.IdSiswa

            ' Show siswa info
            lblSiswaInfo.Text = $"NISN: {siswa.NISN} | Kelas: {siswa.Kelas} | Jurusan: {siswa.Jurusan}"

            ' Check if already has penilaian
            Dim existingPenilaian = penilaianDAL.GetBySiswaId(siswa.IdSiswa)
            If existingPenilaian IsNot Nothing And Not isEdit Then
                MessageBox.Show("Siswa ini sudah memiliki penilaian! Click row untuk edit.",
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

            ' Load data to form
            nudAkademik.Value = CInt(dgvPenilaian.Rows(e.RowIndex).Cells("Akademik").Value)
            nudKeaktifan.Value = CInt(dgvPenilaian.Rows(e.RowIndex).Cells("Keaktifan").Value)
            nudDisiplin.Value = CInt(dgvPenilaian.Rows(e.RowIndex).Cells("Disiplin").Value)

            ' Select siswa in combobox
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
    ' BUTTON SIMPAN CLICK
    ' ============================================
    Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
        If Not ValidateInput() Then
            Return
        End If

        Dim penilaian As New Penilaian() With {
            .IdSiswa = selectedSiswaId,
            .NilaiAkademik = CInt(nudAkademik.Value),
            .NilaiKeaktifan = CInt(nudKeaktifan.Value),
            .NilaiDisiplin = CInt(nudDisiplin.Value),
            .TanggalPenilaian = dtpTanggal.Value
        }

        If isEdit Then
            ' Update existing
            penilaian.IdPenilaian = currentId
            If penilaianDAL.Update(penilaian) Then
                MessageBox.Show("Penilaian berhasil diupdate!", "Sukses",
                              MessageBoxButtons.OK, MessageBoxIcon.Information)
                LoadDataPenilaian()
                ClearForm()
            Else
                MessageBox.Show("Gagal update penilaian!", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Else
            ' Check if already exists
            If penilaianDAL.IsPenilaianExists(selectedSiswaId) Then
                MessageBox.Show("Siswa ini sudah memiliki penilaian! Gunakan tombol Edit untuk mengubah.",
                              "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            ' Insert new
            If penilaianDAL.Insert(penilaian) Then
                MessageBox.Show("Penilaian berhasil ditambahkan!", "Sukses",
                              MessageBoxButtons.OK, MessageBoxIcon.Information)
                LoadDataPenilaian()
                ClearForm()
            Else
                MessageBox.Show("Gagal menambahkan penilaian!", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        End If
    End Sub

    ' ============================================
    ' BUTTON BATAL CLICK
    ' ============================================
    Private Sub btnBatal_Click(sender As Object, e As EventArgs) Handles btnBatal.Click
        ClearForm()
    End Sub

    ' ============================================
    ' BUTTON HAPUS CLICK
    ' ============================================
    Private Sub btnHapus_Click(sender As Object, e As EventArgs) Handles btnHapus.Click
        If Not isEdit Then
            MessageBox.Show("Pilih data yang akan dihapus!", "Peringatan",
                          MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim result = MessageBox.Show("Hapus penilaian siswa ini?", "Konfirmasi",
                                     MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If result = DialogResult.Yes Then
            If penilaianDAL.Delete(currentId) Then
                MessageBox.Show("Penilaian berhasil dihapus!", "Sukses",
                              MessageBoxButtons.OK, MessageBoxIcon.Information)
                LoadDataPenilaian()
                ClearForm()
            Else
                MessageBox.Show("Gagal menghapus penilaian!", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        End If
    End Sub

    ' ============================================
    ' VALIDATION
    ' ============================================
    Private Function ValidateInput() As Boolean
        If cmbSiswa.SelectedIndex = 0 Then
            MessageBox.Show("Pilih siswa terlebih dahulu!", "Validasi",
                          MessageBoxButtons.OK, MessageBoxIcon.Warning)
            cmbSiswa.Focus()
            Return False
        End If

        If nudAkademik.Value < 0 Or nudAkademik.Value > 100 Then
            MessageBox.Show("Nilai Akademik harus antara 0-100!", "Validasi",
                          MessageBoxButtons.OK, MessageBoxIcon.Warning)
            nudAkademik.Focus()
            Return False
        End If

        If nudKeaktifan.Value < 0 Or nudKeaktifan.Value > 100 Then
            MessageBox.Show("Nilai Keaktifan harus antara 0-100!", "Validasi",
                          MessageBoxButtons.OK, MessageBoxIcon.Warning)
            nudKeaktifan.Focus()
            Return False
        End If

        If nudDisiplin.Value < 0 Or nudDisiplin.Value > 100 Then
            MessageBox.Show("Nilai Disiplin harus antara 0-100!", "Validasi",
                          MessageBoxButtons.OK, MessageBoxIcon.Warning)
            nudDisiplin.Focus()
            Return False
        End If

        Return True
    End Function

    ' ============================================
    ' CLEAR FORM
    ' ============================================
    Private Sub ClearForm()
        cmbSiswa.SelectedIndex = 0
        nudAkademik.Value = 0
        nudKeaktifan.Value = 0
        nudDisiplin.Value = 0
        dtpTanggal.Value = Date.Today
        lblSiswaInfo.Text = ""

        isEdit = False
        currentId = 0
        selectedSiswaId = 0

        btnSimpan.Text = "Simpan"
    End Sub

    ' ============================================
    ' SEARCH TEXTBOX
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
        dt.Columns.Add("Akademik", GetType(Integer))
        dt.Columns.Add("Keaktifan", GetType(Integer))
        dt.Columns.Add("Disiplin", GetType(Integer))
        dt.Columns.Add("Tanggal", GetType(Date))

        Dim listPenilaian = penilaianDAL.GetAll()
        For Each p As Penilaian In listPenilaian
            If p.NISN.Contains(keyword) Or p.NamaSiswa.ToLower().Contains(keyword.ToLower()) Then
                dt.Rows.Add(p.IdPenilaian, p.IdSiswa, p.NISN, p.NamaSiswa, p.Kelas,
                           p.NilaiAkademik, p.NilaiKeaktifan, p.NilaiDisiplin, p.TanggalPenilaian)
            End If
        Next

        dgvPenilaian.DataSource = dt
        dgvPenilaian.Columns("ID").Visible = False
        dgvPenilaian.Columns("ID Siswa").Visible = False
    End Sub

    Private Sub Label6_Click(sender As Object, e As EventArgs) Handles Label6.Click

    End Sub
End Class