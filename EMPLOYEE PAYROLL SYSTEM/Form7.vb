Imports Microsoft.Data.Sqlite

Public Class Form7
    Private Sub Form7_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim dbPath As String = Application.StartupPath & "\Employees.db"
        Dim connString As String = "Data Source=" & dbPath

        Using conn As New SqliteConnection(connString)
            conn.Open()

            Dim cmd2 As New SqliteCommand(
            "CREATE TABLE IF NOT EXISTS Suggestions (
                  ID INTEGER PRIMARY KEY AUTOINCREMENT,
                  EmployeeID TEXT,
                  Name TEXT,
                  Message TEXT,
                  DateSent TEXT
              );", conn)
            cmd2.ExecuteNonQuery()

        End Using
    End Sub

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click
        If txtEmpID.Text = "" Or txtName.Text = "" Or txtMessage.Text = "" Then
            MessageBox.Show("Please fill all fields")
            Exit Sub
        End If

        Dim dbPath As String = Application.StartupPath & "\Employees.db"
        Dim connString As String = "Data Source=" & dbPath

        Using conn As New SqliteConnection(connString)
            conn.Open()

            Dim cmd As New SqliteCommand(
            "INSERT INTO Suggestions (EmployeeID, Name, Message, DateSent)
         VALUES (@id, @name, @msg, @date)", conn)

            cmd.Parameters.AddWithValue("@id", txtEmpID.Text)
            cmd.Parameters.AddWithValue("@name", txtName.Text)
            cmd.Parameters.AddWithValue("@msg", txtMessage.Text)
            cmd.Parameters.AddWithValue("@date", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"))

            cmd.ExecuteNonQuery()
        End Using

        MessageBox.Show("Suggestion sent successfully!")

        txtMessage.Clear()
    End Sub

    Private Sub PictureBox2_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click
        Form3.Show()
        Me.Close()
    End Sub
End Class