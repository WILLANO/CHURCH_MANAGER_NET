Public Class AssignmentTypesDetail

    Dim MyAssmntTypeID As Integer

    Private Sub AssignmentTypes_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.AssignmentTypesTableAdapter.Fill(Me.MyDataset.AssignmentTypes)

    End Sub

    Private Sub CancelBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CancelBtn.Click

        Dim Result As DialogResult

        Result = MessageBox.Show("Are you Sure you want to close this form?", "Confirm close", _
        MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If Result = Windows.Forms.DialogResult.Yes Then
            Me.Close()
        End If

    End Sub

    Private Sub SaveBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveBtn.Click

        'Call GetCurrentIDs()

        Dim RowsAffected As Integer
        Dim AssmntTypeRow As MainDataset.AssignmentTypesRow

        If CloneCheckBox.Checked = True Then
            MyAssmntTypeID = 0
        End If

        If MyAssmntTypeID = 0 Then

            AssmntTypeRow = MyDataset.AssignmentTypes.NewAssignmentTypesRow

            With AssmntTypeRow

                .AssmntType = Me.AssmntTypeIDTextBox.Text
                .LastUpdated = Date.Now

            End With

            Me.MyDataset.AssignmentTypes.AddAssignmentTypesRow(AssmntTypeRow)
            RowsAffected = Me.AssignmentTypesTableAdapter.Update(Me.MyDataset.AssignmentTypes)

        Else ' Edit egins Here
            AssmntTypeRow = MyDataset.AssignmentTypes.FindByAssmntTypeID(MyAssmntTypeID)

            With AssmntTypeRow

                .BeginEdit()


                .AssmntType = Me.AssmntTypeIDTextBox.Text
                .LastUpdated = Date.Now

                .EndEdit()

            End With

            RowsAffected = Me.AssignmentTypesTableAdapter.Update(Me.MyDataset.AssignmentTypes)

        End If

        If RowsAffected > 0 Then
            MainMDI.StatusLabel.Text = "Record succesfully Updated"
        Else
            MainMDI.StatusLabel.Text = "No record was updated"
        End If

        Call RefreshEquipmentsList()

        Me.Close()
    End Sub

    Private Sub AssignmentTypesBindingNavigatorSaveItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Validate()
        Me.AssignmentTypesBindingSource.EndEdit()
        Me.AssignmentTypesTableAdapter.Update(Me.MyDataset.AssignmentTypes)

    End Sub
End Class