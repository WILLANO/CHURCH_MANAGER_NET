Public Class frmLeaveList

    Private Sub frmLeaveList_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub frmLeaveList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        crViewer.ReportSource = SourcePath & "\AppData\crLeaveList.rpt"

    End Sub

End Class