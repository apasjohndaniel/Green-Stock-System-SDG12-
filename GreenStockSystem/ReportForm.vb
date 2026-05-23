Imports System.Data.SqlClient
Imports Microsoft.Reporting.WinForms

Public Class ReportForm

    Private Sub ReportForm_Load(sender As Object,
                                e As EventArgs) Handles MyBase.Load

        Try

            Dim dt As New DataTable()

            conn.Open()

            Dim query As String =
                "SELECT * FROM Products"

            Dim adapter As New SqlDataAdapter(query, conn)

            adapter.Fill(dt)

            conn.Close()

            ReportViewer1.LocalReport.ReportPath =
                Application.StartupPath &
                "\InventoryReport.rdlc"

            Dim rds As New ReportDataSource(
                "InventoryDataSet",
                dt)

            ReportViewer1.LocalReport.DataSources.Clear()

            ReportViewer1.LocalReport.DataSources.Add(rds)

            ReportViewer1.RefreshReport()

        Catch ex As Exception

            MessageBox.Show(ex.Message)

        Finally

            conn.Close()

        End Try

    End Sub

End Class