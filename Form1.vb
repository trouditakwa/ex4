Public Class Form1
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles btn1.Click
        Dim ph As String
        ph = txtph.Text
        If ph = "" Then
            MessageBox.Show("erreur")
        Else
            txtph.Text = ph.ToUpper()
        End If
    End Sub

    Private Sub btn2_Click(sender As Object, e As EventArgs) Handles btn2.Click
        Dim ph As String
        ph = txtph.Text
        If ph = "" Then
            MessageBox.Show("errur")
        Else
            txtphn.Text = ph.ToLower()
        End If
    End Sub

    Private Sub btn3_Click(sender As Object, e As EventArgs) Handles btn3.Click
        Dim ph As String
        ph = txtph.Text
        If ph = "" Then
            MessageBox.Show("erreur")
        Else
            txtphn.Text = ph.Length
        End If
    End Sub

    Private Sub btn4_Click(sender As Object, e As EventArgs) Handles btn4.Click
        Dim ph As String
        Dim s As String
        Dim i As Integer
        Dim ch As String
        ph = txtph.Text
        If ph = "" Then
            MessageBox.Show("erreur")
        Else
            s = InputBox("donner le mot:")
            i = ph.IndexOf(s)
            If i = -1 Then
                MessageBox.Show("ce mot n'existe pas dans la phrase.")
            End If
            ch = InputBox("donner le nouveau mot:")
            ph = ph.Replace(s, ch)
            txtphn.Text = ph
        End If
    End Sub

    Private Sub btn5_Click(sender As Object, e As EventArgs) Handles btn5.Click
        Dim ph As String
        ph = txtph.Text
        If ph = "" Then
            MessageBox.Show("erreur")
        Else
            txtphn.Text = ""
        End If
    End Sub
End Class
