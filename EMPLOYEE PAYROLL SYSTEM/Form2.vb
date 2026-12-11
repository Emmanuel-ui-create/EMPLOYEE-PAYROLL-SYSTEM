Imports System.IO
Imports System.Windows.Forms.VisualStyles.VisualStyleElement.Button
Imports Microsoft.Data.Sqlite
Public Class Form2
    Dim selectedImagePath As String = ""
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Try
            ' VALIDATION 
            If selectedImagePath = "" Then
                MessageBox.Show("Please select an image first")
                Exit Sub
            End If

            If TextBox6.Text = "" Or TextBox1.Text = "" Or ComboBox1.Text = "" Then
                MessageBox.Show("Please fill all required fields")
                Exit Sub
            End If

            ' IMAGE FOLDER 
            Dim folderPath As String = Application.StartupPath & "\Images\"

            If Not Directory.Exists(folderPath) Then
                Directory.CreateDirectory(folderPath)
            End If

            Dim newFileName As String =
            TextBox6.Text.Trim().Replace("/", "_").Replace("\", "_").Replace(":", "_") & "_" &
            TextBox1.Text.Trim().Replace("/", "_").Replace("\", "_").Replace(":", "_") &
            Path.GetExtension(selectedImagePath)


            Dim finalPath As String = TextBox3.Text.Trim()
            If File.Exists(finalPath) Then
                File.Delete(finalPath)
            End If

            File.Copy(selectedImagePath, finalPath)

            ' DATABASE 
            Dim connectionString As String = "Data Source=" & Application.StartupPath & "\Employees.db"

            Using conn As New SqliteConnection(connectionString)
                conn.Open()

                Dim cmd As SqliteCommand = conn.CreateCommand()
                cmd.CommandText =
            "INSERT INTO Employees 
            (EmployeeID, Name, Department, Gender, Email, Mobile, Address, MaritalStatus, PhysicallyChallenged, ImagePath, BasicSalary, Allowances, Deductions, Password)
            VALUES (@id, @name, @dept, @gender, @email, @mobile, @address, @marital, @phys, @img, @basic, @allowance, @deductions, @pass)"

                cmd.Parameters.AddWithValue("@id", TextBox6.Text.Trim())
                cmd.Parameters.AddWithValue("@name", TextBox1.Text.Trim())
                cmd.Parameters.AddWithValue("@dept", ComboBox1.Text)

                Dim gender As String = If(CheckBox1.Checked, "Male",
                                 If(CheckBox2.Checked, "Female", ""))
                cmd.Parameters.AddWithValue("@gender", gender)

                cmd.Parameters.AddWithValue("@email", TextBox2.Text)
                cmd.Parameters.AddWithValue("@mobile", TextBox5.Text)
                cmd.Parameters.AddWithValue("@address", TextBox4.Text)
                cmd.Parameters.AddWithValue("@pass", txtProfilePassword.Text.Trim())

                Dim maritalStatus As String = If(CheckBox3.Checked, "Single",
                                        If(CheckBox4.Checked, "Married", ""))
                cmd.Parameters.AddWithValue("@marital", maritalStatus)

                Dim phys As String = If(RadioButton1.Checked, "Yes", "No")
                cmd.Parameters.AddWithValue("@phys", phys)

                cmd.Parameters.AddWithValue("@img", finalPath)

                cmd.Parameters.AddWithValue("@basic", 0)
                cmd.Parameters.AddWithValue("@allowance", 0)
                cmd.Parameters.AddWithValue("@deductions", 0)

                cmd.ExecuteNonQuery()
            End Using

            MessageBox.Show("Employee saved successfully!")

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        End Try


    End Sub

    Private Sub CheckBox1_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox1.CheckedChanged

    End Sub

    Private Sub CheckBox2_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox2.CheckedChanged

    End Sub

    Private Sub CheckBox3_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox3.CheckedChanged

    End Sub

    Private Sub CheckBox4_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox4.CheckedChanged

    End Sub

    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load


        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        ComboBox1.Items.Clear()

        ComboBox1.Items.Add("Human Resources")
        ComboBox1.Items.Add("Finance")
        ComboBox1.Items.Add("IT")
        ComboBox1.Items.Add("Marketing")
        ComboBox1.Items.Add("Administration")
        ComboBox1.Items.Add("Sales")

        'Create database and table
        Dim connectionString As String = "Data Source=" & Application.StartupPath & "\Employees.db"

        Using connection As New SqliteConnection(connectionString)
            connection.Open()

            Dim cmd As SqliteCommand = connection.CreateCommand()
            cmd.CommandText =
        "CREATE TABLE IF NOT EXISTS Employees (
            EmployeeID TEXT,
            Name TEXT,
            Department TEXT,
            Gender TEXT,
            Email TEXT,
            Mobile TEXT,
            Address TEXT,
            MaritalStatus TEXT,
            PhysicallyChallenged TEXT,
            ImagePath TEXT
        );"

            cmd.ExecuteNonQuery()
        End Using

        Using conn As New SqliteConnection(connectionString)
            conn.Open()

            Try
                Dim cmd As New SqliteCommand("
        ALTER TABLE Employees ADD COLUMN Password TEXT;
        ", conn)

                cmd.ExecuteNonQuery()
            Catch ex As Exception
                ' Ignore errors if columns already exist
            End Try

        End Using
    End Sub

    Private Sub RadioButton1_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton1.CheckedChanged

    End Sub

    Private Sub RadioButton2_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton2.CheckedChanged

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim ofd As New OpenFileDialog()
        ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png"

        If ofd.ShowDialog() = DialogResult.OK Then

            'Original file path
            selectedImagePath = ofd.FileName

            'Display image in PictureBox
            PictureBox1.Image = Image.FromFile(selectedImagePath)

            'Rename internally (DO NOT display)
            Dim newFileName As String = TextBox1.Text.Trim() & Path.GetExtension(selectedImagePath)

        End If
    End Sub

    Private Sub TextBox3_TextChanged(sender As Object, e As EventArgs) Handles TextBox3.TextChanged

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        If selectedImagePath = "" Then
            MessageBox.Show("Please select an image first")
            Exit Sub
        End If

        Dim folderPath As String = Application.StartupPath & "\Images\"

        If Not Directory.Exists(folderPath) Then
            Directory.CreateDirectory(folderPath)
        End If

        'Create default new filename (editable)
        Dim newFileName As String =
            TextBox6.Text.Trim() & "_" &
            TextBox1.Text.Trim() &
            Path.GetExtension(selectedImagePath)

        Dim finalPath As String = Path.Combine(folderPath, newFileName)

        'SHOW PATH IN TEXTBOX3 (so user can edit it)
        TextBox3.Text = finalPath
    End Sub

    Private Sub PictureBox2_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click
        Form3.Show()
        Me.Close()
    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click

    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub
End Class