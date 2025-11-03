Imports System.Windows.Forms
Imports System.Data
Imports System.Linq
Imports System.Windows.Forms.DataVisualization.Charting
Imports System.Diagnostics
Imports System.IO

' ============================================
' FORM HASIL TOPSIS
' Improvements:
' - Populate designer Chart (`chartTop10`) inline and on period change
' - Open exported Excel file reliably using ProcessStartInfo
' - Centralized chart creation to avoid duplication
' - Graceful error logging to error_hasil.log
' ============================================
Public Class FormHasil
    Private hasilDAL As New HasilTOPSISDAL()
    Private currentHasilList As List(Of HasilTOPSIS)

    Private Sub FormHasil_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadPeriodeList()
        LoadLatestResults()
    End Sub

    Private Sub LoadPeriodeList()
        cmbPeriode.Items.Clear()
        cmbPeriode.Items.Add("-- Terbaru --")

        Dim periodeList = hasilDAL.GetAllPeriodes()
        For Each periode As String In periodeList
            cmbPeriode.Items.Add(periode)
        Next

        cmbPeriode.SelectedIndex = 0
    End Sub

    Private Sub LoadLatestResults()
        currentHasilList = hasilDAL.GetLatestResults()
        DisplayResults(currentHasilList)

        ' Populate inline chart if designer control exists
        If chartTop10 IsNot Nothing Then
            PopulateChartTop10Inline()
        End If
    End Sub

    Private Sub DisplayResults(hasilList As List(Of HasilTOPSIS))
        Try
            dgvHasil.DataSource = Nothing

            If hasilList Is Nothing OrElse hasilList.Count = 0 Then
                dgvHasil.Rows.Clear()
                lblTanggalHitung.Text = "Tanggal: -"
                lblPeriode.Text = "Periode: -"
                lblTotalSiswa.Text = "Total: 0 siswa"
                If chartTop10 IsNot Nothing Then chartTop10.Series.Clear()
                MessageBox.Show("Belum ada hasil perhitungan TOPSIS!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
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
                           Math.Round(h.SkorPreferensi, 6), h.GetPersentaseScore())
            Next

            dgvHasil.DataSource = dt
            If dgvHasil.Columns.Contains("Skor Preferensi") Then
                dgvHasil.Columns("Skor Preferensi").DefaultCellStyle.Format = "N6"
            End If

            ' Make columns sortable and autosize
            For Each col As DataGridViewColumn In dgvHasil.Columns
                col.SortMode = DataGridViewColumnSortMode.Automatic
            Next
            dgvHasil.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells

            ' Styling top rows
            For Each row As DataGridViewRow In dgvHasil.Rows
                If IsNumeric(row.Cells("Ranking").Value) AndAlso CInt(row.Cells("Ranking").Value) <= 3 Then
                    row.DefaultCellStyle.BackColor = Color.LightGreen
                    row.DefaultCellStyle.Font = New Font(dgvHasil.Font, FontStyle.Bold)
                End If
            Next

            ' Update info
            lblTanggalHitung.Text = $"Tanggal: {hasilList(0).TanggalHitung:dd MMMM yyyy}"
            lblPeriode.Text = $"Periode: {hasilList(0).Periode}"
            lblTotalSiswa.Text = $"Total: {hasilList.Count} siswa"

            ' Highlight top 3 colors
            HighlightTopThree()

            ' Update inline chart preview if available
            If chartTop10 IsNot Nothing Then
                PopulateChartTop10Inline()
            End If

        Catch ex As Exception
            LogError(ex)
            MessageBox.Show("Error menampilkan hasil: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub HighlightTopThree()
        If dgvHasil.Rows.Count >= 3 Then
            Try
                dgvHasil.Rows(0).DefaultCellStyle.BackColor = Color.Gold
                dgvHasil.Rows(1).DefaultCellStyle.BackColor = Color.Silver
                dgvHasil.Rows(2).DefaultCellStyle.BackColor = Color.SandyBrown
            Catch ex As Exception
                ' non-fatal
            End Try
        End If
    End Sub

    Private Sub cmbPeriode_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbPeriode.SelectedIndexChanged
        Try
            If cmbPeriode.SelectedIndex = 0 Then
                LoadLatestResults()
            Else
                Dim periode As String = cmbPeriode.SelectedItem.ToString()
                currentHasilList = hasilDAL.GetResultsByPeriode(periode)
                DisplayResults(currentHasilList)
            End If
        Catch ex As Exception
            LogError(ex)
            MessageBox.Show("Error saat memilih periode: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnExportExcel_Click(sender As Object, e As EventArgs) Handles btnExportExcel.Click
        If currentHasilList Is Nothing OrElse currentHasilList.Count = 0 Then
            MessageBox.Show("Tidak ada data untuk diekspor!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Dim saveDialog As New SaveFileDialog()
            saveDialog.Filter = "Excel Files|*.xlsx"
            saveDialog.Title = "Export Hasil TOPSIS"
            saveDialog.FileName = $"Hasil_TOPSIS_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx"

            If saveDialog.ShowDialog() = DialogResult.OK Then
                Dim calculator As New TOPSISCalculator()
                calculator.ExportToExcel(saveDialog.FileName, currentHasilList)

                MessageBox.Show("Export berhasil!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)

                If MessageBox.Show("Buka file Excel?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                    Try
                        Dim psi As New ProcessStartInfo(saveDialog.FileName) With {.UseShellExecute = True}
                        Process.Start(psi)
                    Catch ex As Exception
                        LogError(ex)
                        MessageBox.Show("Gagal membuka file: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End Try
                End If
            End If
        Catch ex As Exception
            LogError(ex)
            MessageBox.Show("Error export: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click
        PrintDataGridView(dgvHasil, "Hasil Ranking Siswa Berprestasi - TOPSIS")
    End Sub

    Private Sub PrintDataGridView(dgv As DataGridView, title As String)
        Try
            Dim printDoc As New Printing.PrintDocument()
            AddHandler printDoc.PrintPage, AddressOf PrintPageHandler

            Dim printDialog As New PrintDialog()
            printDialog.Document = printDoc

            If printDialog.ShowDialog() = DialogResult.OK Then
                printDoc.Print()
            End If
        Catch ex As Exception
            LogError(ex)
            MessageBox.Show("Error print: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub PrintPageHandler(sender As Object, e As Printing.PrintPageEventArgs)
        Dim g As Graphics = e.Graphics
        Dim font As New Font("Arial", 10)
        Dim headerFont As New Font("Arial", 14, FontStyle.Bold)
        Dim y As Integer = 50

        g.DrawString("HASIL RANKING SISWA BERPRESTASI", headerFont, Brushes.Black, 50, y)
        y += 40
        g.DrawString($"Periode: {lblPeriode.Text}", font, Brushes.Black, 50, y)
        y += 30

        For i As Integer = 0 To Math.Min(dgvHasil.Rows.Count - 1, 20)
            Dim row As DataGridViewRow = dgvHasil.Rows(i)
            Dim line As String = $"{row.Cells("Ranking").Value}. {row.Cells("Nama Siswa").Value} - Score: {row.Cells("Persentase").Value}"
            g.DrawString(line, font, Brushes.Black, 50, y)
            y += 25
        Next
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        LoadPeriodeList()
        LoadLatestResults()
        MessageBox.Show("Data berhasil direfresh!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub btnShowChart_Click(sender As Object, e As EventArgs) Handles btnShowChart.Click
        ShowChartVisualization()
    End Sub

    Private Sub ShowChartVisualization()
        If currentHasilList Is Nothing OrElse currentHasilList.Count = 0 Then
            MessageBox.Show("Tidak ada data untuk ditampilkan!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Dim topList = currentHasilList.OrderBy(Function(h) h.Ranking).Take(10).ToList()
            ShowLargeChartDialog(topList, $"Top {Math.Min(10, currentHasilList.Count)} Siswa - {If(currentHasilList.Count > 0, currentHasilList(0).Periode, String.Empty)}")
        Catch ex As Exception
            LogError(ex)
            MessageBox.Show("Error saat menampilkan chart: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' centralized large chart creation and display
    Private Sub ShowLargeChartDialog(list As List(Of HasilTOPSIS), title As String)
        Dim frmChart As New Form()
        frmChart.Text = title
        frmChart.Size = New Size(900, 600)
        frmChart.StartPosition = FormStartPosition.CenterScreen

        Dim chart As New Chart()
        chart.Dock = DockStyle.Fill
        chart.Palette = ChartColorPalette.SeaGreen

        Dim area As New ChartArea("MainArea")
        area.AxisX.LabelStyle.Angle = -45
        area.AxisX.Interval = 1
        area.AxisX.MajorGrid.Enabled = False
        area.AxisY.MajorGrid.LineDashStyle = ChartDashStyle.Dash
        area.AxisY.LabelStyle.Format = "P0"
        area.AxisY.Minimum = 0
        area.AxisY.Maximum = 1
        chart.ChartAreas.Add(area)

        Dim legend As New Legend("Legend1")
        chart.Legends.Add(legend)

        Dim series As New Series("SkorPreferensi")
        series.ChartType = SeriesChartType.Column
        series.XValueType = ChartValueType.String
        series.YValueType = ChartValueType.Double
        series.IsValueShownAsLabel = True
        series.LabelFormat = "P2"
        chart.Series.Add(series)

        For Each h In list
            Dim label = If(String.IsNullOrWhiteSpace(h.NamaSiswa), $"ID {h.IdSiswa}", h.NamaSiswa)
            Dim idx = series.Points.AddXY($"{h.Ranking}. {label}", CDbl(h.SkorPreferensi))
            series.Points(idx).ToolTip = $"{label} - {h.GetPersentaseScore()}"
            series.Points(idx).Label = (CDbl(h.SkorPreferensi)).ToString("P2")
        Next

        frmChart.Controls.Add(chart)
        frmChart.ShowDialog()
    End Sub

    ' Populate the designer Chart control (chartTop10) with top 10 results (inline preview)
    Private Sub PopulateChartTop10Inline()
        Try
            If chartTop10 Is Nothing Then Return
            If currentHasilList Is Nothing OrElse currentHasilList.Count = 0 Then
                chartTop10.Series.Clear()
                chartTop10.Titles.Clear()
                Return
            End If

            chartTop10.Series.Clear()
            chartTop10.ChartAreas.Clear()
            chartTop10.Legends.Clear()
            chartTop10.Titles.Clear()

            Dim area As New ChartArea("MainArea")
            area.AxisX.LabelStyle.Angle = -45
            area.AxisX.Interval = 1
            area.AxisX.MajorGrid.Enabled = False
            area.AxisY.MajorGrid.LineDashStyle = ChartDashStyle.Dash
            area.AxisY.LabelStyle.Format = "P0"
            area.AxisY.Minimum = 0
            area.AxisY.Maximum = 1
            chartTop10.ChartAreas.Add(area)

            Dim legend As New Legend("Legend1")
            chartTop10.Legends.Add(legend)

            Dim series As New Series("SkorPreferensi")
            series.ChartType = SeriesChartType.Column
            series.XValueType = ChartValueType.String
            series.YValueType = ChartValueType.Double
            series.IsValueShownAsLabel = True
            series.LabelFormat = "P2"
            chartTop10.Series.Add(series)

            Dim topList = currentHasilList.OrderBy(Function(h) h.Ranking).Take(10).ToList()
            For Each h In topList
                Dim label = If(String.IsNullOrWhiteSpace(h.NamaSiswa), $"ID {h.IdSiswa}", h.NamaSiswa)
                Dim idx = series.Points.AddXY($"{h.Ranking}. {label}", CDbl(h.SkorPreferensi))
                series.Points(idx).ToolTip = $"{label} - {h.GetPersentaseScore()}"
                series.Points(idx).Label = (CDbl(h.SkorPreferensi)).ToString("P2")
            Next

            chartTop10.Titles.Add($"Top {Math.Min(10, currentHasilList.Count)} Siswa - {If(currentHasilList.Count > 0, currentHasilList(0).Periode, String.Empty)}")
            chartTop10.Invalidate()
        Catch ex As Exception
            LogError(ex)
            ' Non-fatal
        End Try
    End Sub

    Private Sub chartTop10_Click(sender As Object, e As EventArgs) Handles chartTop10.Click
        If currentHasilList Is Nothing OrElse currentHasilList.Count = 0 Then
            LoadLatestResults()
            If currentHasilList Is Nothing OrElse currentHasilList.Count = 0 Then
                MessageBox.Show("Tidak ada data untuk ditampilkan pada chart.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If
        End If

        Try
            Dim topList = currentHasilList.OrderBy(Function(h) h.Ranking).Take(10).ToList()
            ShowLargeChartDialog(topList, $"Top {Math.Min(10, currentHasilList.Count)} Siswa - {If(currentHasilList.Count > 0, currentHasilList(0).Periode, String.Empty)}")
        Catch ex As Exception
            LogError(ex)
            MessageBox.Show("Error saat membuka chart: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Simple file logging
    Private Sub LogError(ex As Exception)
        Try
            Dim logFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "error_hasil.log")
            Dim text = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {ex.ToString()}{Environment.NewLine}"
            File.AppendAllText(logFile, text)
        Catch
            ' ignore logging errors
        End Try
    End Sub
End Class