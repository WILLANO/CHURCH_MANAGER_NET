Imports System.Windows.Forms
Imports System.Data.OleDb
Imports System.Text.RegularExpressions
Imports System.Windows.Forms.TextBox
Imports System.Windows.Forms.ComboBox
Imports System.Data

Public Class EmpBankDialog

    Private _EmpBankID As Integer = 0
    Private bankCount As Integer = 0
    Private employeeCount As Integer = 0
    Private currencyCount As Integer = 0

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

    Public Property EmpBankID() As Integer
        Get
            Return _EmpBankID
        End Get
        Set(ByVal value As Integer)
            _EmpBankID = value
        End Set

    End Property

#End Region

    Private Sub EmpBankDialog_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed
        Call ListForms()
    End Sub
    Private Sub EmpBankDialog_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown
        FrmShown = True
    End Sub

    Private Sub EmpBankDialog_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load


        Me.EmployeeBindingSource.Filter = "isEmployee = True"

        'load the necessary tableadapters
        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)
        Me.BankListTableAdapter.Fill(Me.MyDataSet.BankList)
        Me.CurrencyTableAdapter.Fill(Me.MyDataSet.Currency)

        If _EmpBankID > 0 Then
            'tableadapter to refill the dialog fields
            Me.EmployeeBankTableAdapter.Fill(Me.MyDataSet.EmployeeBank)

            With EmployeeBankBindingSource
                .DataSource = MyDataSet
                .DataMember = "EmpBank"
                .Filter = "EmpBankID = " & _EmpBankID.ToString()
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

        Call LoadCurrencyList()
        Call LoadEmployeeList()
        Call LoadBankList()
    End Sub

    Private Sub InvalidComboValue(ByVal myCombo As ComboBox)

        Beep()
        If myCombo Is Me.BankIDComboBox Then

            MessageBox.Show("The Bank does not Exist!", "Bank", MessageBoxButtons.OK, MessageBoxIcon.Warning)

            Me.BankIDComboBox.SelectedIndex = -1
            Me.BankIDComboBox.Text = "-Select Project-"

        ElseIf myCombo Is Me.EmployeeIDComboBox Then

            MessageBox.Show("The Employee does not Exist!", "Employee", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Me.EmployeeIDComboBox.SelectedIndex = -1
            Me.EmployeeIDComboBox.Text = "-Select Employee-"

        ElseIf myCombo Is Me.CurrencyIDComboBox Then
            MessageBox.Show("The Currency does not Exist!", "Currency", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Me.CurrencyIDComboBox.SelectedIndex = -1
            Me.CurrencyIDComboBox.Text = "-Select Currency-"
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

    Private Sub LoadBankList()
        Dim item As ListItem 'this is a class file
        bankCount = 0
        Dim _BankID As Integer = 0

        Try

            'Due to foreign key constraints, must first need to clear up related tables
            Dim MyID As Integer = 0
            Dim Nam As String = ""

            If Me.BankIDComboBox.Tag Is DBNull.Value Then Me.BankIDComboBox.Tag = 0
            If Me.BankIDComboBox.Tag Is Nothing Then Me.BankIDComboBox.Tag = 0

            _BankID = Me.BankIDComboBox.Tag

            If Me.BankIDComboBox.Items.Count > 0 Then Me.BankIDComboBox.Items.Clear()
            Me.BankIDComboBox.BeginUpdate()

            Dim selIndex As Integer = 0

            If con.State = ConnectionState.Closed Then con.Open()
            Dim dr As OleDbDataReader
            Dim rows As New OleDbCommand
            Dim mystr As String = "SELECT BankID, BankName FROM BankList "
            rows.CommandText = mystr
            rows.Connection = con
            dr = rows.ExecuteReader()

            Do While dr.Read()
                MyID = 0
                Nam = ""
                If Not dr("BankID") Is DBNull.Value Then MyID = dr("BankID")
                If Not dr("BankName") Is DBNull.Value Then Nam = dr("BankName")

                item = New ListItem(Nam, MyID)
                bankCount += 1
                If MyID = _BankID Then selIndex = bankCount
                Me.BankIDComboBox.Items.Add(item)
            Loop
            If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()

            Me.BankIDComboBox.EndUpdate()

            If _BankID > 0 Then
                Me.BankIDComboBox.SelectedIndex = selIndex - 1
            Else
                Me.BankIDComboBox.SelectedIndex = 0
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load Banks", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End Try

        If con.State = ConnectionState.Open Then con.Close()
    End Sub

    Private Function GetCurrentBankID() As Integer

        If Me.BankIDComboBox.SelectedIndex = -1 Then
            ' no account exist!
            Return -1
        Else
            Return CType(CType(Me.BankIDComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function

    Private Sub LoadCurrencyList()
        Dim item As ListItem 'this is a class file
        currencyCount = 0
        Dim _CurrencyID As Integer = 0

        Try

            'Due to foreign key constraints, must first need to clear up related tables
            Dim MyID As Integer = 0
            Dim Nam As String = ""

            If Me.CurrencyIDComboBox.Tag Is DBNull.Value Then Me.CurrencyIDComboBox.Tag = 0
            If Me.CurrencyIDComboBox.Tag Is Nothing Then Me.CurrencyIDComboBox.Tag = 0

            _CurrencyID = Me.CurrencyIDComboBox.Tag

            If Me.CurrencyIDComboBox.Items.Count > 0 Then Me.CurrencyIDComboBox.Items.Clear()
            Me.CurrencyIDComboBox.BeginUpdate()

            Dim selIndex As Integer = 0

            If con.State = ConnectionState.Closed Then con.Open()
            Dim dr As OleDbDataReader
            Dim rows As New OleDbCommand
            Dim mystr As String = "SELECT CurrencyID, Currency FROM Currency"
            rows.CommandText = mystr
            rows.Connection = con
            dr = rows.ExecuteReader()

            Do While dr.Read()
                MyID = 0
                Nam = ""
                If Not dr("CurrencyID") Is DBNull.Value Then MyID = dr("CurrencyID")
                If Not dr("Currency") Is DBNull.Value Then Nam = dr("Currency")

                item = New ListItem(Nam, MyID)
                currencyCount += 1
                If MyID = _CurrencyID Then selIndex = currencyCount
                Me.CurrencyIDComboBox.Items.Add(item)
            Loop
            If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()

            Me.CurrencyIDComboBox.EndUpdate()

            If _CurrencyID > 0 Then
                Me.CurrencyIDComboBox.SelectedIndex = selIndex - 1
            Else
                Me.CurrencyIDComboBox.SelectedIndex = 0
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load Currency", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End Try

        If con.State = ConnectionState.Open Then con.Close()
    End Sub

    Private Function GetCurrentCurrencyID() As Integer

        If Me.CurrencyIDComboBox.SelectedIndex = -1 Then
            ' no account exist!
            Return -1
        Else
            Return CType(CType(Me.CurrencyIDComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function

#End Region

    Dim EmployeeTextChanged As Boolean = False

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

    Dim BankTextChanged As Boolean = False

    Private Sub BankIDComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BankIDComboBox.SelectedIndexChanged

        If FrmShown And Not FrmClosing Then

            MainMDI.StatusLabel.Text = "Ready"
            If Me.BankIDComboBox.SelectedIndex > -1 Then
                Dim MyID As Integer = GetCurrentBankID()
            End If
        End If
    End Sub
    Dim CurrencyTextChanged As Boolean = False

    Private Sub CurrencyIDComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CurrencyIDComboBox.SelectedIndexChanged
        If FrmShown And Not FrmClosing Then

            MainMDI.StatusLabel.Text = "Ready"
            If Me.CurrencyIDComboBox.SelectedIndex > -1 Then
                Dim MyID As Integer = GetCurrentCurrencyID()
            End If
        End If
    End Sub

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

    Private Sub BankEditButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BankEditButton.Click

        If Me.BankIDComboBox.SelectedIndex > -1 Then

            Dim myID As Integer = GetCurrentBankID()
            Call EditRecordMessage()

            Me.BankIDComboBox.Tag = 0

            Dim frm As New BankListDialog
            With frm
                .FromAnotherForm = "EmpBankDialog"
                .DataSource = .MyDataSet
                .BankID = myID
                .CloneCheckBox.Checked = False
            End With
            frm.ShowDialog()
            frm = Nothing

            Call LoadBankList()
        End If
    End Sub

    Private Sub CurrencyEditButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CurrencyEditButton.Click

    End Sub

    Private Sub SaveButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveButton.Click

        If Me.EmployeeIDComboBox.SelectedIndex = -1 Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Select Employee"
            Me.EmployeeIDComboBox.Focus()
            Exit Sub

        ElseIf Me.BankIDComboBox.SelectedIndex = -1 Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Select Bank"
            Me.BankIDComboBox.Focus()
            Exit Sub

        ElseIf Me.CurrencyIDComboBox.SelectedIndex = -1 Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Select Currency"
            Me.CurrencyIDComboBox.Focus()
            Exit Sub
        End If



        Dim EmpBankRow As MainDataSet.EmployeeBankRow

        'check if it is clone
        If Me.CloneCheckBox.Checked = True Then 'this is a clone
            _EmpBankID = 0
        End If

        'check if it is a new record or edit
        If _EmpBankID = 0 Then 'new record
            EmpBankRow = MyDataSet.EmployeeBank.NewEmployeeBankRow()

            With EmpBankRow

                .EmployeeID = GetCurrentEmployeeID()
                .BankID = GetCurrentBankID()
                .CurrencyID = GetCurrentCurrencyID()
                .AccountNo = Me.AccountNoTextBox.Text
                .LastUpdated = Date.Now()

            End With
            MyDataSet.EmployeeBank.AddEmployeeBankRow(EmpBankRow)

            Try
                Dim rowsAffected As Integer = 0
                rowsAffected = Me.EmployeeBankTableAdapter.Update(Me.MyDataSet)
                If rowsAffected > 0 Then
                    Call AddSuccessMessage()
                Else
                    Call ProblemMessage()
                End If
            Catch ex As Exception
                MessageBox.Show("Problem creating Banks: " & ex.Message)
            End Try

        Else

            EmpBankRow = MyDataSet.EmployeeBank.FindByEmployeeBankID(_EmpBankID)

            With EmpBankRow
                .BeginEdit()
                .EmployeeID = GetCurrentEmployeeID()
                .BankID = GetCurrentBankID()
                .CurrencyID = GetCurrentCurrencyID()
                .AccountNo = Me.AccountNoTextBox.Text
                .LastUpdated = Date.Now()

                .EndEdit()
            End With

            Try
                Dim rowsAffected As Integer = 0
                rowsAffected = Me.EmployeeBankTableAdapter.Update(Me.MyDataSet)
                If rowsAffected > 0 Then
                    Call EditSuccessMessage()
                Else
                    Call ProblemMessage()
                End If
            Catch ex As Exception
                MessageBox.Show("Problem Updating Bank: " & ex.Message)
            End Try

        End If

        'Call RefreshEmpBankList()
        Me.Close()
    End Sub

    Private Sub CancelBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CancelBtn.Click
        Me.Close()
    End Sub

    Private Sub EmployeeIDComboBox_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles EmployeeIDComboBox.TextChanged
        If FrmShown And Not FrmClosing Then
            EmployeeTextChanged = True
        End If
    End Sub

    Private Sub BankIDComboBox_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles BankIDComboBox.TextChanged
        If FrmShown And Not FrmClosing Then
            BankTextChanged = True
        End If
    End Sub

    Private Sub CurrencyIDComboBox_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles CurrencyIDComboBox.TextChanged
        If FrmShown And Not FrmClosing Then
            CurrencyTextChanged = True
        End If
    End Sub
End Class