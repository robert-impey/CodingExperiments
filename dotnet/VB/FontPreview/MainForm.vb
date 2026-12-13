Public Class MainForm

    Private Sub displayButton_Click(sender As Object, e As EventArgs) Handles displayButton.Click
        Dim input As String = inputTextBox.Text
        Dim output As String = input
        outputTextBox.Text = output
    End Sub
End Class
