Public Class SelectBank

    Private Sub SelectBank_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.StartDateDateTimePicker.Value = DateAdd(DateInterval.Year, -1, Date.Now())
        Me.StatusLabel.Text = "Ready"
        MySelectRslt = 0
        Me.AccountsTableAdapter.Fill(Me.MyDataSet.Accounts)
        Call LoadAccountsList()
        Me.EndDateDateTimePicker.Value = DateAdd(DateInterval.Day, 1, Date.Now())

    End Sub

    Private Sub OK_Button_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OK_Button.Click

        If MyValidate() = True Then

            'set parameters

            rptBankID = GetCurrentAccountID()
            rptStartDate = Me.StartDateDateTimePicker.Value
            rptEndDate = Me.EndDateDateTimePicker.Value

            MySelectRslt = 1
            Me.Close()

        End If

    End Sub

    Private Sub Cancel_Button_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Cancel_Button.Click

        MySelectRslt = 0
        Me.Close()

    End Sub

    Private Function MyValidate() As Boolean

        Dim valid As Boolean = False

        If Me.BankComboBox.SelectedIndex = -1 Then

            If rptInkind Then Me.StatusLabel.Text = "Select 'Bank'" Else Me.StatusLabel.Text = "Select In Kind'"
            Me.StatusLabel.ForeColor = Color.Red

        ElseIf Me.StartDateDateTimePicker.Value > Me.EndDateDateTimePicker.Value Then

            Me.StatusLabel.Text = "'Start Date' should not be greater than 'End Date'"
            Me.StatusLabel.ForeColor = Color.Red
        Else
            valid = True
        End If

        Return valid

    End Function

    ''' <summary>
    ''' Read records from database, format them, and load into combobox
    ''' </summary>
    ''' <remarks></remarks>
    ''' 


    Private Sub LoadAccountsList()

        Dim item As ListItem 'this is a class file
        Dim str As String
        Dim myRow As MainDataSet.AccountsRow

        Try
            ' due to foreign key constraints, must first need to clear up related tables
            Me.AccountsTableAdapter.Fill(Me.MyDataSet.Accounts)

            Me.BankComboBox.Items.Clear()
            Me.BankComboBox.BeginUpdate()

            Dim selIndex As Integer = 0

            If rptInkind = True Then

                For Each myRow In Me.MyDataSet.Accounts.Select("AccountID IN (53, 54)")

                    ' we want to display both the shortname and 
                    ' the longname as a single item

                    If myRow.Account.Trim.Length > 0 Then
                        str = " - " & myRow.AccountNo.Trim

                        ' Add item to combobox
                        item = New ListItem(myRow.Account.Trim & str, myRow.AccountID)

                        Me.BankComboBox.Items.Add(item)

                    End If

                Next

            Else
                For Each myRow In Me.MyDataSet.Accounts

                    ' we want to display both the shortname and 
                    ' the longname as a single item

                    If myRow.Account.Trim.Length > 0 And myRow.AccountTypeID = 6 Then
                        str = " - " & myRow.AccountNo.Trim

                        ' Add item to combobox
                        item = New ListItem(myRow.Account.Trim & str, myRow.AccountID)

                        Me.BankComboBox.Items.Add(item)

                    End If


                Next

            End If

            Me.BankComboBox.EndUpdate()

            Me.BankComboBox.SelectedIndex = -1
            If rptInkind Then Me.BankComboBox.Text = "-Select In Kind-" Else Me.BankComboBox.Text = "-Select Bank Account-"

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load Accounts", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End Try

    End Sub

    ''' <summary>
    ''' Get the ID of the currently selected Payee
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    ''' 

    Private Function GetCurrentAccountID() As Integer
        If Me.BankComboBox.SelectedIndex = -1 Then
            ' no account exist!
            Return -1
        Else
            Return CType(CType(Me.BankComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function

    Private Sub BankComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BankComboBox.SelectedIndexChanged

        Me.StatusLabel.Text = "Ready"
        Me.StatusLabel.ForeColor = Color.Black

    End Sub

    Private Sub StartDateDateTimePicker_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles StartDateDateTimePicker.ValueChanged

        Me.StatusLabel.Text = "Ready"
        Me.StatusLabel.ForeColor = Color.Black

    End Sub

    Private Sub EndDateDateTimePicker_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EndDateDateTimePicker.ValueChanged

        Me.StatusLabel.Text = "Ready"
        Me.StatusLabel.ForeColor = Color.Black

    End Sub

End Class