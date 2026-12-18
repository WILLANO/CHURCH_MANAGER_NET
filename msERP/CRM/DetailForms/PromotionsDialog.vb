Public Class PromotionsDialog

    Dim MyPromotionID As Integer
    Dim _ProductID As Integer
    Dim _RegionID As Integer

    Dim RegCnt As Integer = 0
    Dim ProCnt As Integer = 0


#Region "Property Settings"

    Public Property PromotionID() As Integer

        Get
            Return MyPromotionID

        End Get
        Set(ByVal value As Integer)

            MyPromotionID = value

        End Set

    End Property

    Public Property ProductID() As Integer

        Get
            Return _ProductID
        End Get
        Set(ByVal value As Integer)

            _ProductID = value

        End Set

    End Property

    Public Property RegionsID() As Integer

        Get
            Return _RegionID

        End Get
        Set(ByVal value As Integer)

            _RegionID = value

        End Set

    End Property

    Public Property Datasource() As MainDataset

        Get
            Return MyDataset

        End Get

        Set(ByVal value As MainDataset)

            MyDataset = value

        End Set

    End Property

#End Region

    Private Sub PromotionsDialog_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()

    End Sub

    ''' <summary>
    ''' Form Load Procedure
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub PromotionsDialog_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.ProductTableAdapter.Fill(Me.MyDataset.Product)
        Me.SalesRegionsTableAdapter.Fill(Me.MyDataset.SalesRegions)

        If PromotionID > 0 Then

            Me.PromotionsTableAdapter.Fill(Me.MyDataset.Promotions)

            With PromotionsBindingSource
                .Filter = "PromotionID = " & MyPromotionID
                .ResetBindings(True)
            End With

            'Else
            '    Me.ProductIDComboBox.SelectedIndex = -1
            '    Me.ProductIDComboBox.Text = "-Select-"

            '    Me.RegionsIDComboBox.SelectedIndex = -1
            '    Me.RegionsIDComboBox.Text = "-Select-"

        End If
        Call LoadRegionList()
        Call LoadProductList()

    End Sub

#Region "Load Lists"

    ''' <summary>
    ''' Get the ID of the currently selected Item
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Private Function GetCurrentRegionID() As Integer

        If Me.RegionsIDComboBox.SelectedIndex = -1 Then
            ' no Record exist!
            Return -1
        Else
            Return CType(CType(Me.RegionsIDComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function

    ''' <summary>
    ''' Read records from database, format them, and load into combobox
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub LoadRegionList()

        Dim Item As ListItem 'this is a class file
        Dim MyRow As MainDataset.SalesRegionsRow


        RegCnt = 0 'Reset the count to zero: DesCnt; is used to count the No of records loaded

        Try

            ' due to foreign key constraints, must first need to clear up related tables
            Me.SalesRegionsTableAdapter.Fill(Me.MyDataset.SalesRegions)

            Me.RegionsIDComboBox.Items.Clear()
            Me.RegionsIDComboBox.BeginUpdate()

            Dim RegIndex As Integer = 0

            For Each MyRow In Me.MyDataset.SalesRegions

                If MyRow.RegionName.Trim.Length > 0 Then

                    ' Add item to combobox
                    Item = New ListItem(MyRow.RegionName.Trim, MyRow.RegionsID)

                    RegCnt += 1

                    If MyRow.RegionsID = _RegionID Then
                        RegIndex = RegCnt
                    End If


                    Me.RegionsIDComboBox.Items.Add(Item)

                End If

            Next

            Me.RegionsIDComboBox.Items.Add("   - - -   ")
            Me.RegionsIDComboBox.Items.Add("Add Region...")
            Me.RegionsIDComboBox.EndUpdate()

            If _RegionID > 0 Then

                Me.RegionsIDComboBox.SelectedIndex = RegIndex - 1

            Else
                Me.RegionsIDComboBox.SelectedIndex = -1
                Me.RegionsIDComboBox.Text = "-Select Region -"

            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load Region", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End Try

    End Sub

    ''' <summary>
    ''' Get the ID of the currently selected Item
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Private Function GetCurrentProductID() As Integer

        If Me.ProductIDComboBox.SelectedIndex = -1 Then
            ' no Record exist!
            Return -1
        Else
            Return CType(CType(Me.ProductIDComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function

    ''' <summary>
    ''' Read records from database, format them, and load into combobox
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub LoadProductList()

        Dim Item As ListItem 'this is a class file
        Dim MyRow As MainDataset.ProductRow


        ProCnt = 0 'Reset the count to zero: DesCnt; is used to count the No of records loaded

        Try

            ' due to foreign key constraints, must first need to clear up related tables
            Me.ProductTableAdapter.Fill(Me.MyDataset.Product)

            Me.ProductIDComboBox.Items.Clear()
            Me.ProductIDComboBox.BeginUpdate()

            Dim ProIndex As Integer = 0

            For Each MyRow In Me.MyDataset.Product

                If MyRow.ProductName.Trim.Length > 0 Then

                    ' Add item to combobox
                    Item = New ListItem(MyRow.ProductName.Trim, MyRow.ProductID)

                    ProCnt += 1

                    If MyRow.ProductID = _ProductID Then
                        ProIndex = ProCnt
                    End If


                    Me.ProductIDComboBox.Items.Add(Item)

                End If

            Next

            Me.ProductIDComboBox.Items.Add("   - - -   ")
            Me.ProductIDComboBox.Items.Add("Add Product...")
            Me.ProductIDComboBox.EndUpdate()

            If _ProductID > 0 Then

                Me.ProductIDComboBox.SelectedIndex = ProIndex - 1

            Else
                Me.ProductIDComboBox.SelectedIndex = -1
                Me.ProductIDComboBox.Text = "-Select Product -"

            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load Product", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End Try

    End Sub


#End Region

#Region "Combo Boxes"

    Private Sub RegionsIDComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RegionsIDComboBox.SelectedIndexChanged

        If Me.RegionsIDComboBox.SelectedIndex = RegCnt Then

            Me.RegionsIDComboBox.SelectedIndex = -1
            Me.RegionsIDComboBox.Text = "-Select Title-"

        ElseIf Me.RegionsIDComboBox.SelectedIndex = RegCnt + 1 Then

            Call AddMessage()

            Dim Frm As New SalesRegionDialog

            With Frm

                .DataSource = .MyDataset
                .RegionsID = 0
                .CloneCheckBox.Checked = False

            End With

            Frm.ShowDialog()
            Frm = Nothing

            Call LoadRegionList()


        End If

    End Sub

    Private Sub ProductIDComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ProductIDComboBox.SelectedIndexChanged

        If Me.ProductIDComboBox.SelectedIndex = ProCnt Then

            Me.ProductIDComboBox.SelectedIndex = -1
            Me.ProductIDComboBox.Text = "-Select Product-"

        ElseIf Me.ProductIDComboBox.SelectedIndex = ProCnt + 1 Then

            Call AddMessage()

            Dim Frm As New ProductDialog

            With Frm

                .DataSource = .MyDataset
                .ProductID = 0
                .CloneCheckBox.Checked = False

            End With

            Frm.ShowDialog()
            Frm = Nothing

            Call LoadProductList()


        End If
    End Sub

#End Region

#Region "Edit Buttons"

    Private Sub RegionEditButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RegionEditButton.Click

        If Me.RegionsIDComboBox.SelectedIndex = -1 Then

            Call NoRecordMessage()

        Else

            Dim MyID As Integer = GetCurrentRegionID()
            Me.RegionsID = MyID

            Dim MyRow As MainDataset.SalesRegionsRow
            MyRow = MyDataset.SalesRegions.FindByRegionsID(MyID)

            Call EditRecordMessage()

            Dim frm As New SalesRegionDialog
            With frm

                .DataSource = .MyDataset
                .RegionsID = MyID
                'reset to NOT Clone, in case clone had been run before
                .CloneCheckBox.Checked = False

            End With

            frm.ShowDialog()
            frm = Nothing

            Call LoadRegionList()


        End If
    End Sub

    Private Sub ProductEditButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ProductEditButton.Click

        If Me.ProductIDComboBox.SelectedIndex = -1 Then

            Call NoRecordMessage()

        Else

            Dim MyID As Integer = GetCurrentProductID()
            Me.ProductID = MyID

            Dim MyRow As MainDataset.ProductRow
            MyRow = MyDataset.Product.FindByProductID(MyID)

            Call EditRecordMessage()

            Dim frm As New ProductDialog
            With frm

                .DataSource = .MyDataset
                .ProductID = MyID
                'reset to NOT Clone, in case clone had been run before
                .CloneCheckBox.Checked = False

            End With

            frm.ShowDialog()
            frm = Nothing

            Call LoadProductList()

        End If

    End Sub

#End Region

    ''' <summary>
    ''' Save Procedure
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub SaveButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveButton.Click
        ' Declaration
        Dim RowsAffected As Integer
        Dim PromotionRow As MainDataset.PromotionsRow

        ' Check If Clone
        If CloneCheckBox.Checked = True Then
            PromotionID = 0
        End If

        ' Chek if new record

        If PromotionID = 0 Then

            PromotionRow = MyDataset.Promotions.NewPromotionsRow

            With PromotionRow
                .Type = Me.TypeTextBox.Text
                .RegionsID = GetCurrentRegionID()
                .ProductID = GetCurrentProductID()
                .StartDate = Me.StartDateDateTimePicker.Text
                .EndDate = Me.EndDateDateTimePicker.Text
                .Comments = Me.CommentsTextBox.Text
                .LastUpdated = Date.Now
            End With

            Me.MyDataset.Promotions.AddPromotionsRow(PromotionRow)

            RowsAffected = Me.PromotionsTableAdapter.Update(Me.MyDataset.Promotions)

        Else ' Edit Begins Here

            PromotionRow = MyDataset.Promotions.FindByPromotionID(MyPromotionID)

            With PromotionRow
                .BeginEdit()

                .Type = Me.TypeTextBox.Text
                .RegionsID = GetCurrentRegionID()
                .ProductID = GetCurrentProductID()
                .StartDate = Me.StartDateDateTimePicker.Text
                .EndDate = Me.EndDateDateTimePicker.Text
                .Comments = Me.CommentsTextBox.Text
                .LastUpdated = Date.Now

                .EndEdit()
            End With

            RowsAffected = Me.PromotionsTableAdapter.Update(Me.MyDataset.Promotions)

        End If

        If RowsAffected > 0 Then
            MainMDI.StatusLabel.Text = "Record Succesfully saved"
        Else
            MainMDI.StatusLabel.Text = "No record was saved"
        End If

        Call RefreshPromotionsList()
        Me.Close()

    End Sub

    ''' <summary>
    ''' Closes the Form
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub CancelBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CancelBtn.Click

        Dim Result As DialogResult

        Result = MessageBox.Show("Are you sure you want to close this form", "Confirm close", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If Result = Windows.Forms.DialogResult.Yes Then
            Me.Close()
        Else
        End If

    End Sub

    Private Sub StartDateDateTimePicker_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles StartDateDateTimePicker.ValueChanged

        Me.DurationTextBox.Text = DateDiff(DateInterval.Month, Me.StartDateDateTimePicker.Value, Me.EndDateDateTimePicker.Value)

    End Sub

    Private Sub EndDateDateTimePicker_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EndDateDateTimePicker.ValueChanged

        Me.DurationTextBox.Text = DateDiff(DateInterval.Month, Me.StartDateDateTimePicker.Value, Me.EndDateDateTimePicker.Value)

    End Sub
End Class