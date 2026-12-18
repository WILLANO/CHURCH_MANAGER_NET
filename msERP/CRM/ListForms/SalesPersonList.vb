Public Class SalesPersonList
    Dim dSPID As Integer


    Private Sub SalesPersonList_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()

    End Sub

    Private Sub SalesPersonList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        dSPID = Me.SalesPersonDataGridSalesPersonID.DisplayIndex

        Me.SalesRegionsTableAdapter.Fill(Me.MyDataset.SalesRegions)
        Me.SalesTableAdapter.Fill(Me.MyDataset.Sales)

        Me.TitleTableAdapter.Fill(Me.MyDataset.Title)
        Me.SalesPersonTableAdapter.Fill(Me.MyDataset.SalesPerson)

    End Sub

    Private Sub AddButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddButton.Click

        Call AddSalesPersonList()
        Call RefreshSalesPersonList()

    End Sub

    Private Sub EditButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditButton.Click

        If Me.SalesPersonDataGridView.RowCount = 0 Then

            Call NoRecordMessage()

        Else

            Dim SalesPersonID As Integer = Me.SalesPersonDataGridView.CurrentRow.Cells(0).Value

            Call EditSalesPersonList(SalesPersonID)
            Call RefreshSalesPersonList()

        End If

    End Sub

    Private Sub CloneButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloneButton.Click
        If Me.SalesPersonDataGridView.RowCount = 0 Then

            Call NoRecordMessage()

        Else

            Dim SalesPersonID As Integer = Me.SalesPersonDataGridView.CurrentRow.Cells(0).Value

            Call CloneSalesPersonList(SalesPersonID)
            Call RefreshSalesPersonList()

        End If
    End Sub

    Private Sub DelButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DelButton.Click

        If Me.SalesPersonDataGridView.RowCount = 0 Then

            Call NoRecordMessage()

        Else

            Dim SalesPersonID As Integer = Me.SalesPersonDataGridView.CurrentRow.Cells(0).Value

            Call DeleteSalesPersonList(SalesPersonID)
            Call RefreshSalesPersonList()

        End If
    End Sub

    Private Sub CloseButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloseButton.Click

        Me.Close()


    End Sub


    Private Sub SalesPersonDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles SalesPersonDataGridView.DataError

        MainMDI.StatusLabel.Text = "Data Missing"

    End Sub

    Private Sub ReportButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub


    Private Sub SalesButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SalesButton.Click

        If Me.SalesPersonDataGridView.RowCount = 0 Then

            Call NoRecordMessage()


        Else
            Dim myID As Integer = Me.SalesPersonDataGridView.CurrentRow.Cells(dSPID).Value

            Me.SalesTableAdapter.Fill(Me.MyDataset.Sales)

            Dim Myrow As MainDataset.SalesRow

            Dim MyArray As Array = Me.MyDataset.Sales.Select("SalesPersonID = " & myID)

            Dim count As Integer = 0

            For Each Myrow In MyArray
                count += 1
            Next

            'open the sale
            If count > 0 Then

                SalesList.Close()

                With SalesList

                    .SalesBindingSource.Filter = "SalesPersonID = " & myID
                    .ProspectsRadioButton.Enabled = False
                    .ConfirmedRadioButton.Enabled = False
                    .BothRadioButton.Enabled = False
                End With

                Call OpenChildForm(SalesList)

            Else
                Dim Result As DialogResult

                Result = MessageBox.Show(" This Sales Person does not have a sale,Do you want to add one?", "Confirm Add", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

                If Result = Windows.Forms.DialogResult.Yes Then

                    Call AddMessage()

                    SalesDialog.Close()

                    Dim frm As New SalesDialog

                    With frm

                        .SalesPersonID = myID
                        .SalesID = 0
                        .DataSource = .MyDataset

                    End With

                    frm.ShowDialog()
                Else

                End If

            End If

        End If

    End Sub
End Class