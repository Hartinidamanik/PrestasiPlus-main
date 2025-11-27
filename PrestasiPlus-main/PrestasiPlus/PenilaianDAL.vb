Imports MySql.Data.MySqlClient

' ============================================
' DATA ACCESS LAYER - PENILAIAN - FIXED
' ============================================
Public Class PenilaianDAL
    Private db As DatabaseConnection

    Public Sub New()
        db = DatabaseConnection.Instance
    End Sub

    ' ✅ FIXED: CInt → CDec untuk Decimal values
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
                .NilaiAkademik = CDec(row("nilai_akademik")),      ' ✅ FIXED
                .NilaiKeaktifan = CDec(row("nilai_keaktifan")),    ' ✅ FIXED
                .NilaiDisiplin = CDec(row("nilai_disiplin")),      ' ✅ FIXED
                .TanggalPenilaian = CDate(row("tanggal_penilaian")),
                .NISN = row("nisn").ToString(),
                .NamaSiswa = row("nama_siswa").ToString(),
                .Kelas = row("kelas").ToString()
            }
            list.Add(p)
        Next

        Return list
    End Function

    ' ✅ FIXED: CInt → CDec untuk Decimal values
    Public Function GetBySiswaId(idSiswa As Integer) As Penilaian
        Dim query As String = "SELECT * FROM penilaian_siswa WHERE id_siswa = @id"
        Dim params() As MySqlParameter = {New MySqlParameter("@id", idSiswa)}
        Dim dt As DataTable = db.ExecuteReader(query, params)

        If dt.Rows.Count > 0 Then
            Dim row As DataRow = dt.Rows(0)
            Return New Penilaian With {
                .IdPenilaian = CInt(row("id_penilaian")),
                .IdSiswa = CInt(row("id_siswa")),
                .NilaiAkademik = CDec(row("nilai_akademik")),      ' ✅ FIXED
                .NilaiKeaktifan = CDec(row("nilai_keaktifan")),    ' ✅ FIXED
                .NilaiDisiplin = CDec(row("nilai_disiplin")),      ' ✅ FIXED
                .TanggalPenilaian = CDate(row("tanggal_penilaian"))
            }
        End If

        Return Nothing
    End Function

    ' ✅ FIXED: Gunakan MySqlDbType.Decimal dengan Precision dan Scale
    Public Function Insert(penilaian As Penilaian) As Boolean
        Try
            Dim query As String = "INSERT INTO penilaian_siswa (id_siswa, nilai_akademik, nilai_keaktifan, " &
                                 "nilai_disiplin, tanggal_penilaian) VALUES (@siswa, @akademik, @keaktifan, @disiplin, @tanggal)"

            Dim paramAkademik As New MySqlParameter("@akademik", MySqlDbType.Decimal)
            paramAkademik.Precision = 20
            paramAkademik.Scale = 6
            paramAkademik.Value = penilaian.NilaiAkademik

            Dim paramKeaktifan As New MySqlParameter("@keaktifan", MySqlDbType.Decimal)
            paramKeaktifan.Precision = 20
            paramKeaktifan.Scale = 6
            paramKeaktifan.Value = penilaian.NilaiKeaktifan

            Dim paramDisiplin As New MySqlParameter("@disiplin", MySqlDbType.Decimal)
            paramDisiplin.Precision = 20
            paramDisiplin.Scale = 6
            paramDisiplin.Value = penilaian.NilaiDisiplin

            Dim params() As MySqlParameter = {
                New MySqlParameter("@siswa", penilaian.IdSiswa),
                paramAkademik,
                paramKeaktifan,
                paramDisiplin,
                New MySqlParameter("@tanggal", penilaian.TanggalPenilaian)
            }

            Return db.ExecuteNonQuery(query, params) > 0
        Catch ex As Exception
            MessageBox.Show("Error Insert: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End Try
    End Function

    ' ✅ FIXED: Gunakan MySqlDbType.Decimal dengan Precision dan Scale
    Public Function Update(penilaian As Penilaian) As Boolean
        Try
            Dim query As String = "UPDATE penilaian_siswa SET nilai_akademik=@akademik, nilai_keaktifan=@keaktifan, " &
                                 "nilai_disiplin=@disiplin WHERE id_penilaian=@id"

            Dim paramAkademik As New MySqlParameter("@akademik", MySqlDbType.Decimal)
            paramAkademik.Precision = 20
            paramAkademik.Scale = 6
            paramAkademik.Value = penilaian.NilaiAkademik

            Dim paramKeaktifan As New MySqlParameter("@keaktifan", MySqlDbType.Decimal)
            paramKeaktifan.Precision = 20
            paramKeaktifan.Scale = 6
            paramKeaktifan.Value = penilaian.NilaiKeaktifan

            Dim paramDisiplin As New MySqlParameter("@disiplin", MySqlDbType.Decimal)
            paramDisiplin.Precision = 20
            paramDisiplin.Scale = 6
            paramDisiplin.Value = penilaian.NilaiDisiplin

            Dim params() As MySqlParameter = {
                New MySqlParameter("@id", penilaian.IdPenilaian),
                paramAkademik,
                paramKeaktifan,
                paramDisiplin
            }

            Return db.ExecuteNonQuery(query, params) > 0
        Catch ex As Exception
            MessageBox.Show("Error Update: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End Try
    End Function

    Public Function Delete(id As Integer) As Boolean
        Try
            Dim query As String = "DELETE FROM penilaian_siswa WHERE id_penilaian = @id"
            Dim params() As MySqlParameter = {New MySqlParameter("@id", id)}
            Return db.ExecuteNonQuery(query, params) > 0
        Catch ex As Exception
            MessageBox.Show("Error Delete: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End Try
    End Function

    Public Function IsPenilaianExists(idSiswa As Integer, Optional excludeId As Integer = 0) As Boolean
        Try
            Dim query As String = "SELECT COUNT(*) FROM penilaian_siswa WHERE id_siswa = @siswa AND id_penilaian != @exclude"
            Dim params() As MySqlParameter = {
                New MySqlParameter("@siswa", idSiswa),
                New MySqlParameter("@exclude", excludeId)
            }
            Return CInt(db.ExecuteScalar(query, params)) > 0
        Catch ex As Exception
            MessageBox.Show("Error Check Exists: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End Try
    End Function
End Class