Public Class OtherConvertSelect

    Private Sub OtherConvertSelect_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        _SelectedClientID = 0
        Me.ClientCategoryBindingSource.Filter = "CategoryID = 1 Or CategoryID = 2" ' or CategoryID = 8"
        Me.ClientCategoryTableAdapter.Fill(Me.MainDataSet.ClientCategory)

    End Sub

    Private Sub OK_Button_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OK_Button.Click

        If ClientValidate() = True Then

            _SelectedClientID = Me.ClientCategComboBox.SelectedValue
            Me.Close()

        End If

    End Sub

    Private Function ClientValidate() As Boolean

        If Me.ClientCategComboBox.SelectedValue = 0 Then
            StatusLabel.Text = "Select Client Category...!!"
            StatusLabel.ForeColor = Color.Red
        Else
            ClientValidate = True
        End If

    End Function

    Private Sub Cancel_Button_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Cancel_Button.Click

        _SelectedClientID = 0
        Me.Close()

    End Sub

    Private Sub ClientCategComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ClientCategComboBox.SelectedIndexChanged

        StatusLabel.Text = "Ready"
        StatusLabel.ForeColor = Color.Black

    End Sub

End Class