
Public Class ReconciliatonWizard

    Private _myAccountID As Integer

#Region "Property Settings"

    Public Property DataSource() As MainDataSet
        Get
            Return MyDataSet
        End Get
        Set(ByVal value As MainDataSet)
            MyDataSet = value
        End Set
    End Property

    Public Property MyAccountID() As Integer
        Get
            Return _myAccountID
        End Get
        Set(ByVal value As Integer)
            _myAccountID = value
        End Set
    End Property

#End Region

    Private Sub ReconciliatonWizard_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub ReconciliatonWizard_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.ReconAccountsBindingSource.Filter = "AccountTypeID = 6"
        Me.AccountsTableAdapter.Fill(Me.MyDataSet.Accounts)
        Me.DialogBankReconciliationWizardAccountComboBox.SelectedIndex = -1
        Me.DialogBankReconciliationWizardAccountComboBox.Text = "-Select account-"
        Call ReconciliationWizardClear()

    End Sub

    Private Sub DialogBankReconciliationWizardContinueButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DialogBankReconciliationWizardContinueButton.Click

        Call FormatTextVals()

        If ReconWizardValidate() = True Then

            Dim ReconActID As Integer = Me.DialogBankReconciliationWizardAccountComboBox.SelectedValue
            'Call ReconciliationWizardClear()

            MainMDI.StatusLabel.Text = "Bank reconiliation ... "
            Call Reconcile()
            Me.Close()

        End If

    End Sub

    Private Sub DialogBankReconciliationWizardCancelButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DialogBankReconciliationWizardCancelButton.Click

        Call ReconciliationWizardClear()
        MainMDI.StatusLabel.Text = "Operation cancelled..."
        Me.Close()

    End Sub

    Private Function ReconWizardValidate() As Boolean

        If Me.DialogBankReconciliationWizardAccountComboBox.SelectedIndex = -1 Then

            System.Console.Beep()
            ReconWizardValidate = False
            MainMDI.StatusLabel.Text = "Select Account...!"
            Me.DialogBankReconciliationWizardAccountComboBox.Focus()

        ElseIf Me.DialogBankReconciliationWizardBegBalTextBox.Text = "" Then

            System.Console.Beep()
            ReconWizardValidate = False
            MainMDI.StatusLabel.Text = "Specify Begining balance...!"
            Me.DialogBankReconciliationWizardBegBalTextBox.Focus()

        ElseIf IsNumeric(Me.DialogBankReconciliationWizardBegBalTextBox.Text) = False Then

            System.Console.Beep()
            ReconWizardValidate = False
            MainMDI.StatusLabel.Text = "Begining balance should be numerical...!"
            Me.DialogBankReconciliationWizardBegBalTextBox.Focus()

        ElseIf Me.DialogBankReconciliationWizardEndBalTextBox.Text = "" Then

            System.Console.Beep()
            ReconWizardValidate = False
            MainMDI.StatusLabel.Text = "Specify Ending balance...!"
            Me.DialogBankReconciliationWizardEndBalTextBox.Focus()

        ElseIf IsNumeric(Me.DialogBankReconciliationWizardEndBalTextBox.Text) = False Then

            System.Console.Beep()
            ReconWizardValidate = False
            MainMDI.StatusLabel.Text = "Ending balance should be numerical...!"
            Me.DialogBankReconciliationWizardEndBalTextBox.Focus()

        ElseIf Me.DialogBankReconciliationWizardBankChargesTextBox.Text = "" Then

            System.Console.Beep()
            ReconWizardValidate = False
            MainMDI.StatusLabel.Text = "Specify Bank Charges...!"
            Me.DialogBankReconciliationWizardBankChargesTextBox.Focus()

        ElseIf IsNumeric(Me.DialogBankReconciliationWizardBankChargesTextBox.Text) = False Then

            System.Console.Beep()
            ReconWizardValidate = False
            MainMDI.StatusLabel.Text = "Bank Charges should be numerical...!"
            Me.DialogBankReconciliationWizardBankChargesTextBox.Focus()

        ElseIf Me.DialogBankReconciliationWizardIntEarnedTextBox.Text = "" Then

            System.Console.Beep()
            ReconWizardValidate = False
            MainMDI.StatusLabel.Text = "Specify Earned Interest...!"
            Me.DialogBankReconciliationWizardIntEarnedTextBox.Focus()

        ElseIf IsNumeric(Me.DialogBankReconciliationWizardIntEarnedTextBox.Text) = False Then

            System.Console.Beep()
            ReconWizardValidate = False
            MainMDI.StatusLabel.Text = "Earned Interest should be numerical...!"
            Me.DialogBankReconciliationWizardIntEarnedTextBox.Focus()

        Else

            ReconWizardValidate = True
            MainMDI.StatusLabel.Text = "Ready"

        End If

    End Function

    Private Sub ReconciliationWizardClear()

        Me.DialogBankReconciliationWizardAccountComboBox.SelectedValue = 0
        Me.DialogBankReconciliationWizardBegBalTextBox.Text = 0
        Me.DialogBankReconciliationWizardEndBalTextBox.Text = 0
        Me.DialogBankReconciliationWizardBankChargesTextBox.Text = 0
        Me.DialogBankReconciliationWizardIntEarnedTextBox.Text = 0
        Call FormatTextVals()

    End Sub

    Private Sub FormatTextVals()

        FormatMe(Me.DialogBankReconciliationWizardBegBalTextBox)
        FormatMe(Me.DialogBankReconciliationWizardEndBalTextBox)
        FormatMe(Me.DialogBankReconciliationWizardBankChargesTextBox)
        FormatMe(Me.DialogBankReconciliationWizardIntEarnedTextBox)

    End Sub


    Private Sub DialogBankReconciliationWizardBegBalTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles DialogBankReconciliationWizardBegBalTextBox.Leave
        FormatMe(DialogBankReconciliationWizardBegBalTextBox)
    End Sub

    Private Sub DialogBankReconciliationWizardBegBalTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DialogBankReconciliationWizardBegBalTextBox.TextChanged
        ValidateMe(DialogBankReconciliationWizardBegBalTextBox)
    End Sub

    Private Sub DialogBankReconciliationWizardEndBalTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles DialogBankReconciliationWizardEndBalTextBox.Leave
        FormatMe(DialogBankReconciliationWizardEndBalTextBox)
    End Sub

    Private Sub DialogBankReconciliationWizardEndBalTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DialogBankReconciliationWizardEndBalTextBox.TextChanged
        ValidateMe(DialogBankReconciliationWizardEndBalTextBox)
    End Sub

    Private Sub DialogBankReconciliationWizardBankChargesTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles DialogBankReconciliationWizardBankChargesTextBox.Leave
        FormatMe(DialogBankReconciliationWizardBankChargesTextBox)
    End Sub

    Private Sub DialogBankReconciliationWizardBankChargesTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DialogBankReconciliationWizardBankChargesTextBox.TextChanged
        ValidateMe(DialogBankReconciliationWizardBankChargesTextBox)
    End Sub

    Private Sub DialogBankReconciliationWizardIntEarnedTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles DialogBankReconciliationWizardIntEarnedTextBox.Leave
        FormatMe(DialogBankReconciliationWizardIntEarnedTextBox)
    End Sub

    Private Sub DialogBankReconciliationWizardIntEarnedTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DialogBankReconciliationWizardIntEarnedTextBox.TextChanged
        ValidateMe(DialogBankReconciliationWizardIntEarnedTextBox)
    End Sub

    Private Sub DialogBankReconciliationWizardAccountComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DialogBankReconciliationWizardAccountComboBox.SelectedIndexChanged

        Dim myID As Integer = Me.DialogBankReconciliationWizardAccountComboBox.SelectedValue
        Dim dated As Date = Me.DialogBankReconciliationWizardStatementDateDateTimePicker.Value
        If myID > 0 Then
            Me.DialogBankReconciliationWizardBegBalTextBox.Text = GetBankBalance(myID, dated.Date(), True)
        Else
            Me.DialogBankReconciliationWizardBegBalTextBox.Text = 0
        End If
        FormatMe(Me.DialogBankReconciliationWizardBegBalTextBox)

    End Sub

    Private Sub DialogBankReconciliationWizardStatementDateDateTimePicker_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DialogBankReconciliationWizardStatementDateDateTimePicker.ValueChanged

        Dim myID As Integer = Me.DialogBankReconciliationWizardAccountComboBox.SelectedValue
        Dim dated As Date = Me.DialogBankReconciliationWizardStatementDateDateTimePicker.Value

        If myID > 0 Then
            Me.DialogBankReconciliationWizardBegBalTextBox.Text = GetBankBalance(myID, dated.Date(), True)
        Else
            Me.DialogBankReconciliationWizardBegBalTextBox.Text = 0
        End If
        FormatMe(Me.DialogBankReconciliationWizardBegBalTextBox)

    End Sub

End Class