Partial Class InventoryDataSet
    Partial Public Class Products_TableDataTable
        Private Sub Products_TableDataTable_ColumnChanging(sender As Object, e As DataColumnChangeEventArgs) Handles Me.ColumnChanging
            If (e.Column.ColumnName = Me.DataColumn6Column.ColumnName) Then
                'Add user code here
            End If

        End Sub

        Private Function DataColumn6Column() As Object
            Throw New NotImplementedException()
        End Function
    End Class
End Class
