Public Class EmpAllowDedList

    Private _employeeID As Integer
    Private _allow As Boolean

#Region "PropertySettings"

    Public Property EmployeeID() As Integer
        Get
            Return _employeeID
        End Get
        Set(ByVal value As Integer)
            _employeeID = value
        End Set

    End Property

    Public Property Allow() As Boolean
        Get
            Return _allow
        End Get
        Set(ByVal value As Boolean)
            _allow = value
        End Set
    End Property

#End Region

    Private Sub EmpAllowDedList_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub EmpAllowDedList_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        Call RefreshEmpDeductionsList()

    End Sub

    Private Sub EmpAllowDedList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.EmployeeBindingSource.Filter = "isEmployee = True"

        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)
        Me.EmpPayeeTableAdapter.Fill(Me.MyDataSet.EmpPayee)

        If Allow = True Then
            Me.EmpAllowancesTableAdapter.Fill(Me.MyDataSet.EmpAllowances)
            Me.EmpAllowancesBindingSource.Filter = "EmployeeID = " & _employeeID
            Me.EmployeeBindingSource3.ResetBindings(True) 'why?
            Me.TabControl1.TabPages.Remove(DeductionTab)
        Else
            Me.EmpDeductionsTableAdapter.Fill(Me.MyDataSet.EmpDeductions)
            Me.EmpDeductionsBindingSource.Filter = "EmployeeID = " & _employeeID
            Me.EmployeeBindingSource1.ResetBindings(True)
            Me.TabControl1.TabPages.Remove(AllowanceTab)
        End If

        Me.EmpDeductionsDataGridDedID.Visible = False
        Me.EmpAllowancesDataGridAllowID.Visible = False

    End Sub

    Private Sub AddButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddButton.Click

        If Me.AllowanceTab.Focus = True Then
            AddEmpAllowances()
        Else
            AddEmpDeductions()
        End If

    End Sub

    Private Sub EditButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditButton.Click
        If Me.AllowanceTab.Focus = True Then
            If Me.EmpAllowancesDataGridView.RowCount = 0 Then
                MessageBox.Show("Sorry, there is no item for this action", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Else
                EditEmpAllowances(Me.EmpAllowancesDataGridView.CurrentRow.Cells(0).Value)
            End If
        Else
            If Me.EmpDeductionsDataGridView.RowCount = 0 Then
                MessageBox.Show("Sorry, there is no item for this action", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Else
                EditEmpDeductions(Me.EmpDeductionsDataGridView.CurrentRow.Cells(0).Value)
            End If
        End If
    End Sub

    Private Sub CloneButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloneButton.Click
        If Me.AllowanceTab.Focus = True Then
            If Me.EmpAllowancesDataGridView.RowCount = 0 Then
                MessageBox.Show("Sorry, there is no item for this action", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Else
                CloneEmpAllowances(Me.EmpAllowancesDataGridView.CurrentRow.Cells(0).Value)
            End If
        Else
            If Me.EmpDeductionsDataGridView.RowCount = 0 Then
                MessageBox.Show("Sorry, there is no item for this action", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Else
                CloneEmpDeductions(Me.EmpDeductionsDataGridView.CurrentRow.Cells(0).Value)
            End If
        End If
    End Sub

    Private Sub DeleteButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DeleteButton.Click
        If Me.AllowanceTab.Focus = True Then
            If Me.EmpAllowancesDataGridView.RowCount = 0 Then
                MessageBox.Show("Sorry, there is no item for this action", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Else
                DeleteEmpAllowances(Me.EmpAllowancesDataGridView.CurrentRow.Cells(0).Value)
            End If
        Else
            If Me.EmpDeductionsDataGridView.RowCount = 0 Then
                MessageBox.Show("Sorry, there is no item for this action", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Else
                DeleteEmpDeductions(Me.EmpDeductionsDataGridView.CurrentRow.Cells(0).Value)
            End If
        End If
    End Sub

    Private Sub TabControl1_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles TabControl1.SelectedIndexChanged

        Me.EmpDeductionsDataGridDedID.Visible = False
        Me.EmpAllowancesDataGridAllowID.Visible = False

    End Sub

    Private Sub EmpAllowancesDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles EmpAllowancesDataGridView.CellContentClick

    End Sub

    Private Sub EmpDeductionsDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles EmpDeductionsDataGridView.CellContentClick

    End Sub

    Private Sub EmpAllowancesDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles EmpAllowancesDataGridView.DataError
        MainMDI.StatusLabel.Text = "Data is missing in the list!"
    End Sub

    Private Sub EmpDeductionsDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles EmpDeductionsDataGridView.DataError
        MainMDI.StatusLabel.Text = "Data is missing in the list!"
    End Sub

End Class