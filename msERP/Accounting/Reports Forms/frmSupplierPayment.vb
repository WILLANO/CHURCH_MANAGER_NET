
Imports System.Windows.Forms
Imports System.Data.OleDb
Imports System.Data

Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared

Public Class frmSupplierPayment

    Private _mySendJID As Integer

    Public Property MySendJID() As Integer
        Get
            Return _mySendJID
        End Get
        Set(ByVal value As Integer)
            _mySendJID = value
        End Set
    End Property

    Private Sub frmSupplierPayment_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub frmSupplierPayment_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)

        Me.JournalTableAdapter.Fill(Me.MyDataSet.Journal)
        Me.ProviderTableAdapter.Fill(Me.MyDataSet.Provider)
        Me.PaymentDetailsTableAdapter.Fill(Me.MyDataSet.PaymentDetails)
        Me.CompanyInfoTableAdapter.Fill(Me.MyDataSet.CompanyInfo)
        Me.AccountsTableAdapter.Fill(Me.MyDataSet.Accounts)


        'Declare the Report Document to bind the Embedded Report
        Dim cryRpt As New crSupplierPayment
        'Declare a variable of the type Dataset
        Dim myDataset As DataSet
        'Assign the declared Dataset to Reportform Dataset
        myDataset = Me.MyDataSet
        'Set the Report Document Datasource using the assigned Dataset
        cryRpt.SetDataSource(myDataset)
        'Set the report parameters to the report Document
        cryRpt.SetParameterValue("JournalID", rptMyID)
        cryRpt.SetParameterValue("CompanyID", MyCompanyID)

        'Set the parameter fields collection into the ReportViewer
        Me.crViewer.ParameterFieldInfo = cryRpt.ParameterFields
        'Set the CrystalReportViewer ReportSource as the report Document
        crViewer.ReportSource = cryRpt

    End Sub

    Private Sub frmSupplierPayment_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown

    End Sub
End Class