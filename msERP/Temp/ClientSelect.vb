Public Class ClientSelect

    Private Sub Client_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        _SelectedClientID = 0
        Me.CustomersCategoryBindingSource.Filter = "CategoryID = 1"
        Me.SuppliersCategoryBindingSource.Filter = "CategoryID = 2"
        Me.ClientCategoryTableAdapter.Fill(Me.MyDataSet.ClientCategory)

        If ClientCat = 1 Then 'Customers

            Me.CustomersCategComboBox.Visible = True
            Me.SuppliersCategComboBox.Visible = False

        ElseIf ClientCat = 2 Then 'Suppliers

            Me.CustomersCategComboBox.Visible = False
            Me.SuppliersCategComboBox.Visible = True

        Else

            Me.SuppliersCategoryBindingSource.Filter = "CategoryID = 1 Or CategoryID = 2 or CategoryID = 8 or CategoryID = 9"
            Me.CustomersCategComboBox.Visible = False
            Me.SuppliersCategComboBox.Visible = True

        End If

    End Sub

    Private Sub OK_Button_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OK_Button.Click

        If ClientValidate() = True Then
            If Me.CustomersCategComboBox.Visible = True Then
                _SelectedClientID = Me.CustomersCategComboBox.SelectedValue
            ElseIf Me.SuppliersCategComboBox.Visible = True Then
                _SelectedClientID = Me.SuppliersCategComboBox.SelectedValue
            End If
            Me.Close()
            Clientresult = 1
        End If

    End Sub

    Private Sub Cancel_Button_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Cancel_Button.Click

        _SelectedClientID = 0
        Clientresult = 0
        Me.Close()

    End Sub

    Private Function ClientValidate() As Boolean

        If Me.CustomersCategComboBox.Visible = True And Me.CustomersCategComboBox.SelectedValue = 0 Then
            StatusLabel.Text = "Select Client Category...!!"
            StatusLabel.ForeColor = Color.Red
        ElseIf Me.SuppliersCategComboBox.Visible = True And Me.SuppliersCategComboBox.SelectedValue = 0 Then
            StatusLabel.Text = "Select Client Category...!!"
            StatusLabel.ForeColor = Color.Red
        Else
            ClientValidate = True
        End If

    End Function

    Private Sub CustomersCategComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CustomersCategComboBox.SelectedIndexChanged
        StatusLabel.Text = "Status"
        StatusLabel.ForeColor = Color.Black
    End Sub

    Private Sub SuppliersCategComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SuppliersCategComboBox.SelectedIndexChanged
        StatusLabel.Text = "Status"
        StatusLabel.ForeColor = Color.Black
    End Sub

End Class