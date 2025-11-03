<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormPenilaian
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.cmbSiswa = New System.Windows.Forms.ComboBox()
        Me.nudAkademik = New System.Windows.Forms.NumericUpDown()
        Me.nudKeaktifan = New System.Windows.Forms.NumericUpDown()
        Me.nudDisiplin = New System.Windows.Forms.NumericUpDown()
        Me.btnSimpan = New System.Windows.Forms.Button()
        Me.btnBatal = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.dgvPenilaian = New System.Windows.Forms.DataGridView()
        Me.txtSearch = New System.Windows.Forms.TextBox()
        Me.dtpTanggal = New System.Windows.Forms.DateTimePicker()
        Me.lblTotal = New System.Windows.Forms.Label()
        Me.lblSiswaInfo = New System.Windows.Forms.Label()
        Me.btnHapus = New System.Windows.Forms.Button()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        CType(Me.nudAkademik, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.nudKeaktifan, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.nudDisiplin, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvPenilaian, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'cmbSiswa
        '
        Me.cmbSiswa.FormattingEnabled = True
        Me.cmbSiswa.Location = New System.Drawing.Point(144, 39)
        Me.cmbSiswa.Name = "cmbSiswa"
        Me.cmbSiswa.Size = New System.Drawing.Size(121, 24)
        Me.cmbSiswa.TabIndex = 0
        '
        'nudAkademik
        '
        Me.nudAkademik.Location = New System.Drawing.Point(144, 70)
        Me.nudAkademik.Name = "nudAkademik"
        Me.nudAkademik.Size = New System.Drawing.Size(120, 22)
        Me.nudAkademik.TabIndex = 1
        '
        'nudKeaktifan
        '
        Me.nudKeaktifan.Location = New System.Drawing.Point(144, 98)
        Me.nudKeaktifan.Name = "nudKeaktifan"
        Me.nudKeaktifan.Size = New System.Drawing.Size(120, 22)
        Me.nudKeaktifan.TabIndex = 2
        '
        'nudDisiplin
        '
        Me.nudDisiplin.Location = New System.Drawing.Point(144, 126)
        Me.nudDisiplin.Name = "nudDisiplin"
        Me.nudDisiplin.Size = New System.Drawing.Size(120, 22)
        Me.nudDisiplin.TabIndex = 3
        '
        'btnSimpan
        '
        Me.btnSimpan.Location = New System.Drawing.Point(93, 163)
        Me.btnSimpan.Name = "btnSimpan"
        Me.btnSimpan.Size = New System.Drawing.Size(75, 23)
        Me.btnSimpan.TabIndex = 4
        Me.btnSimpan.Text = "Simpan"
        Me.btnSimpan.UseVisualStyleBackColor = True
        '
        'btnBatal
        '
        Me.btnBatal.Location = New System.Drawing.Point(174, 163)
        Me.btnBatal.Name = "btnBatal"
        Me.btnBatal.Size = New System.Drawing.Size(75, 23)
        Me.btnBatal.TabIndex = 5
        Me.btnBatal.Text = "Batal"
        Me.btnBatal.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(9, 47)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(47, 16)
        Me.Label1.TabIndex = 6
        Me.Label1.Text = "Nama:"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(9, 76)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(101, 16)
        Me.Label2.TabIndex = 7
        Me.Label2.Text = "Nilai Akademik:"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(9, 104)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(95, 16)
        Me.Label3.TabIndex = 8
        Me.Label3.Text = "Nilai Keaktifan:"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(9, 132)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(113, 16)
        Me.Label4.TabIndex = 9
        Me.Label4.Text = "Nilai Kedisiplinan:"
        '
        'dgvPenilaian
        '
        Me.dgvPenilaian.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvPenilaian.Location = New System.Drawing.Point(12, 192)
        Me.dgvPenilaian.Name = "dgvPenilaian"
        Me.dgvPenilaian.RowHeadersWidth = 51
        Me.dgvPenilaian.RowTemplate.Height = 24
        Me.dgvPenilaian.Size = New System.Drawing.Size(776, 246)
        Me.dgvPenilaian.TabIndex = 10
        '
        'txtSearch
        '
        Me.txtSearch.Location = New System.Drawing.Point(688, 164)
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.Size = New System.Drawing.Size(100, 22)
        Me.txtSearch.TabIndex = 11
        '
        'dtpTanggal
        '
        Me.dtpTanggal.Location = New System.Drawing.Point(144, 11)
        Me.dtpTanggal.Name = "dtpTanggal"
        Me.dtpTanggal.Size = New System.Drawing.Size(121, 22)
        Me.dtpTanggal.TabIndex = 12
        '
        'lblTotal
        '
        Me.lblTotal.AutoSize = True
        Me.lblTotal.Location = New System.Drawing.Point(316, 131)
        Me.lblTotal.Name = "lblTotal"
        Me.lblTotal.Size = New System.Drawing.Size(48, 16)
        Me.lblTotal.TabIndex = 13
        Me.lblTotal.Text = "Label5"
        '
        'lblSiswaInfo
        '
        Me.lblSiswaInfo.AutoSize = True
        Me.lblSiswaInfo.Location = New System.Drawing.Point(319, 39)
        Me.lblSiswaInfo.Name = "lblSiswaInfo"
        Me.lblSiswaInfo.Size = New System.Drawing.Size(48, 16)
        Me.lblSiswaInfo.TabIndex = 14
        Me.lblSiswaInfo.Text = "Label5"
        '
        'btnHapus
        '
        Me.btnHapus.Location = New System.Drawing.Point(12, 163)
        Me.btnHapus.Name = "btnHapus"
        Me.btnHapus.Size = New System.Drawing.Size(75, 23)
        Me.btnHapus.TabIndex = 15
        Me.btnHapus.Text = "Hapus"
        Me.btnHapus.UseVisualStyleBackColor = True
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(9, 17)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(61, 16)
        Me.Label5.TabIndex = 16
        Me.Label5.Text = "Tanggal:"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(638, 167)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(34, 16)
        Me.Label6.TabIndex = 17
        Me.Label6.Text = "Cari:"
        '
        'FormPenilaian
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.btnHapus)
        Me.Controls.Add(Me.lblSiswaInfo)
        Me.Controls.Add(Me.lblTotal)
        Me.Controls.Add(Me.dtpTanggal)
        Me.Controls.Add(Me.txtSearch)
        Me.Controls.Add(Me.dgvPenilaian)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.btnBatal)
        Me.Controls.Add(Me.btnSimpan)
        Me.Controls.Add(Me.nudDisiplin)
        Me.Controls.Add(Me.nudKeaktifan)
        Me.Controls.Add(Me.nudAkademik)
        Me.Controls.Add(Me.cmbSiswa)
        Me.Name = "FormPenilaian"
        Me.Text = "FormPenilaian"
        CType(Me.nudAkademik, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.nudKeaktifan, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.nudDisiplin, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvPenilaian, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents cmbSiswa As ComboBox
    Friend WithEvents nudAkademik As NumericUpDown
    Friend WithEvents nudKeaktifan As NumericUpDown
    Friend WithEvents nudDisiplin As NumericUpDown
    Friend WithEvents btnSimpan As Button
    Friend WithEvents btnBatal As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents dgvPenilaian As DataGridView
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents dtpTanggal As DateTimePicker
    Friend WithEvents lblTotal As Label
    Friend WithEvents lblSiswaInfo As Label
    Friend WithEvents btnHapus As Button
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
End Class
