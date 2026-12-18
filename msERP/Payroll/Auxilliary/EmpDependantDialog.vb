
Public Class EmpDependantDialog

    Private _dependantID As Integer
    Private _employeeID As Integer
    Private _dependantImage As Byte()

#Region "PropertySettings"

    Public Property DataSource() As MainDataSet
        Get
            Return MyDataSet
        End Get
        Set(ByVal value As MainDataSet)
            MyDataSet = value
        End Set
    End Property

    Public Property DependantID() As Integer
        Get
            Return _dependantID
        End Get
        Set(ByVal value As Integer)
            _dependantID = value
        End Set

    End Property

    Public Property EmployeeID() As Integer
        Get
            Return _employeeID
        End Get
        Set(ByVal value As Integer)
            _employeeID = value
        End Set

    End Property

    Public ReadOnly Property DependantImage() As Byte()

        Get
            If Me.DependantPictureBox.Image Is Nothing Then    ' there is no image to return:
                Return Nothing
            ElseIf Me._dependantImage IsNot Nothing Then ' there is an image, and we have bytes already:
                Return Me._dependantImage
            Else ' we have an image, but this is the first call to get underlying bytes:
                Dim ms As System.IO.MemoryStream
                Dim image As System.Drawing.Image

                '
                ' for image, we need the raw bytes that make up the image:
                '
                ms = New System.IO.MemoryStream()
                image = Me.DependantPictureBox.Image
                image.Save(ms, image.RawFormat)
                Me._dependantImage = ms.GetBuffer()

                Return Me._dependantImage
            End If
        End Get

    End Property

#End Region

    Private Sub EmpDependantDialog_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()

    End Sub

    Private Sub EmpDependantDialog_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.EmployeeBindingSource.Filter = "isEmployee = True"
        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)

        If _dependantID > 0 Then
            'tableadapter to refill the dialog fields
            Me.EmpDependantTableAdapter.Fill(Me.MyDataSet.EmpDependant)

            With Me.EmpDependantBindingSource
                .DataSource = MyDataSet
                .DataMember = "EmpDependant"
                .Filter = "EmpDependantID = " & _dependantID.ToString()
                .ResetBindings(True)
            End With

        Else
        End If

        If _employeeID > 0 Then
            Me.EmployeeIDComboBox.SelectedValue = _employeeID
        End If

        If Me.EmployeeIDComboBox.SelectedValue <> Nothing Then

            Dim MyID As Integer = Me.EmployeeIDComboBox.SelectedValue
            Call EmployeeStatus(MyID)

            If EmpActiveState = False Then
                Me.SaveButton.Enabled = False
            Else
                Me.SaveButton.Enabled = True
            End If

        End If

        'set SaveButton's 'DialogResult' property to 'OK'; and CancelBtn to 'Cancel'
        SaveButton.DialogResult = Windows.Forms.DialogResult.OK
        CancelBtn.DialogResult = Windows.Forms.DialogResult.Cancel

    End Sub

    Private Sub SaveButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveButton.Click

        If Me.EmployeeIDComboBox.SelectedIndex = -1 Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Select Employee"
            Me.EmployeeIDComboBox.Focus()
            Exit Sub
        ElseIf Me.FirstNameTextBox.Text = "" Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Specify First Name"
            Me.FirstNameTextBox.Focus()
            Exit Sub
        ElseIf Me.SurnameTextBox.Text = "" Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Specify Surname"
            Me.SurnameTextBox.Focus()
            Exit Sub
        End If

        Dim rowsAffected As Integer
        Dim DependantRow As MainDataSet.EmpDependantRow

        'check if it is clone
        If Me.CloneCheckBox.Checked = True Then 'this is a clone
            _dependantID = 0
        End If

        'check if it is a new record or edit
        If _dependantID = 0 Then 'new record
            DependantRow = MyDataSet.EmpDependant.NewEmpDependantRow()

            With DependantRow

                .EmployeeID = Me.EmployeeIDComboBox.SelectedValue
                .FirstName = Me.FirstNameTextBox.Text
                .OtherNames = Me.OtherNamesTextBox.Text
                .Surname = Me.SurnameTextBox.Text
                .DateOfBirth = Me.DateOfBirthDateTimePicker.Value
                .Active = Me.ActiveCheckBox.Checked
                .Photo = DependantImage
                .Spouse = Me.SpouseCheckBox.Checked
                .LastUpdated = Date.Now()

            End With

            MyDataSet.EmpDependant.AddEmpDependantRow(DependantRow)

            Try
                rowsAffected = Me.EmpDependantTableAdapter.Update(Me.MyDataSet)

                If rowsAffected > 0 Then
                    Call AddSuccessMessage()
                Else
                    Call ProblemMessage()
                End If
            Catch ex As Exception
                MessageBox.Show("Problem creating Dependant: " & ex.Message)
            End Try

        Else

            'possible errors: table primary key not set; form's dataset not renamed
            DependantRow = MyDataSet.EmpDependant.FindByEmpDependantID(_dependantID)

            With DependantRow

                .BeginEdit()

                .EmployeeID = Me.EmployeeIDComboBox.SelectedValue
                .FirstName = Me.FirstNameTextBox.Text
                .OtherNames = Me.OtherNamesTextBox.Text
                .Surname = Me.SurnameTextBox.Text
                .DateOfBirth = Me.DateOfBirthDateTimePicker.Value
                .Active = Me.ActiveCheckBox.Checked
                .Photo = DependantImage
                .Spouse = Me.SpouseCheckBox.Checked
                .LastUpdated = Date.Now()

                .EndEdit()

            End With

            Try
                rowsAffected = Me.EmpDependantTableAdapter.Update(Me.MyDataSet)

                If rowsAffected > 0 Then
                    Call EditSuccessMessage()
                Else
                    Call ProblemMessage()
                End If
            Catch ex As Exception
                MessageBox.Show("Problem creating Dependant: " & ex.Message)
            End Try

        End If

        Me.EmpDependantTableAdapter.Fill(Me.MyDataSet.EmpDependant)

        '  If DependantList still exists
        If Not IsNothing(EmpDependantList) Then

            EmpDependantList.EmpDependantTableAdapter.Fill(EmpDependantList.MyDataSet.EmpDependant)

        End If

        '  If EmployeeDialog still exists
        If Not IsNothing(EmployeeDialog) Then

            EmployeeDialog.EmpDependantTableAdapter.Fill(EmployeeDialog.MyDataSet.EmpDependant)

            EmployeeDialog.EmployeeID = OldMyEmpID
            Call EmployeeDialog.ResetDependant()
            Call EmployeeDialog.DependantLoad()

        End If

        Call RefreshEmpDependantList()
        Me.Close()

    End Sub

    Private Sub CancelBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CancelBtn.Click

        Me.Close()

    End Sub

    Private Sub PhotoButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PhotoButton.Click

        Dim result As System.Windows.Forms.DialogResult

        ' set filter to just show .jpg and .bmp image files:
        Me.OpenImageFileDialog.Filter = "Pictures (*.JPG;*.BMP)|*.JPG;*.BMP"

        ' clear filename from last time:
        Me.OpenImageFileDialog.FileName = ""

        ' now show standard file open dialog and request a file name:
        result = Me.OpenImageFileDialog.ShowDialog()

        ' did user cancel?
        If result = Windows.Forms.DialogResult.Cancel Then
            Return
        End If

        ' ok, display image in picture box:
        Me.DependantPictureBox.Image = System.Drawing.Image.FromFile(Me.OpenImageFileDialog.FileName)

    End Sub

    Private Sub EmployeeIDComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EmployeeIDComboBox.SelectedIndexChanged

        MainMDI.StatusLabel.Text = "Ready"

        If Me.EmployeeIDComboBox.SelectedValue <> Nothing Then

            Dim MyID As Integer = Me.EmployeeIDComboBox.SelectedValue
            Call EmployeeStatus(MyID)

            If EmpActiveState = False Then
                Me.SaveButton.Enabled = False
            Else
                Me.SaveButton.Enabled = True
            End If

        End If

    End Sub

    Private Sub FirstNameTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles FirstNameTextBox.TextChanged
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub SurnameTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SurnameTextBox.TextChanged
        MainMDI.StatusLabel.Text = "Ready"
    End Sub
End Class