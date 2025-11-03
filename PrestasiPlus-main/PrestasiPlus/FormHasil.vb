' ============================================
' FORM HASIL TOPSIS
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
    End Sub

    Private Sub DisplayResults(hasilList As List(Of HasilTOPSIS))
        dgvHasil.DataSource = Nothing

        If hasilList.Count = 0 Then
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
        dgvHasil.Columns("Skor Preferensi").DefaultCellStyle.Format = "N6"

        ' Styling
        For Each row As DataGridViewRow In dgvHasil.Rows
            If CInt(row.Cells("Ranking").Value) <= 3 Then
                row.DefaultCellStyle.BackColor = Color.LightGreen
                row.DefaultCellStyle.Font = New Font(dgvHasil.Font, FontStyle.Bold)
            End If
        Next

        ' Update info
        lblTanggalHitung.Text = $"Tanggal: {hasilList(0).TanggalHitung:dd MMMM yyyy}"
        lblPeriode.Text = $"Periode: {hasilList(0).Periode}"
        lblTotalSiswa.Text = $"Total: {hasilList.Count} siswa"

        ' Highlight top 3
        HighlightTopThree()
    End Sub

    Private Sub HighlightTopThree()
        If dgvHasil.Rows.Count >= 3 Then
            dgvHasil.Rows(0).DefaultCellStyle.BackColor = Color.Gold
            dgvHasil.Rows(1).DefaultCellStyle.BackColor = Color.Silver
            dgvHasil.Rows(2).DefaultCellStyle.BackColor = Color.SandyBrown
        End If
    End Sub

    Private Sub cmbPeriode_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbPeriode.SelectedIndexChanged
        If cmbPeriode.SelectedIndex = 0 Then
            LoadLatestResults()
        Else
            Dim periode As String = cmbPeriode.SelectedItem.ToString()
            currentHasilList = hasilDAL.GetResultsByPeriode(periode)
            DisplayResults(currentHasilList)
        End If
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
                    Process.Start(saveDialog.FileName)
                End If
            End If
        Catch ex As Exception
            MessageBox.Show("Error export: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click
        ' Print preview DataGridView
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
            MessageBox.Show("Error print: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub PrintPageHandler(sender As Object, e As Printing.PrintPageEventArgs)
        ' Simple print implementation
        Dim g As Graphics = e.Graphics
        Dim font As New Font("Arial", 10)
        Dim headerFont As New Font("Arial", 14, FontStyle.Bold)

        Dim y As Integer = 50

        ' Title
        g.DrawString("HASIL RANKING SISWA BERPRESTASI", headerFont, Brushes.Black, 50, y)
        y += 40
        g.DrawString($"Periode: {lblPeriode.Text}", font, Brushes.Black, 50, y)
        y += 30

        ' Data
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
        ' Show chart visualization
        ShowChartVisualization()
    End Sub

    Private Sub ShowChartVisualization()
        If currentHasilList Is Nothing OrElse currentHasilList.Count = 0 Then
            MessageBox.Show("Tidak ada data untuk ditampilkan!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Create chart form
        Dim frmChart As New Form()
        frmChart.Text = "Visualisasi Top 10 Siswa Berprestasi"
        frmChart.Size = New Size(800, 600)
        frmChart.StartPosition = FormStartPosition.CenterScreen

        ' Add Chart control (requires System.Windows.Forms.DataVisualization)
        ' Implementation depends on chart library used

        MessageBox.Show("Chart visualization coming soon!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub
End Class