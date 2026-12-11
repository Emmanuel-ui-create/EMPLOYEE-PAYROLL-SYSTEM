<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form2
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form2))
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        Label6 = New Label()
        Label7 = New Label()
        Label8 = New Label()
        Label9 = New Label()
        TextBox1 = New TextBox()
        TextBox2 = New TextBox()
        ComboBox1 = New ComboBox()
        CheckBox1 = New CheckBox()
        CheckBox2 = New CheckBox()
        TextBox4 = New TextBox()
        TextBox5 = New TextBox()
        RadioButton1 = New RadioButton()
        RadioButton2 = New RadioButton()
        CheckBox3 = New CheckBox()
        CheckBox4 = New CheckBox()
        OpenFileDialog1 = New OpenFileDialog()
        PictureBox1 = New PictureBox()
        Button1 = New Button()
        TextBox3 = New TextBox()
        Button3 = New Button()
        PictureBox2 = New PictureBox()
        Label10 = New Label()
        TextBox6 = New TextBox()
        Button2 = New Button()
        Label11 = New Label()
        txtProfilePassword = New TextBox()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Imprint MT Shadow", 24F, FontStyle.Bold Or FontStyle.Italic)
        Label1.ForeColor = Color.MidnightBlue
        Label1.Location = New Point(81, 23)
        Label1.Name = "Label1"
        Label1.Size = New Size(439, 38)
        Label1.TabIndex = 0
        Label1.Text = "Employee Registration Form"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Times New Roman", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = Color.Navy
        Label2.Location = New Point(39, 120)
        Label2.Name = "Label2"
        Label2.Size = New Size(120, 17)
        Label2.TabIndex = 1
        Label2.Text = "Employee Name:"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Times New Roman", 11.25F, FontStyle.Bold)
        Label3.ForeColor = Color.Navy
        Label3.Location = New Point(39, 166)
        Label3.Name = "Label3"
        Label3.Size = New Size(50, 17)
        Label3.TabIndex = 2
        Label3.Text = "Email:"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Times New Roman", 11.25F, FontStyle.Bold)
        Label4.ForeColor = Color.Navy
        Label4.Location = New Point(39, 209)
        Label4.Name = "Label4"
        Label4.Size = New Size(91, 17)
        Label4.TabIndex = 3
        Label4.Text = "Department:"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Times New Roman", 11.25F, FontStyle.Bold)
        Label5.ForeColor = Color.Navy
        Label5.Location = New Point(39, 249)
        Label5.Name = "Label5"
        Label5.Size = New Size(62, 17)
        Label5.TabIndex = 4
        Label5.Text = "Gender:"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Times New Roman", 11.25F, FontStyle.Bold)
        Label6.ForeColor = Color.Navy
        Label6.Location = New Point(39, 292)
        Label6.Name = "Label6"
        Label6.Size = New Size(155, 17)
        Label6.TabIndex = 5
        Label6.Text = "Physically Challenged:"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Times New Roman", 11.25F, FontStyle.Bold)
        Label7.ForeColor = Color.Navy
        Label7.Location = New Point(39, 338)
        Label7.Name = "Label7"
        Label7.Size = New Size(68, 17)
        Label7.TabIndex = 6
        Label7.Text = "Address:"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Times New Roman", 11.25F, FontStyle.Bold)
        Label8.ForeColor = Color.Navy
        Label8.Location = New Point(39, 381)
        Label8.Name = "Label8"
        Label8.Size = New Size(117, 17)
        Label8.TabIndex = 7
        Label8.Text = "Mobile Number:"
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Font = New Font("Times New Roman", 11.25F, FontStyle.Bold)
        Label9.ForeColor = Color.Navy
        Label9.Location = New Point(39, 421)
        Label9.Name = "Label9"
        Label9.Size = New Size(105, 17)
        Label9.TabIndex = 8
        Label9.Text = "Marital Status:"
        ' 
        ' TextBox1
        ' 
        TextBox1.Font = New Font("Segoe UI Semibold", 11.25F, FontStyle.Bold)
        TextBox1.Location = New Point(160, 119)
        TextBox1.Name = "TextBox1"
        TextBox1.Size = New Size(222, 27)
        TextBox1.TabIndex = 9
        ' 
        ' TextBox2
        ' 
        TextBox2.Font = New Font("Segoe UI Semibold", 11.25F, FontStyle.Bold)
        TextBox2.Location = New Point(90, 165)
        TextBox2.Name = "TextBox2"
        TextBox2.Size = New Size(292, 27)
        TextBox2.TabIndex = 10
        ' 
        ' ComboBox1
        ' 
        ComboBox1.Font = New Font("Segoe UI Semibold", 11.25F, FontStyle.Bold)
        ComboBox1.FormattingEnabled = True
        ComboBox1.Location = New Point(132, 208)
        ComboBox1.Name = "ComboBox1"
        ComboBox1.Size = New Size(250, 28)
        ComboBox1.TabIndex = 11
        ' 
        ' CheckBox1
        ' 
        CheckBox1.AutoSize = True
        CheckBox1.Font = New Font("Arial Narrow", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        CheckBox1.ForeColor = Color.Indigo
        CheckBox1.Location = New Point(154, 246)
        CheckBox1.Name = "CheckBox1"
        CheckBox1.Size = New Size(57, 24)
        CheckBox1.TabIndex = 12
        CheckBox1.Text = "Male"
        CheckBox1.UseVisualStyleBackColor = True
        ' 
        ' CheckBox2
        ' 
        CheckBox2.AutoSize = True
        CheckBox2.Font = New Font("Arial Narrow", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        CheckBox2.ForeColor = Color.Indigo
        CheckBox2.Location = New Point(310, 246)
        CheckBox2.Name = "CheckBox2"
        CheckBox2.Size = New Size(72, 24)
        CheckBox2.TabIndex = 13
        CheckBox2.Text = "Female"
        CheckBox2.UseVisualStyleBackColor = True
        ' 
        ' TextBox4
        ' 
        TextBox4.Font = New Font("Segoe UI Semibold", 11.25F, FontStyle.Bold)
        TextBox4.Location = New Point(106, 337)
        TextBox4.Name = "TextBox4"
        TextBox4.Size = New Size(276, 27)
        TextBox4.TabIndex = 15
        ' 
        ' TextBox5
        ' 
        TextBox5.Font = New Font("Segoe UI Semibold", 11.25F, FontStyle.Bold)
        TextBox5.Location = New Point(154, 379)
        TextBox5.Name = "TextBox5"
        TextBox5.Size = New Size(228, 27)
        TextBox5.TabIndex = 16
        ' 
        ' RadioButton1
        ' 
        RadioButton1.AutoSize = True
        RadioButton1.Font = New Font("Arial Narrow", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        RadioButton1.ForeColor = Color.Indigo
        RadioButton1.Location = New Point(200, 289)
        RadioButton1.Name = "RadioButton1"
        RadioButton1.Size = New Size(49, 24)
        RadioButton1.TabIndex = 17
        RadioButton1.TabStop = True
        RadioButton1.Text = "Yes"
        RadioButton1.UseVisualStyleBackColor = True
        ' 
        ' RadioButton2
        ' 
        RadioButton2.AutoSize = True
        RadioButton2.Font = New Font("Arial Narrow", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        RadioButton2.ForeColor = Color.Indigo
        RadioButton2.Location = New Point(310, 288)
        RadioButton2.Name = "RadioButton2"
        RadioButton2.Size = New Size(44, 24)
        RadioButton2.TabIndex = 18
        RadioButton2.TabStop = True
        RadioButton2.Text = "No"
        RadioButton2.UseVisualStyleBackColor = True
        ' 
        ' CheckBox3
        ' 
        CheckBox3.AutoSize = True
        CheckBox3.Font = New Font("Arial Narrow", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        CheckBox3.ForeColor = Color.Indigo
        CheckBox3.Location = New Point(160, 414)
        CheckBox3.Name = "CheckBox3"
        CheckBox3.Size = New Size(67, 24)
        CheckBox3.TabIndex = 19
        CheckBox3.Text = "Single"
        CheckBox3.UseVisualStyleBackColor = True
        ' 
        ' CheckBox4
        ' 
        CheckBox4.AutoSize = True
        CheckBox4.Font = New Font("Arial Narrow", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        CheckBox4.ForeColor = Color.Indigo
        CheckBox4.Location = New Point(297, 414)
        CheckBox4.Name = "CheckBox4"
        CheckBox4.Size = New Size(75, 24)
        CheckBox4.TabIndex = 20
        CheckBox4.Text = "Married"
        CheckBox4.UseVisualStyleBackColor = True
        ' 
        ' OpenFileDialog1
        ' 
        OpenFileDialog1.FileName = "OpenFileDialog1"
        ' 
        ' PictureBox1
        ' 
        PictureBox1.BackColor = SystemColors.WindowText
        PictureBox1.BackgroundImageLayout = ImageLayout.Stretch
        PictureBox1.Location = New Point(393, 84)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(178, 211)
        PictureBox1.TabIndex = 21
        PictureBox1.TabStop = False
        ' 
        ' Button1
        ' 
        Button1.BackColor = Color.SteelBlue
        Button1.FlatStyle = FlatStyle.Popup
        Button1.Font = New Font("Segoe UI", 9F, FontStyle.Bold Or FontStyle.Italic)
        Button1.ForeColor = Color.White
        Button1.Location = New Point(393, 331)
        Button1.Name = "Button1"
        Button1.Size = New Size(75, 23)
        Button1.TabIndex = 22
        Button1.Text = "Browse"
        Button1.UseVisualStyleBackColor = False
        ' 
        ' TextBox3
        ' 
        TextBox3.BackColor = Color.LightGray
        TextBox3.Font = New Font("Segoe UI Semibold", 11.25F, FontStyle.Bold)
        TextBox3.Location = New Point(386, 301)
        TextBox3.Name = "TextBox3"
        TextBox3.Size = New Size(196, 27)
        TextBox3.TabIndex = 24
        ' 
        ' Button3
        ' 
        Button3.BackColor = Color.LightSlateGray
        Button3.FlatStyle = FlatStyle.Popup
        Button3.Font = New Font("Segoe UI", 9F, FontStyle.Bold Or FontStyle.Italic)
        Button3.ForeColor = Color.White
        Button3.Location = New Point(446, 408)
        Button3.Name = "Button3"
        Button3.Size = New Size(75, 23)
        Button3.TabIndex = 25
        Button3.Text = "Save"
        Button3.UseVisualStyleBackColor = False
        ' 
        ' PictureBox2
        ' 
        PictureBox2.BackColor = Color.White
        PictureBox2.BackgroundImage = CType(resources.GetObject("PictureBox2.BackgroundImage"), Image)
        PictureBox2.BackgroundImageLayout = ImageLayout.Stretch
        PictureBox2.Location = New Point(3, 3)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(36, 34)
        PictureBox2.TabIndex = 26
        PictureBox2.TabStop = False
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Font = New Font("Times New Roman", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label10.ForeColor = Color.Navy
        Label10.Location = New Point(39, 85)
        Label10.Name = "Label10"
        Label10.Size = New Size(99, 17)
        Label10.TabIndex = 27
        Label10.Text = "Employee ID:"
        ' 
        ' TextBox6
        ' 
        TextBox6.Font = New Font("Segoe UI Semibold", 11.25F, FontStyle.Bold)
        TextBox6.Location = New Point(136, 79)
        TextBox6.Name = "TextBox6"
        TextBox6.Size = New Size(246, 27)
        TextBox6.TabIndex = 28
        ' 
        ' Button2
        ' 
        Button2.BackColor = Color.SteelBlue
        Button2.FlatStyle = FlatStyle.Popup
        Button2.Font = New Font("Segoe UI", 9F, FontStyle.Bold Or FontStyle.Italic)
        Button2.ForeColor = Color.White
        Button2.Location = New Point(496, 331)
        Button2.Name = "Button2"
        Button2.Size = New Size(75, 23)
        Button2.TabIndex = 23
        Button2.Text = "Upload"
        Button2.UseVisualStyleBackColor = False
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.Font = New Font("Times New Roman", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label11.ForeColor = Color.Navy
        Label11.Location = New Point(39, 452)
        Label11.Name = "Label11"
        Label11.Size = New Size(156, 17)
        Label11.TabIndex = 29
        Label11.Text = "Your Profile Password:"
        ' 
        ' txtProfilePassword
        ' 
        txtProfilePassword.Font = New Font("Segoe UI Semibold", 11.25F, FontStyle.Bold)
        txtProfilePassword.Location = New Point(195, 448)
        txtProfilePassword.Name = "txtProfilePassword"
        txtProfilePassword.Size = New Size(187, 27)
        txtProfilePassword.TabIndex = 30
        ' 
        ' Form2
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.AliceBlue
        ClientSize = New Size(601, 491)
        Controls.Add(txtProfilePassword)
        Controls.Add(Label11)
        Controls.Add(TextBox6)
        Controls.Add(Label10)
        Controls.Add(PictureBox2)
        Controls.Add(Button3)
        Controls.Add(TextBox3)
        Controls.Add(Button2)
        Controls.Add(Button1)
        Controls.Add(PictureBox1)
        Controls.Add(CheckBox4)
        Controls.Add(CheckBox3)
        Controls.Add(RadioButton2)
        Controls.Add(RadioButton1)
        Controls.Add(TextBox5)
        Controls.Add(TextBox4)
        Controls.Add(CheckBox2)
        Controls.Add(CheckBox1)
        Controls.Add(ComboBox1)
        Controls.Add(TextBox2)
        Controls.Add(TextBox1)
        Controls.Add(Label9)
        Controls.Add(Label8)
        Controls.Add(Label7)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        Name = "Form2"
        Text = "Registration Form"
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents TextBox2 As TextBox
    Friend WithEvents ComboBox1 As ComboBox
    Friend WithEvents CheckBox1 As CheckBox
    Friend WithEvents CheckBox2 As CheckBox
    Friend WithEvents TextBox4 As TextBox
    Friend WithEvents TextBox5 As TextBox
    Friend WithEvents RadioButton1 As RadioButton
    Friend WithEvents RadioButton2 As RadioButton
    Friend WithEvents CheckBox3 As CheckBox
    Friend WithEvents CheckBox4 As CheckBox
    Friend WithEvents OpenFileDialog1 As OpenFileDialog
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Button1 As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents TextBox3 As TextBox
    Friend WithEvents Button3 As Button
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents Label10 As Label
    Friend WithEvents TextBox6 As TextBox
    Friend WithEvents Label11 As Label
    Friend WithEvents txtProfilePassword As TextBox
End Class
