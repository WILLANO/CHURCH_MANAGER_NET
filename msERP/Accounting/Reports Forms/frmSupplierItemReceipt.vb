Imports System.Data.OleDb

Public Class frmSupplierItemReceipt

    Dim frmCrStatus As Boolean = False

    Private Sub frmSupplierItemReceipt_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed
        Call ListForms()
    End Sub

    Private Sub frmSupplierItemReceipt_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load


        Cursor = Cursors.WaitCursor
        Me.Hide()

        Me.CurrencyTableAdapter.Fill(Me.MyDataSet.Currency)
        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)
        Me.TaxCodeTableAdapter.Fill(Me.MyDataSet.TaxCode)
        Me.JournalBSTableAdapter.Fill(Me.MyDataSet.JournalBS)
        Me.JournalTableAdapter.Fill(Me.MyDataSet.Journal)
        Me.ItemsTableAdapter.Fill(Me.MyDataSet.Items)
        Me.ProviderTableAdapter.Fill(Me.MyDataSet.Provider)
        Me.CompanyInfoTableAdapter.Fill(Me.MyDataSet.CompanyInfo)
        Me.ClassOfTransTableAdapter.Fill(Me.MyDataSet.ClassOfTrans)
        Me.AccountsTableAdapter.Fill(Me.MyDataSet.Accounts)
        Me.UsersTableAdapter.Fill(Me.MyDataSet.Users)
        Me.AccountTypeTableAdapter.Fill(Me.MyDataSet.AccountType)
        Me.PymtMethodTableAdapter.Fill(Me.MyDataSet.PymtMethod)
        Me.JournalPLTableAdapter.Fill(Me.MyDataSet.JournalPL)


        'Get the Employee/ThirdParty/Notes and send as parameters
        Dim EmpID As Integer = 23
        Dim Agent As String = ""
        Dim DNo As String = "Purchases"

        If isMakePurchase Then
            Dim cryRpt As New crCashPurchaseReceipt2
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

        Else
            'Declare the Report Document to bind the Embedded Report
            If RcV = True Then

                If EmpID > 0 Then
                    Agent = MyAcName(EmpID)
                Else
                    Agent = "Third Party Receipts"
                End If

                Dim cryRpt As New crSupplierItemReceipts
                'Set the Report Document Datasource using the assigned Dataset
                cryRpt.SetDataSource(Me.MyDataSet)
                'Set the report parameters to the report Document
                cryRpt.SetParameterValue("JournalID", rptMyID)
                cryRpt.SetParameterValue("rptTitle", rptTitle)
                cryRpt.SetParameterValue("JournalNo", rptJournNo)
                cryRpt.SetParameterValue("DeliveredBy", Agent)
                cryRpt.SetParameterValue("DeliveryNo", DNo)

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
                Dim cryRpt As New crSupplierItemReceipt
                'Set the Report Document Datasource using the assigned Dataset
                cryRpt.SetDataSource(Me.MyDataSet)
                'Set the report parameters to the report Document
                cryRpt.SetParameterValue("JournalID", rptMyID)
                cryRpt.SetParameterValue("rptTitle", rptTitle)
                cryRpt.SetParameterValue("JournalNo", rptJournNo)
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

        End If
    End Sub
    Private Function MyAcName(ByVal MyID As Integer) As String

        Dim Name As String = ""
        Dim AcName As String = ""
        Dim AcNo As String = ""
        Dim dr As OleDbDataReader
        Dim rows As New OleDbCommand
        Dim myStr As String = "SELECT ProviderDetails FROM Employee WHERE EmployeeID = " & MyID
        rows.CommandText = myStr
        rows.Connection = con
        dr = rows.ExecuteReader()
        Do While dr.Read()
            If Not dr("ProviderDetails") Is DBNull.Value Then Name = dr("ProviderDetails")
            Exit Do
        Loop
        If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()

        Return Name

    End Function

End Class