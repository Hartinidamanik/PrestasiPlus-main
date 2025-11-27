<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormHasil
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
        Dim LineAnnotation2 As System.Windows.Forms.DataVisualization.Charting.LineAnnotation = New System.Windows.Forms.DataVisualization.Charting.LineAnnotation()
        Dim ChartArea2 As System.Windows.Forms.DataVisualization.Charting.ChartArea = New System.Windows.Forms.DataVisualization.Charting.ChartArea()
        Dim Legend2 As System.Windows.Forms.DataVisualization.Charting.Legend = New System.Windows.Forms.DataVisualization.Charting.Legend()
        Dim Series2 As System.Windows.Forms.DataVisualization.Charting.Series = New System.Windows.Forms.DataVisualization.Charting.Series()
        Me.dgvHasil = New System.Windows.Forms.DataGridView()
        Me.btnExportExcel = New System.Windows.Forms.Button()
        Me.btnPrint = New System.Windows.Forms.Button()
        Me.chartTop10 = New System.Windows.Forms.DataVisualization.Charting.Chart()
        Me.lblTanggalHitung = New System.Windows.Forms.Label()
        Me.btnShowChart = New System.Windows.Forms.Button()
        Me.btnRefresh = New System.Windows.Forms.Button()
        Me.lblPeriode = New System.Windows.Forms.Label()
        Me.lblTotalSiswa = New System.Windows.Forms.Label()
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
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.cmbPeriode = New System.Windows.Forms.ComboBox()
        CType(Me.dgvHasil, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.chartTop10, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.MasterSiswaToolStripMenuItem.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'dgvHasil
        '
        Me.dgvHasil.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.dgvHasil.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvHasil.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells
        Me.dgvHasil.BackgroundColor = System.Drawing.SystemColors.Control
        Me.dgvHasil.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvHasil.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None
        Me.dgvHasil.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        Me.dgvHasil.ColumnHeadersHeight = 29
        Me.dgvHasil.GridColor = System.Drawing.SystemColors.Control
        Me.dgvHasil.Location = New System.Drawing.Point(1241, 328)
        Me.dgvHasil.MaximumSize = New System.Drawing.Size(850, 1000)
        Me.dgvHasil.Name = "dgvHasil"
        Me.dgvHasil.RowHeadersWidth = 51
        Me.dgvHasil.RowTemplate.Height = 24
        Me.dgvHasil.Size = New System.Drawing.Size(589, 545)
        Me.dgvHasil.TabIndex = 10
        '
        'btnExportExcel
        '
        Me.btnExportExcel.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.btnExportExcel.BackColor = System.Drawing.Color.Transparent
        Me.btnExportExcel.FlatAppearance.BorderSize = 0
        Me.btnExportExcel.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnExportExcel.Font = New System.Drawing.Font("Century Gothic", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnExportExcel.Location = New System.Drawing.Point(705, 122)
        Me.btnExportExcel.Name = "btnExportExcel"
        Me.btnExportExcel.Size = New System.Drawing.Size(171, 42)
        Me.btnExportExcel.TabIndex = 2
        Me.btnExportExcel.Text = "    Export Excel"
        Me.btnExportExcel.UseVisualStyleBackColor = False
        '
        'btnPrint
        '
        Me.btnPrint.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.btnPrint.BackColor = System.Drawing.Color.Transparent
        Me.btnPrint.FlatAppearance.BorderSize = 0
        Me.btnPrint.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnPrint.Font = New System.Drawing.Font("Century Gothic", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnPrint.Location = New System.Drawing.Point(918, 125)
        Me.btnPrint.Name = "btnPrint"
        Me.btnPrint.Size = New System.Drawing.Size(162, 38)
        Me.btnPrint.TabIndex = 3
        Me.btnPrint.Text = "         Print"
        Me.btnPrint.UseVisualStyleBackColor = False
        '
        'chartTop10
        '
        Me.chartTop10.Anchor = System.Windows.Forms.AnchorStyles.None
        LineAnnotation2.LineColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(97, Byte), Integer), CType(CType(181, Byte), Integer))
        LineAnnotation2.Name = "LineAnnotation1"
        Me.chartTop10.Annotations.Add(LineAnnotation2)
        Me.chartTop10.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center
        Me.chartTop10.BorderlineWidth = 0
        Me.chartTop10.BorderSkin.BackColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(97, Byte), Integer), CType(CType(181, Byte), Integer))
        Me.chartTop10.BorderSkin.BackImageAlignment = System.Windows.Forms.DataVisualization.Charting.ChartImageAlignmentStyle.Center
        Me.chartTop10.BorderSkin.BackImageWrapMode = System.Windows.Forms.DataVisualization.Charting.ChartImageWrapMode.Unscaled
        Me.chartTop10.BorderSkin.BorderColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(97, Byte), Integer), CType(CType(181, Byte), Integer))
        Me.chartTop10.BorderSkin.BorderWidth = 0
        ChartArea2.BorderWidth = 0
        ChartArea2.Name = "ChartArea1"
        ChartArea2.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(97, Byte), Integer), CType(CType(181, Byte), Integer))
        Me.chartTop10.ChartAreas.Add(ChartArea2)
        Me.chartTop10.IsSoftShadows = False
        Legend2.BackImageWrapMode = System.Windows.Forms.DataVisualization.Charting.ChartImageWrapMode.Unscaled
        Legend2.BorderWidth = 0
        Legend2.Font = New System.Drawing.Font("Century Gothic", 8.0!)
        Legend2.IsTextAutoFit = False
        Legend2.Name = "Legend1"
        Legend2.ShadowColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(97, Byte), Integer), CType(CType(181, Byte), Integer))
        Legend2.TitleFont = New System.Drawing.Font("Century Gothic", 6.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chartTop10.Legends.Add(Legend2)
        Me.chartTop10.Location = New System.Drawing.Point(16, 12)
        Me.chartTop10.Margin = New System.Windows.Forms.Padding(0)
        Me.chartTop10.Name = "chartTop10"
        Me.chartTop10.PaletteCustomColors = New System.Drawing.Color() {System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(97, Byte), Integer), CType(CType(181, Byte), Integer))}
        Series2.BackGradientStyle = System.Windows.Forms.DataVisualization.Charting.GradientStyle.LeftRight
        Series2.BackImageWrapMode = System.Windows.Forms.DataVisualization.Charting.ChartImageWrapMode.Scaled
        Series2.BorderWidth = 0
        Series2.ChartArea = "ChartArea1"
        Series2.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Bar
        Series2.Font = New System.Drawing.Font("Century Gothic", 6.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Series2.Legend = "Legend1"
        Series2.Name = "Series1"
        Me.chartTop10.Series.Add(Series2)
        Me.chartTop10.Size = New System.Drawing.Size(589, 503)
        Me.chartTop10.TabIndex = 0
        Me.chartTop10.Text = "Chart1"
        '
        'lblTanggalHitung
        '
        Me.lblTanggalHitung.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.lblTanggalHitung.AutoSize = True
        Me.lblTanggalHitung.BackColor = System.Drawing.Color.Transparent
        Me.lblTanggalHitung.Font = New System.Drawing.Font("Century Gothic", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTanggalHitung.Location = New System.Drawing.Point(1632, 995)
        Me.lblTanggalHitung.Name = "lblTanggalHitung"
        Me.lblTanggalHitung.Size = New System.Drawing.Size(67, 21)
        Me.lblTanggalHitung.TabIndex = 5
        Me.lblTanggalHitung.Text = "Label1"
        '
        'btnShowChart
        '
        Me.btnShowChart.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.btnShowChart.BackColor = System.Drawing.Color.Transparent
        Me.btnShowChart.FlatAppearance.BorderSize = 0
        Me.btnShowChart.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnShowChart.Font = New System.Drawing.Font("Century Gothic", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnShowChart.Location = New System.Drawing.Point(502, 230)
        Me.btnShowChart.Name = "btnShowChart"
        Me.btnShowChart.Size = New System.Drawing.Size(251, 42)
        Me.btnShowChart.TabIndex = 6
        Me.btnShowChart.Text = "Show Chart"
        Me.btnShowChart.UseVisualStyleBackColor = False
        '
        'btnRefresh
        '
        Me.btnRefresh.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.btnRefresh.BackColor = System.Drawing.Color.Transparent
        Me.btnRefresh.FlatAppearance.BorderSize = 0
        Me.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnRefresh.Font = New System.Drawing.Font("Century Gothic", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRefresh.Location = New System.Drawing.Point(1692, 126)
        Me.btnRefresh.Name = "btnRefresh"
        Me.btnRefresh.Size = New System.Drawing.Size(164, 41)
        Me.btnRefresh.TabIndex = 7
        Me.btnRefresh.Text = "Refresh"
        Me.btnRefresh.UseVisualStyleBackColor = False
        '
        'lblPeriode
        '
        Me.lblPeriode.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.lblPeriode.AutoSize = True
        Me.lblPeriode.BackColor = System.Drawing.Color.Transparent
        Me.lblPeriode.Font = New System.Drawing.Font("Century Gothic", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPeriode.Location = New System.Drawing.Point(1439, 995)
        Me.lblPeriode.Name = "lblPeriode"
        Me.lblPeriode.Size = New System.Drawing.Size(67, 21)
        Me.lblPeriode.TabIndex = 8
        Me.lblPeriode.Text = "Label1"
        '
        'lblTotalSiswa
        '
        Me.lblTotalSiswa.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.lblTotalSiswa.AutoSize = True
        Me.lblTotalSiswa.BackColor = System.Drawing.Color.Transparent
        Me.lblTotalSiswa.Font = New System.Drawing.Font("Century Gothic", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotalSiswa.Location = New System.Drawing.Point(1257, 995)
        Me.lblTotalSiswa.Name = "lblTotalSiswa"
        Me.lblTotalSiswa.Size = New System.Drawing.Size(67, 21)
        Me.lblTotalSiswa.TabIndex = 9
        Me.lblTotalSiswa.Text = "Label1"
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
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Font = New System.Drawing.Font("Century Gothic", 22.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.Label1.Location = New System.Drawing.Point(510, 56)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(451, 44)
        Me.Label1.TabIndex = 24
        Me.Label1.Text = "Hasil Perhitungan TOPSIS"
        '
        'Panel1
        '
        Me.Panel1.AutoScroll = True
        Me.Panel1.BackColor = System.Drawing.Color.Transparent
        Me.Panel1.Controls.Add(Me.chartTop10)
        Me.Panel1.Location = New System.Drawing.Point(521, 329)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(618, 529)
        Me.Panel1.TabIndex = 25
        '
        'cmbPeriode
        '
        Me.cmbPeriode.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.cmbPeriode.BackColor = System.Drawing.Color.FromArgb(CType(CType(194, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cmbPeriode.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cmbPeriode.FormattingEnabled = True
        Me.cmbPeriode.Location = New System.Drawing.Point(492, 127)
        Me.cmbPeriode.Margin = New System.Windows.Forms.Padding(0)
        Me.cmbPeriode.Name = "cmbPeriode"
        Me.cmbPeriode.Size = New System.Drawing.Size(173, 29)
        Me.cmbPeriode.TabIndex = 26
        '
        'FormHasil
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(120.0!, 120.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(105, Byte), Integer), CType(CType(185, Byte), Integer), CType(CType(235, Byte), Integer))
        Me.BackgroundImage = Global.PrestasiPlus.My.Resources.Resources.Form_Hasil_Penilaian__2_
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(1920, 1055)
        Me.Controls.Add(Me.cmbPeriode)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.MasterSiswaToolStripMenuItem)
        Me.Controls.Add(Me.lblTotalSiswa)
        Me.Controls.Add(Me.lblPeriode)
        Me.Controls.Add(Me.btnRefresh)
        Me.Controls.Add(Me.btnShowChart)
        Me.Controls.Add(Me.lblTanggalHitung)
        Me.Controls.Add(Me.btnPrint)
        Me.Controls.Add(Me.btnExportExcel)
        Me.Controls.Add(Me.dgvHasil)
        Me.Controls.Add(Me.Panel1)
        Me.Font = New System.Drawing.Font("Century Gothic", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ForeColor = System.Drawing.Color.Black
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "FormHasil"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "FormHasil"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.dgvHasil, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.chartTop10, System.ComponentModel.ISupportInitialize).EndInit()
        Me.MasterSiswaToolStripMenuItem.ResumeLayout(False)
        Me.MasterSiswaToolStripMenuItem.PerformLayout()
        Me.Panel1.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents dgvHasil As DataGridView
    Friend WithEvents btnExportExcel As Button
    Friend WithEvents btnPrint As Button
    Friend WithEvents chartTop10 As DataVisualization.Charting.Chart
    Friend WithEvents lblTanggalHitung As Label
    Friend WithEvents btnShowChart As Button
    Friend WithEvents btnRefresh As Button
    Friend WithEvents lblPeriode As Label
    Friend WithEvents lblTotalSiswa As Label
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
    Friend WithEvents Label1 As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents cmbPeriode As ComboBox
End Class
