Public Class SalesRegionDialog

    Dim MyRegionsID As Integer

#Region "Property Settings"

    Public Property RegionsID() As Integer
        Get
            Return MyRegionsID

        End Get
        Set(ByVal value As Integer)

            MyRegionsID = value

        End Set
    End Property

    Public Property DataSource() As MainDataset

        Get
            Return MyDataset

        End Get

        Set(ByVal value As MainDataset)

            MyDataset = value

        End Set

    End Property

#End Region

    Private Sub SalesRegionDialog_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()

    End Sub


    ''' <summary>
    ''' Form load Procedure
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub SalesRegionDialog_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.TitleTableAdapter.Fill(Me.MyDataset.Title)
        Me.SalesPersonTableAdapter.Fill(Me.MyDataset.SalesPerson)
        Me.SalesPersonBindingSource.Filter = "RegionID = " & MyRegionsID
        If RegionsID > 0 Then

            Me.SalesRegionsTableAdapter.Fill(Me.MyDataset.SalesRegions)
            With SalesRegionsBindingSource
                .Filter = "RegionsID = " & MyRegionsID
                .ResetBindings(True)

            End With

        End If
    End Sub

    ''' <summary>
    ''' Save Procedure
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub SaveButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveButton.Click
        'Declaration
        Dim RowsAffected As Integer
        Dim SalesRegionsRow As MainDataset.SalesRegionsRow

        'Check if Clone
        If CloneCheckBox.Checked = True Then
            RegionsID = 0
        End If

        ' check if new
        If RegionsID = 0 Then

            SalesRegionsRow = MyDataset.SalesRegions.NewSalesRegionsRow

            With SalesRegionsRow
                .RegionName = Me.RegionNameTextBox.Text
                .Responsible = Me.ResponsibleTextBox.Text
                .LastUpdated = Date.Now
            End With

            Me.MyDataset.SalesRegions.AddSalesRegionsRow(SalesRegionsRow)
            RowsAffected = Me.SalesRegionsTableAdapter.Update(Me.MyDataset.SalesRegions)

        Else ' Edit Begins here
            SalesRegionsRow = MyDataset.SalesRegions.FindByRegionsID(MyRegionsID)

            With SalesRegionsRow
                .BeginEdit()
                .RegionName = Me.RegionNameTextBox.Text
                .Responsible = Me.ResponsibleTextBox.Text
                .LastUpdated = Date.Now
                .EndEdit()

            End With

            RowsAffected = Me.SalesRegionsTableAdapter.Update(Me.MyDataset.SalesRegions)

        End If

        If RowsAffected > 0 Then
            MainMDI.StatusLabel.Text = "Record Succesfully saved"
        Else
            MainMDI.StatusLabel.Text = "No record was saved"
        End If

        Call RefreshSalesRegionList()
        Me.Close()
    End Sub

    ''' <summary>
    ''' Closes the form
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub CancelBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CancelBtn.Click

        Dim Result As DialogResult
        Result = MessageBox.Show("Are you sure you want to close this form", "Confirm Close", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If Result = Windows.Forms.DialogResult.Yes Then
            Me.Close()
        Else

        End If

    End Sub

End Class