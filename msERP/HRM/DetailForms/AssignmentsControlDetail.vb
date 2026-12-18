Public Class AssignmentsControlDetail

#Region "Declarations"

    Dim MyAssmntControlID As Integer

    Dim _empID As Integer
    Dim _assmntID As Integer

    Dim Empcount As Integer
    Dim Assmntcount As Integer

    Dim ValEmpID As Integer
    Dim ValAssmntID As Integer

#End Region

#Region "Property Settings"

    ''' <summary>
    ''' Form ID Property
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property AssmntControlID() As Integer

        Get
            Return MyAssmntControlID
        End Get

        Set(ByVal value As Integer)
            MyAssmntControlID = value
        End Set

    End Property

    ''' <summary>
    ''' DataSource Property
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
    ''' Employee ID Property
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
    ''' Assignments ID Property
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property AssignmentsID() As Integer

        Get
            Return _assmntID
        End Get

        Set(ByVal value As Integer)
            _assmntID = value
        End Set

    End Property

#End Region

    ''' <summary>
    '''Get Current IDs
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub GetCurrentIDs()

        If Me.EmpIDComboBox.SelectedIndex > -1 And Me.EmpIDComboBox.SelectedIndex < Empcount Then
            ValEmpID = GetCurrentEmployeeID()
        End If

        If Me.AssmntIDComboBox.SelectedIndex > -1 And Me.AssmntIDComboBox.SelectedIndex < Assmntcount Then
            ValAssmntID = GetCurrentAssmntID()
        End If

    End Sub

    ''' <summary>
    ''' Get Current Employee ID
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Private Function GetCurrentEmployeeID() As Integer

        If Me.EmpIDComboBox.SelectedIndex = -1 Then
            ' no account exist!
            Return -1
        Else
            Return CType(CType(Me.EmpIDComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function

    ''' <summary>
    ''' Get Current Assignment ID
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Private Function GetCurrentAssmntID() As Integer

        If Me.AssmntIDComboBox.SelectedIndex = -1 Then
            ' no account exist!
            Return -1
        Else
            Return CType(CType(Me.AssmntIDComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function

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
    ''' Save Procedure
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub SaveBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveBtn.Click

        'Call GetCurrentIDs()

        Dim RowsAffected As Integer
        Dim AssmntControlRow As MainDataset.AssignmentsControlRow

        If CloneCheckBox.Checked = True Then
            MyAssmntControlID = 0
        End If

        If MyAssmntControlID = 0 Then

            AssmntControlRow = MyDataset.AssignmentsControl.NewAssignmentsControlRow

            With AssmntControlRow

                .EmpID = Me.EmpIDComboBox.SelectedValue
                .AssmntID = Me.AssmntIDComboBox.SelectedValue
                .LastUpdated = Date.Now

            End With

            Me.MyDataset.AssignmentsControl.AddAssignmentsControlRow(AssmntControlRow)
            RowsAffected = Me.AssignmentsControlTableAdapter.Update(Me.MyDataset.AssignmentsControl)

        Else ' Edit egins Here
            AssmntControlRow = MyDataset.AssignmentsControl.FindByAssmentControlID(MyAssmntControlID)

            With AssmntControlRow

                .BeginEdit()

                .EmpID = Me.EmpIDComboBox.SelectedValue
                .AssmntID = Me.AssmntIDComboBox.SelectedValue
                .LastUpdated = Date.Now

                .EndEdit()

            End With

            RowsAffected = Me.AssignmentsControlTableAdapter.Update(Me.MyDataset.AssignmentsControl)

        End If

        If RowsAffected > 0 Then
            MainMDI.StatusLabel.Text = "Record succesfully Updated"
        Else
            MainMDI.StatusLabel.Text = "No record was updated"
        End If

        Call RefreshAssignmentsControlList()

        Me.Close()
    End Sub

    ''' <summary>
    ''' Form Load Procedure
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub AssignmentsControlDetail_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.AssignmentsTableAdapter.Fill(Me.MyDataset.Assignments)
        Me.EmployeeTableAdapter.Fill(Me.MyDataset.Employee)

        If AssmntControlID > 0 Then

            Me.AssignmentsControlTableAdapter.Fill(Me.MyDataset.AssignmentsControl)

            With AssignmentsControlBindingSource

                .Filter = "AssmentControlID = " & MyAssmntControlID
                .ResetBindings(True)

            End With

        Else
            Me.AssmntIDComboBox.SelectedText = -1
            Me.AssmntIDComboBox.Text = "-Select Assignment-"

            Me.EmpIDComboBox.SelectedText = -1
            Me.EmpIDComboBox.Text = "-Select Employee-"

        End If

        Call LoadAssignmentsList()
        Call LoadEmpList()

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

            Dim MyID As Integer = GetCurrentEmployeeID()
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

    ''' <summary>
    ''' Load Assignment List
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub LoadAssignmentsList()

        Me.AssignmentsTableAdapter.Fill(Me.MyDataset.Assignments)

        Dim item As ListItem 'this is a class file
        Assmntcount = 0
        Dim myRow As MainDataset.AssignmentsRow

        Try
            ' due to foreign key constraints, must first need to clear up related tables
            Me.AssignmentsTableAdapter.Fill(Me.MyDataset.Assignments)

            Me.AssmntIDComboBox.Items.Clear()
            Me.AssmntIDComboBox.BeginUpdate()

            Dim selIndex As Integer = 0

            For Each myRow In Me.MyDataset.Assignments

                ' we want to display both the shortname and 
                ' the longname as a single item
                If myRow.Assmnt.Trim.Length > 0 Then

                    ' Add item to combobox
                    item = New ListItem(myRow.Assmnt.Trim, myRow.AssignmentID)
                    Assmntcount += 1

                    If myRow.AssignmentID = _assmntID Then
                        selIndex = Assmntcount
                    End If
                    Me.AssmntIDComboBox.Items.Add(item)
                End If

            Next

            Me.AssmntIDComboBox.Items.Add("   - - -   ")
            Me.AssmntIDComboBox.Items.Add("Add Assignment...")
            Me.AssmntIDComboBox.EndUpdate()

            If _assmntID > 0 Then
                Me.AssmntIDComboBox.SelectedIndex = selIndex - 1

            Else
                Me.AssmntIDComboBox.SelectedIndex = -1
                Me.AssmntIDComboBox.Text = "-Select Assignment-"

            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load Assignment", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End Try

    End Sub

    ''' <summary>
    ''' Load Employee List
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub LoadEmpList()

        Me.EmployeeTableAdapter.Fill(Me.MyDataset.Employee)

        Dim item As ListItem 'this is a class file
        Empcount = 0
        Dim myRow As MainDataSet.EmployeeRow

        Try
            ' due to foreign key constraints, must first need to clear up related tables
            Me.EmployeeTableAdapter.Fill(Me.MyDataset.Employee)

            Me.EmpIDComboBox.Items.Clear()
            Me.EmpIDComboBox.BeginUpdate()

            Dim selIndex As Integer = 0

            For Each myRow In Me.MyDataset.Employee

                ' we want to display both the shortname and 
                ' the longname as a single item
                If myRow.Surname.Trim.Length > 0 Then

                    ' Add item to combobox
                    item = New ListItem(myRow.Surname.Trim & " " & myRow.FirstName.Trim, myRow.EmployeeID)
                    Empcount += 1

                    If myRow.EmployeeID = _empID Then
                        selIndex = Empcount
                    End If
                    Me.EmpIDComboBox.Items.Add(item)
                End If

            Next

            Me.EmpIDComboBox.Items.Add("   - - -   ")
            Me.EmpIDComboBox.Items.Add("Add Employee...")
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

    ''' <summary>
    ''' Edit Assignment
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub AssmentEditBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AssmentEditBtn.Click

        If AssmntIDComboBox.SelectedIndex = -1 Or Me.AssmntIDComboBox.SelectedIndex >= Assmntcount Then
            Call NoRecordMessage()
        Else

            Dim MyID As Integer = GetCurrentAssmntID()
            Me.AssignmentsID = MyID
            Dim MyRow As MainDataSet.AssignmentsRow
            MyRow = MyDataset.Assignments.FindByAssignmentID(MyID)

            Call EditRecordMessage()

            Dim frm As New AssignmentsDetail

            With frm

                .DataSource = .MyDataset
                .AssignmentID = MyID
                'reset to NOT Clone, in case clone had been run before
                .CloneCheckBox.Checked = False

            End With

            frm.ShowDialog()
            frm = Nothing

            Call LoadAssignmentsList()

        End If
    End Sub

    ''' <summary>
    ''' Employee Combobox
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub EmpIDComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EmpIDComboBox.SelectedIndexChanged

        Me.EmpIDComboBox.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"

        If Me.EmpIDComboBox.SelectedIndex = Empcount Then
            Me.EmpIDComboBox.SelectedIndex = -1
            Me.EmpIDComboBox.Text = "-Select Employee-"
            Exit Sub

        ElseIf Me.EmpIDComboBox.SelectedIndex = Empcount + 1 Then

            Call AddMessage()

            Dim frm As New EmployeeDialog

            With frm

                .DataSource = .MyDataset
                .EmployeeID = 0
                'reset to NOT Clone, in case clone had been run before
                .CloneCheckBox.Checked = False

            End With

            frm.ShowDialog()
            frm = Nothing

            Call LoadEmpList()

        End If
    End Sub

    ''' <summary>
    ''' Assignment Combobox
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub AssmntIDComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AssmntIDComboBox.SelectedIndexChanged

        Me.AssmntIDComboBox.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"

        If Me.AssmntIDComboBox.SelectedIndex = Assmntcount Then
            Me.AssmntIDComboBox.SelectedIndex = -1
            Me.AssmntIDComboBox.Text = "-Select Assignment-"
            Exit Sub

        ElseIf Me.AssmntIDComboBox.SelectedIndex = Assmntcount + 1 Then

            Call AddMessage()

            Dim frm As New AssignmentsDetail

            With frm

                .DataSource = .MyDataset
                .AssignmentID = 0
                'reset to NOT Clone, in case clone had been run before
                .CloneCheckBox.Checked = False

            End With

            frm.ShowDialog()
            frm = Nothing

            Call LoadAssignmentsList()

        End If
    End Sub

End Class