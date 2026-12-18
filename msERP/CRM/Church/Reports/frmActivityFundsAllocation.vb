Public Class frmActivityFundsAllocation

    Dim frmCrStatus As Boolean = False

    Private Sub frmActivityFundsAllocation_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub frmActivityFundsAllocation_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Cursor = Cursors.WaitCursor
        Me.Hide()

        'Fill all Table Adapters Related to the Report
        Me.UsersTableAdapter.Fill(Me.MyDataSet.Users)
        Me.CompanyInfoTableAdapter.Fill(Me.MyDataSet.CompanyInfo)
        Me.ActivityTableAdapter.Fill(Me.MyDataSet.Activity)

        'Declare the Report Document to bind the Embedded Report
        Dim cryRpt As New crActivityFundsAllocation
        'Set the Report Document Datasource using the form's Dataset
        cryRpt.SetDataSource(Me.MyDataSet)
        'Set the report parameters to the report Document
        cryRpt.SetParameterValue("ActivityID", MySelectID)
        cryRpt.SetParameterValue("MinistryName", rptTitle)

        'Set the parameter fields collection into the ReportViewer
        Me.crViewer.ParameterFieldInfo = cryRpt.ParameterFields

        'Check whether there are Records
        If cryRpt.HasRecords = True Then
            Me.crViewer.ReportSource = cryRpt
            Me.Show()
        Else
            MessageBox.Show("No Records available!")
            frmCrStatus = True
        End If

        Cursor = Cursors.Default

    End Sub

    Private Sub frmActivityFundsAllocation_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown

        If frmCrStatus = True Then
            Me.Close()
        End If

    End Sub

End Class