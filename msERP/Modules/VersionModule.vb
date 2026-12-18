Module VersionModule

    Public appSet As Boolean = False

    Public myVersion As String = "Corporate"
    Public PropertyLimited As Boolean = False
    Public myCustomerLimit As Integer = 5
    Public mySupplierLimit As Integer = 0
    Public myItemsLimit As Integer = 0
    Public myEmployeeLimit As Integer = 1
    Public myPayslipLimit As Integer = 2

    Public appAccounts As Boolean = False
    Public appPayroll As Boolean = False
    Public appInventory As Boolean = False
    Public appHR As Boolean = False
    Public appCRM As Boolean = False


    Public Function CheckEmployeeNo() As Boolean

        Dim isLimit As Boolean = False

        If myVersion <> "Corporate" Then

            If GetEmployeeNo() >= myEmployeeLimit Then
                isLimit = True
                MainMDI.StatusLabel.ForeColor = Color.Red
                MainMDI.StatusLabel.Text = "You have reached maximum number of Employees (" & myEmployeeLimit & ") for the " & myVersion & " Version"

                Dim result As DialogResult = MessageBox.Show("You have reached maximum number of Employees (" & myEmployeeLimit & ") for the " & myVersion & " Version! " & _
                                                             "Please get the Full Version", "Employee Limit", MessageBoxButtons.OKCancel, MessageBoxIcon.Information)
                If result = DialogResult.OK Then
                    Try
                        Process.Start("http://mambosoftware.com/products")
                    Catch ex As Exception
                        MsgBox("This Process encountered an Error! " & "(" & ex.Message & ")", MsgBoxStyle.Exclamation, "Error!")
                    End Try
                End If

            Else
                MainMDI.StatusLabel.ForeColor = Color.Black
                MainMDI.StatusLabel.Text = "Ready"
            End If

        End If

        Return isLimit

    End Function

    Public Function CheckPayslipNo() As Boolean

        Dim isLimit As Boolean = False

        If myVersion <> "Corporate" Then

            If GetPayslipNo() >= myPayslipLimit Then
                isLimit = True
                MainMDI.StatusLabel.ForeColor = Color.Red
                MainMDI.StatusLabel.Text = "You have reached maximum number of Payslips (" & myPayslipLimit & ") for the " & myVersion & " Version"

                Dim result As DialogResult = MessageBox.Show("You have reached maximum number of Payslips (" & myPayslipLimit & ") for the " & myVersion & " Version! " & _
                                                             "Please get the Full Version", "Payslip Limit", MessageBoxButtons.OKCancel, MessageBoxIcon.Information)
                If result = DialogResult.OK Then
                    Try
                        Process.Start("http://mambosoftware.com/products")
                    Catch ex As Exception
                        MsgBox("This Process encountered an Error! " & "(" & ex.Message & ")", MsgBoxStyle.Exclamation, "Error!")
                    End Try
                End If

            Else
                MainMDI.StatusLabel.ForeColor = Color.Black
                MainMDI.StatusLabel.Text = "Ready"
            End If

        End If

        Return isLimit

    End Function


    Public Function CheckCustomerNo() As Boolean

        Dim isLimit As Boolean = False

        If myVersion <> "Corporate" Then

            If GetCustomerNo() >= myCustomerLimit Then
                isLimit = True
                MainMDI.StatusLabel.ForeColor = Color.Red
                MainMDI.StatusLabel.Text = "You have reached maximum number of Customers (" & myCustomerLimit & ") for the " & myVersion & " Version"

                Dim result As DialogResult = MessageBox.Show("You have reached maximum number of Customers (" & myCustomerLimit & ") for the " & myVersion & " Version! " & _
                                                             "Please get the Full Version", "Customer Limit", MessageBoxButtons.OKCancel, MessageBoxIcon.Information)
                If result = DialogResult.OK Then
                    Try
                        Process.Start("http://mambosoftware.com/products")
                    Catch ex As Exception
                        MsgBox("This Process encountered an Error! " & "(" & ex.Message & ")", MsgBoxStyle.Exclamation, "Error!")
                    End Try
                End If
            Else
                MainMDI.StatusLabel.ForeColor = Color.Black
                MainMDI.StatusLabel.Text = "Ready"
            End If

        End If

        Return isLimit

    End Function

    Public Function CheckSupplierNo() As Boolean

        Dim isLimit As Boolean = False

        If myVersion <> "Corporate" Then

            If GetSupplierNo() >= mySupplierLimit Then
                isLimit = True
                MainMDI.StatusLabel.ForeColor = Color.Red
                MainMDI.StatusLabel.Text = "You have reached maximum number of Suppliers (" & mySupplierLimit & ") for the " & myVersion & " Version"

                Dim result As DialogResult = MessageBox.Show("You have reached maximum number of Suppliers (" & mySupplierLimit & ") for the " & myVersion & " Version! " & _
                                                             "Please get the Full Version", "Supplier Limit", MessageBoxButtons.OKCancel, MessageBoxIcon.Information)
                If result = DialogResult.OK Then
                    Try
                        Process.Start("http://mambosoftware.com/products")
                    Catch ex As Exception
                        MsgBox("This Process encountered an Error! " & "(" & ex.Message & ")", MsgBoxStyle.Exclamation, "Error!")
                    End Try
                End If
            Else
                MainMDI.StatusLabel.ForeColor = Color.Black
                MainMDI.StatusLabel.Text = "Ready"
            End If

        End If

        Return isLimit

    End Function

    Public Function CheckItemsNo() As Boolean

        Dim isLimit As Boolean = False

        If myVersion <> "Corporate" Then

            If GetItemsNo() >= myItemsLimit Then
                isLimit = True
                MainMDI.StatusLabel.ForeColor = Color.Red
                MainMDI.StatusLabel.Text = "You have reached maximum number of Items (" & myItemsLimit & ") for the " & myVersion & " Version"

                Dim result As DialogResult = MessageBox.Show("You have reached maximum number of Items (" & myItemsLimit & ") for the " & myVersion & " Version! " & _
                                                             "Please get the Full Version", "Items Limit", MessageBoxButtons.OKCancel, MessageBoxIcon.Information)
                If result = DialogResult.OK Then
                    Try
                        Process.Start("http://mambosoftware.com/products")
                    Catch ex As Exception
                        MsgBox("This Process encountered an Error! " & "(" & ex.Message & ")", MsgBoxStyle.Exclamation, "Error!")
                    End Try
                End If
            Else
                MainMDI.StatusLabel.ForeColor = Color.Black
                MainMDI.StatusLabel.Text = "Ready"
            End If

        End If

        Return isLimit

    End Function


    Public Function GetEmployeeNo() As Integer

        MainMDI.EmployeeTableAdapter.Fill(MainMDI.MyDataSet.Employee)
        Dim myArray As Array
        myArray = MainMDI.MyDataSet.Employee.Select("isEmployee = True")
        Return myArray.Length

    End Function

    Public Function GetPayslipNo() As Integer

        MainMDI.PayslipItemsTableAdapter.Fill(MainMDI.MyDataSet.PayslipItems)
        Return MainMDI.MyDataSet.PayslipItems.Rows.Count

    End Function


    Public Function GetCustomerNo() As Integer

        MainMDI.CustomerTableAdapter.Fill(MainMDI.MyDataSet.Customer)
        Return MainMDI.MyDataSet.Customer.Rows.Count

    End Function

    Public Function GetSupplierNo() As Integer

        MainMDI.EmployeeTableAdapter.Fill(MainMDI.MyDataSet.Employee)
        Return MainMDI.MyDataSet.Employee.Rows.Count

    End Function

    Public Function GetItemsNo() As Integer

        MainMDI.ItemsTableAdapter.Fill(MainMDI.MyDataSet.Items)
        Return MainMDI.MyDataSet.Items.Rows.Count

    End Function


    Public Sub SaveVersion()

        With My.Settings

            .myVersion = myVersion
            .myEmployeeLimit = myEmployeeLimit
            .myCustomerLimit = myCustomerLimit
            .myItemsLimit = myItemsLimit

            .Save()

        End With

    End Sub


End Module
