Public Class PaymentDialog

    Dim MyPaymentID As Integer
    Dim _CommissionID As Integer

    Dim ComCnt As Integer = 0


#Region "Property Settings"

    Public Property PaymentID() As Integer
        Get
            Return MyPaymentID
        End Get

        Set(ByVal value As Integer)
            MyPaymentID = value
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

    Public Property CommissionId() As Integer

        Get
            Return _CommissionID

        End Get
        Set(ByVal value As Integer)

            _CommissionID = value

        End Set
    End Property
#End Region

    Private Sub PaymentDialog_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()

    End Sub

    ''' <summary>
    ''' Form Load Procedure
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub PaymentDialog_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.CommissionsTableAdapter.Fill(Me.MyDataset.Commissions)

        If PaymentID > 0 Then
            Me.PaymentTableAdapter.Fill(Me.MyDataset.Payment)

            With PaymentBindingSource
                .Filter = "PaymentID = " & MyPaymentID
                .ResetBindings(True)
            End With

        Else

            Me.CommissionIDComboBox.SelectedIndex = -1
            CommissionIDComboBox.Text = "-Select-"

        End If


    End Sub


    ''' <summary>
    ''' Save Procedure
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub SaveButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveButton.Click
        ' Declarations
        Dim RowsAffected As Integer
        Dim PaymentRow As MainDataSet.PaymentsRow

        ' Check if its a clone
        If CloneCheckBox.Checked Then
            MyPaymentID = 0
        End If

        ' Check if its a new record
        If MyPaymentID = 0 Then

            PaymentRow = MyDataset.Payments.NewPaymentsRow

            With PaymentRow
                .CommisionsID = Me.CommissionIDComboBox.SelectedValue
                .AmountPaid = Me.AmountPaidTextBox.Text
                .Balance = Me.BalanceTextBox.Text
                .LastUpdated = Date.Now
            End With

            'Ceate a new row
            Me.MyDataset.Payments.AddPaymentsRow(PaymentRow)
            'Update the Table Adapter
            RowsAffected = Me.PaymentTableAdapter.Update(Me.MyDataset.Payment)

        Else ' Edit begins here
            PaymentRow = Me.MyDataset.Payments.FindByPaymentID(MyPaymentID)

            With PaymentRow
                .BeginEdit()

                .CommisionsID = Me.CommissionIDComboBox.SelectedValue
                .AmountPaid = Me.AmountPaidTextBox.Text
                .Balance = Me.BalanceTextBox.Text
                .LastUpdated = Date.Now

                .EndEdit()

            End With

            RowsAffected = Me.PaymentTableAdapter.Update(Me.MyDataset.Payment)

        End If

        If RowsAffected > 0 Then
            MainMDI.StatusLabel.Text = "Record Succesfully saved"
        Else
            MainMDI.StatusLabel.Text = "No record was saved"
        End If

        Call RefreshPaymentList()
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

        Result = MessageBox.Show("Are you sure you want to close this Form", "Confirm Close", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If Result = Windows.Forms.DialogResult.Yes Then
            Me.Close()
        Else

        End If

    End Sub

    Private Sub CommissionIDComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CommissionIDComboBox.SelectedIndexChanged

    End Sub

    Private Sub CommEditButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CommEditButton.Click

    End Sub
End Class