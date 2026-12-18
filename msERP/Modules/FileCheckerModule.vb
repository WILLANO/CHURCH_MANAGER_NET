Imports System.IO
Imports System.Diagnostics
Imports System.Drawing.Imaging

Module FileHelper
    ' Helper function to check if a file is an image
    Public Function IsImageFile(filePath As String) As Boolean
        Try
            Using img = Image.FromFile(filePath)
                Return True
            End Using
        Catch ex As Exception
            Return False
        End Try
    End Function

    ' Helper function to check if a file is a PDF
    Public Function IsPdfFile(filePath As String) As Boolean
        Return Path.GetExtension(filePath).ToLower() = ".pdf"
    End Function
End Module
