Public Class CurrencyDialog

    Private _currencyID As Integer

    Public Property DataSource() As MainDataSet
        Get
            Return MyDataSet
        End Get
        Set(ByVal value As MainDataSet)
            MyDataSet = value
        End Set
    End Property

    Public Property CurrencyID() As Integer
        Get
            Return _currencyID
        End Get
        Set(ByVal value As Integer)
            _currencyID = value
        End Set
    End Property

    Private Sub CurrencyDialog_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load


        If _currencyID > 0 Then

            'fill table adapter 
            Me.CurrencyTableAdapter.Fill(Me.MyDataSet.Currency)

            With CurrencyBindingSource
                .DataSource = MyDataSet
                .DataMember = "Currency"
                .Filter = "CurrencyID = " & _currencyID.ToString()
                .ResetBindings(True)
            End With

        End If
        FormatMe(Me.RateTextBox)

    End Sub

    Private Sub SaveButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveButton.Click

        If Me.CurrencyTextBox.Text = "" Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Specify Currency Name"
            Exit Sub
        ElseIf Me.SymbolTextBox.Text = "" Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Specify Currency Symbol"
            Exit Sub
        End If

        Dim rowsAffected As Integer = 0

        Dim currencyRow As MainDataSet.CurrencyRow

        If _currencyID = 0 Then

            currencyRow = MyDataSet.Currency.NewCurrencyRow

            With currencyRow

                .Currency = Me.CurrencyTextBox.Text
                .Symbol = Me.SymbolTextBox.Text
                .Rate = Me.RateTextBox.Text

            End With

            MyDataSet.Currency.AddCurrencyRow(currencyRow)

            Try
                rowsAffected = Me.CurrencyTableAdapter.Update(Me.MyDataSet)

                If rowsAffected > 0 Then
                    Call AddSuccessMessage()
                Else
                    Call ProblemMessage()
                End If

            Catch ex As Exception
                MessageBox.Show("Problem creating Currency: " & ex.Message)
            End Try

        Else

            currencyRow = MyDataSet.Currency.FindByCurrencyID(_currencyID)

            With currencyRow
                .BeginEdit()

                .Currency = Me.CurrencyTextBox.Text
                .Symbol = Me.SymbolTextBox.Text
                .Rate = Me.RateTextBox.Text

                .EndEdit()
            End With


            Try
                rowsAffected = Me.CurrencyTableAdapter.Update(Me.MyDataSet)

                If rowsAffected > 0 Then
                    Call EditSuccessMessage()
                Else
                    Call ProblemMessage()
                End If

            Catch ex As Exception
                MessageBox.Show("Problem Updating Currency: " & ex.Message)
            End Try

        End If

        Me.Close()

    End Sub

    Private Sub CancelBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CancelBtn.Click

        MainMDI.StatusLabel.Text = "Ready"
        Me.Close()

    End Sub

    Private Sub RateTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles RateTextBox.Leave
        FormatMe(Me.RateTextBox)
    End Sub

    Private Sub RateTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RateTextBox.TextChanged
        ValidateMe(Me.RateTextBox)
    End Sub

    Private Sub CurrencyTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CurrencyTextBox.TextChanged
        MainMDI.StatusLabel.Text = "Ready"
    End Sub

    Private Sub SymbolTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SymbolTextBox.TextChanged
        MainMDI.StatusLabel.Text = "Ready"
    End Sub

End Class