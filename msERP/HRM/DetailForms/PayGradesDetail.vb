Public Class PayGradesDetail

    Dim MyPayGradeID As Integer

    Public Property PayGradeID() As Integer

        Get
            Return MyPayGradeID
        End Get

        Set(ByVal value As Integer)
            MyPayGradeID = value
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

    Private Sub PayGradesDetail_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()

    End Sub

    Private Sub PayGradesDetail_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        If PayGradeID > 0 Then

            Me.PayGradesTableAdapter.Fill(Me.MyDataset.PayGrades)

            With PayGradesBindingSource
                .Filter = "PayGradeID = " & MyPayGradeID
                .ResetBindings(True)
            End With

        End If
    End Sub

    Private Sub SaveButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveButton.Click

        Dim RowsAffected As Integer
        Dim PayGradesRow As MainDataset.PayGradesRow

        If CloneCheckBox.Checked = True Then
            MyPayGradeID = 0
        End If

        If MyPayGradeID = 0 Then
            PayGradesRow = MyDataset.PayGrades.NewPayGradesRow

            With PayGradesRow
                .PayGrd = Me.PayGrdTextBox.Text
            End With

            Me.MyDataset.PayGrades.AddPayGradesRow(PayGradesRow)
            RowsAffected = Me.PayGradesTableAdapter.Update(Me.MyDataset.PayGrades)

        Else ' Edit begins Here
            PayGradesRow = MyDataset.PayGrades.FindByPayGradeID(MyPayGradeID)

            With PayGradesRow
                .BeginEdit()
                .PayGrd = Me.PayGrdTextBox.Text
                .EndEdit()

            End With

            RowsAffected = Me.PayGradesTableAdapter.Update(Me.MyDataset.PayGrades)

        End If

        If RowsAffected > 0 Then
            MainMDI.StatusLabel.Text = "Record succesfully Updated"
        Else
            MainMDI.StatusLabel.Text = "No record was updated"
        End If

        Call RefreshPayGradesList()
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