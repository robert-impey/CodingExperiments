Module Program
    <System.STAThread>
    Public Sub Main()
        System.Windows.Forms.Application.EnableVisualStyles()
        System.Windows.Forms.Application.SetCompatibleTextRenderingDefault(False)
        System.Windows.Forms.Application.Run(New LINQFilesListerForm())
    End Sub
End Module