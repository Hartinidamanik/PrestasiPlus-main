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
        Dim ChartArea1 As System.Windows.Forms.DataVisualization.Charting.ChartArea = New System.Windows.Forms.DataVisualization.Charting.ChartArea()
        Dim Legend1 As System.Windows.Forms.DataVisualization.Charting.Legend = New System.Windows.Forms.DataVisualization.Charting.Legend()
        Dim Series1 As System.Windows.Forms.DataVisualization.Charting.Series = New System.Windows.Forms.DataVisualization.Charting.Series()
        Me.cmbPeriode = New System.Windows.Forms.ComboBox()
        Me.dgvHasil = New System.Windows.Forms.DataGridView()
        Me.btnExportExcel = New System.Windows.Forms.Button()
        Me.btnPrint = New System.Windows.Forms.Button()
        Me.chartTop10 = New System.Windows.Forms.DataVisualization.Charting.Chart()
        Me.lblTanggalHitung = New System.Windows.Forms.Label()
        Me.btnShowChart = New System.Windows.Forms.Button()
        Me.btnRefresh = New System.Windows.Forms.Button()
        Me.lblPeriode = New System.Windows.Forms.Label()
        Me.lblTotalSiswa = New System.Windows.Forms.Label()
        CType(Me.dgvHasil, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.chartTop10, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'cmbPeriode
        '
        Me.cmbPeriode.FormattingEnabled = True
        Me.cmbPeriode.Location = New System.Drawing.Point(253, 28)
        Me.cmbPeriode.Name = "cmbPeriode"
        Me.cmbPeriode.Size = New System.Drawing.Size(222, 24)
        Me.cmbPeriode.TabIndex = 0
        '
        'dgvHasil
        '
        Me.dgvHasil.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvHasil.Location = New System.Drawing.Point(113, 58)
        Me.dgvHasil.Name = "dgvHasil"
        Me.dgvHasil.RowHeadersWidth = 51
        Me.dgvHasil.RowTemplate.Height = 24
        Me.dgvHasil.Size = New System.Drawing.Size(362, 150)
        Me.dgvHasil.TabIndex = 1
        '
        'btnExportExcel
        '
        Me.btnExportExcel.Location = New System.Drawing.Point(308, 214)
        Me.btnExportExcel.Name = "btnExportExcel"
        Me.btnExportExcel.Size = New System.Drawing.Size(97, 23)
        Me.btnExportExcel.TabIndex = 2
        Me.btnExportExcel.Text = "Export Excel"
        Me.btnExportExcel.UseVisualStyleBackColor = True
        '
        'btnPrint
        '
        Me.btnPrint.Location = New System.Drawing.Point(411, 214)
        Me.btnPrint.Name = "btnPrint"
        Me.btnPrint.Size = New System.Drawing.Size(64, 23)
        Me.btnPrint.TabIndex = 3
        Me.btnPrint.Text = "Print"
        Me.btnPrint.UseVisualStyleBackColor = True
        '
        'chartTop10
        '
        ChartArea1.Name = "ChartArea1"
        Me.chartTop10.ChartAreas.Add(ChartArea1)
        Legend1.Name = "Legend1"
        Me.chartTop10.Legends.Add(Legend1)
        Me.chartTop10.Location = New System.Drawing.Point(113, 248)
        Me.chartTop10.Name = "chartTop10"
        Series1.ChartArea = "ChartArea1"
        Series1.Legend = "Legend1"
        Series1.Name = "Series1"
        Me.chartTop10.Series.Add(Series1)
        Me.chartTop10.Size = New System.Drawing.Size(362, 171)
        Me.chartTop10.TabIndex = 4
        Me.chartTop10.Text = "Chart1"
        '
        'lblTanggalHitung
        '
        Me.lblTanggalHitung.AutoSize = True
        Me.lblTanggalHitung.Location = New System.Drawing.Point(427, 425)
        Me.lblTanggalHitung.Name = "lblTanggalHitung"
        Me.lblTanggalHitung.Size = New System.Drawing.Size(48, 16)
        Me.lblTanggalHitung.TabIndex = 5
        Me.lblTanggalHitung.Text = "Label1"
        '
        'btnShowChart
        '
        Me.btnShowChart.Location = New System.Drawing.Point(113, 214)
        Me.btnShowChart.Name = "btnShowChart"
        Me.btnShowChart.Size = New System.Drawing.Size(97, 23)
        Me.btnShowChart.TabIndex = 6
        Me.btnShowChart.Text = "Show Chart"
        Me.btnShowChart.UseVisualStyleBackColor = True
        '
        'btnRefresh
        '
        Me.btnRefresh.Location = New System.Drawing.Point(113, 425)
        Me.btnRefresh.Name = "btnRefresh"
        Me.btnRefresh.Size = New System.Drawing.Size(97, 23)
        Me.btnRefresh.TabIndex = 7
        Me.btnRefresh.Text = "Refresh"
        Me.btnRefresh.UseVisualStyleBackColor = True
        '
        'lblPeriode
        '
        Me.lblPeriode.AutoSize = True
        Me.lblPeriode.Location = New System.Drawing.Point(337, 425)
        Me.lblPeriode.Name = "lblPeriode"
        Me.lblPeriode.Size = New System.Drawing.Size(48, 16)
        Me.lblPeriode.TabIndex = 8
        Me.lblPeriode.Text = "Label1"
        '
        'lblTotalSiswa
        '
        Me.lblTotalSiswa.AutoSize = True
        Me.lblTotalSiswa.Location = New System.Drawing.Point(250, 425)
        Me.lblTotalSiswa.Name = "lblTotalSiswa"
        Me.lblTotalSiswa.Size = New System.Drawing.Size(48, 16)
        Me.lblTotalSiswa.TabIndex = 9
        Me.lblTotalSiswa.Text = "Label1"
        '
        'FormHasil
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.lblTotalSiswa)
        Me.Controls.Add(Me.lblPeriode)
        Me.Controls.Add(Me.btnRefresh)
        Me.Controls.Add(Me.btnShowChart)
        Me.Controls.Add(Me.lblTanggalHitung)
        Me.Controls.Add(Me.chartTop10)
        Me.Controls.Add(Me.btnPrint)
        Me.Controls.Add(Me.btnExportExcel)
        Me.Controls.Add(Me.dgvHasil)
        Me.Controls.Add(Me.cmbPeriode)
        Me.Name = "FormHasil"
        Me.Text = "FormHasil"
        CType(Me.dgvHasil, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.chartTop10, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents cmbPeriode As ComboBox
    Friend WithEvents dgvHasil As DataGridView
    Friend WithEvents btnExportExcel As Button
    Friend WithEvents btnPrint As Button
    Friend WithEvents chartTop10 As DataVisualization.Charting.Chart
    Friend WithEvents lblTanggalHitung As Label
    Friend WithEvents btnShowChart As Button
    Friend WithEvents btnRefresh As Button
    Friend WithEvents lblPeriode As Label
    Friend WithEvents lblTotalSiswa As Label
End Class
