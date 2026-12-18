
Public Class FrequencyDialog

    Private _frequencyID As Integer

#Region "PropertySettings"

    Public Property DataSource() As MainDataSet
        Get
            Return MyDataSet
        End Get
        Set(ByVal value As MainDataSet)
            MyDataSet = value
        End Set
    End Property

    Public Property FrequencyID() As Integer
        Get
            Return _frequencyID
        End Get
        Set(ByVal value As Integer)
            _frequencyID = value
        End Set

    End Property

#End Region

    Private Sub FrequencyDialog_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub FrequencyDialog_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        If _frequencyID > 0 Then

            'tableadapter to refill the dialog fields
            Me.FrequencyTableAdapter.Fill(Me.MyDataSet.Frequency)

            With Me.FrequencyBindingSource
                .DataSource = MyDataSet
                .DataMember = "Frequency"
                .Filter = "FreqID = " & _frequencyID.ToString()
                .ResetBindings(True)
            End With

        End If

    End Sub

    Private Sub SaveButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveButton.Click

        If Me.FrequencyTextBox.Text = "" Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Specify Frequency"
            Me.FrequencyTextBox.Focus()
            Exit Sub
        End If

        Dim FrequencyRow As MainDataSet.FrequencyRow
        Dim rowsAffected As Integer = 0

        'check if it is clone
        If Me.CloneCheckBox.Checked = True Then 'this is a clone
            _frequencyID = 0
        End If

        'check if it is a new record or edit
        If _frequencyID = 0 Then 'new record
            FrequencyRow = MyDataSet.Frequency.NewFrequencyRow()

            With FrequencyRow

                .Frequency = Me.FrequencyTextBox.Text
                .LastUpdated = Date.Now()

            End With

            MyDataSet.Frequency.AddFrequencyRow(FrequencyRow)

            Try
                rowsAffected = Me.FrequencyTableAdapter.Update(Me.MyDataSet)
                If rowsAffected > 0 Then
                    Call AddSuccessMessage()
                Else
                    Call ProblemMessage()
                End If
            Catch ex As Exception
                MessageBox.Show("Problem creating Frequency: " & ex.Message)
            End Try

        Else

            'possible errors: table primary key not set; form's dataset not renamed
            FrequencyRow = MyDataSet.Frequency.FindByFreqID(_frequencyID)

            With FrequencyRow

                .BeginEdit()

                .Frequency = Me.FrequencyTextBox.Text
                .LastUpdated = Date.Now()

                .EndEdit()

            End With

            Try
                rowsAffected = Me.FrequencyTableAdapter.Update(Me.MyDataSet)
                If rowsAffected > 0 Then
                    Call EditSuccessMessage()
                Else
                    Call ProblemMessage()
                End If
            Catch ex As Exception
                MessageBox.Show("Problem updating Frequency: " & ex.Message)
            End Try

        End If

        Me.Close()

    End Sub

    Private Sub CancelBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CancelBtn.Click

        Me.Close()

    End Sub

    Private Sub FrequencyBindingNavigatorSaveItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Validate()
        Me.FrequencyBindingSource.EndEdit()
        Me.FrequencyTableAdapter.Update(Me.MyDataSet.Frequency)

    End Sub

    Private Sub FrequencyTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles FrequencyTextBox.TextChanged

        MainMDI.StatusLabel.Text = "Ready"

    End Sub

End Class