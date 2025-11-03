Imports System.Windows.Forms
Imports System.IO
Imports MySql.Data.MySqlClient

' ============================================
' FORM HITUNG TOPSIS - Robust, with logging and explicit DB save (includes tanggal_hitung)
' ============================================
Public Class FormHitung
    Private penilaianDAL As New PenilaianDAL()
    Private kriteriaDAL As New KriteriaDAL()
    Private hasilDAL As New HasilTOPSISDAL()
    Private topsisCalculator As TOPSISCalculator

    ' Runtime-created grid to show penilaian (kept separate from dgvKriteria)
    Private dgvPenilaian As DataGridView
    Private tabControlMain As TabControl

    Private Sub FormHitung_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        SetupTabControl()
        LoadDataPenilaian()
        LoadKriteria()
        progressBar.Visible = False
        lblStatus.Visible = False
    End Sub

    ' Create a TabControl that contains two tabs:
    ' - "Penilaian" -> dgvPenilaian (list of siswa + nilai)
    ' - "Kriteria"  -> existing dgvKriteria (list of criteria)
    Private Sub SetupTabControl()
        If tabControlMain IsNot Nothing Then Return

        ' Ensure designer control exists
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

        dgvPenilaian = New DataGridView()
        dgvPenilaian.Name = "dgvPenilaian"
        dgvPenilaian.Dock = DockStyle.Fill
        dgvPenilaian.ReadOnly = True
        dgvPenilaian.AllowUserToAddRows = False
        dgvPenilaian.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

        ' Move existing dgvKriteria into tab
        Me.Controls.Remove(dgvKriteria)
        dgvKriteria.Dock = DockStyle.Fill
        dgvKriteria.ReadOnly = True
        dgvKriteria.AllowUserToAddRows = False
        dgvKriteria.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

        tpPenilaian.Controls.Add(dgvPenilaian)
        tpKriteria.Controls.Add(dgvKriteria)

        tabControlMain.TabPages.Add(tpPenilaian)
        tabControlMain.TabPages.Add(tpKriteria)

        Me.Controls.Add(tabControlMain)
        tabControlMain.BringToFront()
    End Sub

    Private Sub LoadDataPenilaian()
        If dgvPenilaian Is Nothing Then SetupTabControl()

        dgvPenilaian.DataSource = Nothing
        Dim dt As New DataTable()
        dt.Columns.Add("NISN")
        dt.Columns.Add("Nama Siswa")
        dt.Columns.Add("Kelas")
        dt.Columns.Add("Akademik", GetType(Integer))
        dt.Columns.Add("Keaktifan", GetType(Integer))
        dt.Columns.Add("Disiplin", GetType(Integer))

        Dim listPenilaian = penilaianDAL.GetAll()
        For Each p As Penilaian In listPenilaian
            dt.Rows.Add(p.NISN, p.NamaSiswa, p.Kelas, p.NilaiAkademik, p.NilaiKeaktifan, p.NilaiDisiplin)
        Next

        dgvPenilaian.DataSource = dt
        lblTotalData.Text = $"Total Data: {listPenilaian.Count} siswa"
    End Sub

    Private Sub LoadKriteria()
        dgvKriteria.DataSource = Nothing
        Dim dt As New DataTable()
        dt.Columns.Add("Kriteria")
        dt.Columns.Add("Bobot")
        dt.Columns.Add("Tipe")

        For Each k As Kriteria In kriteriaDAL.GetAll()
            dt.Rows.Add(k.NamaKriteria, k.Bobot.ToString("P"), k.Tipe)
        Next

        dgvKriteria.DataSource = dt
    End Sub

    Private Sub btnHitung_Click(sender As Object, e As EventArgs) Handles btnHitung.Click
        btnHitung.Enabled = False
        progressBar.Value = 0
        progressBar.Visible = True
        lblStatus.Visible = True
        lblStatus.Text = "Preparing..."
        Try
            ' Validate data
            Dim listPenilaian = penilaianDAL.GetAll()
            If listPenilaian.Count = 0 Then
                MessageBox.Show("Belum ada data penilaian!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            If listPenilaian.Count < 3 Then
                MessageBox.Show("Minimal 3 data penilaian untuk perhitungan TOPSIS!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim totalBobot = kriteriaDAL.GetTotalBobot()
            If Math.Abs(totalBobot - 1D) > 0.01D Then
                MessageBox.Show($"Total bobot kriteria harus = 100% (saat ini: {totalBobot:P})", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End If

            If MessageBox.Show("Mulai perhitungan TOPSIS?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.No Then
                Return
            End If

            ' Begin calculation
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
                MessageBox.Show("Perhitungan selesai namun tidak ada hasil yang dihasilkan.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If

            lblStatus.Text = "Menyimpan hasil..."
            progressBar.Value = 70
            Application.DoEvents()

            ' Save results explicitly including tanggal_hitung to avoid DB default issues
            Try
                If SaveResultsWithTanggal(hasilList) Then
                    progressBar.Value = 100
                    lblStatus.Text = "Selesai!"
                    ' Show detail perhitungan
                    Dim dtDetail = topsisCalculator.GetDetailPerhitungan()
                    dgvDetailTOPSIS.DataSource = dtDetail
                    dgvDetailTOPSIS.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells

                    MessageBox.Show($"Perhitungan TOPSIS berhasil!{vbCrLf}Total: {hasilList.Count} siswa", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    If MessageBox.Show("Lihat hasil ranking sekarang?", "Lihat Hasil", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                        Using frmHasil As New FormHasil()
                            frmHasil.ShowDialog()
                        End Using
                    End If
                Else
                    MessageBox.Show("Gagal menyimpan hasil!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            Catch exSave As Exception
                LogError(exSave)
                MessageBox.Show("Error menyimpan hasil. Detail: " & exSave.Message & vbCrLf & "Lihat error_topsis.log untuk informasi lengkap.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try

        Catch ex As Exception
            LogError(ex)
            MessageBox.Show("Error saat perhitungan TOPSIS. Detail: " & ex.Message & vbCrLf & "Lihat error_topsis.log untuk informasi lengkap.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            btnHitung.Enabled = True
            progressBar.Value = 0
            progressBar.Visible = False
            lblStatus.Visible = False
        End Try
    End Sub

    ' Save results explicitly setting tanggal_hitung = CURRENT_DATE to avoid "no default value" errors.
    Private Function SaveResultsWithTanggal(hasilList As List(Of HasilTOPSIS)) As Boolean
        If hasilList Is Nothing OrElse hasilList.Count = 0 Then
            Throw New ArgumentException("hasilList is empty")
        End If

        Dim periode As String = hasilList(0).Periode

        Try
            Dim db As DatabaseConnection = DatabaseConnection.Instance
            Using conn As MySqlConnection = db.GetConnection()
                conn.Open()
                Using tran = conn.BeginTransaction()
                    ' Delete old results for periode
                    Using cmdDel As New MySqlCommand("DELETE FROM hasil_topsis WHERE periode = @periode", conn, tran)
                        cmdDel.Parameters.AddWithValue("@periode", periode)
                        cmdDel.ExecuteNonQuery()
                    End Using

                    ' Insert new results and explicitly set tanggal_hitung = CURRENT_DATE
                    Dim sql As String = "INSERT INTO hasil_topsis (id_siswa, skor_preferensi, ranking, periode, tanggal_hitung) " &
                                        "VALUES (@siswa, @skor, @rank, @periode, @tanggal)"
                    Using cmdIns As New MySqlCommand(sql, conn, tran)
                        cmdIns.Parameters.Add("@siswa", MySqlDbType.Int32)
                        cmdIns.Parameters.Add("@skor", MySqlDbType.Decimal).Precision = 10
                        cmdIns.Parameters.Add("@rank", MySqlDbType.Int32)
                        cmdIns.Parameters.Add("@periode", MySqlDbType.VarChar)
                        cmdIns.Parameters.Add("@tanggal", MySqlDbType.Date)

                        Dim tanggalNow As Date = Date.Today

                        For Each h In hasilList
                            cmdIns.Parameters("@siswa").Value = h.IdSiswa
                            cmdIns.Parameters("@skor").Value = h.SkorPreferensi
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
            ' Log and rethrow for caller to show friendly message
            LogError(ex)
            Throw New Exception("Database error when saving hasil_topsis: " & ex.Message, ex)
        End Try
    End Function

    Private Sub btnLihatDetail_Click(sender As Object, e As EventArgs) Handles btnLihatDetail.Click
        If dgvDetailTOPSIS.Rows.Count = 0 Then
            MessageBox.Show("Belum ada detail perhitungan. Silakan hitung TOPSIS terlebih dahulu!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim frmDetail As New Form()
        frmDetail.Text = "Detail Perhitungan TOPSIS"
        frmDetail.Size = New Size(1200, 600)
        frmDetail.StartPosition = FormStartPosition.CenterScreen

        Dim dgv As New DataGridView()
        dgv.Dock = DockStyle.Fill
        dgv.DataSource = dgvDetailTOPSIS.DataSource
        dgv.ReadOnly = True
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells
        dgv.AllowUserToAddRows = False

        frmDetail.Controls.Add(dgv)
        frmDetail.ShowDialog()
    End Sub

    Private Sub btnExportDetail_Click(sender As Object, e As EventArgs) Handles btnExportDetail.Click
        If dgvDetailTOPSIS.Rows.Count = 0 Then
            MessageBox.Show("Belum ada data untuk diekspor!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Dim saveDialog As New SaveFileDialog()
            saveDialog.Filter = "Excel Files|*.xlsx"
            saveDialog.Title = "Export Detail Perhitungan"
            saveDialog.FileName = $"Detail_TOPSIS_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx"

            If saveDialog.ShowDialog() = DialogResult.OK Then
                ExportDataGridViewToExcel(dgvDetailTOPSIS, saveDialog.FileName, "Detail Perhitungan TOPSIS")
                MessageBox.Show("Export berhasil!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Try
                    Process.Start(New ProcessStartInfo(saveDialog.FileName) With {.UseShellExecute = True})
                Catch
                    ' ignore open errors
                End Try
            End If
        Catch ex As Exception
            LogError(ex)
            MessageBox.Show("Error export: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ExportDataGridViewToExcel(dgv As DataGridView, filePath As String, sheetName As String)
        Dim excelApp As Object = CreateObject("Excel.Application")
        Dim workbook As Object = excelApp.Workbooks.Add()
        Dim worksheet As Object = workbook.Worksheets(1)
        worksheet.Name = sheetName

        For col As Integer = 0 To dgv.Columns.Count - 1
            worksheet.Cells(1, col + 1).Value = dgv.Columns(col).HeaderText
        Next

        Dim headerRange As Object = worksheet.Range("A1", worksheet.Cells(1, dgv.Columns.Count))
        headerRange.Font.Bold = True
        headerRange.Interior.Color = RGB(79, 129, 189)
        headerRange.Font.Color = RGB(255, 255, 255)

        For row As Integer = 0 To dgv.Rows.Count - 1
            For col As Integer = 0 To dgv.Columns.Count - 1
                worksheet.Cells(row + 2, col + 1).Value = dgv.Rows(row).Cells(col).Value
            Next
        Next

        worksheet.Columns.AutoFit()
        workbook.SaveAs(filePath)
        workbook.Close()
        excelApp.Quit()

        System.Runtime.InteropServices.Marshal.ReleaseComObject(worksheet)
        System.Runtime.InteropServices.Marshal.ReleaseComObject(workbook)
        System.Runtime.InteropServices.Marshal.ReleaseComObject(excelApp)
    End Sub

    ' Simple file logging
    Private Sub LogError(ex As Exception)
        Try
            Dim logFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "error_topsis.log")
            Dim text = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {ex.ToString()}{Environment.NewLine}"
            File.AppendAllText(logFile, text)
        Catch
            ' ignore logging errors
        End Try
    End Sub

    ' Designer event stubs
    Private Sub dgvKriteria_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvKriteria.CellContentClick
    End Sub

    Private Sub progressBar_Click(sender As Object, e As EventArgs) Handles progressBar.Click
    End Sub

    Private Sub lblStatus_Click(sender As Object, e As EventArgs) Handles lblStatus.Click
    End Sub

    Private Sub lblTotalData_Click(sender As Object, e As EventArgs) Handles lblTotalData.Click
    End Sub

    Private Sub GroupBox1_Enter(sender As Object, e As EventArgs) Handles GroupBox1.Enter
    End Sub

    Private Sub dgvDetailTOPSIS_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvDetailTOPSIS.CellContentClick
    End Sub
End Class