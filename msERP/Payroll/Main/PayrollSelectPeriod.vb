Public Class PayrollSelectPeriod

    Dim CurrYear As Integer = DatePart(DateInterval.Year, Now())
    Dim CurrMonth As Integer = DatePart(DateInterval.Month, Now())

    Private Sub SelectPeriod_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.EmployeeBindingSource.Filter = "isEmployee = True"

        Me.EmployeeTableAdapter.Fill(Me.HRMDataSet.Employee)

        Me.PayrollYearBindingSource.Filter = ("PayrollYear <= " & CurrYear.ToString())
        Me.PayrollMonthTableAdapter.Fill(Me.HRMDataSet.PayrollMonth)
        Me.PayrollYearTableAdapter.Fill(Me.HRMDataSet.PayrollYear)

        Me.YearComboBox.Text = CurrYear.ToString()
        Me.MonthComboBox.SelectedValue = CurrMonth

    End Sub

    Private Sub OK_Button_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OK_Button.Click

        MySelectYrID = Me.YearComboBox.SelectedValue
        MySelectMonthID = Me.MonthComboBox.SelectedValue
        MySelectEmpID = Me.EmployeeComboBox.SelectedValue

        MySelectRslt = 1
        Me.Close()

    End Sub

    Private Sub Cancel_Button_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Cancel_Button.Click

        MySelectRslt = 0
        Me.Close()

    End Sub
End Class