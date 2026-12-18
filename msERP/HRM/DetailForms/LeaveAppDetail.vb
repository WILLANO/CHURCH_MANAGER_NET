Public Class LeaveAppDetail

    Dim MyLeaveAppID As Integer

    Dim _empID As Integer
    Dim _leaveTypeID As Integer

    Dim Empcount As Integer
    Dim LeaveTypescount As Integer

    Dim ValEmpID As Integer
    Dim ValLeaveTypeID As Integer

    ''' <summary>
    ''' Form ID property
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property LeaveAppID() As Integer

        Get
            Return MyLeaveAppID
        End Get

        Set(ByVal value As Integer)
            MyLeaveAppID = value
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
    ''' Employee ID property
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property EmployeeID() As Integer

        Get
            Return _empID
        End Get

        Set(ByVal value As Integer)
            _empID = value
        End Set

    End Property

    ''' <summary>
    ''' Leave Types ID property
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property LeaveTypeID() As Integer

        Get
            Return _leaveTypeID
        End Get

        Set(ByVal value As Integer)
            _leaveTypeID = value
        End Set

    End Property

    ''' <summary>
    '''Get Current IDs
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub GetCurrentIDs()

        If Me.EmpIDComboBox.SelectedIndex > -1 And Me.EmpIDComboBox.SelectedIndex < Empcount Then
            ValEmpID = GetCurrentEmpID()
        End If

        If Me.LTypeIDComboBox.SelectedIndex > -1 And Me.LTypeIDComboBox.SelectedIndex < LeaveTypescount Then
            ValLeaveTypeID = GetCurrentLTypeID()
        End If

    End Sub

    ''' <summary>
    ''' Get EmpID
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Private Function GetCurrentEmpID() As Integer

        If Me.EmpIDComboBox.SelectedIndex = -1 Then
            ' no account exist!
            Return -1
        Else
            Return CType(CType(Me.EmpIDComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function

    ''' <summary>
    ''' Get LTypeID
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Private Function GetCurrentLTypeID() As Integer

        If Me.LTypeIDComboBox.SelectedIndex = -1 Then
            ' no account exist!
            Return -1
        Else
            Return CType(CType(Me.LTypeIDComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function

    ''' <summary>
    ''' Form Load
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub LeaveAppDetail_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.AenddateLabel.Visible = False
        Me.AstartdateLabel.Visible = False
        Me.AStartDateDateTimePicker.Visible = False
        Me.AEndDateDateTimePicker.Visible = False

        Me.LeaveTypesTableAdapter.Fill(Me.MyDataset.LeaveTypes)
        Me.EmployeeTableAdapter.Fill(Me.MyDataset.Employee)

        If LeaveAppID > 0 Then

            Me.AenddateLabel.Visible = True
            Me.AstartdateLabel.Visible = True
            Me.AStartDateDateTimePicker.Visible = True
            Me.AEndDateDateTimePicker.Visible = True
            Me.LeaveAppTableAdapter.Fill(Me.MyDataset.LeaveApp)

            With LeaveAppBindingSource
                .Filter = "leaveAppID = " & LeaveAppID
                .ResetBindings(True)

            End With

        Else

            Me.AenddateLabel.Visible = False
            Me.AstartdateLabel.Visible = False
            Me.AStartDateDateTimePicker.Visible = False
            Me.AEndDateDateTimePicker.Visible = False

        End If

        Call LoadEmpList()
        Call LoadLeaveTypesList()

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
    ''' Load Employee List
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub LoadEmpList()

        Me.EmployeeTableAdapter.Fill(Me.MyDataset.Employee)

        Dim item As ListItem 'this is a class file
        Empcount = 0
        Dim myRow As MainDataset.EmployeeRow

        Try
            ' due to foreign key constraints, must first need to clear up related tables
            Me.EmployeeTableAdapter.Fill(Me.MyDataset.Employee)

            Me.EmpIDComboBox.Items.Clear()
            Me.EmpIDComboBox.BeginUpdate()
            Dim FNam As String = ""
            Dim SNam As String = ""
            Dim MNam As String = ""

            Dim selIndex As Integer = 0

            For Each myRow In Me.MyDataset.Employee.Select("isEmployee = True")

                ' we want to display both the shortname and 
                ' the longname as a single item
                FNam = ""
                SNam = ""
                MNam = ""

                If Not myRow.IsSurnameNull Then SNam = myRow.Surname
                If Not myRow.IsFirstNameNull Then FNam = myRow.FirstName
                If Not myRow.IsMiddleNameNull Then MNam = myRow.MiddleName

                If SNam.Trim.Length > 0 Then

                    ' Add item to combobox
                    item = New ListItem(SNam & " " & FNam.Trim, myRow.EmployeeID)
                    Empcount += 1

                    If myRow.EmployeeID = _empID Then
                        selIndex = Empcount
                    End If

                    Me.EmpIDComboBox.Items.Add(item)

                End If

            Next

            'Me.EmpIDComboBox.Items.Add("   - - -   ")
            'Me.EmpIDComboBox.Items.Add("Add Employee...")
            Me.EmpIDComboBox.EndUpdate()

            If _empID > 0 Then
                Me.EmpIDComboBox.SelectedIndex = selIndex - 1

            Else
                Me.EmpIDComboBox.SelectedIndex = -1
                Me.EmpIDComboBox.Text = "-Select Employee-"

            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load Employee", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End Try
    End Sub

  
    Private Sub LoadLeaveTypesList()

        Me.LeaveTypesTableAdapter.Fill(Me.MyDataset.LeaveTypes)

        Dim item As ListItem 'this is a class file
        LeaveTypescount = 0
        Dim myRow As MainDataset.LeaveTypesRow

        Try
            ' due to foreign key constraints, must first need to clear up related tables
            Me.LeaveTypesTableAdapter.Fill(Me.MyDataset.LeaveTypes)

            Me.LTypeIDComboBox.Items.Clear()
            Me.LTypeIDComboBox.BeginUpdate()

            Dim selIndex As Integer = 0

            For Each myRow In Me.MyDataset.LeaveTypes

                ' we want to display both the shortname and 
                ' the longname as a single item
                If myRow.LType.Trim.Length > 0 Then

                    ' Add item to combobox
                    item = New ListItem(myRow.LType.Trim, myRow.LeaveTypeID)
                    LeaveTypescount += 1

                    If myRow.LeaveTypeID = _leaveTypeID Then
                        selIndex = LeaveTypescount
                    End If

                    Me.LTypeIDComboBox.Items.Add(item)
                End If

            Next

            Me.LTypeIDComboBox.Items.Add("   - - -   ")
            Me.LTypeIDComboBox.Items.Add("Add LeaveTypes...")
            Me.LTypeIDComboBox.EndUpdate()

            If _leaveTypeID > 0 Then

                Me.LTypeIDComboBox.SelectedIndex = selIndex - 1

            Else
                Me.LTypeIDComboBox.SelectedIndex = -1
                Me.LTypeIDComboBox.Text = "-Select LeaveTypes-"

            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load LeaveTypes", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End Try
    End Sub

    ''' <summary>
    '''Save Procedure 
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub SaveBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveBtn.Click

        Call GetCurrentIDs()

        Dim RowsAffected As Integer
        Dim LAppRow As MainDataset.LeaveAppRow

        If CloneCheckBox.Checked = True Then
            MyLeaveAppID = 0
        End If

        If MyLeaveAppID = 0 Then

            LAppRow = MyDataset.LeaveApp.NewLeaveAppRow

            With LAppRow

                .AppNo = Me.AppNoTextBox.Text
                .EmpID = ValEmpID
                .LTypeID = valLeaveTypeID
                .StartDate = Me.StartDateDateTimePicker.Text
                .EndDate = Me.EndDateDateTimePicker.Text
                .Description = Me.DescriptionTextBox.Text
                .AStartDate = Me.AStartDateDateTimePicker.Value
                .AEndDate = Me.AEndDateDateTimePicker.Value
                .LeaveAppStatusID = 1 'Pending
                .LastUpdated = Date.Now

            End With

            Me.MyDataset.LeaveApp.AddLeaveAppRow(LAppRow)
            RowsAffected = Me.LeaveAppTableAdapter.Update(Me.MyDataset.LeaveApp)

        Else ' Edit egins Here
            LAppRow = MyDataset.LeaveApp.FindByLeaveAppID(MyLeaveAppID)

            With LAppRow

                .BeginEdit()

                .AppNo = Me.AppNoTextBox.Text
                .EmpID = ValEmpID
                .LTypeID = valLeaveTypeID
                .StartDate = Me.StartDateDateTimePicker.Text
                .EndDate = Me.EndDateDateTimePicker.Text
                .AStartDate = Me.AStartDateDateTimePicker.Value
                .AEndDate = Me.AEndDateDateTimePicker.Value
                .Description = Me.DescriptionTextBox.Text
                .LastUpdated = Date.Now

                .EndEdit()

            End With

            RowsAffected = Me.LeaveAppTableAdapter.Update(Me.MyDataset.LeaveApp)

        End If

        If RowsAffected > 0 Then
            MainMDI.StatusLabel.Text = "Record succesfully Updated"
        Else
            MainMDI.StatusLabel.Text = "No record was updated"
        End If

        Call RefreshLeaveAppList()

        Me.Close()
    End Sub

    ''' <summary>
    ''' Employee ComboBox
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub EmpIDComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EmpIDComboBox.SelectedIndexChanged

        Me.EmpIDComboBox.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"

        'If Me.EmpIDComboBox.SelectedIndex = Empcount Then
        '    Me.EmpIDComboBox.SelectedIndex = -1
        '    Me.EmpIDComboBox.Text = "-Select Employee-"
        '    Exit Sub

        'ElseIf Me.EmpIDComboBox.SelectedIndex = Empcount + 1 Then

        '    Call AddMessage()

        '    Dim frm As New EmployeeDialog

        '    With frm

        '        .Datasource = .MyDataset
        '        .EmployeeID = 0
        '        'reset to NOT Clone, in case clone had been run before
        '        .CloneCheckBox.Checked = False

        '    End With

        '    frm.ShowDialog()
        '    frm = Nothing

        '    Call LoadEmpList()

        'End If
    End Sub

    ''' <summary>
    ''' Emp Edit Button
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub EmpEditBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EmpEditBtn.Click

        If EmpIDComboBox.SelectedIndex = -1 Or Me.EmpIDComboBox.SelectedIndex >= Empcount Then
            Call NoRecordMessage()
        Else

            Dim MyID As Integer = GetCurrentEmpID()
            Me.EmployeeID = MyID
            Dim MyRow As MainDataset.EmployeeRow
            MyRow = MyDataset.Employee.FindByEmployeeID(MyID)

            Call EditRecordMessage()

            Dim frm As New EmployeeDialog

            With frm

                .DataSource = .MyDataset
                .EmployeeID = MyID
                'reset to NOT Clone, in case clone had been run before
                .CloneCheckBox.Checked = False

            End With

            frm.ShowDialog()
            frm = Nothing

            Call LoadEmpList()

        End If
    End Sub

End Class