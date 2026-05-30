<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Frm_Enrollement_Renew1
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
        Dim TreeNode1 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("الفصل الدراسي الاول")
        Dim TreeNode2 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("الفصل الدراسي الثاني")
        Dim TreeNode3 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("الفصل الدراسي الثالث")
        Dim TreeNode4 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("الفصل الدراسي الرابع")
        Dim TreeNode5 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("الفصل الدراسي الخامس")
        Dim TreeNode6 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("الفصل الدراسي السادس")
        Me.Cmb_Semst_No = New System.Windows.Forms.ComboBox()
        Me.Cmb_Std_Arabic_Name = New System.Windows.Forms.ComboBox()
        Me.Cmb_Enrol_No1 = New System.Windows.Forms.ComboBox()
        Me.Lvw = New System.Windows.Forms.ListView()
        Me.ID = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.Enrol_no = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.Semst_No = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.Std_status = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.Season_Std = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.Remark = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.Unit_Code = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.Semster_acull = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.Cmb_Semst_No1 = New System.Windows.Forms.ComboBox()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Cmb_Semst_No_acull = New System.Windows.Forms.ComboBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Txt_Std_Years = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Cmb_Year = New System.Windows.Forms.ComboBox()
        Me.Cmb_Season = New System.Windows.Forms.ComboBox()
        Me.Cmb_Unit_Code = New System.Windows.Forms.ComboBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Cmb_Std_status = New System.Windows.Forms.ComboBox()
        Me.Cmb_Std_Arabic_Name1 = New System.Windows.Forms.ComboBox()
        Me.Label18 = New System.Windows.Forms.Label()
        Me.Txt_Remark = New System.Windows.Forms.TextBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Txt_Season_Std = New System.Windows.Forms.TextBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Cmb_Enrol_No11 = New System.Windows.Forms.ComboBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Btn_Clear = New System.Windows.Forms.Button()
        Me.Btn_Back = New System.Windows.Forms.Button()
        Me.Btn_Edit = New System.Windows.Forms.Button()
        Me.Btn_Add = New System.Windows.Forms.Button()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.CrystalReportViewer1 = New CrystalDecisions.Windows.Forms.CrystalReportViewer()
        Me.TreeView1 = New System.Windows.Forms.TreeView()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'Cmb_Semst_No
        '
        Me.Cmb_Semst_No.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.Cmb_Semst_No.FormattingEnabled = True
        Me.Cmb_Semst_No.Items.AddRange(New Object() {"الاول", "الثاني", "الثالث", "الرابع", "الخامس", "السادس", "السابع", "الثامن", "التاسع"})
        Me.Cmb_Semst_No.Location = New System.Drawing.Point(-271, -111)
        Me.Cmb_Semst_No.Name = "Cmb_Semst_No"
        Me.Cmb_Semst_No.Size = New System.Drawing.Size(157, 21)
        Me.Cmb_Semst_No.TabIndex = 39
        Me.Cmb_Semst_No.Tag = ""
        '
        'Cmb_Std_Arabic_Name
        '
        Me.Cmb_Std_Arabic_Name.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.Cmb_Std_Arabic_Name.FormattingEnabled = True
        Me.Cmb_Std_Arabic_Name.Location = New System.Drawing.Point(234, -110)
        Me.Cmb_Std_Arabic_Name.Name = "Cmb_Std_Arabic_Name"
        Me.Cmb_Std_Arabic_Name.Size = New System.Drawing.Size(237, 21)
        Me.Cmb_Std_Arabic_Name.TabIndex = 37
        Me.Cmb_Std_Arabic_Name.Tag = "TB_ٍStudents_Master"
        '
        'Cmb_Enrol_No1
        '
        Me.Cmb_Enrol_No1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.Cmb_Enrol_No1.FormattingEnabled = True
        Me.Cmb_Enrol_No1.Location = New System.Drawing.Point(490, -109)
        Me.Cmb_Enrol_No1.Name = "Cmb_Enrol_No1"
        Me.Cmb_Enrol_No1.Size = New System.Drawing.Size(157, 21)
        Me.Cmb_Enrol_No1.TabIndex = 36
        Me.Cmb_Enrol_No1.Tag = "TB_ٍStudents_Master"
        '
        'Lvw
        '
        Me.Lvw.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Lvw.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.ID, Me.Enrol_no, Me.Semst_No, Me.Std_status, Me.Season_Std, Me.Remark, Me.Unit_Code, Me.Semster_acull})
        Me.Lvw.FullRowSelect = True
        Me.Lvw.GridLines = True
        Me.Lvw.Location = New System.Drawing.Point(225, 185)
        Me.Lvw.MultiSelect = False
        Me.Lvw.Name = "Lvw"
        Me.Lvw.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.Lvw.RightToLeftLayout = True
        Me.Lvw.Size = New System.Drawing.Size(954, 248)
        Me.Lvw.TabIndex = 38
        Me.Lvw.UseCompatibleStateImageBehavior = False
        Me.Lvw.View = System.Windows.Forms.View.Details
        '
        'ID
        '
        Me.ID.Text = "ر.ت"
        Me.ID.Width = 39
        '
        'Enrol_no
        '
        Me.Enrol_no.Text = "رقم القيد"
        Me.Enrol_no.Width = 129
        '
        'Semst_No
        '
        Me.Semst_No.Text = "الفصل الدراسي"
        Me.Semst_No.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.Semst_No.Width = 106
        '
        'Std_status
        '
        Me.Std_status.Text = "حالة الطالب"
        Me.Std_status.Width = 125
        '
        'Season_Std
        '
        Me.Season_Std.Text = "الموسم الدراسي"
        Me.Season_Std.Width = 129
        '
        'Remark
        '
        Me.Remark.Text = "الانذارات"
        Me.Remark.Width = 100
        '
        'Unit_Code
        '
        Me.Unit_Code.Text = "التخصص"
        Me.Unit_Code.Width = 180
        '
        'Semster_acull
        '
        Me.Semster_acull.Text = "الفصل الدراسي الفعلي"
        Me.Semster_acull.Width = 140
        '
        'Cmb_Semst_No1
        '
        Me.Cmb_Semst_No1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.Cmb_Semst_No1.Enabled = False
        Me.Cmb_Semst_No1.FormattingEnabled = True
        Me.Cmb_Semst_No1.Items.AddRange(New Object() {"الاول", "الثاني", "الثالث", "الرابع", "الخامس", "السادس", "السابع", "الثامن", "التاسع", "العاشر", "الحادي عشر", "الثاني عشر", "الثالث عشر", "الرابع عشر", "الخامس عشر", "مقرر اضافي"})
        Me.Cmb_Semst_No1.Location = New System.Drawing.Point(377, 37)
        Me.Cmb_Semst_No1.Name = "Cmb_Semst_No1"
        Me.Cmb_Semst_No1.Size = New System.Drawing.Size(155, 21)
        Me.Cmb_Semst_No1.TabIndex = 2
        Me.Cmb_Semst_No1.Tag = ""
        '
        'GroupBox1
        '
        Me.GroupBox1.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.GroupBox1.Controls.Add(Me.Label6)
        Me.GroupBox1.Controls.Add(Me.Cmb_Semst_No_acull)
        Me.GroupBox1.Controls.Add(Me.Label5)
        Me.GroupBox1.Controls.Add(Me.Txt_Std_Years)
        Me.GroupBox1.Controls.Add(Me.Label4)
        Me.GroupBox1.Controls.Add(Me.Cmb_Year)
        Me.GroupBox1.Controls.Add(Me.Cmb_Season)
        Me.GroupBox1.Controls.Add(Me.Cmb_Unit_Code)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.Cmb_Semst_No1)
        Me.GroupBox1.Controls.Add(Me.Cmb_Std_status)
        Me.GroupBox1.Controls.Add(Me.Cmb_Std_Arabic_Name1)
        Me.GroupBox1.Controls.Add(Me.Label18)
        Me.GroupBox1.Controls.Add(Me.Txt_Remark)
        Me.GroupBox1.Controls.Add(Me.Label9)
        Me.GroupBox1.Controls.Add(Me.Txt_Season_Std)
        Me.GroupBox1.Controls.Add(Me.Label8)
        Me.GroupBox1.Controls.Add(Me.Cmb_Enrol_No11)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Location = New System.Drawing.Point(1, 10)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(1178, 169)
        Me.GroupBox1.TabIndex = 40
        Me.GroupBox1.TabStop = False
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(52, 16)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(116, 13)
        Me.Label6.TabIndex = 48
        Me.Label6.Text = "الفصل الدراسي الفعلي"
        '
        'Cmb_Semst_No_acull
        '
        Me.Cmb_Semst_No_acull.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.Cmb_Semst_No_acull.FormattingEnabled = True
        Me.Cmb_Semst_No_acull.Items.AddRange(New Object() {"الاول", "الثاني", "الثالث", "الرابع", "الخامس", "السادس"})
        Me.Cmb_Semst_No_acull.Location = New System.Drawing.Point(31, 37)
        Me.Cmb_Semst_No_acull.Name = "Cmb_Semst_No_acull"
        Me.Cmb_Semst_No_acull.Size = New System.Drawing.Size(155, 21)
        Me.Cmb_Semst_No_acull.TabIndex = 47
        Me.Cmb_Semst_No_acull.Tag = ""
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(637, 107)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(78, 13)
        Me.Label5.TabIndex = 46
        Me.Label5.Text = "السنة الدراسية"
        '
        'Txt_Std_Years
        '
        Me.Txt_Std_Years.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Txt_Std_Years.Location = New System.Drawing.Point(609, 137)
        Me.Txt_Std_Years.Name = "Txt_Std_Years"
        Me.Txt_Std_Years.Size = New System.Drawing.Size(127, 20)
        Me.Txt_Std_Years.TabIndex = 45
        Me.Txt_Std_Years.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(390, 105)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(45, 13)
        Me.Label4.TabIndex = 44
        Me.Label4.Text = "الانذارات"
        '
        'Cmb_Year
        '
        Me.Cmb_Year.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Cmb_Year.FormattingEnabled = True
        Me.Cmb_Year.ItemHeight = 13
        Me.Cmb_Year.Items.AddRange(New Object() {"2015", "2016", "2017", "2018", "2019", "2020", "2021", "2022", "2023", "2024", "2025", "2026", "2027", "2028", "2029 ", "2030 "})
        Me.Cmb_Year.Location = New System.Drawing.Point(741, 113)
        Me.Cmb_Year.Name = "Cmb_Year"
        Me.Cmb_Year.Size = New System.Drawing.Size(76, 21)
        Me.Cmb_Year.TabIndex = 42
        Me.Cmb_Year.Tag = ""
        '
        'Cmb_Season
        '
        Me.Cmb_Season.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Cmb_Season.FormattingEnabled = True
        Me.Cmb_Season.ItemHeight = 13
        Me.Cmb_Season.Items.AddRange(New Object() {"خريف ", "ربيع "})
        Me.Cmb_Season.Location = New System.Drawing.Point(818, 113)
        Me.Cmb_Season.Name = "Cmb_Season"
        Me.Cmb_Season.Size = New System.Drawing.Size(63, 21)
        Me.Cmb_Season.TabIndex = 41
        Me.Cmb_Season.Tag = ""
        '
        'Cmb_Unit_Code
        '
        Me.Cmb_Unit_Code.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.Cmb_Unit_Code.FormattingEnabled = True
        Me.Cmb_Unit_Code.Location = New System.Drawing.Point(905, 136)
        Me.Cmb_Unit_Code.Name = "Cmb_Unit_Code"
        Me.Cmb_Unit_Code.Size = New System.Drawing.Size(173, 21)
        Me.Cmb_Unit_Code.TabIndex = 3
        Me.Cmb_Unit_Code.Tag = "TB_Unit"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(1002, 107)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(46, 13)
        Me.Label2.TabIndex = 40
        Me.Label2.Text = "التخصص"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(398, 16)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(113, 13)
        Me.Label3.TabIndex = 38
        Me.Label3.Text = "الفصل الدراسي الحالي"
        '
        'Cmb_Std_status
        '
        Me.Cmb_Std_status.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.Cmb_Std_status.FormattingEnabled = True
        Me.Cmb_Std_status.Items.AddRange(New Object() {"مستمر", "ايقاف قيد", "0"})
        Me.Cmb_Std_status.Location = New System.Drawing.Point(487, 134)
        Me.Cmb_Std_status.Name = "Cmb_Std_status"
        Me.Cmb_Std_status.Size = New System.Drawing.Size(114, 21)
        Me.Cmb_Std_status.TabIndex = 5
        Me.Cmb_Std_status.Tag = "TB_ٍStudents_Master"
        '
        'Cmb_Std_Arabic_Name1
        '
        Me.Cmb_Std_Arabic_Name1.FormattingEnabled = True
        Me.Cmb_Std_Arabic_Name1.Location = New System.Drawing.Point(549, 37)
        Me.Cmb_Std_Arabic_Name1.Name = "Cmb_Std_Arabic_Name1"
        Me.Cmb_Std_Arabic_Name1.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.Cmb_Std_Arabic_Name1.Size = New System.Drawing.Size(332, 21)
        Me.Cmb_Std_Arabic_Name1.TabIndex = 1
        Me.Cmb_Std_Arabic_Name1.Tag = "TB_ٍStudents_Master"
        '
        'Label18
        '
        Me.Label18.AutoSize = True
        Me.Label18.Location = New System.Drawing.Point(798, 16)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(62, 13)
        Me.Label18.TabIndex = 30
        Me.Label18.Text = "اسم الطالب"
        '
        'Txt_Remark
        '
        Me.Txt_Remark.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Txt_Remark.Location = New System.Drawing.Point(349, 135)
        Me.Txt_Remark.Name = "Txt_Remark"
        Me.Txt_Remark.Size = New System.Drawing.Size(128, 20)
        Me.Txt_Remark.TabIndex = 6
        Me.Txt_Remark.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(517, 102)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(59, 13)
        Me.Label9.TabIndex = 15
        Me.Label9.Text = "حالة الطالب"
        '
        'Txt_Season_Std
        '
        Me.Txt_Season_Std.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Txt_Season_Std.Enabled = False
        Me.Txt_Season_Std.Location = New System.Drawing.Point(741, 137)
        Me.Txt_Season_Std.Name = "Txt_Season_Std"
        Me.Txt_Season_Std.Size = New System.Drawing.Size(140, 20)
        Me.Txt_Season_Std.TabIndex = 4
        Me.Txt_Season_Std.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(760, 93)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(88, 13)
        Me.Label8.TabIndex = 12
        Me.Label8.Text = "الموسم الدراسي"
        '
        'Cmb_Enrol_No11
        '
        Me.Cmb_Enrol_No11.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.Cmb_Enrol_No11.FormattingEnabled = True
        Me.Cmb_Enrol_No11.Location = New System.Drawing.Point(891, 37)
        Me.Cmb_Enrol_No11.Name = "Cmb_Enrol_No11"
        Me.Cmb_Enrol_No11.Size = New System.Drawing.Size(157, 21)
        Me.Cmb_Enrol_No11.TabIndex = 0
        Me.Cmb_Enrol_No11.Tag = "TB_ٍStudents_Master"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(978, 16)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(49, 13)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "رقم القيد"
        '
        'Btn_Clear
        '
        Me.Btn_Clear.ForeColor = System.Drawing.Color.Black
        Me.Btn_Clear.Location = New System.Drawing.Point(1195, 192)
        Me.Btn_Clear.Name = "Btn_Clear"
        Me.Btn_Clear.Size = New System.Drawing.Size(85, 40)
        Me.Btn_Clear.TabIndex = 43
        Me.Btn_Clear.Text = "مسح"
        Me.Btn_Clear.UseVisualStyleBackColor = True
        '
        'Btn_Back
        '
        Me.Btn_Back.ForeColor = System.Drawing.Color.Black
        Me.Btn_Back.Location = New System.Drawing.Point(1195, 253)
        Me.Btn_Back.Name = "Btn_Back"
        Me.Btn_Back.Size = New System.Drawing.Size(85, 28)
        Me.Btn_Back.TabIndex = 44
        Me.Btn_Back.Text = "خروج"
        Me.Btn_Back.UseVisualStyleBackColor = True
        '
        'Btn_Edit
        '
        Me.Btn_Edit.ForeColor = System.Drawing.Color.Black
        Me.Btn_Edit.Location = New System.Drawing.Point(1195, 135)
        Me.Btn_Edit.Name = "Btn_Edit"
        Me.Btn_Edit.Size = New System.Drawing.Size(85, 40)
        Me.Btn_Edit.TabIndex = 41
        Me.Btn_Edit.Text = "تعديل"
        Me.Btn_Edit.UseVisualStyleBackColor = True
        '
        'Btn_Add
        '
        Me.Btn_Add.ForeColor = System.Drawing.Color.Black
        Me.Btn_Add.Location = New System.Drawing.Point(1195, 89)
        Me.Btn_Add.Name = "Btn_Add"
        Me.Btn_Add.Size = New System.Drawing.Size(85, 40)
        Me.Btn_Add.TabIndex = 45
        Me.Btn_Add.Text = "اضافة"
        Me.Btn_Add.UseVisualStyleBackColor = True
        '
        'Button1
        '
        Me.Button1.ForeColor = System.Drawing.Color.Black
        Me.Button1.Location = New System.Drawing.Point(1197, 359)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(85, 40)
        Me.Button1.TabIndex = 46
        Me.Button1.Text = "عرض"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'CrystalReportViewer1
        '
        Me.CrystalReportViewer1.ActiveViewIndex = -1
        Me.CrystalReportViewer1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.CrystalReportViewer1.Cursor = System.Windows.Forms.Cursors.Default
        Me.CrystalReportViewer1.Location = New System.Drawing.Point(225, 439)
        Me.CrystalReportViewer1.Name = "CrystalReportViewer1"
        Me.CrystalReportViewer1.ReuseParameterValuesOnRefresh = True
        Me.CrystalReportViewer1.ShowCloseButton = False
        Me.CrystalReportViewer1.ShowGotoPageButton = False
        Me.CrystalReportViewer1.ShowGroupTreeButton = False
        Me.CrystalReportViewer1.ShowParameterPanelButton = False
        Me.CrystalReportViewer1.ShowRefreshButton = False
        Me.CrystalReportViewer1.ShowTextSearchButton = False
        Me.CrystalReportViewer1.ShowZoomButton = False
        Me.CrystalReportViewer1.Size = New System.Drawing.Size(1064, 453)
        Me.CrystalReportViewer1.TabIndex = 47
        Me.CrystalReportViewer1.ToolPanelView = CrystalDecisions.Windows.Forms.ToolPanelViewType.None
        '
        'TreeView1
        '
        Me.TreeView1.Location = New System.Drawing.Point(1, 185)
        Me.TreeView1.Name = "TreeView1"
        TreeNode1.Name = "Node0"
        TreeNode1.Text = "الفصل الدراسي الاول"
        TreeNode2.Name = "Node0"
        TreeNode2.Text = "الفصل الدراسي الثاني"
        TreeNode3.Name = "Node1"
        TreeNode3.Text = "الفصل الدراسي الثالث"
        TreeNode4.Name = "Node2"
        TreeNode4.Text = "الفصل الدراسي الرابع"
        TreeNode5.Name = "Node3"
        TreeNode5.Text = "الفصل الدراسي الخامس"
        TreeNode6.Name = "Node4"
        TreeNode6.Text = "الفصل الدراسي السادس"
        Me.TreeView1.Nodes.AddRange(New System.Windows.Forms.TreeNode() {TreeNode1, TreeNode2, TreeNode3, TreeNode4, TreeNode5, TreeNode6})
        Me.TreeView1.RightToLeftLayout = True
        Me.TreeView1.Size = New System.Drawing.Size(218, 645)
        Me.TreeView1.TabIndex = 53
        '
        'Frm_Enrollement_Renew1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1301, 904)
        Me.Controls.Add(Me.TreeView1)
        Me.Controls.Add(Me.CrystalReportViewer1)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.Btn_Add)
        Me.Controls.Add(Me.Btn_Clear)
        Me.Controls.Add(Me.Btn_Back)
        Me.Controls.Add(Me.Btn_Edit)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.Cmb_Semst_No)
        Me.Controls.Add(Me.Cmb_Std_Arabic_Name)
        Me.Controls.Add(Me.Cmb_Enrol_No1)
        Me.Controls.Add(Me.Lvw)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "Frm_Enrollement_Renew1"
        Me.Text = "شاشة ادخال بيانات تجديد او ايقاف القيد للطلبة"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Cmb_Semst_No As System.Windows.Forms.ComboBox
    Friend WithEvents Cmb_Std_Arabic_Name As System.Windows.Forms.ComboBox
    Friend WithEvents Cmb_Enrol_No1 As System.Windows.Forms.ComboBox
    Friend WithEvents Lvw As System.Windows.Forms.ListView
    Friend WithEvents ID As System.Windows.Forms.ColumnHeader
    Friend WithEvents Enrol_no As System.Windows.Forms.ColumnHeader
    Friend WithEvents Semst_No As System.Windows.Forms.ColumnHeader
    Friend WithEvents Season_Std As System.Windows.Forms.ColumnHeader
    Friend WithEvents Std_status As System.Windows.Forms.ColumnHeader
    Friend WithEvents Remark As System.Windows.Forms.ColumnHeader
    Friend WithEvents Cmb_Semst_No1 As System.Windows.Forms.ComboBox
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents Cmb_Std_status As System.Windows.Forms.ComboBox
    Friend WithEvents Cmb_Std_Arabic_Name1 As System.Windows.Forms.ComboBox
    Friend WithEvents Label18 As System.Windows.Forms.Label
    Friend WithEvents Txt_Remark As System.Windows.Forms.TextBox
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents Txt_Season_Std As System.Windows.Forms.TextBox
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents Cmb_Enrol_No11 As System.Windows.Forms.ComboBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Protected WithEvents Btn_Clear As System.Windows.Forms.Button
    Protected WithEvents Btn_Back As System.Windows.Forms.Button
    Protected WithEvents Btn_Edit As System.Windows.Forms.Button
    Protected WithEvents Btn_Add As System.Windows.Forms.Button
    Friend WithEvents Cmb_Unit_Code As System.Windows.Forms.ComboBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Unit_Code As System.Windows.Forms.ColumnHeader
    Friend WithEvents Cmb_Year As System.Windows.Forms.ComboBox
    Friend WithEvents Cmb_Season As System.Windows.Forms.ComboBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Txt_Std_Years As System.Windows.Forms.TextBox
    Protected WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents CrystalReportViewer1 As CrystalDecisions.Windows.Forms.CrystalReportViewer
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Cmb_Semst_No_acull As System.Windows.Forms.ComboBox
    Friend WithEvents Semster_acull As System.Windows.Forms.ColumnHeader
    Friend WithEvents TreeView1 As System.Windows.Forms.TreeView
End Class
