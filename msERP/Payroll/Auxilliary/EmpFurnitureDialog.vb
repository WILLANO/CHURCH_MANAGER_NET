Imports System.Windows.Forms
Imports System.Data.OleDb
Imports System.Text.RegularExpressions
Imports System.Windows.Forms.TextBox
Imports System.Windows.Forms.ComboBox
Imports System.Data

Public Class EmpFurnitureDialog

    Private _EmpFurnitureID As Integer = 0
    Private payeeCount As Integer = 0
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

    Public Property EmpFurnitureID() As Integer
        Get
            Return _EmpFurnitureID
        End Get
        Set(ByVal value As Integer)
            _EmpFurnitureID = value
        End Set

    End Property

#End Region

    Private Sub EmpFurnitureDialog_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()

    End Sub

    Private Sub EmpFurnitureDialog_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        FrmClosing = True
        If con.State = ConnectionState.Open Then con.Close()

    End Sub

    Private Sub EmpFurnitureDialog_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.EmployeeBindingSource.Filter = "isEmployee = True"
        Me.EmpPayeeBindingSource.Filter = "isPayee = True"

        'load the necessary tableadapters
        Me.EmpPayeeTableAdapter.Fill(Me.MyDataSet.EmpPayee)
        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)

        If _EmpFurnitureID > 0 Then
            'tableadapter to refill the dialog fields
            Me.EmpFurnitureTableAdapter.Fill(Me.MyDataSet.EmpFurniture)

            With EmpFurnitureBindingSource
                .DataSource = MyDataSet
                .DataMember = "EmpFurniture"
                .Filter = "EmpFurnitureID = " & _EmpFurnitureID.ToString()
                .ResetBindings(True)
            End With
        Else
            Me.EmployeeIDComboBox.SelectedValue = MyEmpID
        End If

        FormatMe(CostTextBox)
        FormatMe(RentpmTextBox)

        If RentedCheckBox.Checked = False Then

            Me.RentpmTextBox.ReadOnly = True
            Me.RentpmTextBox.Text = 0
            FormatMe(RentpmTextBox)

        Else

            Me.RentpmTextBox.ReadOnly = False
            FormatMe(RentpmTextBox)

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

        FormatMe(CostTextBox)
        FormatMe(RentpmTextBox)

        Call LoadPayeeList()
        Call LoadEmployeeList()

    End Sub

    Private Sub EmpFurnitureDialog_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown
        FrmShown = True
    End Sub


    Private Sub SaveButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveButton.Click

        If Me.EmployeeIDComboBox.SelectedIndex = -1 Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Select Employee"
            Me.EmployeeIDComboBox.Focus()
            Exit Sub
        ElseIf Me.PayeeIDComboBox.SelectedIndex = -1 Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Select Payee"
            Me.PayeeIDComboBox.Focus()
            Exit Sub
        End If

        FormatMe(CostTextBox)
        FormatMe(RentpmTextBox)

        Dim EmpFurnitureRow As MainDataSet.EmpFurnitureRow

        'check if it is clone
        If Me.CloneCheckBox.Checked = True Then 'this is a clone
            _EmpFurnitureID = 0
        End If

        'check if it is a new record or edit
        If _EmpFurnitureID = 0 Then 'new record
            EmpFurnitureRow = MyDataSet.EmpFurniture.NewEmpFurnitureRow()

            With EmpFurnitureRow

                .EmployeeID = GetCurrentEmployeeID()

                .EmpFurnitureNo = EmpFurnitureNoTextBox.Text
                .rented = RentedCheckBox.Checked
                .Cost = CostTextBox.Text
                .Rentpm = Me.RentpmTextBox.Text
                .LastUpdated = Date.Now()

            End With
            MyDataSet.EmpFurniture.AddEmpFurnitureRow(EmpFurnitureRow)

            Try
                Dim rowsAffected As Integer = 0
                rowsAffected = Me.EmpFurnitureTableAdapter.Update(Me.MyDataSet)
                If rowsAffected > 0 Then
                    Call AddSuccessMessage()
                Else
                    Call ProblemMessage()
                End If
            Catch ex As Exception
                MessageBox.Show("Problem creating Furniture: " & ex.Message)
            End Try

        Else

            EmpFurnitureRow = MyDataSet.EmpFurniture.FindByEmpFurnitureID(_EmpFurnitureID)

            With EmpFurnitureRow
                .BeginEdit()
                .EmployeeID = GetCurrentEmployeeID()
                .PayeeID = GetCurrentPayeeID()
                .EmpFurnitureNo = EmpFurnitureNoTextBox.Text
                .rented = RentedCheckBox.Checked
                .Cost = CostTextBox.Text
                .Rentpm = Me.RentpmTextBox.Text
                .LastUpdated = Date.Now()

                .EndEdit()
            End With

            Try
                Dim rowsAffected As Integer = 0
                rowsAffected = Me.EmpFurnitureTableAdapter.Update(Me.MyDataSet)
                If rowsAffected > 0 Then
                    Call EditSuccessMessage()
                Else
                    Call ProblemMessage()
                End If
            Catch ex As Exception
                MessageBox.Show("Problem Updating Furniture: " & ex.Message)
            End Try

        End If

        Call RefreshEmpFurnitureList()
        Me.Close()

    End Sub

    Private Sub CostTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles CostTextBox.Leave
        FormatMe(CostTextBox)
    End Sub

    Private Sub CostTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CostTextBox.TextChanged

        ValidateMe(CostTextBox)
        If Not IsNumeric(Me.CostTextBox.Text) Then Me.CostTextBox.Text = 0
        If CDec(Me.CostTextBox.Text) < 0 Then Me.CostTextBox.Text = 0

    End Sub

    Private Sub CancelBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CancelBtn.Click
        Me.Close()
    End Sub

    'Private Sub PayeeIDComboBox_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles PayeeIDComboBox.GotFocus

    '    Dim PayeeID As Integer = Me.PayeeIDComboBox.SelectedValue
    '    Me.EmpPayeeTableAdapter.Fill(Me.MyDataSet.EmpPayee)
    '    Me.PayeeIDComboBox.SelectedValue = PayeeID

    'End Sub

    Private Sub RentpmTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles RentpmTextBox.Leave
        FormatMe(RentpmTextBox)
    End Sub

    Private Sub RentpmTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RentpmTextBox.TextChanged
        ValidateMe(RentpmTextBox)
        If Not IsNumeric(Me.RentpmTextBox.Text) Then Me.RentpmTextBox.Text = 0
        If CDec(Me.RentpmTextBox.Text) < 0 Then Me.RentpmTextBox.Text = 0
    End Sub

    Private Sub RentedCheckBox_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RentedCheckBox.CheckedChanged

        If RentedCheckBox.Checked = False Then

            Me.RentpmTextBox.ReadOnly = True
            Me.RentpmTextBox.Text = 0
            FormatMe(RentpmTextBox)

        Else

            Me.RentpmTextBox.ReadOnly = False
            Me.RentpmTextBox.Text = 0
            FormatMe(RentpmTextBox)
            Me.RentpmTextBox.Focus()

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

    Private Sub EmployeeIDComboBox_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles EmployeeIDComboBox.TextChanged

        If FrmShown And Not FrmClosing Then
            EmployeeTextChanged = True
        End If

    End Sub

    Dim PayeeTextChanged As Boolean = False

    Private Sub PayeeIDComboBox_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles PayeeIDComboBox.LostFocus

        If FrmShown And Not FrmClosing And PayeeTextChanged Then
            Dim exists As Boolean = TestComboItems(Me.PayeeIDComboBox)
            If Not exists Then
                Beep()
                Call InvalidComboValue(Me.PayeeIDComboBox)
            End If
        End If

        PayeeTextChanged = False

    End Sub

    Private Sub PayeeIDComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PayeeIDComboBox.SelectedIndexChanged

        MainMDI.StatusLabel.Text = "Ready"

        If FrmShown And Not FrmClosing Then

            If Me.PayeeIDComboBox.SelectedIndex = payeeCount Then
                Me.PayeeIDComboBox.SelectedIndex = -1
                Me.PayeeIDComboBox.Text = "-Select Payee-"

            ElseIf Me.PayeeIDComboBox.SelectedIndex = payeeCount + 1 Then

                Call AddMessage()

                Dim frm As New EmpPayeeDialog

                With frm

                    .FromAnotherForm = "EmpFurnitureDialog"
                    .DataSource = .MyDataSet
                    .PayeeID = 0
                    'reset to NOT Clone, in case clone had been run before
                    .CloneCheckBox.Checked = False

                End With

                frm.ShowDialog()
                frm = Nothing

                Call LoadPayeeList()

            End If

        End If

    End Sub

    Private Sub PayeeIDComboBox_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles PayeeIDComboBox.TextChanged

        If FrmShown And Not FrmClosing Then
            PayeeTextChanged = True
        End If

    End Sub


    Private Sub InvalidComboValue(ByVal myCombo As ComboBox)

        Beep()
        Dim result As DialogResult

        If myCombo Is Me.PayeeIDComboBox Then

            result = MessageBox.Show("The Payee does not Exist! Do you want to create it? ", "Payee", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            If result = Windows.Forms.DialogResult.Yes Then

                Call AddMessage()

                Me.PayeeIDComboBox.Tag = 0

                Dim frm As New EmpPayeeDialog

                With frm
                    .FromAnotherForm = "EmpFurnitureDialog"
                    .PayeeTextBox.Text = Me.PayeeIDComboBox.Text
                    .DataSource = .MyDataSet
                    .PayeeID = 0
                    'reset to NOT Clone, in case clone had been run before
                    .CloneCheckBox.Checked = False
                End With

                frm.ShowDialog()
                frm = Nothing

                Call LoadPayeeList()

            Else
                Me.PayeeIDComboBox.SelectedIndex = -1
                Me.PayeeIDComboBox.Text = "-Select Payee-"
            End If

        ElseIf myCombo Is Me.EmployeeIDComboBox Then

            MessageBox.Show("The Employee does not Exist!", "Employee", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Me.EmployeeIDComboBox.SelectedIndex = -1
            Me.EmployeeIDComboBox.Text = "-Select Employee-"

        End If

    End Sub


#Region "Load List"

    Private Sub LoadPayeeList()

        Dim item As ListItem 'this is a class file
        payeeCount = 0
        Dim _PayeeID As Integer = 0

        Try

            'Due to foreign key constraints, must first need to clear up related tables
            Dim MyID As Integer = 0
            Dim Nam As String = ""

            If Me.PayeeIDComboBox.Tag Is DBNull.Value Then Me.PayeeIDComboBox.Tag = 0
            If Me.PayeeIDComboBox.Tag Is Nothing Then Me.PayeeIDComboBox.Tag = 0

            _PayeeID = Me.PayeeIDComboBox.Tag

            If Me.PayeeIDComboBox.Items.Count > 0 Then Me.PayeeIDComboBox.Items.Clear()
            Me.PayeeIDComboBox.BeginUpdate()

            Dim selIndex As Integer = 0

            If con.State = ConnectionState.Closed Then con.Open()
            Dim dr As OleDbDataReader
            Dim rows As New OleDbCommand
            Dim mystr As String = "SELECT EmployeeID, Surname FROM Employee WHERE isPayee = True"
            rows.CommandText = mystr
            rows.Connection = con
            dr = rows.ExecuteReader()

            Do While dr.Read()
                MyID = 0
                Nam = ""
                If Not dr("EmployeeID") Is DBNull.Value Then MyID = dr("EmployeeID")
                If Not dr("Surname") Is DBNull.Value Then Nam = dr("Surname")

                item = New ListItem(Nam, MyID)
                payeeCount += 1
                If MyID = _PayeeID Then selIndex = payeeCount
                Me.PayeeIDComboBox.Items.Add(item)
            Loop
            If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()

            Me.PayeeIDComboBox.Items.Add("   - - -   ")
            Me.PayeeIDComboBox.Items.Add("Add a new Payee...")
            Me.PayeeIDComboBox.EndUpdate()

            If _PayeeID > 0 Then
                Me.PayeeIDComboBox.SelectedIndex = selIndex - 1
            Else
                Me.PayeeIDComboBox.SelectedIndex = 0
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load Payee", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End Try

        If con.State = ConnectionState.Open Then con.Close()

    End Sub


    Private Function GetCurrentPayeeID() As Integer
        If Me.PayeeIDComboBox.SelectedIndex = -1 Then
            ' no account exist!
            Return -1
        Else
            Return CType(CType(Me.PayeeIDComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function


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

#End Region

    Private Sub EmployeeEditButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EmployeeEditButton.Click

        If Me.EmployeeIDComboBox.SelectedIndex > -1 Then

            Dim myID As Integer = GetCurrentEmployeeID()

            Call EditRecordMessage()

            Me.EmployeeIDComboBox.Tag = 0

            Dim frm As New EmployeeDialog

            With frm
                .FromAnotherForm = "EmpFurnitureDialog"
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

    Private Sub PayeeEditButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PayeeEditButton.Click

        If Me.PayeeIDComboBox.SelectedIndex > -1 Then

            Dim myID As Integer = GetCurrentPayeeID()

            Call EditRecordMessage()

            Me.PayeeIDComboBox.Tag = 0

            Dim frm As New EmpPayeeDialog

            With frm
                .FromAnotherForm = "EmpFurnitureDialog"
                .DataSource = .MyDataSet
                .PayeeID = myID
                'reset to NOT Clone, in case clone had been run before
                .CloneCheckBox.Checked = False
            End With

            frm.ShowDialog()
            frm = Nothing

            Call LoadPayeeList()

        End If

    End Sub

End Class