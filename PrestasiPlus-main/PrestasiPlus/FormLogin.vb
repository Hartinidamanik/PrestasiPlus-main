Imports MySql.Data.MySqlClient

' Simple session holder for current logged in user
Public Module Session
    Public CurrentUser As User = Nothing
End Module

Public Class FormLogin

    Private db As DatabaseConnection

    Private Sub FormLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        db = DatabaseConnection.Instance

        ' Make Enter key trigger login
        Me.AcceptButton = btnLogin

        ' UI defaults
        txtUsername.Clear()
        txtPassword.Clear()
        txtUsername.Focus()
    End Sub

    ' Login button: validate, query DB, open main form

    ' Simple registration flow using InputBox — creates a record in users (username + password only)
    Private Sub linkRegister_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles linkRegister.LinkClicked
        Try
            Dim username = InputBox("Masukkan username baru:", "Register")
            If String.IsNullOrWhiteSpace(username) Then
                MessageBox.Show("Registrasi dibatalkan atau username kosong.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If

            Dim password = InputBox("Masukkan password:", "Register")
            If String.IsNullOrWhiteSpace(password) Then
                MessageBox.Show("Registrasi dibatalkan atau password kosong.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If

            ' Check if username exists in `users`
            Dim qCheck As String = "SELECT COUNT(*) FROM users WHERE username = @u"
            Dim pCheck() As MySqlParameter = {New MySqlParameter("@u", username)}
            Dim existsObj = db.ExecuteScalar(qCheck, pCheck)
            Dim existsCount = If(IsDBNull(existsObj), 0, Convert.ToInt32(existsObj))

            If existsCount > 0 Then
                MessageBox.Show("Username sudah ada. Pilih username lain.", "Registrasi Gagal", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            ' Insert new user (role column has default in DB so not required here)
            Dim qInsert As String = "INSERT INTO users (username, password) VALUES (@u, @p)"
            Dim pInsert() As MySqlParameter = {
                New MySqlParameter("@u", username),
                New MySqlParameter("@p", password)
            }

            If db.ExecuteNonQuery(qInsert, pInsert) > 0 Then
                MessageBox.Show("Registrasi berhasil. Anda dapat login sekarang.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                MessageBox.Show("Gagal menyimpan user baru.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If

        Catch ex As Exception
            MessageBox.Show("Error registrasi: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Optional: allow Esc to close
    Protected Overrides Function ProcessCmdKey(ByRef msg As Message, keyData As Keys) As Boolean
        If keyData = Keys.Escape Then
            Me.Close()
            Return True
        End If
        Return MyBase.ProcessCmdKey(msg, keyData)
    End Function

    Private Sub Label1_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub Label3_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub Label3_Click_1(sender As Object, e As EventArgs)

    End Sub

    Private Sub txtUsername_TextChanged(sender As Object, e As EventArgs) Handles txtUsername.TextChanged

    End Sub

    Private Sub txtPassword_TextChanged(sender As Object, e As EventArgs) Handles txtPassword.TextChanged

    End Sub

    Private Sub Label2_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Try
            Dim username = txtUsername.Text.Trim()
            Dim password = txtPassword.Text ' plain text as requested

            If String.IsNullOrEmpty(username) Then
                MessageBox.Show("Masukkan username.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtUsername.Focus()
                Return
            End If

            If String.IsNullOrEmpty(password) Then
                MessageBox.Show("Masukkan password.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtPassword.Focus()
                Return
            End If

            ' Query user from `users` table (matching your DB schema)
            Dim query As String = "SELECT * FROM users WHERE username = @u AND password = @p LIMIT 1"
            Dim params() As MySqlParameter = {
                New MySqlParameter("@u", username),
                New MySqlParameter("@p", password)
            }

            Dim dt As DataTable = db.ExecuteReader(query, params)

            If dt.Rows.Count = 0 Then
                MessageBox.Show("Username atau password salah.", "Login Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtPassword.SelectAll()
                txtPassword.Focus()
                Return
            End If

            ' Build User object and set session
            Dim row As DataRow = dt.Rows(0)
            Dim user As New User() With {
                .IdUser = If(IsDBNull(row("id_user")), 0, CInt(row("id_user"))),
                .Username = row("username").ToString(),
                .Password = row("password").ToString(),
                .Role = If(row.Table.Columns.Contains("role") AndAlso Not IsDBNull(row("role")), row("role").ToString(), String.Empty)
            }

            Session.CurrentUser = user

            ' Open main form
            Dim frm As New FormMain()
            frm.Show()
            Me.Hide()

        Catch ex As Exception
            MessageBox.Show("Error login: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub

    Private Sub LinkLabel1_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabel1.LinkClicked
        Me.Close()
    End Sub
End Class