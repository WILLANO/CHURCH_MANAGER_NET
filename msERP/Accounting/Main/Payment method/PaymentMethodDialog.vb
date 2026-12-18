
Public Class PaymentMethodDialog

    Private _pymtMethodID As Integer

#Region "Property Settings"

    Public Property DataSource() As MainDataSet
        Get
            Return MyDataSet
        End Get
        Set(ByVal value As MainDataSet)
            MyDataSet = value
        End Set
    End Property

    Public Property PymtMethodID() As Integer
        Get
            Return _pymtMethodID
        End Get
        Set(ByVal value As Integer)
            _pymtMethodID = value
        End Set
    End Property

#End Region

    Private Sub PaymentMethodDialog_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()

    End Sub

    Private Sub PaymentMethodDialog_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        If _pymtMethodID > 0 Then

            'fill tableadapter 
            Me.PymtMethodTableAdapter.Fill(Me.MyDataSet.PymtMethod)

            With PymtMethodBindingSource
                .DataSource = MyDataSet
                .DataMember = "PymtMethod"
                .Filter = "PymtMethodID = " & _pymtMethodID.ToString()
                .ResetBindings(True)
            End With

        End If

    End Sub

    Private Sub SaveButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveButton.Click

        Dim rowsAffected As Integer = 0

        Dim PymtMethodRow As MainDataSet.PymtMethodRow

        'check if it is clone
        If Me.CloneCheckBox.Checked = True Then 'this is a clone
            _pymtMethodID = 0
        End If

        If _pymtMethodID = 0 Then

            PymtMethodRow = MyDataSet.PymtMethod.NewPymtMethodRow

            With PymtMethodRow

                .PymtMethod = PymtMethodTextBox.Text
                .LastUpdated = Date.Now()

            End With

            MyDataSet.PymtMethod.AddPymtMethodRow(PymtMethodRow)

            Try
                rowsAffected = Me.PymtMethodTableAdapter.Update(Me.MyDataSet)

                If rowsAffected > 0 Then
                    Call AddSuccessMessage()
                Else
                    Call ProblemMessage()
                End If

            Catch ex As Exception
                MessageBox.Show("Problem creating Payment Method: " & ex.Message)
            End Try

        Else

            PymtMethodRow = MyDataSet.PymtMethod.FindByPymtMethodID(_pymtMethodID)

            With PymtMethodRow
                .BeginEdit()

                .PymtMethod = PymtMethodTextBox.Text
                .LastUpdated = Date.Now()

                .EndEdit()
            End With


            Try
                rowsAffected = Me.PymtMethodTableAdapter.Update(Me.MyDataSet)

                If rowsAffected > 0 Then
                    Call EditSuccessMessage()
                Else
                    Call ProblemMessage()
                End If

            Catch ex As Exception
                MessageBox.Show("Problem Updating Payment Method: " & ex.Message)
            End Try

        End If

        Call RefreshPymtMethodList()
        Me.Close()

    End Sub

    Private Sub CancelBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CancelBtn.Click

        MainMDI.StatusLabel.Text = "Ready"
        Me.Close()

    End Sub

End Class