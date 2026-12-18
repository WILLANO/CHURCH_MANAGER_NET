Public Class SelectMultSupplier

    Private Sub SelectMultSupplier_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)
        Me.StartDateDateTimePicker.Value = DateAdd(DateInterval.Year, -1, Date.Now())
        Me.StatusLabel.Text = "Ready"
        MySelectRslt = 0
        Call LoadEmployeeList()

    End Sub

    Private Sub OK_Button_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OK_Button.Click

        If MyValidate() = True Then

            'set parameters
            If Me.MyIDComboBox.SelectedIndex = 0 Then
                MySelectID = 0
            Else
                MySelectID = GetCurrentEmployeeID()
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

        If Me.MyIDComboBox.SelectedIndex = -1 Then

            Me.StatusLabel.Text = "Select 'Supplier'"
            Me.StatusLabel.ForeColor = Color.Red

        ElseIf Me.StartDateDateTimePicker.Value.Date > Date.Today() Then

            Me.StatusLabel.Text = "'Start Date' or 'End Date' should not be in future"
            Me.StatusLabel.ForeColor = Color.Red

        ElseIf Me.StartDateDateTimePicker.Value.Date > Me.EndDateDateTimePicker.Value.Date Then

            Me.StatusLabel.Text = "'Start Date' should not be greater than 'End Date'"
            Me.StatusLabel.ForeColor = Color.Red

        Else
            MyValidate = True
        End If

    End Function


    Private Sub StartDateDateTimePicker_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles StartDateDateTimePicker.ValueChanged

        Me.StatusLabel.Text = "Ready"
        Me.StatusLabel.ForeColor = Color.Black

    End Sub

    Private Sub EndDateDateTimePicker_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EndDateDateTimePicker.ValueChanged

        Me.StatusLabel.Text = "Ready"
        Me.StatusLabel.ForeColor = Color.Black

    End Sub

    Private Sub MyIDComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyIDComboBox.SelectedIndexChanged

        Me.StatusLabel.Text = "Ready"
        Me.StatusLabel.ForeColor = Color.Black

    End Sub

    Private Sub LoadEmployeeList()

        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)

        Dim item As ListItem 'this is a class file
        Dim myRow As MainDataSet.EmployeeRow

        Try

            Me.MyIDComboBox.Items.Clear()
            Me.MyIDComboBox.BeginUpdate()

            Dim selIndex As Integer = 0

            Me.MyIDComboBox.Items.Add("All Suppliers")

            For Each myRow In Me.MyDataSet.Employee

                Dim coNam As String = ""
                Dim FNam As String = ""
                Dim SNam As String = ""
                Dim MNam As String = ""
                Dim EmpNo As String = ""
                If myRow.IsCompanyNameNull = False Then coNam = myRow.CompanyName
                If myRow.IsFirstNameNull = False Then FNam = myRow.FirstName
                If myRow.IsSurnameNull = False Then SNam = myRow.Surname
                If myRow.IsMiddleNameNull = False Then MNam = myRow.MiddleName
                If myRow.IsEmpNoNull = False Then EmpNo = myRow.EmpNo
                Dim myName As String = SNam & " " & FNam & " " & MNam

                If myRow.isEmployee Then myName = myName & " - " & EmpNo & " (Employee)"
                If myRow.isPayee Then myName = SNam & " (Payee)"
                If myRow.isSupplier Then
                    If coNam <> "" Then
                        myName = coNam & " (Supplier)"
                    Else
                        myName = myName & " (Supplier)"
                    End If
                End If

                ' Add item to combobox
                item = New ListItem(myName, myRow.EmployeeID)
                Me.MyIDComboBox.Items.Add(item)

            Next

            Me.MyIDComboBox.EndUpdate()
            Me.MyIDComboBox.SelectedIndex = 0


        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load Supplier", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End Try

    End Sub

    Private Function GetCurrentEmployeeID() As Integer

        If Me.MyIDComboBox.SelectedIndex = -1 Then
            Return -1
        Else
            Return CType(CType(Me.MyIDComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function

End Class