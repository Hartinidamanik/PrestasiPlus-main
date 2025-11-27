Imports System.Windows.Forms
Imports System.Data
Imports System.Linq
Imports System.Windows.Forms.DataVisualization.Charting
Imports System.Diagnostics
Imports System.IO

Public Class FormHasil
    Private hasilDAL As New HasilTOPSISDAL()
    Private currentHasilList As List(Of HasilTOPSIS)

    Private Sub FormHasil_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.WindowState = FormWindowState.Maximized
        LoadPeriodeList()
        LoadLatestResults()
    End Sub

    Private Sub LoadPeriodeList()
        Try
            cmbPeriode.Items.Clear()
            cmbPeriode.Items.Add("-- Terbaru --")

            Dim periodeList = hasilDAL.GetAllPeriodes()
            For Each periode As String In periodeList
                cmbPeriode.Items.Add(periode)
            Next
            cmbPeriode.SelectedIndex = 0
        Catch ex As Exception
            LogError(ex)
            MessageBox.Show("Error load periode: " & ex.Message)
        End Try
    End Sub

    Private Sub LoadLatestResults()
        Try
            currentHasilList = hasilDAL.GetLatestResults().OrderByDescending(Function(h) h.SkorPreferensi).ToList()
            DisplayResults(currentHasilList)
            PopulateChartAllData()
        Catch ex As Exception
            LogError(ex)
            MessageBox.Show("Error load results: " & ex.Message)
        End Try
    End Sub

    Private Sub DisplayResults(hasilList As List(Of HasilTOPSIS))
        Try
            dgvHasil.DataSource = Nothing
            If hasilList Is Nothing OrElse hasilList.Count = 0 Then
                dgvHasil.Rows.Clear()
                lblPeriode.Text = "Periode: -"
                lblTanggalHitung.Text = "-"
                lblTotalSiswa.Text = "Total: 0 siswa"
                chartTop10.Series.Clear()
                Return
            End If

            Dim dt As New DataTable()
            dt.Columns.Add("Ranking", GetType(Integer))
            dt.Columns.Add("NISN")
            dt.Columns.Add("Nama Siswa")
            dt.Columns.Add("Kelas")
            dt.Columns.Add("Jurusan")
            dt.Columns.Add("Skor Preferensi", GetType(Decimal))
            dt.Columns.Add("Persentase")

            For Each h As HasilTOPSIS In hasilList
                dt.Rows.Add(h.Ranking, h.NISN, h.NamaSiswa, h.Kelas, h.Jurusan,
                            Math.Round(h.SkorPreferensi, 9), h.GetPersentaseScore())
            Next

            dgvHasil.DataSource = dt
            dgvHasil.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells

            lblPeriode.Text = $"Periode: {hasilList(0).Periode}"
            lblTanggalHitung.Text = $"Tanggal: {hasilList(0).TanggalHitung:dd MMM yyyy}"
            lblTotalSiswa.Text = $"Total: {hasilList.Count} siswa"

            HighlightTopThree()
        Catch ex As Exception
            LogError(ex)
            MessageBox.Show("Error menampilkan data: " & ex.Message)
        End Try
    End Sub

    Private Sub HighlightTopThree()
        If dgvHasil.Rows.Count >= 3 Then
            dgvHasil.Rows(0).DefaultCellStyle.BackColor = Color.Gold
            dgvHasil.Rows(1).DefaultCellStyle.BackColor = Color.Silver
            dgvHasil.Rows(2).DefaultCellStyle.BackColor = Color.SandyBrown
        End If
    End Sub

    Private Sub cmbPeriode_SelectedIndexChanged(sender As Object, e As EventArgs)
        Try
            If cmbPeriode.SelectedIndex = 0 Then
                LoadLatestResults()
            Else
                Dim periode As String = cmbPeriode.SelectedItem.ToString()
                currentHasilList = hasilDAL.GetResultsByPeriode(periode).OrderByDescending(Function(h) h.SkorPreferensi).ToList()
                DisplayResults(currentHasilList)
                PopulateChartAllData()
            End If
        Catch ex As Exception
            LogError(ex)
            MessageBox.Show("Error load periode: " & ex.Message)
        End Try
    End Sub

    ' ✅ Tampilkan semua data di chart
    Private Sub PopulateChartAllData()
        Try
            If chartTop10 Is Nothing Then Return
            chartTop10.Series.Clear()
            chartTop10.Titles.Clear()
            chartTop10.ChartAreas.Clear()

            If currentHasilList Is Nothing OrElse currentHasilList.Count = 0 Then Return

            ' ==== AREA SETUP ====
            Dim area As New ChartArea("MainArea")
            area.AxisX.Interval = 1
            area.AxisX.LabelStyle.Angle = -45
            area.AxisX.MajorGrid.Enabled = False
            area.AxisY.MajorGrid.LineDashStyle = ChartDashStyle.Dash
            area.AxisY.LabelStyle.Format = "N2"

            ' ==== FITUR SCROLL DAN ZOOM ====
            area.AxisX.ScrollBar.Enabled = True
            area.AxisX.ScrollBar.ButtonStyle = ScrollBarButtonStyles.All
            area.AxisX.ScaleView.Zoomable = True
            area.AxisX.ScaleView.Size = Math.Min(10, currentHasilList.Count) ' tampilkan 10 dulu
            area.AxisX.ScaleView.MinSize = 1
            area.CursorX.IsUserEnabled = True
            area.CursorX.IsUserSelectionEnabled = True
            area.CursorY.IsUserEnabled = True
            area.CursorY.IsUserSelectionEnabled = True

            chartTop10.ChartAreas.Add(area)

            ' ==== SERIES ====
            Dim series As New Series("Semua Siswa")
            series.ChartType = SeriesChartType.Funnel
            series.IsValueShownAsLabel = True
            chartTop10.Series.Add(series)

            ' ==== WARNA OTOMATIS ====
            Dim rand As New Random()
            For Each h In currentHasilList
                Dim label = $"{h.Ranking}. {h.NamaSiswa}"
                Dim nilai = If(h.SkorPreferensi > 1, h.SkorPreferensi / 100, h.SkorPreferensi)
                Dim idx = series.Points.AddXY(label, nilai)
                series.Points(idx).Color = Color.FromArgb(rand.Next(80, 230), rand.Next(80, 230), rand.Next(80, 230))
            Next

            ' ==== TITLE ====
            chartTop10.Titles.Add($"Skor Preferensi Semua Siswa - {currentHasilList(0).Periode}")

            ' ==== LABEL FONT DAN PENYESUAIAN ====
            area.AxisX.LabelStyle.Font = New Font("Segoe UI", 8, FontStyle.Regular)
            area.RecalculateAxesScale()

        Catch ex As Exception
            LogError(ex)
        End Try
    End Sub


    ' ✅ Export Excel
    Private Sub btnExportExcel_Click(sender As Object, e As EventArgs) Handles btnExportExcel.Click
        If currentHasilList Is Nothing OrElse currentHasilList.Count = 0 Then
            MessageBox.Show("Tidak ada data untuk diekspor!")
            Return
        End If

        Try
            Dim saveDialog As New SaveFileDialog()
            saveDialog.Filter = "Excel Files|*.xlsx"
            saveDialog.FileName = $"Hasil_TOPSIS_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx"

            If saveDialog.ShowDialog() = DialogResult.OK Then
                Dim calc As New TOPSISCalculator()
                calc.ExportToExcel(saveDialog.FileName, currentHasilList)
                MessageBox.Show("Export berhasil!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)

                If MessageBox.Show("Buka file Excel sekarang?", "Konfirmasi", MessageBoxButtons.YesNo) = DialogResult.Yes Then
                    Process.Start(New ProcessStartInfo(saveDialog.FileName) With {.UseShellExecute = True})
                End If
            End If
        Catch ex As Exception
            LogError(ex)
            MessageBox.Show("Error export: " & ex.Message)
        End Try
    End Sub

    ' ✅ Print hasil
    Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click
        Try
            Dim doc As New Printing.PrintDocument()
            AddHandler doc.PrintPage, AddressOf PrintPageHandler

            Dim dialog As New PrintDialog()
            dialog.Document = doc
            If dialog.ShowDialog() = DialogResult.OK Then
                doc.Print()
            End If
        Catch ex As Exception
            LogError(ex)
            MessageBox.Show("Error print: " & ex.Message)
        End Try
    End Sub

    Private Sub PrintPageHandler(sender As Object, e As Printing.PrintPageEventArgs)
        Dim g = e.Graphics
        Dim font As New Font("Arial", 10)
        Dim y = 50
        g.DrawString("HASIL RANKING SISWA BERPRESTASI (TOPSIS)", New Font("Arial", 14, FontStyle.Bold), Brushes.Black, 50, y)
        y += 40
        For i = 0 To Math.Min(20, dgvHasil.Rows.Count - 1)
            Dim r = dgvHasil.Rows(i)
            g.DrawString($"{r.Cells("Ranking").Value}. {r.Cells("Nama Siswa").Value} - {r.Cells("Persentase").Value}", font, Brushes.Black, 50, y)
            y += 25
        Next
    End Sub

    ' ✅ Refresh data
    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        LoadPeriodeList()
        LoadLatestResults()
        MessageBox.Show("Data berhasil direfresh!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    ' ✅ Tampilkan chart besar
    Private Sub btnShowChart_Click(sender As Object, e As EventArgs) Handles btnShowChart.Click
        If currentHasilList Is Nothing OrElse currentHasilList.Count = 0 Then
            MessageBox.Show("Tidak ada data untuk ditampilkan!")
            Return
        End If

        ShowLargeChartDialog(currentHasilList)
    End Sub

    Private Sub ShowLargeChartDialog(list As List(Of HasilTOPSIS))
        Dim frm As New Form()
        frm.Text = "Visualisasi Semua Siswa"
        frm.Size = New Size(900, 600)

        Dim chart As New Chart()
        chart.Dock = DockStyle.Fill

        Dim area As New ChartArea("Area")
        area.AxisX.LabelStyle.Angle = -45
        area.AxisX.Interval = 1
        area.AxisX.ScrollBar.Enabled = True
        chart.ChartAreas.Add(area)

        Dim series As New Series("Skor")
        series.ChartType = SeriesChartType.Funnel
        series.IsValueShownAsLabel = True
        chart.Series.Add(series)

        Dim rand As New Random()
        For Each h In list
            Dim idx = series.Points.AddXY($"{h.Ranking}. {h.NamaSiswa}", h.SkorPreferensi)
            series.Points(idx).Color = Color.FromArgb(rand.Next(80, 230), rand.Next(80, 230), rand.Next(80, 230))
        Next

        frm.Controls.Add(chart)
        frm.ShowDialog()
    End Sub

    Private Sub chartTop10_Click(sender As Object, e As EventArgs) Handles chartTop10.Click
        btnShowChart.PerformClick()
    End Sub

    Private Sub LogError(ex As Exception)
        Try
            File.AppendAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "error_hasil.log"),
                               $"[{Now}] {ex}{Environment.NewLine}")
        Catch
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
End Class
