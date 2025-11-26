Public Class Form1
    Private Sub btajout_Click(sender As Object, e As EventArgs) Handles btajout.Click
        Dim A As st
        If validst(A) Then
            ajout(A)

            MessageBox.Show("article ajoute avec succes", "information")
        End If
    End Sub

    Private Function validst(ByRef A As st) As Boolean
        Dim code, quantite As Integer
        Dim prix As Double
        Dim valide As Boolean = True
        ErrorProvider1.Clear()
        If Not Integer.TryParse(txtcode.Text, code) Then
            ErrorProvider1.SetError(txtcode, "le code doit etre un nombre")
            valide = False
        Else
            A.code = code
        End If
        If String.IsNullOrWhiteSpace(txtdt.Text) Then
            ErrorProvider1.SetError(txtdt, "la designation est obligatoire")
            valide = False
        Else
            A.designation = txtdt.Text.Trim()
        End If
        If Not Double.TryParse(Textprix.Text, prix) Then
            ErrorProvider1.SetError(Textprix, "le prix doit etre un nombre")
            valide = False
        Else
            A.prix = prix
        End If
        If Not Integer.TryParse(Textqt.Text, quantite) Then
            ErrorProvider1.SetError(Textqt, "vous devez entrer un entier")
            valide = False
        Else
            A.quantite = quantite
        End If

        Return valide
    End Function
End Class