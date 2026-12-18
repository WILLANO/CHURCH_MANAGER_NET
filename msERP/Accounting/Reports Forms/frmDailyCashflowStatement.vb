
Public Class frmDailyCashflowStatement

    Dim frmCrStatus As Boolean = False

    Private Sub frmDailyStatement_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub GetBalancebf()

    End Sub
    Private Sub frmDailyStatement_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.StartDateDateTimePicker.Value = DateAdd(DateInterval.Year, -1, Date.Now())
        Me.GrantComboBox.SelectedIndex = 0
        rptDateSelectRlt = 0
        MainMDI.StatusLabel.Text = "Ready"

     
    End Sub

    Private Sub frmDailyStatement_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown
        If frmCrStatus = True Then
            Me.Close()
        End If
    End Sub

    Private Function DateValidate() As Boolean


        If Me.StartDateDateTimePicker.Value.Date > Me.EndDateDateTimePicker.Value.Date Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "'Start Date' should not be greater than 'End Date'"

        Else
            DateValidate = True
        End If


    End Function

    Private Sub LoadReportButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LoadReportButton.Click


        If DateValidate() = True Then
            Me.DrCrTableAdapter.Fill(Me.MyDataSet.DrCr)
            Me.AccountsTableAdapter.Fill(Me.MyDataSet.Accounts)
            Me.CompanyInfoTableAdapter.Fill(Me.MyDataSet.CompanyInfo)
            Me.JournalPLPettyCashTableAdapter.Fill(Me.MyDataSet.JournalPLPettyCash)
            Me.JournalPLTableAdapter.Fill(Me.MyDataSet.JournalPL)
            Me.JournalBSPettyCashTableAdapter.Fill(Me.MyDataSet.JournalBSPettyCash)
            Me.JournalBSTableAdapter.Fill(Me.MyDataSet.JournalBS)
            Me.JournalTableAdapter.Fill(Me.MyDataSet.Journal)
            Me.AcBSTypeTableAdapter.Fill(Me.MyDataSet.AcBSType)
            Me.PymtMethodTableAdapter.Fill(Me.MyDataSet.PymtMethod)
            Me.ActPostingTableAdapter.Fill(Me.MyDataSet.ActPosting)
            Me.AcHeadingTableAdapter.Fill(Me.MyDataSet.AcHeading)
            Me.AccountTypeTableAdapter.Fill(Me.MyDataSet.AccountType)
            Me.TransTypeTableAdapter.Fill(Me.MyDataSet.TransType)
            Me.CurrencyTableAdapter.Fill(Me.MyDataSet.Currency)

            rptStartDate = Me.StartDateDateTimePicker.Value.Date
            rptEndDate = Me.EndDateDateTimePicker.Value.Date
            rptStartDate = Me.StartDateDateTimePicker.Value.Date
            rptEndDate = Me.EndDateDateTimePicker.Value.Date

            'VBReport
            MyStartDate = Me.StartDateDateTimePicker.Value.Date
            MyEndDate = Me.EndDateDateTimePicker.Value.Date

            rptDateSelectRlt = 1


            'Load the Report now
            Cursor = Cursors.WaitCursor

            Dim mySD As Date = Me.StartDateDateTimePicker.Value
            Dim myED As Date = Me.EndDateDateTimePicker.Value
            Dim myDa As String = CDate(mySD).ToString(" dd-MMM-yyyy ")
            Dim myEDa As String = CDate(myED).ToString("dd-MMM-yyyy")

            Dim BalBf As Double = GetMyBalance(rptEndDate)

            'Declare the Report Document to bind the Embedded Report
            Dim cryRpt As New crDailyFlowStatement
            'Set the Report Document Datasource using the assigned Dataset
            cryRpt.SetDataSource(Me.MyDataSet)
            'Set the report parameters to the report Document
            cryRpt.SetParameterValue("EndDate", rptEndDate)
            cryRpt.SetParameterValue("StartDate", rptStartDate)

            cryRpt.SetParameterValue("MyStartDate", myDa)
            cryRpt.SetParameterValue("MyEndDate", myEDa)
            cryRpt.SetParameterValue("Balbf", BalBf)

            '  cryRpt.SetParameterValue("PymtMethodID", rptPymtMethodID)

            'Set the parameter fields collection into the ReportViewer
            Me.crViewer.ParameterFieldInfo = cryRpt.ParameterFields
            'Set the CrystalReportViewer ReportSource as the report Document

            If cryRpt.HasRecords = True Then

                Me.Text = "Daily Cashflow Statement"
                crViewer.Show()
                crViewer.ReportSource = cryRpt
                MainMDI.StatusLabel.Text = "Statement of Daily Cashflow Statement from " & CDate(rptStartDate).ToString(" dd-MMM-yyyy ") & " to " & CDate(rptEndDate).ToString(" dd-MMM -yyyy ")

                Me.Show()

            Else
                MessageBox.Show("No records available to View!")
                frmCrStatus = True
            End If


            Cursor = Cursors.Default

        Else
            'Hide the Report
            Me.Text = "Daily Cashflow Statement"
            crViewer.Hide()

        End If



    End Sub

    Private Sub CloseBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloseBtn.Click
        MainMDI.StatusLabel.Text = "Ready..."
        Me.Close()

    End Sub
End Class