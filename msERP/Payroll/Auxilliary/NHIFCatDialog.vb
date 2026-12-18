
Public Class NHIFCatDialog

    Private _NHIFCatID As Integer

#Region "PropertySettings"

    Public Property DataSource() As MainDataSet
        Get
            Return MyDataSet
        End Get
        Set(ByVal value As MainDataSet)
            MyDataSet = value
        End Set
    End Property

    Public Property NHIFCatID() As Integer
        Get
            Return _NHIFCatID
        End Get
        Set(ByVal value As Integer)
            _NHIFCatID = value
        End Set

    End Property

#End Region

    Private Sub NHIFCatDialog_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()

    End Sub

    Private Sub NHIFCatDialog_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        If _NHIFCatID > 0 Then

            'tableadapter to refill the dialog fields
            Me.NHIFCatTableAdapter.Fill(Me.MyDataSet.NHIFCat)

            With Me.NHIFCatBindingSource
                .DataSource = MyDataSet
                .DataMember = "NHIFCat"
                .Filter = "NHIFCatID = " & _NHIFCatID.ToString()
                .ResetBindings(True)
            End With

        End If

        FormatMe(NHIFCatAmtTextBox)

        'set SaveButton's 'DialogResult' property to 'OK'; and CancelBtn to 'Cancel'
        SaveButton.DialogResult = Windows.Forms.DialogResult.OK
        CancelBtn.DialogResult = Windows.Forms.DialogResult.Cancel

    End Sub

    Private Sub SaveButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveButton.Click

        Dim NHIFCatRow As MainDataSet.NHIFCatRow
        Dim rowsAffected As Integer = 0

        FormatMe(NHIFCatAmtTextBox)

        'check if it is clone
        If Me.CloneCheckBox.Checked = True Then 'this is a clone
            _NHIFCatID = 0
        End If

        'check if it is a new record or edit
        If _NHIFCatID = 0 Then 'new record
            NHIFCatRow = MyDataSet.NHIFCat.NewNHIFCatRow()

            With NHIFCatRow

                .NHIFCat = Me.NHIFCatTextBox.Text
                .NHIFCatAmt = Me.NHIFCatAmtTextBox.Text
                .LastUpdated = Date.Now()

            End With

            MyDataSet.NHIFCat.AddNHIFCatRow(NHIFCatRow)

            Try
                rowsAffected = Me.NHIFCatTableAdapter.Update(Me.MyDataSet)
                If rowsAffected > 0 Then
                    Call AddSuccessMessage()
                Else
                    Call ProblemMessage()
                End If
            Catch ex As Exception
                MessageBox.Show("Problem creating NHIF Category: " & ex.Message)
            End Try

        Else

            'possible errors: table primary key not set; form's dataset not renamed
            NHIFCatRow = MyDataSet.NHIFCat.FindByNHIFCatID(_NHIFCatID)

            With NHIFCatRow

                .BeginEdit()

                .NHIFCat = Me.NHIFCatTextBox.Text
                .NHIFCatAmt = Me.NHIFCatAmtTextBox.Text
                .LastUpdated = Date.Now()

                .EndEdit()

            End With

            Try
                rowsAffected = Me.NHIFCatTableAdapter.Update(Me.MyDataSet)
                If rowsAffected > 0 Then
                    Call EditSuccessMessage()
                Else
                    Call ProblemMessage()
                End If
            Catch ex As Exception
                MessageBox.Show("Problem Updating NHIF Category: " & ex.Message)
            End Try

        End If

        Call RefreshEmpNHIFCatList()
        Me.Close()

    End Sub

    Private Sub CancelBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CancelBtn.Click

        Me.Close()

    End Sub

    Private Sub NHIFCatAmtTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles NHIFCatAmtTextBox.Leave
        FormatMe(NHIFCatAmtTextBox)
    End Sub

    Private Sub NHIFCatAmtTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles NHIFCatAmtTextBox.TextChanged
        ValidateMe(NHIFCatAmtTextBox)
    End Sub

End Class