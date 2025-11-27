Imports System.Windows.Forms
Imports System.IO
Imports MySql.Data.MySqlClient

Public Class FormHitung
    Private penilaianDAL As New PenilaianDAL()
    Private kriteriaDAL As New KriteriaDAL()
    Private hasilDAL As New HasilTOPSISDAL()
    Private topsisCalculator As TOPSISCalculator

    Private dgvPenilaian As DataGridView
    Private tabControlMain As TabControl
    Private btnTambahKriteria As Button
    Private btnEditKriteria As Button
    Private btnHapusKriteria As Button

    Private Sub FormHitung_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.WindowState = FormWindowState.Maximized
        SetupTabControl()
        LoadDataPenilaian()
        LoadKriteria()
        progressBar.Visible = False
        lblStatus.Visible = False
        SetupDataGridViewStyles()
    End Sub

    Private Sub SetupTabControl()
        If tabControlMain IsNot Nothing Then Return

        If dgvKriteria Is Nothing Then
            dgvKriteria = New DataGridView()
        End If

        tabControlMain = New TabControl()
        tabControlMain.Name = "tabControlMain"
        tabControlMain.Location = dgvKriteria.Location
        tabControlMain.Size = dgvKriteria.Size
        tabControlMain.Anchor = dgvKriteria.Anchor

        Dim tpPenilaian As New TabPage("Penilaian")
        Dim tpKriteria As New TabPage("Kriteria")

        ' Panel untuk tombol kriteria
        Dim panelKriteriaButtons As New Panel()
        panelKriteriaButtons.Dock = DockStyle.Top
        panelKriteriaButtons.Height = 60
        panelKriteriaButtons.BackColor = Color.WhiteSmoke

        btnTambahKriteria = New Button()
        btnTambahKriteria.Text = "➕ Tambah"
        btnTambahKriteria.Size = New Size(120, 40)
        btnTambahKriteria.Location = New Point(10, 10)
        btnTambahKriteria.BackColor = Color.FromArgb(46, 204, 113)
        btnTambahKriteria.ForeColor = Color.White
        btnTambahKriteria.FlatStyle = FlatStyle.Flat
        btnTambahKriteria.FlatAppearance.BorderSize = 0
        btnTambahKriteria.Cursor = Cursors.Hand
        btnTambahKriteria.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        AddHandler btnTambahKriteria.Click, AddressOf btnTambahKriteria_Click

        btnEditKriteria = New Button()
        btnEditKriteria.Text = "✏️ Edit"
        btnEditKriteria.Size = New Size(120, 40)
        btnEditKriteria.Location = New Point(140, 10)
        btnEditKriteria.BackColor = Color.FromArgb(52, 152, 219)
        btnEditKriteria.ForeColor = Color.White
        btnEditKriteria.FlatStyle = FlatStyle.Flat
        btnEditKriteria.FlatAppearance.BorderSize = 0
        btnEditKriteria.Cursor = Cursors.Hand
        btnEditKriteria.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        AddHandler btnEditKriteria.Click, AddressOf btnEditKriteria_Click

        btnHapusKriteria = New Button()
        btnHapusKriteria.Text = "🗑️ Hapus"
        btnHapusKriteria.Size = New Size(120, 40)
        btnHapusKriteria.Location = New Point(270, 10)
        btnHapusKriteria.BackColor = Color.FromArgb(231, 76, 60)
        btnHapusKriteria.ForeColor = Color.White
        btnHapusKriteria.FlatStyle = FlatStyle.Flat
        btnHapusKriteria.FlatAppearance.BorderSize = 0
        btnHapusKriteria.Cursor = Cursors.Hand
        btnHapusKriteria.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        AddHandler btnHapusKriteria.Click, AddressOf btnHapusKriteria_Click

        panelKriteriaButtons.Controls.AddRange({btnTambahKriteria, btnEditKriteria, btnHapusKriteria})

        dgvPenilaian = New DataGridView() With {
            .Name = "dgvPenilaian",
            .Dock = DockStyle.Fill,
            .ReadOnly = True,
            .AllowUserToAddRows = False,
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        }

        Me.Controls.Remove(dgvKriteria)
        dgvKriteria.Dock = DockStyle.Fill
        dgvKriteria.ReadOnly = True
        dgvKriteria.AllowUserToAddRows = False
        dgvKriteria.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

        tpPenilaian.Controls.Add(dgvPenilaian)
        tpKriteria.Controls.Add(dgvKriteria)
        tpKriteria.Controls.Add(panelKriteriaButtons)

        tabControlMain.TabPages.Add(tpPenilaian)
        tabControlMain.TabPages.Add(tpKriteria)

        Me.Controls.Add(tabControlMain)
        tabControlMain.BringToFront()
    End Sub

    Private Sub SetupDataGridViewStyles()
        ' Style untuk dgvPenilaian
        With dgvPenilaian
            .BackgroundColor = Color.White
            .BorderStyle = BorderStyle.None
            .CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
            .ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
            .ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 152, 219)
            .ColumnHeadersDefaultCellStyle.ForeColor = Color.White
            .ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 10, FontStyle.Bold)
            .ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            .ColumnHeadersHeight = 40
            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(46, 204, 113)
            .DefaultCellStyle.SelectionForeColor = Color.White
            .DefaultCellStyle.Font = New Font("Segoe UI", 9)
            .EnableHeadersVisualStyles = False
            .RowHeadersVisible = False
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect
            .AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 248, 255)
        End With

        ' Style untuk dgvKriteria
        With dgvKriteria
            .BackgroundColor = Color.White
            .BorderStyle = BorderStyle.None
            .CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
            .ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
            .ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(155, 89, 182)
            .ColumnHeadersDefaultCellStyle.ForeColor = Color.White
            .ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 10, FontStyle.Bold)
            .ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            .ColumnHeadersHeight = 40
            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(142, 68, 173)
            .DefaultCellStyle.SelectionForeColor = Color.White
            .DefaultCellStyle.Font = New Font("Segoe UI", 9)
            .EnableHeadersVisualStyles = False
            .RowHeadersVisible = False
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect
            .AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 245, 255)
        End With

        ' Style untuk dgvDetailTOPSIS
        With dgvDetailTOPSIS
            .BackgroundColor = Color.White
            .BorderStyle = BorderStyle.None
            .CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
            .ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
            .ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 73, 94)
            .ColumnHeadersDefaultCellStyle.ForeColor = Color.White
            .ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 10, FontStyle.Bold)
            .ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            .ColumnHeadersHeight = 40
            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(41, 128, 185)
            .DefaultCellStyle.SelectionForeColor = Color.White
            .DefaultCellStyle.Font = New Font("Segoe UI", 9)
            .EnableHeadersVisualStyles = False
            .RowHeadersVisible = False
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect
            .AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(236, 240, 241)
        End With
    End Sub

    Private Sub LoadDataPenilaian()
        If dgvPenilaian Is Nothing Then SetupTabControl()

        dgvPenilaian.DataSource = Nothing
        Dim dt As New DataTable()
        dt.Columns.Add("NISN")
        dt.Columns.Add("Nama Siswa")
        dt.Columns.Add("Kelas")
        dt.Columns.Add("Akademik", GetType(Decimal))
        dt.Columns.Add("Keaktifan", GetType(Decimal))
        dt.Columns.Add("Disiplin", GetType(Decimal))

        Dim listPenilaian = penilaianDAL.GetAll()
        For Each p As Penilaian In listPenilaian
            dt.Rows.Add(p.NISN, p.NamaSiswa, p.Kelas,
                        Math.Round(p.NilaiAkademik, 6, MidpointRounding.AwayFromZero),
                        Math.Round(p.NilaiKeaktifan, 6, MidpointRounding.AwayFromZero),
                        Math.Round(p.NilaiDisiplin, 6, MidpointRounding.AwayFromZero))
        Next

        dgvPenilaian.DataSource = dt

        With dgvPenilaian
            .Columns("Akademik").DefaultCellStyle.Format = "N13"
            .Columns("Keaktifan").DefaultCellStyle.Format = "N13"
            .Columns("Disiplin").DefaultCellStyle.Format = "N13"
        End With

        lblTotalData.Text = $"Total Data: {listPenilaian.Count} siswa"
    End Sub

    Private Sub LoadKriteria()
        dgvKriteria.DataSource = Nothing
        Dim dt As New DataTable()
        dt.Columns.Add("ID", GetType(Integer))
        dt.Columns.Add("Kriteria")
        dt.Columns.Add("Bobot")
        dt.Columns.Add("Tipe")

        For Each k As Kriteria In kriteriaDAL.GetAll()
            ' Gunakan ID yang sesuai dengan property Kriteria
            Dim idKriteria As Integer = 0
            Try
                ' Coba akses ID dengan berbagai kemungkinan nama property
                If k.GetType().GetProperty("IdKriteria") IsNot Nothing Then
                    idKriteria = CInt(k.GetType().GetProperty("IdKriteria").GetValue(k))
                ElseIf k.GetType().GetProperty("Id") IsNot Nothing Then
                    idKriteria = CInt(k.GetType().GetProperty("Id").GetValue(k))
                End If
            Catch
                idKriteria = 0
            End Try

            dt.Rows.Add(idKriteria, k.NamaKriteria, k.Bobot.ToString("P2"), k.Tipe)
        Next

        dgvKriteria.DataSource = dt
        If dgvKriteria.Columns.Contains("ID") Then
            dgvKriteria.Columns("ID").Visible = False
        End If

    End Sub

    ' ========== CRUD KRITERIA ==========
    Private Sub btnTambahKriteria_Click(sender As Object, e As EventArgs)
        Using frmInput As New Form()
            frmInput.Text = "Tambah Kriteria"
            frmInput.Size = New Size(450, 300)
            frmInput.StartPosition = FormStartPosition.CenterParent
            frmInput.FormBorderStyle = FormBorderStyle.FixedDialog
            frmInput.MaximizeBox = False
            frmInput.MinimizeBox = False

            Dim lblNama As New Label() With {.Text = "Nama Kriteria:", .Location = New Point(20, 20), .AutoSize = True}
            Dim txtNama As New TextBox() With {.Location = New Point(20, 45), .Size = New Size(390, 25)}

            Dim lblBobot As New Label() With {.Text = "Bobot (0-1):", .Location = New Point(20, 80), .AutoSize = True}
            Dim numBobot As New NumericUpDown() With {
                .Location = New Point(20, 105),
                .Size = New Size(390, 25),
                .DecimalPlaces = 2,
                .Minimum = 0,
                .Maximum = 1,
                .Increment = 0.01D,
                .Value = 0.33D
            }

            Dim lblTipe As New Label() With {.Text = "Tipe:", .Location = New Point(20, 140), .AutoSize = True}
            Dim cboTipe As New ComboBox() With {
                .Location = New Point(20, 165),
                .Size = New Size(390, 25),
                .DropDownStyle = ComboBoxStyle.DropDownList
            }
            cboTipe.Items.AddRange({"Benefit", "Cost"})
            cboTipe.SelectedIndex = 0

            Dim btnSave As New Button() With {
                .Text = "Simpan",
                .Location = New Point(210, 220),
                .Size = New Size(100, 35),
                .BackColor = Color.FromArgb(46, 204, 113),
                .ForeColor = Color.White,
                .FlatStyle = FlatStyle.Flat,
                .Cursor = Cursors.Hand
            }
            btnSave.FlatAppearance.BorderSize = 0

            Dim btnCancel As New Button() With {
                .Text = "Batal",
                .Location = New Point(320, 220),
                .Size = New Size(90, 35),
                .BackColor = Color.FromArgb(189, 195, 199),
                .ForeColor = Color.White,
                .FlatStyle = FlatStyle.Flat,
                .Cursor = Cursors.Hand,
                .DialogResult = DialogResult.Cancel
            }
            btnCancel.FlatAppearance.BorderSize = 0

            AddHandler btnSave.Click, Sub()
                                          If String.IsNullOrWhiteSpace(txtNama.Text) Then
                                              ShowStyledMessage("Nama kriteria harus diisi!", "Validasi", MessageBoxIcon.Warning)
                                              Return
                                          End If

                                          ' Gunakan metode manual untuk insert ke database
                                          Try
                                              Dim db As DatabaseConnection = DatabaseConnection.Instance
                                              Using conn As MySqlConnection = db.GetConnection()
                                                  conn.Open()
                                                  Dim sql As String = "INSERT INTO master_kriteria (nama_kriteria, bobot, tipe) VALUES (@nama, @bobot, @tipe)"
                                                  Using cmd As New MySqlCommand(sql, conn)
                                                      cmd.Parameters.AddWithValue("@nama", txtNama.Text.Trim())
                                                      cmd.Parameters.AddWithValue("@bobot", numBobot.Value)
                                                      cmd.Parameters.AddWithValue("@tipe", cboTipe.SelectedItem.ToString())

                                                      If cmd.ExecuteNonQuery() > 0 Then
                                                          ShowStyledMessage("Kriteria berhasil ditambahkan!", "Sukses", MessageBoxIcon.Information)
                                                          LoadKriteria()
                                                          frmInput.Close()
                                                      Else
                                                          ShowStyledMessage("Gagal menambahkan kriteria!", "Error", MessageBoxIcon.Error)
                                                      End If
                                                  End Using
                                              End Using
                                          Catch ex As Exception
                                              ShowStyledMessage("Error: " & ex.Message, "Error", MessageBoxIcon.Error)
                                          End Try
                                      End Sub

            frmInput.Controls.AddRange({lblNama, txtNama, lblBobot, numBobot, lblTipe, cboTipe, btnSave, btnCancel})
            frmInput.ShowDialog()
        End Using
    End Sub

    Private Sub btnEditKriteria_Click(sender As Object, e As EventArgs)
        If dgvKriteria.SelectedRows.Count = 0 Then
            ShowStyledMessage("Pilih kriteria yang akan diedit!", "Peringatan", MessageBoxIcon.Warning)
            Return
        End If

        Dim row = dgvKriteria.SelectedRows(0)
        Dim idKriteria As Integer = CInt(row.Cells("ID").Value)

        ' Cari kriteria berdasarkan ID
        Dim selectedKriteria As Kriteria = Nothing
        For Each k As Kriteria In kriteriaDAL.GetAll()
            Dim kId As Integer = 0
            Try
                If k.GetType().GetProperty("IdKriteria") IsNot Nothing Then
                    kId = CInt(k.GetType().GetProperty("IdKriteria").GetValue(k))
                ElseIf k.GetType().GetProperty("Id") IsNot Nothing Then
                    kId = CInt(k.GetType().GetProperty("Id").GetValue(k))
                End If
            Catch
            End Try

            If kId = idKriteria Then
                selectedKriteria = k
                Exit For
            End If
        Next

        If selectedKriteria Is Nothing Then
            ShowStyledMessage("Kriteria tidak ditemukan!", "Error", MessageBoxIcon.Error)
            Return
        End If

        Using frmInput As New Form()
            frmInput.Text = "Edit Kriteria"
            frmInput.Size = New Size(450, 300)
            frmInput.StartPosition = FormStartPosition.CenterParent
            frmInput.FormBorderStyle = FormBorderStyle.FixedDialog
            frmInput.MaximizeBox = False
            frmInput.MinimizeBox = False

            Dim lblNama As New Label() With {.Text = "Nama Kriteria:", .Location = New Point(20, 20), .AutoSize = True}
            Dim txtNama As New TextBox() With {.Location = New Point(20, 45), .Size = New Size(390, 25), .Text = selectedKriteria.NamaKriteria}

            Dim lblBobot As New Label() With {.Text = "Bobot (0-1):", .Location = New Point(20, 80), .AutoSize = True}
            Dim numBobot As New NumericUpDown() With {
                .Location = New Point(20, 105),
                .Size = New Size(390, 25),
                .DecimalPlaces = 2,
                .Minimum = 0,
                .Maximum = 1,
                .Increment = 0.01D,
                .Value = selectedKriteria.Bobot
            }

            Dim lblTipe As New Label() With {.Text = "Tipe:", .Location = New Point(20, 140), .AutoSize = True}
            Dim cboTipe As New ComboBox() With {
                .Location = New Point(20, 165),
                .Size = New Size(390, 25),
                .DropDownStyle = ComboBoxStyle.DropDownList
            }
            cboTipe.Items.AddRange({"Benefit", "Cost"})
            cboTipe.SelectedItem = selectedKriteria.Tipe

            Dim btnSave As New Button() With {
                .Text = "Update",
                .Location = New Point(210, 220),
                .Size = New Size(100, 35),
                .BackColor = Color.FromArgb(52, 152, 219),
                .ForeColor = Color.White,
                .FlatStyle = FlatStyle.Flat,
                .Cursor = Cursors.Hand
            }
            btnSave.FlatAppearance.BorderSize = 0

            Dim btnCancel As New Button() With {
                .Text = "Batal",
                .Location = New Point(320, 220),
                .Size = New Size(90, 35),
                .BackColor = Color.FromArgb(189, 195, 199),
                .ForeColor = Color.White,
                .FlatStyle = FlatStyle.Flat,
                .Cursor = Cursors.Hand,
                .DialogResult = DialogResult.Cancel
            }
            btnCancel.FlatAppearance.BorderSize = 0

            AddHandler btnSave.Click, Sub()
                                          If String.IsNullOrWhiteSpace(txtNama.Text) Then
                                              ShowStyledMessage("Nama kriteria harus diisi!", "Validasi", MessageBoxIcon.Warning)
                                              Return
                                          End If

                                          ' Update langsung ke database
                                          Try
                                              Dim db As DatabaseConnection = DatabaseConnection.Instance
                                              Using conn As MySqlConnection = db.GetConnection()
                                                  conn.Open()
                                                  Dim sql As String = "UPDATE master_kriteria SET nama_kriteria=@nama, bobot=@bobot, tipe=@tipe WHERE id_kriteria=@id"
                                                  Using cmd As New MySqlCommand(sql, conn)
                                                      cmd.Parameters.AddWithValue("@nama", txtNama.Text.Trim())
                                                      cmd.Parameters.AddWithValue("@bobot", numBobot.Value)
                                                      cmd.Parameters.AddWithValue("@tipe", cboTipe.SelectedItem.ToString())
                                                      cmd.Parameters.AddWithValue("@id", idKriteria)

                                                      If cmd.ExecuteNonQuery() > 0 Then
                                                          ShowStyledMessage("Kriteria berhasil diupdate!", "Sukses", MessageBoxIcon.Information)
                                                          LoadKriteria()
                                                          frmInput.Close()
                                                      Else
                                                          ShowStyledMessage("Gagal mengupdate kriteria!", "Error", MessageBoxIcon.Error)
                                                      End If
                                                  End Using
                                              End Using
                                          Catch ex As Exception
                                              ShowStyledMessage("Error: " & ex.Message, "Error", MessageBoxIcon.Error)
                                          End Try
                                      End Sub

            frmInput.Controls.AddRange({lblNama, txtNama, lblBobot, numBobot, lblTipe, cboTipe, btnSave, btnCancel})
            frmInput.ShowDialog()
        End Using
    End Sub

    Private Sub btnHapusKriteria_Click(sender As Object, e As EventArgs)
        If dgvKriteria.SelectedRows.Count = 0 Then
            ShowStyledMessage("Pilih kriteria yang akan dihapus!", "Peringatan", MessageBoxIcon.Warning)
            Return
        End If

        Dim row = dgvKriteria.SelectedRows(0)
        Dim namaKriteria As String = row.Cells("Kriteria").Value.ToString()
        Dim idKriteria As Integer = CInt(row.Cells("ID").Value)

        If ShowStyledConfirmation($"Yakin ingin menghapus kriteria '{namaKriteria}'?", "Konfirmasi Hapus") = DialogResult.Yes Then
            Try
                Dim db As DatabaseConnection = DatabaseConnection.Instance
                Using conn As MySqlConnection = db.GetConnection()
                    conn.Open()
                    Dim sql As String = "DELETE FROM master_kriteria WHERE id_kriteria=@id"
                    Using cmd As New MySqlCommand(sql, conn)
                        cmd.Parameters.AddWithValue("@id", idKriteria)

                        If cmd.ExecuteNonQuery() > 0 Then
                            ShowStyledMessage("Kriteria berhasil dihapus!", "Sukses", MessageBoxIcon.Information)
                            LoadKriteria()
                        Else
                            ShowStyledMessage("Gagal menghapus kriteria!", "Error", MessageBoxIcon.Error)
                        End If
                    End Using
                End Using
            Catch ex As Exception
                ShowStyledMessage("Error: " & ex.Message, "Error", MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    Private Sub btnHitung_Click(sender As Object, e As EventArgs) Handles btnHitung.Click
        btnHitung.Enabled = False
        progressBar.Value = 0
        progressBar.Visible = True
        lblStatus.Visible = True
        lblStatus.Text = "Preparing..."

        Try
            Dim listPenilaian = penilaianDAL.GetAll()
            If listPenilaian.Count = 0 Then
                ShowStyledMessage("Belum ada data penilaian!", "Peringatan", MessageBoxIcon.Warning)
                Return
            End If

            If listPenilaian.Count < 3 Then
                ShowStyledMessage("Minimal 3 data penilaian untuk perhitungan TOPSIS!", "Peringatan", MessageBoxIcon.Warning)
                Return
            End If

            Dim totalBobot = kriteriaDAL.GetTotalBobot()
            If Math.Abs(totalBobot - 1D) > 0.01D Then
                ShowStyledMessage($"Total bobot kriteria harus = 100% (saat ini: {totalBobot:P})", "Error", MessageBoxIcon.Error)
                Return
            End If

            If ShowStyledConfirmation("Mulai perhitungan TOPSIS?", "Konfirmasi") = DialogResult.No Then
                Return
            End If

            lblStatus.Text = "Loading data..."
            progressBar.Value = 20
            Application.DoEvents()

            topsisCalculator = New TOPSISCalculator()
            Dim listKriteria = kriteriaDAL.GetAll()
            topsisCalculator.LoadData(listKriteria, listPenilaian)

            lblStatus.Text = "Menghitung TOPSIS..."
            progressBar.Value = 40
            Application.DoEvents()

            Dim hasilList = topsisCalculator.Calculate()
            If hasilList Is Nothing OrElse hasilList.Count = 0 Then
                ShowStyledMessage("Perhitungan selesai namun tidak ada hasil.", "Info", MessageBoxIcon.Information)
                Return
            End If

            lblStatus.Text = "Menyimpan hasil..."
            progressBar.Value = 70
            Application.DoEvents()

            If SaveResultsWithTanggal(hasilList) Then
                progressBar.Value = 100
                lblStatus.Text = "Selesai!"

                Dim dtDetail = topsisCalculator.GetDetailPerhitungan()
                dgvDetailTOPSIS.DataSource = dtDetail
                dgvDetailTOPSIS.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells

                ShowStyledMessage($"Perhitungan TOPSIS berhasil!{vbCrLf}Total: {hasilList.Count} siswa", "Sukses", MessageBoxIcon.Information)

                If ShowStyledConfirmation("Lihat hasil ranking sekarang?", "Lihat Hasil") = DialogResult.Yes Then
                    Using frmHasil As New FormHasil()
                        frmHasil.ShowDialog()
                    End Using
                End If
            Else
                ShowStyledMessage("Gagal menyimpan hasil!", "Error", MessageBoxIcon.Error)
            End If

        Catch ex As Exception
            LogError(ex)
            ShowStyledMessage("Error: " & ex.Message, "Error", MessageBoxIcon.Error)
        Finally
            btnHitung.Enabled = True
            progressBar.Value = 0
            progressBar.Visible = False
            lblStatus.Visible = False
        End Try
    End Sub

    Private Function SaveResultsWithTanggal(hasilList As List(Of HasilTOPSIS)) As Boolean
        If hasilList Is Nothing OrElse hasilList.Count = 0 Then
            Throw New ArgumentException("hasilList kosong")
        End If

        Dim periode As String = hasilList(0).Periode

        Try
            Dim db As DatabaseConnection = DatabaseConnection.Instance
            Using conn As MySqlConnection = db.GetConnection()
                conn.Open()
                Using tran = conn.BeginTransaction()
                    Using cmdDel As New MySqlCommand("DELETE FROM hasil_topsis WHERE periode = @periode", conn, tran)
                        cmdDel.Parameters.AddWithValue("@periode", periode)
                        cmdDel.ExecuteNonQuery()
                    End Using

                    Dim sql As String = "INSERT INTO hasil_topsis (id_siswa, skor_preferensi, ranking, periode, tanggal_hitung) " &
                                        "VALUES (@siswa, @skor, @rank, @periode, @tanggal)"
                    Using cmdIns As New MySqlCommand(sql, conn, tran)
                        cmdIns.Parameters.Add("@siswa", MySqlDbType.Int32)

                        Dim paramSkor As New MySqlParameter("@skor", MySqlDbType.Decimal)
                        paramSkor.Precision = 20
                        paramSkor.Scale = 6
                        cmdIns.Parameters.Add(paramSkor)

                        cmdIns.Parameters.Add("@rank", MySqlDbType.Int32)
                        cmdIns.Parameters.Add("@periode", MySqlDbType.VarChar)
                        cmdIns.Parameters.Add("@tanggal", MySqlDbType.Date)

                        Dim tanggalNow As Date = Date.Today

                        For Each h In hasilList
                            cmdIns.Parameters("@siswa").Value = h.IdSiswa
                            cmdIns.Parameters("@skor").Value = Math.Round(h.SkorPreferensi, 6, MidpointRounding.AwayFromZero)
                            cmdIns.Parameters("@rank").Value = h.Ranking
                            cmdIns.Parameters("@periode").Value = h.Periode
                            cmdIns.Parameters("@tanggal").Value = tanggalNow
                            cmdIns.ExecuteNonQuery()
                        Next
                    End Using

                    tran.Commit()
                End Using
            End Using
            Return True
        Catch ex As Exception
            LogError(ex)
            Throw
        End Try
    End Function

    Private Sub LogError(ex As Exception)
        Try
            Dim logFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "error_topsis.log")
            File.AppendAllText(logFile, $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {ex}{Environment.NewLine}")
        Catch
        End Try
    End Sub

    ' ========== STYLED MESSAGE BOX ==========
    Private Function ShowStyledMessage(message As String, title As String, icon As MessageBoxIcon) As DialogResult
        Using msgForm As New Form()
            msgForm.Text = title
            msgForm.Size = New Size(400, 200)
            msgForm.StartPosition = FormStartPosition.CenterParent
            msgForm.FormBorderStyle = FormBorderStyle.FixedDialog
            msgForm.MaximizeBox = False
            msgForm.MinimizeBox = False
            msgForm.BackColor = Color.White

            Dim lblMessage As New Label()
            lblMessage.Text = message
            lblMessage.Location = New Point(60, 30)
            lblMessage.Size = New Size(310, 80)
            lblMessage.Font = New Font("Segoe UI", 10)
            lblMessage.ForeColor = Color.FromArgb(64, 64, 64)

            Dim btnOK As New Button()
            btnOK.Text = "OK"
            btnOK.Size = New Size(100, 35)
            btnOK.Location = New Point(150, 120)
            btnOK.BackColor = Color.FromArgb(52, 152, 219)
            btnOK.ForeColor = Color.White
            btnOK.FlatStyle = FlatStyle.Flat
            btnOK.FlatAppearance.BorderSize = 0
            btnOK.Cursor = Cursors.Hand
            btnOK.DialogResult = DialogResult.OK

            Dim picIcon As New PictureBox()
            picIcon.Location = New Point(15, 30)
            picIcon.Size = New Size(32, 32)
            picIcon.SizeMode = PictureBoxSizeMode.StretchImage

            Select Case icon
                Case MessageBoxIcon.Information
                    picIcon.Image = SystemIcons.Information.ToBitmap()
                    btnOK.BackColor = Color.FromArgb(52, 152, 219)
                Case MessageBoxIcon.Warning
                    picIcon.Image = SystemIcons.Warning.ToBitmap()
                    btnOK.BackColor = Color.FromArgb(241, 196, 15)
                Case MessageBoxIcon.Error
                    picIcon.Image = SystemIcons.Error.ToBitmap()
                    btnOK.BackColor = Color.FromArgb(231, 76, 60)
                Case Else
                    picIcon.Image = SystemIcons.Question.ToBitmap()
            End Select

            msgForm.Controls.AddRange({picIcon, lblMessage, btnOK})
            msgForm.AcceptButton = btnOK
            Return msgForm.ShowDialog()
        End Using
    End Function

    Private Function ShowStyledConfirmation(message As String, title As String) As DialogResult
        Using msgForm As New Form()
            msgForm.Text = title
            msgForm.Size = New Size(400, 200)
            msgForm.StartPosition = FormStartPosition.CenterParent
            msgForm.FormBorderStyle = FormBorderStyle.FixedDialog
            msgForm.MaximizeBox = False
            msgForm.MinimizeBox = False
            msgForm.BackColor = Color.White

            Dim lblMessage As New Label()
            lblMessage.Text = message
            lblMessage.Location = New Point(60, 30)
            lblMessage.Size = New Size(310, 80)
            lblMessage.Font = New Font("Segoe UI", 10)
            lblMessage.ForeColor = Color.FromArgb(64, 64, 64)

            Dim btnYes As New Button()
            btnYes.Text = "Ya"
            btnYes.Size = New Size(100, 35)
            btnYes.Location = New Point(90, 120)
            btnYes.BackColor = Color.FromArgb(46, 204, 113)
            btnYes.ForeColor = Color.White
            btnYes.FlatStyle = FlatStyle.Flat
            btnYes.FlatAppearance.BorderSize = 0
            btnYes.Cursor = Cursors.Hand
            btnYes.DialogResult = DialogResult.Yes

            Dim btnNo As New Button()
            btnNo.Text = "Tidak"
            btnNo.Size = New Size(100, 35)
            btnNo.Location = New Point(210, 120)
            btnNo.BackColor = Color.FromArgb(189, 195, 199)
            btnNo.ForeColor = Color.White
            btnNo.FlatStyle = FlatStyle.Flat
            btnNo.FlatAppearance.BorderSize = 0
            btnNo.Cursor = Cursors.Hand
            btnNo.DialogResult = DialogResult.No

            Dim picIcon As New PictureBox()
            picIcon.Location = New Point(15, 30)
            picIcon.Size = New Size(32, 32)
            picIcon.SizeMode = PictureBoxSizeMode.StretchImage
            picIcon.Image = SystemIcons.Question.ToBitmap()

            msgForm.Controls.AddRange({picIcon, lblMessage, btnYes, btnNo})
            msgForm.AcceptButton = btnYes
            msgForm.CancelButton = btnNo
            Return msgForm.ShowDialog()
        End Using
    End Function

    ' ========== EXPORT DETAIL TOPSIS ==========
    Private Sub btnExportDetail_Click(sender As Object, e As EventArgs) Handles btnExportDetail.Click
        Try
            If dgvDetailTOPSIS.DataSource Is Nothing OrElse dgvDetailTOPSIS.Rows.Count = 0 Then
                ShowStyledMessage("Belum ada data detail perhitungan TOPSIS untuk di-export!" & vbCrLf & "Silakan hitung TOPSIS terlebih dahulu.", "Peringatan", MessageBoxIcon.Warning)
                Return
            End If

            Using sfd As New SaveFileDialog()
                sfd.Filter = "CSV Files (*.csv)|*.csv|Text Files (*.txt)|*.txt"
                sfd.FileName = $"Detail_TOPSIS_{DateTime.Now:yyyyMMdd_HHmmss}.csv"
                sfd.Title = "Export Detail Perhitungan TOPSIS"

                If sfd.ShowDialog() = DialogResult.OK Then
                    Dim sb As New System.Text.StringBuilder()

                    ' Header
                    Dim headers As New List(Of String)()
                    For Each column As DataGridViewColumn In dgvDetailTOPSIS.Columns
                        headers.Add(column.HeaderText)
                    Next
                    sb.AppendLine(String.Join(";", headers))

                    ' Data Rows
                    For Each row As DataGridViewRow In dgvDetailTOPSIS.Rows
                        If row.IsNewRow Then Continue For
                        Dim cells As New List(Of String)()
                        For Each cell As DataGridViewCell In row.Cells
                            Dim value As String = If(cell.Value?.ToString(), "")
                            cells.Add(value.Replace(";", ","))
                        Next
                        sb.AppendLine(String.Join(";", cells))
                    Next

                    File.WriteAllText(sfd.FileName, sb.ToString(), System.Text.Encoding.UTF8)

                    If ShowStyledConfirmation($"File berhasil disimpan di:{vbCrLf}{sfd.FileName}{vbCrLf}{vbCrLf}Buka file sekarang?", "Export Berhasil") = DialogResult.Yes Then
                        Process.Start(sfd.FileName)
                    End If
                End If
            End Using

        Catch ex As Exception
            LogError(ex)
            ShowStyledMessage("Gagal export: " & ex.Message, "Error", MessageBoxIcon.Error)
        End Try
    End Sub

    ' ========== LIHAT DETAIL TOPSIS ==========
    Private Sub btnLihatDetail_Click(sender As Object, e As EventArgs) Handles btnLihatDetail.Click
        Try
            If topsisCalculator Is Nothing Then
                ShowStyledMessage("Belum ada perhitungan TOPSIS!" & vbCrLf & "Silakan klik tombol 'Hitung TOPSIS' terlebih dahulu.", "Peringatan", MessageBoxIcon.Warning)
                Return
            End If

            Dim dtDetail = topsisCalculator.GetDetailPerhitungan()
            If dtDetail Is Nothing OrElse dtDetail.Rows.Count = 0 Then
                ShowStyledMessage("Detail perhitungan tidak tersedia.", "Info", MessageBoxIcon.Information)
                Return
            End If

            ' Buat form untuk menampilkan detail
            Using frmDetail As New Form()
                frmDetail.Text = "Detail Perhitungan TOPSIS"
                frmDetail.Size = New Size(1000, 600)
                frmDetail.StartPosition = FormStartPosition.CenterParent
                frmDetail.WindowState = FormWindowState.Maximized

                Dim dgvDetail As New DataGridView()
                dgvDetail.Dock = DockStyle.Fill
                dgvDetail.DataSource = dtDetail
                dgvDetail.ReadOnly = True
                dgvDetail.AllowUserToAddRows = False
                dgvDetail.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells
                dgvDetail.SelectionMode = DataGridViewSelectionMode.FullRowSelect

                ' Apply styling
                With dgvDetail
                    .BackgroundColor = Color.White
                    .BorderStyle = BorderStyle.None
                    .CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
                    .ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
                    .ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 73, 94)
                    .ColumnHeadersDefaultCellStyle.ForeColor = Color.White
                    .ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 10, FontStyle.Bold)
                    .ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                    .ColumnHeadersHeight = 40
                    .DefaultCellStyle.SelectionBackColor = Color.FromArgb(41, 128, 185)
                    .DefaultCellStyle.SelectionForeColor = Color.White
                    .DefaultCellStyle.Font = New Font("Segoe UI", 9)
                    .EnableHeadersVisualStyles = False
                    .RowHeadersVisible = False
                    .AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(236, 240, 241)
                End With

                ' Format decimal columns
                For Each col As DataGridViewColumn In dgvDetail.Columns
                    If col.ValueType Is GetType(Decimal) OrElse col.ValueType Is GetType(Double) Then
                        col.DefaultCellStyle.Format = "N13"
                    End If
                Next

                Dim panel As New Panel()
                panel.Dock = DockStyle.Bottom
                panel.Height = 60
                panel.BackColor = Color.WhiteSmoke

                Dim btnClose As New Button()
                btnClose.Text = "Tutup"
                btnClose.Size = New Size(120, 40)
                btnClose.Location = New Point(440, 10)
                btnClose.BackColor = Color.FromArgb(52, 152, 219)
                btnClose.ForeColor = Color.White
                btnClose.FlatStyle = FlatStyle.Flat
                btnClose.FlatAppearance.BorderSize = 0
                btnClose.Cursor = Cursors.Hand
                btnClose.Font = New Font("Segoe UI", 9, FontStyle.Bold)
                AddHandler btnClose.Click, Sub() frmDetail.Close()

                panel.Controls.Add(btnClose)
                frmDetail.Controls.Add(dgvDetail)
                frmDetail.Controls.Add(panel)

                frmDetail.ShowDialog()
            End Using

        Catch ex As Exception
            LogError(ex)
            ShowStyledMessage("Error menampilkan detail: " & ex.Message, "Error", MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub Label6_Click(sender As Object, e As EventArgs)
        Me.Close()
    End Sub

    Private Sub SiswaToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SiswaToolStripMenuItem.Click
        FormMasterSiswa.Show()
    End Sub

    Private Sub InputPenilaianToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles InputPenilaianToolStripMenuItem.Click
        FormPenilaian.Show()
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

    Private Sub ToolsToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ToolsToolStripMenuItem.Click

    End Sub

    Private Sub MasterDataToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles MasterDataToolStripMenuItem.Click

    End Sub

    Private Sub HitungTOPSISToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles HitungTOPSISToolStripMenuItem.Click

    End Sub
End Class