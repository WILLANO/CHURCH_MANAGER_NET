Public Class SelectMultCustomer

    Private Sub SelectMuiltCustomer_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.CustomerTableAdapter.Fill(Me.MyDataSet.Customer)

        ' Me.CustomerBindingSource.Filter = "CompanyID =" & MyCompanyID

        Me.StartDateDateTimePicker.Value = DateAdd(DateInterval.Year, -1, Date.Now())
        Me.StatusLabel.Text = "Ready"
        MySelectRslt = 0

        Call LoadCustomerList()

    End Sub

    Private Sub OK_Button_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OK_Button.Click

        If MyValidate() = True Then

            'set parameters
            If Me.CustomerComboBox.SelectedIndex = 0 Then
                MySelectID = 0
            Else
                MySelectID = GetCurrentCustomerID()
            End If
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

        If Me.CustomerComboBox.SelectedIndex = -1 Then

            Me.StatusLabel.Text = "Select 'Customer'"
            Me.StatusLabel.ForeColor = Color.Red

        ElseIf Me.StartDateDateTimePicker.Value.Date > Me.EndDateDateTimePicker.Value.Date Then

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

            Me.CustomerComboBox.Items.Add("All Members")

            Dim SrchStr As String = "CustomerID > 0"

            For Each myRow In Me.MyDataSet.Customer.Select(SrchStr, Me.MyDataSet.Customer.SurnameColumn.ColumnName & " ASC, " & Me.MyDataSet.Customer.FirstNameColumn.ColumnName & " ASC")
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

                ' Add item to combobox
                item = New ListItem(myName, myRow.CustomerID)
                Me.CustomerComboBox.Items.Add(item)

            Next

            Me.CustomerComboBox.EndUpdate()
            Me.CustomerComboBox.SelectedIndex = 0


        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load Customer", MessageBoxButtons.OK, MessageBoxIcon.Stop)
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