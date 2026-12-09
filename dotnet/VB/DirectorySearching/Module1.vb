Imports System.IO

Module Module1

    Sub Main(args As String())
        If args.Length <> 2 Then
            Console.WriteLine("Please tell me the directory to search and the pattern to match!")
        Else
            Dim dir As String = args(0)
            Dim pattern As String = args(1)

            Dim searchResults As String() = Directory.GetFiles(dir, pattern, SearchOption.AllDirectories)

            For Each searchResult In searchResults
                Console.WriteLine(searchResult)
            Next
        End If
    End Sub

End Module
