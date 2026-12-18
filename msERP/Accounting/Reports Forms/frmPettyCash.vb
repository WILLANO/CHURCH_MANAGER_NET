Public Class frmPettyCash

    Dim frmCrStatus As Boolean = False

    Private Sub frmPettyCash_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready"
    End Sub

    Private Sub frmPettyCash_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown

        If frmCrStatus = True Then
            Me.Close()
        End If

    End Sub

    Private Sub frmPettyCash_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Cursor = Cursors.WaitCursor
        Me.Hide()


        Me.CustomerTableAdapter.Fill(Me.MyDataSet.Customer)
        Me.OtherTableAdapter.Fill(Me.MyDataSet.Other)
        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)
        Me.JournalTableAdapter.Fill(Me.MyDataSet.Journal)
        Me.ActPostingTableAdapter.Fill(Me.MyDataSet.ActPosting)
        Me.AccountsTableAdapter.Fill(Me.MyDataSet.Accounts)
        Me.CompanyInfoTableAdapter.Fill(Me.MyDataSet.CompanyInfo)
        Me.DrCrTableAdapter.Fill(Me.MyDataSet.DrCr)
        Me.CurrencyTableAdapter.Fill(Me.MyDataSet.Currency)
        Me.TransTypeTableAdapter.Fill(Me.MyDataSet.TransType)

        'Declare the Report Document to bind the Embedded Report
        Dim mySD As Date = SelectEmployee.StartDateDateTimePicker.Value
        Dim myED As Date = SelectEmployee.EndDateDateTimePicker.Value
        Dim myDa As String = CDate(mySD).ToString(" dd-MMM-yyyy ")
        Dim myEDa As String = CDate(myED).ToString("dd-MMM-yyyy")

        If rptInkind Then Me.Text = "Members's In Kind Contribution Report" Else Me.Text = "Members' Petty Cash Statement"

        If rptInkind Then

            If rptInKindSelectID = 1 Then
                Dim cryRpt As New crInKindMemebrStatement
                'Set the Report Document Datasource using the assigned Dataset
                cryRpt.SetDataSource(Me.MyDataSet)
                'Set the report parameters to the report Document
                cryRpt.SetParameterValue("EmployeeID", MySelectID)
                cryRpt.SetParameterValue("StartDate", MyStartDate)
                cryRpt.SetParameterValue("EndDate", MyEndDate)
                cryRpt.SetParameterValue("myTableID", 1)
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
            ElseIf rptInKindSelectID = 2 Then
                Dim cryRpt As New crInKindSuppliersStatement
                'Set the Report Document Datasource using the assigned Dataset
                cryRpt.SetDataSource(Me.MyDataSet)
                'Set the report parameters to the report Document
                cryRpt.SetParameterValue("EmployeeID", MySelectID)
                cryRpt.SetParameterValue("StartDate", MyStartDate)
                cryRpt.SetParameterValue("EndDate", MyEndDate)
                cryRpt.SetParameterValue("myTableID", 2)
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

            ElseIf rptInKindSelectID = 3 Then
                Dim cryRpt As New crInKindOthersStatement
                'Set the Report Document Datasource using the assigned Dataset
                cryRpt.SetDataSource(Me.MyDataSet)
                'Set the report parameters to the report Document
                cryRpt.SetParameterValue("EmployeeID", MySelectID)
                cryRpt.SetParameterValue("StartDate", MyStartDate)
                cryRpt.SetParameterValue("EndDate", MyEndDate)
                cryRpt.SetParameterValue("myTableID", 9)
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

          
        Else
            Dim cryRpt As New crPettyTested
            'Set the Report Document Datasource using the assigned Dataset
            cryRpt.SetDataSource(Me.MyDataSet)
            'Set the report parameters to the report Document
            cryRpt.SetParameterValue("EmployeeID", MySelectID)
            cryRpt.SetParameterValue("StartDate", MyStartDate)
            cryRpt.SetParameterValue("EndDate", MyEndDate)
            cryRpt.SetParameterValue("MyStartDate", myDa)
            cryRpt.SetParameterValue("MyEndDate", myEDa)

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

End Class