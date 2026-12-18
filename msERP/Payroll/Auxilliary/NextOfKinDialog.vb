Public Class NextOfKinDialog

    Private _kinID As Integer

#Region "PropertySettings"

    Public Property DataSource() As MainDataSet
        Get
            Return MyDataSet
        End Get
        Set(ByVal value As MainDataSet)
            MyDataSet = value
        End Set
    End Property

    Public Property KinID() As Integer
        Get
            Return _kinID
        End Get
        Set(ByVal value As Integer)
            _kinID = value
        End Set

    End Property

#End Region

    Private Sub NextOfKinDialog_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()

    End Sub

    Private Sub NextOfKinDialog_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.EmployeeBindingSource.Filter = "isEmployee = True"

        Me.TitleTableAdapter.Fill(Me.MyDataSet.Title)
        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)

        If _kinID > 0 Then

            'tableadapter to refill the dialog fields
            Me.NextOfKinTableAdapter.Fill(Me.MyDataSet.NextOfKin)

            With Me.NextOfKinBindingSource
                .DataSource = MyDataSet
                .DataMember = "NextOfKin"
                .Filter = "KinID = " & _kinID.ToString()
                .ResetBindings(True)
            End With

        End If

    End Sub

    Private Sub SaveButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveButton.Click

        If Me.EmployeeIDComboBox.SelectedIndex = -1 Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Select Employee"
            Me.EmployeeIDComboBox.Focus()
            Exit Sub
        ElseIf Me.TitleIDComboBox.SelectedIndex = -1 Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Select Title"
            Me.TitleIDComboBox.Focus()
            Exit Sub
        ElseIf Me.SurnameTextBox.Text = "" Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Specify Surname"
            Me.SurnameTextBox.Focus()
            Exit Sub
        ElseIf Me.FirstNameTextBox.Text = "" Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Specify First Name"
            Me.FirstNameTextBox.Focus()
            Exit Sub
        End If


        Dim Title As String = Me.TitleIDComboBox.Text
        Dim Sname As String = Me.SurnameTextBox.Text
        Dim Fname As String = Me.FirstNameTextBox.Text

        Dim KinRow As MainDataSet.NextOfKinRow
        Dim rowsAffected As Integer = 0

        'check if it is clone
        If Me.CloneCheckBox.Checked = True Then 'this is a clone
            _kinID = 0
        End If

        'check if it is a new record or edit
        If _kinID = 0 Then 'new record
            KinRow = MyDataSet.NextOfKin.NewNextOfKinRow()

            With KinRow

                .EmployeeID = Me.EmployeeIDComboBox.SelectedValue
                .FirstName = Me.FirstNameTextBox.Text
                .MiddleName = Me.MiddleNameTextBox.Text
                .Surname = Me.SurnameTextBox.Text
                .TitleID = Me.TitleIDComboBox.SelectedValue
                .POBox = Me.SurnameTextBox.Text
                .PostalCode = Me.POBoxTextBox.Text
                .Town = Me.TownTextBox.Text
                .Tel = Me.TelTextBox.Text
                .Fax = Me.FaxTextBox.Text
                .Email = Me.EmailTextBox.Text
                .IDNo = Me.IDNoTextBox.Text
                .KinDetails = Title & " " & Sname & " " & Fname
                .LastUpdated = Date.Now()

            End With

            MyDataSet.NextOfKin.AddNextOfKinRow(KinRow)

            Try
                rowsAffected = Me.NextOfKinTableAdapter.Update(Me.MyDataSet)
                If rowsAffected > 0 Then
                    Call AddSuccessMessage()
                Else
                    Call ProblemMessage()
                End If
            Catch ex As Exception
                MessageBox.Show("Problem creating Next of Kin: " & ex.Message)
            End Try

        Else

            'possible errors: table primary key not set; form's dataset not renamed
            KinRow = MyDataSet.NextOfKin.FindByKinID(_kinID)

            With KinRow

                .BeginEdit()

                .EmployeeID = Me.EmployeeIDComboBox.SelectedValue
                .FirstName = Me.FirstNameTextBox.Text
                .MiddleName = Me.MiddleNameTextBox.Text
                .Surname = Me.SurnameTextBox.Text
                .TitleID = Me.TitleIDComboBox.SelectedValue
                .POBox = Me.SurnameTextBox.Text
                .PostalCode = Me.POBoxTextBox.Text
                .Town = Me.TownTextBox.Text
                .Tel = Me.TelTextBox.Text
                .Fax = Me.FaxTextBox.Text
                .Email = Me.EmailTextBox.Text
                .IDNo = Me.IDNoTextBox.Text
                .KinDetails = Title & " " & Sname & " " & Fname
                .LastUpdated = Date.Now()

                .EndEdit()

            End With

            Try
                rowsAffected = Me.NextOfKinTableAdapter.Update(Me.MyDataSet)
                If rowsAffected > 0 Then
                    Call EditSuccessMessage()
                Else
                    Call ProblemMessage()
                End If
            Catch ex As Exception
                MessageBox.Show("Problem updating Next of Kin: " & ex.Message)
            End Try

        End If

        Me.Close()

    End Sub

    Private Sub CancelBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CancelBtn.Click

        Me.Close()

    End Sub

End Class