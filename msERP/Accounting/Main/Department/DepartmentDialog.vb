Public Class DepartmentDialog

    Private _departID As Integer

#Region "Property Settings"

    Public Property DataSource() As MainDataSet
        Get
            Return MyDataSet
        End Get
        Set(ByVal value As MainDataSet)
            MyDataSet = value
        End Set
    End Property

    Public Property DepartID() As Integer
        Get
            Return _departID
        End Get
        Set(ByVal value As Integer)
            _departID = value
        End Set
    End Property

#End Region

    Private Sub DepartmentDialog_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()

    End Sub

    Private Sub DepartmentDialog_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load


        If _departID > 0 Then

            'fill tableadapter 
            Me.DepartmentTableAdapter.Fill(Me.MyDataSet.Department)

            With DepartmentBindingSource
                .DataSource = MyDataSet
                .DataMember = "Department"
                .Filter = "DepartID = " & _departID.ToString()
                .ResetBindings(True)
            End With

        End If

        If Me.DepartmentTextBox.Text = "" Then
            SaveButton.Enabled = False
        Else
            SaveButton.Enabled = True
        End If


    End Sub

    Private Sub SaveButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveButton.Click

        If Me.DepartmentTextBox.Text = "" Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Specify Department Name"
            Me.DepartmentTextBox.Focus()

        Else

            Dim rowsAffected As Integer = 0

            Dim deptRow As MainDataSet.DepartmentRow

            'check if it is clone
            If Me.CloneCheckBox.Checked = True Then 'this is a clone
                _departID = 0
            End If

            If _departID = 0 Then

                deptRow = MyDataSet.Department.NewDepartmentRow

                With deptRow

                    .Department = DepartmentTextBox.Text
                    .Description = DescriptionTextBox.Text

                    .CompanyID = MyCompanyID
                    .LastUpdated = Date.Now()

                End With

                MyDataSet.Department.AddDepartmentRow(deptRow)

                Try
                    rowsAffected = Me.DepartmentTableAdapter.Update(Me.MyDataSet)

                    If rowsAffected > 0 Then
                        Call AddSuccessMessage()
                    Else
                        Call ProblemMessage()
                    End If

                Catch ex As Exception
                    MessageBox.Show("Problem creating Department: " & ex.Message)
                End Try

            Else

                deptRow = MyDataSet.Department.FindByDepartID(_departID)

                With deptRow
                    .BeginEdit()

                    .Department = DepartmentTextBox.Text
                    .Description = DescriptionTextBox.Text

                    .CompanyID = MyCompanyID
                    .LastUpdated = Date.Now()

                    .EndEdit()
                End With


                Try
                    rowsAffected = Me.DepartmentTableAdapter.Update(Me.MyDataSet)

                    If rowsAffected > 0 Then
                        Call EditSuccessMessage()
                    Else
                        Call ProblemMessage()
                    End If

                Catch ex As Exception
                    MessageBox.Show("Problem Updating Department: " & ex.Message)
                End Try

            End If

            Call RefreshDepartmentList()
            Me.Close()

        End If

    End Sub

    Private Sub CancelBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CancelBtn.Click

        MainMDI.StatusLabel.Text = "Ready"
        Me.Close()

    End Sub

    Private Sub DepartmentTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DepartmentTextBox.TextChanged

        If Me.DepartmentTextBox.Text = "" Then
            SaveButton.Enabled = False
        Else
            SaveButton.Enabled = True
        End If

    End Sub

End Class