Imports System.Math

' ============================================
' TOPSIS CALCULATOR - FIXED for VB.NET
' Metode: Technique for Order Preference by Similarity to Ideal Solution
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
    ' STEP 1: Load Data Kriteria dan Penilaian
    ' ============================================
    Public Sub LoadData(kriteria As List(Of Kriteria), penilaian As List(Of Penilaian))
        Me.kriteriaList = kriteria
        Me.penilaianList = penilaian

        ' Validasi Total Bobot harus = 1.00
        Dim totalBobot As Decimal = 0
        For Each k In kriteria
            totalBobot += k.Bobot
        Next

        If Math.Abs(totalBobot - 1D) > 0.01D Then
            Throw New Exception($"Total bobot kriteria harus = 1.00. Saat ini: {totalBobot}")
        End If

        ' Convert Penilaian ke TOPSISData
        topsisDataList.Clear()
        For Each p In penilaian
            Dim data As New TOPSISData(p.IdSiswa, p.NamaSiswa, p.GetNilaiArray())
            topsisDataList.Add(data)
        Next
    End Sub

    ' ============================================
    ' STEP 2: Normalisasi Matriks (Vector Normalization)
    ' r_ij = x_ij / sqrt(sum(x_ij^2))
    ' ============================================
    Public Sub NormalisasiMatriks()
        Dim jumlahKriteria As Integer = kriteriaList.Count
        Dim jumlahAlternatif As Integer = topsisDataList.Count

        ' Hitung untuk setiap kriteria (kolom)
        For j As Integer = 0 To jumlahKriteria - 1
            ' Hitung sum of squares untuk kolom j
            Dim sumSquares As Decimal = 0
            For i As Integer = 0 To jumlahAlternatif - 1
                Dim nilai As Decimal = CDec(topsisDataList(i).NilaiList(j))
                sumSquares += nilai * nilai
            Next

            ' Akar kuadrat
            Dim akar As Decimal = CDec(Sqrt(CDbl(sumSquares)))

            ' Normalisasi setiap elemen di kolom j
            For i As Integer = 0 To jumlahAlternatif - 1
                Dim nilai As Decimal = CDec(topsisDataList(i).NilaiList(j))
                topsisDataList(i).MatriksNormalisasi(j) = If(akar > 0, nilai / akar, 0)
            Next
        Next
    End Sub

    ' ============================================
    ' STEP 3: Matriks Terbobot
    ' v_ij = w_j * r_ij
    ' ============================================
    Public Sub HitungMatriksTerbobot()
        Dim jumlahKriteria As Integer = kriteriaList.Count
        Dim jumlahAlternatif As Integer = topsisDataList.Count

        For i As Integer = 0 To jumlahAlternatif - 1
            For j As Integer = 0 To jumlahKriteria - 1
                Dim bobot As Decimal = kriteriaList(j).Bobot
                Dim normalized As Decimal = topsisDataList(i).MatriksNormalisasi(j)
                topsisDataList(i).MatriksTerbobot(j) = bobot * normalized
            Next
        Next
    End Sub

    ' ============================================
    ' STEP 4: Solusi Ideal Positif dan Negatif
    ' A+ = max (benefit) or min (cost)
    ' A- = min (benefit) or max (cost)
    ' ============================================
    Public Function GetSolusiIdealPositif() As List(Of Decimal)
        Dim jumlahKriteria As Integer = kriteriaList.Count
        Dim idealPositif As New List(Of Decimal)

        For j As Integer = 0 To jumlahKriteria - 1
            Dim nilaiKolom As New List(Of Decimal)
            For Each td As TOPSISData In topsisDataList
                nilaiKolom.Add(td.MatriksTerbobot(j))
            Next

            If kriteriaList(j).IsBenefit() Then
                idealPositif.Add(nilaiKolom.Max()) ' Benefit: ambil max
            Else
                idealPositif.Add(nilaiKolom.Min()) ' Cost: ambil min
            End If
        Next

        Return idealPositif
    End Function

    Public Function GetSolusiIdealNegatif() As List(Of Decimal)
        Dim jumlahKriteria As Integer = kriteriaList.Count
        Dim idealNegatif As New List(Of Decimal)

        For j As Integer = 0 To jumlahKriteria - 1
            Dim nilaiKolom As New List(Of Decimal)
            For Each td As TOPSISData In topsisDataList
                nilaiKolom.Add(td.MatriksTerbobot(j))
            Next

            If kriteriaList(j).IsBenefit() Then
                idealNegatif.Add(nilaiKolom.Min()) ' Benefit: ambil min
            Else
                idealNegatif.Add(nilaiKolom.Max()) ' Cost: ambil max
            End If
        Next

        Return idealNegatif
    End Function

    ' ============================================
    ' STEP 5: Hitung Jarak ke Solusi Ideal
    ' D+ = sqrt(sum((v_ij - A+_j)^2))
    ' D- = sqrt(sum((v_ij - A-_j)^2))
    ' ============================================
    Public Sub HitungJarak()
        Dim idealPositif As List(Of Decimal) = GetSolusiIdealPositif()
        Dim idealNegatif As List(Of Decimal) = GetSolusiIdealNegatif()
        Dim jumlahKriteria As Integer = kriteriaList.Count

        For Each td As TOPSISData In topsisDataList
            Dim sumPositif As Decimal = 0
            Dim sumNegatif As Decimal = 0

            For j As Integer = 0 To jumlahKriteria - 1
                Dim selisihPositif As Decimal = td.MatriksTerbobot(j) - idealPositif(j)
                Dim selisihNegatif As Decimal = td.MatriksTerbobot(j) - idealNegatif(j)

                sumPositif += selisihPositif * selisihPositif
                sumNegatif += selisihNegatif * selisihNegatif
            Next

            td.JarakPositif = CDec(Sqrt(CDbl(sumPositif)))
            td.JarakNegatif = CDec(Sqrt(CDbl(sumNegatif)))
        Next
    End Sub

    ' ============================================
    ' STEP 6: Hitung Skor Preferensi (Closeness)
    ' C_i = D- / (D+ + D-)
    ' ============================================
    Public Sub HitungSkorPreferensi()
        For Each td As TOPSISData In topsisDataList
            Dim total As Decimal = td.JarakPositif + td.JarakNegatif
            If total > 0 Then
                td.SkorPreferensi = td.JarakNegatif / total
            Else
                td.SkorPreferensi = 0
            End If
        Next
    End Sub

    ' ============================================
    ' STEP 7: Urutkan Berdasarkan Skor (Descending)
    ' ============================================
    Public Function GetHasilRanking() As List(Of HasilTOPSIS)
        ' Sort descending by skor
        Dim sortedData = topsisDataList.OrderByDescending(Function(d) d.SkorPreferensi).ToList()

        Dim hasilList As New List(Of HasilTOPSIS)
        Dim rank As Integer = 1

        For Each td As TOPSISData In sortedData
            Dim hasil As New HasilTOPSIS(
                td.IdSiswa,
                td.SkorPreferensi,
                rank,
                DateTime.Now.ToString("yyyy-MM")
            )
            hasil.NamaSiswa = td.NamaSiswa
            hasilList.Add(hasil)
            rank += 1
        Next

        Return hasilList
    End Function

    ' ============================================
    ' MAIN CALCULATION METHOD
    ' ============================================
    Public Function Calculate() As List(Of HasilTOPSIS)
        Try
            ' Step 2: Normalisasi
            NormalisasiMatriks()

            ' Step 3: Matriks Terbobot
            HitungMatriksTerbobot()

            ' Step 5: Hitung Jarak
            HitungJarak()

            ' Step 6: Hitung Skor Preferensi
            HitungSkorPreferensi()

            ' Step 7: Return Hasil Ranking
            Return GetHasilRanking()

        Catch ex As Exception
            Throw New Exception("Error dalam perhitungan TOPSIS: " & ex.Message)
        End Try
    End Function

    ' ============================================
    ' GET DETAIL PERHITUNGAN (untuk Debug/Report)
    ' ============================================
    Public Function GetDetailPerhitungan() As DataTable
        Dim dt As New DataTable()
        dt.Columns.Add("Nama Siswa", GetType(String))
        dt.Columns.Add("Nilai Akademik", GetType(Integer))
        dt.Columns.Add("Nilai Keaktifan", GetType(Integer))
        dt.Columns.Add("Nilai Disiplin", GetType(Integer))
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
                td.NilaiList(0),
                td.NilaiList(1),
                td.NilaiList(2),
                Math.Round(td.MatriksNormalisasi(0), 4),
                Math.Round(td.MatriksNormalisasi(1), 4),
                Math.Round(td.MatriksNormalisasi(2), 4),
                Math.Round(td.MatriksTerbobot(0), 4),
                Math.Round(td.MatriksTerbobot(1), 4),
                Math.Round(td.MatriksTerbobot(2), 4),
                Math.Round(td.JarakPositif, 4),
                Math.Round(td.JarakNegatif, 4),
                Math.Round(td.SkorPreferensi, 6)
            )
        Next

        Return dt
    End Function

    ' ============================================
    ' EXPORT HASIL KE EXCEL
    ' ============================================
    Public Sub ExportToExcel(filePath As String, hasil As List(Of HasilTOPSIS))
        Try
            ' Buat Excel Application
            Dim excelApp As Object = CreateObject("Excel.Application")
            Dim workbook As Object = excelApp.Workbooks.Add()
            Dim worksheet As Object = workbook.Worksheets(1)

            ' Header
            worksheet.Cells(1, 1).Value = "Ranking"
            worksheet.Cells(1, 2).Value = "NISN"
            worksheet.Cells(1, 3).Value = "Nama Siswa"
            worksheet.Cells(1, 4).Value = "Kelas"
            worksheet.Cells(1, 5).Value = "Jurusan"
            worksheet.Cells(1, 6).Value = "Skor Preferensi"

            ' Format header
            Dim headerRange As Object = worksheet.Range("A1:F1")
            headerRange.Font.Bold = True
            headerRange.Interior.Color = RGB(79, 129, 189)
            headerRange.Font.Color = RGB(255, 255, 255)

            ' Data
            Dim row As Integer = 2
            For Each h In hasil
                worksheet.Cells(row, 1).Value = h.Ranking
                worksheet.Cells(row, 2).Value = h.NISN
                worksheet.Cells(row, 3).Value = h.NamaSiswa
                worksheet.Cells(row, 4).Value = h.Kelas
                worksheet.Cells(row, 5).Value = h.Jurusan
                worksheet.Cells(row, 6).Value = h.SkorPreferensi
                row += 1
            Next

            ' Auto-fit columns
            worksheet.Columns.AutoFit()

            ' Save
            workbook.SaveAs(filePath)
            workbook.Close()
            excelApp.Quit()

            ' Release COM objects
            System.Runtime.InteropServices.Marshal.ReleaseComObject(worksheet)
            System.Runtime.InteropServices.Marshal.ReleaseComObject(workbook)
            System.Runtime.InteropServices.Marshal.ReleaseComObject(excelApp)

        Catch ex As Exception
            Throw New Exception("Error export Excel: " & ex.Message)
        End Try
    End Sub

End Class