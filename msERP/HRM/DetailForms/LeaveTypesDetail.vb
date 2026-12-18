Public Class LeaveTypesDetail

    Dim MyLeaveTypeID As Integer

    Public Property LeaveTypeID() As Integer

        Get
            Return MyLeaveTypeID
        End Get

        Set(ByVal value As Integer)
            MyLeaveTypeID = value
        End Set

    End Property

    Public Property Datasource() As MainDataset

        Get
            Return MyDataset
        End Get

        Set(ByVal value As MainDataset)
            MyDataset = value
        End Set

    End Property

    Private Sub LeaveTypesDetail_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()

    End Sub

    Private Sub LeaveTypeDetail_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        If LeaveTypeID > 0 Then

            Me.LeaveTypesTableAdapter.Fill(Me.MyDataset.LeaveTypes)

            With LeaveTypesBindingSource
                .Filter = "LeaveTypeID = " & MyLeaveTypeID
                .ResetBindings(True)
            End With

        End If
    End Sub

    Private Sub SaveButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveButton.Click

        Dim RowsAffected As Integer
        Dim LeaveTypesRow As MainDataset.LeaveTypesRow

        If CloneCheckBox.Checked = True Then
            MyLeaveTypeID = 0
        End If

        If MyLeaveTypeID = 0 Then

            LeaveTypesRow = MyDataset.LeaveTypes.NewLeaveTypesRow

            With LeaveTypesRow
                .LType = Me.LTypeTextBox.Text
            End With

            Me.MyDataset.LeaveTypes.AddLeaveTypesRow(LeaveTypesRow)
            RowsAffected = Me.LeaveTypesTableAdapter.Update(Me.MyDataset.LeaveTypes)

        Else ' Edit begins Here

            LeaveTypesRow = MyDataset.LeaveTypes.FindByLeaveTypeID(MyLeaveTypeID)

            With LeaveTypesRow

                .BeginEdit()
                .LType = Me.LTypeTextBox.Text
                .EndEdit()

            End With

            RowsAffected = Me.LeaveTypesTableAdapter.Update(Me.MyDataset.LeaveTypes)

        End If

        If RowsAffected > 0 Then
            MainMDI.StatusLabel.Text = "Record succesfully Updated"

        Else
            MainMDI.StatusLabel.Text = "No record was updated"
        End If

        Call RefreshLeaveTypesList()

        Me.Close()

    End Sub

    Private Sub CancelBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CancelBtn.Click

        Dim Result As DialogResult

        Result = MessageBox.Show("Are you Sure you want to close this form?", "Confirm close", _
        MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If Result = Windows.Forms.DialogResult.Yes Then
            Me.Close()
        End If

    End Sub

End Class