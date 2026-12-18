Public Class EmpScaleDialog

    Private _scaleID As Integer

#Region "PropertySettings"

    Public Property DataSource() As MainDataSet
        Get
            Return MyDataSet
        End Get
        Set(ByVal value As MainDataSet)
            MyDataSet = value
        End Set
    End Property

    Public Property ScaleID() As Integer
        Get
            Return _scaleID
        End Get
        Set(ByVal value As Integer)
            _scaleID = value
        End Set

    End Property

#End Region

    Private Sub EmpScaleDialog_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()

    End Sub

    Private Sub EmpScaleDialog_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        If _scaleID > 0 Then

            'tableadapter to refill the dialog fields
            Me.EmpScaleTableAdapter.Fill(Me.MyDataSet.EmpScale)

            With Me.EmpScaleBindingSource
                .DataSource = MyDataSet
                .DataMember = "EmpScale"
                .Filter = "EmpScaleID = " & _scaleID.ToString()
                .ResetBindings(True)
            End With

        End If

    End Sub

    Private Sub SaveButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveButton.Click

        If Me.ScaleTextBox.Text = "" Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Specify Scale"
            Me.ScaleTextBox.Focus()
            Exit Sub
        End If

        Dim ScaleRow As MainDataSet.EmpScaleRow
        Dim rowsAffected As Integer = 0

        'check if it is clone
        If Me.CloneCheckBox.Checked = True Then 'this is a clone
            _scaleID = 0
        End If

        'check if it is a new record or edit
        If _scaleID = 0 Then 'new record
            ScaleRow = MyDataSet.EmpScale.NewEmpScaleRow()

            With ScaleRow

                .Scale = Me.ScaleTextBox.Text
                .LastUpdated = Date.Now()

            End With

            MyDataSet.EmpScale.AddEmpScaleRow(ScaleRow)

            Try
                rowsAffected = Me.EmpScaleTableAdapter.Update(Me.MyDataSet)
                If rowsAffected > 0 Then
                    Call AddSuccessMessage()
                Else
                    Call ProblemMessage()
                End If
            Catch ex As Exception
                MessageBox.Show("Problem creating Scale: " & ex.Message)
            End Try

        Else

            'possible errors: table primary key not set; form's dataset not renamed
            ScaleRow = MyDataSet.EmpScale.FindByEmpScaleID(_scaleID)

            With ScaleRow

                .BeginEdit()

                .Scale = Me.ScaleTextBox.Text
                .LastUpdated = Date.Now()

                .EndEdit()

            End With

            Try
                rowsAffected = Me.EmpScaleTableAdapter.Update(Me.MyDataSet)
                If rowsAffected > 0 Then
                    Call EditSuccessMessage()
                Else
                    Call ProblemMessage()
                End If
            Catch ex As Exception
                MessageBox.Show("Problem updating Scale: " & ex.Message)
            End Try

        End If

        Me.Close()

    End Sub

    Private Sub CancelBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CancelBtn.Click

        Me.Close()

    End Sub

    Private Sub ScaleTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ScaleTextBox.TextChanged
        MainMDI.StatusLabel.Text = "Ready"
    End Sub
End Class