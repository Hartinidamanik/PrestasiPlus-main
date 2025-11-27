' =============================================
' MODERN UI STYLE MODULE - COMPETITION READY
' Version: 2.0 Professional
' Compatible: VB.NET Framework 4.5+
' Author: Enhanced for International Competition
' =============================================

Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms
Imports System.Windows.Forms.DataVisualization.Charting

Public Module ModernStyleHelper

    ' ==================== COLOR PALETTE ====================
    Public Class ModernColors
        ' Primary Colors
        Public Shared ReadOnly Primary As Color = Color.FromArgb(52, 152, 219)      ' Blue
        Public Shared ReadOnly PrimaryDark As Color = Color.FromArgb(41, 128, 185)
        Public Shared ReadOnly PrimaryLight As Color = Color.FromArgb(93, 173, 226)

        ' Accent Colors
        Public Shared ReadOnly Success As Color = Color.FromArgb(46, 204, 113)      ' Green
        Public Shared ReadOnly Warning As Color = Color.FromArgb(241, 196, 15)      ' Yellow
        Public Shared ReadOnly Danger As Color = Color.FromArgb(231, 76, 60)        ' Red
        Public Shared ReadOnly Info As Color = Color.FromArgb(52, 152, 219)         ' Blue

        ' Neutral Colors
        Public Shared ReadOnly Background As Color = Color.FromArgb(236, 240, 241)
        Public Shared ReadOnly Surface As Color = Color.White
        Public Shared ReadOnly TextPrimary As Color = Color.FromArgb(44, 62, 80)
        Public Shared ReadOnly TextSecondary As Color = Color.FromArgb(127, 140, 141)
        Public Shared ReadOnly Border As Color = Color.FromArgb(189, 195, 199)
        Public Shared ReadOnly Hover As Color = Color.FromArgb(245, 247, 250)
    End Class

    ' ==================== MAIN STYLING METHOD ====================
    ''' <summary>
    ''' Apply modern styling to entire form and all controls
    ''' Call this in Form_Load event
    ''' </summary>
    Public Sub ApplyModernStyle(frm As Form, Optional theme As String = "light")
        Try
            ' Set form background
            frm.BackColor = ModernColors.Background
            frm.Font = New Font("Segoe UI", 9, FontStyle.Regular)

            ' Apply styles to all controls recursively
            ApplyStylesToControls(frm, theme)

        Catch ex As Exception
            Debug.WriteLine("Error applying modern style: " & ex.Message)
        End Try
    End Sub

    Private Sub ApplyStylesToControls(parent As Control, theme As String)
        For Each ctrl As Control In parent.Controls
            ' Style based on control type
            Select Case True
                Case TypeOf ctrl Is DataGridView
                    StyleDataGridView(CType(ctrl, DataGridView))
                Case TypeOf ctrl Is Button
                    StyleButton(CType(ctrl, Button))
                Case TypeOf ctrl Is TextBox
                    StyleTextBox(CType(ctrl, TextBox))
                Case TypeOf ctrl Is ComboBox
                    StyleComboBox(CType(ctrl, ComboBox))
                Case TypeOf ctrl Is ListBox
                    StyleListBox(CType(ctrl, ListBox))
                Case TypeOf ctrl Is CheckBox
                    StyleCheckBox(CType(ctrl, CheckBox))
                Case TypeOf ctrl Is RadioButton
                    StyleRadioButton(CType(ctrl, RadioButton))
                Case TypeOf ctrl Is GroupBox
                    StyleGroupBox(CType(ctrl, GroupBox))
                Case TypeOf ctrl Is Panel
                    StylePanel(CType(ctrl, Panel))
                Case TypeOf ctrl Is TabControl
                    StyleTabControl(CType(ctrl, TabControl))
                Case TypeOf ctrl Is Label
                    StyleLabel(CType(ctrl, Label))
                Case TypeOf ctrl Is NumericUpDown
                    StyleNumericUpDown(CType(ctrl, NumericUpDown))
                Case TypeOf ctrl Is DateTimePicker
                    StyleDateTimePicker(CType(ctrl, DateTimePicker))
                Case TypeOf ctrl Is ProgressBar
                    StyleProgressBar(CType(ctrl, ProgressBar))
                Case TypeOf ctrl Is TrackBar
                    StyleTrackBar(CType(ctrl, TrackBar))
                Case TypeOf ctrl Is Chart
                    StyleChart(CType(ctrl, Chart))
                Case TypeOf ctrl Is MenuStrip
                    StyleMenuStrip(CType(ctrl, MenuStrip))
                Case TypeOf ctrl Is ToolStrip
                    StyleToolStrip(CType(ctrl, ToolStrip))
                Case TypeOf ctrl Is StatusStrip
                    StyleStatusStrip(CType(ctrl, StatusStrip))
                Case TypeOf ctrl Is RichTextBox
                    StyleRichTextBox(CType(ctrl, RichTextBox))
                Case TypeOf ctrl Is PictureBox
                    StylePictureBox(CType(ctrl, PictureBox))
                Case TypeOf ctrl Is TreeView
                    StyleTreeView(CType(ctrl, TreeView))
                Case TypeOf ctrl Is ListView
                    StyleListView(CType(ctrl, ListView))
            End Select

            ' Recursively apply to child controls
            If ctrl.HasChildren Then
                ApplyStylesToControls(ctrl, theme)
            End If
        Next
    End Sub

    ' ==================== DATAGRIDVIEW STYLING ====================
    Private Sub StyleDataGridView(dgv As DataGridView)
        With dgv
            .BackgroundColor = ModernColors.Surface
            .BorderStyle = BorderStyle.None
            .CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
            .ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
            .GridColor = Color.FromArgb(230, 230, 230)

            ' Header Style
            With .ColumnHeadersDefaultCellStyle
                .BackColor = ModernColors.Primary
                .ForeColor = Color.White
                .Font = New Font("Segoe UI", 10, FontStyle.Bold)
                .Alignment = DataGridViewContentAlignment.MiddleCenter
                .Padding = New Padding(5)
            End With
            .ColumnHeadersHeight = 45
            .EnableHeadersVisualStyles = False

            ' Cell Style
            With .DefaultCellStyle
                .BackColor = ModernColors.Surface
                .ForeColor = ModernColors.TextPrimary
                .SelectionBackColor = ModernColors.PrimaryLight
                .SelectionForeColor = Color.White
                .Font = New Font("Segoe UI", 9)
                .Padding = New Padding(5, 3, 5, 3)
            End With

            ' Alternating Row Style
            With .AlternatingRowsDefaultCellStyle
                .BackColor = Color.FromArgb(248, 249, 250)
            End With

            ' Other Properties
            .RowHeadersVisible = False
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect
            .AllowUserToAddRows = False
            .AllowUserToDeleteRows = False
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            .RowTemplate.Height = 35
            .MultiSelect = False
        End With
    End Sub

    ' ==================== BUTTON STYLING ====================
    Private Sub StyleButton(btn As Button)
        ' Set default color if using system default
        If btn.BackColor = SystemColors.Control Then
            btn.BackColor = ModernColors.Primary
            btn.ForeColor = Color.White
        End If

        With btn
            .FlatStyle = FlatStyle.Flat
            .FlatAppearance.BorderSize = 0
            .FlatAppearance.BorderColor = ModernColors.Primary
            .Font = New Font("Segoe UI", 10, FontStyle.Bold)
            .Cursor = Cursors.Hand
            .Padding = New Padding(15, 8, 15, 8)
            .MinimumSize = New Size(100, 40)
        End With

        ' Add rounded corners effect (visual only)
        Dim originalColor = btn.BackColor
        Dim hoverColor = ControlPaint.Light(originalColor, 0.1)

        ' Hover effects
        AddHandler btn.MouseEnter, Sub()
                                       btn.BackColor = hoverColor
                                       btn.FlatAppearance.BorderSize = 2
                                   End Sub

        AddHandler btn.MouseLeave, Sub()
                                       btn.BackColor = originalColor
                                       btn.FlatAppearance.BorderSize = 0
                                   End Sub

        ' Click effect
        AddHandler btn.MouseDown, Sub()
                                      btn.BackColor = ControlPaint.Dark(originalColor, 0.1)
                                  End Sub

        AddHandler btn.MouseUp, Sub()
                                    btn.BackColor = hoverColor
                                End Sub
    End Sub

    ' ==================== TEXTBOX STYLING ====================
    Private Sub StyleTextBox(txt As TextBox)
        With txt
            .Font = New Font("Segoe UI", 10)
            .BorderStyle = BorderStyle.FixedSingle
            .BackColor = ModernColors.Surface
            .ForeColor = ModernColors.TextPrimary
            .Height = 32
        End With

        ' Add focus effects
        AddHandler txt.Enter, Sub()
                                  txt.BackColor = Color.FromArgb(245, 250, 255)
                              End Sub

        AddHandler txt.Leave, Sub()
                                  txt.BackColor = ModernColors.Surface
                              End Sub
    End Sub

    ' ==================== COMBOBOX STYLING ====================
    Private Sub StyleComboBox(cmb As ComboBox)
        With cmb
            .Font = New Font("Segoe UI", 10)
            .FlatStyle = FlatStyle.Flat
            .BackColor = ModernColors.Surface
            .ForeColor = ModernColors.TextPrimary
            .Height = 32
        End With
    End Sub

    ' ==================== LISTBOX STYLING ====================
    Private Sub StyleListBox(lst As ListBox)
        With lst
            .Font = New Font("Segoe UI", 9)
            .BorderStyle = BorderStyle.FixedSingle
            .BackColor = ModernColors.Surface
            .ForeColor = ModernColors.TextPrimary
            .ItemHeight = 25
        End With
    End Sub

    ' ==================== CHECKBOX STYLING ====================
    Private Sub StyleCheckBox(chk As CheckBox)
        With chk
            .Font = New Font("Segoe UI", 9)
            .ForeColor = ModernColors.TextPrimary
            .FlatStyle = FlatStyle.Flat
            .FlatAppearance.BorderSize = 1
            .FlatAppearance.BorderColor = ModernColors.Border
            .FlatAppearance.CheckedBackColor = ModernColors.Primary
        End With
    End Sub

    ' ==================== RADIOBUTTON STYLING ====================
    Private Sub StyleRadioButton(rdb As RadioButton)
        With rdb
            .Font = New Font("Segoe UI", 9)
            .ForeColor = ModernColors.TextPrimary
            .FlatStyle = FlatStyle.Flat
            .FlatAppearance.BorderSize = 1
            .FlatAppearance.BorderColor = ModernColors.Border
            .FlatAppearance.CheckedBackColor = ModernColors.Primary
        End With
    End Sub

    ' ==================== GROUPBOX STYLING ====================
    Private Sub StyleGroupBox(grp As GroupBox)
        With grp
            .Font = New Font("Segoe UI", 10, FontStyle.Bold)
            .ForeColor = ModernColors.Primary
            .BackColor = ModernColors.Surface
        End With
    End Sub

    ' ==================== PANEL STYLING ====================
    Private Sub StylePanel(pnl As Panel)
        If pnl.BorderStyle = BorderStyle.FixedSingle Then
            pnl.BackColor = ModernColors.Surface
        ElseIf pnl.BackColor = SystemColors.Control Then
            pnl.BackColor = Color.Transparent
        End If
    End Sub

    ' ==================== TABCONTROL STYLING ====================
    Private Sub StyleTabControl(tab As TabControl)
        With tab
            .Font = New Font("Segoe UI", 9)
            .DrawMode = TabDrawMode.OwnerDrawFixed
            .Padding = New Point(15, 5)
            .ItemSize = New Size(120, 40)
        End With

        ' Custom draw tabs
        AddHandler tab.DrawItem, Sub(sender, e)
                                     Dim tabPage = tab.TabPages(e.Index)
                                     Dim tabRect = tab.GetTabRect(e.Index)

                                     ' Background
                                     Dim backColor = If(e.Index = tab.SelectedIndex,
                                                       ModernColors.Primary,
                                                       ModernColors.Background)
                                     Using brush As New SolidBrush(backColor)
                                         e.Graphics.FillRectangle(brush, tabRect)
                                     End Using

                                     ' Text
                                     Dim textColor = If(e.Index = tab.SelectedIndex,
                                                       Color.White,
                                                       ModernColors.TextPrimary)
                                     Dim format As New StringFormat() With {
                                         .Alignment = StringAlignment.Center,
                                         .LineAlignment = StringAlignment.Center
                                     }
                                     Using brush As New SolidBrush(textColor)
                                         e.Graphics.DrawString(tabPage.Text, tab.Font, brush, tabRect, format)
                                     End Using
                                 End Sub
    End Sub

    ' ==================== LABEL STYLING ====================
    Private Sub StyleLabel(lbl As Label)
        If lbl.Font.Size <= 9 Then
            lbl.Font = New Font("Segoe UI", 9)
        End If
        If lbl.ForeColor = SystemColors.ControlText Then
            lbl.ForeColor = ModernColors.TextPrimary
        End If
    End Sub

    ' ==================== NUMERICUPDOWN STYLING ====================
    Private Sub StyleNumericUpDown(nud As NumericUpDown)
        With nud
            .Font = New Font("Segoe UI", 10)
            .BorderStyle = BorderStyle.FixedSingle
            .BackColor = ModernColors.Surface
            .ForeColor = ModernColors.TextPrimary
            .Height = 32
        End With
    End Sub

    ' ==================== DATETIMEPICKER STYLING ====================
    Private Sub StyleDateTimePicker(dtp As DateTimePicker)
        With dtp
            .Font = New Font("Segoe UI", 10)
            .CalendarFont = New Font("Segoe UI", 9)
            .Height = 32
        End With
    End Sub

    ' ==================== PROGRESSBAR STYLING ====================
    Private Sub StyleProgressBar(pb As ProgressBar)
        With pb
            .Style = ProgressBarStyle.Continuous
            .Height = 25
            .ForeColor = ModernColors.Success
        End With
    End Sub

    ' ==================== TRACKBAR STYLING ====================
    Private Sub StyleTrackBar(tb As TrackBar)
        With tb
            .BackColor = ModernColors.Background
        End With
    End Sub

    ' ==================== CHART STYLING ====================
    Private Sub StyleChart(chart As Chart)
        Try
            With chart
                .BackColor = Color.Transparent
                .BorderlineColor = Color.Transparent
            End With

            ' Chart Area
            If chart.ChartAreas.Count > 0 Then
                With chart.ChartAreas(0)
                    .BackColor = Color.Transparent
                    .BorderColor = Color.Transparent

                    ' Grid
                    .AxisX.MajorGrid.LineColor = Color.FromArgb(220, 220, 220)
                    .AxisY.MajorGrid.LineColor = Color.FromArgb(220, 220, 220)
                    .AxisX.MajorGrid.LineDashStyle = ChartDashStyle.Dash
                    .AxisY.MajorGrid.LineDashStyle = ChartDashStyle.Dash

                    ' Labels
                    .AxisX.LabelStyle.Font = New Font("Segoe UI", 9)
                    .AxisY.LabelStyle.Font = New Font("Segoe UI", 9)
                    .AxisX.LabelStyle.ForeColor = ModernColors.TextSecondary
                    .AxisY.LabelStyle.ForeColor = ModernColors.TextSecondary
                End With
            End If

            ' Title
            If chart.Titles.Count > 0 Then
                With chart.Titles(0)
                    .Font = New Font("Segoe UI", 14, FontStyle.Bold)
                    .ForeColor = ModernColors.TextPrimary
                End With
            End If

            ' Legend
            If chart.Legends.Count > 0 Then
                With chart.Legends(0)
                    .Font = New Font("Segoe UI", 9)
                    .BackColor = Color.Transparent
                End With
            End If

            ' Series Colors
            If chart.Series.Count > 0 Then
                Dim colors() As Color = {
                    ModernColors.Primary,
                    ModernColors.Success,
                    ModernColors.Warning,
                    ModernColors.Danger,
                    ModernColors.Info
                }

                For i = 0 To chart.Series.Count - 1
                    chart.Series(i).Color = colors(i Mod colors.Length)
                Next
            End If
        Catch ex As Exception
            Debug.WriteLine("Error styling chart: " & ex.Message)
        End Try
    End Sub

    ' ==================== MENUSTRIP STYLING ====================
    Private Sub StyleMenuStrip(menu As MenuStrip)
        With menu
            .BackColor = ModernColors.Surface
            .ForeColor = ModernColors.TextPrimary
            .Font = New Font("Segoe UI", 9)
            .RenderMode = ToolStripRenderMode.Professional
        End With
    End Sub

    ' ==================== TOOLSTRIP STYLING ====================
    Private Sub StyleToolStrip(tool As ToolStrip)
        With tool
            .BackColor = ModernColors.Surface
            .ForeColor = ModernColors.TextPrimary
            .Font = New Font("Segoe UI", 9)
            .RenderMode = ToolStripRenderMode.Professional
            .GripStyle = ToolStripGripStyle.Hidden
        End With
    End Sub

    ' ==================== STATUSSTRIP STYLING ====================
    Private Sub StyleStatusStrip(status As StatusStrip)
        With status
            .BackColor = ModernColors.Surface
            .ForeColor = ModernColors.TextSecondary
            .Font = New Font("Segoe UI", 9)
            .RenderMode = ToolStripRenderMode.Professional
        End With
    End Sub

    ' ==================== RICHTEXTBOX STYLING ====================
    Private Sub StyleRichTextBox(rtb As RichTextBox)
        With rtb
            .Font = New Font("Segoe UI", 9)
            .BorderStyle = BorderStyle.FixedSingle
            .BackColor = ModernColors.Surface
            .ForeColor = ModernColors.TextPrimary
        End With
    End Sub

    ' ==================== PICTUREBOX STYLING ====================
    Private Sub StylePictureBox(pic As PictureBox)
        With pic
            .BackColor = Color.Transparent
            If pic.BorderStyle = BorderStyle.FixedSingle Then
                pic.BorderStyle = BorderStyle.None
            End If
        End With
    End Sub

    ' ==================== TREEVIEW STYLING ====================
    Private Sub StyleTreeView(tree As TreeView)
        With tree
            .Font = New Font("Segoe UI", 9)
            .BorderStyle = BorderStyle.FixedSingle
            .BackColor = ModernColors.Surface
            .ForeColor = ModernColors.TextPrimary
            .LineColor = ModernColors.Border
            .ItemHeight = 25
        End With
    End Sub

    ' ==================== LISTVIEW STYLING ====================
    Private Sub StyleListView(lv As ListView)
        With lv
            .Font = New Font("Segoe UI", 9)
            .BorderStyle = BorderStyle.FixedSingle
            .BackColor = ModernColors.Surface
            .ForeColor = ModernColors.TextPrimary
            .View = View.Details
            .FullRowSelect = True
            .GridLines = True
        End With
    End Sub

    ' ==================== HELPER METHODS ====================

    ''' <summary>
    ''' Create a styled button with specific color
    ''' </summary>
    Public Function CreateStyledButton(text As String, btnType As String) As Button
        Dim btn As New Button()
        btn.Text = text

        Select Case btnType.ToLower()
            Case "primary"
                btn.BackColor = ModernColors.Primary
            Case "success"
                btn.BackColor = ModernColors.Success
            Case "warning"
                btn.BackColor = ModernColors.Warning
            Case "danger"
                btn.BackColor = ModernColors.Danger
            Case Else
                btn.BackColor = ModernColors.Primary
        End Select

        btn.ForeColor = Color.White
        StyleButton(btn)

        Return btn
    End Function

    ''' <summary>
    ''' Show modern styled message box
    ''' </summary>
    Public Function ShowModernMessageBox(message As String, title As String,
                                        buttons As MessageBoxButtons,
                                        icon As MessageBoxIcon) As DialogResult
        Return MessageBox.Show(message, title, buttons, icon)
    End Function

End Module


' =============================================
' CARA PENGGUNAAN:
' =============================================
' 1. Copy module ini ke project VB.NET Anda
' 2. Di setiap Form_Load, tambahkan:
'
'    Private Sub FormMain_Load(...) Handles MyBase.Load
'        ModernStyleHelper.ApplyModernStyle(Me)
'    End Sub
'
' 3. Untuk button khusus:
'    Dim btnSave = ModernStyleHelper.CreateStyledButton("Save", "success")
'
' 4. Module ini support semua kontrol standar VB.NET:
'    - DataGridView, Button, TextBox, ComboBox
'    - ListBox, CheckBox, RadioButton
'    - GroupBox, Panel, TabControl
'    - Chart, MenuStrip, ToolStrip, StatusStrip
'    - TreeView, ListView, RichTextBox
'    - Dan banyak lagi!
' =============================================