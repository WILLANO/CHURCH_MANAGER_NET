Public Class AnnDialog

#Region "Property Settings"

    Private _annID As Integer = 0

    Public Property DataSource() As MainDataSet
        Get
            Return MyDataSet
        End Get
        Set(ByVal value As MainDataSet)
            MyDataSet = value
        End Set
    End Property

    Public Property AnnID() As Integer
        Get
            Return _annID
        End Get
        Set(ByVal value As Integer)
            _annID = value
        End Set
    End Property

#End Region

    Private Sub AnnDialog_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()

    End Sub

    Private Sub AnniversaryDialog_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.AnnDetailsTableAdapter.Fill(Me.MyDataSet.AnnDetails)

        If _annID > 0 Then

            'this table adapter is added to refill the dialog fields; 
            'otherwise it initially failed
            Me.AnniversaryTableAdapter.Fill(Me.MyDataSet.Anniversary)

            With AnniversaryBindingSource

                .DataSource = MyDataSet
                .DataMember = "Anniversary"
                .Filter = "AnnID = " & _annID.ToString()
                .ResetBindings(True)

            End With

        End If

    End Sub

    Private Sub Save_Button_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Save_Button.Click

        If Me.AnniversaryTextBox.Text = "" Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Specify Anniversary Name"
            Me.AnniversaryTextBox.Focus()
            Exit Sub
        End If

        Dim AnnRow As MainDataSet.AnniversaryRow
        Dim rowsAffected As Integer = 0

        If _annID = 0 Then
            'this is recording advance taken, disable recovery

            AnnRow = MyDataSet.Anniversary.NewAnniversaryRow()

            With AnnRow

                .Anniversary = Me.AnniversaryTextBox.Text
                .Description = Me.DescriptionTextBox.Text
                .LastUpdated = Date.Now()

            End With

            MyDataSet.Anniversary.AddAnniversaryRow(AnnRow)

            Try

                rowsAffected = Me.AnniversaryTableAdapter.Update(Me.MyDataSet)

                If rowsAffected > 0 Then
                    Call AddSuccessMessage()
                Else
                    Call ProblemMessage()
                End If

            Catch ex As Exception
                MessageBox.Show("Problem creating anniversary: " & ex.Message)
            End Try

        Else

            AnnRow = MyDataSet.Anniversary.FindByAnnID(_annID)

            With AnnRow
                .BeginEdit()

                .Anniversary = Me.AnniversaryTextBox.Text
                .Description = Me.DescriptionTextBox.Text
                .LastUpdated = Date.Now()

                .EndEdit()
            End With

            Try

                rowsAffected = Me.AnniversaryTableAdapter.Update(Me.MyDataSet)

                If rowsAffected > 0 Then
                    Call EditSuccessMessage()
                Else
                    Call ProblemMessage()
                End If

            Catch ex As Exception
                MessageBox.Show("Problem Updating anniversary: " & ex.Message)
            End Try

        End If

        Call refreshAnn()

        Me.Close()

    End Sub

    Private Sub Cancel_Button_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Cancel_Button.Click
        Me.Close()
    End Sub

    Private Sub AnniversaryTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AnniversaryTextBox.TextChanged
        MainMDI.StatusLabel.Text = "Ready"
    End Sub

    Private Sub DescriptionTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DescriptionTextBox.TextChanged

    End Sub
End Class