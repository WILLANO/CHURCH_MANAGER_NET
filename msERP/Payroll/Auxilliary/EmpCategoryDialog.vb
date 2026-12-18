
Public Class EmpCategoryDialog

    Private _categoryID As Integer

#Region "PropertySettings"

    Public Property DataSource() As MainDataSet
        Get
            Return MyDataSet
        End Get
        Set(ByVal value As MainDataSet)
            MyDataSet = value
        End Set
    End Property

    Public Property CategoryID() As Integer
        Get
            Return _categoryID
        End Get
        Set(ByVal value As Integer)
            _categoryID = value
        End Set

    End Property

#End Region

    Private Sub EmpCategoryDialog_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()

    End Sub

    Private Sub EmpCategoryDialog_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        If _categoryID > 0 Then
            'tableadapter to refill the dialog fields
            Me.EmpCategoryTableAdapter.Fill(Me.MyDataSet.EmpCategory)

            With Me.EmpCategoryBindingSource
                .DataSource = MyDataSet
                .DataMember = "EmpCategory"
                .Filter = "EmpCatID = " & _categoryID.ToString()
                .ResetBindings(True)
            End With

        End If

        'set SaveButton's 'DialogResult' property to 'OK'; and CancelBtn to 'Cancel'
        SaveButton.DialogResult = Windows.Forms.DialogResult.OK
        CancelBtn.DialogResult = Windows.Forms.DialogResult.Cancel

    End Sub

    Private Sub SaveButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveButton.Click

        If Me.CategoryTextBox.Text = "" Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Specify Category"
            Me.CategoryTextBox.Focus()
            Exit Sub
        End If

        Dim CategoryRow As MainDataSet.EmpCategoryRow

        'check if it is clone
        If Me.CloneCheckBox.Checked = True Then 'this is a clone
            _categoryID = 0
        End If

        'check if it is a new record or edit
        If _categoryID = 0 Then 'new record
            CategoryRow = MyDataSet.EmpCategory.NewEmpCategoryRow()

            With CategoryRow

                .Category = Me.CategoryTextBox.Text
                .LastUpdated = Date.Now()

            End With

            MyDataSet.EmpCategory.AddEmpCategoryRow(CategoryRow)

        Else

            'possible errors: table primary key not set; form's dataset not renamed
            CategoryRow = MyDataSet.EmpCategory.FindByEmpCatID(_categoryID)

            With CategoryRow

                .BeginEdit()

                .Category = Me.CategoryTextBox.Text
                .LastUpdated = Date.Now()

                .EndEdit()

            End With

        End If

        Me.Close()

    End Sub

    Private Sub CancelBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CancelBtn.Click

        Me.Close()

    End Sub

    Private Sub CategoryTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CategoryTextBox.TextChanged
        MainMDI.StatusLabel.Text = "Ready"
    End Sub
End Class