Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Imports System.Text.RegularExpressions
'Imports Microsoft.Office.Interop
Imports Microsoft.VisualBasic.Strings

Public Class PaySlipItemsList


    'Copy times 
    Dim nCopy As Integer = 1
    'number of Start Page 
    Dim sPage As Integer = 1
    'number of End Page 
    Dim ePage As Integer = 3
    'printer name 
    Dim PrinterName As String = ""
    Dim PrintSet As Boolean = False
    Dim SaveSet As Boolean = False
    Dim destinationPath As String = Environment.SpecialFolder.Desktop

    Private _employeeID As Integer = 0

#Region "PropertySettings"

    Public Property DataSource() As MainDataSet
        Get
            Return MyDataSet
        End Get
        Set(ByVal value As MainDataSet)
            MyDataSet = value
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

#End Region

    Private Sub PaySlipItemsList_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
        EmployeeID = 0
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub PayslipItemsList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.CalendarYearTableAdapter.Fill(Me.MyDataSet.CalendarYear)
        Me.CalendarDayTableAdapter.Fill(Me.MyDataSet.CalendarDay)
        Me.CalendarMonthTableAdapter.Fill(Me.MyDataSet.CalendarMonth)
        Me.ConstantTableAdapter.Fill(Me.MyDataSet.Constant)
        Me.PayrollReturnsTableAdapter.Fill(Me.MyDataSet.PayrollReturns)


        Me.EmployeeBindingSource.Filter = "isEmployee = True"

        'load the necessary TableAdapters 
        Me.TitleTableAdapter.Fill(Me.MyDataSet.Title)
        Me.CompanyInfoTableAdapter.Fill(Me.MyDataSet.CompanyInfo)
        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)
        Me.PayrollMonthTableAdapter.Fill(Me.MyDataSet.PayrollMonth)
        Me.PayrollYearTableAdapter.Fill(Me.MyDataSet.PayrollYear)

        If _employeeID > 0 Then

            'fill tableadapter 
            Me.PayslipItemsBindingSource.Filter = "EmployeeID =" & _employeeID.ToString()
            Me.PayslipItemsTableAdapter.Fill(Me.MyDataSet.PayslipItems)

        Else
            Me.PayslipItemsBindingSource.RemoveFilter()
            Me.PayslipItemsTableAdapter.Fill(Me.MyDataSet.PayslipItems)
        End If


    End Sub

    Private Sub AddButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddButton.Click

        CopyPayslip = False
        MyEmployeeID = 0
        Call AddPayslipItems()
        Call RefreshPayslipItemsList()

    End Sub

    Private Sub EditButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditButton.Click

        CopyPayslip = False

        If Me.PayslipItemsDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else

            Dim MyID As Integer = Me.PayslipItemsDataGridView.CurrentRow.Cells(0).Value
            Call EditPayslipItems(MyID)

        End If


    End Sub

    Private Sub CloneButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloneButton.Click

        CopyPayslip = False

        If Me.PayslipItemsDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else

            Dim MyID As Integer = Me.PayslipItemsDataGridView.CurrentRow.Cells(0).Value
            Call ClonePayslipItems(MyID)

        End If

    End Sub

    Private Sub DeleteButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DeleteButton.Click

        CopyPayslip = False

        If Me.PayslipItemsDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else

            Dim MyID As Integer = Me.PayslipItemsDataGridView.CurrentRow.Cells(0).Value
            Call DeletePayslipItems(MyID)
            Call RefreshPayslipItemsList()

        End If

    End Sub

    Private Sub PayslipItemsDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles PayslipItemsDataGridView.CellContentClick


    End Sub

    Private Sub PayslipItemsDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles PayslipItemsDataGridView.DataError
        MainMDI.StatusLabel.Text = "Data is missing in the list!"
    End Sub

    Private Sub PrintButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PrintButton.Click

        Me.PayslipItemsDataGridView.Focus()

        If Me.PayslipItemsDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else

            Call PrintSetting()

            If PrintSet = True Then 'print settings is True i.e OK

                MainMDI.StatusLabel.Text = "Printing ..."
                Me.Cursor = Cursors.WaitCursor
                Dim count As Integer = 0
                Dim rwCount As Integer = Me.PayslipItemsDataGridView.RowCount
                Dim i As Integer = 0
                If Me.MultipleCheckBox.Checked = True Then
                    Do While i < rwCount
                        If Me.PayslipItemsDataGridView(Me.dgridSelect.DisplayIndex, i).Value = True Then
                            Dim MyID As Integer = Me.PayslipItemsDataGridView(Me.dgridSipID.DisplayIndex, i).Value
                            'Instantiate the Report
                            Dim cryRpt As New crPayslipMultiple
                            'Set the Report Document Datasource 
                            cryRpt.SetDataSource(Me.MyDataSet)
                            cryRpt.SetParameterValue("SlipID", MyID)

                            cryRpt.PrintOptions.PrinterName = PrinterName
                            cryRpt.PrintToPrinter(nCopy, False, sPage, ePage)

                            count += 1
                        End If
                        i += 1
                    Loop

                    If count > 0 Then
                        MainMDI.StatusLabel.Text = "Print Successful"
                    Else
                        System.Console.Beep()
                        MainMDI.StatusLabel.Text = "No Payslip(s) selected"
                    End If
                Else

                    Dim MyID As Integer = Me.PayslipItemsDataGridView.CurrentRow.Cells(Me.dgridSipID.DisplayIndex).Value
                    'Instantiate the Report
                    Dim cryRpt As New crPayslipMultiple
                    'Set the Report Document Datasource 
                    cryRpt.SetDataSource(Me.MyDataSet)
                    cryRpt.SetParameterValue("SlipID", MyID)

                    cryRpt.PrintOptions.PrinterName = PrinterName
                    cryRpt.PrintToPrinter(nCopy, False, sPage, ePage)
                    MainMDI.StatusLabel.Text = "Print Successful"

                End If
            End If
        End If

        Me.Cursor = Cursors.Default

    End Sub

    Private Sub PreviewButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PreviewButton.Click

        Me.PayslipItemsDataGridView.Focus()

        If Me.PayslipItemsDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else
            Dim MyID As Integer = Me.PayslipItemsDataGridView.CurrentRow.Cells(Me.dgridSipID.DisplayIndex).Value

            frmSlipMultiple.Close()

            rptSlipID = MyID

            ''call the form with the report
            Call OpenChildForm(frmSlipMultiple)

            MainMDI.StatusLabel.Text = "Successful"

        End If

    End Sub

    Private Sub pdfButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles pdfButton.Click

        Me.PayslipItemsDataGridView.Focus()

        If Me.PayslipItemsDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else


            Call SaveSettings()

            If SaveSet = True Then 'Save settings is True i.e OK

                MainMDI.StatusLabel.Text = "Exporting ..."
                Me.Cursor = Cursors.WaitCursor

                Dim count As Integer = 0
                Dim rwCount As Integer = Me.PayslipItemsDataGridView.RowCount
                Dim i As Integer = 0
                If Me.MultipleCheckBox.Checked = True Then
                    Do While i < rwCount
                        If Me.PayslipItemsDataGridView(Me.dgridSelect.DisplayIndex, i).Value = True Then
                            Dim MyID As Integer = Me.PayslipItemsDataGridView(Me.dgridSipID.DisplayIndex, i).Value
                            Dim EmpID As Integer = Me.PayslipItemsDataGridView(Me.dgridEmployeeID.DisplayIndex, i).Value

                            Dim MyNam As String = ""
                            MainMDI.EmployeeTableAdapter.Fill(MainMDI.MyDataSet.Employee)
                            Dim myRow As MainDataSet.EmployeeRow = MainMDI.MyDataSet.Employee.FindByEmployeeID(EmpID)

                            If Not myRow Is Nothing Then
                                Dim FNm As String = ""
                                Dim SNm As String = ""
                                If myRow.IsFirstNameNull = False Then FNm = myRow.FirstName
                                If myRow.IsSurnameNull = False Then SNm = myRow.Surname
                                MyNam = SNm & " " & FNm
                            End If

                            'Instantiate the Report
                            Dim cryRpt As New crPayslipMultiple
                            'Set the Report Document Datasource 
                            cryRpt.SetDataSource(Me.MyDataSet)
                            cryRpt.SetParameterValue("SlipID", MyID)

                            cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, destinationPath & "\" & MyNam & " (" & MyID & ")" & ".pdf")

                            count += 1
                        End If
                        i += 1
                    Loop

                    If count > 0 Then
                        MainMDI.StatusLabel.Text = "Export Successful"
                    Else
                        System.Console.Beep()
                        MainMDI.StatusLabel.Text = "No Payslip(s) selected"
                    End If
                Else

                    Dim MyID As Integer = Me.PayslipItemsDataGridView.CurrentRow.Cells(Me.dgridSipID.DisplayIndex).Value
                    Dim EmpID As Integer = Me.PayslipItemsDataGridView.CurrentRow.Cells(Me.dgridEmployeeID.DisplayIndex).Value

                    Dim MyNam As String = ""
                    MainMDI.EmployeeTableAdapter.Fill(MainMDI.MyDataSet.Employee)
                    Dim myRow As MainDataSet.EmployeeRow = MainMDI.MyDataSet.Employee.FindByEmployeeID(EmpID)

                    If Not myRow Is Nothing Then
                        Dim FNm As String = ""
                        Dim SNm As String = ""
                        If myRow.IsFirstNameNull = False Then FNm = myRow.FirstName
                        If myRow.IsSurnameNull = False Then SNm = myRow.Surname
                        MyNam = SNm & " " & FNm
                    End If

                    'Instantiate the Report
                    Dim cryRpt As New crPayslipMultiple
                    'Set the Report Document Datasource 
                    cryRpt.SetDataSource(Me.MyDataSet)
                    cryRpt.SetParameterValue("SlipID", MyID)

                    cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, destinationPath & "\" & MyNam & " (" & MyID & ")" & ".pdf")

                    MainMDI.StatusLabel.Text = "Export Successful"

                End If


            End If

        End If

        Me.Cursor = Cursors.Default

    End Sub

    Private Sub ExcelButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ExcelButton.Click

        Me.PayslipItemsDataGridView.Focus()

        If Me.PayslipItemsDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else


            Call SaveSettings()

            If SaveSet = True Then 'Save settings is True i.e OK

                MainMDI.StatusLabel.Text = "Exporting ..."
                Me.Cursor = Cursors.WaitCursor

                Dim count As Integer = 0
                Dim rwCount As Integer = Me.PayslipItemsDataGridView.RowCount
                Dim i As Integer = 0
                If Me.MultipleCheckBox.Checked = True Then
                    Do While i < rwCount
                        If Me.PayslipItemsDataGridView(Me.dgridSelect.DisplayIndex, i).Value = True Then
                            Dim MyID As Integer = Me.PayslipItemsDataGridView(Me.dgridSipID.DisplayIndex, i).Value
                            Dim EmpID As Integer = Me.PayslipItemsDataGridView(Me.dgridEmployeeID.DisplayIndex, i).Value

                            Dim MyNam As String = ""
                            MainMDI.EmployeeTableAdapter.Fill(MainMDI.MyDataSet.Employee)
                            Dim myRow As MainDataSet.EmployeeRow = MainMDI.MyDataSet.Employee.FindByEmployeeID(EmpID)

                            If Not myRow Is Nothing Then
                                Dim FNm As String = ""
                                Dim SNm As String = ""
                                If myRow.IsFirstNameNull = False Then FNm = myRow.FirstName
                                If myRow.IsSurnameNull = False Then SNm = myRow.Surname
                                MyNam = SNm & " " & FNm
                            End If

                            'Instantiate the Report
                            Dim cryRpt As New crPayslipMultiple
                            'Set the Report Document Datasource 
                            cryRpt.SetDataSource(Me.MyDataSet)
                            cryRpt.SetParameterValue("SlipID", MyID)

                            cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.Excel, destinationPath & "\" & MyNam & " (" & MyID & ")" & ".pdf")

                            count += 1
                        End If
                        i += 1
                    Loop

                    If count > 0 Then
                        MainMDI.StatusLabel.Text = "Export Successful"
                    Else
                        System.Console.Beep()
                        MainMDI.StatusLabel.Text = "No Payslip(s) selected"
                    End If
                Else

                    Dim MyID As Integer = Me.PayslipItemsDataGridView.CurrentRow.Cells(Me.dgridSipID.DisplayIndex).Value
                    Dim EmpID As Integer = Me.PayslipItemsDataGridView.CurrentRow.Cells(Me.dgridEmployeeID.DisplayIndex).Value
                    Dim MyNam As String = ""
                    MainMDI.EmployeeTableAdapter.Fill(MainMDI.MyDataSet.Employee)
                    Dim myRow As MainDataSet.EmployeeRow = MainMDI.MyDataSet.Employee.FindByEmployeeID(EmpID)

                    If Not myRow Is Nothing Then
                        Dim FNm As String = ""
                        Dim SNm As String = ""
                        If myRow.IsFirstNameNull = False Then FNm = myRow.FirstName
                        If myRow.IsSurnameNull = False Then SNm = myRow.Surname
                        MyNam = SNm & " " & FNm
                    End If

                    'Instantiate the Report
                    Dim cryRpt As New crPayslipMultiple
                    'Set the Report Document Datasource 
                    cryRpt.SetDataSource(Me.MyDataSet)
                    cryRpt.SetParameterValue("SlipID", MyID)

                    cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.Excel, destinationPath & "\" & MyNam & " (" & MyID & ")" & ".xls")

                    MainMDI.StatusLabel.Text = "Export Successful"

                End If

            End If

        End If

        Me.Cursor = Cursors.Default

    End Sub

    Dim allAttachments As ArrayList
    Dim toAddress As String
    Dim fromAddress As String
    Dim emailSubject As String
    Dim emailBody As String
    Dim attachedFile As String
    Dim attach As String = ""

    Private Sub EmailPDFButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EmailPDFButton.Click

        Me.PayslipItemsDataGridView.Focus()

        If Me.PayslipItemsDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else

            fromAddress = ""

            'select all the records in the table and 
            Me.CompanyInfoTableAdapter.Fill(Me.MyDataSet.CompanyInfo)
            Dim myRw As MainDataSet.CompanyInfoRow = Me.MyDataSet.CompanyInfo.FindByCompanyID(1)
            If Not myRw Is Nothing Then
                fromAddress = myRw.EmailAddress
            End If

            Call SaveSettings()

            If SaveSet = True Then 'Save settings is True i.e OK

                attach = ""
                toAddress = ""

                MainMDI.StatusLabel.Text = "Exporting ..."
                Me.Cursor = Cursors.WaitCursor

                Dim count As Integer = 0
                Dim rwCount As Integer = Me.PayslipItemsDataGridView.RowCount
                Dim i As Integer = 0
                If Me.MultipleCheckBox.Checked = True Then
                    Do While i < rwCount
                        attach = ""
                        toAddress = ""
                        If Me.PayslipItemsDataGridView(Me.dgridSelect.DisplayIndex, i).Value = True Then
                            Dim MyID As Integer = Me.PayslipItemsDataGridView(Me.dgridSipID.DisplayIndex, i).Value
                            Dim EmpID As Integer = Me.PayslipItemsDataGridView(Me.dgridEmployeeID.DisplayIndex, i).Value
                            Dim MyNam As String = ""
                            MainMDI.EmployeeTableAdapter.Fill(MainMDI.MyDataSet.Employee)
                            Dim myRow As MainDataSet.EmployeeRow = MainMDI.MyDataSet.Employee.FindByEmployeeID(EmpID)

                            If Not myRow Is Nothing Then
                                Dim FNm As String = ""
                                Dim SNm As String = ""
                                If myRow.IsFirstNameNull = False Then FNm = myRow.FirstName
                                If myRow.IsSurnameNull = False Then SNm = myRow.Surname
                                If myRow.IsEmailNull = False Then toAddress = myRow.Email
                                MyNam = SNm & " " & FNm
                            End If

                            'Instantiate the Report
                            Dim cryRpt As New crPayslipMultiple
                            'Set the Report Document Datasource 
                            cryRpt.SetDataSource(Me.MyDataSet)
                            cryRpt.SetParameterValue("SlipID", MyID)

                            cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, destinationPath & "\" & MyNam & " (" & MyID & ")" & ".pdf")
                            attach = destinationPath & "\" & MyNam & " (" & MyID & ")" & ".pdf"

                            'call procedure to send the mail
                            Call EmailSending(toAddress, attach)

                            count += 1
                        End If
                        i += 1
                    Loop

                    If count > 0 Then
                        MainMDI.StatusLabel.Text = "Export Successful"
                    Else
                        System.Console.Beep()
                        MainMDI.StatusLabel.Text = "No Payslip(s) selected"
                    End If
                Else

                    Dim MyID As Integer = Me.PayslipItemsDataGridView.CurrentRow.Cells(Me.dgridSipID.DisplayIndex).Value
                    Dim EmpID As Integer = Me.PayslipItemsDataGridView.CurrentRow.Cells(Me.dgridEmployeeID.DisplayIndex).Value

                    Dim MyNam As String = ""
                    MainMDI.EmployeeTableAdapter.Fill(MainMDI.MyDataSet.Employee)
                    Dim myRow As MainDataSet.EmployeeRow
                    myRow = MainMDI.MyDataSet.Employee.FindByEmployeeID(EmpID)

                    If Not myRow Is Nothing Then
                        Dim FNm As String = ""
                        Dim SNm As String = ""
                        If myRow.IsFirstNameNull = False Then FNm = myRow.FirstName
                        If myRow.IsSurnameNull = False Then SNm = myRow.Surname
                        If myRow.IsEmailNull = False Then toAddress = myRow.Email
                        MyNam = SNm & " " & FNm
                    End If

                    'Instantiate the Report
                    Dim cryRpt As New crPayslipMultiple
                    'Set the Report Document Datasource 
                    cryRpt.SetDataSource(Me.MyDataSet)
                    cryRpt.SetParameterValue("SlipID", MyID)

                    cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, destinationPath & "\" & MyNam & " (" & MyID & ")" & ".pdf")
                    attach = destinationPath & "\" & MyNam & " (" & MyID & ")" & ".pdf"

                    'call procedure to send the mail
                    Call EmailSending(toAddress, attach)

                    MainMDI.StatusLabel.Text = "Emailing Successful"

                End If


            End If

        End If

        Me.Cursor = Cursors.Default

    End Sub


#Region "Email Procedures"

    Private Sub EmailSending(ByVal toAddrss As String, ByVal attach As String)

        'Reset Variables
        toAddress = ""
        emailSubject = ""
        emailBody = ""
        attachedFile = ""
        Dim i As Integer = 0

        toAddress = toAddrss
        emailSubject = "Payslip"
        emailBody = "Payslip attached"
        attachedFile = attach
        'declare the textbox variables, replace , with ; for email separation
        '************************************************************

        'MsgBox("toaddress " + toAddress)

        ' check for missing form fields

        ' check for a missing sender email address
        '************************************************************
        If (String.IsNullOrEmpty(fromAddress)) Then
            MessageBox.Show("Missing sender address.", "Email Error")
            Return
        Else
            'check if sender address is valid
            '************************************************************
            Dim testAddress As Boolean = ValidateEmailAddress(fromAddress)
            If (testAddress = False) Then
                MessageBox.Show("Invalid sender email address: " + fromAddress, "Email Error")
                Return
            End If
        End If

        ' check for a missing subject line
        '************************************************************
        If (String.IsNullOrEmpty(emailSubject)) Then
            MessageBox.Show("Missing subject line.", "Email Error")
            Return
        End If

        ' check for a missing email message
        '************************************************************
        If (String.IsNullOrEmpty(emailBody)) Then
            MessageBox.Show("Missing message.", "Email Error")
            Return
        End If

        'check if attachments are fine
        '************************************************************
        If attachedFile IsNot "" Then

            Dim attachArray() As String = attachedFile.Split(";")

            'populate the attachments list
            allAttachments = New ArrayList()
            For i = 0 To attachArray.Length - 1
                Dim eachAttach As String = attachArray(i).ToString().Trim()
                'if attachment exists, add it to array
                If (String.IsNullOrEmpty(eachAttach) = False) Then
                    allAttachments.Add(eachAttach)
                End If
            Next i

        End If

        ' check for a missing recipient email address
        '************************************************************
        If (String.IsNullOrEmpty(toAddress)) Then
            MessageBox.Show("Missing recipient address.", "Email Error")
            Return
        Else

            'if addresses are provided put them in string array, split them at ;
            '************************************************************
            Dim toArray() As String = toAddress.Split(";")

            For i = 0 To toArray.Length - 1
                Dim eachTo As String = toArray(i).ToString().Trim()
                'MsgBox("eachto " + eachTo)
                'check that email provided is not null
                '***************************************************************
                If (String.IsNullOrEmpty(eachTo) = False) Then
                    'check that email provided is valid 
                    '***************************************************************
                    Dim testAddress As Boolean = ValidateEmailAddress(eachTo)
                    If (testAddress = False) Then
                        MessageBox.Show("Invalid recipient email address: " + eachTo, "Email Error")
                        Return
                    Else

                        'everything is fine if you reach here, therefore send email
                        Call NowSend(fromAddress, eachTo, emailSubject, emailBody, allAttachments)

                        'allTo = New ArrayList()
                        'if address is valid, populate the recipient arraylist
                        '***************************************************************
                        'allTo.Add(eachTo)
                    End If

                End If

            Next i

        End If

    End Sub

    Public Sub NowSend(ByVal fromaddress As String, ByVal emailsubject As String, ByVal emailbody As String, ByVal toaddress As String, ByVal allAttachments As ArrayList)

        'all checks have been done, now create the email class to start sending
        '************************************************************
        Dim em As New SendClass.Email
        'send the variables one by one, by email addresses in the array
        ' For Each emailaddress As String In allTo

        'check it this emai has attachment to add, otherwise attachment is nothing
        Dim txtMsg As String = ""
        If (allAttachments.Count = 0) Then
            allAttachments = Nothing
            txtMsg = "out"
        End If

        'MsgBox("emailaddress " + toaddress)

        'provide the EmailSender module with the variables
        Dim result = em.SendEmail(fromaddress, toaddress, emailsubject, emailbody, allAttachments)

        'confirms to user that the email was sent
        MainMDI.StatusLabel.Text = (result + " with" + txtMsg + " an attachment")
        'MessageBox.Show(result + " with" + txtMsg + " an attachment")
        'ProgressBar.Maximum = allTo.Count

        ''the attempt has been made to send email, therefore add details to the database
        'Call NewEmail()

    End Sub

    ''' <summary>
    ''' Confirm that an email address is valid
    ''' in format
    ''' </summary>
    ''' <param name="emailAddress">Full email address to validate</param>
    ''' <returns>True if email address is valid</returns>
    Public Shared Function ValidateEmailAddress(ByVal emailAddress As String) As Boolean

        Try

            Dim TextToValidate As String = emailAddress
            Dim expression As New Regex("\w+@[a-zA-Z_]+?\.[a-zA-Z]{2,3}")

            ' test email address with expression
            If (expression.IsMatch(TextToValidate)) Then
                ' is valid email address
                Return True
            Else
                ' is not valid email address
                Return False
            End If

        Catch ex As Exception

            Throw ex

        End Try

    End Function

#End Region


    Private Sub PrintSetting()

        Me.PrintDialog1.Reset()
        Me.PrintDialog1.Dispose()
        Me.PrintDocument1.Dispose()

        'Reset Variables
        nCopy = 1
        sPage = 1
        ePage = 3
        PrinterName = ""
        PrintSet = False

        'Open the PrintDialog 
        Me.PrintDialog1.Document = Me.PrintDocument1
        Dim dr As DialogResult = Me.PrintDialog1.ShowDialog()

        If dr = Windows.Forms.DialogResult.OK Then

            'Get the Copy times 
            nCopy = Me.PrintDocument1.PrinterSettings.Copies
            'Get the number of Start Page 
            sPage = Me.PrintDocument1.PrinterSettings.FromPage
            'Get the number of End Page 
            ePage = Me.PrintDocument1.PrinterSettings.ToPage
            'Get the printer name 
            PrinterName = Me.PrintDocument1.PrinterSettings.PrinterName


            PrintSet = True 'The user sets the printdialog

        Else
            PrintSet = False 'The user cancelled the printdialog
        End If

    End Sub

    Private Sub SaveSettings()

        Dim dialog As New FolderBrowserDialog

        dialog.Description = "Select or create a new destination folder where the files will be exported to:"
        dialog.RootFolder = Environment.SpecialFolder.Desktop

        Dim result As DialogResult = dialog.ShowDialog()

        If result = Windows.Forms.DialogResult.OK Then

            destinationPath = dialog.SelectedPath
            SaveSet = True

        Else
            SaveSet = False
            Dim result2 As DialogResult = MessageBox.Show("You did not select a destination folder for exporting the files," & vbCr & _
            "Your files will not be exported" & vbCr & vbCr & _
            "Would you like to select Export destination?", "No Export Destination", MessageBoxButtons.OKCancel, MessageBoxIcon.Information)
            If result2 = Windows.Forms.DialogResult.OK Then
                dialog.ShowDialog()
            Else
                Exit Sub
            End If
        End If

    End Sub

    Private Sub MultipleCheckBox_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MultipleCheckBox.CheckedChanged
        If Me.MultipleCheckBox.Checked = True Then
            Me.dgridSelect.Visible = True
        Else
            Me.dgridSelect.Visible = False
        End If
    End Sub

End Class
