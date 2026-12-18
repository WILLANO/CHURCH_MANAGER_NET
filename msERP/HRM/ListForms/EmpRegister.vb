Public Class EmpRegister

    Dim i As Integer = 0
    Dim EmpIn As Integer = 0
    Dim EmpOut As Integer = 0

    Private Sub EmpRegister_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load

        Me.EmpRegisterTableAdapter.Fill(Me.myDataSet.EmpRegister)
        Me.EmployeeTableAdapter.Fill(Me.myDataSet.Employee)

        For Each eRows As MainDataSet.EmpRegisterRow In Me.myDataSet.EmpRegister.Rows
            Call FillGrid(eRows)
        Next

        Me.ClockInTextBox.Text = "Ready"
        Me.ClockInTextBox.Focus()

    End Sub

    Private Sub FillGrid(ByVal rRow As MainDataSet.EmpRegisterRow)

        'Me.EmployeeDataGridView.Rows.Clear()
        Me.EmployeeDataGridView.Rows.Add()

        Me.EmployeeDataGridView(Me.dgvRegID.DisplayIndex, i).Value = rRow.RegisteredID

        'Dim eRow As MainDataSet.EmployeeRow = Me.myDataSet.Employee.Select("EmpCode = " & rRow.EmpCode).GetValue(0)
        Dim eRow As MainDataSet.EmployeeRow = Me.myDataSet.Employee.FindByEmployeeID(rRow.EmpID)

        If Not eRow.IsFirstNameNull Then Me.EmployeeDataGridView(Me.dgvFirstName.DisplayIndex, i).Value = eRow.FirstName
        If Not eRow.IsSurnameNull Then Me.EmployeeDataGridView(Me.dgvSurname.DisplayIndex, i).Value = eRow.Surname
        If Not eRow.IsEmpNoNull Then Me.EmployeeDataGridView(Me.dgvEmpNo.DisplayIndex, i).Value = eRow.EmpNo

        Me.EmployeeDataGridView(Me.dgvEmpCode.DisplayIndex, i).Value = rRow.EmpCode
        Me.EmployeeDataGridView(Me.dgvClockTime.DisplayIndex, i).Value = rRow.ClockTime
        Me.EmployeeDataGridView(Me.dgvInOut.DisplayIndex, i).Value = rRow.InOut

        If rRow.InOut Then EmpIn += 1
        If Not rRow.InOut Then EmpOut += 1

        i += 1

        InLabel.Text = EmpIn
        OutLabel.Text = EmpOut

    End Sub

    Private Sub Button4_Click(sender As System.Object, e As System.EventArgs)

        For Each eRows As MainDataSet.EmpRegisterRow In Me.myDataSet.EmpRegister.Rows
            Call FillGrid(eRows)
        Next

    End Sub

    Private Sub ClockInTextBox_Leave(sender As Object, e As System.EventArgs) Handles ClockInTextBox.Leave

        Dim EmpCode As String = Me.ClockInTextBox.Text

        Dim rowsAffected As Integer = 0
        Dim rRow As MainDataSet.EmpRegisterRow
        rRow = Me.myDataSet.EmpRegister.NewEmpRegisterRow


        Dim rdRow As MainDataSet.EmpRegisterRow = Me.myDataSet.EmpRegister.Select("EmpCode LIKE '" & EmpCode & "'", "ClockTime DESC").GetValue(0)

        With rRow
            .EmpID = rdRow.EmpID
            .EmpCode = Me.ClockInTextBox.Text
            .ClockTime = Date.Now()
            If rdRow.InOut Then .InOut = False Else .InOut = True
            .LastUpdated = Date.Now()
        End With

        Me.myDataSet.EmpRegister.AddEmpRegisterRow(rRow)
        rowsAffected = Me.EmpRegisterTableAdapter.Update(Me.myDataSet.EmpRegister)

        Me.EmployeeDataGridView.Rows.Add()
        Me.EmployeeDataGridView(Me.dgvRegID.DisplayIndex, i).Value = rRow.RegisteredID

        'Dim eRow As MainDataSet.EmployeeRow = Me.myDataSet.Employee.Select("EmpCode = " & rRow.EmpCode).GetValue(0)
        Dim eRow As MainDataSet.EmployeeRow = Me.myDataSet.Employee.FindByEmployeeID(rRow.EmpID)

        If Not eRow.IsFirstNameNull Then
            Me.EmployeeDataGridView(Me.dgvFirstName.DisplayIndex, i).Value = eRow.FirstName
            Me.NameTextBox.Text = eRow.FirstName
        End If
        If Not eRow.IsSurnameNull Then
            Me.EmployeeDataGridView(Me.dgvSurname.DisplayIndex, i).Value = eRow.Surname
            Me.NameTextBox.AppendText(" " & eRow.Surname)
        End If
        If Not eRow.IsEmpNoNull Then
            Me.EmployeeDataGridView(Me.dgvEmpNo.DisplayIndex, i).Value = eRow.EmpNo
        End If

        Me.TimeLabel.Text = Date.Now()

        Me.EmployeeDataGridView(Me.dgvEmpCode.DisplayIndex, i).Value = rRow.EmpCode
        Me.EmployeeDataGridView(Me.dgvClockTime.DisplayIndex, i).Value = rRow.ClockTime
        Me.EmployeeDataGridView(Me.dgvInOut.DisplayIndex, i).Value = rRow.InOut

        If rRow.InOut Then
            EmpIn += 1
            EmpOut -= 1
        End If
        If Not rRow.InOut Then
            EmpIn -= 1
            EmpOut += 1
        End If

        i += 1

        InLabel.Text = EmpIn
        OutLabel.Text = EmpOut

    End Sub

    Private Sub ClockInTextBox_TextChanged(sender As System.Object, e As System.EventArgs) Handles ClockInTextBox.TextChanged

        Dim f As Array

        f = Me.myDataSet.Employee.Select("EmpCode LIKE '" & Me.ClockInTextBox.Text & "'")
        If f.Length > 0 Then
            Me.NameTextBox.Focus()
            Me.ClockInTextBox.Text = ""
            Me.ClockInTextBox.Focus()
        End If

    End Sub

    'Private Sub ComboBox_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) Handles EmployeeComboBox.SelectedIndexChanged

    '    Dim dated As Date = Me.DateTimePicker.Value
    '    Dim empID As Integer = Me.EmployeeComboBox.SelectedValue

    '    Me.EmployeeDataGridView.Rows.Clear()
    '    Me.EmployeeDataGridView.Rows.Add()

    '    Me.EmployeeDataGridView(Me.dgvRegID.DisplayIndex, i).Value = rRow.RegisteredID

    '    'Dim eRow As MainDataSet.EmployeeRow = Me.myDataSet.Employee.Select("EmpCode = " & rRow.EmpCode).GetValue(0)
    '    Dim eRow As MainDataSet.EmployeeRow = Me.myDataSet.Employee.FindByEmployeeID(rRow.EmpID)

    '    If Not eRow.IsFirstNameNull Then Me.EmployeeDataGridView(Me.dgvFirstName.DisplayIndex, i).Value = eRow.FirstName
    '    If Not eRow.IsSurnameNull Then Me.EmployeeDataGridView(Me.dgvSurname.DisplayIndex, i).Value = eRow.Surname
    '    If Not eRow.IsEmpNoNull Then Me.EmployeeDataGridView(Me.dgvEmpNo.DisplayIndex, i).Value = eRow.EmpNo

    '    Me.EmployeeDataGridView(Me.dgvEmpCode.DisplayIndex, i).Value = rRow.EmpCode
    '    Me.EmployeeDataGridView(Me.dgvClockTime.DisplayIndex, i).Value = rRow.ClockTime
    '    Me.EmployeeDataGridView(Me.dgvInOut.DisplayIndex, i).Value = rRow.InOut

    'End Sub

    Private Sub DateTimePicker_ValueChanged(sender As System.Object, e As System.EventArgs) Handles DateTimePicker.ValueChanged

    End Sub

End Class