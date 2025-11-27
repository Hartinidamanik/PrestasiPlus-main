<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormMasterSiswa
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.dgvSiswa = New System.Windows.Forms.DataGridView()
        Me.txtNama = New System.Windows.Forms.TextBox()
        Me.txtNISN = New System.Windows.Forms.TextBox()
        Me.txtKelas = New System.Windows.Forms.TextBox()
        Me.txtJurusan = New System.Windows.Forms.TextBox()
        Me.txtTahun = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.btnTambah = New System.Windows.Forms.Button()
        Me.btnEdit = New System.Windows.Forms.Button()
        Me.btnHapus = New System.Windows.Forms.Button()
        Me.btnBatal = New System.Windows.Forms.Button()
        Me.txtSearch = New System.Windows.Forms.TextBox()
        Me.btnImportExcel = New System.Windows.Forms.Button()
        Me.MasterSiswaToolStripMenuItem = New System.Windows.Forms.MenuStrip()
        Me.MasterDataToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.SiswaToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.TransaksiToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.InputPenilaianToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ProsesToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.HitungTOPSISToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.LaporanToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.LihatHasilToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolsToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.BackupToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.AboutToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.LogoutToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.Label6 = New System.Windows.Forms.Label()
        CType(Me.dgvSiswa, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.MasterSiswaToolStripMenuItem.SuspendLayout()
        Me.SuspendLayout()
        '
        'dgvSiswa
        '
        DataGridViewCellStyle3.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(97, Byte), Integer), CType(CType(181, Byte), Integer))
        Me.dgvSiswa.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle3
        Me.dgvSiswa.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.dgvSiswa.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvSiswa.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight
        Me.dgvSiswa.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvSiswa.ColumnHeadersHeight = 29
        Me.dgvSiswa.GridColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(97, Byte), Integer), CType(CType(181, Byte), Integer))
        Me.dgvSiswa.Location = New System.Drawing.Point(1026, 496)
        Me.dgvSiswa.Name = "dgvSiswa"
        Me.dgvSiswa.RowHeadersWidth = 51
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Century Gothic", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle4.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(97, Byte), Integer), CType(CType(181, Byte), Integer))
        Me.dgvSiswa.RowsDefaultCellStyle = DataGridViewCellStyle4
        Me.dgvSiswa.RowTemplate.Height = 24
        Me.dgvSiswa.Size = New System.Drawing.Size(811, 480)
        Me.dgvSiswa.TabIndex = 10
        '
        'txtNama
        '
        Me.txtNama.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.txtNama.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtNama.Font = New System.Drawing.Font("Century Gothic", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtNama.Location = New System.Drawing.Point(686, 218)
        Me.txtNama.Name = "txtNama"
        Me.txtNama.Size = New System.Drawing.Size(233, 23)
        Me.txtNama.TabIndex = 1
        '
        'txtNISN
        '
        Me.txtNISN.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.txtNISN.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtNISN.Font = New System.Drawing.Font("Century Gothic", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtNISN.Location = New System.Drawing.Point(686, 190)
        Me.txtNISN.Name = "txtNISN"
        Me.txtNISN.Size = New System.Drawing.Size(233, 23)
        Me.txtNISN.TabIndex = 2
        '
        'txtKelas
        '
        Me.txtKelas.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.txtKelas.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtKelas.Font = New System.Drawing.Font("Century Gothic", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtKelas.Location = New System.Drawing.Point(686, 246)
        Me.txtKelas.Name = "txtKelas"
        Me.txtKelas.Size = New System.Drawing.Size(233, 23)
        Me.txtKelas.TabIndex = 3
        '
        'txtJurusan
        '
        Me.txtJurusan.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.txtJurusan.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtJurusan.Font = New System.Drawing.Font("Century Gothic", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtJurusan.Location = New System.Drawing.Point(686, 274)
        Me.txtJurusan.Name = "txtJurusan"
        Me.txtJurusan.Size = New System.Drawing.Size(233, 23)
        Me.txtJurusan.TabIndex = 4
        '
        'txtTahun
        '
        Me.txtTahun.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.txtTahun.BackColor = System.Drawing.Color.White
        Me.txtTahun.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtTahun.Font = New System.Drawing.Font("Century Gothic", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTahun.ForeColor = System.Drawing.Color.Black
        Me.txtTahun.Location = New System.Drawing.Point(686, 302)
        Me.txtTahun.Name = "txtTahun"
        Me.txtTahun.Size = New System.Drawing.Size(233, 23)
        Me.txtTahun.TabIndex = 5
        '
        'Label1
        '
        Me.Label1.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Font = New System.Drawing.Font("Century Gothic", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(518, 191)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(55, 21)
        Me.Label1.TabIndex = 6
        Me.Label1.Text = "NISN:"
        '
        'Label2
        '
        Me.Label2.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.Color.Transparent
        Me.Label2.Font = New System.Drawing.Font("Century Gothic", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(518, 218)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(69, 21)
        Me.Label2.TabIndex = 7
        Me.Label2.Text = "Nama:"
        '
        'Label3
        '
        Me.Label3.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label3.AutoSize = True
        Me.Label3.BackColor = System.Drawing.Color.Transparent
        Me.Label3.Font = New System.Drawing.Font("Century Gothic", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(518, 246)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(60, 21)
        Me.Label3.TabIndex = 8
        Me.Label3.Text = "Kelas:"
        '
        'Label4
        '
        Me.Label4.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label4.AutoSize = True
        Me.Label4.BackColor = System.Drawing.Color.Transparent
        Me.Label4.Font = New System.Drawing.Font("Century Gothic", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(518, 274)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(81, 21)
        Me.Label4.TabIndex = 9
        Me.Label4.Text = "Jurusan:"
        '
        'Label5
        '
        Me.Label5.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label5.AutoSize = True
        Me.Label5.BackColor = System.Drawing.Color.Transparent
        Me.Label5.Font = New System.Drawing.Font("Century Gothic", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(518, 302)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(68, 21)
        Me.Label5.TabIndex = 10
        Me.Label5.Text = "Tahun:"
        '
        'btnTambah
        '
        Me.btnTambah.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.btnTambah.BackColor = System.Drawing.Color.Transparent
        Me.btnTambah.FlatAppearance.BorderSize = 0
        Me.btnTambah.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnTambah.Font = New System.Drawing.Font("Century Gothic", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnTambah.Location = New System.Drawing.Point(999, 419)
        Me.btnTambah.Name = "btnTambah"
        Me.btnTambah.Size = New System.Drawing.Size(113, 32)
        Me.btnTambah.TabIndex = 11
        Me.btnTambah.Text = "Tambah"
        Me.btnTambah.UseVisualStyleBackColor = False
        '
        'btnEdit
        '
        Me.btnEdit.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.btnEdit.BackColor = System.Drawing.Color.Transparent
        Me.btnEdit.FlatAppearance.BorderSize = 0
        Me.btnEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnEdit.Font = New System.Drawing.Font("Century Gothic", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnEdit.Location = New System.Drawing.Point(500, 419)
        Me.btnEdit.Name = "btnEdit"
        Me.btnEdit.Size = New System.Drawing.Size(112, 32)
        Me.btnEdit.TabIndex = 12
        Me.btnEdit.Text = "Edit"
        Me.btnEdit.UseVisualStyleBackColor = False
        '
        'btnHapus
        '
        Me.btnHapus.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.btnHapus.BackColor = System.Drawing.Color.Transparent
        Me.btnHapus.FlatAppearance.BorderSize = 0
        Me.btnHapus.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnHapus.Font = New System.Drawing.Font("Century Gothic", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnHapus.Location = New System.Drawing.Point(665, 419)
        Me.btnHapus.Name = "btnHapus"
        Me.btnHapus.Size = New System.Drawing.Size(112, 32)
        Me.btnHapus.TabIndex = 13
        Me.btnHapus.Text = "     Hapus"
        Me.btnHapus.UseVisualStyleBackColor = False
        '
        'btnBatal
        '
        Me.btnBatal.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.btnBatal.BackColor = System.Drawing.Color.Transparent
        Me.btnBatal.FlatAppearance.BorderSize = 0
        Me.btnBatal.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBatal.Font = New System.Drawing.Font("Century Gothic", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnBatal.Location = New System.Drawing.Point(838, 419)
        Me.btnBatal.Name = "btnBatal"
        Me.btnBatal.Size = New System.Drawing.Size(105, 32)
        Me.btnBatal.TabIndex = 14
        Me.btnBatal.Text = "Batal"
        Me.btnBatal.UseVisualStyleBackColor = False
        '
        'txtSearch
        '
        Me.txtSearch.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.txtSearch.BackColor = System.Drawing.Color.FromArgb(CType(CType(217, Byte), Integer), CType(CType(217, Byte), Integer), CType(CType(217, Byte), Integer))
        Me.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtSearch.Font = New System.Drawing.Font("Century Gothic", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearch.Location = New System.Drawing.Point(1569, 424)
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.Size = New System.Drawing.Size(281, 23)
        Me.txtSearch.TabIndex = 15
        '
        'btnImportExcel
        '
        Me.btnImportExcel.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.btnImportExcel.BackColor = System.Drawing.Color.FromArgb(CType(CType(253, Byte), Integer), CType(CType(249, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.btnImportExcel.FlatAppearance.BorderSize = 0
        Me.btnImportExcel.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnImportExcel.Font = New System.Drawing.Font("Century Gothic", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnImportExcel.Location = New System.Drawing.Point(1709, 137)
        Me.btnImportExcel.Name = "btnImportExcel"
        Me.btnImportExcel.Size = New System.Drawing.Size(152, 52)
        Me.btnImportExcel.TabIndex = 16
        Me.btnImportExcel.Text = "Import Data"
        Me.btnImportExcel.UseVisualStyleBackColor = False
        '
        'MasterSiswaToolStripMenuItem
        '
        Me.MasterSiswaToolStripMenuItem.AutoSize = False
        Me.MasterSiswaToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(97, Byte), Integer), CType(CType(181, Byte), Integer))
        Me.MasterSiswaToolStripMenuItem.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.MasterSiswaToolStripMenuItem.Dock = System.Windows.Forms.DockStyle.Left
        Me.MasterSiswaToolStripMenuItem.Font = New System.Drawing.Font("Century Gothic", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.MasterSiswaToolStripMenuItem.GripMargin = New System.Windows.Forms.Padding(0)
        Me.MasterSiswaToolStripMenuItem.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.MasterSiswaToolStripMenuItem.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.MasterSiswaToolStripMenuItem.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.MasterDataToolStripMenuItem, Me.TransaksiToolStripMenuItem, Me.ProsesToolStripMenuItem, Me.LaporanToolStripMenuItem, Me.ToolsToolStripMenuItem, Me.LogoutToolStripMenuItem})
        Me.MasterSiswaToolStripMenuItem.Location = New System.Drawing.Point(0, 0)
        Me.MasterSiswaToolStripMenuItem.Margin = New System.Windows.Forms.Padding(10)
        Me.MasterSiswaToolStripMenuItem.Name = "MasterSiswaToolStripMenuItem"
        Me.MasterSiswaToolStripMenuItem.Padding = New System.Windows.Forms.Padding(0, 140, 0, 0)
        Me.MasterSiswaToolStripMenuItem.RenderMode = System.Windows.Forms.ToolStripRenderMode.Professional
        Me.MasterSiswaToolStripMenuItem.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.MasterSiswaToolStripMenuItem.Size = New System.Drawing.Size(250, 1055)
        Me.MasterSiswaToolStripMenuItem.TabIndex = 23
        Me.MasterSiswaToolStripMenuItem.Text = "MenuStrip1"
        '
        'MasterDataToolStripMenuItem
        '
        Me.MasterDataToolStripMenuItem.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.MasterDataToolStripMenuItem.CheckOnClick = True
        Me.MasterDataToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.SiswaToolStripMenuItem})
        Me.MasterDataToolStripMenuItem.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.MasterDataToolStripMenuItem.Image = Global.PrestasiPlus.My.Resources.Resources.person__1_
        Me.MasterDataToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None
        Me.MasterDataToolStripMenuItem.Name = "MasterDataToolStripMenuItem"
        Me.MasterDataToolStripMenuItem.Size = New System.Drawing.Size(249, 86)
        Me.MasterDataToolStripMenuItem.Text = "Master Data"
        Me.MasterDataToolStripMenuItem.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'SiswaToolStripMenuItem
        '
        Me.SiswaToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(97, Byte), Integer), CType(CType(181, Byte), Integer))
        Me.SiswaToolStripMenuItem.Name = "SiswaToolStripMenuItem"
        Me.SiswaToolStripMenuItem.Size = New System.Drawing.Size(141, 26)
        Me.SiswaToolStripMenuItem.Text = "Siswa"
        '
        'TransaksiToolStripMenuItem
        '
        Me.TransaksiToolStripMenuItem.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.TransaksiToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.InputPenilaianToolStripMenuItem})
        Me.TransaksiToolStripMenuItem.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.TransaksiToolStripMenuItem.Image = Global.PrestasiPlus.My.Resources.Resources.keyboard_filled
        Me.TransaksiToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None
        Me.TransaksiToolStripMenuItem.Name = "TransaksiToolStripMenuItem"
        Me.TransaksiToolStripMenuItem.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TransaksiToolStripMenuItem.Size = New System.Drawing.Size(249, 86)
        Me.TransaksiToolStripMenuItem.Text = "Transaksi"
        Me.TransaksiToolStripMenuItem.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'InputPenilaianToolStripMenuItem
        '
        Me.InputPenilaianToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(97, Byte), Integer), CType(CType(181, Byte), Integer))
        Me.InputPenilaianToolStripMenuItem.Name = "InputPenilaianToolStripMenuItem"
        Me.InputPenilaianToolStripMenuItem.Size = New System.Drawing.Size(223, 26)
        Me.InputPenilaianToolStripMenuItem.Text = "Input Penilaian"
        '
        'ProsesToolStripMenuItem
        '
        Me.ProsesToolStripMenuItem.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.ProsesToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.HitungTOPSISToolStripMenuItem})
        Me.ProsesToolStripMenuItem.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.ProsesToolStripMenuItem.Image = Global.PrestasiPlus.My.Resources.Resources.Circular_indeterminate_progress_indicator__1_
        Me.ProsesToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None
        Me.ProsesToolStripMenuItem.Name = "ProsesToolStripMenuItem"
        Me.ProsesToolStripMenuItem.Size = New System.Drawing.Size(249, 87)
        Me.ProsesToolStripMenuItem.Text = "Proses"
        Me.ProsesToolStripMenuItem.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'HitungTOPSISToolStripMenuItem
        '
        Me.HitungTOPSISToolStripMenuItem.BackColor = System.Drawing.Color.White
        Me.HitungTOPSISToolStripMenuItem.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.HitungTOPSISToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(97, Byte), Integer), CType(CType(181, Byte), Integer))
        Me.HitungTOPSISToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None
        Me.HitungTOPSISToolStripMenuItem.ImageTransparentColor = System.Drawing.Color.White
        Me.HitungTOPSISToolStripMenuItem.Name = "HitungTOPSISToolStripMenuItem"
        Me.HitungTOPSISToolStripMenuItem.Size = New System.Drawing.Size(210, 26)
        Me.HitungTOPSISToolStripMenuItem.Text = "Hitung TOPSIS"
        Me.HitungTOPSISToolStripMenuItem.TextDirection = System.Windows.Forms.ToolStripTextDirection.Horizontal
        Me.HitungTOPSISToolStripMenuItem.TextImageRelation = System.Windows.Forms.TextImageRelation.Overlay
        '
        'LaporanToolStripMenuItem
        '
        Me.LaporanToolStripMenuItem.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.LaporanToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.LihatHasilToolStripMenuItem})
        Me.LaporanToolStripMenuItem.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.LaporanToolStripMenuItem.Image = Global.PrestasiPlus.My.Resources.Resources.Align_left
        Me.LaporanToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None
        Me.LaporanToolStripMenuItem.Name = "LaporanToolStripMenuItem"
        Me.LaporanToolStripMenuItem.Size = New System.Drawing.Size(249, 86)
        Me.LaporanToolStripMenuItem.Text = "Laporan"
        Me.LaporanToolStripMenuItem.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'LihatHasilToolStripMenuItem
        '
        Me.LihatHasilToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(97, Byte), Integer), CType(CType(181, Byte), Integer))
        Me.LihatHasilToolStripMenuItem.Name = "LihatHasilToolStripMenuItem"
        Me.LihatHasilToolStripMenuItem.Size = New System.Drawing.Size(179, 26)
        Me.LihatHasilToolStripMenuItem.Text = "Lihat Hasil"
        '
        'ToolsToolStripMenuItem
        '
        Me.ToolsToolStripMenuItem.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.ToolsToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BackupToolStripMenuItem, Me.AboutToolStripMenuItem})
        Me.ToolsToolStripMenuItem.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.ToolsToolStripMenuItem.Image = Global.PrestasiPlus.My.Resources.Resources.Tool
        Me.ToolsToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None
        Me.ToolsToolStripMenuItem.Name = "ToolsToolStripMenuItem"
        Me.ToolsToolStripMenuItem.Size = New System.Drawing.Size(249, 86)
        Me.ToolsToolStripMenuItem.Text = "Tools"
        Me.ToolsToolStripMenuItem.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'BackupToolStripMenuItem
        '
        Me.BackupToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(97, Byte), Integer), CType(CType(181, Byte), Integer))
        Me.BackupToolStripMenuItem.Name = "BackupToolStripMenuItem"
        Me.BackupToolStripMenuItem.Size = New System.Drawing.Size(161, 26)
        Me.BackupToolStripMenuItem.Text = "Backup"
        '
        'AboutToolStripMenuItem
        '
        Me.AboutToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(97, Byte), Integer), CType(CType(181, Byte), Integer))
        Me.AboutToolStripMenuItem.Name = "AboutToolStripMenuItem"
        Me.AboutToolStripMenuItem.Size = New System.Drawing.Size(161, 26)
        Me.AboutToolStripMenuItem.Text = "About"
        '
        'LogoutToolStripMenuItem
        '
        Me.LogoutToolStripMenuItem.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.LogoutToolStripMenuItem.Image = Global.PrestasiPlus.My.Resources.Resources.Log_out
        Me.LogoutToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None
        Me.LogoutToolStripMenuItem.Name = "LogoutToolStripMenuItem"
        Me.LogoutToolStripMenuItem.Padding = New System.Windows.Forms.Padding(0)
        Me.LogoutToolStripMenuItem.Size = New System.Drawing.Size(249, 86)
        Me.LogoutToolStripMenuItem.Text = "Exit"
        Me.LogoutToolStripMenuItem.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.BackColor = System.Drawing.Color.Transparent
        Me.Label6.Font = New System.Drawing.Font("Century Gothic", 22.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.Label6.Location = New System.Drawing.Point(510, 56)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(311, 44)
        Me.Label6.TabIndex = 25
        Me.Label6.Text = "Input Data Siswa"
        '
        'FormMasterSiswa
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(120.0!, 120.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(105, Byte), Integer), CType(CType(185, Byte), Integer), CType(CType(235, Byte), Integer))
        Me.BackgroundImage = Global.PrestasiPlus.My.Resources.Resources.formmastersiswa__1_
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(1920, 1055)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.MasterSiswaToolStripMenuItem)
        Me.Controls.Add(Me.btnImportExcel)
        Me.Controls.Add(Me.txtSearch)
        Me.Controls.Add(Me.btnBatal)
        Me.Controls.Add(Me.btnHapus)
        Me.Controls.Add(Me.btnEdit)
        Me.Controls.Add(Me.btnTambah)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.txtTahun)
        Me.Controls.Add(Me.txtJurusan)
        Me.Controls.Add(Me.txtKelas)
        Me.Controls.Add(Me.txtNISN)
        Me.Controls.Add(Me.txtNama)
        Me.Controls.Add(Me.dgvSiswa)
        Me.Font = New System.Drawing.Font("Sans Serif Collection", 7.799999!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "FormMasterSiswa"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "FormMasterSiswa"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.dgvSiswa, System.ComponentModel.ISupportInitialize).EndInit()
        Me.MasterSiswaToolStripMenuItem.ResumeLayout(False)
        Me.MasterSiswaToolStripMenuItem.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents dgvSiswa As DataGridView
    Friend WithEvents txtNama As TextBox
    Friend WithEvents txtNISN As TextBox
    Friend WithEvents txtKelas As TextBox
    Friend WithEvents txtJurusan As TextBox
    Friend WithEvents txtTahun As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents btnTambah As Button
    Friend WithEvents btnEdit As Button
    Friend WithEvents btnHapus As Button
    Friend WithEvents btnBatal As Button
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents btnImportExcel As Button
    Friend WithEvents MasterSiswaToolStripMenuItem As MenuStrip
    Friend WithEvents MasterDataToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents SiswaToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents TransaksiToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents InputPenilaianToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ProsesToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents HitungTOPSISToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents LaporanToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents LihatHasilToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ToolsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents BackupToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents AboutToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents LogoutToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents Label6 As Label
End Class
