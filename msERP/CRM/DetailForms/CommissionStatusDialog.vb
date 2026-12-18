Public Class CommissionStatusDialog
    Dim MyStatusID As Integer
#Region "Property Settings"
    Public Property StatusID() As Integer
        Get
            Return MyStatusID

        End Get
        Set(ByVal value As Integer)

            MyStatusID = value

        End Set
    End Property

    Public Property DataSource() As MainDataset
        Get

            Return MyDataset

        End Get

        Set(ByVal value As MainDataset)

            MyDataset = value

        End Set
    End Property
#End Region

    Private Sub CommissionStatusDialog_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed
        Call ListForms()

    End Sub

    ''' <summary>
    ''' Form Load Procedure
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub CommissionStatusDialog_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        If StatusID > 0 Then
            Me.CommissionsStatusTableAdapter.Fill(Me.MyDataset.CommissionsStatus)

            With CommissionsStatusBindingSource

                .Filter = "StatusID = " & MyStatusID
                .ResetBindings(True)

            End With

        End If

    End Sub

    ''' <summary>
    ''' This procedure saves any changes made to the form
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub SaveButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveButton.Click

        Dim RowsAffected As Integer
        Dim CommissionStatusRow As MainDataset.CommissionsStatusRow

        If CloneCheckBox.Checked = True Then
            StatusID = 0
        End If
        If MyStatusID = 0 Then

            CommissionStatusRow = Me.MyDataset.CommissionsStatus.NewCommissionsStatusRow

            With CommissionStatusRow

                .Status = Me.StatusTextBox.Text
                .LastUpdated = Date.Now

            End With

            Me.MyDataset.CommissionsStatus.AddCommissionsStatusRow(CommissionStatusRow)
            RowsAffected = Me.CommissionsStatusTableAdapter.Update(Me.MyDataset.CommissionsStatus)

        Else 'Edit Begins Here

            CommissionStatusRow = Me.MyDataset.CommissionsStatus.FindByStatusID(MyStatusID)

            With CommissionStatusRow
                .BeginEdit()

                .Status = Me.StatusTextBox.Text
                .LastUpdated = Date.Now

                .EndEdit()

            End With

            RowsAffected = Me.CommissionsStatusTableAdapter.Update(Me.MyDataset.CommissionsStatus)

        End If

        If RowsAffected > 0 Then
            MainMDI.StatusLabel.Text = "Record succesfully saved"
        Else
            MainMDI.StatusLabel.Text = "No record was saved"

        End If

        Call RefreshCommissionsStatusList()
        Me.Close()

    End Sub

    Private Sub CancelBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CancelBtn.Click

        Dim Result As DialogResult

        Result = MessageBox.Show("Are you Sure you want to close this form?", "Confirm close", _
               MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If Result = Windows.Forms.DialogResult.Yes Then
            Me.Close()
        Else

        End If


    End Sub
End Class