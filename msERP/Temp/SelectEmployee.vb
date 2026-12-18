Public Class SelectEmployee

    Dim f As New FillClass
    Dim CustomerID As Integer = 0
    Dim EmployeeID As Integer = 0
    Dim OthersID As Integer = 0

    Private Sub SelectEmployee_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load


        Me.OtherTableAdapter.Fill(Me.MyDataSet.Other)
        Me.CustomerTableAdapter.Fill(Me.MyDataSet.Customer)
        Me.AccountsTableAdapter.Fill(Me.MyDataSet.Accounts)
        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)
        Me.EmployeeBindingSource.Filter = "isEmployee = True"
        Me.StartDateDateTimePicker.Value = DateAdd(DateInterval.Month, -1, Date.Now())
        Me.StatusLabel.Text = "Ready"
        MySelectRslt = 0
        Call LoadEmployeeList()

    End Sub

    Private Sub FillCombo()

        If rptInKindSelectID = 1 Then
            f.FillCombo(Me.MyIDComboBox, "Customer", "CustomerID", CustomerID, "FirstName, MiddleName, Surname", "", False, True)
        ElseIf rptInKindSelectID = 3 Then
            f.FillCombo(Me.MyIDComboBox, "Other", "OtherID", OthersID, "FirstName, MiddleName, Surname", "", False, True)

        ElseIf rptInKindSelectID = 2 Then
            myComboTableName = "Employee"
        End If

        'f.FillCombo(Me.MyIDComboBox, "Employee", "EmployeeID", EmployeeID, "Surname, FirstName", "isEmployee = True", False, True)
        'f.FillCombo(Me.MyIDComboBox, "Employee", "EmployeeID", EmployeeID, "Surname, FirstName", "isSupplier = True", False, True)


    End Sub
    Private Sub LoadEmployeeList()

        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)
        Dim count As Integer = 0

        Dim item As ListItem 'this is a class file
        Dim myRow As MainDataSet.EmployeeRow

        Try

            Me.MyIDComboBox.Items.Clear()
            Me.MyIDComboBox.BeginUpdate()

            Dim selIndex As Integer = 0

            Me.MyIDComboBox.Items.Add("All Imprests")

            Dim SrchStr As String = "isEmployee = True And EmployeeID > 1"
            For Each myRow In Me.MyDataSet.Employee.Select(SrchStr, Me.MyDataSet.Employee.FirstNameColumn.ColumnName & " ASC, " & Me.MyDataSet.Employee.SurnameColumn.ColumnName & " ASC")

                Dim coNam As String = ""
                Dim FNam As String = ""
                Dim SNam As String = ""
                Dim MNam As String = ""
                Dim EmpNo As String = ""
                If myRow.IsCompanyNameNull = False Then coNam = myRow.CompanyName
                If myRow.IsFirstNameNull = False Then FNam = myRow.FirstName
                If myRow.IsSurnameNull = False Then SNam = myRow.Surname
                If myRow.IsMiddleNameNull = False Then MNam = myRow.MiddleName
                If myRow.IsEmpNoNull = False Then EmpNo = myRow.EmpNo
                Dim myName As String = FNam & " " & SNam & " " & MNam

                '  If myRow.isEmployee Then myName = myName & " - " & EmpNo & " (Employee)"
                If myRow.isEmployee Then myName = myName

                If myRow.isPayee Then myName = SNam & " (Payee)"
                If myRow.isSupplier Then
                    If coNam <> "" Then
                        myName = coNam & " (Supplier)"
                    Else
                        myName = myName & " (Supplier)"
                    End If
                End If

                ' Add item to combobox
                item = New ListItem(myName, myRow.EmployeeID)
                Me.MyIDComboBox.Items.Add(item)

            Next

            Me.MyIDComboBox.EndUpdate()
            Me.MyIDComboBox.SelectedIndex = 0
            '  Me.MyIDComboBox.Text = "-Select Employee-"

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load Imprests", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End Try

    End Sub

    Private Sub LoadEmployeeListOLD()

        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)

        Dim item As ListItem 'this is a class file
        Dim myRow As MainDataSet.EmployeeRow

        Try

            Me.MyIDComboBox.Items.Clear()
            Me.MyIDComboBox.BeginUpdate()

            Dim selIndex As Integer = 0

            If rptInkind Then
                'Load all other guys including employees
                If rptInKindSelectID = 1 Then
                    Call FillCombo()

                ElseIf rptInKindSelectID = 2 Then
                    myComboTableName = "Employee"

                    For Each myRow In Me.MyDataSet.Employee.Select("isEmployee = True Or isSupplier = True")

                        Dim coNam As String = ""
                        Dim FNam As String = ""
                        Dim SNam As String = ""
                        Dim MNam As String = ""
                        Dim EmpNo As String = ""
                        If myRow.IsCompanyNameNull = False Then coNam = myRow.CompanyName
                        If myRow.IsFirstNameNull = False Then FNam = myRow.FirstName
                        If myRow.IsSurnameNull = False Then SNam = myRow.Surname
                        If myRow.IsMiddleNameNull = False Then MNam = myRow.MiddleName
                        If myRow.IsEmpNoNull = False Then EmpNo = myRow.EmpNo
                        Dim myName As String = SNam & " " & FNam & " " & MNam

                        If myRow.isEmployee Then myName = myName & " - " & EmpNo & " (Employee)"
                        If myRow.isPayee Then myName = SNam & " (Payee)"
                        If myRow.isSupplier Then
                            If coNam <> "" Then
                                myName = coNam & " (Supplier)"
                            Else
                                myName = myName & " (Supplier)"
                            End If
                        End If

                        ' Add item to combobox
                        item = New ListItem(myName, myRow.EmployeeID)
                        Me.MyIDComboBox.Items.Add(item)

                    Next

                    Me.MyIDComboBox.EndUpdate()
                    Me.MyIDComboBox.SelectedIndex = -1

                    Me.MyIDComboBox.Text = "-Select Employee/Suppliers-"

                ElseIf rptInKindSelectID = 3 Then

                    Call FillCombo()
                    Me.MyIDComboBox.Text = "-Select Other Visitors-"
                End If

            Else
                For Each myRow In Me.MyDataSet.Employee.Select("isEmployee = True")

                    Dim coNam As String = ""
                    Dim FNam As String = ""
                    Dim SNam As String = ""
                    Dim MNam As String = ""
                    Dim EmpNo As String = ""
                    If myRow.IsCompanyNameNull = False Then coNam = myRow.CompanyName
                    If myRow.IsFirstNameNull = False Then FNam = myRow.FirstName
                    If myRow.IsSurnameNull = False Then SNam = myRow.Surname
                    If myRow.IsMiddleNameNull = False Then MNam = myRow.MiddleName
                    If myRow.IsEmpNoNull = False Then EmpNo = myRow.EmpNo
                    Dim myName As String = SNam & " " & FNam & " " & MNam

                    If myRow.isEmployee Then myName = myName & " - " & EmpNo & " (Employee)"
                    If myRow.isPayee Then myName = SNam & " (Payee)"
                    If myRow.isSupplier Then
                        If coNam <> "" Then
                            myName = coNam & " (Supplier)"
                        Else
                            myName = myName & " (Supplier)"
                        End If
                    End If

                    ' Add item to combobox
                    item = New ListItem(myName, myRow.EmployeeID)
                    Me.MyIDComboBox.Items.Add(item)

                Next

                Me.MyIDComboBox.EndUpdate()
                Me.MyIDComboBox.SelectedIndex = -1

                Me.MyIDComboBox.Text = "-Select Employee-"
            End If


            ' If rptInkind Then Me.MyIDComboBox.Text = "-Select Member-" Else Me.MyIDComboBox.Text = "-Select Employee-"

        Catch ex As Exception
            If rptInkind Then
                MessageBox.Show(ex.Message, "Load Members", MessageBoxButtons.OK, MessageBoxIcon.Stop)

            Else
                MessageBox.Show(ex.Message, "Load Employee", MessageBoxButtons.OK, MessageBoxIcon.Stop)

            End If
        End Try

    End Sub

    Private Function GetCurrentEmployeeID() As Integer

        If Me.MyIDComboBox.SelectedIndex = -1 Then
            Return -1
        Else
            Return CType(CType(Me.MyIDComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function


    Private Sub OK_Button_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OK_Button.Click

        'If MyValidate() = True Then

        '    'set parameters
        '    'set parameters
        '    If Me.MyIDComboBox.SelectedIndex = 0 Then
        '        MySelectID = 0
        '    Else
        '        MySelectID = GetCurrentEmployeeID()
        '    End If
        '    MyStartDate = Me.StartDateDateTimePicker.Value.Date
        '    MyEndDate = Me.EndDateDateTimePicker.Value.Date

        '    MySelectRslt = 1
        '    Me.Close()

        'End If
        If MyValidate() = True Then

            'set parameters


            If rptInkind = True And Not rptInKindSelectID = 2 Then

                If rptInKindSelectID = 2 Then
                    myComboTableName = "Employee"
                Else
                    myComboTableName = f.SelectedTable(Me.MyIDComboBox)

                End If
                Select Case myComboTableName

                    Case "Customer"
                        rptTableID = 1
                    Case "Other"
                        rptTableID = 9
                    Case "Employee"
                        rptTableID = 2
                End Select

                MySelectID = f.SelectedID(Me.MyIDComboBox)
            Else

                If Me.MyIDComboBox.SelectedIndex = 0 Then
                    MySelectID = 0
                Else
                    MySelectID = GetCurrentEmployeeID()
                End If
            End If


            MyStartDate = Me.StartDateDateTimePicker.Value.Date
            MyEndDate = Me.EndDateDateTimePicker.Value.Date

            MySelectRslt = 1
            Me.Close()

        End If
    End Sub

    Private Sub Cancel_Button_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Cancel_Button.Click
        MySelectRslt = 0
        Me.Close()

    End Sub

    Private Function MyValidate() As Boolean

        If Me.MyIDComboBox.SelectedIndex = -1 Then

            Me.StatusLabel.Text = "Select 'Employee'"
            Me.StatusLabel.ForeColor = Color.Red

        ElseIf Me.StartDateDateTimePicker.Value > Date.Today() Then

            Me.StatusLabel.Text = "'Start Date' or 'End Date' should not be in future"
            Me.StatusLabel.ForeColor = Color.Red

        ElseIf Me.StartDateDateTimePicker.Value.Date > Me.EndDateDateTimePicker.Value.Date Then

            Me.StatusLabel.Text = "'Start Date' should not be greater than 'End Date'"
            Me.StatusLabel.ForeColor = Color.Red

        Else
            MyValidate = True
        End If

    End Function

    
End Class