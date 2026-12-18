' Message filter class (put this in a separate file or at the end of your main form file)
Public Class UserActivityMessageFilter
    Implements IMessageFilter

    Private mainForm As Form

    Public Sub New(ByVal form As Form)
        mainForm = form
    End Sub

    Public Function PreFilterMessage(ByRef m As Message) As Boolean Implements IMessageFilter.PreFilterMessage
        ' Detect mouse and keyboard activity

        If m.Msg >= &H100 And m.Msg <= &H109 Then ' Keyboard messages
            If TypeOf mainForm Is MainMDI Then
                CType(mainForm, MainMDI).ResetIdleTimer()
            End If
        ElseIf m.Msg >= &H200 And m.Msg <= &H20E Then ' Mouse messages
            If TypeOf mainForm Is MainMDI Then
                CType(mainForm, MainMDI).ResetIdleTimer()
            End If
        End If

        Return False
    End Function
End Class