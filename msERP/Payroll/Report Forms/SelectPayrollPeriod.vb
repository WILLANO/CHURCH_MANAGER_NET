Public Class SelectPayrollPeriod

    Dim CurrYear As Integer = DatePart(DateInterval.Year, Date.Today())
    Dim CurrMonth As Integer = DatePart(DateInterval.Month, Date.Today())
    Dim CurrYrID As Integer = 0


    Private Sub SelectPayrollPeriod_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        CurrYear = DatePart(DateInterval.Year, Date.Today())
        CurrMonth = DatePart(DateInterval.Month, Date.Today())

        MySelectRslt = 0

        Me.PayrollMonthTableAdapter.Fill(Me.MyDataSet.PayrollMonth)
        Me.PayrollYearTableAdapter.Fill(Me.MyDataSet.PayrollYear)
        Dim myrow As MainDataSet.PayrollYearRow

        For Each myrow In MyDataSet.PayrollYear
            If myrow.PayrollYear = CurrYear Then
                CurrYrID = myrow.YearID
            End If
        Next

        Call LoadYearList()
        Call LoadMonthList()

    End Sub

    Private Sub LoadYearList()

        Dim count As Integer = 0

        Me.PayrollYearTableAdapter.Fill(Me.MyDataSet.PayrollYear)

        Dim item As ListItem 'this is a class file
        Dim myRow As MainDataSet.PayrollYearRow

        Try

            Me.YearComboBox.Items.Clear()
            Me.YearComboBox.BeginUpdate()

            Dim selIndex As Integer = 0

            Me.YearComboBox.Items.Add("All Year")

            For Each myRow In Me.MyDataSet.PayrollYear

                ' we want to display both the shortname and 
                ' the longname as a single item

                Dim myName As String = ""
                If myRow.IsPayrollYearNull = False Then myName = myRow.PayrollYear

                count += 1

                If myRow.YearID = CurrYrID Then
                    selIndex = count
                End If

                ' Add item to combobox
                item = New ListItem(myName, myRow.YearID)
                Me.YearComboBox.Items.Add(item)

            Next

            Me.YearComboBox.EndUpdate()

            If CurrYrID > 0 Then
                Me.YearComboBox.SelectedIndex = selIndex
            Else
                Me.YearComboBox.SelectedIndex = 0
            End If


        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load Payroll Year", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End Try

    End Sub

    Private Function GetCurrentYearID() As Integer
        If Me.YearComboBox.SelectedIndex = -1 Then
            ' no account exist!
            Return -1
        Else
            Return CType(CType(Me.YearComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function
 
    Private Sub LoadMonthList()

        Dim count As Integer = 0

        Me.PayrollMonthTableAdapter.Fill(Me.MyDataSet.PayrollMonth)

        Dim item As ListItem 'this is a class file
        Dim myRow As MainDataSet.PayrollMonthRow

        Try

            Me.MonthComboBox.Items.Clear()
            Me.MonthComboBox.BeginUpdate()

            Dim selIndex As Integer = 0

            Me.MonthComboBox.Items.Add("All Month")

            For Each myRow In Me.MyDataSet.PayrollMonth

                ' we want to display both the shortname and 
                ' the longname as a single item

                Dim myName As String = ""
                If myRow.IsMonthFullNull = False Then myName = myRow.MonthFull

                count += 1

                If myRow.MonthID = CurrMonth Then
                    selIndex = count
                End If

                ' Add item to combobox
                item = New ListItem(myName, myRow.MonthID)
                Me.MonthComboBox.Items.Add(item)

            Next

            Me.MonthComboBox.EndUpdate()

            If CurrMonth > 0 Then
                Me.MonthComboBox.SelectedIndex = selIndex
            Else
                Me.MonthComboBox.SelectedIndex = 0
            End If


        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load Payroll Month", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End Try

    End Sub

    Private Function GetCurrentMonthID() As Integer
        If Me.MonthComboBox.SelectedIndex = -1 Then
            ' no account exist!
            Return -1
        Else
            Return CType(CType(Me.MonthComboBox.SelectedItem, ListItem).Value, Integer)
        End If
    End Function


    Private Sub OK_Button_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OK_Button.Click

        If Me.YearComboBox.SelectedIndex = -1 Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Select Year"
            Exit Sub
        ElseIf Me.MonthComboBox.SelectedIndex = -1 Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Select Month"
            Exit Sub
        End If

        If Me.YearComboBox.SelectedIndex = 0 Then
            rptYearID = 0
        Else
            rptYearID = GetCurrentYearID()
        End If
        If Me.MonthComboBox.SelectedIndex = 0 Then
            rptMonthID = 0
        Else
            rptMonthID = GetCurrentMonthID()
        End If

        MySelectRslt = 1
        Me.Close()

    End Sub

    Private Sub Cancel_Button_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Cancel_Button.Click

        MySelectRslt = 0
        Me.Close()

    End Sub


    Private Sub YearComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles YearComboBox.SelectedIndexChanged
        MainMDI.StatusLabel.Text = "Ready"
    End Sub

    Private Sub MonthComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MonthComboBox.SelectedIndexChanged
        MainMDI.StatusLabel.Text = "Ready"
    End Sub

End Class