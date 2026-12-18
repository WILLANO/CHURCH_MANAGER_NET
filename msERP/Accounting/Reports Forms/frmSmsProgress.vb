Public Class frmSmsProgress
    Public Sub UpdateProgress(ByVal recipient As String, ByVal current As Integer, ByVal total As Integer)
        lblRecipient.Text = "Sending to: " & recipient
        lblCounter.Text = "Sending " & current.ToString() & " of " & total.ToString()
        progressBarSms.Value = current
        Application.DoEvents()
    End Sub

    Private Sub frmSmsProgress_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub
End Class
