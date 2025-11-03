Public Class FormMain
    Private Sub FormMain_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadDashboard()
    End Sub

    Private Sub LoadDashboard()
        ' Load statistik
        Dim siswaDAL As New SiswaDAL()
        Dim penilaianDAL As New PenilaianDAL()
        Dim hasilDAL As New HasilTOPSISDAL()

        lblTotalSiswa.Text = siswaDAL.GetAll().Count.ToString()
        lblTotalPenilaian.Text = penilaianDAL.GetAll().Count.ToString()

        ' Load hasil terbaru
        Dim hasil = hasilDAL.GetLatestResults()
        If hasil.Count > 0 Then
            lblHasilTerbaru.Text = hasil(0).Periode
        Else
            lblHasilTerbaru.Text = "-"
        End If

        ' Populate chart with latest results
        PopulateChart(hasil)
    End Sub

    Private Sub PopulateChart(hasilList As List(Of HasilTOPSIS))
        ' If no data, hide panel to avoid showing empty chart
        If hasilList Is Nothing OrElse hasilList.Count = 0 Then
            Panel1.Visible = False
            Return
        Else
            Panel1.Visible = True
        End If

        Try
            ' Reset chart
            Chart1.Series.Clear()
            Chart1.Titles.Clear()

            ' Title
            Chart1.Titles.Add("Top Siswa - Skor Preferensi")

            ' Prepare series
            Dim series = Chart1.Series.Add("SkorPreferensi")
            series.ChartType = DataVisualization.Charting.SeriesChartType.Column
            series.IsValueShownAsLabel = True
            series.LabelFormat = "P2" ' percentage format (optional)

            ' Limit to top 10
            Dim limit As Integer = Math.Min(10, hasilList.Count)

            For i As Integer = 0 To limit - 1
                Dim h As HasilTOPSIS = hasilList(i)
                ' Use displayed label (name) and value (SkorPreferensi)
                Dim label As String = If(String.IsNullOrEmpty(h.NamaSiswa), $"ID {h.IdSiswa}", h.NamaSiswa)
                series.Points.AddXY(label, CDbl(h.SkorPreferensi))
            Next

            ' Improve axis appearance
            If Chart1.ChartAreas.Count > 0 Then
                Dim area = Chart1.ChartAreas(0)
                area.AxisX.Interval = 1
                area.AxisX.LabelStyle.Angle = -45
                area.AxisX.MajorGrid.Enabled = False
                area.AxisY.MajorGrid.LineDashStyle = DataVisualization.Charting.ChartDashStyle.Dash
                area.RecalculateAxesScale()
            End If

            Chart1.Invalidate()
        Catch ex As Exception
            MessageBox.Show("Error populating chart: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub SiswaToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SiswaToolStripMenuItem.Click
        FormMasterSiswa.Show()
    End Sub

    Private Sub KriteriaToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles KriteriaToolStripMenuItem.Click
        FormPenilaian.Show()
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

    Private Sub ExportExcelToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ExportExcelToolStripMenuItem.Click

    End Sub

    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Panel1.Paint

    End Sub

    Private Sub Chart1_Click(sender As Object, e As EventArgs) Handles Chart1.Click

    End Sub
End Class