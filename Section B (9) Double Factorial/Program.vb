Imports System
Imports System.Threading

Module Program
    Sub Main()

        Console.WriteLine("Enter a non-negative integer")

        Dim Input As Integer = Console.ReadLine
        Dim IntOutPut As Double = Input
        Dim StOutPut As String = (Input)

        If Input = 0 Then
            Console.WriteLine(Input & "!! = 0*0 = 1")
            Exit Sub
        End If

        Dim count As Integer = Input - 2

        Do Until count <= 0

            IntOutPut *= count

            StOutPut = (StOutPut & "*" & count)

            count -= 2

        Loop

        Console.WriteLine(Input & "!! = " & StOutPut & " = " & IntOutPut)

    End Sub
End Module
