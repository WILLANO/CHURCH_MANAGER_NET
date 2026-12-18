Public Class AnnDetailsList


    Private Sub AnnDetailsList_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub AnnDetailsList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.EmployeeBindingSource.Filter = "isEmployee = True"

        'load the tables
        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)
        Me.AnniversaryTableAdapter.Fill(Me.MyDataSet.Anniversary)
        Me.PayrollMonthTableAdapter.Fill(Me.MyDataSet.PayrollMonth)
        Me.PayrollYearTableAdapter.Fill(Me.MyDataSet.PayrollYear)

        'set the filter parameters
        Dim CurrYear As Integer = PaySlip.YearIDComboBox.SelectedValue + 1
        Dim CurrMonth As Integer = PaySlip.MonthIDComboBox.SelectedValue + 1

        'apply the filter
        Me.AnnDetailsBindingSource.Filter = _
        "YearID = " & CurrYear & _
        "AND MonthID = " & CurrMonth & _
        "AND Applied = False"
        'fill the dgv
        Me.AnnDetailsTableAdapter.Fill(Me.MyDataSet.AnnDetails)

    End Sub


    Private Sub DismissButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DismissButton.Click

        Call DismissAnnDetail()
        Call RefreshAnnDetList()

    End Sub

    Private Sub AddButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddButton.Click

        Call AddAnnDetail()
        Call RefreshAnnDetList()

    End Sub

    Private Sub EditButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditButton.Click

        Call EditAnnDetail(Me.EmployeeIDDataGridViewTextBoxColumn.Selected)
        Call RefreshAnnDetList()

    End Sub

    Private Sub DelButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DelButton.Click

        Call DeleteAnnDetail()
        Call RefreshAnnDetList()

    End Sub

    Private Sub DismissAllButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DismissAllButton.Click

        Call DismissAllAnnDet()
        Call RefreshAnnDetList()

    End Sub

    Private Sub AnnDetailsDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles AnnDetailsDataGridView.CellContentClick

    End Sub

    Private Sub AnnDetailsDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles AnnDetailsDataGridView.DataError
        MainMDI.StatusLabel.Text = "Data is missing in the list!"
    End Sub

    Private Sub SplitContainer1_Panel1_Paint(ByVal sender As System.Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles SplitContainer1.Panel1.Paint

    End Sub
End Class