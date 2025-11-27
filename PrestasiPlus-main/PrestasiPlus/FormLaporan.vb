Imports System.IO
Imports System.Diagnostics
Imports System.Drawing.Printing
Imports System.Runtime.InteropServices

Public Class btnFilter
    Private siswaDAL As New SiswaDAL()
    Private penilaianDAL As New PenilaianDAL()

    Private Sub btnFilter_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            Me.WindowState = FormWindowState.Maximized
        Catch
        End Try

        ' Initialize date range: default this month
        dtpSampai.Value = Date.Today
        dtpDari.Value = New DateTime(Date.Today.Year, Date.Today.Month, 1)

        LoadCombos()
        ApplyFilter()
    End Sub

    Private Sub LoadCombos()
        ' Jurusan and Kelas from master_siswa
        Try
            cmbJurusan.Items.Clear()
            cmbKelas.Items.Clear()

            cmbJurusan.Items.Add("-- All --")
            cmbKelas.Items.Add("-- All --")

            Dim list = siswaDAL.GetAll()
            Dim jurusans = list.Select(Function(s) s.Jurusan).Where(Function(j) Not String.IsNullOrWhiteSpace(j)).Distinct().OrderBy(Function(x) x).ToList()
            For Each j In jurusans
                cmbJurusan.Items.Add(j)
            Next

            Dim kelass = list.Select(Function(s) s.Kelas).Where(Function(k) Not String.IsNullOrWhiteSpace(k)).Distinct().OrderBy(Function(x) x).ToList()
            For Each k In kelass
                cmbKelas.Items.Add(k)
            Next

            cmbJurusan.SelectedIndex = 0
            cmbKelas.SelectedIndex = 0
        Catch ex As Exception
            MessageBox.Show("Error loading combos: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ApplyFilter()
        Try
            Dim all = penilaianDAL.GetAll()
            If all Is Nothing Then all = New List(Of Penilaian)

            Dim fromDate As Date = dtpDari.Value.Date
            Dim toDate As Date = dtpSampai.Value.Date

            Dim filtered = all.Where(Function(p) p.TanggalPenilaian.Date >= fromDate AndAlso p.TanggalPenilaian.Date <= toDate).ToList()

            ' Filter by jurusan if selected
            If cmbJurusan.SelectedIndex > 0 AndAlso Not String.IsNullOrWhiteSpace(cmbJurusan.SelectedItem.ToString()) Then
                Dim jurusanSel = cmbJurusan.SelectedItem.ToString()
                filtered = filtered.Where(Function(p)
                                              Dim s = siswaDAL.GetById(p.IdSiswa)
                                              Return s IsNot Nothing AndAlso String.Equals(s.Jurusan, jurusanSel, StringComparison.OrdinalIgnoreCase)
                                          End Function).ToList()
            End If

            ' Filter by kelas if selected
            If cmbKelas.SelectedIndex > 0 AndAlso Not String.IsNullOrWhiteSpace(cmbKelas.SelectedItem.ToString()) Then
                Dim kelasSel = cmbKelas.SelectedItem.ToString()
                filtered = filtered.Where(Function(p) String.Equals(p.Kelas, kelasSel, StringComparison.OrdinalIgnoreCase)).ToList()
            End If

            PopulateGrid(filtered)
        Catch ex As Exception
            MessageBox.Show("Error applying filter: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub PopulateGrid(list As List(Of Penilaian))
        Try
            Dim dt As New DataTable()
            dt.Columns.Add("NISN")
            dt.Columns.Add("Nama Siswa")
            dt.Columns.Add("Kelas")
            dt.Columns.Add("Akademik", GetType(Integer))
            dt.Columns.Add("Keaktifan", GetType(Integer))
            dt.Columns.Add("Disiplin", GetType(Integer))
            dt.Columns.Add("Tanggal", GetType(Date))

            For Each p In list
                dt.Rows.Add(p.NISN, p.NamaSiswa, p.Kelas, p.NilaiAkademik, p.NilaiKeaktifan, p.NilaiDisiplin, p.TanggalPenilaian)
            Next

            dgvLaporan.DataSource = dt
            dgvLaporan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        Catch ex As Exception
            MessageBox.Show("Error populating grid: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        ApplyFilter()
    End Sub

    Private Sub cmbJurusan_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbJurusan.SelectedIndexChanged
        ' When jurusan changes, optionally filter kelas list to relevant ones
        Try
            Dim selected = If(cmbJurusan.SelectedIndex > 0, cmbJurusan.SelectedItem.ToString(), String.Empty)
            cmbKelas.Items.Clear()
            cmbKelas.Items.Add("-- All --")

            Dim list = If(String.IsNullOrEmpty(selected), siswaDAL.GetAll(), siswaDAL.GetByJurusan(selected))
            Dim kelass = list.Select(Function(s) s.Kelas).Where(Function(k) Not String.IsNullOrWhiteSpace(k)).Distinct().OrderBy(Function(x) x).ToList()
            For Each k In kelass
                cmbKelas.Items.Add(k)
            Next
            cmbKelas.SelectedIndex = 0
        Catch
        End Try
    End Sub

    Private Sub cmbKelas_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbKelas.SelectedIndexChanged
        ' no-op; user must press Filter
    End Sub

    Private Sub dtpDari_ValueChanged(sender As Object, e As EventArgs) Handles dtpDari.ValueChanged
        ' keep dtpSampai >= dtpDari
        If dtpSampai.Value.Date < dtpDari.Value.Date Then
            dtpSampai.Value = dtpDari.Value
        End If
    End Sub

    Private Sub dtpSampai_ValueChanged(sender As Object, e As EventArgs) Handles dtpSampai.ValueChanged
        ' ensure dates correct
        If dtpSampai.Value.Date < dtpDari.Value.Date Then
            dtpDari.Value = dtpSampai.Value
        End If
    End Sub

    Private Sub btnExport_Click(sender As Object, e As EventArgs) Handles btnExport.Click
        If dgvLaporan.Rows.Count = 0 Then
            MessageBox.Show("Tidak ada data untuk diekspor!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim saveDialog As New SaveFileDialog()
        saveDialog.Filter = "Excel Files|*.xlsx"
        saveDialog.Title = "Export Laporan"
        saveDialog.FileName = $"Laporan_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx"

        If saveDialog.ShowDialog() = DialogResult.OK Then
            Try
                ExportDataGridViewToExcel(dgvLaporan, saveDialog.FileName, "Laporan")
                MessageBox.Show("Export berhasil!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Try
                    Process.Start(New ProcessStartInfo(saveDialog.FileName) With {.UseShellExecute = True})
                Catch
                End Try
            Catch ex As Exception
                MessageBox.Show("Error export: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click
        If dgvLaporan.Rows.Count = 0 Then
            MessageBox.Show("Tidak ada data untuk dicetak!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Dim printDoc As New PrintDocument()
            AddHandler printDoc.PrintPage, AddressOf PrintPageHandler
            Dim pd As New PrintDialog() With {.Document = printDoc}
            If pd.ShowDialog() = DialogResult.OK Then
                printDoc.Print()
            End If
        Catch ex As Exception
            MessageBox.Show("Error print: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private currentPrintRow As Integer = 0

    Private Sub PrintPageHandler(sender As Object, e As PrintPageEventArgs)
        Dim g As Graphics = e.Graphics
        Dim font As New Font("Arial", 10)
        Dim headerFont As New Font("Arial", 12, FontStyle.Bold)
        Dim y As Integer = 40
        Dim left As Integer = 40
        Dim lineHeight As Integer = CInt(font.GetHeight(g)) + 6

        g.DrawString("LAPORAN PENILAIAN SISWA", headerFont, Brushes.Black, left, y)
        y += 30
        g.DrawString($"Periode: {dtpDari.Value:dd MMM yyyy} - {dtpSampai.Value:dd MMM yyyy}", font, Brushes.Black, left, y)
        y += 30

        ' Print column headers
        Dim cols = dgvLaporan.Columns.Cast(Of DataGridViewColumn)().Where(Function(c) c.Visible).ToList()
        Dim x As Integer = left
        Dim colWidths As New List(Of Integer)
        For Each c In cols
            Dim w = CInt((c.Width / dgvLaporan.Width) * (e.MarginBounds.Width))
            colWidths.Add(Math.Max(50, w))
        Next

        ' header
        For i As Integer = 0 To cols.Count - 1
            g.DrawString(cols(i).HeaderText, font, Brushes.Black, x, y)
            x += colWidths(i) + 10
        Next
        y += lineHeight

        ' rows
        While currentPrintRow < dgvLaporan.Rows.Count
            x = left
            Dim row = dgvLaporan.Rows(currentPrintRow)
            For i As Integer = 0 To cols.Count - 1
                Dim txt = If(row.Cells(cols(i).Name).Value, "").ToString()
                g.DrawString(txt, font, Brushes.Black, x, y)
                x += colWidths(i) + 10
            Next
            y += lineHeight
            currentPrintRow += 1

            If y + lineHeight > e.MarginBounds.Bottom Then
                e.HasMorePages = True
                Return
            End If
        End While

        ' finished
        currentPrintRow = 0
        e.HasMorePages = False
    End Sub

    Private Sub ExportDataGridViewToExcel(dgv As DataGridView, filePath As String, sheetName As String)
        Dim excelApp As Object = Nothing
        Dim workbook As Object = Nothing
        Dim worksheet As Object = Nothing

        Try
            excelApp = CreateObject("Excel.Application")
            excelApp.Visible = False
            workbook = excelApp.Workbooks.Add()
            worksheet = workbook.Worksheets(1)
            worksheet.Name = sheetName

            ' headers
            Dim visibleCols = dgv.Columns.Cast(Of DataGridViewColumn)().Where(Function(c) c.Visible).ToList()
            For col As Integer = 0 To visibleCols.Count - 1
                worksheet.Cells(1, col + 1).Value = visibleCols(col).HeaderText
            Next

            Dim headerRange As Object = worksheet.Range("A1", worksheet.Cells(1, visibleCols.Count))
            headerRange.Font.Bold = True
            headerRange.Interior.Color = RGB(79, 129, 189)
            headerRange.Font.Color = RGB(255, 255, 255)

            ' data
            For r As Integer = 0 To dgv.Rows.Count - 1
                Dim visibleColIndex As Integer = 0
                For Each c In visibleCols
                    worksheet.Cells(r + 2, visibleColIndex + 1).Value = If(dgv.Rows(r).Cells(c.Name).Value, "")
                    visibleColIndex += 1
                Next
            Next

            worksheet.Columns.AutoFit()
            workbook.SaveAs(filePath)
            workbook.Close(False)
            excelApp.Quit()
        Finally
            Try
                If worksheet IsNot Nothing Then Marshal.FinalReleaseComObject(worksheet)
            Catch
            End Try
            Try
                If workbook IsNot Nothing Then Marshal.FinalReleaseComObject(workbook)
            Catch
            End Try
            Try
                If excelApp IsNot Nothing Then Marshal.FinalReleaseComObject(excelApp)
            Catch
            End Try

            worksheet = Nothing
            workbook = Nothing
            excelApp = Nothing

            GC.Collect()
            GC.WaitForPendingFinalizers()
            GC.Collect()
            GC.WaitForPendingFinalizers()
        End Try
    End Sub

    Private Sub dgvLaporan_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvLaporan.CellContentClick
        ' no-op
    End Sub

    Private Sub CrystalReportViewer1_Load(sender As Object, e As EventArgs) Handles CrystalReportViewer1.Load
        ' If you plan to show Crystal reports, prepare a ReportDocument and assign to viewer here.
    End Sub
End Class