Imports System.Data.SqlClient
Imports System.Data

Public Class ProductForm

    Private selectedID As Integer = 0
    Private txtSearch As Object

    Private Sub ProductForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        LoadProducts()
    End Sub

    Public Sub LoadProducts()

        Try
            conn.Open()

            Dim query As String = "SELECT * FROM Products"
            Dim adapter As New SqlDataAdapter(query, conn)
            Dim table As New DataTable()

            adapter.Fill(table)
            dgvProducts.DataSource = table

            For Each row As DataGridViewRow In dgvProducts.Rows

                If row.Cells("Quantity").Value IsNot Nothing AndAlso
                   Convert.ToInt32(row.Cells("Quantity").Value) < 10 Then

                    row.DefaultCellStyle.BackColor = Color.Red
                    row.DefaultCellStyle.ForeColor = Color.White

                End If

            Next

        Catch ex As Exception

            MessageBox.Show(ex.Message)

        Finally

            conn.Close()

        End Try

    End Sub

    Private Sub btnLoad_Click(sender As Object, e As EventArgs) Handles btnLoad.Click
        LoadProducts()
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click

        Try

            conn.Open()

            Dim query As String =
                "INSERT INTO Products
                (ProductName, Category, Quantity, Price, ExpirationDate)
                VALUES
                (@ProductName, @Category, @Quantity, @Price, @ExpirationDate)"

            Dim cmd As New SqlCommand(query, conn)

            cmd.Parameters.AddWithValue("@ProductName", txtProduct.Text)
            cmd.Parameters.AddWithValue("@Category", txtCategory.Text)
            cmd.Parameters.AddWithValue("@Quantity", numQuantity.Value)
            cmd.Parameters.AddWithValue("@Price", txtPrice.Text)
            cmd.Parameters.AddWithValue("@ExpirationDate", dtpExpiration.Value)

            cmd.ExecuteNonQuery()

            MessageBox.Show("Product Saved Successfully!")

            LoadProducts()
            ClearFields()

        Catch ex As Exception

            MessageBox.Show(ex.Message)

        Finally

            conn.Close()

        End Try

    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click

        Try

            If selectedID = 0 Then
                MessageBox.Show("Please select a product first.")
                Return
            End If

            conn.Open()

            Dim query As String =
            "UPDATE Products SET
             ProductName=@ProductName,
             Category=@Category,
             Quantity=@Quantity,
             Price=@Price,
             ExpirationDate=@ExpirationDate
             WHERE ProductID=@ProductID"

            Dim cmd As New SqlCommand(query, conn)

            cmd.Parameters.AddWithValue("@ProductID", selectedID)
            cmd.Parameters.AddWithValue("@ProductName", txtProduct.Text)
            cmd.Parameters.AddWithValue("@Category", txtCategory.Text)
            cmd.Parameters.AddWithValue("@Quantity", numQuantity.Value)
            cmd.Parameters.AddWithValue("@Price", txtPrice.Text)
            cmd.Parameters.AddWithValue("@ExpirationDate", dtpExpiration.Value)

            cmd.ExecuteNonQuery()

            MessageBox.Show("Product Updated Successfully!")

            LoadProducts()

        Catch ex As Exception

            MessageBox.Show(ex.Message)

        Finally

            conn.Close()

        End Try

    End Sub
    Private Sub txtSearchbox_TextChanged(sender As Object, e As EventArgs) Handles txtSearchbox.TextChanged
        Try

            conn.Open()

            Dim query As String =
            "SELECT * FROM Products
             WHERE ProductName LIKE @Search"

            Dim cmd As New SqlCommand(query, conn)

            cmd.Parameters.AddWithValue("@Search", "%" & txtSearch.Text & "%")

            Dim adapter As New SqlDataAdapter(cmd)
            Dim table As New DataTable()

            adapter.Fill(table)

            dgvProducts.DataSource = table

        Catch ex As Exception

            MessageBox.Show(ex.Message)

        Finally

            conn.Close()

        End Try

    End Sub
    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click

        Try

            If selectedID = 0 Then
                MessageBox.Show("Please select a product first.")
                Return
            End If

            Dim result As DialogResult = MessageBox.Show(
                "Are you sure you want to delete this product?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning)

            If result = DialogResult.Yes Then

                conn.Open()

                Dim query As String = "DELETE FROM Products WHERE ProductID=@ProductID"

                Dim cmd As New SqlCommand(query, conn)

                cmd.Parameters.AddWithValue("@ProductID", selectedID)

                cmd.ExecuteNonQuery()

                MessageBox.Show("Product Deleted Successfully")

                LoadProducts()
                ClearFields()

            End If

        Catch ex As Exception

            MessageBox.Show(ex.Message)

        Finally

            conn.Close()

        End Try

    End Sub

    Private Sub dgvProducts_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvProducts.CellClick

        If e.RowIndex >= 0 Then

            Dim row As DataGridViewRow = dgvProducts.Rows(e.RowIndex)

            selectedID = Convert.ToInt32(row.Cells("ProductID").Value)

            txtProduct.Text = row.Cells("ProductName").Value.ToString()
            txtCategory.Text = row.Cells("Category").Value.ToString()
            numQuantity.Value = Convert.ToDecimal(row.Cells("Quantity").Value)
            txtPrice.Text = row.Cells("Price").Value.ToString()
            dtpExpiration.Value = Convert.ToDateTime(row.Cells("ExpirationDate").Value)

        End If

    End Sub
    Private Sub btnClear_Click_1(sender As Object, e As EventArgs) Handles btnClear.Click
        ClearFields()
    End Sub
    Public Sub ClearFields()

        txtProduct.Clear()
        txtCategory.Clear()
        txtPrice.Clear()
        txtSearch.Clear()

        numQuantity.Value = 0
        dtpExpiration.Value = Date.Now

        selectedID = 0

    End Sub

End Class
