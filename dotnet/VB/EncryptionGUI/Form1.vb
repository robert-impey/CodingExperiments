Public Class Form1

    Private Sub encryptButton_Click(sender As Object, e As EventArgs) Handles encryptButton.Click
        Dim plainText = inputTextBox.Text
        Dim cipherText As New System.Text.StringBuilder(plainText.Length)

        For Each letter As Char In plainText
            cipherText.Append(Chr(Asc(letter) + 1))
        Next

        outputTextBox.Text = cipherText.ToString()
    End Sub
End Class
