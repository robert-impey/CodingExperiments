Imports System.IO
Imports System.Text.RegularExpressions
Imports System.Text

Public Class Main

    Private Sub OpenToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OpenToolStripMenuItem.Click
        Dim OpenFileDialog = New System.Windows.Forms.OpenFileDialog()

        If OpenFileDialog.ShowDialog() = System.Windows.Forms.DialogResult.OK Then
            FileNameLabel.Text = OpenFileDialog.FileName()
            DisplayAll()
        End If
    End Sub

    Private Sub CloseToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloseToolStripMenuItem.Click
        OutputTextBox.Text = ""
        FileNameLabel.Text = ""
    End Sub

    Private Sub DisplayAllToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DisplayAllToolStripMenuItem.Click
        DisplayAll()
    End Sub

    Private Sub DisplayUniqueIPsToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DisplayUniqueIPsToolStripMenuItem.Click
        DisplayUniqueIPs()
    End Sub

    Private Function GetFileStreamReader() As StreamReader
        Return New StreamReader(FileNameLabel.Text)
    End Function

    Private Sub DisplayAll()
        Using FileStreamReader As StreamReader = GetFileStreamReader()
            OutputTextBox.Text = FileStreamReader.ReadToEnd()
        End Using
    End Sub

    Private Sub DisplayUniqueIPs()
        Dim FileStreamReader As StreamReader = GetFileStreamReader()

        Dim Ips As New SortedSet(Of String)()

        Dim RegExp = New Regex("^((?:\d+)(?:\.\d+){3}) ", System.Text.RegularExpressions.RegexOptions.IgnoreCase)

        Using FileStreamReader
            Do While FileStreamReader.Peek() <> -1
                Dim TextLine As String = FileStreamReader.ReadLine()

                If RegExp.IsMatch(TextLine) Then
                    Dim IpMatch As Match = RegExp.Match(TextLine)
                    Ips.Add(IpMatch.Value.Trim())
                End If
            Loop
        End Using

        OutputTextBox.Text = String.Join(Environment.NewLine, Ips)
    End Sub
End Class
