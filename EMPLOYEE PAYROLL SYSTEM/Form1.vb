Imports System.Drawing.Printing
Imports System.IO
Imports Microsoft.Data.Sqlite
Public Class Form1
    Dim payslipText As String
    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs)

    End Sub

    Private Sub TextBox4_TextChanged(sender As Object, e As EventArgs) Handles txtBasic.TextChanged

    End Sub

    Private Sub btnCalculate_Click(sender As Object, e As EventArgs) Handles btnCalculate.Click
        If Not IsNumeric(txtBasic.Text) Or Not IsNumeric(txtAllowances.Text) Or Not IsNumeric(txtDeductions.Text) Then
            MessageBox.Show("Enter valid numeric values.", "Error")
            Exit Sub
        End If

        Dim basic As Double = CDbl(txtBasic.Text)
        Dim allowances As Double = CDbl(txtAllowances.Text)
        Dim deductions As Double = CDbl(txtDeductions.Text)
        Dim taxRate As Double = 0.1 ' 10%

        ' Gross Salary
        Dim gross As Double = basic + allowances
        txtGross.Text = "UGX " & gross.ToString("N0")

        ' Tax
        Dim tax As Double = gross * taxRate

        ' Net Salary
        Dim net As Double = gross - tax - deductions
        txtNetSalary.Text = "UGX " & net.ToString("N0")

        ' Grade System
        Dim grade As String

        If net >= 1000000 Then
            grade = "A"
        ElseIf net >= 700000 Then
            grade = "B"
        ElseIf net >= 400000 Then
            grade = "C"
        Else
            grade = "D"
        End If

        txtGrade.Text = grade
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        For Each ctrl As Control In Me.Controls
            If TypeOf ctrl Is TextBox Then
                ctrl.Text = ""
            End If
        Next
        txtTax.Text = "10"
        txtNetSalary.Clear()
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        txtEmpID.Focus()
        txtTax.Text = "10"

        ' set paper to A4
        PrintDocument1.DefaultPageSettings.PaperSize = New PaperSize("A4", 827, 1169)
        'Reducing margins
        PrintDocument1.DefaultPageSettings.Margins = New Margins(50, 50, 50, 50)

        Dim dbPath As String = Application.StartupPath & "\Employees.db"
        Dim connString As String = "Data Source=" & dbPath

        Using conn As New SqliteConnection(connString)
            conn.Open()

            Dim cmd As New SqliteCommand(
            "CREATE TABLE IF NOT EXISTS SalaryHistory (
        ID INTEGER PRIMARY KEY AUTOINCREMENT,
        EmployeeID TEXT,
        BasicSalary TEXT,
        Allowances TEXT,
        Deductions TEXT,
        NetSalary TEXT,
        DatePaid TEXT
    );", conn)

            cmd.ExecuteNonQuery()
        End Using
    End Sub

    Private Sub txtAllowances_TextChanged(sender As Object, e As EventArgs) Handles txtAllowances.TextChanged

    End Sub

    Private Sub Label9_Click(sender As Object, e As EventArgs) Handles Label9.Click

    End Sub

    Private Sub btnPayslip_Click(sender As Object, e As EventArgs) Handles btnPayslip.Click
        payslipText = ""

        payslipText &= "===================================" & vbNewLine
        payslipText &= "Date: " & DateTime.Now.ToShortDateString() & vbNewLine
        payslipText &= "----------------------------------" & vbNewLine
        payslipText &= "Employee ID: " & txtEmpID.Text & vbNewLine
        payslipText &= "Name: " & txtEmpName.Text & vbNewLine
        payslipText &= "Department: " & txtDepartment.Text & vbNewLine
        payslipText &= "----------------------------------" & vbNewLine
        payslipText &= "Basic Salary: UGX " & txtBasic.Text & vbNewLine
        payslipText &= "Allowances: UGX " & txtAllowances.Text & vbNewLine
        payslipText &= "Gross Salary: " & txtGross.Text & vbNewLine
        payslipText &= "Deductions: UGX " & txtDeductions.Text & vbNewLine
        payslipText &= "Net Salary: " & txtNetSalary.Text & vbNewLine
        payslipText &= "Grade: " & txtGrade.Text & vbNewLine
        payslipText &= "=================================="

        ' Open Print Preview instead of MessageBox
        PrintPreviewDialog1.Document = PrintDocument1
        PrintPreviewDialog1.ShowDialog()


        Dim dbPath As String = Application.StartupPath & "\Employees.db"
        Dim connString As String = "Data Source=" & dbPath

        Using conn As New SqliteConnection(connString)
            conn.Open()

            Dim cmd As New SqliteCommand(
            "INSERT INTO SalaryHistory 
    (EmployeeID, BasicSalary, Allowances, Deductions, NetSalary, DatePaid)
    VALUES (@id, @basic, @allow, @deduct, @net, @date)", conn)

            cmd.Parameters.AddWithValue("@id", txtEmpID.Text)
            cmd.Parameters.AddWithValue("@basic", txtBasic.Text)
            cmd.Parameters.AddWithValue("@allow", txtAllowances.Text)
            cmd.Parameters.AddWithValue("@deduct", txtDeductions.Text)
            cmd.Parameters.AddWithValue("@net", txtNetSalary.Text)
            cmd.Parameters.AddWithValue("@date", DateTime.Now.ToString("yyyy-MM-dd"))

            cmd.ExecuteNonQuery()
        End Using
    End Sub

    Private Sub PrintDocument1_PrintPage(sender As Object, e As Printing.PrintPageEventArgs) Handles PrintDocument1.PrintPage
        Dim titleFont As New Font("Segoe UI", 24, FontStyle.Bold)
        Dim bodyFont As New Font("Segoe UI", 20)

        Dim lineHeight As Single = Font.GetHeight(e.Graphics) + 32

        Dim x As Integer = e.MarginBounds.Left + 20
        Dim y As Integer = e.MarginBounds.Top

        'Title
        e.Graphics.DrawString("EMPLOYEE PAYSLIP", titleFont, Brushes.Black, x, y)
        y += 40

        Dim lines() As String = payslipText.Split(vbNewLine)

        'print loop
        For Each line As String In lines
            e.Graphics.DrawString(line, bodyFont, Brushes.Black, x, y)
            y += lineHeight
        Next
        If y > e.MarginBounds.Bottom Then
            e.HasMorePages = True
            Exit Sub
        End If
    End Sub
    Private Sub FillEmployeeData()
        Try
            Dim dbPath As String = Application.StartupPath & "\Employees.db"
            Dim connString As String = "Data Source=" & dbPath

            Using conn As New SqliteConnection(connString)
                conn.Open()

                Dim cmd As New SqliteCommand(
                "SELECT * FROM Employees WHERE EmployeeID = @id", conn)

                cmd.Parameters.AddWithValue("@id", txtEmpID.Text.Trim())

                Dim reader As SqliteDataReader = cmd.ExecuteReader()

                If reader.Read() Then

                    txtEmpName.Text = reader("Name").ToString()
                    txtDepartment.Text = reader("Department").ToString()

                    txtBasic.Text = reader("BasicSalary").ToString()
                    txtAllowances.Text = reader("Allowances").ToString()
                    txtDeductions.Text = reader("Deductions").ToString()

                    Dim imagePath As String = reader("ImagePath").ToString()

                    If File.Exists(imagePath) Then
                        Using img As Image = Image.FromFile(imagePath)
                            PictureBox1.Image = New Bitmap(img)
                        End Using
                    Else
                        PictureBox1.Image = Nothing
                    End If

                Else
                    MessageBox.Show("Employee not found")

                    txtEmpName.Clear()
                    txtDepartment.Clear()
                    txtBasic.Clear()
                    txtAllowances.Clear()
                    PictureBox1.Image = Nothing

                End If

            End Using

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        End Try

    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        If txtEmpID.Text.Trim = "" Then
            MessageBox.Show("Enter Employee ID")
            Exit Sub
        End If
        FillEmployeeData()
    End Sub

    Private Sub PictureBox2_Click(sender As Object, e As EventArgs)
        Form3.Show()
        Close()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Form5.Show()
        Form5.Panel6.BringToFront()

        Me.Close()
    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click

    End Sub
End Class



