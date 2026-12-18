Public Class ComboForm

    Dim f As New FillClass
    Dim CustomerID As Integer = 0
    Dim EmployeeID As Integer = 0
    Dim myComboTableName As String = ""

    Private Sub ComboForm_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load

        Call FillCombo()


    End Sub

    Private Sub Button1_Click(sender As System.Object, e As System.EventArgs) Handles Button1.Click

        Call FillCombo()

    End Sub

    Private Sub FillCombo()
        f.FillCombo(Me.myComboBox, "Customer", "CustomerID", CustomerID, "FirstName, MiddleName, Surname", "", False, True)
        f.FillCombo(Me.myComboBox, "Employee", "EmployeeID", EmployeeID, "Surname, FirstName", "isEmployee = True", False, True)
        f.FillCombo(Me.myComboBox, "Employee", "EmployeeID", EmployeeID, "Surname, FirstName", "isSupplier = True", False, True)

    End Sub

    Private Sub myComboBox_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) Handles myComboBox.SelectedIndexChanged

        If Me.myComboBox.SelectedIndex > -1 Then

            myComboTableName = f.SelectedTable(Me.myComboBox)
            CustomerID = f.SelectedID(Me.myComboBox)
            EmployeeID = f.SelectedID(Me.myComboBox)

            'Me.TextBox1.Text = CustomerID & " " & myComboTableName
        End If

    End Sub



End Class