Imports System.Windows.Forms
Imports System.Data
Imports System.Data.SqlClient
Imports System.Data.SqlClient.SqlCommand
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Imports System.Diagnostics
Imports Microsoft.VisualBasic.DateAndTime

Public Class frmCashSale

    Dim frmCrStatus As Boolean = False

    Private Sub frmCashSale_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub frmCashSale_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load


        Cursor = Cursors.WaitCursor
        Me.Hide()

        Me.AcBSTypeTableAdapter.Fill(Me.MyDataSet.AcBSType)
        Me.AcHeadingTableAdapter.Fill(Me.MyDataSet.AcHeading)
        Me.PymtMethodTableAdapter.Fill(Me.MyDataSet.PymtMethod)
        Me.AccountTypeTableAdapter.Fill(Me.MyDataSet.AccountType)
        Me.AccountsTableAdapter.Fill(Me.MyDataSet.Accounts)

        Me.TransTypeTableAdapter.Fill(Me.MyDataSet.TransType)
        Me.CompanyInfoTableAdapter.Fill(Me.MyDataSet.CompanyInfo)
        Me.CustomerTableAdapter.Fill(Me.MyDataSet.Customer)
        Me.ActPostingTableAdapter.Fill(Me.MyDataSet.ActPosting)

        Me.JournalPLPettyCashTableAdapter.Fill(Me.MyDataSet.JournalPLPettyCash)
        Me.JournalBSPettyCashTableAdapter.Fill(Me.MyDataSet.JournalBSPettyCash)
        Me.JournalTableAdapter.Fill(Me.MyDataSet.Journal)

        Me.DrCrTableAdapter.Fill(Me.MyDataSet.DrCr)
        Me.AccountsTableAdapter.Fill(Me.MyDataSet.Accounts)
        Me.JournalPLTableAdapter.Fill(Me.MyDataSet.JournalPL)
        Me.JournalBSTableAdapter.Fill(Me.MyDataSet.JournalBS)

        If rptInkind Then
            Me.Text = "In-Kind Statement"
            Dim cryRpt As New crInKindStatement
            'Set the Report Document Datasource using the assigned Dataset
            cryRpt.SetDataSource(Me.MyDataSet)
            'Set the report parameters to the report Document
            cryRpt.SetParameterValue("StartDate", rptStartDate)
            cryRpt.SetParameterValue("EndDate", rptEndDate)
            'cryRpt.SetParameterValue("CheckApproval", CoApproveTransactions)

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
        Else
            'Declare the Report Document to bind the Embedded Report
            Dim cryRpt As New crCashSaleStatement
            'Set the Report Document Datasource using the form's Dataset
            cryRpt.SetDataSource(Me.MyDataSet)
            'Set the report parameters to the report Document
            cryRpt.SetParameterValue("CustomerID", MySelectID)
            cryRpt.SetParameterValue("StartDate", MyStartDate)
            cryRpt.SetParameterValue("EndDate", MyEndDate)

            'Set the parameter fields collection into the ReportViewer
            Me.crViewer.ParameterFieldInfo = cryRpt.ParameterFields
            'Set the CrystalReportViewer ReportSource as the report Document

            'Check whether there are Records
            If cryRpt.HasRecords = True Then
                crViewer.ReportSource = cryRpt
                Me.Show()
            Else
                MessageBox.Show("No Records available!")
                frmCrStatus = True
            End If
        End If
        Cursor = Cursors.Default

    End Sub

    Private Sub frmCashSale_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown

        If frmCrStatus = True Then
            Me.Close()
        End If

    End Sub
End Class