Public Class VacancyDetail

#Region "Declaration"

    Dim MyVacancyID As Integer

    Dim _deptID As Integer
    Dim _branchID As Integer

    Dim Deptcount As Integer
    Dim Branchcount As Integer

    Dim ValDeptID As Integer
    Dim ValBranchID As Integer

#End Region

#Region "ID Properties"

    ''' <summary>
    ''' ID property
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property VacancyID() As Integer
        Get
            Return MyVacancyID
        End Get

        Set(ByVal value As Integer)
            MyVacancyID = value
        End Set
    End Property

    ''' <summary>
    ''' DataSource property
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
    ''' Branch ID property
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property BranchID() As Integer
        Get
            Return _branchID
        End Get

        Set(ByVal value As Integer)
            _branchID = value
        End Set
    End Property

    ''' <summary>
    ''' Departments ID property
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property DepartmentID() As Integer
        Get
            Return _deptID

        End Get

        Set(ByVal value As Integer)

            _deptID = value

        End Set
    End Property

#End Region

    ''' <summary>
    ''' Form Disposal
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub VacancyDetail_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()

    End Sub

    ''' <summary>
    ''' Form Load Procedure
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub VacancyDetail_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.DepartmentsTableAdapter.Fill(Me.MyDataset.Department)
        Me.BranchesTableAdapter.Fill(Me.MyDataset.Branches)

        If VacancyID > 0 Then

            Me.VacancyTableAdapter.Fill(Me.MyDataset.Vacancy)

            With VacancyBindingSource
                .Filter = "VacancyID = " & MyVacancyID
                .ResetBindings(True)
            End With
        End If

        Call LoadDeptList()
        Call LoadBranchList()

    End Sub

    ''' <summary>
    '''Get Current IDs
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub GetCurrentIDs()

        If Me.DeptIDComboBox.SelectedIndex > -1 And Me.DeptIDComboBox.SelectedIndex < Deptcount Then
            ValDeptID = GetCurrentDeptID()
        End If

        If Me.BranchIDComboBox.SelectedIndex > -1 And Me.BranchIDComboBox.SelectedIndex < Branchcount Then
            ValBranchID = GetCurrentBranchID()
        End If

    End Sub

    ''' <summary>
    ''' Get Current Departments ID
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Private Function GetCurrentDeptID() As Integer

        If Me.DeptIDComboBox.SelectedIndex = -1 Then
            ' no account exist!
            Return -1
        Else
            Return CType(CType(Me.DeptIDComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function

    ''' <summary>
    ''' Get Current Branch ID
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Private Function GetCurrentBranchID() As Integer

        If Me.BranchIDComboBox.SelectedIndex = -1 Then
            ' no account exist!
            Return -1
        Else
            Return CType(CType(Me.BranchIDComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function

    ''' <summary>
    ''' Save Procedure
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    ''' 
    Private Sub SaveButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveBtn.Click

        Dim RowsAffected As Integer
        Dim VacancyRow As MainDataset.VacancyRow

        Call GetCurrentIDs()

        If CloneCheckBox.Checked = True Then
            MyVacancyID = 0
        End If

        If MyVacancyID = 0 Then
            VacancyRow = MyDataset.Vacancy.NewVacancyRow
            With VacancyRow

                .Position = Me.PositionTextBox.Text
                .VacancyNo = Me.VacancyNoTextBox.Text
                .DeptID = ValDeptID
                .BranchID = ValBranchID
                .Pax = Me.PaxTextBox.Text
                .AppStartDate = Me.AppStartDateDateTimePicker.Text
                .AppEndDate = Me.AppEndDateDateTimePicker.Text
                .InterviewsDate = Me.InterviewsDateDateTimePicker.Text
                .Description = Me.DescriptionTextBox.Text
                .LastUpdated = Date.Now

            End With

            Me.MyDataset.Vacancy.AddVacancyRow(VacancyRow)
            RowsAffected = Me.VacancyTableAdapter.Update(Me.MyDataset.Vacancy)

        Else ' Edit begins Here

            VacancyRow = MyDataset.Vacancy.FindByVacancyID(MyVacancyID)
            With VacancyRow

                .BeginEdit()

                .Position = Me.PositionTextBox.Text
                .VacancyNo = Me.VacancyNoTextBox.Text
                .DeptID = ValDeptID
                .BranchID = ValBranchID
                .Pax = Me.PaxTextBox.Text
                .AppStartDate = Me.AppStartDateDateTimePicker.Text
                .AppEndDate = Me.AppEndDateDateTimePicker.Text
                .InterviewsDate = Me.InterviewsDateDateTimePicker.Text
                .Description = Me.DescriptionTextBox.Text
                .LastUpdated = Date.Now

                .EndEdit()

            End With
            RowsAffected = Me.VacancyTableAdapter.Update(Me.MyDataset.Vacancy)
        End If

        If RowsAffected > 0 Then
            MainMDI.StatusLabel.Text = "Record succesfully Updated"
        Else
            MainMDI.StatusLabel.Text = "No record was updated"
        End If

        Call RefreshVacancyList()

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

    ''' <summary>
    ''' Load Branch List
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub LoadBranchList()

        Me.BranchesTableAdapter.Fill(Me.MyDataset.Branches)

        Dim item As ListItem 'this is a class file
        Branchcount = 0
        Dim myRow As MainDataset.BranchesRow

        Try
            ' due to foreign key constraints, must first need to clear up related tables
            Me.BranchesTableAdapter.Fill(Me.MyDataset.Branches)

            Me.BranchIDComboBox.Items.Clear()
            Me.BranchIDComboBox.BeginUpdate()

            Dim selIndex As Integer = 0

            For Each myRow In Me.MyDataset.Branches

                ' we want to display both the shortname and 
                ' the longname as a single item
                If myRow.Branch.Trim.Length > 0 Then

                    ' Add item to combobox
                    item = New ListItem(myRow.Branch.Trim, myRow.BranchID)
                    Branchcount += 1

                    If myRow.BranchID = _branchID Then
                        selIndex = Branchcount
                    End If
                    Me.BranchIDComboBox.Items.Add(item)
                End If

            Next

            Me.BranchIDComboBox.Items.Add("   - - -   ")
            Me.BranchIDComboBox.Items.Add("Add Branch...")
            Me.BranchIDComboBox.EndUpdate()

            If _branchID > 0 Then
                Me.BranchIDComboBox.SelectedIndex = selIndex - 1

            Else
                Me.BranchIDComboBox.SelectedIndex = -1
                Me.BranchIDComboBox.Text = "-Select Branch-"

            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load Branch", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End Try

    End Sub

    ''' <summary>
    ''' Load Dept List
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub LoadDeptList()

        Me.DepartmentsTableAdapter.Fill(Me.MyDataset.Department)

        Dim item As ListItem 'this is a class file
        Deptcount = 0
        Dim myRow As MainDataSet.DepartmentRow

        Try
            ' due to foreign key constraints, must first need to clear up related tables
            Me.DepartmentsTableAdapter.Fill(Me.MyDataset.Department)

            Me.DeptIDComboBox.Items.Clear()
            Me.DeptIDComboBox.BeginUpdate()

            Dim selIndex As Integer = 0

            For Each myRow In Me.MyDataset.Department

                ' we want to display both the shortname and 
                ' the longname as a single item
                If myRow.Department.Trim.Length > 0 Then

                    ' Add item to combobox
                    item = New ListItem(myRow.Department.Trim, myRow.DepartID)
                    Deptcount += 1

                    If myRow.DepartID = _deptID Then
                        selIndex = Deptcount
                    End If
                    Me.DeptIDComboBox.Items.Add(item)
                End If

            Next

            Me.DeptIDComboBox.Items.Add("   - - -   ")
            Me.DeptIDComboBox.Items.Add("Add Departments...")
            Me.DeptIDComboBox.EndUpdate()

            If _deptID > 0 Then
                Me.DeptIDComboBox.SelectedIndex = selIndex - 1

            Else
                Me.DeptIDComboBox.SelectedIndex = -1
                Me.DeptIDComboBox.Text = "-Select Departments-"

            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load Departments", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End Try

    End Sub

    ''' <summary>
    ''' Edit Branch Button
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub BranchEditBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BranchEditBtn.Click

        If BranchIDComboBox.SelectedIndex = -1 Or Me.BranchIDComboBox.SelectedIndex >= Branchcount Then
            Call NoRecordMessage()
        Else

            Dim MyID As Integer = GetCurrentBranchID()
            Me.BranchID = MyID
            Dim MyRow As MainDataset.BranchesRow
            MyRow = MyDataset.Branches.FindByBranchID(MyID)

            Call EditRecordMessage()

            Dim frm As New BranchesDetail

            With frm

                .DataSource = .MyDataset
                .BranchID = MyID
                'reset to NOT Clone, in case clone had been run before
                .CloneCheckBox.Checked = False

            End With

            frm.ShowDialog()
            frm = Nothing

            Call LoadBranchList()

        End If
    End Sub

    ''' <summary>
    ''' Edit Departments Button
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub DeptEditBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DeptEditBtn.Click

        If DeptIDComboBox.SelectedIndex = -1 Or Me.DeptIDComboBox.SelectedIndex >= Deptcount Then
            Call NoRecordMessage()
        Else

            Dim MyID As Integer = GetCurrentDeptID()
            Me.DepartmentID = MyID
            Dim MyRow As MainDataSet.DepartmentRow
            MyRow = MyDataset.Department.FindByDepartID(MyID)

            Call EditRecordMessage()

            Dim frm As New DepartmentDialog

            With frm

                .DataSource = .MyDataset
                .DepartID = MyID
                'reset to NOT Clone, in case clone had been run before
                .CloneCheckBox.Checked = False
                ' .EmployeeDataGridView.Enabled = False

            End With

            frm.ShowDialog()
            frm = Nothing

            Call LoadDeptList()

        End If
    End Sub

    ''' <summary>
    ''' Dept ComboBox
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub DeptIDComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DeptIDComboBox.SelectedIndexChanged

        Me.DeptIDComboBox.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"

        If Me.DeptIDComboBox.SelectedIndex = Deptcount Then
            Me.DeptIDComboBox.SelectedIndex = -1
            Me.DeptIDComboBox.Text = "-Select Departments-"
            Exit Sub

        ElseIf Me.DeptIDComboBox.SelectedIndex = Deptcount + 1 Then

            Call AddMessage()

            Dim frm As New DepartmentDialog

            With frm

                .DataSource = .MyDataset
                .DepartID = 0
                'reset to NOT Clone, in case clone had been run before
                .CloneCheckBox.Checked = False

            End With

            frm.ShowDialog()
            frm = Nothing

            Call LoadDeptList()

        End If
    End Sub

    ''' <summary>
    ''' Branch ComboBox
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub BranchIDComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BranchIDComboBox.SelectedIndexChanged

        Me.BranchIDComboBox.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"

        If Me.BranchIDComboBox.SelectedIndex = Branchcount Then
            Me.BranchIDComboBox.SelectedIndex = -1
            Me.BranchIDComboBox.Text = "-Select Branch-"
            Exit Sub

        ElseIf Me.BranchIDComboBox.SelectedIndex = Branchcount + 1 Then

            Call AddMessage()

            Dim frm As New BranchesDetail

            With frm

                .DataSource = .MyDataset
                .BranchID = 0
                'reset to NOT Clone, in case clone had been run before
                .CloneCheckBox.Checked = False

            End With

            frm.ShowDialog()
            frm = Nothing

            Call LoadBranchList()
        End If
    End Sub

End Class