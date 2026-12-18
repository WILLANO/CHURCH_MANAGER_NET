Public Class ErrorForm

    Private Sub ErrorForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Media.SystemSounds.Asterisk.Play()
        Me.Size = New Size(470, 180)
        Me.Panel.Visible = isDebug
        Me.DetailsButton.Visible = isDebug
        Me.DetailsButton.Text = "+ Detail"

    End Sub

    Private Sub DetailsButton_Click(sender As Object, e As EventArgs) Handles DetailsButton.Click

        If Me.DetailsButton.Text = "+ Detail" Then
            Me.Size = New Size(470, 390)
            Me.Panel.Visible = True
            Me.DetailsButton.Text = "- Minimize"
        Else
            Me.Size = New Size(470, 160)
            Me.Panel.Visible = False
            Me.DetailsButton.Text = "+ Detail"
        End If

    End Sub

End Class