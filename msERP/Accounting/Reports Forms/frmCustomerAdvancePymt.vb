Public Class frmCustomerAdvancePymt

    Dim frmCrStatus As Boolean = False

    Private Sub frmCustomerAdvancePymt_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub frmCustomerAdvancePymt_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Cursor = Cursors.WaitCursor
        Me.Hide()

        Me.UsersTableAdapter.Fill(Me.MyDataSet.Users)
        Me.CompanyInfoTableAdapter.Fill(Me.MyDataSet.CompanyInfo)
        Me.CustomerTableAdapter.Fill(Me.MyDataSet.Customer)
        Me.JournalTableAdapter.Fill(Me.MyDataSet.Journal)
        Me.AccountsTableAdapter.Fill(Me.MyDataSet.Accounts)

        'Declare the Report Document to bind the Embedded Report
        Dim cryRpt As New crCustomerAdvancePymt
        'Set the Report Document Datasource using the assigned Dataset
        cryRpt.SetDataSource(Me.MyDataSet)
        'Set the report parameters to the report Document
        cryRpt.SetParameterValue("JournalID", rptMyID)
        'Set the parameter fields collection into the ReportViewer
        Me.crViewer.ParameterFieldInfo = cryRpt.ParameterFields
        'Set the CrystalReportViewer ReportSource as the report Document

        'Check whether there are Records
        If cryRpt.HasRecords = True Then
            crViewer.ReportSource = cryRpt
            Me.Show()
        Else
            MessageBox.Show("No records available to View!")
            frmCrStatus = True
        End If

        Cursor = Cursors.Default

    End Sub

    Private Sub frmCustomerAdvancePymt_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown

        If frmCrStatus = True Then
            Me.Close()
        End If

    End Sub

End Class