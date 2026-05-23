Imports System.Data.SqlClient

Module ConnectionDB

    Public conn As New SqlConnection(
        "Data Source=(localdb)\MSSQLLocalDB;
         Initial Catalog=GreenStockDB;
         Integrated Security=True")

End Module