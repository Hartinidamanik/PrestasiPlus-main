<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormPenilaian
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
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.btnSimpan = New System.Windows.Forms.Button()
        Me.btnBatal = New System.Windows.Forms.Button()
        Me.dgvPenilaian = New System.Windows.Forms.DataGridView()
        Me.txtSearch = New System.Windows.Forms.TextBox()
        Me.lblSiswaInfo = New System.Windows.Forms.Label()
        Me.btnHapus = New System.Windows.Forms.Button()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.dtpTanggal = New System.Windows.Forms.DateTimePicker()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.lblTotal = New System.Windows.Forms.Label()
        Me.nudDisiplin = New System.Windows.Forms.NumericUpDown()
        Me.nudKeaktifan = New System.Windows.Forms.NumericUpDown()
        Me.nudAkademik = New System.Windows.Forms.NumericUpDown()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.cmbSiswa = New System.Windows.Forms.ComboBox()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Panel3 = New System.Windows.Forms.Panel()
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
        CType(Me.dgvPenilaian, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.nudDisiplin, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.nudKeaktifan, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.nudAkademik, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        Me.Panel3.SuspendLayout()
        Me.MasterSiswaToolStripMenuItem.SuspendLayout()
        Me.SuspendLayout()
        '
        'btnSimpan
        '
        Me.btnSimpan.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.btnSimpan.BackColor = System.Drawing.Color.Transparent
        Me.btnSimpan.FlatAppearance.BorderSize = 0
        Me.btnSimpan.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSimpan.Font = New System.Drawing.Font("Century Gothic", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSimpan.Location = New System.Drawing.Point(507, 426)
        Me.btnSimpan.Name = "btnSimpan"
        Me.btnSimpan.Size = New System.Drawing.Size(99, 39)
        Me.btnSimpan.TabIndex = 4
        Me.btnSimpan.Text = "Simpan"
        Me.btnSimpan.UseVisualStyleBackColor = False
        '
        'btnBatal
        '
        Me.btnBatal.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.btnBatal.BackColor = System.Drawing.Color.Transparent
        Me.btnBatal.FlatAppearance.BorderSize = 0
        Me.btnBatal.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBatal.Font = New System.Drawing.Font("Century Gothic", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnBatal.Location = New System.Drawing.Point(842, 427)
        Me.btnBatal.Name = "btnBatal"
        Me.btnBatal.Size = New System.Drawing.Size(93, 38)
        Me.btnBatal.TabIndex = 5
        Me.btnBatal.Text = "Batal"
        Me.btnBatal.UseVisualStyleBackColor = False
        '
        'dgvPenilaian
        '
        Me.dgvPenilaian.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.dgvPenilaian.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvPenilaian.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight
        Me.dgvPenilaian.BorderStyle = System.Windows.Forms.BorderStyle.None
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Century Gothic", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvPenilaian.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.dgvPenilaian.ColumnHeadersHeight = 29
        Me.dgvPenilaian.GridColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(97, Byte), Integer), CType(CType(181, Byte), Integer))
        Me.dgvPenilaian.Location = New System.Drawing.Point(1040, 518)
        Me.dgvPenilaian.Name = "dgvPenilaian"
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Century Gothic", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvPenilaian.RowHeadersDefaultCellStyle = DataGridViewCellStyle2
        Me.dgvPenilaian.RowHeadersWidth = 51
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Century Gothic", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(97, Byte), Integer), CType(CType(181, Byte), Integer))
        Me.dgvPenilaian.RowsDefaultCellStyle = DataGridViewCellStyle3
        Me.dgvPenilaian.RowTemplate.Height = 24
        Me.dgvPenilaian.Size = New System.Drawing.Size(786, 472)
        Me.dgvPenilaian.TabIndex = 10
        '
        'txtSearch
        '
        Me.txtSearch.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.txtSearch.BackColor = System.Drawing.Color.FromArgb(CType(CType(217, Byte), Integer), CType(CType(217, Byte), Integer), CType(CType(217, Byte), Integer))
        Me.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtSearch.Font = New System.Drawing.Font("Century Gothic", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearch.Location = New System.Drawing.Point(1571, 433)
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.Size = New System.Drawing.Size(279, 23)
        Me.txtSearch.TabIndex = 11
        '
        'lblSiswaInfo
        '
        Me.lblSiswaInfo.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.lblSiswaInfo.AutoSize = True
        Me.lblSiswaInfo.BackColor = System.Drawing.Color.Transparent
        Me.lblSiswaInfo.Font = New System.Drawing.Font("Century Gothic", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSiswaInfo.Location = New System.Drawing.Point(54, 15)
        Me.lblSiswaInfo.Name = "lblSiswaInfo"
        Me.lblSiswaInfo.Size = New System.Drawing.Size(68, 22)
        Me.lblSiswaInfo.TabIndex = 14
        Me.lblSiswaInfo.Text = "Label5"
        '
        'btnHapus
        '
        Me.btnHapus.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.btnHapus.BackColor = System.Drawing.Color.Transparent
        Me.btnHapus.FlatAppearance.BorderSize = 0
        Me.btnHapus.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnHapus.Font = New System.Drawing.Font("Century Gothic", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnHapus.Location = New System.Drawing.Point(670, 430)
        Me.btnHapus.Name = "btnHapus"
        Me.btnHapus.Size = New System.Drawing.Size(106, 32)
        Me.btnHapus.TabIndex = 15
        Me.btnHapus.Text = "    Hapus"
        Me.btnHapus.UseVisualStyleBackColor = False
        '
        'Panel2
        '
        Me.Panel2.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Panel2.Location = New System.Drawing.Point(1040, 518)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(786, 472)
        Me.Panel2.TabIndex = 18
        '
        'Label4
        '
        Me.Label4.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label4.BackColor = System.Drawing.Color.White
        Me.Label4.Font = New System.Drawing.Font("Century Gothic", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(15, 153)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(99, 21)
        Me.Label4.TabIndex = 9
        Me.Label4.Text = "Nilai Kedisiplinan:"
        '
        'Label3
        '
        Me.Label3.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label3.AutoSize = True
        Me.Label3.BackColor = System.Drawing.Color.White
        Me.Label3.Font = New System.Drawing.Font("Century Gothic", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(15, 125)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(137, 21)
        Me.Label3.TabIndex = 8
        Me.Label3.Text = "Nilai Keaktifan:"
        '
        'Label2
        '
        Me.Label2.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.Color.White
        Me.Label2.Font = New System.Drawing.Font("Century Gothic", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(15, 97)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(143, 21)
        Me.Label2.TabIndex = 7
        Me.Label2.Text = "Nilai Akademik:"
        '
        'dtpTanggal
        '
        Me.dtpTanggal.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.dtpTanggal.Font = New System.Drawing.Font("Century Gothic", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpTanggal.Location = New System.Drawing.Point(201, 31)
        Me.dtpTanggal.Name = "dtpTanggal"
        Me.dtpTanggal.Size = New System.Drawing.Size(230, 30)
        Me.dtpTanggal.TabIndex = 12
        '
        'Label1
        '
        Me.Label1.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.White
        Me.Label1.Font = New System.Drawing.Font("Century Gothic", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(15, 66)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(69, 21)
        Me.Label1.TabIndex = 6
        Me.Label1.Text = "Nama:"
        '
        'lblTotal
        '
        Me.lblTotal.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.lblTotal.AutoSize = True
        Me.lblTotal.BackColor = System.Drawing.Color.White
        Me.lblTotal.Font = New System.Drawing.Font("Century Gothic", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotal.Location = New System.Drawing.Point(171, 202)
        Me.lblTotal.Name = "lblTotal"
        Me.lblTotal.Size = New System.Drawing.Size(67, 21)
        Me.lblTotal.TabIndex = 13
        Me.lblTotal.Text = "Label5"
        '
        'nudDisiplin
        '
        Me.nudDisiplin.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.nudDisiplin.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.nudDisiplin.DecimalPlaces = 9
        Me.nudDisiplin.Font = New System.Drawing.Font("Century Gothic", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.nudDisiplin.Increment = New Decimal(New Integer() {0, 0, 0, 0})
        Me.nudDisiplin.Location = New System.Drawing.Point(201, 153)
        Me.nudDisiplin.Name = "nudDisiplin"
        Me.nudDisiplin.Size = New System.Drawing.Size(230, 26)
        Me.nudDisiplin.TabIndex = 3
        '
        'nudKeaktifan
        '
        Me.nudKeaktifan.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.nudKeaktifan.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.nudKeaktifan.DecimalPlaces = 9
        Me.nudKeaktifan.Font = New System.Drawing.Font("Century Gothic", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.nudKeaktifan.Increment = New Decimal(New Integer() {0, 0, 0, 0})
        Me.nudKeaktifan.Location = New System.Drawing.Point(201, 125)
        Me.nudKeaktifan.Name = "nudKeaktifan"
        Me.nudKeaktifan.Size = New System.Drawing.Size(230, 26)
        Me.nudKeaktifan.TabIndex = 2
        '
        'nudAkademik
        '
        Me.nudAkademik.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.nudAkademik.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.nudAkademik.DecimalPlaces = 9
        Me.nudAkademik.Font = New System.Drawing.Font("Century Gothic", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.nudAkademik.Increment = New Decimal(New Integer() {0, 0, 0, 0})
        Me.nudAkademik.Location = New System.Drawing.Point(201, 97)
        Me.nudAkademik.Name = "nudAkademik"
        Me.nudAkademik.Size = New System.Drawing.Size(230, 26)
        Me.nudAkademik.TabIndex = 1
        '
        'Label5
        '
        Me.Label5.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label5.AutoSize = True
        Me.Label5.BackColor = System.Drawing.Color.White
        Me.Label5.Font = New System.Drawing.Font("Century Gothic", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(15, 31)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(85, 21)
        Me.Label5.TabIndex = 16
        Me.Label5.Text = "Tanggal:"
        '
        'cmbSiswa
        '
        Me.cmbSiswa.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.cmbSiswa.Font = New System.Drawing.Font("Century Gothic", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbSiswa.FormattingEnabled = True
        Me.cmbSiswa.Location = New System.Drawing.Point(201, 66)
        Me.cmbSiswa.Name = "cmbSiswa"
        Me.cmbSiswa.Size = New System.Drawing.Size(230, 29)
        Me.cmbSiswa.TabIndex = 0
        '
        'Panel1
        '
        Me.Panel1.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Panel1.BackColor = System.Drawing.Color.Transparent
        Me.Panel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Panel1.Controls.Add(Me.cmbSiswa)
        Me.Panel1.Controls.Add(Me.Label5)
        Me.Panel1.Controls.Add(Me.nudAkademik)
        Me.Panel1.Controls.Add(Me.nudKeaktifan)
        Me.Panel1.Controls.Add(Me.nudDisiplin)
        Me.Panel1.Controls.Add(Me.lblTotal)
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Controls.Add(Me.dtpTanggal)
        Me.Panel1.Controls.Add(Me.Label2)
        Me.Panel1.Controls.Add(Me.Label3)
        Me.Panel1.Controls.Add(Me.Label4)
        Me.Panel1.Location = New System.Drawing.Point(495, 156)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(499, 250)
        Me.Panel1.TabIndex = 17
        '
        'Panel3
        '
        Me.Panel3.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Panel3.BackColor = System.Drawing.Color.Transparent
        Me.Panel3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Panel3.Controls.Add(Me.lblSiswaInfo)
        Me.Panel3.Location = New System.Drawing.Point(937, 207)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(1088, 55)
        Me.Panel3.TabIndex = 18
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
        Me.MasterSiswaToolStripMenuItem.Size = New System.Drawing.Size(250, 1080)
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
        Me.SiswaToolStripMenuItem.Size = New System.Drawing.Size(224, 26)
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
        Me.Label6.Size = New System.Drawing.Size(304, 44)
        Me.Label6.TabIndex = 24
        Me.Label6.Text = "Input Nilai Siswa"
        '
        'FormPenilaian
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(120.0!, 120.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(105, Byte), Integer), CType(CType(185, Byte), Integer), CType(CType(235, Byte), Integer))
        Me.BackgroundImage = Global.PrestasiPlus.My.Resources.Resources.formpenilaian_2
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(1920, 1080)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.MasterSiswaToolStripMenuItem)
        Me.Controls.Add(Me.Panel3)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.btnHapus)
        Me.Controls.Add(Me.txtSearch)
        Me.Controls.Add(Me.dgvPenilaian)
        Me.Controls.Add(Me.btnBatal)
        Me.Controls.Add(Me.btnSimpan)
        Me.Controls.Add(Me.Panel2)
        Me.DoubleBuffered = True
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.HelpButton = True
        Me.MaximizeBox = False
        Me.Name = "FormPenilaian"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "FormPenilaian"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.dgvPenilaian, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.nudDisiplin, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.nudKeaktifan, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.nudAkademik, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.Panel3.ResumeLayout(False)
        Me.Panel3.PerformLayout()
        Me.MasterSiswaToolStripMenuItem.ResumeLayout(False)
        Me.MasterSiswaToolStripMenuItem.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents btnSimpan As Button
    Friend WithEvents btnBatal As Button
    Friend WithEvents dgvPenilaian As DataGridView
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents lblSiswaInfo As Label
    Friend WithEvents btnHapus As Button
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents dtpTanggal As DateTimePicker
    Friend WithEvents Label1 As Label
    Friend WithEvents lblTotal As Label
    Friend WithEvents nudDisiplin As NumericUpDown
    Friend WithEvents nudKeaktifan As NumericUpDown
    Friend WithEvents nudAkademik As NumericUpDown
    Friend WithEvents Label5 As Label
    Friend WithEvents cmbSiswa As ComboBox
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Panel3 As Panel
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
