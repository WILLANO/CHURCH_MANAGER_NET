
Imports System.Windows.Forms
Imports System.Data
Imports System.Data.SqlClient
Imports System.Data.SqlClient.SqlCommand
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Imports System.Diagnostics
Imports Microsoft.VisualBasic.DateAndTime

Public Class frmBankStatement

    Dim frmCrStatus As Boolean = False

    Private Sub frmBankStatement_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub frmBankStatement_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Cursor = Cursors.WaitCursor
        Me.Hide()

        'Fill all Table Adapters Related to the Report
        Me.AccountsTableAdapter.Fill(Me.MyDataSet.Accounts)
        Me.TransTypeTableAdapter.Fill(Me.MyDataSet.TransType)
        Me.DrCrTableAdapter.Fill(Me.MyDataSet.DrCr)
        Me.CompanyInfoTableAdapter.Fill(Me.MyDataSet.CompanyInfo)
        Me.ActPostingTableAdapter.Fill(Me.MyDataSet.ActPosting)
        Me.JournalTableAdapter.Fill(Me.myDataSet.Journal)

        'Declare the Report Document to bind the Embedded Report
        Dim isShowOB As Boolean = True

        Dim BalBfs As Double = 0
        If isShowOB Then
            BalBfs = GetBankBalances(rptBankID, rptStartDate.Date, True)
        Else
            BalBfs = 0
        End If
        Me.Text = "Bank/ Cashbook Statement"
        Dim cryRpt As New crBankStatement2
            'Set the Report Document Datasource using the assigned Dataset
            cryRpt.SetDataSource(Me.MyDataSet)
            'Set the report parameters to the report Document
            cryRpt.SetParameterValue("AccountID", rptBankID)
            cryRpt.SetParameterValue("StartDate", rptStartDate)
        cryRpt.SetParameterValue("EndDate", rptEndDate)
        cryRpt.SetParameterValue("BalBf", BalBfs)

        '   cryRpt.SetParameterValue("CheckApproval", CoApproveTransactions)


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

    Private Sub frmBankStatement_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown

        If frmCrStatus = True Then
            Me.Close()
        End If

    End Sub
End Class