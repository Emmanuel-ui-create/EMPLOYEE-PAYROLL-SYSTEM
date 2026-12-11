<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Label1 = New Label()
        Label2 = New Label()
        txtEmpID = New TextBox()
        Label4 = New Label()
        txtDepartment = New TextBox()
        Label5 = New Label()
        Label6 = New Label()
        Label7 = New Label()
        Label8 = New Label()
        Label9 = New Label()
        txtBasic = New TextBox()
        txtAllowances = New TextBox()
        txtDeductions = New TextBox()
        Label10 = New Label()
        txtNetSalary = New TextBox()
        btnCalculate = New Button()
        btnClear = New Button()
        btnPayslip = New Button()
        Label11 = New Label()
        Label12 = New Label()
        txtTax = New TextBox()
        txtGross = New TextBox()
        Label13 = New Label()
        txtGrade = New TextBox()
        PrintDocument1 = New Printing.PrintDocument()
        PrintPreviewDialog1 = New PrintPreviewDialog()
        PrintDialog1 = New PrintDialog()
        Label3 = New Label()
        txtEmpName = New TextBox()
        btnSearch = New Button()
        PictureBox1 = New PictureBox()
        Button1 = New Button()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.Transparent
        Label1.Font = New Font("Imprint MT Shadow", 24F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.MidnightBlue
        Label1.Location = New Point(28, 23)
        Label1.Name = "Label1"
        Label1.Size = New Size(544, 38)
        Label1.TabIndex = 0
        Label1.Text = "EMPLOYEE PAYROLL SYSTEM"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = Color.Transparent
        Label2.Font = New Font("Times New Roman", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = Color.DarkBlue
        Label2.Location = New Point(19, 109)
        Label2.Name = "Label2"
        Label2.Size = New Size(99, 17)
        Label2.TabIndex = 1
        Label2.Text = "Employee ID:"
        ' 
        ' txtEmpID
        ' 
        txtEmpID.Font = New Font("Segoe UI Semibold", 11.25F, FontStyle.Bold)
        txtEmpID.ForeColor = SystemColors.Highlight
        txtEmpID.Location = New Point(116, 105)
        txtEmpID.Name = "txtEmpID"
        txtEmpID.Size = New Size(169, 27)
        txtEmpID.TabIndex = 2
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.BackColor = Color.Transparent
        Label4.Font = New Font("Times New Roman", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label4.ForeColor = Color.DarkBlue
        Label4.Location = New Point(19, 179)
        Label4.Name = "Label4"
        Label4.Size = New Size(91, 17)
        Label4.TabIndex = 5
        Label4.Text = "Department:"
        ' 
        ' txtDepartment
        ' 
        txtDepartment.Font = New Font("Segoe UI Semibold", 11.25F, FontStyle.Bold)
        txtDepartment.ForeColor = SystemColors.Highlight
        txtDepartment.Location = New Point(107, 175)
        txtDepartment.Name = "txtDepartment"
        txtDepartment.Size = New Size(280, 27)
        txtDepartment.TabIndex = 6
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.BackColor = Color.Transparent
        Label5.Font = New Font("Arial Black", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label5.ForeColor = Color.Navy
        Label5.Location = New Point(222, 74)
        Label5.Name = "Label5"
        Label5.Size = New Size(163, 23)
        Label5.TabIndex = 7
        Label5.Text = "Employee Details"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.BackColor = Color.Transparent
        Label6.Font = New Font("Arial Black", 12F, FontStyle.Bold)
        Label6.ForeColor = Color.Navy
        Label6.Location = New Point(221, 207)
        Label6.Name = "Label6"
        Label6.Size = New Size(175, 23)
        Label6.TabIndex = 8
        Label6.Text = "Salary Information"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.BackColor = Color.Transparent
        Label7.Font = New Font("Times New Roman", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label7.ForeColor = Color.DarkBlue
        Label7.Location = New Point(19, 247)
        Label7.Name = "Label7"
        Label7.Size = New Size(92, 17)
        Label7.TabIndex = 9
        Label7.Text = "Basic Salary:"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.BackColor = Color.Transparent
        Label8.Font = New Font("Times New Roman", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label8.ForeColor = Color.DarkBlue
        Label8.Location = New Point(19, 283)
        Label8.Name = "Label8"
        Label8.Size = New Size(87, 17)
        Label8.TabIndex = 10
        Label8.Text = "Allowances:"
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.BackColor = Color.Transparent
        Label9.Font = New Font("Times New Roman", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label9.ForeColor = Color.DarkBlue
        Label9.Location = New Point(19, 319)
        Label9.Name = "Label9"
        Label9.Size = New Size(87, 17)
        Label9.TabIndex = 11
        Label9.Text = "Deductions:"
        ' 
        ' txtBasic
        ' 
        txtBasic.Font = New Font("Segoe UI Semibold", 11.25F, FontStyle.Bold)
        txtBasic.ForeColor = SystemColors.Highlight
        txtBasic.Location = New Point(108, 244)
        txtBasic.Name = "txtBasic"
        txtBasic.Size = New Size(166, 27)
        txtBasic.TabIndex = 12
        ' 
        ' txtAllowances
        ' 
        txtAllowances.Font = New Font("Segoe UI Semibold", 11.25F, FontStyle.Bold)
        txtAllowances.ForeColor = SystemColors.Highlight
        txtAllowances.Location = New Point(107, 279)
        txtAllowances.Name = "txtAllowances"
        txtAllowances.Size = New Size(167, 27)
        txtAllowances.TabIndex = 13
        ' 
        ' txtDeductions
        ' 
        txtDeductions.Font = New Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        txtDeductions.ForeColor = SystemColors.Highlight
        txtDeductions.Location = New Point(107, 313)
        txtDeductions.Name = "txtDeductions"
        txtDeductions.Size = New Size(167, 27)
        txtDeductions.TabIndex = 14
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.BackColor = Color.Transparent
        Label10.Font = New Font("Times New Roman", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label10.ForeColor = Color.Indigo
        Label10.Location = New Point(183, 348)
        Label10.Name = "Label10"
        Label10.Size = New Size(80, 17)
        Label10.TabIndex = 15
        Label10.Text = "Net Salary:"
        ' 
        ' txtNetSalary
        ' 
        txtNetSalary.BackColor = Color.LightGray
        txtNetSalary.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        txtNetSalary.Location = New Point(62, 371)
        txtNetSalary.Name = "txtNetSalary"
        txtNetSalary.Size = New Size(323, 29)
        txtNetSalary.TabIndex = 16
        txtNetSalary.TextAlign = HorizontalAlignment.Center
        ' 
        ' btnCalculate
        ' 
        btnCalculate.Font = New Font("Segoe UI", 9F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        btnCalculate.ForeColor = Color.DarkBlue
        btnCalculate.Location = New Point(40, 426)
        btnCalculate.Name = "btnCalculate"
        btnCalculate.Size = New Size(75, 23)
        btnCalculate.TabIndex = 17
        btnCalculate.Text = "Calculate"
        btnCalculate.UseVisualStyleBackColor = True
        ' 
        ' btnClear
        ' 
        btnClear.Font = New Font("Segoe UI", 9F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        btnClear.ForeColor = Color.DarkBlue
        btnClear.Location = New Point(251, 426)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(75, 23)
        btnClear.TabIndex = 18
        btnClear.Text = "Clear"
        btnClear.UseVisualStyleBackColor = True
        ' 
        ' btnPayslip
        ' 
        btnPayslip.Font = New Font("Segoe UI", 9F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        btnPayslip.ForeColor = Color.DarkBlue
        btnPayslip.Location = New Point(450, 426)
        btnPayslip.Name = "btnPayslip"
        btnPayslip.Size = New Size(113, 23)
        btnPayslip.TabIndex = 19
        btnPayslip.Text = "Generate Payslip"
        btnPayslip.UseVisualStyleBackColor = True
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.BackColor = Color.Transparent
        Label11.Font = New Font("Times New Roman", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label11.ForeColor = Color.Indigo
        Label11.Location = New Point(321, 265)
        Label11.Name = "Label11"
        Label11.Size = New Size(66, 17)
        Label11.TabIndex = 20
        Label11.Text = "Tax (%):"
        ' 
        ' Label12
        ' 
        Label12.AutoSize = True
        Label12.BackColor = Color.Transparent
        Label12.Font = New Font("Times New Roman", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label12.ForeColor = Color.Indigo
        Label12.Location = New Point(321, 299)
        Label12.Name = "Label12"
        Label12.Size = New Size(95, 17)
        Label12.TabIndex = 21
        Label12.Text = "Gross Salary:"
        ' 
        ' txtTax
        ' 
        txtTax.BackColor = Color.LightGray
        txtTax.Font = New Font("Segoe UI Semibold", 11.25F, FontStyle.Bold)
        txtTax.ForeColor = SystemColors.WindowText
        txtTax.Location = New Point(413, 260)
        txtTax.Name = "txtTax"
        txtTax.Size = New Size(166, 27)
        txtTax.TabIndex = 22
        ' 
        ' txtGross
        ' 
        txtGross.BackColor = Color.LightGray
        txtGross.Font = New Font("Segoe UI Semibold", 11.25F, FontStyle.Bold)
        txtGross.ForeColor = SystemColors.WindowText
        txtGross.Location = New Point(413, 294)
        txtGross.Name = "txtGross"
        txtGross.Size = New Size(166, 27)
        txtGross.TabIndex = 23
        ' 
        ' Label13
        ' 
        Label13.AutoSize = True
        Label13.BackColor = Color.Transparent
        Label13.Font = New Font("Times New Roman", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label13.ForeColor = Color.Indigo
        Label13.Location = New Point(457, 348)
        Label13.Name = "Label13"
        Label13.Size = New Size(53, 17)
        Label13.TabIndex = 24
        Label13.Text = "Grade:"
        ' 
        ' txtGrade
        ' 
        txtGrade.BackColor = Color.LightGray
        txtGrade.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        txtGrade.Location = New Point(435, 371)
        txtGrade.Name = "txtGrade"
        txtGrade.Size = New Size(95, 29)
        txtGrade.TabIndex = 25
        txtGrade.TextAlign = HorizontalAlignment.Center
        ' 
        ' PrintDocument1
        ' 
        ' 
        ' PrintPreviewDialog1
        ' 
        PrintPreviewDialog1.AutoScrollMargin = New Size(0, 0)
        PrintPreviewDialog1.AutoScrollMinSize = New Size(0, 0)
        PrintPreviewDialog1.ClientSize = New Size(400, 300)
        PrintPreviewDialog1.Enabled = True
        PrintPreviewDialog1.Icon = CType(resources.GetObject("PrintPreviewDialog1.Icon"), Icon)
        PrintPreviewDialog1.Name = "PrintPreviewDialog1"
        PrintPreviewDialog1.Visible = False
        ' 
        ' PrintDialog1
        ' 
        PrintDialog1.UseEXDialog = True
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.BackColor = Color.Transparent
        Label3.Font = New Font("Times New Roman", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label3.ForeColor = Color.DarkBlue
        Label3.Location = New Point(19, 144)
        Label3.Name = "Label3"
        Label3.Size = New Size(120, 17)
        Label3.TabIndex = 27
        Label3.Text = "Employee Name:"
        ' 
        ' txtEmpName
        ' 
        txtEmpName.Font = New Font("Segoe UI Semibold", 11.25F, FontStyle.Bold)
        txtEmpName.ForeColor = SystemColors.Highlight
        txtEmpName.Location = New Point(136, 139)
        txtEmpName.Name = "txtEmpName"
        txtEmpName.Size = New Size(251, 27)
        txtEmpName.TabIndex = 29
        ' 
        ' btnSearch
        ' 
        btnSearch.Font = New Font("Segoe UI", 9F, FontStyle.Bold Or FontStyle.Italic)
        btnSearch.ForeColor = Color.Navy
        btnSearch.Location = New Point(309, 107)
        btnSearch.Name = "btnSearch"
        btnSearch.Size = New Size(75, 23)
        btnSearch.TabIndex = 30
        btnSearch.Text = "Search"
        btnSearch.UseVisualStyleBackColor = True
        ' 
        ' PictureBox1
        ' 
        PictureBox1.BackColor = SystemColors.WindowText
        PictureBox1.BackgroundImageLayout = ImageLayout.Stretch
        PictureBox1.Location = New Point(408, 63)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(178, 190)
        PictureBox1.TabIndex = 31
        PictureBox1.TabStop = False
        ' 
        ' Button1
        ' 
        Button1.FlatAppearance.BorderSize = 0
        Button1.FlatStyle = FlatStyle.Flat
        Button1.Font = New Font("Segoe UI", 9F, FontStyle.Bold Or FontStyle.Italic)
        Button1.ForeColor = Color.Maroon
        Button1.Location = New Point(2, 0)
        Button1.Name = "Button1"
        Button1.Size = New Size(75, 23)
        Button1.TabIndex = 32
        Button1.Text = "<-- Back"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.AliceBlue
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(601, 478)
        Controls.Add(Button1)
        Controls.Add(PictureBox1)
        Controls.Add(btnSearch)
        Controls.Add(txtEmpName)
        Controls.Add(Label3)
        Controls.Add(txtGrade)
        Controls.Add(Label13)
        Controls.Add(txtGross)
        Controls.Add(txtTax)
        Controls.Add(Label12)
        Controls.Add(Label11)
        Controls.Add(btnPayslip)
        Controls.Add(btnClear)
        Controls.Add(btnCalculate)
        Controls.Add(txtNetSalary)
        Controls.Add(Label10)
        Controls.Add(txtDeductions)
        Controls.Add(txtAllowances)
        Controls.Add(txtBasic)
        Controls.Add(Label9)
        Controls.Add(Label8)
        Controls.Add(Label7)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(txtDepartment)
        Controls.Add(Label4)
        Controls.Add(txtEmpID)
        Controls.Add(Label2)
        Controls.Add(Label1)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        Name = "Form1"
        Text = "Form1"
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents txtEmpID As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents txtDepartment As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents txtBasic As TextBox
    Friend WithEvents txtAllowances As TextBox
    Friend WithEvents txtDeductions As TextBox
    Friend WithEvents Label10 As Label
    Friend WithEvents txtNetSalary As TextBox
    Friend WithEvents btnCalculate As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents btnPayslip As Button
    Friend WithEvents Label11 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents txtTax As TextBox
    Friend WithEvents txtGross As TextBox
    Friend WithEvents Label13 As Label
    Friend WithEvents txtGrade As TextBox
    Friend WithEvents PrintDocument1 As Printing.PrintDocument
    Friend WithEvents PrintPreviewDialog1 As PrintPreviewDialog
    Friend WithEvents PrintDialog1 As PrintDialog
    Friend WithEvents Label3 As Label
    Friend WithEvents txtEmpName As TextBox
    Friend WithEvents btnSearch As Button
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Button1 As Button

End Class
