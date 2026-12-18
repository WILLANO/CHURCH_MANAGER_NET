Public Class SearchName

    Dim f As New FillClass
    Public _myID As Integer = 0
    Public _table As String = String.Empty
    Public _fields As String() = Nothing
    Public _filter1 As String = ""
    Public _filter2 As String = ""
    Public _filter3 As String = ""
    Public _criteria As String = ""

    Private Sub SearchName_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load

        Me.SearchComboBox.Items.AddRange(_fields)
        Me.SearchComboBox.Items.RemoveAt(0) 'remove the ID Column
        If _criteria <> "" Then
            Me.SearchComboBox.Text = _criteria 'sets default search criteria & changes selectedIndex
            Me.SearchTextBox.Focus()
        Else
            Me.SearchComboBox.Text = "- Select Search Criteria -"
        End If
        Call RefreshList()

    End Sub

    Private Sub RefreshList()

        f.FillGridView(_table, Me.myDataGridView, _fields, _filter1, _filter2, _filter3, True)

        'If _table = "Customer" Then
        '    'Dim Fields As String() = {"CustomerID", "RefNo", "FirstName", "Surname", "MiddleName", "Tel", "Town"}
        '    f.FillGridView(_table, Me.myDataGridView, _fields, _filter1, _filter2, _filter3, True)
        'Else
        '    'Dim Fields As String() = {"EmployeeID", "EmpCode", "FirstName", "Surname", "MiddleName", "Tel", "Town"}
        '    f.FillGridView(_table, Me.myDataGridView, _fields, "isSupplier = True")
        'End If
        Me.TotalLabel.Text = Me.myDataGridView.RowCount.ToString

    End Sub

    Private Sub SearchTextBox_TextChanged(sender As System.Object, e As System.EventArgs) Handles SearchTextBox.TextChanged

        Call SearchList()

    End Sub

    ''' <summary>
    ''' Refreshes the Items list based on search or update parameters
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub SearchList()

        Dim r As Integer = 0
        Dim s As Integer = 0

        If Me.SearchTextBox.Text.Trim.Length > 0 Then

            For Each row As DataGridViewRow In Me.myDataGridView.Rows

                Dim val As String = String.Empty
                Dim Col As Integer = Me.SearchComboBox.SelectedIndex

                If Not IsNothing(Me.myDataGridView(Col + 2, r).Value) Then val = Me.myDataGridView(Col + 2, r).Value.ToString.Trim

                'Select Case Me.SearchComboBox.SelectedIndex
                '    'add to to the number of column to take care of SNo & PKCol which are hidden
                '    'case 0'PrimaryKey column
                '    Case 1 'First Name

                '        If Not IsNothing(Me.myDataGridView(Me.dgvFirstName.DisplayIndex, r).Value) Then
                '            val = Me.myDataGridView(Me.dgvFirstName.DisplayIndex, r).Value.ToString.Trim
                '        End If

                '    Case 2 'Middle Name

                '        If Not IsNothing(Me.myDataGridView(Me.dgvOtherNames.DisplayIndex, r).Value) Then
                '            val = Me.myDataGridView(Me.dgvOtherNames.DisplayIndex, r).Value.ToString.Trim
                '        End If

                '    Case 3 'Surname

                '        If Not IsNothing(Me.myDataGridView(Me.dgvSurname.DisplayIndex, r).Value) Then
                '            val = Me.myDataGridView(Me.dgvSurname.DisplayIndex, r).Value.ToString.Trim
                '        End If

                '    Case 4 'Telephone
                '        If Not IsNothing(Me.myDataGridView(Me.dgvTel.DisplayIndex, r).Value) Then
                '            val = Me.myDataGridView(Me.dgvTel.DisplayIndex, r).Value.ToString.Trim
                '        End If

                '    Case 5 'Town
                '        If Not IsNothing(Me.myDataGridView(Me.dgvTown.DisplayIndex, r).Value) Then
                '            val = Me.myDataGridView(Me.dgvTown.DisplayIndex, r).Value.ToString.Trim
                '        End If
                'End Select
                If String.IsNullOrEmpty(val) Then
                    row.Visible = False
                Else

                    If UCase(val).Contains(UCase(Me.SearchTextBox.Text.Trim)) Then
                        row.Visible = True
                        Me.myDataGridView(Me.dgvSNo.DisplayIndex, r).Value = s + 1
                        s += 1
                    Else
                        row.Visible = False
                    End If
                End If
                r += 1
            Next

            Me.TotalLabel.Text = s
            Exit Sub

        End If

        Call RefreshList()

    End Sub

    Private Sub RefreshButton_Click(sender As System.Object, e As System.EventArgs) Handles RefreshButton.Click
        Call RefreshList()
    End Sub

    Private Sub CancelButton_Click(sender As System.Object, e As System.EventArgs) Handles CancelButton.Click
        Me.Close()
    End Sub

    Private Sub OKButton_Click(sender As System.Object, e As System.EventArgs) Handles OKButton.Click

        Call mySelection()

    End Sub

    Private Sub myDataGridView_CellDoubleClick(sender As Object, e As System.Windows.Forms.DataGridViewCellEventArgs) Handles myDataGridView.CellDoubleClick

        Call mySelection()

    End Sub

    Private Sub mySelection()


        If Me.myDataGridView.Rows.Count > 0 Then
            _myID = Me.myDataGridView.CurrentRow.Cells(1).Value
            '_myID = Me.myDataGridView.Rows(0).Cells(Me.dgvCustomerID.DisplayIndex).Value
            Me.Close()
        Else
            MessageBox.Show("Please select a row to return its value", "No Record Selected", MessageBoxButtons.OK)
        End If

    End Sub

    Private Sub SearchComboBox_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) Handles SearchComboBox.SelectedIndexChanged

        Me.SearchTextBox.Enabled = Me.SearchComboBox.SelectedIndex > -1

    End Sub

    Private Sub ClearButton_Click(sender As System.Object, e As System.EventArgs) Handles ClearButton.Click

        Me.SearchTextBox.Text = ""
        Me.SearchComboBox.SelectedIndex = -1
        Me.SearchComboBox.Text = "- Select Search Criteria - "

    End Sub

End Class