Imports System.Collections.Generic
Imports System.Linq

Class MainWindow

    Private Sub ListVhostsButton_Click(sender As Object, e As System.Windows.RoutedEventArgs) Handles listVhostsButton.Click
        Dim Vhosts As IEnumerable(Of Apache2Vhost) = Apache2VhostsDirectory.GetInstance.GetVhosts
        If Not Vhosts Is Nothing Then
            vhostsListView.DataContext = Vhosts.OrderBy(Function(Vhost) Vhost.BaseName)
        End If
    End Sub

End Class
