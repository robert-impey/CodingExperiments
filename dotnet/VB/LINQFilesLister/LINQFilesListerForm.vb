Imports System.IO
Imports System.Linq
Imports System.Windows.Forms

Public Class LINQFilesListerForm
    Private Sub DirectoryToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DirectoryToolStripMenuItem.Click
        Dim listedFolderBrowserDialog As New FolderBrowserDialog()
        With listedFolderBrowserDialog
            .RootFolder = Environment.SpecialFolder.Desktop
            .SelectedPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop)
            .Description = "Select the directory to list"
            If .ShowDialog = DialogResult.OK Then
                Dim files = From file In Directory.GetFiles(.SelectedPath) _
                            Order By file _
                            Select file

                Dim filesInfo = From file In files _
                                Select New FileInfo(file)

                Dim myInfo = From fileInfo In filesInfo _
                             Select New With {
                                 .Name = fileInfo.Name,
                                 .Length = fileInfo.Length,
                                 .IsReadOnly = fileInfo.IsReadOnly,
                                 .Exists = fileInfo.Exists,
                                 .Extension = fileInfo.Extension,
                                 .CreationTimeUtc = fileInfo.CreationTimeUtc,
                                 .LastAccessTimeUtc = fileInfo.LastAccessTimeUtc,
                                 .LastWriteTimeUtc = fileInfo.LastWriteTimeUtc
                             }

                Me.filesDataGridView.DataSource = myInfo.ToList()
            End If
        End With
    End Sub
End Class
