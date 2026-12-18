
Public Class AccountsList

    Dim dActID As Integer
    Dim dTax As Integer
    Dim dSubActID As Integer

    Public isBank As Boolean = False
    Public AcTypeID As Integer = 1

    Private Sub AccountsList_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub AccountsList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        dActID = Me.AccountsDataGridAccountID.DisplayIndex
        dTax = Me.AccountsDataGridTaxID.DisplayIndex
        dSubActID = Me.AccountsDataGridAccountTypeID.DisplayIndex

        Me.AcBSTypeTableAdapter.Fill(Me.MyDataSet.AcBSType)
        Me.AcHeadingTableAdapter.Fill(Me.MyDataSet.AcHeading)
        Me.AccountTypeTableAdapter.Fill(Me.MyDataSet.AccountType)
        Me.AccountsTableAdapter.Fill(Me.MyDataSet.Accounts)
        Me.AccountsBindingSource.Sort = "AccountTypeID ASC, Account ASC"
        Call dAddhandlers()
        If Not LoginGroupID = 99 Then
            Me.DeleteButton.Enabled = False
            MainMDI.StatusLabel.Text = "Contact System Admin to make any changes...."
        End If
        If LoginGroupID = 99 Then Me.CloneButton.Enabled = True Else Me.CloneButton.Enabled = False

    End Sub

    Private Sub AddButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddButton.Click

        Call AddAccount(AcTypeID)
        Call RefreshAccountList()

    End Sub

    Private Sub EditButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditButton.Click

        If Me.AccountsDataGridView.RowCount = 0 Then
            NoRecordMessage()
        Else

            Dim MyID As Integer = Me.AccountsDataGridView.CurrentRow.Cells(dActID).Value
            Dim MyTax As Integer = Me.AccountsDataGridView.CurrentRow.Cells(dTax).Value

            Call EditAccount(MyID, MyTax)
            Call RefreshAccountList()

        End If

    End Sub

    Private Sub CloneButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloneButton.Click

        If Me.AccountsDataGridView.RowCount = 0 Then
            NoRecordMessage()
        Else

            Dim MyID As Integer = Me.AccountsDataGridView.CurrentRow.Cells(dActID).Value
            Dim MyTax As Integer = Me.AccountsDataGridView.CurrentRow.Cells(dTax).Value

            Call CloneAccount(MyID, MyTax)
            Call RefreshAccountList()
            Me.AccountsTableAdapter.Fill(Me.MyDataSet.Accounts)

        End If

    End Sub

    Private Sub DeleteButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DeleteButton.Click

        If Me.AccountsDataGridView.RowCount = 0 Then
            NoRecordMessage()
        Else

            Dim MyID As Integer = Me.AccountsDataGridView.CurrentRow.Cells(0).Value

            Call DeleteAccount(MyID)
            Call RefreshAccountList()
            Me.AccountsTableAdapter.Fill(Me.MyDataSet.Accounts)

        End If

    End Sub

    Private Sub AccountsDataGridView_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles AccountsDataGridView.CellDoubleClick

        If Me.AccountsDataGridView.RowCount = 0 Then
            NoRecordMessage()
        Else

            Dim MyID As Integer = Me.AccountsDataGridView.CurrentRow.Cells(dActID).Value
            Dim MyTax As Integer = Me.AccountsDataGridView.CurrentRow.Cells(dTax).Value

            Call EditAccount(MyID, MyTax)
            Call RefreshAccountList()

        End If

    End Sub

    Private Sub AccountsDataGridView_CellEnter(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles AccountsDataGridView.CellEnter

        Dim MyResved As Boolean = Me.AccountsDataGridView.CurrentRow.Cells(Me.DgridReservedAc.DisplayIndex).Value
        Me.DeleteButton.Enabled = False
        Select Case MyResved

            Case True '1, 2, 3, 4, 5, 6, 45, 46, 48, 49
                Me.DeleteButton.Enabled = False
                MainMDI.StatusLabel.Text = "Reserved Account..."
            Case Else
                If LoginGroupID = 99 Then Me.DeleteButton.Enabled = True
                MainMDI.StatusLabel.Text = "Ready"
        End Select

    End Sub

    Private Sub AccountsDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles AccountsDataGridView.CellContentClick

    End Sub

    Private Sub AccountsDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles AccountsDataGridView.DataError
        MainMDI.StatusLabel.Text = "Data is missing in the list!"
    End Sub



    Private Sub dAddhandlers()
        AddHandler AccountsDataGridView.MouseClick, AddressOf MouseEventsHandler
    End Sub

    ''' <summary>
    ''' Handles MouseEventArgs of DataGridView
    ''' </summary>
    ''' <param name="Control"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub MouseEventsHandler(ByVal Control As Object, ByVal e As System.Windows.Forms.MouseEventArgs)

        Select Case Control.Name
            Case "AccountsDataGridView"
                If e.Button = Windows.Forms.MouseButtons.Right Then
                    Dim hit As DataGridView.HitTestInfo = AccountsDataGridView.HitTest(e.X, e.Y)
                    If hit.Type = DataGridViewHitTestType.Cell Then
                        Dim clickedCell As DataGridViewCell
                        clickedCell = AccountsDataGridView.Rows(hit.RowIndex).Cells(hit.ColumnIndex)
                        'MessageBox.Show(clickedCell.ToString())
                        If Me.AccountsDataGridView.Rows(hit.RowIndex).Selected = True Then
                            'AdvancedDataGridView_SelectionChanged occurs: set the buttons enable/disable states
                            Me.dgvContextMenu.Show(Me.AccountsDataGridView, New Point(e.X, e.Y))
                        Else
                            If My.Computer.Keyboard.ShiftKeyDown Or My.Computer.Keyboard.CtrlKeyDown Then
                                Me.AccountsDataGridView.Rows(hit.RowIndex).Selected = True
                            Else
                                Me.AccountsDataGridView.ClearSelection()
                                Me.AccountsDataGridView.Rows(hit.RowIndex).Selected = True
                                'AdvancedDataGridView_SelectionChanged occurs: set the buttons enable/disable states
                            End If
                            Me.dgvContextMenu.Show(Me.AccountsDataGridView, New Point(e.X, e.Y))
                        End If

                    ElseIf hit.Type = DataGridViewHitTestType.ColumnHeader Then
                        'AdvancedDataGridView_SelectionChanged occurs: set the buttons enable/disable states
                        'Me.colContextMenu.Show(Me.AccountsDataGridView, New Point(e.X, e.Y))
                    End If
                End If
        End Select

    End Sub

    Private Sub TransactionsToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TransactionsToolStripMenuItem.Click

        If Me.AccountsDataGridView.RowCount = 0 Then
            NoRecordMessage()
        Else

            Dim MyID As Integer = Me.AccountsDataGridView.CurrentRow.Cells(dActID).Value
            Dim MyTax As Integer = Me.AccountsDataGridView.CurrentRow.Cells(dTax).Value

            'Open the account posting 
            TransactionList.Close()

            With TransactionList

                .ActPostingBindingSource.Filter = "AccountID =" & MyID

            End With

            Call OpenChildForm(TransactionList)

        End If

    End Sub

    Private Sub EditToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditToolStripMenuItem.Click

        If Me.AccountsDataGridView.RowCount = 0 Then
            NoRecordMessage()
        Else

            Dim MyID As Integer = Me.AccountsDataGridView.CurrentRow.Cells(dActID).Value
            Dim MyTax As Integer = Me.AccountsDataGridView.CurrentRow.Cells(dTax).Value

            Call EditAccount(MyID, MyTax)
            Call RefreshAccountList()

        End If

    End Sub

End Class