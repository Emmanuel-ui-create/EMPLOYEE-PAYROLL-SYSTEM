<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form7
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form7))
        txtMessage = New TextBox()
        btnSubmit = New Button()
        Label2 = New Label()
        txtEmpID = New TextBox()
        Label3 = New Label()
        txtName = New TextBox()
        PictureBox2 = New PictureBox()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' txtMessage
        ' 
        txtMessage.BackColor = Color.WhiteSmoke
        txtMessage.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        txtMessage.Location = New Point(35, 98)
        txtMessage.Multiline = True
        txtMessage.Name = "txtMessage"
        txtMessage.Size = New Size(535, 315)
        txtMessage.TabIndex = 0
        ' 
        ' btnSubmit
        ' 
        btnSubmit.BackColor = Color.AliceBlue
        btnSubmit.FlatAppearance.BorderColor = Color.Navy
        btnSubmit.Font = New Font("Segoe UI", 9F, FontStyle.Bold Or FontStyle.Italic)
        btnSubmit.ForeColor = Color.Navy
        btnSubmit.Location = New Point(263, 431)
        btnSubmit.Name = "btnSubmit"
        btnSubmit.Size = New Size(75, 23)
        btnSubmit.TabIndex = 32
        btnSubmit.Text = "Submit"
        btnSubmit.UseVisualStyleBackColor = False
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = Color.Transparent
        Label2.Font = New Font("Times New Roman", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = Color.DarkBlue
        Label2.Location = New Point(101, 56)
        Label2.Name = "Label2"
        Label2.Size = New Size(99, 17)
        Label2.TabIndex = 30
        Label2.Text = "Employee ID:"
        ' 
        ' txtEmpID
        ' 
        txtEmpID.Font = New Font("Segoe UI Semibold", 11.25F, FontStyle.Bold)
        txtEmpID.ForeColor = SystemColors.Highlight
        txtEmpID.Location = New Point(218, 52)
        txtEmpID.Name = "txtEmpID"
        txtEmpID.Size = New Size(251, 27)
        txtEmpID.TabIndex = 31
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.BackColor = Color.Transparent
        Label3.Font = New Font("Times New Roman", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label3.ForeColor = Color.DarkBlue
        Label3.Location = New Point(101, 24)
        Label3.Name = "Label3"
        Label3.Size = New Size(120, 17)
        Label3.TabIndex = 34
        Label3.Text = "Employee Name:"
        ' 
        ' txtName
        ' 
        txtName.Font = New Font("Segoe UI Semibold", 11.25F, FontStyle.Bold)
        txtName.ForeColor = SystemColors.Highlight
        txtName.Location = New Point(218, 19)
        txtName.Name = "txtName"
        txtName.Size = New Size(251, 27)
        txtName.TabIndex = 35
        ' 
        ' PictureBox2
        ' 
        PictureBox2.BackColor = Color.White
        PictureBox2.BackgroundImage = CType(resources.GetObject("PictureBox2.BackgroundImage"), Image)
        PictureBox2.BackgroundImageLayout = ImageLayout.Stretch
        PictureBox2.Location = New Point(5, 5)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(36, 34)
        PictureBox2.TabIndex = 35
        PictureBox2.TabStop = False
        ' 
        ' Form7
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.AliceBlue
        ClientSize = New Size(601, 478)
        Controls.Add(PictureBox2)
        Controls.Add(txtName)
        Controls.Add(btnSubmit)
        Controls.Add(Label3)
        Controls.Add(txtMessage)
        Controls.Add(txtEmpID)
        Controls.Add(Label2)
        MaximizeBox = False
        Name = "Form7"
        Text = "Form7"
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents txtMessage As TextBox
    Friend WithEvents btnSubmit As Button
    Friend WithEvents Label2 As Label
    Friend WithEvents txtEmpID As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents txtName As TextBox
    Friend WithEvents PictureBox2 As PictureBox
End Class
