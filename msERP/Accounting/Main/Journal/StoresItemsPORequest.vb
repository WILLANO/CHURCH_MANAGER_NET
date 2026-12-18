Imports System.Windows.Forms
Imports System.Data.OleDb
Imports System.Text.RegularExpressions
Imports System.Windows.Forms.TextBox
Imports System.Windows.Forms.ComboBox
Imports System.Data

Public Class StoresItemsPORequest

    Private Sub StoresItemsPORequest_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()

    End Sub

    Private Sub StoresItemsPORequest_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

    End Sub

    Private Sub StoresItemsPORequest_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.ItemsBindingSource.Filter = "ItemTypeID IN (1, 2)"
        Me.ItemsTableAdapter.Fill(Me.MainDataSet.Items)

    End Sub

    Private Sub StoresItemsPORequest_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown

    End Sub

    Private Sub ItemsDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles ItemsDataGridView.CellContentClick

    End Sub

    Private Sub ItemsDataGridView_CellEnter(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles ItemsDataGridView.CellEnter

    End Sub

    Private Sub ItemsDataGridView_CurrentCellDirtyStateChanged(ByVal sender As Object, ByVal e As EventArgs) Handles ItemsDataGridView.CurrentCellDirtyStateChanged

        If ItemsDataGridView.IsCurrentCellDirty Then
            ItemsDataGridView.CommitEdit(DataGridViewDataErrorContexts.Commit)
        End If
        MainMDI.StatusLabel.Text = "Ready"
        MainMDI.StatusLabel.ForeColor = Color.Black

    End Sub

    Private Sub ItemsDataGridView_CellLeave(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles ItemsDataGridView.CellLeave

        If Me.ItemsDataGridView.IsCurrentCellInEditMode = True Then
            Dim ItmIDIndex As Integer = Me.dgridItemID.DisplayIndex

            If Me.ItemsDataGridView.CurrentCell.ColumnIndex = ItmIDIndex Then
                Call LoadItems()
            End If

        End If

    End Sub

    Private Sub ItemsDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles ItemsDataGridView.DataError

    End Sub

    Private Sub LoadItems()

        Try

            Dim itemID As Integer = Me.ItemsDataGridView.CurrentRow.Cells(Me.dgridItemID.DisplayIndex).Value
            Dim Cost As Double = 0.0
            Dim Desc As String = ""
            Dim Count As Integer = 0
            Dim dr As OleDbDataReader
            If con.State = ConnectionState.Closed Then con.Open() 'Open connection
            Dim selItems As New OleDbCommand("SELECT * FROM Items WHERE ItemID = " & itemID, con)
            dr = selItems.ExecuteReader()

            Do While dr.Read()
                'Get also the SP of the service Item
                If dr("Cost") IsNot DBNull.Value Then Cost = dr("Cost")
                If dr("PurchaseDesc") IsNot DBNull.Value Then Desc = dr("PurchaseDesc")
                Count += 1
                Exit Do
            Loop

            Me.ItemsDataGridView.CurrentRow.Cells(Me.dgridPurchaseCost.DisplayIndex).Value = Cost
            Me.ItemsDataGridView.CurrentRow.Cells(Me.dgridPurchaseDesc.DisplayIndex).Value = Desc

            If Count = 0 Then
                System.Console.Beep()
                MainMDI.StatusLabel.Text = "Item Not found!"
                MainMDI.StatusLabel.ForeColor = Color.Red
            End If

            'close the dr
            dr.Close()
            If con.State = ConnectionState.Open Then con.Close()

        Catch ex As Exception
            MessageBox.Show("Problem " & ex.ToString(), "Problem")
        End Try

    End Sub

    Private Sub OKButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OKButton.Click

        Try

            If ValidateGrid() Then

                Dim RwCount As Integer = ItemsDataGridView.RowCount - 1
                Dim i As Integer = 0

                If con.State = ConnectionState.Closed Then con.Open()

                Do While i < RwCount

                    Dim ItemID As Integer = Me.ItemsDataGridView(Me.dgridItemID.DisplayIndex, i).Value
                    Dim Quantity As Double = Me.ItemsDataGridView(Me.dgridQuantity.DisplayIndex, i).Value
                    Dim Desc As String = Me.ItemsDataGridView(Me.dgridPurchaseDesc.DisplayIndex, i).Value


                    Dim Rows As New OleDbCommand

                    Dim Str As String = "INSERT INTO POItemsRequest (ItemID, Quantity, Description, UserID, DateRequested, POCreated, Cancelled, [Memo]) VALUES (" & ItemID & ", " & Quantity & ", """ & Desc & """, " & LoginStaffID & ", '" & Date.Today() & "', " & False & ", " & False & ", """ & """)"
                    Rows.CommandText = Str
                    Rows.Connection = con
                    Rows.ExecuteNonQuery()


                    i += 1
                Loop

                If con.State = ConnectionState.Open Then con.Close()


                MainMDI.StatusLabel.Text = "PO Request successfully created"
                Me.Close()

            End If

        Catch ex As Exception
            MessageBox.Show("Error! " & ex.Message)
        End Try

    End Sub

    Private Sub CloseButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloseButton.Click
        Close()
    End Sub

    Private Function ValidateGrid()

        Dim Valid As Boolean = True
        Dim RwCount As Integer = ItemsDataGridView.RowCount - 1
        Dim i As Integer = 0

        If RwCount = 0 Then
            Valid = False
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "No Items listed"
            Return Valid
            Exit Function
        End If

        Do While i < RwCount
            If Me.ItemsDataGridView(Me.dgridItemID.DisplayIndex, i).Value Is Nothing Then
                Valid = False
                System.Console.Beep()
                MainMDI.StatusLabel.Text = "No item selected: Row (" & i + 1 & ")"
                Return Valid
                Exit Function
            ElseIf Me.ItemsDataGridView(Me.dgridItemID.DisplayIndex, i).Value = 0 Then
                Valid = False
                System.Console.Beep()
                MainMDI.StatusLabel.Text = "No item selected: Row (" & i + 1 & ")"
                Return Valid
                Exit Function
            End If
            i += 1
        Loop

        Return Valid

    End Function

End Class