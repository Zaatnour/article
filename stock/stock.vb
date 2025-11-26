Imports System.Security

Module stock
    Public Structure st
        Dim code As Integer
        Dim designation As String
        Dim prix As Double
        Dim quantite As Integer
    End Structure

    Public lst As New List(Of st)

    Public Sub ajout(A As st)
        Dim x As Integer = existe(A)
        If x >= 0 Then
            Dim temp As st = lst(x)
            temp.quantite += A.quantite
            temp.prix = A.prix
        Else
            lst.Add(A)
        End If
    End Sub

    Private Function existe(A As st) As Integer
        For i As Integer = 0 To lst.Count - 1
            If lst(i).code = A.code Then
                Return i
            End If
        Next
        Return -1
    End Function
End Module
