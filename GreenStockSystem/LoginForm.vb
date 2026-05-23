Imports System.Data.SqlClient

Public Class LoginForm

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Try

            If conn.State = ConnectionState.Open Then
                conn.Close()
            End If

            conn.Open()

            Dim query As String =
                "SELECT COUNT(*) FROM Users 
                 WHERE Username=@Username 
                 AND Password=@Password"

            Dim cmd As New SqlCommand(query, conn)

            cmd.Parameters.AddWithValue("@Username", txtUsername.Text)
            cmd.Parameters.AddWithValue("@Password", txtPassword.Text)

            Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())

            If count > 0 Then

                MessageBox.Show("Login Successful")

                DashBoard.Show()

                Me.Hide()

            Else

                MessageBox.Show("Invalid Username or Password")

            End If

        Catch ex As Exception

            MessageBox.Show(ex.Message)

        Finally

            conn.Close()

        End Try

    End Sub

    Private Sub btnTest_Click(sender As Object, e As EventArgs) Handles btnTest.Click
        Try

            conn.Open()

            MessageBox.Show(
            "Database Connected Successfully!",
            "Success",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information)

        Catch ex As Exception

            MessageBox.Show(
            ex.Message,
            "Connection Error",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error)

        Finally

            conn.Close()

        End Try
    End Sub
End Class