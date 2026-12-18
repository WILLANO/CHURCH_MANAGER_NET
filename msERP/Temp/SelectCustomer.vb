Public Class SelectCustomer
    Private _customerID As Integer

    Public Property CustomerID() As Integer
        Get
            Return _customerID
        End Get
        Set(ByVal value As Integer)
            _customerID = value
        End Set
    End Property

    Private Sub SelectCustomer_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.CustomerBindingSource.Filter = "CompanyID =" & MyCompanyID
        Me.CustomerBindingSource.Sort = "FirstName ASC"
        Me.CustomerTableAdapter.Fill(Me.MyDataSet.Customer)
        Me.StartDateDateTimePicker.Value = DateAdd(DateInterval.Year, -1, Date.Now())
        Me.EndDateDateTimePicker.Value = DateAdd(DateInterval.Day, 1, Date.Now())

        Me.StatusLabel.Text = "Ready"
        MySelectRslt = 0

    End Sub

    Private Sub OK_Button_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OK_Button.Click

        If MyValidate() = True Then
            'set parameters
            MySelectID = Me.CustomerComboBox.SelectedValue
            MyStartDate = Me.StartDateDateTimePicker.Value
            MyEndDate = Me.EndDateDateTimePicker.Value

            MySelectRslt = 1
            Me.Close()

        End If

    End Sub

    Private Sub Cancel_Button_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Cancel_Button.Click

        MySelectRslt = 0
        Me.Close()

    End Sub

    Private Function MyValidate() As Boolean

        If Me.CustomerComboBox.SelectedValue = Nothing Then

            Me.StatusLabel.Text = "Select 'Member'"
            Me.StatusLabel.ForeColor = Color.Red

            'ElseIf Me.StartDateDateTimePicker.Value > Date.Now() Or Me.EndDateDateTimePicker.Value > Date.Now() Then

            '    Me.StatusLabel.Text = "'Start Date' or 'End Date' should not be in future"
            '    Me.StatusLabel.ForeColor = Color.Red

        ElseIf Me.StartDateDateTimePicker.Value > Me.EndDateDateTimePicker.Value Then

            Me.StatusLabel.Text = "'Start Date' should not be greater than 'End Date'"
            Me.StatusLabel.ForeColor = Color.Red

        Else
            MyValidate = True
        End If

    End Function

    Private Sub CustomerComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CustomerComboBox.SelectedIndexChanged

        Me.StatusLabel.Text = "Ready"
        Me.StatusLabel.ForeColor = Color.Black

    End Sub

    Private Sub StartDateDateTimePicker_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles StartDateDateTimePicker.ValueChanged
        Me.StatusLabel.Text = "Ready"
        Me.StatusLabel.ForeColor = Color.Black

    End Sub

    Private Sub EndDateDateTimePicker_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EndDateDateTimePicker.ValueChanged
        Me.StatusLabel.Text = "Ready"
        Me.StatusLabel.ForeColor = Color.Black

    End Sub

    Private Sub LoadCustomerList()

        Me.CustomerTableAdapter.Fill(Me.MyDataSet.Customer)

        Dim item As ListItem 'this is a class file
        Dim myRow As MainDataSet.CustomerRow

        Try

            Me.CustomerComboBox.Items.Clear()
            Me.CustomerComboBox.BeginUpdate()

            Dim selIndex As Integer = 0

            Me.CustomerComboBox.Items.Add("All Member")

            For Each myRow In Me.MyDataSet.Customer

                Dim coNam As String = ""
                Dim FNam As String = ""
                Dim SNam As String = ""
                Dim MNam As String = ""
                Dim MemNo As String = ""
                If myRow.IsCompanyNameNull = False Then coNam = myRow.CompanyName
                If myRow.IsFirstNameNull = False Then FNam = myRow.FirstName
                If myRow.IsSurnameNull = False Then SNam = myRow.Surname
                If myRow.IsMiddleNameNull = False Then MNam = myRow.MiddleName
                Dim myName As String = SNam & " " & FNam & " " & MNam

                'If coNam <> "" Then
                '    myName = coNam
                'End If

                ' Add item to combobox
                item = New ListItem(myName, myRow.CustomerID)
                Me.CustomerComboBox.Items.Add(item)

            Next

            Me.CustomerComboBox.EndUpdate()
            Me.CustomerComboBox.SelectedIndex = 0


        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load Member", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End Try

    End Sub

    Private Function GetCurrentCustomerID() As Integer

        If Me.CustomerComboBox.SelectedIndex = -1 Then
            Return -1
        Else
            Return CType(CType(Me.CustomerComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function

End Class