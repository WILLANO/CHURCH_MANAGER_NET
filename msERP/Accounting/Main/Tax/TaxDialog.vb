
Public Class TaxDialog

    Private _taxID As Integer

#Region "Property Settings"

    Public Property DataSource() As MainDataSet
        Get
            Return MyDataSet
        End Get
        Set(ByVal value As MainDataSet)
            MyDataSet = value
        End Set
    End Property

    Public Property TaxID() As Integer
        Get
            Return _taxID
        End Get
        Set(ByVal value As Integer)
            _taxID = value
        End Set
    End Property

#End Region

    Private Sub TaxDialog_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()

    End Sub

    Private Sub TaxDialog_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        If _taxID > 0 Then

            'fill table adapter 
            Me.TaxCodeTableAdapter.Fill(Me.MyDataSet.TaxCode)

            With TaxCodeBindingSource
                .DataSource = MyDataSet
                .DataMember = "TaxCode"
                .Filter = "TaxID = " & _taxID.ToString()
                .ResetBindings(True)
            End With

        End If

        FormatMe(RateTextBox)

    End Sub

    Private Sub RateTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles RateTextBox.Leave
        FormatMe(RateTextBox)
    End Sub

    Private Sub RateTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RateTextBox.TextChanged
        ValidateMe(RateTextBox)
    End Sub


    Private Sub SaveButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveButton.Click

        If TaxValidate() = True Then

            Dim rowsAffected As Integer = 0

            Dim TaxRow As MainDataSet.TaxCodeRow

            'check if it is clone
            If Me.CloneCheckBox.Checked = True Then 'this is a clone
                _taxID = 0
            End If

            If _taxID = 0 Then

                TaxRow = MyDataSet.TaxCode.NewTaxCodeRow

                With TaxRow

                    .ShortCode = Me.ShortCodeTextBox.Text
                    .LongName = Me.LongNameTextBox.Text
                    .Rate = Me.RateTextBox.Text
                    .LastEdited = Date.Now()

                End With

                MyDataSet.TaxCode.AddTaxCodeRow(TaxRow)

                Try
                    rowsAffected = Me.TaxCodeTableAdapter.Update(Me.MyDataSet)

                    If rowsAffected > 0 Then
                        Call AddSuccessMessage()
                    Else
                        Call ProblemMessage()
                    End If

                Catch ex As Exception
                    MessageBox.Show("Problem creating Taxation: " & ex.Message)
                End Try

            Else

                TaxRow = MyDataSet.TaxCode.FindByTaxID(_taxID)

                With TaxRow
                    .BeginEdit()

                    .ShortCode = Me.ShortCodeTextBox.Text
                    .LongName = Me.LongNameTextBox.Text
                    .Rate = Me.RateTextBox.Text
                    .LastEdited = Date.Now()

                    .EndEdit()
                End With


                Try
                    rowsAffected = Me.TaxCodeTableAdapter.Update(Me.MyDataSet)

                    If rowsAffected > 0 Then
                        Call EditSuccessMessage()
                    Else
                        Call ProblemMessage()
                    End If

                Catch ex As Exception
                    MessageBox.Show("Problem creating Taxation: " & ex.Message)
                End Try

            End If

            Call RefreshTaxList()
            Me.Close()

        End If

    End Sub

    Private Sub CancelBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CancelBtn.Click

        MainMDI.StatusLabel.Text = "Ready"
        Me.Close()

    End Sub

    Private Function TaxValidate() As Boolean

        If Me.ShortCodeTextBox.Text = "" Then

            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Specify Tax Short Code ...!"
            Me.ShortCodeTextBox.Focus()

        ElseIf Me.LongNameTextBox.Text = "" Then

            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Specify Tax Long Name...!"
            Me.LongNameTextBox.Focus()

        Else
            TaxValidate = True
        End If

    End Function

End Class