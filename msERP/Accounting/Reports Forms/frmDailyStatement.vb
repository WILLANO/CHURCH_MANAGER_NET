
Public Class frmDailyStatement

    Dim frmCrStatus As Boolean = False

    Private Sub frmDailyStatement_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub GetBalancebf()

    End Sub
    Private Sub frmDailyStatement_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Cursor = Cursors.WaitCursor
        Me.Hide()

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


        'Declare the Report Document to bind the Embedded Report
        Dim cryRpt As New crInKindStatement
        'Set the Report Document Datasource using the assigned Dataset
        cryRpt.SetDataSource(Me.MyDataSet)
        'Set the report parameters to the report Document
        cryRpt.SetParameterValue("EndDate", rptEndDate)
        cryRpt.SetParameterValue("StartDate", rptStartDate)
        ' cryRpt.SetParameterValue("Balbf", BalBf)

        '  cryRpt.SetParameterValue("PymtMethodID", rptPymtMethodID)

        'Set the parameter fields collection into the ReportViewer
        Me.crViewer.ParameterFieldInfo = cryRpt.ParameterFields
        'Set the CrystalReportViewer ReportSource as the report Document

        If cryRpt.HasRecords = True Then
            crViewer.ReportSource = cryRpt
            Me.Show()
        Else
            MessageBox.Show("No records available to View!")
            frmCrStatus = True
        End If

        Cursor = Cursors.Default
    End Sub

    Private Sub frmDailyStatement_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown
        If frmCrStatus = True Then
            Me.Close()
        End If
    End Sub
End Class