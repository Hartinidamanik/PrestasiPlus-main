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
        Me.dgvKriteria = New System.Windows.Forms.DataGridView()
        Me.btnHitung = New System.Windows.Forms.Button()
        Me.lblStatus = New System.Windows.Forms.Label()
        Me.progressBar = New System.Windows.Forms.ProgressBar()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.dgvDetailTOPSIS = New System.Windows.Forms.DataGridView()
        Me.lblTotalData = New System.Windows.Forms.Label()
        Me.btnLihatDetail = New System.Windows.Forms.Button()
        Me.btnExportDetail = New System.Windows.Forms.Button()
        CType(Me.dgvKriteria, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        CType(Me.dgvDetailTOPSIS, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'dgvKriteria
        '
        Me.dgvKriteria.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvKriteria.Location = New System.Drawing.Point(12, 12)
        Me.dgvKriteria.Name = "dgvKriteria"
        Me.dgvKriteria.ReadOnly = True
        Me.dgvKriteria.RowHeadersWidth = 51
        Me.dgvKriteria.RowTemplate.Height = 24
        Me.dgvKriteria.Size = New System.Drawing.Size(776, 150)
        Me.dgvKriteria.TabIndex = 0
        '
        'btnHitung
        '
        Me.btnHitung.Location = New System.Drawing.Point(12, 168)
        Me.btnHitung.Name = "btnHitung"
        Me.btnHitung.Size = New System.Drawing.Size(75, 23)
        Me.btnHitung.TabIndex = 1
        Me.btnHitung.Text = "Hitung"
        Me.btnHitung.UseVisualStyleBackColor = True
        '
        'lblStatus
        '
        Me.lblStatus.AutoSize = True
        Me.lblStatus.Location = New System.Drawing.Point(204, 175)
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Size = New System.Drawing.Size(48, 16)
        Me.lblStatus.TabIndex = 2
        Me.lblStatus.Text = "Label1"
        '
        'progressBar
        '
        Me.progressBar.Location = New System.Drawing.Point(93, 168)
        Me.progressBar.Name = "progressBar"
        Me.progressBar.Size = New System.Drawing.Size(100, 23)
        Me.progressBar.TabIndex = 3
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.dgvDetailTOPSIS)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 233)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(776, 176)
        Me.GroupBox1.TabIndex = 4
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Detail Perhitungan"
        '
        'dgvDetailTOPSIS
        '
        Me.dgvDetailTOPSIS.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvDetailTOPSIS.Location = New System.Drawing.Point(6, 19)
        Me.dgvDetailTOPSIS.Name = "dgvDetailTOPSIS"
        Me.dgvDetailTOPSIS.ReadOnly = True
        Me.dgvDetailTOPSIS.RowHeadersWidth = 51
        Me.dgvDetailTOPSIS.RowTemplate.Height = 24
        Me.dgvDetailTOPSIS.Size = New System.Drawing.Size(764, 151)
        Me.dgvDetailTOPSIS.TabIndex = 5
        '
        'lblTotalData
        '
        Me.lblTotalData.AutoSize = True
        Me.lblTotalData.Location = New System.Drawing.Point(204, 213)
        Me.lblTotalData.Name = "lblTotalData"
        Me.lblTotalData.Size = New System.Drawing.Size(48, 16)
        Me.lblTotalData.TabIndex = 5
        Me.lblTotalData.Text = "Label1"
        '
        'btnLihatDetail
        '
        Me.btnLihatDetail.Location = New System.Drawing.Point(118, 415)
        Me.btnLihatDetail.Name = "btnLihatDetail"
        Me.btnLihatDetail.Size = New System.Drawing.Size(93, 23)
        Me.btnLihatDetail.TabIndex = 6
        Me.btnLihatDetail.Text = "Lihat Detail"
        Me.btnLihatDetail.UseVisualStyleBackColor = True
        '
        'btnExportDetail
        '
        Me.btnExportDetail.Location = New System.Drawing.Point(12, 415)
        Me.btnExportDetail.Name = "btnExportDetail"
        Me.btnExportDetail.Size = New System.Drawing.Size(100, 23)
        Me.btnExportDetail.TabIndex = 7
        Me.btnExportDetail.Text = "Export Detail"
        Me.btnExportDetail.UseVisualStyleBackColor = True
        '
        'FormHitung
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.btnExportDetail)
        Me.Controls.Add(Me.btnLihatDetail)
        Me.Controls.Add(Me.lblTotalData)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.progressBar)
        Me.Controls.Add(Me.lblStatus)
        Me.Controls.Add(Me.btnHitung)
        Me.Controls.Add(Me.dgvKriteria)
        Me.Name = "FormHitung"
        Me.Text = "FormHitung"
        CType(Me.dgvKriteria, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        CType(Me.dgvDetailTOPSIS, System.ComponentModel.ISupportInitialize).EndInit()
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
End Class
