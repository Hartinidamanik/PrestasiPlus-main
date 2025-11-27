<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormHitung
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
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.dgvKriteria = New System.Windows.Forms.DataGridView()
        Me.btnHitung = New System.Windows.Forms.Button()
        Me.lblStatus = New System.Windows.Forms.Label()
        Me.progressBar = New System.Windows.Forms.ProgressBar()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.dgvDetailTOPSIS = New System.Windows.Forms.DataGridView()
        Me.lblTotalData = New System.Windows.Forms.Label()
        Me.btnLihatDetail = New System.Windows.Forms.Button()
        Me.btnExportDetail = New System.Windows.Forms.Button()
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
        Me.MasterSiswaToolStripMenuItem = New System.Windows.Forms.MenuStrip()
        Me.Label1 = New System.Windows.Forms.Label()
        CType(Me.dgvKriteria, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        CType(Me.dgvDetailTOPSIS, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.MasterSiswaToolStripMenuItem.SuspendLayout()
        Me.SuspendLayout()
        '
        'dgvKriteria
        '
        Me.dgvKriteria.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvKriteria.BackgroundColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(97, Byte), Integer), CType(CType(181, Byte), Integer))
        Me.dgvKriteria.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvKriteria.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None
        Me.dgvKriteria.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken
        Me.dgvKriteria.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Century Gothic", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvKriteria.DefaultCellStyle = DataGridViewCellStyle3
        Me.dgvKriteria.GridColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(97, Byte), Integer), CType(CType(181, Byte), Integer))
        Me.dgvKriteria.Location = New System.Drawing.Point(516, 328)
        Me.dgvKriteria.Name = "dgvKriteria"
        Me.dgvKriteria.ReadOnly = True
        Me.dgvKriteria.RowHeadersWidth = 51
        Me.dgvKriteria.RowTemplate.Height = 24
        Me.dgvKriteria.Size = New System.Drawing.Size(619, 534)
        Me.dgvKriteria.TabIndex = 0
        '
        'btnHitung
        '
        Me.btnHitung.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.btnHitung.BackColor = System.Drawing.Color.Transparent
        Me.btnHitung.FlatAppearance.BorderSize = 0
        Me.btnHitung.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnHitung.Font = New System.Drawing.Font("Century Gothic", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnHitung.Location = New System.Drawing.Point(494, 978)
        Me.btnHitung.Name = "btnHitung"
        Me.btnHitung.Size = New System.Drawing.Size(100, 33)
        Me.btnHitung.TabIndex = 1
        Me.btnHitung.Text = "Hitung"
        Me.btnHitung.UseVisualStyleBackColor = False
        '
        'lblStatus
        '
        Me.lblStatus.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.lblStatus.AutoSize = True
        Me.lblStatus.BackColor = System.Drawing.Color.Transparent
        Me.lblStatus.Font = New System.Drawing.Font("Century Gothic", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblStatus.Location = New System.Drawing.Point(608, 129)
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Size = New System.Drawing.Size(68, 22)
        Me.lblStatus.TabIndex = 2
        Me.lblStatus.Text = "Label1"
        '
        'progressBar
        '
        Me.progressBar.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.progressBar.Location = New System.Drawing.Point(677, 970)
        Me.progressBar.Name = "progressBar"
        Me.progressBar.Size = New System.Drawing.Size(188, 52)
        Me.progressBar.TabIndex = 3
        '
        'GroupBox1
        '
        Me.GroupBox1.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.GroupBox1.BackColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(97, Byte), Integer), CType(CType(181, Byte), Integer))
        Me.GroupBox1.Controls.Add(Me.dgvDetailTOPSIS)
        Me.GroupBox1.Location = New System.Drawing.Point(1232, 328)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(589, 545)
        Me.GroupBox1.TabIndex = 4
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Detail Perhitungan"
        '
        'dgvDetailTOPSIS
        '
        Me.dgvDetailTOPSIS.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.dgvDetailTOPSIS.BackgroundColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(97, Byte), Integer), CType(CType(181, Byte), Integer))
        Me.dgvDetailTOPSIS.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvDetailTOPSIS.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None
        Me.dgvDetailTOPSIS.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Century Gothic", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvDetailTOPSIS.DefaultCellStyle = DataGridViewCellStyle4
        Me.dgvDetailTOPSIS.GridColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(97, Byte), Integer), CType(CType(181, Byte), Integer))
        Me.dgvDetailTOPSIS.Location = New System.Drawing.Point(1, 25)
        Me.dgvDetailTOPSIS.Name = "dgvDetailTOPSIS"
        Me.dgvDetailTOPSIS.ReadOnly = True
        Me.dgvDetailTOPSIS.RowHeadersWidth = 51
        Me.dgvDetailTOPSIS.RowTemplate.Height = 24
        Me.dgvDetailTOPSIS.Size = New System.Drawing.Size(583, 514)
        Me.dgvDetailTOPSIS.TabIndex = 10
        '
        'lblTotalData
        '
        Me.lblTotalData.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.lblTotalData.AutoSize = True
        Me.lblTotalData.BackColor = System.Drawing.Color.Transparent
        Me.lblTotalData.Font = New System.Drawing.Font("Century Gothic", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotalData.Location = New System.Drawing.Point(737, 129)
        Me.lblTotalData.Name = "lblTotalData"
        Me.lblTotalData.Size = New System.Drawing.Size(68, 22)
        Me.lblTotalData.TabIndex = 5
        Me.lblTotalData.Text = "Label1"
        '
        'btnLihatDetail
        '
        Me.btnLihatDetail.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.btnLihatDetail.BackColor = System.Drawing.Color.Transparent
        Me.btnLihatDetail.FlatAppearance.BorderSize = 0
        Me.btnLihatDetail.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnLihatDetail.Font = New System.Drawing.Font("Mongolian Baiti", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnLihatDetail.Location = New System.Drawing.Point(1201, 984)
        Me.btnLihatDetail.Name = "btnLihatDetail"
        Me.btnLihatDetail.Size = New System.Drawing.Size(93, 30)
        Me.btnLihatDetail.TabIndex = 6
        Me.btnLihatDetail.Text = "Lihat Detail"
        Me.btnLihatDetail.UseVisualStyleBackColor = False
        '
        'btnExportDetail
        '
        Me.btnExportDetail.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.btnExportDetail.BackColor = System.Drawing.Color.Transparent
        Me.btnExportDetail.FlatAppearance.BorderSize = 0
        Me.btnExportDetail.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnExportDetail.Font = New System.Drawing.Font("Mongolian Baiti", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnExportDetail.Location = New System.Drawing.Point(1346, 983)
        Me.btnExportDetail.Name = "btnExportDetail"
        Me.btnExportDetail.Size = New System.Drawing.Size(100, 30)
        Me.btnExportDetail.TabIndex = 7
        Me.btnExportDetail.Text = "Export Detail"
        Me.btnExportDetail.UseVisualStyleBackColor = False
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
        Me.InputPenilaianToolStripMenuItem.Size = New System.Drawing.Size(224, 26)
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
        Me.HitungTOPSISToolStripMenuItem.Size = New System.Drawing.Size(224, 26)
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
        Me.MasterSiswaToolStripMenuItem.Size = New System.Drawing.Size(250, 1033)
        Me.MasterSiswaToolStripMenuItem.TabIndex = 22
        Me.MasterSiswaToolStripMenuItem.Text = "MenuStrip1"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Font = New System.Drawing.Font("Century Gothic", 22.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.Label1.Location = New System.Drawing.Point(510, 56)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(481, 44)
        Me.Label1.TabIndex = 23
        Me.Label1.Text = "Proses Perhitungan TOPSIS"
        '
        'FormHitung
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(120.0!, 120.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(105, Byte), Integer), CType(CType(185, Byte), Integer), CType(CType(235, Byte), Integer))
        Me.BackgroundImage = Global.PrestasiPlus.My.Resources.Resources.form_Hitung__4_
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(1902, 1033)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.MasterSiswaToolStripMenuItem)
        Me.Controls.Add(Me.btnExportDetail)
        Me.Controls.Add(Me.btnLihatDetail)
        Me.Controls.Add(Me.lblTotalData)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.progressBar)
        Me.Controls.Add(Me.lblStatus)
        Me.Controls.Add(Me.btnHitung)
        Me.Controls.Add(Me.dgvKriteria)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "FormHitung"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "FormHitung"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.dgvKriteria, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        CType(Me.dgvDetailTOPSIS, System.ComponentModel.ISupportInitialize).EndInit()
        Me.MasterSiswaToolStripMenuItem.ResumeLayout(False)
        Me.MasterSiswaToolStripMenuItem.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents dgvKriteria As DataGridView
    Friend WithEvents btnHitung As Button
    Friend WithEvents lblStatus As Label
    Friend WithEvents progressBar As ProgressBar
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents dgvDetailTOPSIS As DataGridView
    Friend WithEvents lblTotalData As Label
    Friend WithEvents btnLihatDetail As Button
    Friend WithEvents btnExportDetail As Button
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
    Friend WithEvents MasterSiswaToolStripMenuItem As MenuStrip
    Friend WithEvents Label1 As Label
End Class
