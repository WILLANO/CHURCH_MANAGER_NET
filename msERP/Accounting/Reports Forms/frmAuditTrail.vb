
Imports System.Windows.Forms
Imports System.Data
Imports System.Data.SqlClient
Imports System.Data.SqlClient.SqlCommand
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Imports System.Diagnostics
Imports Microsoft.VisualBasic.DateAndTime

Public Class frmAuditTrail

    Dim frmCrStatus As Boolean = False

    Private Sub frmAuditTrail_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub frmAuditTrail_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Cursor = Cursors.WaitCursor
        Me.Hide()

        'Fill all Table Adapters Related to the Report
        Me.DrCrTableAdapter.Fill(Me.MyDataSet.DrCr)
        Me.TransTypeTableAdapter.Fill(Me.MyDataSet.TransType)
        Me.OtherTableAdapter.Fill(Me.MyDataSet.Other)
        Me.OperationTableAdapter.Fill(Me.MyDataSet.Operation)
        Me.JournalTableAdapter.Fill(Me.MyDataSet.Journal)
        Me.CompanyInfoTableAdapter.Fill(Me.MyDataSet.CompanyInfo)
        Me.AuditTrailTableAdapter.Fill(Me.MyDataSet.AuditTrail)

        'Declare the Report Document to bind the Embedded Report
        Dim cryRpt As New crAuditTrail
        'Set the Report Document Datasource using the form's Dataset
        cryRpt.SetDataSource(Me.MyDataSet)
        'Set the report parameters to the report Document
        cryRpt.SetParameterValue("StartDate", rptStartDate)
        cryRpt.SetParameterValue("EndDate", rptEndDate)
        cryRpt.SetParameterValue("CompanyID", MyCompanyID)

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

        Cursor = Cursors.Default

    End Sub

    Private Sub frmAuditTrail_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown

        If frmCrStatus = True Then
            Me.Close()
        End If

    End Sub

End Class