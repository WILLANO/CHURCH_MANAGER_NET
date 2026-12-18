Public Class ReconciliationList

    'Copy times 
    Dim nCopy As Integer = 1
    'number of Start Page 
    Dim sPage As Integer = 1
    'number of End Page 
    Dim ePage As Integer = 3
    'printer name 
    Dim PrinterName As String = ""
    Dim PrintSet As Boolean = False
    Dim SaveSet As Boolean = False
    Dim destinationPath As String = Environment.SpecialFolder.Desktop

    Private Sub ReconciliationBindingNavigatorSaveItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        Me.Validate()
        Me.ReconciliationBindingSource.EndEdit()
        Me.ReconciliationTableAdapter.Update(Me.MyDataSet.Reconciliation)

    End Sub

    Private Sub ReconciliationList_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub ReconciliationList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.ReconciliationTypeTableAdapter.Fill(Me.MyDataSet.ReconciliationType)
        Me.ReconciliationDetailTableAdapter.Fill(Me.MyDataSet.ReconciliationDetail)
        Me.CompanyInfoTableAdapter.Fill(Me.MyDataSet.CompanyInfo)
        Me.AccountsTableAdapter.Fill(Me.MyDataSet.Accounts)
        Me.JournalTableAdapter.Fill(Me.MyDataSet.Journal)
        Me.ReconciliationTableAdapter.Fill(Me.MyDataSet.Reconciliation)

    End Sub

    Private Sub ReconciliationDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles ReconciliationDataGridView.CellContentClick

    End Sub

    Private Sub ReconciliationDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles ReconciliationDataGridView.DataError
        MainMDI.StatusLabel.Text = "Data Error!"
    End Sub


    Private Sub PreviewButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PreviewButton.Click

        If Me.ReconciliationDataGridView.RowCount = 0 Then
            NoRecordMessage()
        Else


            MainMDI.StatusLabel.Text = "Please wait ..."
            Me.Cursor = Cursors.WaitCursor

            rptReconID = Me.ReconciliationDataGridView.CurrentRow.Cells(Me.dgridReconciliationID.DisplayIndex).Value

            frmReconciliationStatement.Close()
            Call OpenChildForm(frmReconciliationStatement)

            Me.Cursor = Cursors.Default

        End If

    End Sub

    Private Sub PrintButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PrintButton.Click

        If Me.ReconciliationDataGridView.RowCount = 0 Then
            NoRecordMessage()
        Else


            MainMDI.StatusLabel.Text = "Please wait ..."
            Me.Cursor = Cursors.WaitCursor

            Call PrintSetting()


            If PrintSet = True Then 'print settings is True i.e OK

                MainMDI.StatusLabel.Text = "Printing ..."

                rptReconID = Me.ReconciliationDataGridView.CurrentRow.Cells(Me.dgridReconciliationID.DisplayIndex).Value

                Me.Cursor = Cursors.WaitCursor

                'Instantiate the Report
                Dim cryRpt As New crReconciliationStatement
                'Declare a variable of the type Dataset
                Dim myDataset As DataSet
                'Assign the declared Dataset to Reportform Dataset
                myDataset = Me.MyDataSet
                'Set the Report Document Datasource 
                cryRpt.SetDataSource(myDataset)
                'Assign Parameters
                cryRpt.SetParameterValue("ReconID", rptReconID)

                cryRpt.PrintOptions.PrinterName = PrinterName
                cryRpt.PrintToPrinter(nCopy, False, sPage, ePage)

                MainMDI.StatusLabel.Text = "Print Successful"
                Me.Cursor = Cursors.Default

            End If

        End If

    End Sub

    Private Sub ExportButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ExportButton.Click

        If Me.ReconciliationDataGridView.RowCount = 0 Then
            NoRecordMessage()
        Else

            Call SaveSettings()

            If SaveSet = True Then 'Save settings is True i.e OK

                MainMDI.StatusLabel.Text = "Exporting ..."
                Me.Cursor = Cursors.WaitCursor

                rptReconID = Me.ReconciliationDataGridView.CurrentRow.Cells(Me.dgridReconciliationID.DisplayIndex).Value

                Me.Cursor = Cursors.WaitCursor

                'Instantiate the Report
                Dim cryRpt As New crReconciliationStatement
                'Declare a variable of the type Dataset
                Dim myDataset As DataSet
                'Assign the declared Dataset to Reportform Dataset
                myDataset = Me.MyDataSet
                'Set the Report Document Datasource 
                cryRpt.SetDataSource(myDataset)
                'Assign Parameters
                cryRpt.SetParameterValue("ReconID", rptReconID)

                cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, destinationPath & "\Reconciliation Statement(" & rptReconID & ").pdf")

                MainMDI.StatusLabel.Text = "Export Successful"

                Me.Cursor = Cursors.Default

            End If

        End If

    End Sub


    Private Sub PrintSetting()

        Me.PrintDialog1.Reset()
        Me.PrintDialog1.Dispose()
        Me.PrintDocument1.Dispose()

        'Reset Variables
        nCopy = 1
        sPage = 1
        ePage = 3
        PrinterName = ""
        PrintSet = False

        'Open the PrintDialog 
        Me.PrintDialog1.Document = Me.PrintDocument1
        Dim dr As DialogResult = Me.PrintDialog1.ShowDialog()

        If dr = Windows.Forms.DialogResult.OK Then

            'Get the Copy times 
            nCopy = Me.PrintDocument1.PrinterSettings.Copies
            'Get the number of Start Page 
            sPage = Me.PrintDocument1.PrinterSettings.FromPage
            'Get the number of End Page 
            ePage = Me.PrintDocument1.PrinterSettings.ToPage
            'Get the printer name 
            PrinterName = Me.PrintDocument1.PrinterSettings.PrinterName


            PrintSet = True 'The user sets the printdialog

        Else
            PrintSet = False 'The user cancelled the printdialog
        End If

    End Sub

    Private Sub SaveSettings()

        Dim dialog As New FolderBrowserDialog

        dialog.Description = "Select or create a new destination folder where the files will be exported to:"
        dialog.RootFolder = Environment.SpecialFolder.Desktop

        Dim result As DialogResult = dialog.ShowDialog()

        If result = Windows.Forms.DialogResult.OK Then

            destinationPath = dialog.SelectedPath
            SaveSet = True

        Else
            SaveSet = False
            Dim result2 As DialogResult = MessageBox.Show("You did not select a destination folder for exporting the files," & vbCr & _
            "Your files will not be exported" & vbCr & vbCr & _
            "Would you like to select Export destination?", "No Export Destination", MessageBoxButtons.OKCancel, MessageBoxIcon.Information)
            If result2 = Windows.Forms.DialogResult.OK Then
                dialog.ShowDialog()
            Else
                Exit Sub
            End If
        End If

    End Sub

End Class