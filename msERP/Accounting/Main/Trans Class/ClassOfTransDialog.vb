
Public Class ClassOfTransDialog

    Private _classID As Integer

#Region "Property Settings"

    Public Property DataSource() As MainDataSet
        Get
            Return MyDataSet
        End Get
        Set(ByVal value As MainDataSet)
            MyDataSet = value
        End Set
    End Property

    Public Property ClassID() As Integer
        Get
            Return _classID
        End Get
        Set(ByVal value As Integer)
            _classID = value
        End Set
    End Property

#End Region

    Private Sub ClassOfTransDialog_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()

    End Sub

    Private Sub ClassOfTransDialog_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        If _classID > 0 Then

            'fill table adapter 
            Me.ClassOfTransTableAdapter.Fill(Me.MyDataSet.ClassOfTrans)

            With ClassOfTransBindingSource
                .DataSource = MyDataSet
                .DataMember = "ClassOfTrans"
                .Filter = "ClassID = " & _classID.ToString()
                .ResetBindings(True)
            End With

        End If

    End Sub

    Private Sub SaveButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveButton.Click

        Dim rowsAffected As Integer = 0

        Dim ClassRow As MainDataSet.ClassOfTransRow

        'check if it is clone
        If Me.CloneCheckBox.Checked = True Then 'this is a clone
            _classID = 0
        End If

        If _classID = 0 Then

            ClassRow = MyDataSet.ClassOfTrans.NewClassOfTransRow

            With ClassRow

                .ClassOfTrans = Me.ClassOfTransTextBox.Text
                .Description = Me.DescriptionTextBox.Text

                .CompanyID = MyCompanyID
                .LastEdited = Date.Now()

            End With

            MyDataSet.ClassOfTrans.AddClassOfTransRow(ClassRow)

            Try
                rowsAffected = Me.ClassOfTransTableAdapter.Update(Me.MyDataSet.ClassOfTrans)

                If rowsAffected > 0 Then
                    Call AddSuccessMessage()
                Else
                    Call ProblemMessage()
                End If

            Catch ex As Exception
                MessageBox.Show("Problem creating Class of Transaction: " & ex.Message)
            End Try

        Else

            ClassRow = MyDataSet.ClassOfTrans.FindByClassID(_classID)

            With ClassRow
                .BeginEdit()

                .ClassOfTrans = Me.ClassOfTransTextBox.Text
                .Description = Me.DescriptionTextBox.Text

                .CompanyID = MyCompanyID
                .LastEdited = Date.Now()

                .EndEdit()
            End With


            Try
                rowsAffected = Me.ClassOfTransTableAdapter.Update(Me.MyDataSet.ClassOfTrans)

                If rowsAffected > 0 Then
                    Call EditSuccessMessage()
                Else
                    Call ProblemMessage()
                End If

            Catch ex As Exception
                MessageBox.Show("Problem Updating Class of Transaction: " & ex.Message)
            End Try

        End If

        Call RefreshClassList()

        Me.Close()

    End Sub

    Private Sub CancelBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CancelBtn.Click

        MainMDI.StatusLabel.Text = "Ready"
        Me.Close()

    End Sub

End Class