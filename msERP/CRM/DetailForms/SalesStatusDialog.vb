Public Class SalesStatusDialog

    Dim MySalesStatusID As Integer

#Region "Property Settings"

    Public Property SalesStatusID() As Integer
        Get
            Return MySalesStatusID

        End Get
        Set(ByVal value As Integer)

            MySalesStatusID = value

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

    Private Sub SalesStatusDialog_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()

    End Sub


    ''' <summary>
    ''' Form Load procedure
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub SalesStatusDialog_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        If SalesStatusID > 0 Then

            Me.SalesStatusTableAdapter.Fill(Me.MyDataset.SalesStatus)

            With SalesStatusBindingSource
                .Filter = "SalesStatusID = " & MySalesStatusID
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
        Dim SalesStatusRow As MainDataset.SalesStatusRow

        'Check if Clone
        If CloneCheckBox.Checked = True Then
            SalesStatusID = 0
        End If

        ' check if new
        If SalesStatusID = 0 Then

            SalesStatusRow = MyDataset.SalesStatus.NewSalesStatusRow

            With SalesStatusRow
                .Status = Me.StatusTextBox.Text
                .LastUpdated = Date.Now
            End With

            Me.MyDataset.SalesStatus.AddSalesStatusRow(SalesStatusRow)
            RowsAffected = Me.SalesStatusTableAdapter.Update(Me.MyDataset.SalesStatus)

        Else ' Edit Begins here
            SalesStatusRow = MyDataset.SalesStatus.FindBySalesStatusID(MySalesStatusID)

            With SalesStatusRow
                .BeginEdit()

                .Status = Me.StatusTextBox.Text
                .LastUpdated = Date.Now

                .EndEdit()

            End With

            RowsAffected = Me.SalesStatusTableAdapter.Update(Me.MyDataset.SalesStatus)

        End If

        If RowsAffected > 0 Then
            MainMDI.StatusLabel.Text = "Record Succesfully saved"
        Else
            MainMDI.StatusLabel.Text = "No record was saved"
        End If

        Call RefreshSalesStatusList()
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