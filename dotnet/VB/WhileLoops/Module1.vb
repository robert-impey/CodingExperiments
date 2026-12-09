Module Module1

    Sub Main()
        Dim counter As Integer = 1
        Dim sum As Integer = 0

        While counter <= 100
            sum += counter
            Console.WriteLine($"Counter: {counter}")
            counter += 1
        End While

        Console.WriteLine(sum)
    End Sub

End Module
