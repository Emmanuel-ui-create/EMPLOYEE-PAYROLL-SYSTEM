Imports Microsoft.Data.Sqlite

Public Class Form3
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim frm As New Form2
        frm.Show()

        Me.Hide()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim frm As New Form5
        frm.Show()

        Me.Hide()
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Dim frm As New Form7
        frm.Show()

        Me.Hide()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Dim empID As String = InputBox("Enter Employee ID").Trim()
        If empID = "" Then Exit Sub

        Dim password As String = InputBox("Enter Password").Trim()
        If password = "" Then Exit Sub

        Dim dbPath As String = Application.StartupPath & "\Employees.db"
        Dim connString As String = "Data Source=" & dbPath

        Using conn As New SqliteConnection(connString)
            conn.Open()

            Dim cmd As New SqliteCommand("
            SELECT * 
            FROM Employees 
            WHERE EmployeeID = @id AND Password = @pass", conn)

            cmd.Parameters.AddWithValue("@id", empID)
            cmd.Parameters.AddWithValue("@pass", password)

            Using reader = cmd.ExecuteReader()

                If reader.Read() Then

                    Dim f As New Form6()
                    f.LoadEmployee(empID)
                    f.Show()
                    Me.Hide()
                Else

                    MessageBox.Show("Invalid Employee ID or Password",
                                "Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error)

                End If

            End Using

        End Using
    End Sub

    Private Sub TextBox2_TextChanged(sender As Object, e As EventArgs) Handles TextBox2.TextChanged
        TextBox2.Enabled = False
    End Sub

    Private Sub Form3_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim dbPath As String = Application.StartupPath & "\Employees.db"
        Dim connString As String = "Data Source=" & dbPath

        Using conn As New Microsoft.Data.Sqlite.SqliteConnection(connString)
            conn.Open()

            Dim cmd As New Microsoft.Data.Sqlite.SqliteCommand("
            CREATE TABLE IF NOT EXISTS Notes (
                NoteID INTEGER PRIMARY KEY AUTOINCREMENT,
                EmployeeID TEXT,
                NoteText TEXT,
                CreatedAt TEXT
            );", conn)

            cmd.ExecuteNonQuery()

        End Using
    End Sub

    Private Sub Label9_Click(sender As Object, e As EventArgs) Handles Label9.Click

    End Sub
End Class