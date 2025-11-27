Imports System.Math
Imports System.Data

' ============================================
' TOPSIS CALCULATOR - FIXED VERSION
' ============================================
Public Class TOPSISCalculator

    Private kriteriaList As List(Of Kriteria)
    Private penilaianList As List(Of Penilaian)
    Private topsisDataList As List(Of TOPSISData)

    Public Sub New()
        kriteriaList = New List(Of Kriteria)
        penilaianList = New List(Of Penilaian)
        topsisDataList = New List(Of TOPSISData)
    End Sub

    ' ============================================
    ' STEP 1: LOAD DATA
    ' ============================================
    Public Sub LoadData(kriteria As List(Of Kriteria), penilaian As List(Of Penilaian))
        Me.kriteriaList = kriteria
        Me.penilaianList = penilaian

        ' Validasi Total Bobot
        Dim totalBobot As Decimal = 0D
        For Each k In kriteria
            totalBobot += k.Bobot
        Next
        If Abs(totalBobot - 1D) > 0.000001D Then
            Throw New Exception($"Total bobot harus = 1.00 (sekarang {totalBobot})")
        End If

        topsisDataList.Clear()
        For Each p In penilaian
            Dim data As New TOPSISData(p.IdSiswa, p.NamaSiswa, p.GetNilaiArray())
            topsisDataList.Add(data)
        Next
    End Sub

    ' ============================================
    ' STEP 2: NORMALISASI - FIXED untuk Decimal
    ' ============================================
    Public Sub NormalisasiMatriks()
        Dim jumlahKriteria As Integer = kriteriaList.Count
        Dim jumlahAlternatif As Integer = topsisDataList.Count

        For j As Integer = 0 To jumlahKriteria - 1
            Dim sumSquares As Decimal = 0D
            For i As Integer = 0 To jumlahAlternatif - 1
                Dim nilai As Decimal = topsisDataList(i).NilaiList(j)
                sumSquares += nilai * nilai
            Next

            Dim akar As Decimal = CDec(Sqrt(CDbl(sumSquares)))

            For i As Integer = 0 To jumlahAlternatif - 1
                Dim nilai As Decimal = topsisDataList(i).NilaiList(j)
                topsisDataList(i).MatriksNormalisasi(j) = If(akar > 0D, nilai / akar, 0D)
            Next
        Next
    End Sub

    ' ============================================
    ' STEP 3: MATRIKS TERBOBOT
    ' ============================================
    Public Sub HitungMatriksTerbobot()
        For Each td As TOPSISData In topsisDataList
            For j As Integer = 0 To kriteriaList.Count - 1
                td.MatriksTerbobot(j) = kriteriaList(j).Bobot * td.MatriksNormalisasi(j)
            Next
        Next
    End Sub

    ' ============================================
    ' STEP 4: SOLUSI IDEAL POSITIF & NEGATIF
    ' ============================================
    Public Function GetSolusiIdealPositif() As List(Of Decimal)
        Dim idealPositif As New List(Of Decimal)
        For j As Integer = 0 To kriteriaList.Count - 1
            Dim colIndex As Integer = j
            Dim nilaiKolom = topsisDataList.Select(Function(t) t.MatriksTerbobot(colIndex)).ToList()
            idealPositif.Add(If(kriteriaList(colIndex).IsBenefit(), nilaiKolom.Max(), nilaiKolom.Min()))
        Next
        Return idealPositif
    End Function

    Public Function GetSolusiIdealNegatif() As List(Of Decimal)
        Dim idealNegatif As New List(Of Decimal)
        For j As Integer = 0 To kriteriaList.Count - 1
            Dim colIndex As Integer = j
            Dim nilaiKolom = topsisDataList.Select(Function(t) t.MatriksTerbobot(colIndex)).ToList()
            idealNegatif.Add(If(kriteriaList(colIndex).IsBenefit(), nilaiKolom.Min(), nilaiKolom.Max()))
        Next
        Return idealNegatif
    End Function

    ' ============================================
    ' STEP 5: JARAK D+ dan D-
    ' ============================================
    Public Sub HitungJarak()
        Dim idealPositif = GetSolusiIdealPositif()
        Dim idealNegatif = GetSolusiIdealNegatif()

        For Each td As TOPSISData In topsisDataList
            Dim sumPositif As Decimal = 0D
            Dim sumNegatif As Decimal = 0D

            For j As Integer = 0 To kriteriaList.Count - 1
                Dim diffPos As Decimal = td.MatriksTerbobot(j) - idealPositif(j)
                Dim diffNeg As Decimal = td.MatriksTerbobot(j) - idealNegatif(j)
                sumPositif += diffPos * diffPos
                sumNegatif += diffNeg * diffNeg
            Next

            td.JarakPositif = CDec(Sqrt(CDbl(sumPositif)))
            td.JarakNegatif = CDec(Sqrt(CDbl(sumNegatif)))
        Next
    End Sub

    ' ============================================
    ' STEP 6: SKOR PREFERENSI
    ' ============================================
    Public Sub HitungSkorPreferensi()
        For Each td As TOPSISData In topsisDataList
            Dim total = td.JarakPositif + td.JarakNegatif
            td.SkorPreferensi = If(total > 0D, td.JarakNegatif / total, 0D)
        Next
    End Sub

    ' ============================================
    ' STEP 7: RANKING
    ' ============================================
    Public Function GetHasilRanking() As List(Of HasilTOPSIS)
        Dim sortedData = topsisDataList.OrderByDescending(Function(d) d.SkorPreferensi).ToList()
        Dim hasilList As New List(Of HasilTOPSIS)
        Dim rank As Integer = 1

        For Each td As TOPSISData In sortedData
            Dim hasil As New HasilTOPSIS(td.IdSiswa, Math.Round(td.SkorPreferensi, 6, MidpointRounding.AwayFromZero), rank, DateTime.Now.ToString("yyyy-MM"))
            hasil.NamaSiswa = td.NamaSiswa
            hasilList.Add(hasil)
            rank += 1
        Next

        Return hasilList
    End Function

    ' ============================================
    ' MAIN CALCULATION
    ' ============================================
    Public Function Calculate() As List(Of HasilTOPSIS)
        NormalisasiMatriks()
        HitungMatriksTerbobot()
        HitungJarak()
        HitungSkorPreferensi()
        Return GetHasilRanking()
    End Function

    ' ============================================
    ' DETAIL PERHITUNGAN (UNTUK DGV) - FIXED
    ' ============================================
    Public Function GetDetailPerhitungan() As DataTable
        Dim dt As New DataTable()
        dt.Columns.Add("Nama Siswa", GetType(String))
        dt.Columns.Add("Akademik", GetType(Decimal))
        dt.Columns.Add("Keaktifan", GetType(Decimal))
        dt.Columns.Add("Disiplin", GetType(Decimal))
        dt.Columns.Add("R_Akademik", GetType(Decimal))
        dt.Columns.Add("R_Keaktifan", GetType(Decimal))
        dt.Columns.Add("R_Disiplin", GetType(Decimal))
        dt.Columns.Add("V_Akademik", GetType(Decimal))
        dt.Columns.Add("V_Keaktifan", GetType(Decimal))
        dt.Columns.Add("V_Disiplin", GetType(Decimal))
        dt.Columns.Add("D+", GetType(Decimal))
        dt.Columns.Add("D-", GetType(Decimal))
        dt.Columns.Add("Skor Preferensi", GetType(Decimal))

        For Each td As TOPSISData In topsisDataList
            dt.Rows.Add(
                td.NamaSiswa,
                Math.Round(td.NilaiList(0), 6, MidpointRounding.AwayFromZero),
                Math.Round(td.NilaiList(1), 6, MidpointRounding.AwayFromZero),
                Math.Round(td.NilaiList(2), 6, MidpointRounding.AwayFromZero),
                Math.Round(td.MatriksNormalisasi(0), 6, MidpointRounding.AwayFromZero),
                Math.Round(td.MatriksNormalisasi(1), 6, MidpointRounding.AwayFromZero),
                Math.Round(td.MatriksNormalisasi(2), 6, MidpointRounding.AwayFromZero),
                Math.Round(td.MatriksTerbobot(0), 6, MidpointRounding.AwayFromZero),
                Math.Round(td.MatriksTerbobot(1), 6, MidpointRounding.AwayFromZero),
                Math.Round(td.MatriksTerbobot(2), 6, MidpointRounding.AwayFromZero),
                Math.Round(td.JarakPositif, 6, MidpointRounding.AwayFromZero),
                Math.Round(td.JarakNegatif, 6, MidpointRounding.AwayFromZero),
                Math.Round(td.SkorPreferensi, 6, MidpointRounding.AwayFromZero)
            )
        Next

        Return dt
    End Function

    ' ============================================
    ' EXPORT KE EXCEL (SUPPORT FORMHITUNG)
    ' ============================================
    Public Sub ExportToExcel(filePath As String, hasil As List(Of HasilTOPSIS))
        Try
            Dim excelApp As Object = CreateObject("Excel.Application")
            Dim workbook As Object = excelApp.Workbooks.Add()
            Dim worksheet As Object = workbook.Worksheets(1)
            worksheet.Name = "Hasil TOPSIS"

            worksheet.Cells(1, 1).Value = "Ranking"
            worksheet.Cells(1, 2).Value = "Nama Siswa"
            worksheet.Cells(1, 3).Value = "Skor Preferensi"

            Dim headerRange As Object = worksheet.Range("A1:C1")
            headerRange.Font.Bold = True
            headerRange.Interior.Color = RGB(79, 129, 189)
            headerRange.Font.Color = RGB(255, 255, 255)

            Dim row As Integer = 2
            For Each h In hasil
                worksheet.Cells(row, 1).Value = h.Ranking
                worksheet.Cells(row, 2).Value = h.NamaSiswa
                worksheet.Cells(row, 3).Value = Math.Round(h.SkorPreferensi, 6, MidpointRounding.AwayFromZero)
                row += 1
            Next

            worksheet.Columns.AutoFit()
            workbook.SaveAs(filePath)
            workbook.Close()
            excelApp.Quit()

            System.Runtime.InteropServices.Marshal.ReleaseComObject(worksheet)
            System.Runtime.InteropServices.Marshal.ReleaseComObject(workbook)
            System.Runtime.InteropServices.Marshal.ReleaseComObject(excelApp)

        Catch ex As Exception
            Throw New Exception("Error export Excel: " & ex.Message)
        End Try
    End Sub

    Friend Sub ExportDetailToExcel(fileName As String)
        Throw New NotImplementedException()
    End Sub
End Class