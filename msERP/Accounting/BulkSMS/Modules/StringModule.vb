Module StringModule

    Public Function extractFields(ByVal msg As String, ByVal main As Boolean)
        Dim isValue As Boolean = False
        Dim value As String = String.Empty
        Dim field As String = String.Empty
        Dim i As Integer = 0 'for marking duplicate position
        For Each s As String In msg
            If s = " " Then
                isValue = False
            ElseIf s = "<" Then
                isValue = True
            End If
            If isValue Then value &= s Else value = String.Empty
            If value.Contains("<<") AndAlso value.Contains(">>") Then
                isValue = False
                'If fields = "" Then fields = value Else fields &= "," & value
                'value = value.Substring(value.IndexOf("<<") + 2, value.IndexOf(">>") - 2)
                If field = "" Then
                    field = value
                Else
                    'test if this is already added, mark its position for deleting
                    'If field.Contains(value) Then DelPos = i
                    field &= "," & value
                End If
                value = String.Empty
            End If
        Next

        Return field

    End Function

End Module
