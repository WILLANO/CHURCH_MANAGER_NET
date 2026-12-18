Public Class frmSlipMultiple

    Dim frmCrStatus As Boolean = False

    Private Sub frmSlipReport_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub frmSlipReport_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Cursor = Cursors.WaitCursor
        Me.Hide()

        Me.TitleTableAdapter.Fill(Me.MyDataSet.Title)
        Me.PayslipItemsTableAdapter.Fill(Me.MyDataSet.PayslipItems)
        Me.PayrollYearTableAdapter.Fill(Me.MyDataSet.PayrollYear)
        Me.PayrollMonthTableAdapter.Fill(Me.MyDataSet.PayrollMonth)
        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)
        Me.ConstantTableAdapter.Fill(Me.MyDataSet.Constant)
        Me.CompanyInfoTableAdapter.Fill(Me.MyDataSet.CompanyInfo)

        'Instantiate the Report
        Dim cryRpt As New crPayslipMultiple
        'Set the Report Document Datasource 
        cryRpt.SetDataSource(Me.MyDataSet)
        cryRpt.SetParameterValue("SlipID", rptSlipID)
        Me.crViewer.ParameterFieldInfo = cryRpt.ParameterFields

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

    Private Sub frmSlipMultiple_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown

        If frmCrStatus = True Then
            Me.Close()
        End If

    End Sub

End Class