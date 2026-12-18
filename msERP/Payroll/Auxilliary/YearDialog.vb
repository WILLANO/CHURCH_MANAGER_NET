Public Class YearDialog

    Private _yearID As Integer = 0

#Region "Property Settings"

    Public Property DataSource() As MainDataSet
        Get
            Return MyDataSet
        End Get
        Set(ByVal value As MainDataSet)
            MyDataSet = value
        End Set
    End Property

    Public Property YearID() As Integer
        Get
            Return _yearID
        End Get
        Set(ByVal value As Integer)
            _yearID = value
        End Set
    End Property

#End Region

    Private Sub YearDialog_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()

    End Sub

    Private Sub PayrollYearDialog_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.PayrollYearTableAdapter.Fill(Me.MyDataSet.PayrollYear)

        If _yearID > 0 Then

            'fill tableadapter 
            Me.PayrollYearTableAdapter.Fill(Me.MyDataSet.PayrollYear)

            With Me.PayrollYearBindingSource
                .DataSource = MyDataSet
                .DataMember = "PayrollYear"
                .Filter = "YearID = " & _yearID.ToString()
                .ResetBindings(True)
            End With

        End If

    End Sub

    Private Sub Save_Button_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Save_Button.Click

        If IsNumeric(Me.PayrollYearTextBox.Text) = False Then

            MainMDI.StatusLabel.Text = "Year should be numerical"
            MainMDI.StatusLabel.ForeColor = Color.Red
            Me.PayrollYearTextBox.Focus()

        ElseIf Me.PayrollYearTextBox.Text < 1900 Or Me.PayrollYearTextBox.Text > 3000 Then

            MainMDI.StatusLabel.Text = "Year entered is beyond the payroll year limits (1900-3000)"
            MainMDI.StatusLabel.ForeColor = Color.Red
            Me.PayrollYearTextBox.Focus()

        Else

            Dim rowsAffected As Integer = 0

            Dim YearRow As MainDataSet.PayrollYearRow

            If _yearID = 0 Then

                YearRow = MyDataSet.PayrollYear.NewPayrollYearRow

                With YearRow

                    .PayrollYear = PayrollYearTextBox.Text
                    .LastUpdated = Date.Now

                End With

                MyDataSet.PayrollYear.AddPayrollYearRow(YearRow)

                Try
                    rowsAffected = Me.PayrollYearTableAdapter.Update(Me.MyDataSet)

                    If rowsAffected > 0 Then
                        Call AddSuccessMessage()
                    Else
                        Call ProblemMessage()
                    End If

                Catch ex As Exception
                    MessageBox.Show("Problem creating Year: " & ex.Message)
                End Try

            Else

                YearRow = MyDataSet.PayrollYear.FindByYearID(_yearID)

                With YearRow
                    .BeginEdit()

                    .PayrollYear = PayrollYearTextBox.Text
                    .LastUpdated = Date.Now

                    .EndEdit()
                End With


                Try
                    rowsAffected = Me.PayrollYearTableAdapter.Update(Me.MyDataSet)

                    If rowsAffected > 0 Then
                        Call EditSuccessMessage()
                    Else
                        Call ProblemMessage()
                    End If

                Catch ex As Exception
                    MessageBox.Show("Problem Updating Year: " & ex.Message)
                End Try

            End If

            'refreshYear()
            Me.Close()

        End If

    End Sub

    Private Sub Cancel_Button_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Cancel_Button.Click
        Me.Close()
    End Sub

    Private Sub PayrollYearTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles PayrollYearTextBox.Leave

        If IsNumeric(Me.PayrollYearTextBox.Text) = False Then

            MainMDI.StatusLabel.Text = "Year should be numerical"
            MainMDI.StatusLabel.ForeColor = Color.Red
            Me.PayrollYearTextBox.Focus()

        ElseIf Me.PayrollYearTextBox.Text < 1900 Or Me.PayrollYearTextBox.Text > 3000 Then

            MainMDI.StatusLabel.Text = "Year entered is beyond the payroll year limits (1900-3000)"
            MainMDI.StatusLabel.ForeColor = Color.Red
            Me.PayrollYearTextBox.Focus()

        End If

    End Sub

    Private Sub PayrollYearTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PayrollYearTextBox.TextChanged

        MainMDI.StatusLabel.Text = "Ready"
        MainMDI.StatusLabel.ForeColor = Color.Black

    End Sub

End Class