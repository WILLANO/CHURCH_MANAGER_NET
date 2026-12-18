Public Class msPrintMessageBox

    Private Sub msPrintMessageBox_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        msPrintMessageBoxResult = 0
    End Sub

    Private Sub DontPrintButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DontPrintButton.Click
        msPrintMessageBoxResult = 0
    End Sub

    Private Sub ScreenButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ScreenButton.Click
        msPrintMessageBoxResult = 1
    End Sub

    Private Sub PrinterButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PrinterButton.Click
        msPrintMessageBoxResult = 2
    End Sub

    Private Sub SMSButton_Click(sender As System.Object, e As System.EventArgs) Handles SMSButton.Click
        msPrintMessageBoxResult = 3
    End Sub

    Private Sub EmailButton_Click(sender As System.Object, e As System.EventArgs) Handles EmailButton.Click
        msPrintMessageBoxResult = 4
    End Sub
End Class