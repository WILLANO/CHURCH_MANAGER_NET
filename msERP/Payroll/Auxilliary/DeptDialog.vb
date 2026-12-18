Public Class DeptDialog

    Private _deptID As Integer = 0

#Region "PropertySettings"

    Public Property DataSource() As MainDataSet
        Get
            Return MyDataSet
        End Get
        Set(ByVal value As MainDataSet)
            MyDataSet = value
        End Set
    End Property

    Public Property DeptID() As Integer
        Get
            Return _deptID
        End Get
        Set(ByVal value As Integer)
            _deptID = value
        End Set
    End Property

#End Region

    Private Sub DeptDialog_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()

    End Sub

    Private Sub DepartmentDialog_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        'DeptIDTextBox.Text = _deptID
        'DepartmentTextBox.Text = _department

        If _deptID > 0 Then

            'fill tableadapter 
            Me.DepartmentTableAdapter.Fill(Me.MyDataSet.Department)

            With DepartmentBindingSource
                .DataSource = MyDataSet
                .DataMember = "Department"
                .Filter = "DepartID = " & _deptID.ToString()
                .ResetBindings(True)
            End With

        End If

    End Sub

    Private Sub Save_Button_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Save_Button.Click

        If Me.DepartmentTextBox.Text = "" Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Specify Department Name"
            Me.DepartmentTextBox.Focus()
            Exit Sub
        End If

        Dim rowsAffected As Integer = 0

        Dim deptRow As MainDataSet.DepartmentRow

        'check if it is clone
        If Me.CloneCheckBox.Checked = True Then 'this is a clone
            _deptID = 0
        End If

        If _deptID = 0 Then

            deptRow = MyDataSet.Department.NewDepartmentRow

            With deptRow
                .Department = DepartmentTextBox.Text
                .Description = DescriptionTextBox.Text
                .LastUpdated = Date.Now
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

            deptRow = MyDataSet.Department.FindByDepartID(_deptID)

            With deptRow
                .BeginEdit()

                .Department = DepartmentTextBox.Text
                .Description = DescriptionTextBox.Text
                .LastUpdated = Date.Now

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
        EmployeeDialog.DepartmentTableAdapter.Fill(EmployeeDialog.MyDataSet.Department)

        Call refreshDept()

        Me.Close()

    End Sub

    Private Sub Cancel_Button_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Cancel_Button.Click

        Me.Close()

    End Sub

    Private Sub DepartmentTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DepartmentTextBox.TextChanged

        MainMDI.StatusLabel.Text = "Ready"

    End Sub
End Class