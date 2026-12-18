Public Class SalaryPaymentWizard

    Private _slipID As Integer
    Private _employeeID As Integer

    Dim YearStr, MonthStr, ProjectStr, CurrencyStr, BankStr
    Dim currYearID As Integer = 0

#Region "PropertySetting"

    Public Property DataSource() As MainDataSet
        Get
            Return myDataSet
        End Get
        Set(ByVal value As MainDataSet)
            myDataSet = value
        End Set
    End Property

    Public Property SlipID() As Integer
        Get
            Return _slipID
        End Get
        Set(ByVal value As Integer)
            _slipID = value
        End Set
    End Property

    Public Property EmployeeID() As Integer
        Get
            Return _employeeID
        End Get
        Set(ByVal value As Integer)
            _employeeID = value
        End Set
    End Property


#End Region
    Private Sub SalaryPaymentWizard_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.EmployeePayeeGridTableAdapter.Fill(Me.myDataSet.EmployeePayeeGrid)
        Me.EmployeeBankTableAdapter.Fill(Me.myDataSet.EmployeeBank)
        Me.EmployeeTableAdapter.Fill(Me.myDataSet.Employee)
        Me.PaySlipTableAdapter.Fill(Me.myDataSet.PaySlip)

        Me.BankListTableAdapter.Fill(Me.myDataSet.BankList)
        Me.CurrencyTableAdapter.Fill(Me.myDataSet.Currency)
        Me.AccountTableAdapter.Fill(Me.myDataSet.Account)
        Me.ProjectsTableAdapter.Fill(Me.myDataSet.Projects)
        Me.CalendarMonthTableAdapter.Fill(Me.myDataSet.CalendarMonth)
        Me.CalendarYearTableAdapter.Fill(Me.myDataSet.CalendarYear)

        Call LoadComboBoxes()
        Call FillSlips()

        Me.CurrencyLabel.Visible = False
        Me.CurrentBalanceLabel.Visible = False
        Me.CurrencyComboBox.Visible = False
        Me.BalanceTextBox.Visible = False

    End Sub

    Private Sub LoadComboBoxes()

        Dim item As ListItem 'this is a class file
        Dim str As String = ""
        Dim count As Integer = 0
        Dim selIndex As Integer = 0

        'use the property procedure to insert the selected value id: ListItems
        For Each eRow As MainDataSet.CalendarYearRow In Me.myDataSet.CalendarYear

            str = " - " & eRow.CalendarYear
            ' Add item to combobox
            item = New ListItem(eRow.CalendarYear & str, eRow.YearID)
            count += 1
            If eRow.YearID = currYearID Then
                selIndex = count
            End If
            Me.PayrollMonthIDComboBox.Items.Add(item)

        Next

        count = 0
        For Each eRow As MainDataSet.CalendarMonthRow In Me.myDataSet.CalendarMonth
            str = " - " & eRow.FullMonth
            ' Add item to combobox
            item = New ListItem(eRow.FullMonth & str, eRow.MonthID)
            count += 1
            If eRow.MonthID = currYearID Then
                selIndex = count
            End If
            Me.PayrollMonthIDComboBox.Items.Add(item)
        Next

        count = 0
        For Each eRow As MainDataSet.ProjectsRow In Me.myDataSet.Projects
            str = " - " & eRow.Project
            ' Add item to combobox
            item = New ListItem(eRow.Project & str, eRow.ProjectID)
            count += 1
            If eRow.ProjectID = currYearID Then
                selIndex = count
            End If
            Me.ProjectsIDComboBox.Items.Add(item)
        Next

        count = 0
        For Each eRow As MainDataSet.AccountRow In Me.myDataSet.Account
            str = " - " & eRow.Account
            ' Add item to combobox
            item = New ListItem(eRow.Account & str, eRow.AccountID)
            count += 1
            If eRow.AccountID = currYearID Then
                selIndex = count
            End If
            Me.BankComboBox.Items.Add(item)
        Next

        count = 0
        For Each eRow As MainDataSet.CurrencyRow In Me.myDataSet.Currency
            str = " - " & eRow.Currency
            ' Add item to combobox
            item = New ListItem(eRow.Currency & str, eRow.CurrencyID)
            count += 1
            If eRow.CurrencyID = currYearID Then
                selIndex = count
            End If
            Me.CurrencyIDComboBox.Items.Add(item)
        Next

        count = 0
        For Each eRow As MainDataSet.BankListRow In Me.myDataSet.BankList
            str = " - " & eRow.BankName
            ' Add item to combobox
            item = New ListItem(eRow.BankName & str, eRow.BankID)
            count += 1
            If eRow.BankID = currYearID Then
                selIndex = count
            End If
            Me.EmployeeBankIDComboBox.Items.Add(item)
        Next
        'sort by payroll items

        'For Each eRow As mainDataSet. In Me.myDataSet.CalendarYear
        '    Me.PayrollYearIDComboBox.Items.Add(eRow.CalendarYear)
        '    Me.PayrollYearIDComboBox.ValueMember = eRow.YearID
        'Next

    End Sub

    Private Sub FirstButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles FirstButton.Click

    End Sub

    Private Sub PreviousButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PreviousButton.Click

    End Sub

    Private Sub NextButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles NextButton.Click

    End Sub

    Private Sub LastButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LastButton.Click

    End Sub

    Private Sub BankComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BankComboBox.SelectedIndexChanged

        'fill employee dgv
        'Call FillEmployeeGrid()

        'clear filter
        Me.BalanceTextBox.Visible = True
        Me.CurrentBalanceLabel.Visible = True
        Me.CurrencyComboBox.Visible = True
        Me.CurrencyLabel.Visible = True

    End Sub

    Private Sub EmployeeComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CurrencyIDComboBox.SelectedIndexChanged

    End Sub

    Private Sub FillEmployeeGrid()

        Dim FilterString As String = ""

        If Me.PayrollYearIDComboBox.SelectedIndex > -1 Then
            YearStr = Me.myDataSet.PayrollYear.PayrollYearColumn.ColumnName & " = " & Me.PayrollYearIDComboBox.SelectedValue
        End If

        If Me.PayrollMonthIDComboBox.SelectedIndex > -1 Then
            MonthStr = Me.myDataSet.PayrollMonth.MonthFullColumn.ColumnName & " = " & Me.PayrollMonthIDComboBox.SelectedValue
        End If

        If Me.ProjectsIDComboBox.SelectedIndex > -1 Then
            ProjectStr = Me.myDataSet.Projects.ProjectColumn.ColumnName & " = " & Me.ProjectsIDComboBox.SelectedValue
        End If

        If Me.CurrencyIDComboBox.SelectedIndex > -1 Then
            CurrencyStr = Me.myDataSet.Currency.CurrencyColumn.ColumnName & " = " & Me.CurrencyIDComboBox.SelectedValue
        End If

        If Me.EmployeeBankIDComboBox.SelectedIndex > -1 Then
            BankStr = Me.myDataSet.BankList.BankNameColumn.ColumnName & " = " & Me.EmployeeBankIDComboBox.SelectedValue
        End If

        If YearStr <> "" Then FilterString = YearStr
        If MonthStr <> "" Then If FilterString <> "" Then FilterString = FilterString & " AND " & MonthStr
        If ProjectStr <> "" Then If FilterString <> "" Then FilterString = FilterString & " AND " & ProjectStr
        If CurrencyStr <> "" Then If FilterString <> "" Then FilterString = FilterString & " AND " & CurrencyStr
        If BankStr <> "" Then If FilterString <> "" Then FilterString = FilterString & " AND " & BankStr

        Me.EmployeePayeeGridDataGridView.Rows.Clear()
        i = 0
        If FilterString = "" Then

            For Each eRows As MainDataSet.PaySlipRow In Me.myDataSet.PaySlip.Rows
                Call FillGrid(eRows)
            Next

        Else

            For Each eRows As MainDataSet.PaySlipRow In Me.myDataSet.PaySlip.Select(FilterString)
                Call FillGrid(eRows)

            Next

        End If

    End Sub

    Dim i As Integer = 0

    Private Sub FillGrid(ByVal eRow As MainDataSet.PaySlipRow)

        Me.EmployeePayeeGridDataGridView.Rows.Add()

        Me.EmployeePayeeGridDataGridView(Me.dVgEmployeeID.DisplayIndex, i).Value = eRow.EmployeeID

        Dim EmpBankRow As MainDataSet.EmployeeBankRow = Me.myDataSet.EmployeeBank.Select("EmployeeID = " & eRow.EmployeeID).GetValue(0)
        Dim CurrencyID As Integer = EmpBankRow("CurrencyID")

        Me.EmployeePayeeGridDataGridView(Me.dVgBankID.DisplayIndex, i).Value = EmpBankRow("BankID")
        Me.EmployeePayeeGridDataGridView(Me.dVgCurrencyID.DisplayIndex, i).Value = EmpBankRow("CurrencyID")
        Me.EmployeePayeeGridDataGridView(Me.dVgAccountNo.DisplayIndex, i).Value = EmpBankRow("AccountNo")


        ' Dim EmpRow As MainDataSet.EmployeeProjectRow = Me.myDataSet.EmployeeProject.Select("EmployeeID = " & eRow.EmployeeID).GetValue(0)
        ' Me.EmployeePayeeGridDataGridView(Me.dVgProjectID.DisplayIndex, i).Value = EmpRow("ProjectID")

        If BankComboBox.SelectedIndex > -1 Then
            If Me.CurrencyComboBox.SelectedValue = CurrencyID Then
                Me.EmployeePayeeGridDataGridView(Me.dVgRate.DisplayIndex, i).Value = 1
            Else
                Me.EmployeePayeeGridDataGridView(Me.dVgRate.DisplayIndex, i).Value = "?"
            End If
        Else
            Me.EmployeePayeeGridDataGridView(Me.dVgRate.DisplayIndex, i).Value = "?"
        End If

        For Each eR As MainDataSet.EmployeePayeeGridRow In Me.myDataSet.EmployeePayeeGrid.Select("SlipID")
            Me.EmployeePayeeGridDataGridView.Rows.Add()
            Me.EmployeePayeeGridDataGridView(Me.dVgProjectID.DisplayIndex, i).Value = eR.ProjectID

        Next
        'Dim PayRow As Array = 
        Me.EmployeePayeeGridDataGridView(Me.dVgNetIncome.DisplayIndex, i).Value = eRow.NetPay

        'Me.DataGridView1(Me.dgvPayNow.DisplayIndex, i).Value = eRow.EmployeeID
        ' Me.DataGridView1(Me.dgvPayNow.DisplayIndex, i).Value = eRow.EmployeeID
        i += 1

    End Sub

    Private Sub FillSlips()

        Me.EmployeePayeeGridDataGridView.Rows.Clear()

        Dim bR As Integer = 0

        If _slipID > 0 Then

            Me.EmployeePayeeGridDataGridView.AllowUserToAddRows = True

            For Each b As MainDataSet.EmployeePayeeGridRow In Me.myDataSet.EmployeePayeeGrid.Select("SlipID = " & _slipID)

                Me.EmployeePayeeGridDataGridView.Rows.Add()

                Me.EmployeePayeeGridDataGridView(Me.dVgSlipID.DisplayIndex, bR).Value = b.SlipID
                Me.EmployeePayeeGridDataGridView(Me.dVgEmployeeID.DisplayIndex, bR).Value = b.EmployeeID
                Me.EmployeePayeeGridDataGridView(Me.dVgNetIncome.DisplayIndex, bR).Value = b.NetIncome
                Me.EmployeePayeeGridDataGridView(Me.dVgCurrencyID.DisplayIndex, bR).Value = b.CurrencyID
                Me.EmployeePayeeGridDataGridView(Me.dVgProjectID.DisplayIndex, bR).Value = b.ProjectID
                Me.EmployeePayeeGridDataGridView(Me.dVgRate.DisplayIndex, bR).Value = b.Rate
                Me.EmployeePayeeGridDataGridView(Me.dVgBankID.DisplayIndex, bR).Value = b.BankID
                Me.EmployeePayeeGridDataGridView(Me.dVgAccountNo.DisplayIndex, bR).Value = b.AccountNo
                Me.EmployeePayeeGridDataGridView(Me.dVgYear.DisplayIndex, bR).Value = b.YearID
                Me.EmployeePayeeGridDataGridView(Me.dVgMonth.DisplayIndex, bR).Value = b.MonthID

                bR += 1

            Next

            Me.EmployeePayeeGridDataGridView.AllowUserToAddRows = False

        End If




    End Sub
    Private Sub PayrollYearIDComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PayrollYearIDComboBox.SelectedIndexChanged
        Call FillEmployeeGrid()
    End Sub

    Private Sub PayrollMonthIDComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PayrollMonthIDComboBox.SelectedIndexChanged
    End Sub

    Private Sub ProjectsIDComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ProjectsIDComboBox.SelectedIndexChanged

    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click

        'Call LoadComboBoxes()
        Call FillEmployeeGrid()

    End Sub

    Private Sub SplitContainer1_SplitterMoved(ByVal sender As System.Object, ByVal e As System.Windows.Forms.SplitterEventArgs) Handles SplitContainer1.SplitterMoved

    End Sub

    Private Sub EmployeePayeeGridDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs)

    End Sub

    Private Sub EmployeePayeeGridDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs)

    End Sub

    Private Sub EmployeePayeeGridDataGridView_CellContentClick_1(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles EmployeePayeeGridDataGridView.CellContentClick

    End Sub

    Private Sub EmployeePayeeGridDataGridView_DataError1(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles EmployeePayeeGridDataGridView.DataError

    End Sub
End Class