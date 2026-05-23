Imports System.Data.SqlClient

Public Class DashBoard

    Private Sub DashBoard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadTotalProducts()
        LoadLowStocks()
    End Sub
    Private Sub OpenChildForm(childForm As Form)

        pnlMain.Controls.Clear()

        childForm.TopLevel = False
        childForm.FormBorderStyle = FormBorderStyle.None
        childForm.Dock = DockStyle.Fill

        pnlMain.Controls.Add(childForm)

        childForm.Show()

    End Sub

    Private Sub LoadTotalProducts()

        Try

            conn.Open()

            Dim query As String = "SELECT COUNT(*) FROM Products"
            Dim cmd As New SqlCommand(query, conn)

            Dim total As Integer = Convert.ToInt32(cmd.ExecuteScalar())

            lblTotalProducts.Text = total.ToString()

        Catch ex As Exception

            MessageBox.Show(ex.Message)

        Finally

            conn.Close()

        End Try

    End Sub

    Private Sub LoadLowStocks()

        Try

            conn.Open()

            Dim query As String =
                "SELECT COUNT(*) FROM Products WHERE Quantity < 10"

            Dim cmd As New SqlCommand(query, conn)

            Dim total As Integer = Convert.ToInt32(cmd.ExecuteScalar())

            lblLowStocks.Text = total.ToString()

        Catch ex As Exception

            MessageBox.Show(ex.Message)

        Finally

            conn.Close()

        End Try

    End Sub

    Private Sub btnProducts_Click(sender As Object, e As EventArgs) Handles btnProducts.Click
        OpenChildForm(New ProductForm())
    End Sub

    Private Sub btnReports_Click(sender As Object, e As EventArgs) Handles btnReports.Click
        OpenChildForm(New ReportForm())
    End Sub

    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click

        Dim result As DialogResult

        result = MessageBox.Show(
            "Are you sure you want to logout?",
            "Logout",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question)

        If result = DialogResult.Yes Then

            LoginForm.Show()
            Me.Close()

        End If

    End Sub

End Class
