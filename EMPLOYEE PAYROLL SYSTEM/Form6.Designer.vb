<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form6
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form6))
        txtEmail = New TextBox()
        Label3 = New Label()
        txtProfilePassword = New TextBox()
        Label11 = New Label()
        CheckBox4 = New CheckBox()
        CheckBox3 = New CheckBox()
        RadioButton2 = New RadioButton()
        RadioButton1 = New RadioButton()
        txtMobile = New TextBox()
        TextBox4 = New TextBox()
        Label9 = New Label()
        Label8 = New Label()
        Label7 = New Label()
        Label6 = New Label()
        btnUpdate = New Button()
        TextBox3 = New TextBox()
        Button2 = New Button()
        Button1 = New Button()
        PictureBox1 = New PictureBox()
        Label1 = New Label()
        txtNotes = New TextBox()
        btnSearch = New Button()
        Button3 = New Button()
        Label5 = New Label()
        Label2 = New Label()
        txtEmpID = New TextBox()
        Label10 = New Label()
        OpenFileDialog1 = New OpenFileDialog()
        PictureBox2 = New PictureBox()
        FlowLayoutPanel1 = New FlowLayoutPanel()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' txtEmail
        ' 
        txtEmail.Font = New Font("Segoe UI Semibold", 11.25F, FontStyle.Bold)
        txtEmail.Location = New Point(79, 99)
        txtEmail.Name = "txtEmail"
        txtEmail.Size = New Size(292, 27)
        txtEmail.TabIndex = 14
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Times New Roman", 11.25F, FontStyle.Bold)
        Label3.ForeColor = Color.Navy
        Label3.Location = New Point(26, 104)
        Label3.Name = "Label3"
        Label3.Size = New Size(50, 17)
        Label3.TabIndex = 12
        Label3.Text = "Email:"
        ' 
        ' txtProfilePassword
        ' 
        txtProfilePassword.Font = New Font("Segoe UI Semibold", 11.25F, FontStyle.Bold)
        txtProfilePassword.Location = New Point(182, 278)
        txtProfilePassword.Name = "txtProfilePassword"
        txtProfilePassword.Size = New Size(187, 27)
        txtProfilePassword.TabIndex = 43
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.Font = New Font("Times New Roman", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label11.ForeColor = Color.Navy
        Label11.Location = New Point(26, 283)
        Label11.Name = "Label11"
        Label11.Size = New Size(156, 17)
        Label11.TabIndex = 42
        Label11.Text = "Your Profile Password:"
        ' 
        ' CheckBox4
        ' 
        CheckBox4.AutoSize = True
        CheckBox4.Font = New Font("Arial Narrow", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        CheckBox4.ForeColor = Color.Indigo
        CheckBox4.Location = New Point(286, 244)
        CheckBox4.Name = "CheckBox4"
        CheckBox4.Size = New Size(75, 24)
        CheckBox4.TabIndex = 40
        CheckBox4.Text = "Married"
        CheckBox4.UseVisualStyleBackColor = True
        ' 
        ' CheckBox3
        ' 
        CheckBox3.AutoSize = True
        CheckBox3.Font = New Font("Arial Narrow", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        CheckBox3.ForeColor = Color.Indigo
        CheckBox3.Location = New Point(141, 244)
        CheckBox3.Name = "CheckBox3"
        CheckBox3.Size = New Size(67, 24)
        CheckBox3.TabIndex = 39
        CheckBox3.Text = "Single"
        CheckBox3.UseVisualStyleBackColor = True
        ' 
        ' RadioButton2
        ' 
        RadioButton2.AutoSize = True
        RadioButton2.Font = New Font("Arial Narrow", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        RadioButton2.ForeColor = Color.Indigo
        RadioButton2.Location = New Point(300, 132)
        RadioButton2.Name = "RadioButton2"
        RadioButton2.Size = New Size(44, 24)
        RadioButton2.TabIndex = 38
        RadioButton2.TabStop = True
        RadioButton2.Text = "No"
        RadioButton2.UseVisualStyleBackColor = True
        ' 
        ' RadioButton1
        ' 
        RadioButton1.AutoSize = True
        RadioButton1.Font = New Font("Arial Narrow", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        RadioButton1.ForeColor = Color.Indigo
        RadioButton1.Location = New Point(187, 132)
        RadioButton1.Name = "RadioButton1"
        RadioButton1.Size = New Size(49, 24)
        RadioButton1.TabIndex = 37
        RadioButton1.TabStop = True
        RadioButton1.Text = "Yes"
        RadioButton1.UseVisualStyleBackColor = True
        ' 
        ' txtMobile
        ' 
        txtMobile.Font = New Font("Segoe UI Semibold", 11.25F, FontStyle.Bold)
        txtMobile.Location = New Point(141, 210)
        txtMobile.Name = "txtMobile"
        txtMobile.Size = New Size(228, 27)
        txtMobile.TabIndex = 36
        ' 
        ' TextBox4
        ' 
        TextBox4.Font = New Font("Segoe UI Semibold", 11.25F, FontStyle.Bold)
        TextBox4.Location = New Point(93, 171)
        TextBox4.Name = "TextBox4"
        TextBox4.Size = New Size(276, 27)
        TextBox4.TabIndex = 35
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Font = New Font("Times New Roman", 11.25F, FontStyle.Bold)
        Label9.ForeColor = Color.Navy
        Label9.Location = New Point(26, 247)
        Label9.Name = "Label9"
        Label9.Size = New Size(105, 17)
        Label9.TabIndex = 34
        Label9.Text = "Marital Status:"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Times New Roman", 11.25F, FontStyle.Bold)
        Label8.ForeColor = Color.Navy
        Label8.Location = New Point(26, 215)
        Label8.Name = "Label8"
        Label8.Size = New Size(117, 17)
        Label8.TabIndex = 33
        Label8.Text = "Mobile Number:"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Times New Roman", 11.25F, FontStyle.Bold)
        Label7.ForeColor = Color.Navy
        Label7.Location = New Point(26, 176)
        Label7.Name = "Label7"
        Label7.Size = New Size(68, 17)
        Label7.TabIndex = 32
        Label7.Text = "Address:"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Times New Roman", 11.25F, FontStyle.Bold)
        Label6.ForeColor = Color.Navy
        Label6.Location = New Point(26, 136)
        Label6.Name = "Label6"
        Label6.Size = New Size(155, 17)
        Label6.TabIndex = 31
        Label6.Text = "Physically Challenged:"
        ' 
        ' btnUpdate
        ' 
        btnUpdate.BackColor = Color.LightSlateGray
        btnUpdate.FlatStyle = FlatStyle.Popup
        btnUpdate.Font = New Font("Segoe UI", 9F, FontStyle.Bold Or FontStyle.Italic)
        btnUpdate.ForeColor = Color.White
        btnUpdate.Location = New Point(247, 316)
        btnUpdate.Name = "btnUpdate"
        btnUpdate.Size = New Size(75, 23)
        btnUpdate.TabIndex = 48
        btnUpdate.Text = "Update"
        btnUpdate.UseVisualStyleBackColor = False
        ' 
        ' TextBox3
        ' 
        TextBox3.BackColor = Color.LightGray
        TextBox3.Font = New Font("Segoe UI Semibold", 11.25F, FontStyle.Bold)
        TextBox3.Location = New Point(393, 258)
        TextBox3.Name = "TextBox3"
        TextBox3.Size = New Size(196, 27)
        TextBox3.TabIndex = 47
        ' 
        ' Button2
        ' 
        Button2.BackColor = Color.SteelBlue
        Button2.FlatStyle = FlatStyle.Popup
        Button2.Font = New Font("Segoe UI", 9F, FontStyle.Bold Or FontStyle.Italic)
        Button2.ForeColor = Color.White
        Button2.Location = New Point(503, 288)
        Button2.Name = "Button2"
        Button2.Size = New Size(75, 23)
        Button2.TabIndex = 46
        Button2.Text = "Upload"
        Button2.UseVisualStyleBackColor = False
        ' 
        ' Button1
        ' 
        Button1.BackColor = Color.SteelBlue
        Button1.FlatStyle = FlatStyle.Popup
        Button1.Font = New Font("Segoe UI", 9F, FontStyle.Bold Or FontStyle.Italic)
        Button1.ForeColor = Color.White
        Button1.Location = New Point(400, 288)
        Button1.Name = "Button1"
        Button1.Size = New Size(75, 23)
        Button1.TabIndex = 45
        Button1.Text = "Browse"
        Button1.UseVisualStyleBackColor = False
        ' 
        ' PictureBox1
        ' 
        PictureBox1.BackColor = SystemColors.WindowText
        PictureBox1.BackgroundImageLayout = ImageLayout.Stretch
        PictureBox1.Location = New Point(400, 41)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(178, 211)
        PictureBox1.TabIndex = 44
        PictureBox1.TabStop = False
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Imprint MT Shadow", 24F, FontStyle.Bold Or FontStyle.Italic)
        Label1.ForeColor = Color.MidnightBlue
        Label1.Location = New Point(102, 3)
        Label1.Name = "Label1"
        Label1.Size = New Size(388, 38)
        Label1.TabIndex = 49
        Label1.Text = "Update Your Information"
        Label1.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' txtNotes
        ' 
        txtNotes.Location = New Point(71, 357)
        txtNotes.Multiline = True
        txtNotes.Name = "txtNotes"
        txtNotes.Size = New Size(211, 109)
        txtNotes.TabIndex = 50
        ' 
        ' btnSearch
        ' 
        btnSearch.Font = New Font("Segoe UI", 9F, FontStyle.Bold Or FontStyle.Italic)
        btnSearch.ForeColor = Color.Navy
        btnSearch.Location = New Point(328, 332)
        btnSearch.Name = "btnSearch"
        btnSearch.Size = New Size(89, 23)
        btnSearch.TabIndex = 52
        btnSearch.Text = "Search Notes"
        btnSearch.UseVisualStyleBackColor = True
        ' 
        ' Button3
        ' 
        Button3.Font = New Font("Segoe UI", 9F, FontStyle.Bold Or FontStyle.Italic)
        Button3.ForeColor = Color.Navy
        Button3.Location = New Point(3, 402)
        Button3.Name = "Button3"
        Button3.Size = New Size(64, 23)
        Button3.TabIndex = 53
        Button3.Text = "Save"
        Button3.UseVisualStyleBackColor = True
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.BackColor = Color.Transparent
        Label5.Font = New Font("Arial Black", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label5.ForeColor = Color.Navy
        Label5.Location = New Point(12, 330)
        Label5.Name = "Label5"
        Label5.Size = New Size(113, 23)
        Label5.TabIndex = 54
        Label5.Text = "Write Notes"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = Color.Transparent
        Label2.Font = New Font("Arial Black", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = Color.Navy
        Label2.Location = New Point(479, 330)
        Label2.Name = "Label2"
        Label2.Size = New Size(110, 23)
        Label2.TabIndex = 55
        Label2.Text = "View Notes"
        ' 
        ' txtEmpID
        ' 
        txtEmpID.Font = New Font("Segoe UI Semibold", 11.25F, FontStyle.Bold)
        txtEmpID.Location = New Point(129, 57)
        txtEmpID.Name = "txtEmpID"
        txtEmpID.ReadOnly = True
        txtEmpID.Size = New Size(246, 27)
        txtEmpID.TabIndex = 57
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Font = New Font("Times New Roman", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label10.ForeColor = Color.Navy
        Label10.Location = New Point(32, 63)
        Label10.Name = "Label10"
        Label10.Size = New Size(99, 17)
        Label10.TabIndex = 56
        Label10.Text = "Employee ID:"
        ' 
        ' OpenFileDialog1
        ' 
        OpenFileDialog1.FileName = "OpenFileDialog1"
        ' 
        ' PictureBox2
        ' 
        PictureBox2.BackColor = Color.White
        PictureBox2.BackgroundImage = CType(resources.GetObject("PictureBox2.BackgroundImage"), Image)
        PictureBox2.BackgroundImageLayout = ImageLayout.Stretch
        PictureBox2.Location = New Point(3, 3)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(36, 34)
        PictureBox2.TabIndex = 58
        PictureBox2.TabStop = False
        ' 
        ' FlowLayoutPanel1
        ' 
        FlowLayoutPanel1.AutoScroll = True
        FlowLayoutPanel1.BackColor = Color.Gainsboro
        FlowLayoutPanel1.FlowDirection = FlowDirection.TopDown
        FlowLayoutPanel1.Location = New Point(300, 358)
        FlowLayoutPanel1.Name = "FlowLayoutPanel1"
        FlowLayoutPanel1.Size = New Size(289, 110)
        FlowLayoutPanel1.TabIndex = 60
        FlowLayoutPanel1.WrapContents = False
        ' 
        ' Form6
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.AliceBlue
        ClientSize = New Size(601, 478)
        Controls.Add(FlowLayoutPanel1)
        Controls.Add(PictureBox2)
        Controls.Add(txtEmpID)
        Controls.Add(Label10)
        Controls.Add(Label2)
        Controls.Add(Label5)
        Controls.Add(Button3)
        Controls.Add(btnSearch)
        Controls.Add(txtNotes)
        Controls.Add(Label1)
        Controls.Add(btnUpdate)
        Controls.Add(TextBox3)
        Controls.Add(Button2)
        Controls.Add(Button1)
        Controls.Add(PictureBox1)
        Controls.Add(txtProfilePassword)
        Controls.Add(Label11)
        Controls.Add(CheckBox4)
        Controls.Add(CheckBox3)
        Controls.Add(RadioButton2)
        Controls.Add(RadioButton1)
        Controls.Add(txtMobile)
        Controls.Add(TextBox4)
        Controls.Add(Label9)
        Controls.Add(Label8)
        Controls.Add(Label7)
        Controls.Add(Label6)
        Controls.Add(txtEmail)
        Controls.Add(Label3)
        Name = "Form6"
        Text = "Form6"
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents txtEmail As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents txtProfilePassword As TextBox
    Friend WithEvents Label11 As Label
    Friend WithEvents CheckBox4 As CheckBox
    Friend WithEvents CheckBox3 As CheckBox
    Friend WithEvents RadioButton2 As RadioButton
    Friend WithEvents RadioButton1 As RadioButton
    Friend WithEvents txtMobile As TextBox
    Friend WithEvents TextBox4 As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents btnUpdate As Button
    Friend WithEvents TextBox3 As TextBox
    Friend WithEvents Button2 As Button
    Friend WithEvents Button1 As Button
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Label1 As Label
    Friend WithEvents txtNotes As TextBox
    Friend WithEvents btnSearch As Button
    Friend WithEvents Button3 As Button
    Friend WithEvents Label5 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents txtEmpID As TextBox
    Friend WithEvents Label10 As Label
    Friend WithEvents OpenFileDialog1 As OpenFileDialog
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents FlowLayoutPanel1 As FlowLayoutPanel
End Class
