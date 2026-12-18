
Imports System.Windows.Forms
Imports System.Data
Imports System.Data.SqlClient
Imports System.Data.SqlClient.SqlCommand
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Imports System.Diagnostics
Imports Microsoft.VisualBasic.DateAndTime

Public Class frmCustomerInvoice

    Dim frmCrStatus As Boolean = False

    Private Sub frmCustomerInvoice_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed
        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready"
    End Sub

    Private Sub frmCustomerInvoice_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Cursor = Cursors.WaitCursor
        Me.Hide()

        'Fill all Table Adapters Related to the Report
        Me.UsersTableAdapter.Fill(Me.MyDataSet.Users)
        Me.TaxCodeTableAdapter.Fill(Me.MyDataSet.TaxCode)
        Me.JournalBSTableAdapter.Fill(Me.MyDataSet.JournalBS)
        Me.JournalTableAdapter.Fill(Me.MyDataSet.Journal)
        Me.ItemsTableAdapter.Fill(Me.MyDataSet.Items)
        Me.CustomerTableAdapter.Fill(Me.MyDataSet.Customer)
        Me.CompanyInfoTableAdapter.Fill(Me.MyDataSet.CompanyInfo)
        Me.ClassOfTransTableAdapter.Fill(Me.MyDataSet.ClassOfTrans)
        Me.AccountsTableAdapter.Fill(Me.MyDataSet.Accounts)


        'Declare the Report Document to bind the Embedded Report
        Dim cryRpt As New crCustomerInvoicePOS

        'Declare a variable of the type Dataset
        cryRpt.SetDataSource(Me.MyDataSet)
        'Set the report parameters to the report Document
        cryRpt.SetParameterValue("JournalID", rptMyID)
        cryRpt.SetParameterValue("rptTitle", rptTitle)
        cryRpt.SetParameterValue("JournalNo", rptJournNo)
        cryRpt.SetParameterValue("CompanyID", MyCompanyID)

        'Set the parameter fields collection into the ReportViewer
        Me.crViewer.ParameterFieldInfo = cryRpt.ParameterFields

        If cryRpt.HasRecords = True Then
            crViewer.ReportSource = cryRpt
            Me.Show()
        Else
            MessageBox.Show("No records available to View!")
            frmCrStatus = True
        End If

        Cursor = Cursors.Default

    End Sub

    Private Sub frmCustomerInvoice_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown

        If frmCrStatus = True Then
            Me.Close()
        End If

    End Sub

End Class