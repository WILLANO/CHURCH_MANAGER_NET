Imports System.ComponentModel
Imports System.Windows.Forms
Imports System.Data.OleDb
Imports System.Text.RegularExpressions
Imports System.Windows.Forms.TextBox
Imports System.Windows.Forms.ComboBox
Imports System.Data
Imports System.Data.SqlClient
Imports System.Data.SqlClient.SqlCommand
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Imports msERP.MainDataSet
Imports msERP.MainDataSetTableAdapters
'Imports Microsoft.Office.Interop
Imports System.Diagnostics

Public Class UsersDialog

    Private _userID As Integer
    Private _empID As Integer
    Private _roleID As Integer
    Private _SectionID As Integer

    Dim Empcount As Integer = 0
    Dim Rolecount As Integer = 0

    Private _deptID As Integer
    Dim Departmentcount As Integer = 0
    Dim SuppCount As Integer = 0
    Dim SecCount As Integer = 0
    Dim ProjCount As Integer = 0
    Private _ProjID As Integer

    Dim FrmShown As Boolean = False



#Region "Property Settings"

    Public Property DataSource() As MainDataSet
        Get
            Return MyDataSet
        End Get
        Set(ByVal value As MainDataSet)
            MyDataSet = value
        End Set
    End Property

    Public Property UserID() As Integer
        Get
            Return _userID
        End Get
        Set(ByVal value As Integer)
            _userID = value
        End Set
    End Property


    Public Property RoleID() As Integer
        Get
            Return _roleID
        End Get
        Set(ByVal value As Integer)
            _roleID = value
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

    Public Property EmpID() As Integer
        Get
            Return _empID
        End Get
        Set(ByVal value As Integer)
            _empID = value
        End Set
    End Property

#End Region

    Private Sub UsersDialog_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()

    End Sub
    Private Sub UsersDialog_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown

        FrmShown = True

        If CoPharmacy Then
            Me.DeptIDLabel.Visible = True
            Me.DepartmentIDComboBox.Visible = True
        Else

            If Me.YesRadioButton.Checked Then
                Me.DeptIDLabel.Visible = False
                Me.DepartmentIDComboBox.Visible = True

            Else
                Me.DeptIDLabel.Visible = False
                Me.DepartmentIDComboBox.Visible = False
            End If
        End If
    End Sub


    Private Sub UsersDialog_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

    End Sub


    Private Sub UsersDialog_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.DepartmentTableAdapter.Fill(Me.MyDataSet.Department)
        Me.RoleTableAdapter.Fill(Me.MyDataSet.Role)

        If _userID > 0 Then

            'fill table adapter 
            Me.UsersTableAdapter.Fill(Me.MyDataSet.Users)
            Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)
            With UsersBindingSource
                .DataSource = MyDataSet
                .DataMember = "Users"
                .Filter = "UsersID = " & _userID.ToString()
                .ResetBindings(True)
            End With

        End If

        Call LoadDepartmentList()
        Call LoadGroupList()
        Call LoadSectionList()

        If _userID > 0 Then
            If Me.DeptID > 0 Then Me.YesRadioButton.Checked = True Else Me.NoRadioButton.Checked = True
        End If

        If Me.YesRadioButton.Checked Then
            Me.DepartmentIDComboBox.Visible = True
            Me.FirstNameTextBox.Enabled = False
            Me.SurnameTextBox.Enabled = False

        Else
            Me.GroupIDComboBox.Enabled = False
            Me.DepartmentIDComboBox.Visible = False
            Me.FirstNameTextBox.Enabled = True
            Me.SurnameTextBox.Enabled = True

        End If

        'Enabled here for ERP 
        'For admin program managares operations
        If RoleID = 1 And LoginGroupID = 2 Then
            Me.GroupIDComboBox.Enabled = True
        Else
            Me.GroupIDComboBox.Enabled = True

        End If


        If _userID > 0 Then
            If Me.DeptID > 0 Then
                Me.YesRadioButton.Enabled = False
                Me.NoRadioButton.Enabled = False
            End If
        End If
        'Call LoadRoleList()

        Dim MyID As Integer = 0
        MyID = GetCurrentLoginGroupID()
      

    End Sub


    Private Sub LoadDepartmentList()

        Dim item As ListItem 'this is a class file
        Departmentcount = 0

        Dim myRow As MainDataSet.EmployeeRow

        Try
            ' due to foreign key constraints, must first need to clear up related tables

            If Me.DepartmentIDComboBox.Tag Is DBNull.Value Then Me.DepartmentIDComboBox.Tag = 0
            If Me.DepartmentIDComboBox.Tag Is Nothing Then Me.DepartmentIDComboBox.Tag = 0
            Me.DeptID = Me.DepartmentIDComboBox.Tag

            Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)

            Me.DepartmentIDComboBox.Items.Clear()
            Me.DepartmentIDComboBox.BeginUpdate()

            Dim selIndex As Integer = 0

            Dim SrchStr As String = "isEmployee = 1"
            For Each myRow In Me.MyDataSet.Tables("Employee").Select(SrchStr, Me.MyDataSet.Employee.isEmployeeColumn.ColumnName & " DESC, " & Me.MyDataSet.Employee.CompanyNameColumn.ColumnName & " ASC")


                Dim Nam As String = ""
                Dim coNam As String = ""
                Dim FNam As String = ""
                Dim SNam As String = ""
                Dim MNam As String = ""
                Dim EmpNo As String = ""
                If myRow.IsCompanyNameNull = False Then coNam = myRow.CompanyName
                If myRow.IsFirstNameNull = False Then FNam = myRow.FirstName
                If myRow.IsSurnameNull = False Then SNam = myRow.Surname
                If myRow.IsMiddleNameNull = False Then MNam = myRow.MiddleName
                Dim myName As String = coNam



                If myName.Length > 0 Then
                    item = New ListItem(myName, myRow.EmployeeID)
                    Departmentcount += 1
                    If myRow.EmployeeID = _deptID Then
                        selIndex = Departmentcount
                    End If
                    Me.DepartmentIDComboBox.Items.Add(item)

                End If

            Next

            'Me.DepartmentIDComboBox.Items.Add("   - - -   ")
            'Me.DepartmentIDComboBox.Items.Add("Add Employee...")
            Me.DepartmentIDComboBox.EndUpdate()

            If _deptID > 0 Then
                Me.DepartmentIDComboBox.SelectedIndex = selIndex - 1
            Else
                Me.DepartmentIDComboBox.SelectedIndex = 0
                Me.DepartmentIDComboBox.Text = "-Select Pastoral Leader-"

            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load Employee", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End Try

    End Sub


    Private Function GetCurrentDepartmentID() As Integer
        If Me.DepartmentIDComboBox.SelectedIndex = -1 Then
            ' no Record exist!
            Return -1
        Else
            Return CType(CType(Me.DepartmentIDComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function


    Private Sub LoadGroupList()

        Dim item As ListItem 'this is a class file
        Rolecount = 0
        Dim myRow As MainDataSet.GroupRow

        Try
            ' due to foreign key constraints, must first need to clear up related tables

            If Me.GroupIDComboBox.Tag Is DBNull.Value Then Me.GroupIDComboBox.Tag = 0
            If Me.GroupIDComboBox.Tag Is Nothing Then Me.GroupIDComboBox.Tag = 0
            Me.RoleID = Me.GroupIDComboBox.Tag

            Me.GroupTableAdapter.Fill(Me.MyDataSet.Group)

            Me.GroupIDComboBox.Items.Clear()
            Me.GroupIDComboBox.BeginUpdate()

            Dim selIndex As Integer = 0
            Dim SrchStr As String = ""

            If CoProductID = 2 Then
                SrchStr = "GroupID > 0"
                If _userID = 0 Then _roleID = 2 Else _roleID = Me.GroupIDComboBox.Tag
            Else
                '   SrchStr = "GroupID = 10 Or GroupID = 11 Or GroupID = 7 or GroupID = 1 or GroupID = 5"
                SrchStr = "GroupID > 0"
                _roleID = 1
                If _userID = 0 Then _roleID = 2 Else _roleID = Me.GroupIDComboBox.Tag

            End If
            For Each myRow In Me.MyDataSet.Tables("Group").Select(SrchStr)

                Dim coNam As String = ""
                If myRow.IsGroupNull = False Then coNam = myRow.Group
                Dim myName As String = coNam
                If myName.Length > 0 Then
                    item = New ListItem(myName, myRow.GroupID)
                    Rolecount += 1
                    If myRow.GroupID = _roleID Then
                        selIndex = Rolecount
                    End If
                    Me.GroupIDComboBox.Items.Add(item)
                End If
            Next

            Me.GroupIDComboBox.EndUpdate()
            If _roleID > 0 Then
                Me.GroupIDComboBox.SelectedIndex = selIndex - 1
            Else
                Me.GroupIDComboBox.SelectedIndex = 0
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load Group Roles", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End Try

    End Sub


    Private Function GetCurrentLoginGroupID() As Integer
        If Me.GroupIDComboBox.SelectedIndex = -1 Then
            ' no Record exist!
            Return -1
        Else
            Return CType(CType(Me.GroupIDComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function

    ''' <summary>
    ''' Data Entry Validation Method
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    ''' 
    Private Function ValidateValues() As Boolean

        Dim Valid As Boolean = False

        If Not ChkUserValidity(Me.UserNameTextBox.Text, _userID) Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "The username supplied is already registered by another user"
            Me.UserNameTextBox.Focus()
            Return Valid
        End If

        'If Not ValidatePassword(Me.PasswordTextBox.Text) Then
        '    System.Console.Beep()
        '    MessageBox.Show("Password supplied is not strong enough" & vbCrLf & _
        '                    "Please supply a combination of at least:" & vbCr & _
        '                    " - 8 Characters in length" & vbCr & _
        '                    " - 1 Upper case letter, eg A" & vbCr & _
        '                    " - 1 Lower case letter, eg a" & vbCr & _
        '                    " - 1 Numeric value, eg 1" & vbCr & _
        '                    " - 1 Special character, eg @", _
        '                    "Weak Password", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
        '    Me.ConfirmPasswordTextBox.Focus()
        '    Return Valid
        'End If

        'If UCase(Me.PasswordTextBox.Text) <> UCase(Me.ConfirmPasswordTextBox.Text) Then
        '    System.Console.Beep()
        '    MainMDI.StatusLabel.Text = "Password confirmation does not match the password supplied"
        '    Me.ConfirmPasswordTextBox.Focus()
        '    Return False
        'End If

        If Me.FirstNameTextBox.Text = "" Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Specify Firstname"
            Me.FirstNameTextBox.Focus()

        ElseIf Me.SurnameTextBox.Text = "" Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Specify Surname"
            Me.SurnameTextBox.Focus()

        ElseIf Me.UserNameTextBox.Text = "" Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Specify Username"
            Me.UserNameTextBox.Focus()

        ElseIf Me.PasswordTextBox.Text = "" Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Specify Password"
            Me.PasswordTextBox.Focus()

        ElseIf Me.RoleIDComboBox.SelectedIndex = -1 Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Select Role"
            Me.RoleIDComboBox.Focus()

        ElseIf Me.GroupIDComboBox.SelectedIndex = -1 Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Select Group"
            Me.GroupIDComboBox.Focus()

        ElseIf Me.YesRadioButton.Checked = True And Me.DepartmentIDComboBox.SelectedIndex = -1 Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Select Employee"
            Me.DepartmentIDComboBox.Focus()

        Else
            Valid = True
        End If

        Return Valid

    End Function

    Private Sub SaveButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveButton.Click

        If ValidateValues() = True Then

            If CoPharmacy Then

                If Me.DepartmentIDComboBox.SelectedValue = -1 Then
                    System.Console.Beep()
                    Me.DeptIDLabel.ForeColor = Color.Red
                    MainMDI.StatusLabel.Text = "Select Employee..."
                    Exit Sub
                End If

            End If

            If Me.EmployeeIDComboBox.SelectedValue = -1 Then
                System.Console.Beep()
                Me.DeptIDLabel.ForeColor = Color.Red
                MainMDI.StatusLabel.Text = "Select Department..."
                Exit Sub
            End If

            Dim GrpID As Integer = GetCurrentLoginGroupID()
         

            Dim rowsAffected As Integer = 0
            Dim usr As String = Me.FirstNameTextBox.Text & " " & Me.SurnameTextBox.Text
            'check if it is clone
            If Me.CloneCheckBox.Checked = True Then 'this is a clone
                _userID = 0
            End If

            'Check Multiple users
            If Not ChkUserValidity(usr, _userID) Then Exit Sub

            'Collect the ProjectIDs
            Dim Count As Integer = 0
            Dim PayeeIDs As String = ""
            Dim PID As Integer = 0
           
            'End of IDs

            If _userID = 0 Then

                Dim DepartmentID As Integer = 0
                Dim EmployeeID As Integer = 0
                If CoPharmacy Then DepartmentID = GetCurrentDepartmentID() Else DepartmentID = GetCurrentSectionID()
                Dim FirstName As String = Me.FirstNameTextBox.Text
                Dim Surname As String = Me.SurnameTextBox.Text
                Dim Email As String = Me.EmailTextBox.Text
                Dim RoleID As Integer = Me.RoleIDComboBox.SelectedValue
                Dim Username As String = Me.UserNameTextBox.Text
                Dim Password As String = Me.PasswordTextBox.Text
                Dim GroupID As Integer = GetCurrentLoginGroupID()
                Dim SectionID As Integer = 0
                Dim Tel As String = Me.ContactTextBox.Text

                If GroupID = 2 Then
                    SectionID = 1
                Else
                    SectionID = 1
                    PayeeIDs = "1"
                End If

                If Me.NoRadioButton.Checked Then EmployeeID = 0 Else EmployeeID = GetCurrentDepartmentID()
                Dim LastUpdated = Date.Now()
                DepartmentID = GetCurrentSectionID()
                Try
                    rowsAffected = SaveUsers(_userID, RoleID, DepartmentID, SectionID, FirstName, Surname, Email, Username, Password, PayeeIDs, "", Tel, GroupID, EmployeeID)
                    If rowsAffected > 0 Then

                        If userSet = False Then 'No users set yet
                            userSet = True
                            SetUserAtStart = False
                            MainMDI.SwitchUserToolStripMenuItem.Enabled = True
                            MainMDI.SetupUsersToolStripMenuItem.Enabled = False
                        End If

                        Call AddSuccessMessage()
                    Else
                        Call ProblemMessage()
                    End If

                Catch ex As Exception
                    MessageBox.Show("Problem creating User: " & ex.Message)
                End Try

            Else

                Dim DepartmentID As Integer = 0
                Dim EmployeeID As Integer = 0
                If CoPharmacy Then DepartmentID = GetCurrentDepartmentID() Else DepartmentID = GetCurrentSectionID()
                Dim FirstName As String = Me.FirstNameTextBox.Text
                Dim Surname As String = Me.SurnameTextBox.Text
                Dim Email As String = Me.EmailTextBox.Text
                Dim RoleID As Integer = Me.RoleIDComboBox.SelectedValue
                Dim Username As String = Me.UserNameTextBox.Text
                Dim Password As String = Me.PasswordTextBox.Text
                Dim GroupID As Integer = GetCurrentLoginGroupID()
                Dim SectionID As Integer = 0
                If GroupID = 2 Then
                    SectionID = 1
                Else
                    SectionID = 1
                    PayeeIDs = "1"

                End If
                Dim Tel As String = Me.ContactTextBox.Text

                If Me.NoRadioButton.Checked Then EmployeeID = 0 Else EmployeeID = GetCurrentDepartmentID()
                Dim LastUpdated = Date.Now()
                DepartmentID = GetCurrentSectionID()
                Try
                    rowsAffected = SaveUsers(_userID, RoleID, DepartmentID, SectionID, FirstName, Surname, Email, Username, Password, PayeeIDs, "", Tel, GroupID, EmployeeID)

                    If rowsAffected > 0 Then
                        Call EditSuccessMessage()
                    Else
                        Call ProblemMessage()
                    End If

                Catch ex As Exception
                    MessageBox.Show("Problem Updating User: " & ex.Message)
                End Try

            End If

            Call RefreshUserList()
            Me.Close()

        End If

    End Sub

    Private Sub CancelBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CancelBtn.Click
        Me.Close()
    End Sub

    Private Function ChkUserValidity(ByVal UserName As String, ByVal UserID As Integer) As Boolean

        Dim Valid As Boolean = True
        MainMDI.UsersTableAdapter.Fill(MainMDI.MyDataSet.Users)
        For Each myrow As MainDataSet.UsersRow In MainMDI.MyDataSet.Tables("Users").Select("Username = '" & UserName & "' And UsersID <> " & UserID)
            Valid = False
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Invalid Username!"
            Exit For
        Next

        Return Valid

    End Function

    Private Sub RoleIDComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RoleIDComboBox.SelectedIndexChanged

        'If Me.RoleIDComboBox.SelectedIndex = Rolecount Then
        '    Me.RoleIDComboBox.SelectedIndex = -1
        '    Me.RoleIDComboBox.Text = "-Select Role-"

        'ElseIf Me.RoleIDComboBox.SelectedIndex = Rolecount + 1 Then

        '    Call AddMessage()

        '    Dim frm As New RoleDialog

        '    With frm

        '        .DataSource = .MyDataSet
        '        .RoleID = 0
        '        'reset to NOT Clone, in case clone had been run before
        '        .CloneCheckBox.Checked = False

        '    End With

        '    frm.ShowDialog()
        '    frm = Nothing

        'End If

    End Sub


#Region "Load List"

    ' ''' <summary>
    ' ''' Read records from database, format them, and load into combobox
    ' ''' </summary>
    ' ''' <remarks></remarks>
    'Private Sub LoadRoleList()

    '    Dim item As ListItem 'this is a class file
    '    Rolecount = 0

    '    Dim myRow As MainDataSet.RoleRow

    '    Try
    '        ' due to foreign key constraints, must first need to clear up related tables
    '        Me.RoleTableAdapter.Fill(Me.MyDataSet.Role)

    '        Me.RoleIDComboBox.Items.Clear()
    '        Me.RoleIDComboBox.BeginUpdate()

    '        Dim selIndex As Integer = 0

    '        For Each myRow In Me.MyDataSet.Role

    '            item = New ListItem(myRow.Role.Trim, myRow.RoleID)

    '            Rolecount += 1

    '            If myRow.RoleID = _roleID Then
    '                selIndex = Rolecount
    '            End If


    '            Me.RoleIDComboBox.Items.Add(item)

    '        Next

    '        Me.RoleIDComboBox.Items.Add("   - - -   ")
    '        Me.RoleIDComboBox.Items.Add("Add Role...")
    '        Me.RoleIDComboBox.EndUpdate()

    '        If _roleID > 0 Then
    '            Me.RoleIDComboBox.SelectedIndex = selIndex - 1

    '        Else
    '            Me.RoleIDComboBox.SelectedIndex = 0
    '            Me.RoleIDComboBox.Text = "-Select Role-"

    '        End If

    '    Catch ex As Exception
    '        MessageBox.Show(ex.Message, "Load role", MessageBoxButtons.OK, MessageBoxIcon.Stop)
    '    End Try

    'End Sub

    ' ''' <summary>
    ' ''' Get the ID of the currently selected Item
    ' ''' </summary>
    ' ''' <returns></returns>
    ' ''' <remarks></remarks>
    'Private Function GetCurrentRoleID() As Integer
    '    If Me.RoleIDComboBox.SelectedIndex = -1 Then
    '        ' no Record exist!
    '        Return -1
    '    Else
    '        Return CType(CType(Me.RoleIDComboBox.SelectedItem, ListItem).Value, Integer)
    '    End If

    'End Function

#End Region

    Private Sub ViewButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ViewButton.Click
        If Me.PasswordTextBox.PasswordChar = "*" Then
            Me.PasswordTextBox.PasswordChar = ""
            Me.ViewButton.Text = "Hide"
        Else
            Me.PasswordTextBox.PasswordChar = ""
            Me.PasswordTextBox.PasswordChar = "*"
            Me.ViewButton.Text = "View"
        End If
    End Sub

    Private Sub PasswordTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles PasswordTextBox.Leave
        '    Me.PasswordTextBox.Text = LCase(Me.PasswordTextBox.Text)

        If Not ValidatePassword(Me.PasswordTextBox.Text) Then
            Me.ConfirmPasswordTextBox.Enabled = False
            Me.ConfirmPictureBox.Image = My.Resources._error
            Me.ConfirmPasswordTextBox.Text = ""
        Else
            If UCase(Me.PasswordTextBox.Text) <> UCase(Me.ConfirmPasswordTextBox.Text) Then
                Me.ConfirmPasswordTextBox.Text = ""
                Me.ConfirmPasswordTextBox.Focus()
            End If
            Me.ConfirmPasswordTextBox.Enabled = True
            MainMDI.StatusLabel.Text = "Ready..."
        End If

    End Sub

    Private Sub PasswordTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PasswordTextBox.TextChanged

        Dim password As String = Me.PasswordTextBox.Text
        ' Demonstrate that "Z9f%a>2kQ" is not complex.
        If Not ValidatePassword(password) Then
            Me.PasswordPictureBox.Image = My.Resources._error
        Else
            Me.PasswordPictureBox.Image = My.Resources.accept
            MainMDI.StatusLabel.Text = "Ready..."
        End If
    End Sub

    Private Sub SplitContainer1_Panel1_Paint(ByVal sender As System.Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles SplitContainer1.Panel1.Paint

    End Sub

    Private Sub DepartmentIDComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DepartmentIDComboBox.SelectedIndexChanged

        Me.DepartmentIDComboBox.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"

        If Me.DepartmentIDComboBox.SelectedIndex = Departmentcount Then
            Me.DepartmentIDComboBox.SelectedIndex = -1
            Me.DepartmentIDComboBox.Text = "-Select Employee-"

        ElseIf Me.DepartmentIDComboBox.SelectedIndex = Departmentcount + 1 Then

            Call AddMessage()

            'Get the coInitials

            Dim frm As New EmployeeDialog

            With frm

                .DataSource = .MyDataSet
                .EmployeeID = 0
                ' .GenEmpNo = True
                'reset to NOT Clone, in case clone had been run before
                .CloneCheckBox.Checked = False

            End With

            frm.ShowDialog()
            frm = Nothing

            Call LoadDepartmentList()

        End If

        If FrmShown Then

            If Me.DepartmentIDComboBox.SelectedIndex > -1 Then
                Dim MyEMpID As Integer = GetCurrentDepartmentID()
                FillEMpDetails(MyEMpID)
            End If
        End If
        'Me.DepartmentIDComboBox.ForeColor = Color.Black
        'MainMDI.StatusLabel.Text = "Ready"

        'If Me.DepartmentIDComboBox.SelectedIndex = Departmentcount Then
        '    Me.DepartmentIDComboBox.SelectedIndex = -1
        '    Me.DepartmentIDComboBox.Text = "-Select Department-"

        'ElseIf Me.DepartmentIDComboBox.SelectedIndex = Departmentcount + 1 Then

        '    Call AddMessage()

        '    Dim frm As New DepartmentDialog

        '    With frm

        '        .DataSource = .MyDataSet
        '        .DepartID = 0
        '        'reset to NOT Clone, in case clone had been run before
        '        .CloneCheckBox.Checked = False

        '    End With

        '    frm.ShowDialog()
        '    frm = Nothing

        '    Call LoadDepartmentList()

        'End If
    End Sub

    Private Sub FillEMpDetails(ByVal EmpID As Integer)

        Dim SNAme As String = ""
        Dim Fname As String = ""
        If con.State = ConnectionState.Closed Then con.Open()
        Dim dr As OleDbDataReader
        Dim Rows As New OleDbCommand
        Dim myStr As String = "SELECT FirstName, Surname FROM Employee WHERE EmployeeID = " & EmpID
        Rows.CommandText = myStr
        Rows.Connection = con
        dr = Rows.ExecuteReader()
        Do While dr.Read()
            SNAme = ""
            Fname = ""
            If Not dr("Surname") Is DBNull.Value Then SNAme = dr("Surname")
            If Not dr("FirstName") Is DBNull.Value Then Fname = dr("FirstName")
            Exit Do
        Loop
        If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()

        Me.FirstNameTextBox.Text = Fname
        Me.SurnameTextBox.Text = SNAme

    End Sub

    Private Sub LoadSectionList()

        Dim item As ListItem 'this is a class file
        Dim myRow As MainDataSet.EmployeeRow
        SuppCount = 0
        Try
            If Me.EmployeeIDComboBox.Tag Is DBNull.Value Then Me.EmployeeIDComboBox.Tag = 0
            If Me.EmployeeIDComboBox.Tag Is Nothing Then Me.EmployeeIDComboBox.Tag = 0
            _empID = Me.EmployeeIDComboBox.Tag
            Me.DepartmentTableAdapter.Fill(Me.MyDataSet.Department)

            Me.EmployeeIDComboBox.Items.Clear()
            Me.EmployeeIDComboBox.BeginUpdate()

            Dim selIndex As Integer = 0
            Dim SrchStr As String = ""
            SrchStr = "isSupplier = True"
            If _userID = 0 Then _empID = 4
            For Each myRow In Me.MyDataSet.Tables("Employee").Select(SrchStr)

                Dim coNam As String = ""
                Dim FNam As String = ""
                If myRow.IsCompanyNameNull = False Then coNam = myRow.CompanyName
                Dim myName As String = coNam
                ' Add item to combobox
                item = New ListItem(myName, myRow.EmployeeID)
                SuppCount += 1
                If myRow.EmployeeID = _empID Then selIndex = SuppCount
                Me.EmployeeIDComboBox.Items.Add(item)

            Next
            Me.EmployeeIDComboBox.EndUpdate()

            If _empID > 0 Then
                Me.EmployeeIDComboBox.SelectedIndex = selIndex - 1
            Else
                Me.EmployeeIDComboBox.SelectedIndex = -1
                Me.EmployeeIDComboBox.Text = "-Select Department-"
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load Section", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End Try

    End Sub

    Private Function GetCurrentSectionID() As Integer

        If Me.EmployeeIDComboBox.SelectedIndex = -1 Then
            Return -1
        Else
            Return CType(CType(Me.EmployeeIDComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function

    Private Sub EmployeeIDComboBox_SelectedIndexChanged_1(sender As System.Object, e As System.EventArgs) Handles EmployeeIDComboBox.SelectedIndexChanged

        MainMDI.StatusLabel.Text = "Ready"

        If Me.EmployeeIDComboBox.SelectedIndex = SuppCount Then
            Me.EmployeeIDComboBox.SelectedIndex = -1
            Me.EmployeeIDComboBox.Text = "-Select Section-"

        ElseIf Me.EmployeeIDComboBox.SelectedIndex = SuppCount + 1 Then

            Call AddMessage()

            Dim frm As New DepartmentDialog

            With frm

                .DataSource = .MyDataSet
                .DepartID = 0
                '  .GenEmpNo = True
                'reset to NOT Clone, in case clone had been run before
                .CloneCheckBox.Checked = False

            End With

            frm.ShowDialog()
            frm = Nothing

            Call LoadSectionList()

        End If

    End Sub

    Private Sub NoRadioButton_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles NoRadioButton.CheckedChanged
        If FrmShown Then
            If Me.YesRadioButton.Checked Then
                Me.DepartmentIDComboBox.Visible = True
                Me.GroupIDComboBox.Enabled = True
                Me.FirstNameTextBox.Enabled = False
                Me.SurnameTextBox.Enabled = False
            Else
                Me.DepartmentIDComboBox.Visible = False
                Me.GroupIDComboBox.Enabled = False
                Me.FirstNameTextBox.Enabled = True
                Me.SurnameTextBox.Enabled = True
                Me.FirstNameTextBox.Text = ""
                Me.SurnameTextBox.Text = ""
            End If
            If RoleID = 1 And LoginGroupID = 2 Then
                Me.GroupIDComboBox.Enabled = True
            Else
                Me.GroupIDComboBox.Enabled = True

            End If

        End If
    End Sub

    Private Sub YesRadioButton_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles YesRadioButton.CheckedChanged

        If FrmShown Then
            If Me.YesRadioButton.Checked Then
                Me.DepartmentIDComboBox.Visible = True
                Me.GroupIDComboBox.Enabled = True
                Me.FirstNameTextBox.Enabled = False
                Me.SurnameTextBox.Enabled = False
            Else
                Me.DepartmentIDComboBox.Visible = False
                Me.GroupIDComboBox.Enabled = False
                Me.FirstNameTextBox.Enabled = True
                Me.SurnameTextBox.Enabled = True
                Me.FirstNameTextBox.Text = ""
                Me.SurnameTextBox.Text = ""
            End If
            If RoleID = 1 And LoginGroupID = 2 Then
                Me.GroupIDComboBox.Enabled = True
            Else
                Me.GroupIDComboBox.Enabled = True

            End If

        End If

    End Sub

    Private Sub GroupIDComboBox_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) Handles GroupIDComboBox.SelectedIndexChanged

        If FrmShown Then
            Dim MyID As Integer = 0
            MyID = GetCurrentLoginGroupID()
            'If MyID = 2 Then
            '    Me.ProgramIDComboBox.Enabled = True
            'Else
            '    Me.ProgramIDComboBox.Enabled = False
            'End If
        End If
    End Sub

    Private Sub EmailTextBox_Leave(sender As Object, e As System.EventArgs) Handles EmailTextBox.Leave

        'If Not FrmShown Then Exit Sub
        'If Me.EmailTextBox.Text.Length > 0 Then
        '    If Not ValidateEmailAddress(Me.EmailTextBox.Text.Trim) Then
        '        Beep()
        '        MainMDI.StatusLabel.Text = "'" & Me.EmailTextBox.Text.Trim & "' is not a valid email address"
        '        Me.EmailTextBox.Focus()
        '    Else
        '        MainMDI.StatusLabel.Text = "Ready..."
        '    End If
        'End If
    End Sub

    Private Sub EmailTextBox_TextChanged(sender As System.Object, e As System.EventArgs) Handles EmailTextBox.TextChanged
        'If Me.EmailTextBox.Text.Length > 0 Then

        '    If ValidateEmailAddress(Me.EmailTextBox.Text) Then
        '        Me.EmailPictureBox.Image = My.Resources.accept
        '    Else
        '        Me.EmailPictureBox.Image = My.Resources._error
        '    End If
        'End If
    End Sub

    Private Sub UserNameTextBox_TextChanged(sender As System.Object, e As System.EventArgs) Handles UserNameTextBox.TextChanged
        If Me.UserNameTextBox.Text.Length > 0 Then
            If ChkUserValidity(Me.UserNameTextBox.Text, _userID) Then
                Me.UserPictureBox.Image = My.Resources.accept
            Else
                Me.UserPictureBox.Image = My.Resources._error
            End If
        End If
    End Sub

    Private Sub ConfirmPasswordTextBox_TextChanged(sender As System.Object, e As System.EventArgs) Handles ConfirmPasswordTextBox.TextChanged
        If Me.PasswordTextBox.Text.Length > 0 Then
            If UCase(Me.PasswordTextBox.Text) = UCase(Me.ConfirmPasswordTextBox.Text) Then
                Me.ConfirmPictureBox.Image = My.Resources.accept
            Else
                Me.ConfirmPictureBox.Image = My.Resources._error
            End If
        End If

    End Sub

End Class