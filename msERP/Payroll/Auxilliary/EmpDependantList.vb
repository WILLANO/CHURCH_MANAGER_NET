Public Class EmpDependantList

    Public _employeeID As Integer
    Dim FrmIsOpen As Boolean = False


    Private Sub EmpDependantList_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        If FrmIsOpen Then

            Call ListForms()
            EmployeeDialog.Activate()
            EmployeeDialog.EmpDependantTableAdapter.Fill(EmployeeDialog.MyDataSet.EmpDependant)
            '  If EmployeeDialog still exists

            If Not IsNothing(EmployeeDialog) Then
                EmployeeDialog.EmpDependantTableAdapter.Fill(EmployeeDialog.MyDataSet.EmpDependant)

                EmployeeDialog.EmployeeID = OldMyEmpID
                Call EmployeeDialog.ResetDependant()
                Call EmployeeDialog.DependantLoad()

            End If

            MainMDI.StatusLabel.Text = "Ready"
            EmployeeDialog.EmpDependantTableAdapter.Fill(EmployeeDialog.MyDataSet.EmpDependant)
            EmployeeDialog.EmployeeTabControl.SelectedTab = EmployeeDialog.EmployeeDetailTab
            EmployeeDialog.EmployeeTabControl.SelectedTab = EmployeeDialog.PayrollInfoTab
            EmployeeDialog.EmployeeTabControl.SelectedTab = EmployeeDialog.FamilyTab
            EmployeeDialog.EmployeeTabControl.SelectedTab = EmployeeDialog.EmployeeDetailTab

        End If

    End Sub

    Private Sub EmpDependantList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        FrmIsOpen = True
        Me.EmployeeBindingSource.Filter = "isEmployee = True"
        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)

        If _employeeID > 0 Then

            'tableadapter to refill the dialog fields
            Me.EmpDependantTableAdapter.Fill(Me.MyDataSet.EmpDependant)

            With EmpDependantBindingSource
                .DataSource = MyDataSet
                .DataMember = "EmpDependant"
                .Filter = "EmployeeID = " & _employeeID.ToString()
                .ResetBindings(True)
            End With

        Else

            Me.EmpDependantTableAdapter.Fill(Me.MyDataSet.EmpDependant)

        End If

    End Sub

    Private Sub AddButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddButton.Click

        Call AddEmpDependant(_employeeID)
        Call RefreshEmpDependantList()

    End Sub

    Private Sub EditButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditButton.Click

        'check if gridview has a list for action. if not, report take no action
        If Me.EmpDependantDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else

            Call EditEmpDependant(Me.EmpDependantDataGridView.CurrentRow.Cells(0).Value)
            Call RefreshEmpDependantList()

        End If

    End Sub

    Private Sub DelButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DelButton.Click

        'check if gridview has a list for action. if not, report take no action
        If Me.EmpDependantDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else

            Call DeleteEmpDependant(Me.EmpDependantDataGridView.CurrentRow.Cells(0).Value)
            Call RefreshEmpDependantList()

        End If

    End Sub

    Private Sub EmpDependantDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles EmpDependantDataGridView.CellContentClick

    End Sub

    Private Sub EmpDependantDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles EmpDependantDataGridView.DataError
        MainMDI.StatusLabel.Text = "Data is missing in the list!"
    End Sub
End Class