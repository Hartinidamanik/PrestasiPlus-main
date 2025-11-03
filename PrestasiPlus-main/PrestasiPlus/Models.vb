' ============================================
' MODEL: Siswa
' ============================================
Public Class Siswa
    Public Property IdSiswa As Integer
    Public Property NISN As String
    Public Property NamaSiswa As String
    Public Property Kelas As String
    Public Property Jurusan As String
    Public Property TahunAjaran As String

    Public Sub New()
    End Sub

    Public Sub New(id As Integer, nisn As String, nama As String, kelas As String, jurusan As String, tahun As String)
        Me.IdSiswa = id
        Me.NISN = nisn
        Me.NamaSiswa = nama
        Me.Kelas = kelas
        Me.Jurusan = jurusan
        Me.TahunAjaran = tahun
    End Sub

    Public Overrides Function ToString() As String
        Return $"{NISN} - {NamaSiswa}"
    End Function
End Class

' ============================================
' MODEL: Kriteria
' ============================================
Public Class Kriteria
    Public Property IdKriteria As Integer
    Public Property NamaKriteria As String
    Public Property Bobot As Decimal
    Public Property Tipe As String ' Benefit / Cost

    Public Sub New()
    End Sub

    Public Sub New(id As Integer, nama As String, bobot As Decimal, tipe As String)
        Me.IdKriteria = id
        Me.NamaKriteria = nama
        Me.Bobot = bobot
        Me.Tipe = tipe
    End Sub

    Public Function IsBenefit() As Boolean
        Return Tipe.ToUpper() = "BENEFIT"
    End Function

    Public Overrides Function ToString() As String
        Return $"{NamaKriteria} ({Bobot * 100}%)"
    End Function
End Class

' ============================================
' MODEL: Penilaian
' ============================================
Public Class Penilaian
    Public Property IdPenilaian As Integer
    Public Property IdSiswa As Integer
    Public Property NilaiAkademik As Integer
    Public Property NilaiKeaktifan As Integer
    Public Property NilaiDisiplin As Integer
    Public Property TanggalPenilaian As Date

    ' Extended Properties untuk Display
    Public Property NamaSiswa As String
    Public Property NISN As String
    Public Property Kelas As String

    Public Sub New()
        TanggalPenilaian = Date.Today
    End Sub

    Public Sub New(idSiswa As Integer, akademik As Integer, keaktifan As Integer, disiplin As Integer)
        Me.IdSiswa = idSiswa
        Me.NilaiAkademik = akademik
        Me.NilaiKeaktifan = keaktifan
        Me.NilaiDisiplin = disiplin
        Me.TanggalPenilaian = Date.Today
    End Sub

    ' Get Array Nilai untuk Perhitungan - FIXED
    Public Function GetNilaiArray() As List(Of Integer)
        Return New List(Of Integer) From {NilaiAkademik, NilaiKeaktifan, NilaiDisiplin}
    End Function

    ' Validasi Nilai
    Public Function IsValid() As Boolean
        Return NilaiAkademik >= 0 AndAlso NilaiAkademik <= 100 AndAlso
               NilaiKeaktifan >= 0 AndAlso NilaiKeaktifan <= 100 AndAlso
               NilaiDisiplin >= 0 AndAlso NilaiDisiplin <= 100
    End Function

    Public Overrides Function ToString() As String
        Return $"Akademik: {NilaiAkademik}, Keaktifan: {NilaiKeaktifan}, Disiplin: {NilaiDisiplin}"
    End Function
End Class

' ============================================
' MODEL: Hasil TOPSIS
' ============================================
Public Class HasilTOPSIS
    Public Property IdHasil As Integer
    Public Property IdSiswa As Integer
    Public Property SkorPreferensi As Decimal
    Public Property Ranking As Integer
    Public Property Periode As String
    Public Property TanggalHitung As Date

    ' Extended Properties
    Public Property NISN As String
    Public Property NamaSiswa As String
    Public Property Kelas As String
    Public Property Jurusan As String

    Public Sub New()
    End Sub

    Public Sub New(idSiswa As Integer, skor As Decimal, rank As Integer, periode As String)
        Me.IdSiswa = idSiswa
        Me.SkorPreferensi = skor
        Me.Ranking = rank
        Me.Periode = periode
        Me.TanggalHitung = Date.Today
    End Sub

    Public Function GetPersentaseScore() As String
        Return $"{(SkorPreferensi * 100):F2}%"
    End Function

    Public Overrides Function ToString() As String
        Return $"Rank {Ranking}: {NamaSiswa} - Score: {GetPersentaseScore()}"
    End Function
End Class

' ============================================
' MODEL: User
' ============================================
Public Class User
    Public Property IdUser As Integer
    Public Property Username As String
    Public Property Password As String
    Public Property Role As String

    Public Sub New()
    End Sub

    Public Sub New(username As String, password As String, role As String)
        Me.Username = username
        Me.Password = password
        Me.Role = role
    End Sub

    Public Function IsAdmin() As Boolean
        Return Role.ToUpper() = "ADMIN"
    End Function
End Class

' ============================================
' MODEL: Data untuk TOPSIS Calculation - FIXED
' ============================================
Public Class TOPSISData
    Public Property IdSiswa As Integer
    Public Property NamaSiswa As String

    ' FIXED: Use List instead of Array
    Public Property NilaiList As List(Of Integer)
    Public Property MatriksNormalisasi As List(Of Decimal)
    Public Property MatriksTerbobot As List(Of Decimal)

    Public Property JarakPositif As Decimal
    Public Property JarakNegatif As Decimal
    Public Property SkorPreferensi As Decimal

    Public Sub New()
        NilaiList = New List(Of Integer)
        MatriksNormalisasi = New List(Of Decimal)
        MatriksTerbobot = New List(Of Decimal)
    End Sub

    Public Sub New(idSiswa As Integer, nama As String, nilaiList As List(Of Integer))
        Me.IdSiswa = idSiswa
        Me.NamaSiswa = nama
        Me.NilaiList = New List(Of Integer)(nilaiList)

        ' Initialize normalized and weighted matrices
        MatriksNormalisasi = New List(Of Decimal)
        MatriksTerbobot = New List(Of Decimal)

        For i As Integer = 0 To nilaiList.Count - 1
            MatriksNormalisasi.Add(0)
            MatriksTerbobot.Add(0)
        Next
    End Sub

    Public Overrides Function ToString() As String
        Return $"{NamaSiswa} - Score: {SkorPreferensi:F4}"
    End Function
End Class