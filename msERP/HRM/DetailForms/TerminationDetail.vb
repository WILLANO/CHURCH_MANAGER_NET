Public Class TerminationDetail

    Dim MyTerminationID As Integer

    Dim _empID As Integer

    Dim Empcount As Integer

    Dim ValEmpID As Integer

    ''' <summary>
    ''' ID property
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property TerminationID() As Integer
        Get

            Return MyTerminationID

        End Get
        Set(ByVal value As Integer)

            MyTerminationID = value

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

    Private Sub TerminationDetail_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()

    End Sub

    ''' <summary>
    ''' Form Load procedure
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub TerminationDetail_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.EmployeeTableAdapter.Fill(Me.MyDataset.Employee)

        If TerminationID > 0 Then

            Me.TerminationTableAdapter.Fill(Me.MyDataset.Termination)

            With TerminationBindingSource

                .Filter = "TerminationID = " & MyTerminationID
                .ResetBindings(True)

            End With
        Else

            Me.EmpIDComboBox.Enabled = False
            Me.EmpIDComboBox.SelectedIndex = -1
            Me.EmpIDComboBox.Text = "-Select-"

        End If

        Call LoadEmployeesList()

    End Sub

    ''' <summary>
    '''Get Current IDs
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub GetCurrentIDs()

        If Me.EmpIDComboBox.SelectedIndex > -1 And Me.EmpIDComboBox.SelectedIndex < Empcount Then
            ValEmpID = GetCurrentEmployeeID()
        End If

    End Sub

    ''' <summary>
    ''' Save Procedure
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub SaveButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveButton.Click

        Dim RowsAffected As Integer = 0
        Dim TerminationRow As MainDataset.TerminationRow

        If CloneCheckBox.Checked = True Then
            MyTerminationID = 0
        End If

        If MyTerminationID = 0 Then
            TerminationRow = MyDataset.Termination.NewTerminationRow

            With TerminationRow

                .EmpID = GetCurrentEmployeeID()
                .TDate = Me.TDateDateTimePicker.Text
                .Reason = Me.ReasonTextBox.Text
                .Details = Me.DetailsTextBox.Text
                .LastUpdated = Date.Now


            End With

            Me.MyDataset.Termination.AddTerminationRow(TerminationRow)

            RowsAffected = Me.TerminationTableAdapter.Update(Me.MyDataset.Termination)

        Else ' Edit begins Here

            TerminationRow = MyDataset.Termination.FindByTerminationID(MyTerminationID)

            With TerminationRow

                .BeginEdit()

                .EmpID = GetCurrentEmployeeID()
                .TDate = Me.TDateDateTimePicker.Text
                .Reason = Me.ReasonTextBox.Text
                .Details = Me.DetailsTextBox.Text
                .LastUpdated = Date.Now

                .EndEdit()

            End With

            RowsAffected = Me.TerminationTableAdapter.Update(Me.MyDataset.Termination)

        End If

        If RowsAffected > 0 Then

            MainMDI.StatusLabel.Text = "Record succesfully Updated"
            Dim myRow As MainDataset.EmployeeRow
            myRow = Me.MyDataset.Employee.FindByEmployeeID(_empID)
            myRow.BeginEdit()
            myRow.Active = False
            myRow.EndEdit()
            Me.EmployeeTableAdapter.Update(Me.MyDataset.Employee)
            EmployeeList.EmployeeTableAdapter.Fill(EmployeeList.MyDataset.Employee)

        Else
            MainMDI.StatusLabel.Text = "No record was updated"
        End If

        Call RefreshTerminationList()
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
    ''' Load Employee List
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub LoadEmployeesList()

        Me.EmployeeTableAdapter.Fill(Me.MyDataset.Employee)

        Dim item As ListItem 'this is a class file
        Empcount = 0
        Dim myRow As MainDataset.EmployeeRow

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
    ''' Edit Employee List Button
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub EditEmployeeListBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EmpEditBtn.Click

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

                .Datasource = .MyDataset
                .EmployeeID = MyID
                'reset to NOT Clone, in case clone had been run before
                .CloneCheckBox.Checked = False

            End With

            frm.ShowDialog()
            frm = Nothing

            Call LoadEmployeesList()

        End If
    End Sub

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

                .Datasource = .MyDataset
                .EmployeeID = 0
                'reset to NOT Clone, in case clone had been run before
                .CloneCheckBox.Checked = False

            End With

            frm.ShowDialog()
            frm = Nothing

            Call LoadEmployeesList()
        End If
    End Sub

End Class