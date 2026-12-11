Imports System.IO
Imports Microsoft.Data.Sqlite

Public Class Form6

    Dim selectedImagePath As String = ""
    Dim savedImagePath As String = ""

    Private Sub Form6_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Label1.TextAlign = ContentAlignment.MiddleCenter
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage

    End Sub

    ' EMPLOYEE LOAD 
    Public Sub LoadEmployee(empID As String)

        Dim dbPath As String = Application.StartupPath & "\Employees.db"
        Dim connString As String = "Data Source=" & dbPath

        Using conn As New SqliteConnection(connString)
            conn.Open()

            Dim cmd As New SqliteCommand("
                SELECT * FROM Employees WHERE EmployeeID = @id", conn)

            cmd.Parameters.AddWithValue("@id", empID)

            Dim reader = cmd.ExecuteReader()

            If reader.Read() Then

                Label1.Text = reader("Name").ToString()
                txtEmpID.Text = reader("EmployeeID").ToString()
                txtEmail.Text = reader("Email").ToString()
                txtMobile.Text = reader("Mobile").ToString()
                TextBox4.Text = reader("Address").ToString()
                txtProfilePassword.Text = reader("Password").ToString()

                Dim marital As String = reader("MaritalStatus").ToString()
                CheckBox3.Checked = (marital = "Single")
                CheckBox4.Checked = (marital = "Married")

                Dim phys As String = reader("PhysicallyChallenged").ToString()
                RadioButton1.Checked = (phys = "Yes")
                RadioButton2.Checked = (phys = "No")

                Dim imgPath = reader("ImagePath").ToString()

                If Not String.IsNullOrEmpty(imgPath) AndAlso File.Exists(imgPath) Then
                    Using temp As Image = Image.FromFile(imgPath)
                        PictureBox1.Image = New Bitmap(temp)
                    End Using
                End If

            End If

        End Using

    End Sub
    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click

        Dim dbPath As String = Application.StartupPath & "\Employees.db"
        Dim connString As String = "Data Source=" & dbPath

        Using conn As New SqliteConnection(connString)
            conn.Open()

            Dim cmd As New SqliteCommand("
                UPDATE Employees 
                SET Email = @email,
                    Mobile = @mobile,
                    Address = @address,
                    Password = @pass,
                    ImagePath = @img,
                    MaritalStatus = @marital,
                    PhysicallyChallenged = @phys
                WHERE EmployeeID = @id", conn)

            cmd.Parameters.AddWithValue("@img", savedImagePath)
            cmd.Parameters.AddWithValue("@id", txtEmpID.Text)
            cmd.Parameters.AddWithValue("@email", txtEmail.Text)
            cmd.Parameters.AddWithValue("@mobile", txtMobile.Text)
            cmd.Parameters.AddWithValue("@address", TextBox4.Text)
            cmd.Parameters.AddWithValue("@pass", txtProfilePassword.Text)

            Dim maritalStatus As String =
                If(CheckBox3.Checked, "Single",
                If(CheckBox4.Checked, "Married", ""))

            cmd.Parameters.AddWithValue("@marital", maritalStatus)

            Dim phys As String = ""
            If RadioButton1.Checked Then phys = "Yes"
            If RadioButton2.Checked Then phys = "No"
            cmd.Parameters.AddWithValue("@phys", phys)

            cmd.ExecuteNonQuery()

        End Using

        MessageBox.Show("Profile updated successfully!")

    End Sub

    ' IMAGE PICK
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        Dim ofd As New OpenFileDialog()
        ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png"

        If ofd.ShowDialog() = DialogResult.OK Then
            selectedImagePath = ofd.FileName
            PictureBox1.Image = Image.FromFile(selectedImagePath)
        End If

    End Sub

    ' SAVE IMAGE 
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click

        If selectedImagePath = "" Then
            MessageBox.Show("Please select an image first")
            Exit Sub
        End If

        Dim folderPath As String = Application.StartupPath & "\Images\"
        If Not Directory.Exists(folderPath) Then
            Directory.CreateDirectory(folderPath)
        End If

        Dim newFileName As String =
            txtEmpID.Text.Trim() & "_" & Path.GetFileName(selectedImagePath)

        Dim finalPath As String = Path.Combine(folderPath, newFileName)

        File.Copy(selectedImagePath, finalPath, True)

        savedImagePath = finalPath

        TextBox3.Text = finalPath
        PictureBox1.Image = Image.FromFile(finalPath)

    End Sub

    ' CREATE NOTE
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click

        If txtNotes.Text.Trim() = "" Then
            MessageBox.Show("Please write a note before saving.")
            Exit Sub
        End If

        Dim dbPath As String = Application.StartupPath & "\Employees.db"
        Dim connString As String = "Data Source=" & dbPath

        Using conn As New SqliteConnection(connString)
            conn.Open()

            Dim cmd As New SqliteCommand("
                INSERT INTO Notes (EmployeeID, NoteText, CreatedAt)
                VALUES (@empid, @note, @date)", conn)

            cmd.Parameters.AddWithValue("@empid", txtEmpID.Text)
            cmd.Parameters.AddWithValue("@note", txtNotes.Text)
            cmd.Parameters.AddWithValue("@date", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"))

            cmd.ExecuteNonQuery()

        End Using

        txtNotes.Clear()

        MessageBox.Show("Note saved!")

    End Sub

    ' LOAD NOTES UI
    Private Sub LoadNotesUI(Optional searchText As String = "")

        FlowLayoutPanel1.Controls.Clear()

        Dim dbPath As String = Application.StartupPath & "\Employees.db"
        Dim connString As String = "Data Source=" & dbPath

        Using conn As New SqliteConnection(connString)
            conn.Open()

            Dim sql As String = "
            SELECT NoteID, NoteText, CreatedAt
            FROM Notes
            WHERE EmployeeID = @empid"

            If searchText <> "" Then
                sql &= " AND NoteText LIKE @search"
            End If

            sql &= " ORDER BY datetime(CreatedAt) DESC"

            Dim cmd As New SqliteCommand(sql, conn)

            cmd.Parameters.AddWithValue("@empid", txtEmpID.Text)

            If searchText <> "" Then
                cmd.Parameters.AddWithValue("@search", "%" & searchText & "%")
            End If

            Using reader = cmd.ExecuteReader()

                While reader.Read()

                    Dim card = CreateNoteCard(
                    Convert.ToInt32(reader("NoteID")),
                    reader("NoteText").ToString(),
                    reader("CreatedAt").ToString()
                )

                    FlowLayoutPanel1.Controls.Add(card)

                End While

            End Using

        End Using

    End Sub

    ' NOTE CARD
    Private Function CreateNoteCard(noteId As Integer, noteText As String, createdAt As String) As Panel

        Dim card As New Panel()
        card.Width = 250
        card.Height = 150
        card.BorderStyle = BorderStyle.FixedSingle
        card.Margin = New Padding(10)

        Dim lblText As New Label()
        lblText.Text = noteText
        lblText.Width = 180
        lblText.Height = 40
        lblText.Top = 10
        lblText.Left = 10

        Dim lblDate As New Label()
        lblDate.Text = createdAt
        lblDate.Top = 100
        lblDate.Left = 5
        lblDate.Font = New Font("Arial", 8)

        Dim btnDelete As New Button()
        btnDelete.Text = "Delete"
        btnDelete.Width = 60
        btnDelete.Height = 25
        btnDelete.Top = 120
        btnDelete.Left = 5

        AddHandler btnDelete.Click, Sub()
                                        DeleteNote(noteId)
                                    End Sub

        card.Controls.Add(lblText)
        card.Controls.Add(lblDate)
        card.Controls.Add(btnDelete)

        Return card

    End Function

    '  DELETE NOTE 
    Private Sub DeleteNote(noteId As Integer)

        Dim dbPath As String = Application.StartupPath & "\Employees.db"
        Dim connString As String = "Data Source=" & dbPath

        Using conn As New SqliteConnection(connString)
            conn.Open()

            Dim cmd As New SqliteCommand("
                DELETE FROM Notes
                WHERE NoteID = @id", conn)

            cmd.Parameters.AddWithValue("@id", noteId)
            cmd.ExecuteNonQuery()

        End Using

        LoadNotesUI()

    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        LoadNotesUI()
    End Sub

    Private Sub PictureBox2_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click
        Form3.Show()
        Me.Close()
    End Sub

    Private Sub txtEmpID_TextChanged(sender As Object, e As EventArgs) Handles txtEmpID.TextChanged

    End Sub
End Class