Public Class SelectExportMode

    Public Sel As Integer = 0


    Private Sub SelectExportMode_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.ExportModeComboBox.SelectedIndex = 0

    End Sub

    Private Sub OK_Button_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OK_Button.Click

        If Me.ExportModeComboBox.SelectedIndex = -1 Then
            System.Console.Beep()
            Me.StatusLabel.Text = "Select the export mode"
            Exit Sub
        End If
        Sel = Me.ExportModeComboBox.SelectedIndex + 1
        Me.Close()

    End Sub

    Private Sub Cancel_Button_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Cancel_Button.Click
        Sel = 0
        Me.Close()
    End Sub
End Class