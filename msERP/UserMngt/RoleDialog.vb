Public Class RoleDialog

    Private _roleID As Integer

#Region "Property Settings"

    Public Property DataSource() As MainDataSet
        Get
            Return MyDataSet
        End Get
        Set(ByVal value As MainDataSet)
            MyDataSet = value
        End Set
    End Property

    Public Property RoleID() As Integer
        Get
            Return _roleID
        End Get
        Set(ByVal value As Integer)
            _roleID = value
        End Set
    End Property

#End Region

    Private Sub RoleDialog_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()

    End Sub

    Private Sub RoleDialog_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        If _roleID > 0 Then

            'fill table adapter 
            Me.RoleTableAdapter.Fill(Me.MyDataSet.Role)

            With RoleBindingSource
                .DataSource = MyDataSet
                .DataMember = "Role"
                .Filter = "RoleID = " & _roleID.ToString()
                .ResetBindings(True)
            End With

        End If

    End Sub

    Private Sub SaveButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveButton.Click

        Dim rowsAffected As Integer = 0

        Dim RoleRow As MainDataSet.RoleRow

        'check if it is clone
        If Me.CloneCheckBox.Checked = True Then 'this is a clone
            _roleID = 0
        End If

        If _roleID = 0 Then

            RoleRow = MyDataSet.Role.NewRoleRow

            With RoleRow
                .Role = RoleTextBox.Text
                .Description = DescriptionTextBox.Text
                .LastUpdated = Date.Now()
            End With

            MyDataSet.Role.AddRoleRow(RoleRow)

            Try
                rowsAffected = Me.RoleTableAdapter.Update(Me.MyDataSet)

                If rowsAffected > 0 Then
                    Call AddSuccessMessage()
                Else
                    Call ProblemMessage()
                End If

            Catch ex As Exception
                MessageBox.Show("Problem creating Role: " & ex.Message)
            End Try

        Else

            RoleRow = MyDataSet.Role.FindByRoleID(_roleID)

            With RoleRow
                .BeginEdit()

                .Role = RoleTextBox.Text
                .Description = DescriptionTextBox.Text
                .LastUpdated = Date.Now()

                .EndEdit()
            End With


            Try
                rowsAffected = Me.RoleTableAdapter.Update(Me.MyDataSet)

                If rowsAffected > 0 Then
                    Call EditSuccessMessage()
                Else
                    Call ProblemMessage()
                End If

            Catch ex As Exception
                MessageBox.Show("Problem Updating Role: " & ex.Message)
            End Try

        End If

        Me.Close()

    End Sub

    Private Sub CancelBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CancelBtn.Click
        Me.Close()
    End Sub

End Class