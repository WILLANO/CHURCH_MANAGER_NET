Imports System.Windows.Forms
Imports System.Data.OleDb
Imports System.Text.RegularExpressions
Imports System.Windows.Forms.TextBox
Imports System.Windows.Forms.ComboBox
Imports System.Data

Public Class EmpProjectDialog

    Private _EmpProjectID As Integer = 0
    Private projectCount As Integer = 0
    Private employeeCount As Integer = 0

    Dim FrmShown As Boolean = False
    Dim FrmClosing As Boolean = False

#Region "PropertySettings"

    Public Property DataSource() As MainDataSet
        Get
            Return MyDataSet
        End Get
        Set(ByVal value As MainDataSet)
            MyDataSet = value
        End Set
    End Property

    Public Property EmpProjectID() As Integer
        Get
            Return _EmpProjectID
        End Get
        Set(ByVal value As Integer)
            _EmpProjectID = value
        End Set

    End Property

#End Region

    Private Sub EmpProjectDialog_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed
        Call ListForms()
    End Sub

    Private Sub EmpProjectDialog_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown
        FrmShown = True
    End Sub


    Private Sub EmpProjectDialog_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load


        Me.EmployeeBindingSource.Filter = "isEmployee = True"

        'load the necessary tableadapters
        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)
        Me.ProjectsTableAdapter.Fill(Me.MyDataSet.Projects)

        If _EmpProjectID > 0 Then
            'tableadapter to refill the dialog fields
            Me.EmployeeProjectTableAdapter.Fill(Me.MyDataSet.EmployeeProject)

            With EmployeeProjectBindingSource
                .DataSource = MyDataSet
                .DataMember = "EmpProject"
                .Filter = "EmpProjectID = " & _EmpProjectID.ToString()
                .ResetBindings(True)
            End With
        Else
            Me.EmployeeIDComboBox.SelectedValue = MyEmpID
        End If

        If Me.EmployeeIDComboBox.SelectedValue <> Nothing Then

            Dim MyID As Integer = Me.EmployeeIDComboBox.SelectedValue
            Call EmployeeStatus(MyID)

            If EmpActiveState = False Then
                Me.SaveButton.Enabled = False
            Else
                Me.SaveButton.Enabled = True
            End If

        End If

        Call LoadProjectsList()
        Call LoadEmployeeList()
    End Sub

    Private Sub InvalidComboValue(ByVal myCombo As ComboBox)

        Beep()
        If myCombo Is Me.ProjectIDComboBox Then

            MessageBox.Show("The Project does not Exist!", "Project", MessageBoxButtons.OK, MessageBoxIcon.Warning)

            Me.ProjectIDComboBox.SelectedIndex = -1
            Me.ProjectIDComboBox.Text = "-Select Project-"

        ElseIf myCombo Is Me.EmployeeIDComboBox Then

            MessageBox.Show("The Employee does not Exist!", "Employee", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Me.EmployeeIDComboBox.SelectedIndex = -1
            Me.EmployeeIDComboBox.Text = "-Select Employee-"

        End If

    End Sub

#Region "LoadLists"
    Private Sub LoadEmployeeList()

        Dim item As ListItem 'this is a class file
        employeeCount = 0
        Dim _EmployeeID As Integer = 0

        Try

            'Due to foreign key constraints, must first need to clear up related tables
            Dim MyID As Integer = 0
            Dim Nam As String = ""
            Dim sNam As String = ""
            Dim fNam As String = ""
            Dim mNam As String = ""
            Dim empNo As String = ""

            If Me.EmployeeIDComboBox.Tag Is DBNull.Value Then Me.EmployeeIDComboBox.Tag = 0
            If Me.EmployeeIDComboBox.Tag Is Nothing Then Me.EmployeeIDComboBox.Tag = 0

            _EmployeeID = Me.EmployeeIDComboBox.Tag

            If Me.EmployeeIDComboBox.Items.Count > 0 Then Me.EmployeeIDComboBox.Items.Clear()
            Me.EmployeeIDComboBox.BeginUpdate()

            Dim selIndex As Integer = 0

            If con.State = ConnectionState.Closed Then con.Open()
            Dim dr As OleDbDataReader
            Dim rows As New OleDbCommand
            Dim mystr As String = "SELECT EmployeeID, Surname, FirstName, MiddleName, EmpNo FROM Employee WHERE isEmployee = True"
            rows.CommandText = mystr
            rows.Connection = con
            dr = rows.ExecuteReader()

            Do While dr.Read()

                MyID = 0
                Nam = ""
                If Not dr("EmployeeID") Is DBNull.Value Then MyID = dr("EmployeeID")
                If Not dr("Surname") Is DBNull.Value Then sNam = dr("Surname")
                If Not dr("FirstName") Is DBNull.Value Then fNam = dr("FirstName")
                If Not dr("MiddleName") Is DBNull.Value Then mNam = dr("MiddleName")
                If Not dr("EmpNo") Is DBNull.Value Then empNo = dr("EmpNo")
                If empNo.Length > 0 Then empNo = " - (" & empNo & ")"
                Nam = fNam & " " & mNam & " " & sNam & empNo

                item = New ListItem(Nam, MyID)
                employeeCount += 1
                If MyID = _EmployeeID Then selIndex = employeeCount
                Me.EmployeeIDComboBox.Items.Add(item)

            Loop

            If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()

            'Me.EmployeeIDComboBox.Items.Add("   - - -   ")
            'Me.EmployeeIDComboBox.Items.Add("Add a new Employee...")
            Me.EmployeeIDComboBox.EndUpdate()

            If _EmployeeID > 0 Then
                Me.EmployeeIDComboBox.SelectedIndex = selIndex - 1
            Else
                Me.EmployeeIDComboBox.SelectedIndex = 0
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load Employee", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End Try

        If con.State = ConnectionState.Open Then con.Close()

    End Sub

    Private Function GetCurrentEmployeeID() As Integer

        If Me.EmployeeIDComboBox.SelectedIndex = -1 Then
            ' no account exist!
            Return -1
        Else
            Return CType(CType(Me.EmployeeIDComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function

    Private Sub LoadProjectsList()
        Dim item As ListItem 'this is a class file
        projectCount = 0
        Dim _ProjectID As Integer = 0

        Try

            'Due to foreign key constraints, must first need to clear up related tables
            Dim MyID As Integer = 0
            Dim Nam As String = ""

            If Me.ProjectIDComboBox.Tag Is DBNull.Value Then Me.ProjectIDComboBox.Tag = 0
            If Me.ProjectIDComboBox.Tag Is Nothing Then Me.ProjectIDComboBox.Tag = 0

            _ProjectID = Me.ProjectIDComboBox.Tag

            If Me.ProjectIDComboBox.Items.Count > 0 Then Me.ProjectIDComboBox.Items.Clear()
            Me.ProjectIDComboBox.BeginUpdate()

            Dim selIndex As Integer = 0

            If con.State = ConnectionState.Closed Then con.Open()
            Dim dr As OleDbDataReader
            Dim rows As New OleDbCommand
            Dim mystr As String = "SELECT ProjectID, Project FROM Projects "
            rows.CommandText = mystr
            rows.Connection = con
            dr = rows.ExecuteReader()

            Do While dr.Read()
                MyID = 0
                Nam = ""
                If Not dr("ProjectID") Is DBNull.Value Then MyID = dr("ProjectID")
                If Not dr("Project") Is DBNull.Value Then Nam = dr("Project")

                item = New ListItem(Nam, MyID)
                projectCount += 1
                If MyID = _ProjectID Then selIndex = projectCount
                Me.ProjectIDComboBox.Items.Add(item)
            Loop
            If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()

            Me.ProjectIDComboBox.EndUpdate()

            If _ProjectID > 0 Then
                Me.ProjectIDComboBox.SelectedIndex = selIndex - 1
            Else
                Me.ProjectIDComboBox.SelectedIndex = 0
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load Projects", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End Try

        If con.State = ConnectionState.Open Then con.Close()
    End Sub

    Private Function GetCurrentProjectID() As Integer

        If Me.ProjectIDComboBox.SelectedIndex = -1 Then
            ' no account exist!
            Return -1
        Else
            Return CType(CType(Me.ProjectIDComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function
#End Region

    Private Sub EmployeeEditButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EmployeeEditButton.Click

        If Me.EmployeeIDComboBox.SelectedIndex > -1 Then

            Dim myID As Integer = GetCurrentEmployeeID()

            Call EditRecordMessage()

            Me.EmployeeIDComboBox.Tag = 0

            Dim frm As New EmployeeDialog

            With frm
                .FromAnotherForm = "EmpProjectDialog"
                .DataSource = .MyDataSet
                .EmployeeID = myID
                'reset to NOT Clone, in case clone had been run before
                .CloneCheckBox.Checked = False
            End With

            frm.ShowDialog()
            frm = Nothing

            Call LoadEmployeeList()

        End If

    End Sub

    Private Sub ProjectEditButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ProjectEditButton.Click

        If Me.ProjectIDComboBox.SelectedIndex > -1 Then
            Dim myID As Integer = GetCurrentProjectID()
            Call EditRecordMessage()

            Me.ProjectIDComboBox.Tag = 0

            Dim frm As New ProjectDialog
            With frm
                .FromAnotherForm = "EmpProjectDialog"
                .DataSource = .MyDataSet
                .ProjectID = myID
                .CloneCheckBox.Checked = False
            End With
            frm.ShowDialog()
            frm = Nothing

            Call LoadProjectsList()
        End If
    End Sub

    Dim EmployeeTextChanged As Boolean = False

    Private Sub EmployeeIDComboBox_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles EmployeeIDComboBox.LostFocus

        If FrmShown And Not FrmClosing And EmployeeTextChanged Then
            Dim exists As Boolean = TestComboItems(Me.EmployeeIDComboBox)
            If Not exists Then
                Beep()
                Call InvalidComboValue(Me.EmployeeIDComboBox)
            End If
        End If

        EmployeeTextChanged = False

    End Sub

    Private Sub EmployeeIDComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EmployeeIDComboBox.SelectedIndexChanged

        If FrmShown And Not FrmClosing Then

            MainMDI.StatusLabel.Text = "Ready"

            If Me.EmployeeIDComboBox.SelectedIndex > -1 Then

                Dim MyID As Integer = GetCurrentEmployeeID()
                Call EmployeeStatus(MyID)

                If EmpActiveState = False Then
                    Me.SaveButton.Enabled = False
                Else
                    Me.SaveButton.Enabled = True
                End If

            End If

        End If

    End Sub
    Dim ProjectTextChanged As Boolean = False

    Private Sub ProjectIDComboBox_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles ProjectIDComboBox.LostFocus

        If FrmShown And Not FrmClosing And ProjectTextChanged Then
            Dim exists As Boolean = TestComboItems(Me.ProjectIDComboBox)
            If Not exists Then
                Beep()
                Call InvalidComboValue(Me.ProjectIDComboBox)
            End If
        End If

        ProjectTextChanged = False
    End Sub

    Private Sub ProjectIDComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ProjectIDComboBox.SelectedIndexChanged

        If FrmShown And Not FrmClosing Then

            MainMDI.StatusLabel.Text = "Ready"

            If Me.ProjectIDComboBox.SelectedIndex > -1 Then

                Dim MyID As Integer = GetCurrentProjectID()

                If EmpActiveState = False Then
                    Me.SaveButton.Enabled = True
                Else
                    Me.SaveButton.Enabled = True
                End If

            End If

        End If
    End Sub

    Private Sub SaveButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveButton.Click

        If Me.EmployeeIDComboBox.SelectedIndex = -1 Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Select Employee"
            Me.EmployeeIDComboBox.Focus()
            Exit Sub

        ElseIf Me.ProjectIDComboBox.SelectedIndex = -1 Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Select Project"
            Me.ProjectIDComboBox.Focus()
            Exit Sub
        End If



        Dim EmpProjectRow As MainDataSet.EmployeeProjectRow

        'check if it is clone
        If Me.CloneCheckBox.Checked = True Then 'this is a clone
            _EmpProjectID = 0
        End If

        'check if it is a new record or edit
        If _EmpProjectID = 0 Then 'new record
            EmpProjectRow = MyDataSet.EmployeeProject.NewEmployeeProjectRow()

            With EmpProjectRow

                .EmployeeID = GetCurrentEmployeeID()
                .ProjectID = GetCurrentProjectID()
                .Percentage = Me.PercentageTextBox.Text
                .LastUpdated = Date.Now()

            End With
            MyDataSet.EmployeeProject.AddEmployeeProjectRow(EmpProjectRow)

            Try
                Dim rowsAffected As Integer = 0
                rowsAffected = Me.EmployeeProjectTableAdapter.Update(Me.MyDataSet)
                If rowsAffected > 0 Then
                    Call AddSuccessMessage()
                Else
                    Call ProblemMessage()
                End If
            Catch ex As Exception
                MessageBox.Show("Problem creating Project: " & ex.Message)
            End Try

        Else

            EmpProjectRow = MyDataSet.EmployeeProject.FindByEmployeeProjectID(_EmpProjectID)

            With EmpProjectRow
                .BeginEdit()
                .EmployeeID = GetCurrentEmployeeID()
                .ProjectID = GetCurrentProjectID()
                .Percentage = Me.PercentageTextBox.Text
                .LastUpdated = Date.Now()

                .EndEdit()
            End With

            Try
                Dim rowsAffected As Integer = 0
                rowsAffected = Me.EmployeeProjectTableAdapter.Update(Me.MyDataSet)
                If rowsAffected > 0 Then
                    Call EditSuccessMessage()
                Else
                    Call ProblemMessage()
                End If
            Catch ex As Exception
                MessageBox.Show("Problem Updating Project: " & ex.Message)
            End Try

        End If

        Call RefreshEmpProjectList()
        Me.Close()
    End Sub

    Private Sub CancelBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CancelBtn.Click
        Me.Close()
    End Sub


    Private Sub ProjectIDComboBox_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ProjectIDComboBox.TextChanged
        If FrmShown And Not FrmClosing Then
            ProjectTextChanged = True
        End If
    End Sub

    Private Sub EmployeeIDComboBox_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles EmployeeIDComboBox.TextChanged
        If FrmShown And Not FrmClosing Then
            EmployeeTextChanged = True
        End If
    End Sub
End Class