
Imports System.Windows.Forms
Imports System.Data
Imports System.Data.SqlClient
Imports System.Data.SqlClient.SqlCommand
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Imports System.Diagnostics
Imports Microsoft.VisualBasic.DateAndTime

Public Class frmAccountStatement

    Dim frmCrStatus As Boolean = False

    Private Sub frmBankStatement_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub frmBankStatement_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Cursor = Cursors.WaitCursor
        Me.Hide()

        'Fill all Table Adapters Related to the Report
        Me.CurrencyTableAdapter.Fill(Me.MyDataSet.Currency)
        Me.AccountsTableAdapter.Fill(Me.MyDataSet.Accounts)
        Me.TransTypeTableAdapter.Fill(Me.MyDataSet.TransType)
        Me.DrCrTableAdapter.Fill(Me.MyDataSet.DrCr)
        Me.CompanyInfoTableAdapter.Fill(Me.MyDataSet.CompanyInfo)
        Me.ActPostingTableAdapter.Fill(Me.MyDataSet.ActPosting)
        Me.JournalTableAdapter.Fill(Me.MyDataSet.Journal)

        'Get If its AccountTypeID = 5

        ' Dim AcTypeID As Integer = GetFieldVal("Accounts", "AccountTypeID", "AccountID = " & rptBankID)

        Dim AcTypeID As Integer = 5
        If AcTypeID = 5 Then
            'Declare the Report Document to bind the Embedded Report
            Dim cryRpt As New crAccountsStatement2
            'Set the Report Document Datasource using the assigned Dataset
            cryRpt.SetDataSource(Me.MyDataSet)
            'Set the report parameters to the report Document
            cryRpt.SetParameterValue("AccountID", rptBankID)
            cryRpt.SetParameterValue("StartDate", rptStartDate.Date)
            cryRpt.SetParameterValue("EndDate", rptEndDate.Date)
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
            Dim cryRpt As New crAccountsStatement
            'Set the Report Document Datasource using the assigned Dataset
            cryRpt.SetDataSource(Me.MyDataSet)
            'Set the report parameters to the report Document
            cryRpt.SetParameterValue("AccountID", rptBankID)
            cryRpt.SetParameterValue("StartDate", rptStartDate.Date)
            cryRpt.SetParameterValue("EndDate", rptEndDate.Date)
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

        End If

        Cursor = Cursors.Default

    End Sub

    Private Sub frmBankStatement_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown

        If frmCrStatus = True Then
            Me.Close()
        End If

    End Sub

End Class