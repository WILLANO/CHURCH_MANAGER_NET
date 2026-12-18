Imports System.Net.Mail
Imports System.Net
Imports System.Text
Imports System.Data.OleDb

Public Class MemberList

    Dim dCustomerID As Integer = 0
    Dim dTitleID As Integer = 0
    Dim dAcID As Integer = 0

    Private Sub CustomerList_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready"

    End Sub
    Public TenantRecSelectStr As String = ""

    Private Sub GetSerialNo()

        Dim i As Integer = 0
        Dim count As Integer = 0
        Dim rws As Integer = Me.CustomerDataGridView.RowCount
        Do While i < rws
            count += 1
            Me.CustomerDataGridView(Me.dgvSerialNo.DisplayIndex, i).Value = count
            i += 1
        Loop
        Me.TotalTextBox.Text = count
    End Sub

    Private Sub GridStyles()

        CustomerDataGridView.EnableHeadersVisualStyles = False
        CustomerDataGridView.ColumnHeadersHeight = 40
        ' Set the header height

        ' Customize the header style
        With CustomerDataGridView.ColumnHeadersDefaultCellStyle
            .BackColor = Color.MediumSeaGreen
            .ForeColor = Color.White  ' Optional: To ensure text is readable
            .Font = New Font("Segoe UI", 10, FontStyle.Bold) ' Optional: Adjust font style
            .Alignment = DataGridViewContentAlignment.MiddleLeft ' Center-align header text
        End With
        ' Set the style for the grid contents
        With CustomerDataGridView.DefaultCellStyle
            .Font = New Font("Segoe UI", 9, FontStyle.Regular) ' Font size and style
            .ForeColor = Color.Black   ' Cell text color
            .BackColor = Color.White       ' Optional: Ensure background color is set if needed
        End With

        CustomerDataGridView.RowTemplate.Height = 25

    End Sub

    Private Sub CustomerList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'MyDataSet.MemberType' table. You can move, or remove it, as needed.
        Me.MemberTypeTableAdapter.Fill(Me.MyDataSet.MemberType)

        '   Me.MemberTypeTableAdapter.DataSource = myGetData("SELECT * FROM MemberType")

        Me.CustomerBindingSource.Filter = "isMember = True"
        Me.CustomerBindingSource.Sort = "FirstName ASC"
        Me.dCustomerID = Me.dgvCustomerID.DisplayIndex
        Me.dTitleID = Me.CustomerDataGridTitleID.DisplayIndex
        Me.dAcID = Me.CustomerDataGridAcRecievableID.DisplayIndex

        Me.AccountsTableAdapter.Fill(Me.MyDataSet.Accounts)
        Me.TitleTableAdapter.Fill(Me.MyDataSet.Title)
        ' Me.CustomerTableAdapter.Fill(Me.MyDataSet.Customer)
        Me.SearchCriteriaComboBox.SelectedIndex = 0

        Me.CustomerBindingSource.DataSource = myGetData("SELECT * FROM Customer" & TenantRecSelectStr)

        Call GetSerialNo()

        Call GridStyles()

    End Sub

    Private Sub AddButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddButton.Click

        Call AddMember()
        Call RefreshMemberList()

    End Sub

    Private Sub EditButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditButton.Click

        If Me.CustomerDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else

            Dim MyID As Integer = Me.CustomerDataGridView.CurrentRow.Cells(dCustomerID).Value
            Dim MyTitleID As Integer = Me.CustomerDataGridView.CurrentRow.Cells(dTitleID).Value
            Dim MyActID As Integer = Me.CustomerDataGridView.CurrentRow.Cells(dAcID).Value

            Call EditMember(MyID, MyTitleID, MyActID)
            Call RefreshMemberList()

        End If

    End Sub

    Private Sub CloneButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloneButton.Click

        If Me.CustomerDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else

            Dim MyID As Integer = Me.CustomerDataGridView.CurrentRow.Cells(dCustomerID).Value
            Dim MyTitleID As Integer = Me.CustomerDataGridView.CurrentRow.Cells(dTitleID).Value
            Dim MyActID As Integer = Me.CustomerDataGridView.CurrentRow.Cells(dAcID).Value

            Call CloneMember(MyID, MyTitleID, MyActID)
            Call RefreshMemberList()

        End If

    End Sub

    Private Sub DeleteProc()

        If Me.CustomerDataGridView.RowCount = 0 Then
            NoRecordMessage()
        Else

            Dim MyID As Integer = Me.CustomerDataGridView.CurrentRow.Cells(Me.dgvCustomerID.DisplayIndex).Value
            Dim MyIDNam As String = Me.dgvCustomerID.DataPropertyName

            Dim dlg As DialogResult = _
               MessageBox.Show("This record will be deleted with all its dependant records! Do you want to continue?", _
                               "Confirm Delete", MessageBoxButtons.OKCancel, MessageBoxIcon.Information, _
                               MessageBoxDefaultButton.Button1)
            If dlg = DialogResult.OK Then



                Dim BSQuery As String = ""
                Dim PLQuery As String = ""
                Dim bsCount As Integer = 0
                Dim plCount As Integer = 0
                'Count in BS and JournalEither 'Check if this item has any existing transactions
                BSQuery = "SELECT Count(*) AS RowCount FROM Journal WHERE TableID = 1 And CustomerID = " & MyID
                bsCount = RecordCount(BSQuery, "RowCount")
                PLQuery = "SELECT Count(*) AS RowCount FROM ActPosting WHERE TableID = 1 and NameID = " & MyID
                plCount = RecordCount(PLQuery, "RowCount")

                If bsCount > 0 Or plCount > 0 Then
                    MessageBox.Show("Sorry, this Member cannot be deleted because is has existing transactions", _
        "Transactions Exist", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Exit Sub

                End If


                Call MyDelete(MyDataSet.Customer.TableName, MyID, MyIDNam)
                Call RefreshMemberList()

            End If

        End If

    End Sub

    Private Sub DeleteButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DeleteButton.Click

        If Me.CustomerDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else

            Dim MyID As Integer = Me.CustomerDataGridView.CurrentRow.Cells(0).Value

            ' Call DeleteMember(MyID)
            Call DeleteProc()
            Call RefreshMemberList()

        End If

    End Sub


    Private Sub ManageButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ManageButton.Click

        If Me.CustomerDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else

            Dim MyID As Integer = Me.CustomerDataGridView.CurrentRow.Cells(0).Value
            Dim myAcID As Integer = 0

            If Me.CustomerDataGridView.CurrentRow.Cells(dAcID).Value.ToString() <> "" Then

                myAcID = Me.CustomerDataGridView.CurrentRow.Cells(dAcID).Value

            End If

            Call ManageMember(MyID, myAcID)
            Call RefreshMemberList()

        End If

    End Sub

    Private Sub CustomerDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles CustomerDataGridView.CellContentClick

    End Sub

    Private Sub CustomerDataGridView_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles CustomerDataGridView.CellDoubleClick

        If Me.CustomerDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else

            Dim MyID As Integer = Me.CustomerDataGridView.CurrentRow.Cells(dCustomerID).Value
            Dim MyTitleID As Integer = Me.CustomerDataGridView.CurrentRow.Cells(dTitleID).Value
            Dim MyActID As Integer = Me.CustomerDataGridView.CurrentRow.Cells(dAcID).Value

            Call EditMember(MyID, MyTitleID, MyActID)

        End If

    End Sub

    Private Sub CustomerDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles CustomerDataGridView.DataError
        'MainMDI.StatusLabel.Text = "Data is missing in the list!"
    End Sub

    Private Sub NotesButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        If Me.CustomerDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else

            Dim MyID As Integer = Me.CustomerDataGridView.CurrentRow.Cells(Me.dgvCustomerID.DisplayIndex).Value

            MemberNotesList.Close()

            With MemberNotesList

                .CustomerNoteBindingSource.Filter = "CustomerID = " & MyID
                .MemberID = MyID

            End With

            Call OpenChildForm(MemberNotesList)

        End If

    End Sub



    Private Sub SendButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SendButton.Click


        If Me.CustomerDataGridView.RowCount = 0 Then
            Call NoRecordMessage()

        Else
            MyStartDate = DateAdd(DateInterval.Year, -1, Date.Now()).Date 'Statement StartDate
            MyEndDate = Date.Today() 'Statement EndDate
            Dim MemberID As Integer = Me.CustomerDataGridView.CurrentRow.Cells(Me.dgvCustomerID.DisplayIndex).Value
            Dim RecepientName As String = _
                Me.CustomerDataGridView.CurrentRow.Cells(Me.dgvFirstName.DisplayIndex).Value & " " & _
                Me.CustomerDataGridView.CurrentRow.Cells(Me.dgvSurname.DisplayIndex).Value 'eg, FirstName Surname
            Dim myCoFolder As String = AppPath & "CoInfo\"
            If Not IO.Directory.Exists(myCoFolder) Then IO.Directory.CreateDirectory(myCoFolder)
            Dim Statement As String = myCoFolder & RecepientName & "_" & Date.Now().ToString("ddMMyy_hhmmss") & ".pdf"
            If Me.CustomerDataGridView.CurrentRow.Cells(Me.dgvEmail.DisplayIndex).Value = Nothing Then
                MessageBox.Show("The Member's email is not supplied!")
                Exit Sub
            End If

            If IsDBNull(Me.CustomerDataGridView.CurrentRow.Cells(Me.dgvEmail.DisplayIndex).Value) Then
                MessageBox.Show("The Member's email is not supplied!")
                Exit Sub
            End If

            Dim MemberEmail As String = Me.CustomerDataGridView.CurrentRow.Cells(Me.dgvEmail.DisplayIndex).Value

            'Test a valid email
            'Call the test email function
            If Not ValidateEmailAddress(MemberEmail) Then
                MessageBox.Show("The Member's email is invalid!")
                Exit Sub
            End If
            'create the pdf of the statement

            'Call adapters

            Me.JournalTableAdapter.Fill(Me.MyDataSet.Journal)
            Me.TransTypeTableAdapter.Fill(Me.MyDataSet.TransType)
            Me.CustomerTableAdapter.Fill(Me.MyDataSet.Customer)
            Me.CompanyInfoTableAdapter.Fill(Me.MyDataSet.CompanyInfo)
            Me.AccountsTableAdapter.Fill(Me.MyDataSet.Accounts)
            Me.ActPostingTableAdapter.Fill(Me.MyDataSet.ActPosting)

            Dim cryRpt As New crCustomerStatement
            'Set the Report Document Datasource using the assigned Dataset
            cryRpt.SetDataSource(Me.MyDataSet)
            'Set the report parameters to the report Document
            cryRpt.SetParameterValue("CustomerID", MemberID)
            cryRpt.SetParameterValue("StartDate", MyStartDate)
            cryRpt.SetParameterValue("EndDate", MyEndDate)
            cryRpt.SetParameterValue("CheckApproval", CoApproveTransactions)

            cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, Statement)

            'Set the parameter fields collection into the ReportViewer
            ' Me.crViewer.ParameterFieldInfo = cryRpt.ParameterFields
            'Set the CrystalReportViewer ReportSource as the report Document
            If cryRpt.HasRecords = True Then

                'Exit Sub
            Else
                MessageBox.Show("The Selected Memeber has no transactions!")
                Exit Sub
            End If

            'attach to email

            Dim copyTo As String = String.Empty 'separate with commas if multiple
            Dim bccTo As String = String.Empty 'separate with commas if multiple
            Dim Subject As String = "Members' Statement" 'String.Empty
            Dim Salutation As String = "Dear " ', Hello, etc

            Dim str As String = "C:\Users\WillianM\OneDrive\Desktop\SentMails\TithesReport.pdf"
            Statement = str
            System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3
            Dim smtpClient As New SmtpClient("mail.ruralmosaic.or.ke", 465) ' Or try port 465
            smtpClient.Credentials = New NetworkCredential("williamm@ruralmosaic.or.ke", "Jalambwe2022")
            smtpClient.EnableSsl = True ' Use SSL or TLS as required

            Dim mail As New MailMessage()
            mail.From = New MailAddress("williamm@ruralmosaic.or.ke")
            mail.To.Add("willmuh@yahoo.com")
            mail.Subject = "Test Email"
            mail.Body = "This is a test email."

            Try
                smtpClient.Send(mail)
                Console.WriteLine("Email sent successfully.")
            Catch ex As Exception
                Console.WriteLine("Error sending email: " & ex.Message)
            End Try

            Dim Message As String = _
                "Please find attached your statement for the period " & MyStartDate & " to " & MyEndDate & "." & vbCr & _
                "Thank you for supporting Nairobi South SDA Church." & vbCr 'separate with commas if multiple

            Dim em As New EmailClass
            If em.SendEmail(MemberID, _
                         MemberEmail, copyTo, bccTo, _
                         Subject, _
                         Salutation & RecepientName & "," & vbCrLf & _
                         Message & vbCrLf, _
                               Statement, _
                         True, 2, False, False, False, 1, False, 0) = 1 Then
                MainMDI.StatusLabel.Text = "Email Sent"
                If IO.File.Exists(Statement) Then IO.File.Delete(Statement)

            Else
                MainMDI.StatusLabel.Text = "Email Failed!"
            End If

            'delete the file after sending the email


        End If
    End Sub

    Private Sub NewContributionsButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles NewContributionsButton.Click

    End Sub

    Private Sub SendSMSButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SendSMSButton.Click

    End Sub
    Dim FrmShown As Boolean = False
    Dim FrmClosing As Boolean = False

    Private Sub MemberList_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown
        FrmShown = True
        Call GetSerialNo()
        Me.NameTextBox.Visible = False
        Me.OtherTextBox.Text = "Search MemberName"
        Me.OtherTextBox.Visible = True

    End Sub

    Private Sub SearchCriteriaComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SearchCriteriaComboBox.SelectedIndexChanged
        If FrmShown Then
            Dim SrchField As String = ""
            Call GetSerialNo()
            If Me.SearchCriteriaComboBox.SelectedIndex > -1 Then
                Me.OtherTextBox.BringToFront()
                Me.NameTextBox.SendToBack()

                Select Case Me.SearchCriteriaComboBox.SelectedIndex

                    Case 0 'Surname
                        SrchField = "Search MemberName"
                    Case 1 'FirstName
                        SrchField = "Search MemberNo"
                    Case 2 'MiddleName
                        SrchField = "Search FirstName"
                    Case 3 'CompanyName
                        SrchField = "Search SurName"
                    Case 4 'LegalName
                        SrchField = "Search Mobile"
                End Select

                Me.NameTextBox.Visible = False
                Me.OtherTextBox.Visible = True
                Me.OtherTextBox.Text = SrchField

            Else

            End If
        End If

    End Sub

    Private Sub OtherTextBox_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles OtherTextBox.Click
        If FrmShown Then
            Me.OtherTextBox.Visible = False
            Me.NameTextBox.BringToFront()
            Me.NameTextBox.Visible = True
            Me.OtherTextBox.SendToBack()
            Me.NameTextBox.Focus()
            Cursor = Cursors.Default

        Else
            Me.OtherTextBox.Visible = True
            Me.NameTextBox.SendToBack()
            Me.NameTextBox.Visible = False
            Me.OtherTextBox.BringToFront()
        End If
    End Sub

    Private Sub OtherTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles OtherTextBox.Leave

    End Sub

    Private Sub OtherTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OtherTextBox.TextChanged

    End Sub


    Private Sub NameTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles NameTextBox.TextChanged

        If FrmShown Then
            Dim SrchField As String = ""

            If Me.SearchCriteriaComboBox.SelectedIndex > -1 Then
                Select Case Me.SearchCriteriaComboBox.SelectedIndex

                    Case 0 'Surname
                        SrchField = "CustomerDetails"
                    Case 1 'FirstName
                        SrchField = "RefNo"
                    Case 2 'MiddleName
                        SrchField = "FirstName"
                    Case 3 'CompanyName
                        SrchField = "Surname"
                    Case 4 'LegalName
                        SrchField = "Tel"
                End Select
            Else

            End If

            If Me.NameTextBox.Text <> "" And SrchField <> "" Then

                If Me.ActiveRadioButton.Checked Then
                    Me.CustomerBindingSource.Filter = SrchField & " LIKE '%" & Me.NameTextBox.Text & "%'" & "And CustomerID > 0"
                Else
                    Me.CustomerBindingSource.Filter = SrchField & " LIKE '%" & Me.NameTextBox.Text & "%'" & "And CustomerID > 0"
                End If
                '  Me.CustomerBindingSource.Filter = SrchField & " LIKE '%" & Me.NameTextBox.Text & "%'"
            Else

                'Added to reset
                Me.OtherTextBox.Visible = True
                Me.NameTextBox.SendToBack()
                Me.NameTextBox.Visible = False
                Me.OtherTextBox.BringToFront()

                Dim msField As String = ""

                Dim mySearch As Integer = Me.SearchCriteriaComboBox.SelectedIndex

                Me.OtherTextBox.BringToFront()
                Me.NameTextBox.SendToBack()
                Me.NameTextBox.Visible = False
                Me.OtherTextBox.Visible = True

                Select Case mySearch

                    Case 0 'Surname
                        msField = "Search MemberName"
                    Case 1 'FirstName
                        msField = "Search MemberNo"
                    Case 2 'MiddleName
                        msField = "Search FirstName"
                    Case 3 'CompanyName
                        msField = "Search Surname"
                    Case 4 'LegalName
                        msField = "Search MobileNo"
                End Select


                Me.OtherTextBox.Text = msField

                If Me.ActiveRadioButton.Checked Then
                    Me.CustomerBindingSource.RemoveFilter()
                    Me.CustomerBindingSource.Filter = "CustomerID > 0"
                    Me.CustomerBindingSource.DataSource = myGetData("SELECT * FROM Customer" & TenantRecSelectStr)
                Else
                    Me.CustomerBindingSource.RemoveFilter()
                    Me.CustomerBindingSource.Filter = "CustomerID >0"
                    Me.CustomerBindingSource.DataSource = myGetData("SELECT * FROM Customer" & TenantRecSelectStr)
                End If

            End If

            Call GetSerialNo()
        End If

    End Sub

    Private Sub TithesButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TithesButton.Click

        If Me.CustomerDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else

            Dim MyID As Integer = Me.CustomerDataGridView.CurrentRow.Cells(dCustomerID).Value
            Dim MyTitleID As Integer = Me.CustomerDataGridView.CurrentRow.Cells(dTitleID).Value
            Dim MyActID As Integer = Me.CustomerDataGridView.CurrentRow.Cells(dAcID).Value

            Dim frm As New PropertyUsers
            frm.CustomerID = MyID
            frm.ShowDialog()
        End If


        '   Call OpenChildForm(TithesData)
    End Sub

    Private Sub UpdateMobileButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UpdateMobileButton.Click

        Dim result As DialogResult = MessageBox.Show(
     "This will update phone numbers in the Customer table." & Environment.NewLine &
     "Numbers starting with 0 will be converted to +254 format." & Environment.NewLine &
     "Numbers already starting with + will be skipped." & Environment.NewLine & Environment.NewLine &
     "Do you want to continue?",
     "Confirm Phone Number Update",
     MessageBoxButtons.YesNo,
     MessageBoxIcon.Question)

        If result = DialogResult.Yes Then
            UpdatePhoneNumbersDetailed()
        End If

    End Sub


    Private Sub UpdatePhoneNumbersDetailed()
        Dim updatedCount As Integer = 0
        Dim errorCount As Integer = 0
        Dim skippedCount As Integer = 0
        Dim connString As String = GetConString()

        Try
            Using conn As New OleDbConnection(connString)
                conn.Open()

                ' Get all customers
                Dim selectQuery As String = "SELECT CustomerID, Tel FROM Customer WHERE Tel IS NOT NULL AND Tel <> ''"
                Dim updateQuery As String = "UPDATE Customer SET Tel = @NewTel WHERE CustomerID = @CustomerID"

                Using selectCmd As New OleDbCommand(selectQuery, conn)
                    Using reader As OleDbDataReader = selectCmd.ExecuteReader()
                        While reader.Read()
                            Try
                                Dim customerID As Integer = Convert.ToInt32(reader("CustomerID"))
                                Dim currentTel As String = reader("Tel").ToString().Trim()

                                ' Skip conditions
                                If String.IsNullOrEmpty(currentTel) Then
                                    skippedCount += 1
                                    Continue While
                                End If

                                If currentTel.StartsWith("+") Then
                                    skippedCount += 1
                                    Continue While
                                End If

                                ' Clean the number - remove all non-digit characters
                                Dim cleanTel As String = ""
                                For Each c As Char In currentTel
                                    If Char.IsDigit(c) Then
                                        cleanTel &= c
                                    End If
                                Next

                                ' Validate and transform
                                Dim newTel As String = TransformPhoneNumber(cleanTel)

                                If String.IsNullOrEmpty(newTel) Then
                                    skippedCount += 1
                                    Continue While
                                End If

                                ' Update the record
                                Using updateCmd As New OleDbCommand(updateQuery, conn)
                                    updateCmd.Parameters.AddWithValue("@NewTel", newTel)
                                    updateCmd.Parameters.AddWithValue("@CustomerID", customerID)

                                    Dim rowsAffected As Integer = updateCmd.ExecuteNonQuery()
                                    If rowsAffected > 0 Then
                                        updatedCount += 1
                                    Else
                                        errorCount += 1
                                    End If
                                End Using

                            Catch ex As Exception
                                errorCount += 1
                                Debug.WriteLine("Error processing CustomerID " & reader("CustomerID").ToString() & ": " & ex.Message)
                            End Try
                        End While
                    End Using
                End Using

            End Using

            ' Show detailed results
            ShowUpdateResults(updatedCount, skippedCount, errorCount)

        Catch ex As Exception
            MessageBox.Show("Critical error during phone number update: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Function TransformPhoneNumber(ByVal cleanTel As String) As String
        If String.IsNullOrEmpty(cleanTel) Then Return ""

        ' Check if it starts with 0 and has reasonable length (Kenyan mobile numbers)
        If cleanTel.StartsWith("0") AndAlso cleanTel.Length = 10 Then
            Return "+254" & cleanTel.Substring(1)
        ElseIf cleanTel.StartsWith("0") AndAlso cleanTel.Length > 10 Then
            ' Might have extra digits, take first 10 digits
            Return "+254" & cleanTel.Substring(1, 9)
        ElseIf cleanTel.StartsWith("254") AndAlso cleanTel.Length = 12 Then
            Return "+" & cleanTel
        ElseIf cleanTel.StartsWith("254") AndAlso cleanTel.Length > 12 Then
            ' Might have extra digits, take first 12 digits
            Return "+" & cleanTel.Substring(0, 12)
        ElseIf cleanTel.Length = 9 AndAlso Not cleanTel.StartsWith("0") Then
            ' Missing prefix, assume it's Kenyan mobile
            Return "+254" & cleanTel
        Else
            ' Doesn't match expected patterns
            Return ""
        End If
    End Function

    Private Sub ShowUpdateResults(ByVal updated As Integer, ByVal skipped As Integer, ByVal errors As Integer)
        Dim message As New StringBuilder()
        message.AppendLine("PHONE NUMBER UPDATE RESULTS")
        message.AppendLine("============================")
        message.AppendLine("Successfully updated: " & updated.ToString())
        message.AppendLine("Skipped (already formatted/invalid): " & skipped.ToString())
        message.AppendLine("Errors encountered: " & errors.ToString())
        message.AppendLine("")
        message.AppendLine("Total records processed: " & (updated + skipped + errors).ToString())

        MessageBox.Show(message.ToString(), "Update Complete", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub
End Class