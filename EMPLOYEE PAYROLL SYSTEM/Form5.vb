Imports System.IO
Imports System.Windows.Forms.VisualStyles.VisualStyleElement
Imports Microsoft.Data.Sqlite

Public Class Form5
    Private Sub LoadEmployees()
        Dim dbPath As String = Application.StartupPath & "\Employees.db"
        Dim connString As String = "Data Source=" & dbPath

        Using conn As New SqliteConnection(connString)
            conn.Open()

            Dim cmd As New SqliteCommand("SELECT * FROM Employees", conn)

            Dim table As New DataTable()

            Using reader As SqliteDataReader = cmd.ExecuteReader()
                table.Load(reader)
            End Using

            dgvEmployees.DataSource = table
        End Using
    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click

    End Sub

    Private Sub dgvEmployees_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvEmployees.CellClick
        If e.RowIndex >= 0 Then

            Dim row As DataGridViewRow = dgvEmployees.Rows(e.RowIndex)

            txtEmpID.Text = row.Cells("EmployeeID").Value.ToString()
            txtName.Text = row.Cells("Name").Value.ToString()
            txtDepartment.Text = row.Cells("Department").Value.ToString()

            txtBasic.Text = row.Cells("BasicSalary").Value.ToString()
            txtAllowances.Text = row.Cells("Allowances").Value.ToString()
            txtDeductions.Text = row.Cells("Deductions").Value.ToString()

            'LOAD IMAGE
            Dim imagePath As String = row.Cells("ImagePath").Value.ToString()

            If File.Exists(imagePath) Then
                Using img As Image = Image.FromFile(imagePath)
                    PictureBox1.Image = New Bitmap(img)
                End Using
            Else
                PictureBox1.Image = Nothing
            End If

            ' LOAD HISTORY
            ' LoadSalaryHistory(txtEmpID.Text)

        End If
        dgvHistory.DataSource = Nothing

        LoadEmployees()
    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Dim dbPath As String = Application.StartupPath & "\Employees.db"
        Dim connString As String = "Data Source=" & dbPath

        Using conn As New SqliteConnection(connString)
            conn.Open()

            Dim cmd As New SqliteCommand(
        "UPDATE Employees 
         SET Name = @name,
             Department = @dept,
             BasicSalary = @basic,
             Allowances = @allowances,
             Deductions = @deductions
         WHERE EmployeeID = @id;", conn)

            cmd.Parameters.AddWithValue("@id", txtEmpID.Text)
            cmd.Parameters.AddWithValue("@name", txtName.Text)
            cmd.Parameters.AddWithValue("@dept", txtDepartment.Text)
            cmd.Parameters.AddWithValue("@basic", txtBasic.Text)
            cmd.Parameters.AddWithValue("@allowances", txtAllowances.Text)
            cmd.Parameters.AddWithValue("@deductions", txtDeductions.Text)

            cmd.ExecuteNonQuery()

        End Using

        MessageBox.Show("Employee updated successfully!")

        LoadEmployees()
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Dim dbPath As String = Application.StartupPath & "\Employees.db"
        Dim connString As String = "Data Source=" & dbPath

        Using conn As New SqliteConnection(connString)
            conn.Open()

            ' 1. DELETE SALARY HISTORY FIRST
            Dim cmd1 As New SqliteCommand(
            "DELETE FROM SalaryHistory WHERE EmployeeID = @id", conn)
            cmd1.Parameters.AddWithValue("@id", txtEmpID.Text)
            cmd1.ExecuteNonQuery()

            ' 2. DELETE EMPLOYEE
            Dim cmd2 As New SqliteCommand(
            "DELETE FROM Employees WHERE EmployeeID = @id", conn)
            cmd2.Parameters.AddWithValue("@id", txtEmpID.Text)
            cmd2.ExecuteNonQuery()

        End Using

        MessageBox.Show("Employee and all salary records deleted!")

        LoadEmployees()
    End Sub
    Private Sub LoadSalaryHistory(empID As String)

        Dim dbPath As String = Application.StartupPath & "\Employees.db"
        Dim connString As String = "Data Source=" & dbPath

        Using conn As New SqliteConnection(connString)
            conn.Open()

            Dim cmd As New SqliteCommand(
            "SELECT e.Name, s.BasicSalary, s.Allowances, s.Deductions, s.NetSalary, s.DatePaid 
            FROM SalaryHistory s
            INNER JOIN Employees e ON s.EmployeeID = e.EmployeeID
            WHERE s.EmployeeID = @id", conn)

            cmd.Parameters.AddWithValue("@id", empID)

            Dim table As New DataTable()

            Using reader As SqliteDataReader = cmd.ExecuteReader()
                table.Load(reader)
            End Using

            dgvHistory.DataSource = table
        End Using

    End Sub

    Private Sub btnload_Click(sender As Object, e As EventArgs) Handles btnload.Click
        If txtEmpID.Text.Trim() = "" Then
            MessageBox.Show("Select an employee first")
            Exit Sub
        End If

        LoadSalaryHistory(txtEmpID.Text)
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim f As New Form1
        f.Show()
        Close()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Panel1.BringToFront()
    End Sub

    Private Sub Label15_Click(sender As Object, e As EventArgs) Handles Label15.Click

    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click

        If txtPassword.Text = "Emmanuel" Then

            Panel6.BringToFront()
            Panel6.Visible = True

        Else
            MessageBox.Show("Wrong password", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            txtPassword.Clear()
            txtPassword.Focus()
        End If


    End Sub

    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Panel1.Paint

    End Sub

    Private Sub Panel7_Paint(sender As Object, e As PaintEventArgs) Handles Panel7.Paint

    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Panel6.BringToFront()
    End Sub
    Private Sub LoadSuggestions()

        Dim dbPath As String = Application.StartupPath & "\Employees.db"
        Dim connString As String = "Data Source=" & dbPath

        Using conn As New SqliteConnection(connString)
            conn.Open()

            Dim cmd As New SqliteCommand("SELECT * FROM Suggestions ORDER BY DateSent DESC", conn)

            Dim table As New DataTable()

            Using reader As SqliteDataReader = cmd.ExecuteReader()
                table.Load(reader)
            End Using

            dgvSuggestions.DataSource = table
        End Using

    End Sub
    Private Sub Form5_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadEmployees()

        Dim dbPath As String = Application.StartupPath & "\Employees.db"
        Dim connString As String = "Data Source=" & dbPath

        Using conn As New SqliteConnection(connString)
            conn.Open()

            Dim cmd As New SqliteCommand("
    ALTER TABLE Employees ADD COLUMN BasicSalary REAL;
    ALTER TABLE Employees ADD COLUMN Allowances REAL;
    ALTER TABLE Employees ADD COLUMN Deductions REAL;
    ", conn)

            Try
                cmd.ExecuteNonQuery()
            Catch ex As Exception
                'Ignore errors if columns already exist
            End Try
        End Using

        dgvEmployees.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvEmployees.MultiSelect = False

        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
    End Sub

    Private Sub PictureBox2_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click
        Form3.Show()
        Close()
    End Sub

    Private Sub dgvHistory_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvHistory.CellContentClick

    End Sub

    Private Sub txtPassword_TextChanged(sender As Object, e As EventArgs) Handles txtPassword.TextChanged
        txtPassword.UseSystemPasswordChar = True
    End Sub

    Private Sub PictureBox4_Click(sender As Object, e As EventArgs) Handles PictureBox4.Click
        If txtPassword.UseSystemPasswordChar = True Then
            ' Show password
            txtPassword.UseSystemPasswordChar = False
        Else
            ' Hide password
            txtPassword.UseSystemPasswordChar = True
        End If
    End Sub

    Private Sub btnLoadSuggestios_Click(sender As Object, e As EventArgs) Handles btnLoadSuggestios.Click
        LoadSuggestions()
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Panel6.BringToFront()
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        Panel8.BringToFront()
    End Sub

    Private Sub dgvSuggestions_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvSuggestions.CellContentClick

    End Sub
End Class