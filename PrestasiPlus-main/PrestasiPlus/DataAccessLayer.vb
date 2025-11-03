Imports MySql.Data.MySqlClient

' ============================================
' DATA ACCESS LAYER - SISWA
' ============================================
Public Class SiswaDAL
    Private db As DatabaseConnection

    Public Sub New()
        db = DatabaseConnection.Instance
    End Sub

    Public Function GetAll() As List(Of Siswa)
        Dim list As New List(Of Siswa)
        Dim dt As DataTable = db.ExecuteReader("SELECT * FROM master_siswa ORDER BY nama_siswa")

        For Each row As DataRow In dt.Rows
            list.Add(New Siswa(
                CInt(row("id_siswa")),
                row("nisn").ToString(),
                row("nama_siswa").ToString(),
                row("kelas").ToString(),
                row("jurusan").ToString(),
                row("tahun_ajaran").ToString()
            ))
        Next

        Return list
    End Function

    Public Function GetById(id As Integer) As Siswa
        Dim query As String = "SELECT * FROM master_siswa WHERE id_siswa = @id"
        Dim params() As MySqlParameter = {New MySqlParameter("@id", id)}
        Dim dt As DataTable = db.ExecuteReader(query, params)

        If dt.Rows.Count > 0 Then
            Dim row As DataRow = dt.Rows(0)
            Return New Siswa(
                CInt(row("id_siswa")),
                row("nisn").ToString(),
                row("nama_siswa").ToString(),
                row("kelas").ToString(),
                row("jurusan").ToString(),
                row("tahun_ajaran").ToString()
            )
        End If

        Return Nothing
    End Function

    Public Function Insert(siswa As Siswa) As Boolean
        Dim query As String = "INSERT INTO master_siswa (nisn, nama_siswa, kelas, jurusan, tahun_ajaran) " &
                              "VALUES (@nisn, @nama, @kelas, @jurusan, @tahun)"
        Dim params() As MySqlParameter = {
            New MySqlParameter("@nisn", siswa.NISN),
            New MySqlParameter("@nama", siswa.NamaSiswa),
            New MySqlParameter("@kelas", siswa.Kelas),
            New MySqlParameter("@jurusan", siswa.Jurusan),
            New MySqlParameter("@tahun", siswa.TahunAjaran)
        }
        Return db.ExecuteNonQuery(query, params) > 0
    End Function

    Public Function Update(siswa As Siswa) As Boolean
        Dim query As String = "UPDATE master_siswa SET nisn=@nisn, nama_siswa=@nama, kelas=@kelas, " &
                              "jurusan=@jurusan, tahun_ajaran=@tahun WHERE id_siswa=@id"
        Dim params() As MySqlParameter = {
            New MySqlParameter("@id", siswa.IdSiswa),
            New MySqlParameter("@nisn", siswa.NISN),
            New MySqlParameter("@nama", siswa.NamaSiswa),
            New MySqlParameter("@kelas", siswa.Kelas),
            New MySqlParameter("@jurusan", siswa.Jurusan),
            New MySqlParameter("@tahun", siswa.TahunAjaran)
        }
        Return db.ExecuteNonQuery(query, params) > 0
    End Function

    Public Function Delete(id As Integer) As Boolean
        Dim query As String = "DELETE FROM master_siswa WHERE id_siswa = @id"
        Dim params() As MySqlParameter = {New MySqlParameter("@id", id)}
        Return db.ExecuteNonQuery(query, params) > 0
    End Function

    Public Function IsNISNExists(nisn As String, Optional excludeId As Integer = 0) As Boolean
        Dim query As String = "SELECT COUNT(*) FROM master_siswa WHERE nisn = @nisn AND id_siswa != @excludeId"
        Dim params() As MySqlParameter = {
            New MySqlParameter("@nisn", nisn),
            New MySqlParameter("@excludeId", excludeId)
        }
        Return CInt(db.ExecuteScalar(query, params)) > 0
    End Function

    Public Function Search(keyword As String) As List(Of Siswa)
        Dim list As New List(Of Siswa)
        Dim query As String = "SELECT * FROM master_siswa WHERE " &
                             "nisn LIKE @keyword OR nama_siswa LIKE @keyword OR kelas LIKE @keyword " &
                             "ORDER BY nama_siswa"
        Dim params() As MySqlParameter = {New MySqlParameter("@keyword", "%" & keyword & "%")}
        Dim dt As DataTable = db.ExecuteReader(query, params)

        For Each row As DataRow In dt.Rows
            list.Add(New Siswa(
                CInt(row("id_siswa")),
                row("nisn").ToString(),
                row("nama_siswa").ToString(),
                row("kelas").ToString(),
                row("jurusan").ToString(),
                row("tahun_ajaran").ToString()
            ))
        Next

        Return list
    End Function

    Public Function GetByJurusan(jurusan As String) As List(Of Siswa)
        Dim list As New List(Of Siswa)
        Dim query As String = "SELECT * FROM master_siswa WHERE jurusan = @jurusan ORDER BY nama_siswa"
        Dim params() As MySqlParameter = {New MySqlParameter("@jurusan", jurusan)}
        Dim dt As DataTable = db.ExecuteReader(query, params)

        For Each row As DataRow In dt.Rows
            list.Add(New Siswa(
                CInt(row("id_siswa")),
                row("nisn").ToString(),
                row("nama_siswa").ToString(),
                row("kelas").ToString(),
                row("jurusan").ToString(),
                row("tahun_ajaran").ToString()
            ))
        Next

        Return list
    End Function
End Class

' ============================================
' DATA ACCESS LAYER - KRITERIA
' ============================================
Public Class KriteriaDAL
    Private db As DatabaseConnection

    Public Sub New()
        db = DatabaseConnection.Instance
    End Sub

    Public Function GetAll() As List(Of Kriteria)
        Dim list As New List(Of Kriteria)
        Dim dt As DataTable = db.ExecuteReader("SELECT * FROM master_kriteria ORDER BY id_kriteria")

        For Each row As DataRow In dt.Rows
            list.Add(New Kriteria(
                CInt(row("id_kriteria")),
                row("nama_kriteria").ToString(),
                CDec(row("bobot")),
                row("tipe").ToString()
            ))
        Next

        Return list
    End Function

    Public Function Update(kriteria As Kriteria) As Boolean
        Dim query As String = "UPDATE master_kriteria SET nama_kriteria=@nama, bobot=@bobot, tipe=@tipe " &
                              "WHERE id_kriteria=@id"
        Dim params() As MySqlParameter = {
            New MySqlParameter("@id", kriteria.IdKriteria),
            New MySqlParameter("@nama", kriteria.NamaKriteria),
            New MySqlParameter("@bobot", kriteria.Bobot),
            New MySqlParameter("@tipe", kriteria.Tipe)
        }
        Return db.ExecuteNonQuery(query, params) > 0
    End Function

    Public Function GetTotalBobot() As Decimal
        Dim query As String = "SELECT SUM(bobot) FROM master_kriteria"
        Dim result = db.ExecuteScalar(query)
        Return If(IsDBNull(result), 0, CDec(result))
    End Function
End Class

' ============================================
' DATA ACCESS LAYER - PENILAIAN
' ============================================
Public Class PenilaianDAL
    Private db As DatabaseConnection

    Public Sub New()
        db = DatabaseConnection.Instance
    End Sub

    Public Function GetAll() As List(Of Penilaian)
        Dim list As New List(Of Penilaian)
        Dim query As String = "SELECT p.*, s.nisn, s.nama_siswa, s.kelas " &
                             "FROM penilaian_siswa p " &
                             "INNER JOIN master_siswa s ON p.id_siswa = s.id_siswa " &
                             "ORDER BY s.nama_siswa"
        Dim dt As DataTable = db.ExecuteReader(query)

        For Each row As DataRow In dt.Rows
            Dim p As New Penilaian With {
                .IdPenilaian = CInt(row("id_penilaian")),
                .IdSiswa = CInt(row("id_siswa")),
                .NilaiAkademik = CInt(row("nilai_akademik")),
                .NilaiKeaktifan = CInt(row("nilai_keaktifan")),
                .NilaiDisiplin = CInt(row("nilai_disiplin")),
                .TanggalPenilaian = CDate(row("tanggal_penilaian")),
                .NISN = row("nisn").ToString(),
                .NamaSiswa = row("nama_siswa").ToString(),
                .Kelas = row("kelas").ToString()
            }
            list.Add(p)
        Next

        Return list
    End Function

    Public Function GetBySiswaId(idSiswa As Integer) As Penilaian
        Dim query As String = "SELECT * FROM penilaian_siswa WHERE id_siswa = @id"
        Dim params() As MySqlParameter = {New MySqlParameter("@id", idSiswa)}
        Dim dt As DataTable = db.ExecuteReader(query, params)

        If dt.Rows.Count > 0 Then
            Dim row As DataRow = dt.Rows(0)
            Return New Penilaian With {
                .IdPenilaian = CInt(row("id_penilaian")),
                .IdSiswa = CInt(row("id_siswa")),
                .NilaiAkademik = CInt(row("nilai_akademik")),
                .NilaiKeaktifan = CInt(row("nilai_keaktifan")),
                .NilaiDisiplin = CInt(row("nilai_disiplin")),
                .TanggalPenilaian = CDate(row("tanggal_penilaian"))
            }
        End If

        Return Nothing
    End Function

    Public Function Insert(penilaian As Penilaian) As Boolean
        Dim query As String = "INSERT INTO penilaian_siswa (id_siswa, nilai_akademik, nilai_keaktifan, " &
                             "nilai_disiplin, tanggal_penilaian) VALUES (@siswa, @akademik, @keaktifan, @disiplin, @tanggal)"
        Dim params() As MySqlParameter = {
            New MySqlParameter("@siswa", penilaian.IdSiswa),
            New MySqlParameter("@akademik", penilaian.NilaiAkademik),
            New MySqlParameter("@keaktifan", penilaian.NilaiKeaktifan),
            New MySqlParameter("@disiplin", penilaian.NilaiDisiplin),
            New MySqlParameter("@tanggal", penilaian.TanggalPenilaian)
        }
        Return db.ExecuteNonQuery(query, params) > 0
    End Function

    Public Function Update(penilaian As Penilaian) As Boolean
        Dim query As String = "UPDATE penilaian_siswa SET nilai_akademik=@akademik, nilai_keaktifan=@keaktifan, " &
                             "nilai_disiplin=@disiplin WHERE id_penilaian=@id"
        Dim params() As MySqlParameter = {
            New MySqlParameter("@id", penilaian.IdPenilaian),
            New MySqlParameter("@akademik", penilaian.NilaiAkademik),
            New MySqlParameter("@keaktifan", penilaian.NilaiKeaktifan),
            New MySqlParameter("@disiplin", penilaian.NilaiDisiplin)
        }
        Return db.ExecuteNonQuery(query, params) > 0
    End Function

    Public Function Delete(id As Integer) As Boolean
        Dim query As String = "DELETE FROM penilaian_siswa WHERE id_penilaian = @id"
        Dim params() As MySqlParameter = {New MySqlParameter("@id", id)}
        Return db.ExecuteNonQuery(query, params) > 0
    End Function

    Public Function IsPenilaianExists(idSiswa As Integer, Optional excludeId As Integer = 0) As Boolean
        Dim query As String = "SELECT COUNT(*) FROM penilaian_siswa WHERE id_siswa = @siswa AND id_penilaian != @exclude"
        Dim params() As MySqlParameter = {
            New MySqlParameter("@siswa", idSiswa),
            New MySqlParameter("@exclude", excludeId)
        }
        Return CInt(db.ExecuteScalar(query, params)) > 0
    End Function
End Class

' ============================================
' DATA ACCESS LAYER - HASIL TOPSIS
' ============================================
Public Class HasilTOPSISDAL
    Private db As DatabaseConnection

    Public Sub New()
        db = DatabaseConnection.Instance
    End Sub

    Public Function SaveResults(hasilList As List(Of HasilTOPSIS)) As Boolean
        Try
            ' Clear hasil lama untuk periode yang sama
            Dim periode As String = hasilList(0).Periode
            ClearResultsByPeriode(periode)

            ' Insert hasil baru
            For Each hasil In hasilList
                Dim query As String = "INSERT INTO hasil_topsis (id_siswa, skor_preferensi, ranking, periode) " &
                                     "VALUES (@siswa, @skor, @rank, @periode)"
                Dim params() As MySqlParameter = {
                    New MySqlParameter("@siswa", hasil.IdSiswa),
                    New MySqlParameter("@skor", hasil.SkorPreferensi),
                    New MySqlParameter("@rank", hasil.Ranking),
                    New MySqlParameter("@periode", hasil.Periode)
                }
                db.ExecuteNonQuery(query, params)
            Next

            Return True
        Catch ex As Exception
            MessageBox.Show("Error saving results: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End Try
    End Function

    Public Sub ClearResultsByPeriode(periode As String)
        Dim query As String = "DELETE FROM hasil_topsis WHERE periode = @periode"
        Dim params() As MySqlParameter = {New MySqlParameter("@periode", periode)}
        db.ExecuteNonQuery(query, params)
    End Sub

    Public Function GetLatestResults() As List(Of HasilTOPSIS)
        Dim list As New List(Of HasilTOPSIS)
        Dim query As String = "SELECT h.*, s.nisn, s.nama_siswa, s.kelas, s.jurusan " &
                             "FROM hasil_topsis h " &
                             "INNER JOIN master_siswa s ON h.id_siswa = s.id_siswa " &
                             "WHERE h.periode = (SELECT periode FROM hasil_topsis ORDER BY tanggal_hitung DESC LIMIT 1) " &
                             "ORDER BY h.ranking"
        Dim dt As DataTable = db.ExecuteReader(query)

        For Each row As DataRow In dt.Rows
            Dim h As New HasilTOPSIS With {
                .IdHasil = CInt(row("id_hasil")),
                .IdSiswa = CInt(row("id_siswa")),
                .SkorPreferensi = CDec(row("skor_preferensi")),
                .Ranking = CInt(row("ranking")),
                .Periode = row("periode").ToString(),
                .TanggalHitung = CDate(row("tanggal_hitung")),
                .NISN = row("nisn").ToString(),
                .NamaSiswa = row("nama_siswa").ToString(),
                .Kelas = row("kelas").ToString(),
                .Jurusan = row("jurusan").ToString()
            }
            list.Add(h)
        Next

        Return list
    End Function

    Public Function GetAllPeriodes() As List(Of String)
        Dim list As New List(Of String)
        Dim query As String = "SELECT DISTINCT periode FROM hasil_topsis ORDER BY periode DESC"
        Dim dt As DataTable = db.ExecuteReader(query)

        For Each row As DataRow In dt.Rows
            list.Add(row("periode").ToString())
        Next

        Return list
    End Function

    Public Function GetResultsByPeriode(periode As String) As List(Of HasilTOPSIS)
        Dim list As New List(Of HasilTOPSIS)
        Dim query As String = "SELECT h.*, s.nisn, s.nama_siswa, s.kelas, s.jurusan " &
                             "FROM hasil_topsis h " &
                             "INNER JOIN master_siswa s ON h.id_siswa = s.id_siswa " &
                             "WHERE h.periode = @periode ORDER BY h.ranking"
        Dim params() As MySqlParameter = {New MySqlParameter("@periode", periode)}
        Dim dt As DataTable = db.ExecuteReader(query, params)

        For Each row As DataRow In dt.Rows
            Dim h As New HasilTOPSIS With {
                .IdHasil = CInt(row("id_hasil")),
                .IdSiswa = CInt(row("id_siswa")),
                .SkorPreferensi = CDec(row("skor_preferensi")),
                .Ranking = CInt(row("ranking")),
                .Periode = row("periode").ToString(),
                .TanggalHitung = CDate(row("tanggal_hitung")),
                .NISN = row("nisn").ToString(),
                .NamaSiswa = row("nama_siswa").ToString(),
                .Kelas = row("kelas").ToString(),
                .Jurusan = row("jurusan").ToString()
            }
            list.Add(h)
        Next

        Return list
    End Function
End Class