Public Class EmpPayeeDialog

    Private _PayeeID As Integer

#Region "PropertySettings"

    Public Property DataSource() As MainDataSet
        Get
            Return MyDataSet
        End Get
        Set(ByVal value As MainDataSet)
            MyDataSet = value
        End Set
    End Property

    Public Property PayeeID() As Integer
        Get
            Return _PayeeID
        End Get
        Set(ByVal value As Integer)
            _PayeeID = value
        End Set

    End Property

    Dim _fromAnotherForm As String = ""

    Public Property FromAnotherForm() As String
        Get
            Return _fromAnotherForm
        End Get
        Set(ByVal value As String)
            _fromAnotherForm = value
        End Set
    End Property

#End Region

    Private Sub EmpPayeeDialog_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()

    End Sub

    Private Sub EmpPayeeDialog_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.EmpPayeeTableAdapter.Fill(Me.MyDataSet.EmpPayee)

        If _PayeeID > 0 Then
            'tableadapter to refill the dialog fields
            Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)

            With EmpPayeeBindingSource
                .DataSource = MyDataSet
                .DataMember = "Employee"
                .Filter = "EmployeeID = " & _PayeeID.ToString()
                .ResetBindings(True)
            End With


        End If

    End Sub

    Private Sub SaveButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveButton.Click

        Dim ReturnID As Integer = 0

        If Me.PayeeTextBox.Text = "" Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Specify Payee Name"
            Me.PayeeTextBox.Focus()
            Exit Sub
        End If

        Dim EmpPayeeRow As MainDataSet.EmployeeRow
        Dim rowsAffected As Integer = 0

        'check if it is clone
        If Me.CloneCheckBox.Checked = True Then 'this is a clone
            _PayeeID = 0
        End If

        'check if it is a new record or edit
        If _PayeeID = 0 Then 'new record
            EmpPayeeRow = MyDataSet.Employee.NewEmployeeRow

            With EmpPayeeRow

                .Surname = PayeeTextBox.Text
                .FirstName = ""

                .POBox = POBoxTextBox.Text
                .PostalCode = PostalCodeTextBox.Text
                .Building = BuildingTextBox.Text
                .Street = StreetTextBox.Text
                .Tel = TelTextBox.Text
                .Email = EmailTextBox.Text

                .isPayee = True
                .APID = 21
                .AcPayableID = 21

                .LastUpdated = Date.Now()

            End With

            MyDataSet.Employee.AddEmployeeRow(EmpPayeeRow)

            Try
                rowsAffected = Me.EmployeeTableAdapter.Update(Me.MyDataSet)
                If rowsAffected > 0 Then
                    Call AddSuccessMessage()
                    ReturnID = GetMyTableNewID("EmployeeID", "Employee")
                Else
                    Call ProblemMessage()
                End If
            Catch ex As Exception
                MessageBox.Show("Problem creating Payee: " & ex.Message)
            End Try

            Dim m_TypedDataSet As New TypedDataset
            m_TypedDataSet = New TypedDataset
            MyNewPayeeID = m_TypedDataSet.GetEmployeeNewID

        Else

            'possible errors: table primary key not set; form's dataset not renamed   
            EmpPayeeRow = MyDataSet.Employee.FindByEmployeeID(_PayeeID)
            ReturnID = _PayeeID

            With EmpPayeeRow

                .BeginEdit()

                .Surname = PayeeTextBox.Text
                .FirstName = ""

                .POBox = POBoxTextBox.Text
                .PostalCode = PostalCodeTextBox.Text
                .Building = BuildingTextBox.Text
                .Street = StreetTextBox.Text
                .Tel = TelTextBox.Text
                .Email = EmailTextBox.Text

                .isPayee = True
                .APID = 21
                .AcPayableID = 21

                .LastUpdated = Date.Now()

                .EndEdit()
            End With

            Try
                rowsAffected = Me.EmployeeTableAdapter.Update(Me.MyDataSet)
                If rowsAffected > 0 Then
                    Call EditSuccessMessage()
                Else
                    Call ProblemMessage()
                End If
            Catch ex As Exception
                MessageBox.Show("Problem Updating Payee: " & ex.Message)
            End Try

        End If

        Select Case _fromAnotherForm

            Case "EmpFurnitureDialog"
                EmpFurnitureDialog.PayeeIDComboBox.Tag = ReturnID

        End Select

        Call RefreshEmployeeList()
        Me.Close()

    End Sub

    Private Sub CancelBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CancelBtn.Click
        Me.Close()
    End Sub

    Private Sub PayeeTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PayeeTextBox.TextChanged
        MainMDI.StatusLabel.Text = "Ready"
    End Sub
End Class