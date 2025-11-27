Imports System.IO
Imports System.Diagnostics
Imports MySql.Data.MySqlClient
Imports System.Drawing
Imports System.Windows.Forms.DataVisualization.Charting
Imports System.Linq

Public Class FormMain
    Public Property FormLaporan As Object

    Private Sub FormMain_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.WindowState = FormWindowState.Maximized
        LoadDashboard()
    End Sub

    Private Sub LoadDashboard()
        Try
            Dim siswaDAL As New SiswaDAL()
            Dim penilaianDAL As New PenilaianDAL()
            Dim hasilDAL As New HasilTOPSISDAL()

            ' Tampilkan jumlah data
            lblTotalSiswa.Text = siswaDAL.GetAll().Count.ToString()
            lblTotalPenilaian.Text = penilaianDAL.GetAll().Count.ToString()

            ' Ambil hasil TOPSIS terbaru dan urutkan berdasarkan ranking
            Dim hasil = hasilDAL.GetLatestResults().OrderBy(Function(h) h.Ranking).ToList()

            If hasil.Count > 0 Then
                lblHasilTerbaru.Text = hasil(0).Periode
                PopulateChart(hasil)
            Else
                lblHasilTerbaru.Text = "-"
                Chart1.Series.Clear()
            End If

        Catch ex As Exception
            MessageBox.Show("Gagal memuat dashboard: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub

    ' ==============================
    ' CHART SKOR PREFERENSI SEMUA SISWA
    ' ==============================
    Private Sub PopulateChart(hasilList As List(Of HasilTOPSIS))
        If hasilList Is Nothing OrElse hasilList.Count = 0 Then
            Panel1.Visible = False
            Return
        Else
            Panel1.Visible = True
        End If

        Try
            Chart1.Series.Clear()
            Chart1.Titles.Clear()
            Chart1.ChartAreas.Clear()

            Chart1.Titles.Add("Skor Preferensi Semua Siswa (TOPSIS)")

            ' === Chart Area ===
            Dim area As New ChartArea("MainArea")
            area.AxisX.Interval = 1
            area.AxisX.LabelStyle.Angle = -45
            area.AxisX.MajorGrid.Enabled = False
            area.AxisY.MajorGrid.LineDashStyle = ChartDashStyle.Dash
            area.AxisY.LabelStyle.Format = "N2"

            ' --- Scroll dan Zoom ---
            area.AxisX.ScrollBar.Enabled = True
            area.AxisX.ScrollBar.ButtonStyle = ScrollBarButtonStyles.All
            area.AxisX.ScaleView.Zoomable = True
            area.AxisX.ScaleView.Size = Math.Min(10, hasilList.Count)
            area.AxisX.ScaleView.MinSize = 1
            area.CursorX.IsUserEnabled = True
            area.CursorX.IsUserSelectionEnabled = True
            area.AxisX.LabelStyle.Font = New Font("Segoe UI", 8, FontStyle.Regular)
            Chart1.ChartAreas.Add(area)

            ' === Series ===
            Dim series = Chart1.Series.Add("Skor Preferensi")
            series.ChartType = SeriesChartType.Column
            series.IsValueShownAsLabel = True
            series.LabelFormat = "N7"

            ' === Data ===
            Dim rand As New Random()
            For Each h As HasilTOPSIS In hasilList
                Dim label As String = $"{h.Ranking}. {h.NamaSiswa}"
                Dim nilai As Double = If(h.SkorPreferensi > 1, h.SkorPreferensi / 100, h.SkorPreferensi)
                Dim idx = series.Points.AddXY(label, nilai)
                series.Points(idx).Color = Color.FromArgb(rand.Next(80, 230), rand.Next(80, 230), rand.Next(80, 230))
                series.Points(idx).ToolTip = $"{h.NamaSiswa} - {nilai:N2}"
            Next

            area.RecalculateAxesScale()
            Chart1.Invalidate()

        Catch ex As Exception
            MessageBox.Show("Error memuat chart: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ==============================
    ' MENU EVENTS
    ' ==============================
    Private Sub InputPenilaianToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles InputPenilaianToolStripMenuItem.Click
        FormPenilaian.Show()
    End Sub

    Private Sub HitungTOPSISToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles HitungTOPSISToolStripMenuItem.Click
        FormHitung.Show()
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

    Private Sub SiswaToolStripMenuItem_Click_1(sender As Object, e As EventArgs) Handles SiswaToolStripMenuItem.Click
        FormMasterSiswa.Show()
    End Sub

    Private Sub LaporanToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles LaporanToolStripMenuItem.Click
    End Sub

    Private Sub LogoutToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles LogoutToolStripMenuItem.Click
        FormLogin.Show()
    End Sub

    Private Sub Chart1_Click(sender As Object, e As EventArgs) Handles Chart1.Click

    End Sub
End Class
