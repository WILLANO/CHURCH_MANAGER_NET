Public Class CommisionsDialog

    Dim MyCommissionsID As Integer
    Dim _SalesID As Integer
    Dim _StatusID As Integer

    Dim SalCnt As Integer = 0
    Dim StatCnt As Integer = 0


#Region "Property Settings"

    ''' <summary>
    ''' ID property
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property CommisionsID() As Integer
        Get
            Return MyCommissionsID

        End Get
        Set(ByVal value As Integer)

            MyCommissionsID = value

        End Set
    End Property

    Public Property SalesID() As Integer
        Get
            Return _SalesID

        End Get
        Set(ByVal value As Integer)

            _SalesID = value

        End Set
    End Property
    Public Property StatusID() As Integer
        Get
            Return _StatusID

        End Get
        Set(ByVal value As Integer)

            _StatusID = value

        End Set
    End Property

    ''' <summary>
    ''' Datasource Property
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property datasource() As MainDataset
        Get
            Return MyDataset

        End Get
        Set(ByVal value As MainDataset)

            MyDataset = value


        End Set
    End Property

#End Region

    Private Sub CommisionsDialog_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()

    End Sub

    ''' <summary>
    ''' Form Load
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub CommisionsDialog_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.SalesPersonTableAdapter.Fill(Me.MyDataset.SalesPerson)
        Me.CommissionsStatusTableAdapter.Fill(Me.MyDataset.CommissionsStatus)
        Me.SalesTableAdapter.Fill(Me.MyDataset.Sales)

        If MyCommissionsID > 0 Then

            Me.CommissionsTableAdapter.Fill(Me.MyDataset.Commissions)

            With CommissionsBindingSource

                .Filter = "CommissionID = " & MyCommissionsID
                .ResetBindings(True)

            End With

        Else
            'Me.SalesIDComboBox.SelectedIndex = -1
            'Me.SalesIDComboBox.Text = "-Select-"

            'Me.StatusIDComboBox.SelectedIndex = -1
            'Me.StatusIDComboBox.Text = "-Select Sale-"
        End If

        Call LoadSalesList()


    End Sub


#Region "Load Lists"

    ''' <summary>
    ''' Get the ID of the currently selected Item
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Private Function GetCurrentSalesID() As Integer

        'If Me.SalesIDComboBox.SelectedIndex = -1 Then
        '    ' no Record exist!
        '    Return -1
        'Else
        '    Return CType(CType(Me.SalesIDComboBox.SelectedItem, ListItem).Value, Integer)
        'End If

    End Function

    ''' <summary>
    ''' Read records from database, format them, and load into combobox
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub LoadSalesList()

        Dim Item As ListItem 'this is a class file
        Dim MyRow As MainDataSet.SalesRow


        SalCnt = 0 'Reset the count to zero: DesCnt; is used to count the No of records loaded

        Try

            ' due to foreign key constraints, must first need to clear up related tables
            Me.SalesTableAdapter.Fill(Me.MyDataset.Sales)

            Me.SalesIDComboBox.Items.Clear()
            Me.SalesIDComboBox.BeginUpdate()

            Dim selIndex As Integer = 0

            For Each MyRow In Me.MyDataset.Sales

                If MyRow.SalesNo.Trim.Length > 0 Then

                    ' Add item to combobox
                    Dim SalePersonID As Integer = MyRow.SalesPersonID
                    Dim SalePerson As String = ""
                    Me.SalesPersonTableAdapter.Fill(Me.MyDataset.SalesPerson)
                    Dim SalesPersonRow As MainDataSet.SalesPersonRow
                    SalesPersonRow = Me.MyDataset.SalesPerson.FindBySalesPersonID(SalePersonID)

                    If Not SalesPersonRow Is Nothing Then
                        SalePerson = " - " & SalesPersonRow.Surname & " " & SalesPersonRow.FirstName
                    End If


                    Item = New ListItem(MyRow.SalesNo.Trim & SalePerson, MyRow.SalesID)

                    SalCnt += 1

                    If MyRow.SalesID = _SalesID Then
                        selIndex = SalCnt
                    End If


                    Me.SalesIDComboBox.Items.Add(Item)

                End If

            Next

            ' Me.SalesIDComboBox.Items.Add("   - - -   ")
            'Me.SalesIDComboBox.Items.Add("Add Sales...")
            Me.SalesIDComboBox.EndUpdate()

            If _SalesID > 0 Then

                Me.SalesIDComboBox.SelectedIndex = selIndex - 1

            Else
                Me.SalesIDComboBox.SelectedIndex = -1
                Me.SalesIDComboBox.Text = "-Select Sales No.-"

            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load Sales", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End Try

    End Sub


#End Region

#Region "Combo Boxes"

#End Region

#Region "Edit Buttons"

    Private Sub SalesEditButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)


        'If Me.SalesIDComboBox.SelectedIndex = -1 Then

        '    Call NoRecordMessage()

        'Else

        '    Dim MyID As Integer = GetCurrentSalesID()
        '    Me.SalesID = MyID

        '    Dim MyRow As MainDataSet.SalesRow
        '    MyRow = MyDataset.Sales.FindBySalesID(MyID)

        '    Call EditRecordMessage()

        '    Dim frm As New SalesDialog

        '    With frm

        '        .DataSource = .MyDataset
        '        .SalesID = MyID
        '        'reset to NOT Clone, in case clone had been run before
        '        .CloneCheckBox.Checked = False
        '        .SalesDetailsDataGridView.Visible = False

        '    End With

        '    frm.ShowDialog()
        '    frm = Nothing

        '    Call LoadSalesList()

        'End If
    End Sub


#End Region


    ''' <summary>
    ''' Saves any Changes made to the form
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub SaveButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveButton.Click

        'declaration
        Dim RowsAffected As Integer
        Dim CommissionsRow As MainDataSet.CommissionsRow

        'Check If clone
        If CloneCheckBox.Checked = True Then
            MyCommissionsID = 0
        End If

        'Check if new
        If MyCommissionsID = 0 Then

            CommissionsRow = MyDataset.Commissions.NewCommissionsRow

            With CommissionsRow
                .SalesID = GetCurrentSalesID()
                .SalesAmount = Me.SalesAmountTextBox.Text
                .CommissionAmount = Me.CommissionAmountTextBox.Text
                .LastUpdated = Date.Now
            End With
            'Add a new row forthe next record
            Me.MyDataset.Commissions.AddCommissionsRow(CommissionsRow)
            'Upadate the table adapter
            RowsAffected = Me.CommissionsTableAdapter.Update(Me.MyDataset.Commissions)

        Else ' Edit begins Here
            CommissionsRow = MyDataset.Commissions.FindByCommissionID(MyCommissionsID)

            With CommissionsRow
                .BeginEdit()

                .SalesID = GetCurrentSalesID()
                .SalesAmount = Me.SalesAmountTextBox.Text
                .CommissionAmount = Me.CommissionAmountTextBox.Text
                .LastUpdated = Date.Now

                .EndEdit()

            End With

            'Update the table adapter
            RowsAffected = Me.CommissionsTableAdapter.Update(Me.MyDataset.Commissions)
        End If

        If RowsAffected > 0 Then
            MainMDI.StatusLabel.Text = "Record succesfully Updated"
        Else
            MainMDI.StatusLabel.Text = "No record was updated"
        End If

        Call RefreshCommissionsList()
        Me.Close()




    End Sub

    Private Sub CancelBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CancelBtn.Click

        Dim Result As DialogResult

        Result = MessageBox.Show("Are you Sure you want to close this form?", "Confirm close", _
               MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If Result = Windows.Forms.DialogResult.Yes Then
            Me.Close()
        Else

        End If
    End Sub

    Private Sub SalesIDComboBox_SelectedIndexChanged_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SalesIDComboBox.SelectedIndexChanged

        If Me.SalesIDComboBox.SelectedIndex = SalCnt Then

            Me.SalesIDComboBox.SelectedIndex = -1
            Me.SalesIDComboBox.Text = "-Select Sale-"

        ElseIf Me.SalesIDComboBox.SelectedIndex = SalCnt + 1 Then

            Call AddMessage()

            Dim Frm As New SalesDialog

            With Frm
                .DataSource = .MyDataset
                .SalesID = 0
                .CloneCheckBox.Checked = False
            End With

            Frm.ShowDialog()
            Frm = Nothing

            Call LoadSalesList()



        End If
    End Sub

End Class