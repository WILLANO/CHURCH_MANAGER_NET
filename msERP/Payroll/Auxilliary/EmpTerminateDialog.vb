Imports System.Data.OleDb

Public Class EmpTerminateDialog

    Private _terminateID As Integer

#Region "PropertySettings"

    Public Property DataSource() As MainDataSet
        Get
            Return MyDataSet
        End Get
        Set(ByVal value As MainDataSet)
            MyDataSet = value
        End Set
    End Property

    Public Property TerminateID() As Integer
        Get
            Return _terminateID
        End Get
        Set(ByVal value As Integer)
            _terminateID = value
        End Set

    End Property

#End Region

    Private Sub EmpTerminateDialog_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()

    End Sub

    Private Sub EmpTerminateDialog_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.EmployeeBindingSource.Filter = "isEmployee = True"

        'Load adapters
        Me.PayslipItemsTableAdapter.Fill(Me.MyDataSet.PayslipItems)
        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)

        If _terminateID > 0 Then

            'tableadapter to refill the dialog fields
            Me.EmpTerminateTableAdapter.Fill(Me.MyDataSet.EmpTerminate)

            With Me.EmpTerminateBindingSource
                .DataSource = MyDataSet
                .DataMember = "EmpTerminate"
                .Filter = "EmpTerminateID = " & _terminateID.ToString()
                .ResetBindings(True)
            End With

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

    End Sub

    Private Sub SaveButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveButton.Click

        If Me.EmployeeIDComboBox.SelectedIndex = -1 Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Select Employee"
            Me.EmployeeIDComboBox.Focus()
            Exit Sub
        End If


        Dim EmpID As Integer = Me.EmployeeIDComboBox.SelectedValue

        Dim TerminateRow As MainDataSet.EmpTerminateRow
        Dim rowsAffected As Integer = 0

        'check if it is clone
        If Me.CloneCheckBox.Checked = True Then 'this is a clone
            _terminateID = 0
        End If

        'check if it is a new record or edit
        If _terminateID = 0 Then 'new record
            TerminateRow = MyDataSet.EmpTerminate.NewEmpTerminateRow()

            With TerminateRow

                .EmployeeID = Me.EmployeeIDComboBox.SelectedValue
                '.Email = Me.EmailCheckBox.Checked
                .Letter = Me.LetterCheckBox.Checked
                .Lumpsum = Me.LumpsumCheckBox.Checked
                .LastUpdated = Date.Now()

            End With

            MyDataSet.EmpTerminate.AddEmpTerminateRow(TerminateRow)

            Try
                rowsAffected = Me.EmpTerminateTableAdapter.Update(Me.MyDataSet)
                If rowsAffected > 0 Then
                    Call AddSuccessMessage()
                Else
                    Call ProblemMessage()
                End If
            Catch ex As Exception
                MessageBox.Show("Problem creating Termination: " & ex.Message)
            End Try

        Else

            'possible errors: table primary key not set; form's dataset not renamed
            TerminateRow = MyDataSet.EmpTerminate.FindByEmpTerminateID(_terminateID)

            With TerminateRow

                .BeginEdit()

                .EmployeeID = Me.EmployeeIDComboBox.SelectedValue
                '.Email = Me.EmailCheckBox.Checked
                .Letter = Me.LetterCheckBox.Checked
                .Lumpsum = Me.LumpsumCheckBox.Checked
                .LastUpdated = Date.Now()

                .EndEdit()

            End With

            Try
                rowsAffected = Me.EmpTerminateTableAdapter.Update(Me.MyDataSet)
                If rowsAffected > 0 Then
                    Call EditSuccessMessage()
                Else
                    Call ProblemMessage()
                End If
            Catch ex As Exception
                MessageBox.Show("Problem updating Termination: " & ex.Message)
            End Try

        End If

        'call procedure to deactivate employee
        Call DeactivateEmployee(EmpID)
        Call CloseEmployeePayslips(EmpID)

        Call RefreshEmployeeList()
        Call RefreshPayslipItemsList()
        Call RefreshEmpTerminateList()

        Me.Close()

    End Sub

    Private Sub DeactivateEmployee(ByVal EmpID As Integer)

        Try
            'Deactive the employee
            Dim empRow As MainDataSet.EmployeeRow
            Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)
            empRow = Me.MyDataSet.Employee.FindByEmployeeID(EmpID)

            empRow.DateExited = Date.Now()
            empRow.Active = False
            Me.EmployeeTableAdapter.Update(Me.MyDataSet)

        Catch ex As Exception

            MessageBox.Show("Problem deactivating employee: " & ex.Message)

        End Try

    End Sub

    Private Sub CloseEmployeePayslips(ByVal EmpID As Integer)


        If con.State = ConnectionState.Closed Then
            con.Open() 'Open connection
        End If

        Dim dr As OleDbDataReader


        Dim checkEmployee As New OleDbCommand("SELECT PayslipItems.SlipID FROM PayslipItems WHERE PayslipItems.EmployeeID = " & EmpID, con)
        dr = checkEmployee.ExecuteReader()

        Do While dr.Read()

            Dim myID As Integer = dr("SlipID")
            Dim PayslipItemsRow As MainDataSet.PayslipItemsRow
            PayslipItemsRow = MyDataSet.PayslipItems.FindBySlipID(myID)
            PayslipItemsRow.Closed = True
            Me.PayslipItemsTableAdapter.Update(Me.MyDataSet)

        Loop

        dr.Close() 'close the dr
        con.Close() 'Close connection

    End Sub

    Private Sub CancelBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CancelBtn.Click

        Me.Close()

    End Sub

    Private Sub LumpsumCheckBox_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LumpsumCheckBox.CheckedChanged

        EmployeeTermination = 0
        If Me.LumpsumCheckBox.Checked = True Then

            EmployeeTermination = Me.EmployeeIDComboBox.SelectedValue
            Call AddEmpLumpsum()
            Call RefreshEmpLumpsumList()

        End If

    End Sub
    Private Sub EmployeeIDComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EmployeeIDComboBox.SelectedIndexChanged

        MainMDI.StatusLabel.Text = "Ready"

        If Me.EmployeeIDComboBox.SelectedValue <> Nothing Then

            Dim MyID As Integer = Me.EmployeeIDComboBox.SelectedValue
            Call EmployeeStatus(MyID)

            If EmpActiveState = False Then
                Me.SaveButton.Enabled = False
            Else
                Me.SaveButton.Enabled = True
            End If

        End If

    End Sub

End Class