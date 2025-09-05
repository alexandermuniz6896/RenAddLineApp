Imports System
Imports System.IO

Module Program
    

    Sub Main(args As String())
        If args.Length < 2 Then
            Console.WriteLine("Usage: RenAddLine <inputfile> <outputfile>")
            Return
        End If

        Dim infile As String = args(0)
        Dim outfile As String = args(1)
        Dim textline As String = ""
        Dim At_EndofFile As Boolean = False
        Dim LineCount As Integer = 0
        Dim custcount As Integer = 1

        Using reader As New StreamReader(infile)
            Using writer As New StreamWriter(outfile, False)
                Get_New_Record(reader, textline, At_EndofFile)
                writer.WriteLine(textline)
                Get_New_Record(reader, textline, At_EndofFile)
                LineCount = 0
                custcount = 1

                Do
                    If LineCount = 0 And custcount = 1 Then
                        writer.WriteLine(textline)
                        writer.WriteLine("                  ")
                        Get_New_Record(reader, textline, At_EndofFile)
                        LineCount += 1

                    ElseIf LineCount = 61 And custcount = 1 Then
                        writer.WriteLine(textline)
                        writer.WriteLine("                  ")
                        Get_New_Record(reader, textline, At_EndofFile)
                        LineCount += 1
                        custcount = 2

                    ElseIf LineCount = 60 And custcount > 1 Then
                        writer.WriteLine(textline)
                        writer.WriteLine("                  ")
                        Get_New_Record(reader, textline, At_EndofFile)
                        LineCount += 2

                    ElseIf LineCount = 64 And custcount > 1 Then
                        writer.WriteLine(textline)
                        Get_New_Record(reader, textline, At_EndofFile)
                        LineCount = 1

                    Else
                        writer.WriteLine(textline)
                        Get_New_Record(reader, textline, At_EndofFile)
                        LineCount += 1
                    End If

                    If At_EndofFile Then
                        End_Of_Job(writer, reader)
                        Exit Do
                    End If

                Loop
            End Using
        End Using
    End Sub

    Sub Get_New_Record(reader As StreamReader, ByRef textline As String, ByRef At_EndofFile As Boolean)
        If reader.EndOfStream Then
            At_EndofFile = True
            textline = ""
        Else
            textline = reader.ReadLine()
            If reader.EndOfStream Then
                At_EndofFile = True
            End If
        End If
    End Sub

    Sub End_Of_Job(writer As StreamWriter, reader As StreamReader)
        writer.WriteLine("                  ")
        writer.Close()
        reader.Close()
    End Sub

End Module
