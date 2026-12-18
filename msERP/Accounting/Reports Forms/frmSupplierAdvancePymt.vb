
Imports System.Windows.Forms
Imports System.Data
Imports System.Data.SqlClient
Imports System.Data.SqlClient.SqlCommand
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Imports System.Diagnostics
Imports Microsoft.VisualBasic.DateAndTime

Public Class frmSupplierAdvancePymt

    Dim frmCrStatus As Boolean = False

    Private Sub frmSupplierAdvancePymt_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub frmSupplierAdvancePymt_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Cursor = Cursors.WaitCursor
        Me.Hide()

        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)
        Me.UsersTableAdapter.Fill(Me.MyDataSet.Users)
        Me.ProviderTableAdapter.Fill(Me.MyDataSet.Provider)
        Me.JournalTableAdapter.Fill(Me.MyDataSet.Journal)
        Me.CompanyInfoTableAdapter.Fill(Me.MyDataSet.CompanyInfo)
        Me.AccountsTableAdapter.Fill(Me.MyDataSet.Accounts)

        'Declare the Report Document to bind the Embedded Report
        Dim cryRpt As New crSupplierAdvancePymt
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

    End Sub

    Private Sub frmSupplierAdvancePymt_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown

        If frmCrStatus = True Then
            Me.Close()
        End If

    End Sub

End Class