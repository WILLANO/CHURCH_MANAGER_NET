Public Class BranchesDetail

#Region "Declarations"

    Dim MyBranchID As Integer

#End Region

#Region "Form Properties"

    ''' <summary>
    ''' ID property
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property BranchID() As Integer
        Get
            Return MyBranchID

        End Get
        Set(ByVal value As Integer)

            MyBranchID = value

        End Set
    End Property

    ''' <summary>
    ''' Data Source property
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property DataSource() As MainDataset
        Get
            Return MyDataset

        End Get
        Set(ByVal value As MainDataset)
            MyDataset = value

        End Set
    End Property

    ''' <summary>
    ''' Dispose Procedure
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub BranchesDetail_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()

    End Sub

#End Region

    ''' <summary>
    ''' Form Load Procedure
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub BranchesDetail_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        If BranchID > 0 Then

            Me.BranchesTableAdapter.Fill(Me.MyDataset.Branches)

            With BranchesBindingSource

                .Filter = "BranchID = " & MyBranchID
                .ResetBindings(True)

            End With

        End If

    End Sub

    ''' <summary>
    ''' Save procedure
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    ''' 

    Private Sub SaveButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveButton.Click

        Dim RowsAffected As Integer
        Dim BranchesRow As MainDataset.BranchesRow

        If CloneCheckBox.Checked = True Then
            MyBranchID = 0
        End If

        'Dim MyNewID As Integer = 0

        'Dim t As Integer = 0
        'Dim GridArray(t, 0, 0)

        'Dim it As Integer = 0
        'Dim ir As Integer = 0
        'Dim ic As Integer = 0

        'Dim dg As New DataGridView
        'Dim r As Integer = 0
        'Dim c As Integer = 0

        'Dim maxR As Integer = 0
        'Dim maxC As Integer = 0

        'ReDim GridArray(t - 1, maxR - 1, maxC - 1)

        ''Check if it is a clone; then populate the Grids records in an arrays 
        'If MyBranchID = 0 Or Me.CloneCheckBox.Checked = True Then
        '    'RESETS THE COLUMN AND ROW COUNT
        '    ic = 0
        '    ir = 0
        '    it = 0

        '    Dim trc(t, t, t)

        '    'Loop the row in the grid
        '    Do While it < t 'loop for tabs

        '        If it = 0 Then
        '            dg = Me.EmployeesDataGridView
        '        End If

        '        r = dg.RowCount - 1
        '        c = dg.ColumnCount
        '        trc(it, it, it) = r
        '        trc(it, it, it + 1) = c

        '        ir = 0
        '        Do While ir < r 'loop for rows

        '            ic = 0
        '            'loop the columns in the selected row
        '            Do While ic < c 'loop for columns
        '                'Assign the values to the array
        '                GridArray(it, ir, ic) = dg(ic, ir).Value
        '                'Increament the column count
        '                ic += 1
        '            Loop 'loop for columns
        '            'Increament the row count
        '            ir += 1
        '        Loop 'loop for rows
        '        it += 1
        '    Loop 'loop for tabs
        'End If

        If MyBranchID = 0 Then

            BranchesRow = MyDataset.Branches.NewBranchesRow

            With BranchesRow

                .Branch = Me.BranchTextBox.Text
                .Manager = Me.ManagerTextBox.Text
                .Tel = Me.TelTextBox.Text
                .Email = Me.EmailTextBox.Text
                .LastUpdated = Date.Now

            End With

            Me.MyDataset.Branches.AddBranchesRow(BranchesRow)
            RowsAffected = Me.BranchesTableAdapter.Update(Me.MyDataset.Branches)

            'Dim MyDataset As New HRMTypedDataSet
            'Dim maxID As Integer = 0

            'With MyDataset

            '    Call .GetNewID()
            '    maxID = .NewID

            'End With

            'it = 0
            'ic = 0
            'ir = 0

            'Do While it < t 'loop for tabs

            '    If it = 0 Then
            '        dg = Me.EmployeesDataGridView

            '    End If

            '    r = dg.RowCount - 1
            '    c = dg.ColumnCount

            '    ir = 0
            '    Do While ir < r 'loop for rows

            '        ic = 1
            '        'loop the columns in the selected row
            '        Do While ic < c 'loop for columns
            '            'Assign the values to the array
            '            If ic = 1 Then
            '                dg(ic, ir).Value = maxID
            '            Else
            '                GridArray(it, ir, ic) = dg(ic, ir).Value
            '            End If
            '            'Increament the column count
            '            ic += 1
            '        Loop 'loop for columns
            '        'Increament the row count
            '        ir += 1
            '    Loop 'loop for rows
            '    it += 1
            'Loop 'loop for tabs


            'Me.Validate()

            'Me.EmployeesBindingSource.EndEdit()
            'Me.EmployeeTableAdapter.Update(Me.MyDataset.Employee)

        Else ' Edit Begins Here

            BranchesRow = MyDataset.Branches.FindByBranchID(MyBranchID)

            With BranchesRow

                .BeginEdit()
                .Branch = Me.BranchTextBox.Text
                .Manager = Me.ManagerTextBox.Text
                .Tel = Me.TelTextBox.Text
                .Email = Me.EmailTextBox.Text
                .LastUpdated = Date.Now
                .EndEdit()


            End With

            RowsAffected = Me.BranchesTableAdapter.Update(Me.MyDataset.Branches)

        End If

        If RowsAffected > 0 Then

            MainMDI.StatusLabel.Text = "Record succesfully Updated"
        Else
            MainMDI.StatusLabel.Text = "No record was updated"
        End If
        Call RefreshBranchesList()
        Me.Close()


    End Sub

    ''' <summary>
    ''' Cancel Button
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub CancelBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CancelBtn.Click

        Dim Result As DialogResult

        Result = MessageBox.Show("Are you Sure you want to close this form?", "Confirm close", _
        MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If Result = Windows.Forms.DialogResult.Yes Then
            Me.Close()
        End If

    End Sub

    Private Sub EmployeeDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs)

    End Sub

    Private Sub EmployeeDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs)

    End Sub
End Class