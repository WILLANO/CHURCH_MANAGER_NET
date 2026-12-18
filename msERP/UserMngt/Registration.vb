Imports System.Data
Imports System.Data.SqlClient

Public Class Registration

    Dim price As Double = 0 ' this prices should be gotten from the website when registration occurs

    Dim xrate As Double = 1
    Dim discount As Double = 0
    Dim term As Double = 1
    Dim finalPrice As Double = 0
    Dim duePrice As Double = 0
    Dim verRate As Double = 0
    Dim curr As String = ""
    Dim valid As String = ""

    Dim cancelBtncclicked As Boolean = False

    Private Sub Registration_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.UserPaymentTableAdapter.Fill(Me.MainDataSet.UserPayment)

        ' instalDrive = "C:"
        price = 180000
        Me.ListPriceTextBox.Text = price.ToString("#,###.00")
        Me.finalPriceLabel.Text = "0.00"

        Me.UserRegistrationTableAdapter.Fill(Me.MainDataSet.UserRegistration)
        Me.UserSellerTableAdapter.Fill(Me.MainDataSet.UserSeller)
        Me.RoleTableAdapter.Fill(Me.MainDataSet.Role)

        'AddHandler S1TextBox.TextChanged, AddressOf btn_Click
        'AddHandler S2TextBox.TextChanged, AddressOf btn_Click
        'AddHandler S3TextBox.TextChanged, AddressOf btn_Click

        Me.Size = New Size(435, 435)

        Me.VendorGroupBox.Size = New Size(395, 330)
        Me.RegSuccessGroupBox.Size = New Size(395, 330)
        Me.BuyGroupBox.Size = New Size(395, 330)
        Me.ResultGroupBox.Size = New Size(395, 330)
        Me.RegisterGroupBox.Size = New Size(395, 330)
        Me.PayOptionGroupBox.Size = New Size(395, 330)
        Me.SubmitCodeGroupBox.Size = New Size(395, 330)
        Me.endGroupBox.Size = New Size(395, 330)
        Me.ActivateNowGroupBox.Size = New Size(395, 330)
        Me.ResultWebBrowser.Size = New Size(370, 300)
        Me.payPanel.Size = New Size(315, 305)

        Me.VendorGroupBox.Location = New Point(12, 12)
        Me.ResultWebBrowser.Location = New Point(12, 12)
        Me.RegisterGroupBox.Location = New Point(12, 12)
        Me.RegSuccessGroupBox.Location = New Point(12, 12)
        Me.PayOptionGroupBox.Location = New Point(12, 12)
        Me.SubmitCodeGroupBox.Location = New Point(12, 12)
        Me.BuyGroupBox.Location = New Point(12, 12)
        Me.endGroupBox.Location = New Point(12, 12)
        Me.ActivateNowGroupBox.Location = New Point(12, 12)
        Me.ResultGroupBox.Location = New Point(12, 12)
        Me.payPanel.Location = New Point(9, 13)

        Me.backButton.Enabled = False
        Me.LaterButton.Enabled = False
        Me.CancelBtn.Enabled = True
        Me.NextButton.Enabled = False


    End Sub

    Private Sub Registration_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown

        If Me.RegisterGroupBox.Visible = True Then

            If Me.FirstNameTextBox.Text <> "" And _
                    Me.SurnameTextBox.Text <> "" And _
                    Me.EmailTextBox.Text <> "" And _
                    Me.POBoxTextBox.Text <> "" And _
                    Me.PostalCodeTextBox.Text <> "" And _
                    Me.TownTextBox.Text <> "" Then
                Me.NextButton.Enabled = True
            Else
                Me.NextButton.Enabled = False
            End If

        End If

    End Sub

    Private Sub Registration_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        If Me.RegisterGroupBox.Visible = True Then
            If isReg = False And cancelBtncclicked = False Then
                MessageBox.Show("Registration was not completed! " & vbCrLf & _
                                "The system will close down!", "Registration", MessageBoxButtons.OK)
                cancelBtncclicked = True
                Global.System.Windows.Forms.Application.Exit()
            Else
                Call RegStatus()
            End If
        End If

    End Sub

    'Private Sub S1TextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles S1TextBox.TextChanged

    '    If Me.S1TextBox.Text.Length = 5 And _
    '    Me.S2TextBox.Text.Length = 5 And _
    '    Me.S3TextBox.Text.Length = 5 And _
    '    Me.S4TextBox.Text.Length = 5 Then
    '        Me.NextButton.Enabled = True
    '    Else
    '        Me.NextButton.Enabled = False
    '    End If

    'End Sub

    'Private Sub S2TextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles S2TextBox.TextChanged

    '    If Me.S1TextBox.Text.Length = 5 And _
    '            Me.S2TextBox.Text.Length = 5 And _
    '            Me.S3TextBox.Text.Length = 5 And _
    '            Me.S4TextBox.Text.Length = 5 Then
    '        Me.NextButton.Enabled = True
    '    Else
    '        Me.NextButton.Enabled = False
    '    End If

    'End Sub

    'Private Sub S3TextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles S3TextBox.TextChanged

    '    If Me.S1TextBox.Text.Length = 5 And _
    '            Me.S2TextBox.Text.Length = 5 And _
    '            Me.S3TextBox.Text.Length = 5 And _
    '            Me.S4TextBox.Text.Length = 5 Then
    '        Me.NextButton.Enabled = True
    '    Else
    '        Me.NextButton.Enabled = False
    '    End If

    'End Sub

    'Private Sub S4TextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles S4TextBox.TextChanged

    '    If Me.S1TextBox.Text.Length = 5 And _
    '            Me.S2TextBox.Text.Length = 5 And _
    '            Me.S3TextBox.Text.Length = 5 And _
    '            Me.S4TextBox.Text.Length = 5 Then
    '        Me.NextButton.Enabled = True
    '    Else
    '        Me.NextButton.Enabled = False
    '    End If

    'End Sub

    'declare the class to use

    ''' <summary>
    ''' tracks which button was clicked and executes the request
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub btn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) _
    Handles NextButton.Click, backButton.Click, CancelBtn.Click, LaterButton.Click

        'MessageBox.Show(GetProcessorIdAndMacAddress(), "processor info")

        Dim g As New GroupBox
        g.Size = New Size(350, 320)

        Select Case CType(sender.Name, String)


            Case "NextButton"

                'MsgBox(Me.CompanyNameTextBox.Text & Me.CountryTextBox.Text & Me.ProductName)

                If Me.VendorGroupBox.Visible = True Then

                    g = Me.VendorGroupBox

                    'send info to website
                    Dim vendorStr As String = FindVendor()
                    Dim vendor() As String

                    If vendorStr = "||||||||||" Then

                        'If String.IsNullOrEmpty(vendorStr) Then
                        Me.sorryLabel.Visible = True
                        Me.findLabel.Visible = True
                        Me.vendor2LinkLabel.Visible = True
                        Me.phoneLabel.Visible = True

                        isVendor = False

                    Else

                        Me.sorryLabel.Visible = False
                        Me.findLabel.Visible = False
                        Me.vendor2LinkLabel.Visible = False
                        Me.phoneLabel.Visible = False
                        vendor = vendorStr.Split("|")

                        Try

                            'save the vendor information so it will be available in Help menu
                            Dim userRow As MainDataSet.UserSellerRow
                            userRow = MainDataSet.UserSeller.NewUserSellerRow()

                            With userRow
                                .AgentCode = sell
                                .TradeName = vendor(0)
                                .FirstName = vendor(1)
                                .Surname = vendor(2)
                                .Title = vendor(3)
                                .Designation = vendor(4)
                                .Telephone2 = vendor(5)
                                .Building = vendor(6)
                                .Street = vendor(7)
                                .POBox = vendor(8)
                                .PostalCode = vendor(9)
                                .Town = vendor(10)
                                .Email = vendor(11)
                                .Website = vendor(12)
                                .AgentRegion = vendor(13)
                                .Country = vendor(14)

                                'inform the user of the dealer contacts
                                MessageBox.Show("Your dealer and support contact will be:" & vbCr & vbCr & _
                "Dealer Name" & vbTab & ": " & .TradeName & " (" & .AgentRegion & " Region)" & vbCr & _
                "Dealer Code" & vbTab & ": " & .AgentCode & "(Main Phone)" & vbCr & _
                "Contact Name" & vbTab & ": " & .Title & " " & .FirstName & " " & .Surname & " (" & .Designation & ")" & vbCr & _
                "Telephone" & vbTab & ": +" & .AgentCode & "/ +" & .Telephone2 & vbCr & _
                "Location" & vbTab & vbTab & ": " & .Building & ", " & .Street & vbCr & _
                "P O Box" & vbTab & vbTab & ": " & .POBox & " - " & .PostalCode & vbCr & _
                "Town" & vbTab & vbTab & ": " & .Town & vbCr & _
                "Email Address" & vbTab & ": " & .Email & vbCr & _
                "Website" & vbTab & vbTab & ": " & .Website & vbCr & vbCr & _
                "This information will be available in Help > Support Line menu", _
                "Support Centre Details", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly, False)

                            End With

                            MainDataSet.UserSeller.AddUserSellerRow(userRow)

                            Dim rowsAffected As Integer = 0
                            rowsAffected = Me.UserSellerTableAdapter.Update(Me.MainDataSet.UserSeller)
                            If rowsAffected > 0 Then
                                Me.StatusLabel.Text = "Dealer contact successfully updated"
                                isVendor = True
                            Else
                                Me.StatusLabel.Text = "Problem updating Dealer contact"
                            End If

                        Catch ex As Exception
                            MessageBox.Show("Problem updating Dealer contacts: " & ex.Message)
                        End Try

                        g.Visible = False
                        g = Me.RegisterGroupBox
                        g.Visible = True

                        Me.backButton.Enabled = True
                        Me.NextButton.Enabled = True
                        Me.NextButton.Text = "Next"

                        'g.Visible = False

                        'check if the user is already registered
                        If isReg = False Then
                            g = Me.RegisterGroupBox
                        Else 'if yes skip registration and open PayOption
                            If isPaid = False Then
                                Me.payPanel.Visible = True
                            Else 'if already paid open the Activation page
                                Me.payPanel.Visible = False
                            End If
                            g = Me.PayOptionGroupBox
                            g.Visible = True
                        End If

                    End If

                ElseIf Me.RegisterGroupBox.Visible = True Then
                    g = Me.RegisterGroupBox

                    Call CompInfo()
                    GetProcessorIdAndMacAddress()
                    'Dim s = Me.CompanyNameTextBox.Text
                    Call SaveRegistration()

                    'send info to website
                    If RegToWebsite() <> "success" Then

                        MessageBox.Show("Sorry, the information could not be passed to our website, " & vbCrLf & _
                                        "Please check your Internet connection and try again", "Registration Failure", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1)

                        isReg = False

                    Else

                        isReg = True

                        Me.NextButton.Text = "Buy Now"
                        Me.backButton.Enabled = True
                        Me.LaterButton.Visible = True
                        Me.LaterButton.Enabled = True
                        Me.LaterButton.Text = "Buy Later"
                        Me.backButton.Enabled = False
                        Me.CancelBtn.Enabled = False

                        g.Visible = False
                        g = Me.RegSuccessGroupBox
                        g.Visible = True
                        g.Size = New Size(350, 320)

                    End If

                ElseIf Me.RegSuccessGroupBox.Visible = True Then

                    'isReg = True

                    g = Me.RegSuccessGroupBox

                    Me.NextButton.Text = "Next"
                    Me.NextButton.Visible = True
                    Me.backButton.Enabled = True
                    Me.LaterButton.Visible = True
                    Me.LaterButton.Enabled = True
                    Me.LaterButton.Text = "Buy Later"
                    Me.backButton.Enabled = False
                    Me.CancelBtn.Enabled = False

                    g.Visible = False
                    Me.payPanel.Visible = False 'hide the panel if this is a first time registration

                    If isPaid = False Then
                        Me.payPanel.Visible = True
                    Else
                        Me.payPanel.Visible = False
                    End If

                    '    g = Me.PayOptionGroupBox
                    '    g.Visible = True


                    '    'skipped
                    'ElseIf Me.PayOptionGroupBox.Visible = True Then

                    '    g = Me.PayOptionGroupBox

                    '    'ActivationSite = "http://www.MamboSoftware.com/Payroll/payoption.php"
                    '    'ActivationSite = "http://localhost/myWebs/MamboSoftware/Payroll/payoption.php"

                    '    If Me.PayMethodComboBox.SelectedIndex = 0 Then 'PayPal, Go to website
                    '        System.Diagnostics.Process.Start(ActivationSite)
                    '    End If

                    '    Dim result As DialogResult = _
                    '    MessageBox.Show("Please complete the payment and get the transaction code before returning here" & vbCr & vbCr & _
                    '    "Have you completed the payment and got the transaction code?", "Complete payment", _
                    '    MessageBoxButtons.YesNo, MessageBoxIcon.Information)
                    '    If result = Windows.Forms.DialogResult.Yes Then

                    '        Me.CancelBtn.Enabled = False
                    '        Me.LaterButton.Enabled = True
                    '        Me.LaterButton.Visible = True
                    '        Me.LaterButton.Text = "Buy Later"
                    '        Me.backButton.Size = New Size(80, 23)
                    '        Me.backButton.Text = "< Pay Option"
                    '        Me.backButton.Enabled = True
                    '        Me.NextButton.Text = "Next >"
                    '        Me.NextButton.Enabled = True

                    '        g.Visible = False
                    '        g = Me.SubmitCodeGroupBox
                    '        g.Visible = True

                    '    End If

                ElseIf Me.SubmitCodeGroupBox.Visible = True Then

                    g = Me.SubmitCodeGroupBox

                    If Me.LicenseYesRadioButton.Checked Then

                        Me.SubmitCodeGroupBox.Visible = False
                        isPaid = True
                        Me.ActivateNowGroupBox.Visible = True

                    ElseIf Me.LicenseNoRadioButton.Checked Then

                        'ActivationSite = "http://www.MamboSoftware.com/Payroll/payoption.php"
                        'ActivationSite = "http://localhost/myWebs/MamboSoftware/Payroll/payoption.php"

                        curr = Me.CurrencyComboBox.SelectedItem
                        ver = Me.VersionComboBox.SelectedItem
                        soft = My.Application.Info.Title
                        terms = Me.TermsComboBox.SelectedItem
                        amt = CDbl(Me.fullPriceTextBox.Text)
                        due = CDbl(Me.DueNowTextBox.Text)
                        ser = ser
                        nos = CInt(Me.NumberTextBox.Text)
                        meth = Me.PayMethodComboBox.SelectedItem
                        trID = Me.TrnCodeTextBox.Text

                        'Call SubmitPayDetail()

                        If SubmitPayDetail() = "success" Then

                            isPaid = True

                            g.Visible = False
                            g = Me.endGroupBox
                            g.Visible = True

                            Me.backButton.Enabled = False
                            Me.CancelBtn.Enabled = False
                            Me.NextButton.Enabled = True
                            Me.NextButton.Text = "Finish"

                        End If

                    End If

                ElseIf Me.endGroupBox.Visible = True Then

                    Me.Close()

                End If

            Case "backButton"

                If Me.SubmitCodeGroupBox.Visible = True Then

                    Me.SubmitCodeGroupBox.Visible = False
                    Me.VendorGroupBox.Visible = False
                    Me.RegisterGroupBox.Visible = False
                    Me.RegSuccessGroupBox.Visible = False
                    Me.endGroupBox.Visible = False
                    Me.BuyGroupBox.Visible = False
                    Me.PayOptionGroupBox.Visible = True
                    Me.ResultGroupBox.Visible = False
                    Me.backButton.Enabled = False
                    Me.backButton.Text = "Pay Option"
                    Me.NextButton.Enabled = True
                    Me.NextButton.Text = "Pay Now!"

                ElseIf Me.RegisterGroupBox.Visible = True Then

                    Me.VendorGroupBox.Visible = True
                    Me.RegisterGroupBox.Visible = False
                    Me.ResultGroupBox.Visible = False
                    Me.backButton.Enabled = False
                    Me.NextButton.Enabled = True
                    Me.NextButton.Text = "Next"

                End If

            Case Else 'Cancel

                If Me.VendorGroupBox.Visible = True Then
                    Call DefaultVendor()
                ElseIf Me.RegisterGroupBox.Visible = True Then
                    If isReg = False Then
                        Dim rslt As DialogResult
                        rslt = MessageBox.Show("Registration is not completed! Do you want to continue registration?" & vbCrLf & _
                                             "If you click 'No' the system will close down!", "Registration", MessageBoxButtons.YesNo)
                        If rslt = Windows.Forms.DialogResult.Yes Then
                            Exit Sub
                        Else
                            cancelBtncclicked = True
                            Global.System.Windows.Forms.Application.Exit()
                        End If
                    End If
                End If

                Me.Close()

        End Select

        'Clipboard.SetDataObject(CType(sender.tag, String))
        'MsgBox("You clicked on button: " & CType(sender.name, String))

    End Sub

    Private Sub DefaultVendor()

        Try

            'save the vendor information so it will be available in Help menu
            Dim userRow As MainDataSet.UserSellerRow
            userRow = MainDataSet.UserSeller.NewUserSellerRow()

            With userRow

                .AgentCode = "254202018576"
                .TradeName = "Mambo Software"
                .FirstName = "Lameck"
                .Surname = "Mambo"
                .Title = "Technical Support"
                .Designation = ""
                .Telephone2 = "+254202018576"
                .Building = "Block 8"
                .Street = "Sumba Road"
                .POBox = "70551"
                .PostalCode = "00400"
                .Town = "Nairobi"
                .Email = "software@mambosoftware.com"
                .Website = "www.mambosoftware.com"
                .AgentRegion = "HQ"
                .Country = "Kenya"

                'inform the user of the dealer contacts
                MessageBox.Show("Your dealer and support contact will be:" & vbCr & vbCr & _
"Dealer Name" & vbTab & ": " & .TradeName & " (" & .AgentRegion & " Region)" & vbCr & _
"Dealer Code" & vbTab & ": " & .AgentCode & "(Main Phone)" & vbCr & _
"Contact Name" & vbTab & ": " & .Title & " " & .FirstName & " " & .Surname & " (" & .Designation & ")" & vbCr & _
"Telephone" & vbTab & ": +" & .AgentCode & "/ +" & .Telephone2 & vbCr & _
"Location" & vbTab & vbTab & ": " & .Building & ", " & .Street & vbCr & _
"P O Box" & vbTab & vbTab & ": " & .POBox & " - " & .PostalCode & vbCr & _
"Town" & vbTab & vbTab & ": " & .Town & vbCr & _
"Email Address" & vbTab & ": " & .Email & vbCr & _
"Website" & vbTab & vbTab & ": " & .Website & vbCr & vbCr & _
"This information will be available in Help > Support Line menu", _
"Support Centre Details", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly, False)

            End With

            MainDataSet.UserSeller.AddUserSellerRow(userRow)

            Dim rowsAffected As Integer = 0
            rowsAffected = Me.UserSellerTableAdapter.Update(Me.MainDataSet.UserSeller)
            If rowsAffected > 0 Then
                Me.StatusLabel.Text = "Dealer contact successfully updated"
                isVendor = True
            Else
                Me.StatusLabel.Text = "Problem updating Dealer contact"
            End If

        Catch ex As Exception
            MessageBox.Show("Problem updating Dealer contacts: " & ex.Message)
        End Try

    End Sub

    Private Sub serialno_Changed(ByVal sender As System.Object, ByVal e As System.EventArgs) _
    Handles S1TextBox.TextChanged, S2TextBox.TextChanged, S3TextBox.TextChanged

        'check for numeric
        If Not IsNumeric(sender.Text) Then
            If sender.Text <> "" Then
                'TxtToValidate.BackColor = Color.Red
                System.Console.Beep() '1000, 3000)
                sender.Text = Microsoft.VisualBasic.Left(sender.Text, Len(sender.Text) - 1)
                sender.SelectionStart = Len(sender.Text)
            End If
            sender.BackColor = Color.Yellow
        Else
            sender.backcolor = Color.White
        End If

        If S2TextBox.Text.StartsWith("0") Then
            S2TextBox.Text = Microsoft.VisualBasic.Left(S2TextBox.Text, Len(S2TextBox.Text) - 1)
            sender.SelectionStart = Len(sender.Text)
        End If

        If S1TextBox.Text.Length > 3 Then
            S1TextBox.Text = Microsoft.VisualBasic.Left(S1TextBox.Text, Len(S1TextBox.Text) - 1)
            sender.SelectionStart = Len(sender.Text)
        End If

        If Me.S1TextBox.Text.Length > 1 AndAlso Me.S2TextBox.Text.Length > 1 AndAlso Me.S3TextBox.Text.Length > 4 Then
            Me.NextButton.Enabled = True
            sell = "+" & Me.S1TextBox.Text & Me.S2TextBox.Text & Me.S3TextBox.Text
        Else
            Me.NextButton.Enabled = False
            sell = ""
        End If

    End Sub

    ''' <summary>
    ''' tracks which textbox has changed and executes the request
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub RegDetails_Changed(ByVal sender As System.Object, ByVal e As System.EventArgs) _
    Handles FirstNameTextBox.TextChanged, SurnameTextBox.TextChanged, POBoxTextBox.TextChanged, PostalCodeTextBox.TextChanged, TownTextBox.TextChanged, EmailTextBox.TextChanged

        If Me.FirstNameTextBox.Text <> "" And _
                Me.SurnameTextBox.Text <> "" And _
                Me.EmailTextBox.Text <> "" And _
                Me.POBoxTextBox.Text <> "" And _
                Me.PostalCodeTextBox.Text <> "" And _
                Me.TownTextBox.Text <> "" Then
            Me.NextButton.Enabled = True
        Else
            Me.NextButton.Enabled = False
        End If

    End Sub

    ''' <summary>
    ''' tracks which payment combo changed and executes the request
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub PayDetails_Changed(ByVal sender As System.Object, ByVal e As System.EventArgs) _
    Handles CurrencyComboBox.SelectedIndexChanged, VersionComboBox.SelectedIndexChanged, TermsComboBox.SelectedIndexChanged, PayMethodComboBox.SelectedIndexChanged

        If Me.CurrencyComboBox.SelectedIndex > -1 AndAlso _
        Me.VersionComboBox.SelectedIndex > -1 AndAlso _
        Me.TermsComboBox.SelectedIndex > -1 AndAlso _
        Me.PayMethodComboBox.SelectedIndex > -1 AndAlso _
        CInt(Me.NumberTextBox.Text) > 0 Then
            Me.NextButton.Enabled = True
        Else
            Me.NextButton.Enabled = False
        End If

    End Sub

    'Private Sub NextButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles NextButton.Click

    '    If Me.ActivateGroupBox.Visible = True Then

    '        'declare the class to use
    '        Dim mySerial As New CodeGenerator

    '        'get an instance of the class
    '        mySerial = New CodeGenerator

    '        SNo = Me.S1TextBox.Text & Me.S2TextBox.Text & Me.S3TextBox.Text & Me.S4TextBox.Text

    '        'check if the employee has an anniversary, with the parameters
    '        mySerial.GetSNo(SNo)

    '        myID = mySerial.oID

    '        If myID > 0 Then
    '            noma = 1
    '            passd = True And dPassd = Date.Now()
    '            regd = False And dRegd = #1/1/2010#
    '            activ = False And dActiv = #1/1/2010#

    '            mySerial.Pass(myID, SNo, noma, passd, dPassd, regd, dRegd, activ, dActiv)
    '            MessageBox.Show("Congratulations! You have activated your software.", "Activation")
    '        Else
    '            MessageBox.Show("Sorry, activation failed", "Activation", MessageBoxButtons.OK, MessageBoxIcon.Hand)
    '        End If

    '        Me.ActivateGroupBox.Visible = False
    '        Me.RegisterGroupBox.Visible = True
    '        Me.ResultGroupBox.Visible = False
    '        Me.backButton.Enabled = True
    '        Me.NextButton.Enabled = False
    '    ElseIf Me.RegisterGroupBox.Visible = True Then

    '        'declare the class to use
    '        Dim mySerial As New CodeGenerator
    '        'get an instance of the class
    '        mySerial = New CodeGenerator

    '        'assign values
    '        oName = OwnerNameTextBox.Text
    '        PO = POBoxTextBox.Text
    '        PC = PostalCodeTextBox.Text
    '        st = StreetTextBox.Text
    '        bld = BuildingTextBox.Text
    '        town = TownTextBox.Text
    '        fax = FaxTextBox.Text
    '        tel = TelTextBox.Text
    '        mob = MobileTextBox.Text
    '        em = EmailTextBox.Text
    '        web = WebsiteTextBox.Text

    '        'save to database
    '        'noma = 1
    '        'passd = True And dPassd = Date.Now()
    '        regd = False And dRegd = Date.Now()
    '        activ = False And dActiv = #1/1/2010#

    '        mySerial.Register(myID, SNo, noma, passd, dPassd, regd, dRegd, activ, dActiv, oName, PO, PC, st, bld, town, fax, tel, mob, em, web)

    '        'assign values
    '        Call CompInfo()
    '        'save to database
    '        mySerial.Machine(myID, macNu, HDDSNo, OSNam, OSVr, cMan, cMod, sysTyp, cpuIDNo, cpuNam, cpuVr, cpuMan)

    '        'send info to website
    '        SendtoWebsite()

    '        Me.NextButton.Text = "Finish"
    '        Me.NextButton.Enabled = True
    '        Me.backButton.Enabled = True
    '        Me.ResultGroupBox.Visible = True
    '        Me.ActivateGroupBox.Visible = False

    '    ElseIf Me.ResultGroupBox.Visible = True Then
    '        Me.RegisterGroupBox.Visible = False
    '        Me.ActivateGroupBox.Visible = True
    '        Me.ResultGroupBox.Visible = False
    '        Me.backButton.Enabled = False
    '        Me.NextButton.Enabled = False
    '    End If

    'End Sub

    'Private Sub backButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles backButton.Click

    '    If Me.ResultGroupBox.Visible = True Then
    '        Me.backButton.Enabled = True
    '        Me.NextButton.Enabled = True
    '        Me.NextButton.Text = "Next"
    '        Me.ResultGroupBox.Visible = False
    '        Me.RegisterGroupBox.Visible = True
    '        Me.ActivateGroupBox.Visible = False
    '    ElseIf Me.RegisterGroupBox.Visible = True Then
    '        Me.RegisterGroupBox.Visible = False
    '        Me.backButton.Enabled = False
    '        Me.ActivateGroupBox.Visible = True
    '        Me.NextButton.Enabled = True
    '        Me.NextButton.Text = "Next"
    '        Me.ResultGroupBox.Visible = False
    '    End If

    'End Sub

    'Private Sub CancelBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CancelBtn.Click



    'End Sub

    'Private Sub OwnerNameTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OwnerNameTextBox.TextChanged

    '    If Me.OwnerNameTextBox.Text <> "" And _
    '    Me.TownTextBox.Text <> "" And _
    '    Me.POBoxTextBox.Text <> "" And _
    '    Me.PostalCodeTextBox.Text <> "" And _
    '    Me.EmailTextBox.Text <> "" Then
    '        Me.FinishButton.Enabled = True
    '    Else
    '        Me.FinishButton.Enabled = False
    '    End If

    'End Sub

    'Private Sub POBoxTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles POBoxTextBox.TextChanged

    '    If Me.OwnerNameTextBox.Text <> "" And _
    '    Me.TownTextBox.Text <> "" And _
    '    Me.POBoxTextBox.Text <> "" And _
    '    Me.PostalCodeTextBox.Text <> "" And _
    '    Me.EmailTextBox.Text <> "" Then
    '        Me.FinishButton.Enabled = True
    '    Else
    '        Me.FinishButton.Enabled = False
    '    End If

    'End Sub

    'Private Sub PostalCodeTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PostalCodeTextBox.TextChanged

    '    If Me.OwnerNameTextBox.Text <> "" And _
    '    Me.TownTextBox.Text <> "" And _
    '    Me.POBoxTextBox.Text <> "" And _
    '    Me.PostalCodeTextBox.Text <> "" And _
    '    Me.EmailTextBox.Text <> "" Then
    '        Me.FinishButton.Enabled = True
    '    Else
    '        Me.FinishButton.Enabled = False
    '    End If

    'End Sub

    'Private Sub TownTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TownTextBox.TextChanged

    '    If Me.OwnerNameTextBox.Text <> "" And _
    '    Me.TownTextBox.Text <> "" And _
    '    Me.POBoxTextBox.Text <> "" And _
    '    Me.PostalCodeTextBox.Text <> "" And _
    '    Me.EmailTextBox.Text <> "" Then
    '        Me.FinishButton.Enabled = True
    '    Else
    '        Me.FinishButton.Enabled = False
    '    End If

    'End Sub

    'Private Sub EmailTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EmailTextBox.TextChanged

    '    If Me.OwnerNameTextBox.Text <> "" And _
    '    Me.TownTextBox.Text <> "" And _
    '    Me.POBoxTextBox.Text <> "" And _
    '    Me.PostalCodeTextBox.Text <> "" And _
    '    Me.EmailTextBox.Text <> "" Then
    '        Me.FinishButton.Enabled = True
    '    Else
    '        Me.FinishButton.Enabled = False
    '    End If

    'End Sub

    'Private Sub FinishButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles FinishButton.Click

    '    If Me.RegisterGroupBox.Visible = True Then
    '        'declare the class to use
    '        Dim mySerial As New CodeGenerator
    '        'get an instance of the class
    '        mySerial = New CodeGenerator

    '        'assign values
    '        oName = OwnerNameTextBox.Text
    '        PO = POBoxTextBox.Text
    '        PC = PostalCodeTextBox.Text
    '        st = StreetTextBox.Text
    '        bld = BuildingTextBox.Text
    '        town = TownTextBox.Text
    '        fax = FaxTextBox.Text
    '        tel = TelTextBox.Text
    '        mob = MobileTextBox.Text
    '        em = EmailTextBox.Text
    '        web = WebsiteTextBox.Text

    '        'save to database
    '        'noma = 1
    '        'passd = True And dPassd = Date.Now()
    '        regd = False And dRegd = Date.Now()
    '        activ = False And dActiv = #1/1/2010#

    '        mySerial.Register(myID, SNo, noma, passd, dPassd, regd, dRegd, activ, dActiv, oName, PO, PC, st, bld, town, fax, tel, mob, em, web)

    '        'assign values
    '        Call CompInfo()
    '        'save to database
    '        mySerial.Machine(myID, macNu, HDDSNo, OSNam, OSVr, cMan, cMod, sysTyp, cpuIDNo, cpuNam, cpuVr, cpuMan)

    '        'send info to website
    '        SendtoWebsite()

    '    End If

    '    Me.RegisterGroupBox.Visible = False
    '    Me.ResultGroupBox.Visible = True

    '    If Me.ResultGroupBox.Visible = True Then
    '        Me.CancelBtn.Enabled = False
    '        Me.FinishButton.Text = "Close"
    '        'Me.Close()
    '    End If

    'End Sub

    Private Sub FeaturesList(ByVal v As String)

        Dim noEmp As Integer = 0
        Dim coInfo As Boolean = False
        If v = "Trial" Then 'trial

        ElseIf v = "Standard" Then 'standard

        ElseIf v = "Professional" Then 'pro

        ElseIf v = "Premium" Then 'premium

        End If

    End Sub

    Private Sub CurrencyComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CurrencyComboBox.SelectedIndexChanged

        If Me.CurrencyComboBox.SelectedIndex > -1 Then

            Dim curTxt As String = ""
            Dim curStart As Integer = 0
            Dim curEnd As Integer = 0

            If Me.VersionComboBox.SelectedIndex > -1 AndAlso _
            Me.TermsComboBox.SelectedIndex > -1 Then
                curTxt = Me.infoRichTextBox.Text
                curStart = curTxt.IndexOf(curr)
                curEnd = curTxt.IndexOf(" is payable")
                curTxt = curTxt.Remove(curStart, curEnd - curStart)
            End If

            curr = Me.CurrencyComboBox.SelectedItem

            If curr = "US$" Then
                curr = "$"
                xrate = 80
            ElseIf curr = "GBP" Then
                curr = "£"
                xrate = 130
            ElseIf curr = "Euro" Then
                curr = "€"
                xrate = 110
            ElseIf curr = "KSh" Then
                xrate = 1
            ElseIf curr = "TSh" Then
                xrate = 1 / 19
            ElseIf curr = "USh" Then
                xrate = 1 / 27
            End If

            'Me.ListPriceTextBox.Text = (price / xrate).ToString("#,###.00")

            If Me.CurrencyComboBox.SelectedIndex > -1 AndAlso _
            Me.VersionComboBox.SelectedIndex > -1 AndAlso _
            Me.TermsComboBox.SelectedIndex > -1 Then
                Call UpdateFinalPrice()
                Me.fullPriceTextBox.Text = finalPrice.ToString("#,###.00")
                Me.DueNowTextBox.Text = duePrice.ToString("#,###.00")

                With Me.infoRichTextBox
                    .Select(0, .TextLength)
                    .SelectionFont = New Font(.SelectionFont, FontStyle.Regular)
                    .Text = curTxt.Insert(curStart, curr & duePrice.ToString("#,###.00"))
                    .Select(0, .Text.IndexOf(":"))
                    .SelectionFont = New Font(.SelectionFont, FontStyle.Bold)
                    Dim start As Integer = .Text.IndexOf(curr)
                    Dim len As Integer = (.Text.IndexOf(" is payable")) - start
                    .Select(start, len)
                    .SelectionFont = New Font(.SelectionFont, FontStyle.Bold)
                End With

            End If


        End If

    End Sub

    Private Sub VersionComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles VersionComboBox.SelectedIndexChanged

        Call FeaturesList(Me.VersionComboBox.SelectedItem)

        With Me.infoRichTextBox

            .Select(0, .TextLength)
            .SelectionFont = New Font(.SelectionFont, FontStyle.Regular)

            Select Case Me.VersionComboBox.SelectedItem
                Case "Standard"
                    .Text = _
                    "Standard Version:" & vbCrLf & _
                    "Features:" & vbCrLf & _
                    "Features list will be placed here with what can be done and what cannot be done" & vbCr & _
                    "Main limitations are: single-user, no emails, no import/export to other applications, limitation on size/amount of transactions, single-currency (where applicable), no online integration, etc" & vbCr
                    verRate = 1
                Case "Professional"
                    .Text = _
                    "Professional Version:" & vbCrLf & _
                    "Features:" & vbCrLf & _
                    "Features list will be placed here with what can be done and what cannot be done" & vbCr & _
                    "Main features are: multi-user, no emails, import/export to other applications, no limitation on size/amount of transactions, no multi-currency (where applicable), no online integration, etc" & vbCr
                    verRate = 2
                Case "Premium"
                    .Text = _
                    "Premium Version:" & vbCrLf & _
                    "Features:" & vbCrLf & _
                    "Features list will be placed here with what can be done and what cannot be done" & vbCr & _
                    "This is the full feature version of the software. List all the capabilities and functions" & vbCr & _
                    "Main features are: multi-user, emails, import/export to other applications, no limitation on size/amount of transactions, multi-currency (where applicable), online integration, etc" & vbCr
                    verRate = 4
            End Select

            If Me.CurrencyComboBox.SelectedIndex > -1 AndAlso _
            Me.VersionComboBox.SelectedIndex > -1 AndAlso _
            Me.TermsComboBox.SelectedIndex > -1 Then
                Call UpdateFinalPrice()
                Me.fullPriceTextBox.Text = finalPrice.ToString("#,###.00")
                Me.DueNowTextBox.Text = duePrice.ToString("#,###.00")
            End If

            .Select(0, .Text.IndexOf(":"))
            .SelectionFont = New Font(.SelectionFont, FontStyle.Bold)
            Dim start As Integer = .Text.IndexOf("can")
            Dim len As Integer = (.Text.IndexOf("done") + 4) - start
            .Select(start, len)
            .SelectionFont = New Font(.SelectionFont, FontStyle.Bold)

        End With

    End Sub

    Private Sub TermsComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TermsComboBox.SelectedIndexChanged

        With Me.infoRichTextBox

            .Select(0, .TextLength)
            .SelectionFont = New Font(.SelectionFont, FontStyle.Regular)

            Select Case Me.TermsComboBox.SelectedIndex
                Case 0 ' "Full Payment"
                    term = 1
                    discount = 0.15
                    If Me.CurrencyComboBox.SelectedIndex > -1 AndAlso _
Me.VersionComboBox.SelectedIndex > -1 AndAlso _
Me.TermsComboBox.SelectedIndex > -1 Then
                        Call UpdateFinalPrice()
                        Me.fullPriceTextBox.Text = finalPrice.ToString("#,###.00")
                        Me.DueNowTextBox.Text = duePrice.ToString("#,###.00")
                    End If

                    .Text = _
                        "Full Payment:" & vbCrLf & _
                        "Discount of 15% on the list price is applicable" & vbCrLf & _
                        "The one time amount of " & curr & duePrice.ToString("#,###.00") & _
                        " is payable"
                Case 1 '"Semi-Annual installments"
                    term = 2
                    discount = 0.1
                    If Me.CurrencyComboBox.SelectedIndex > -1 AndAlso _
Me.VersionComboBox.SelectedIndex > -1 AndAlso _
Me.TermsComboBox.SelectedIndex > -1 Then
                        Call UpdateFinalPrice()
                        Me.fullPriceTextBox.Text = finalPrice.ToString("#,###.00")
                        Me.DueNowTextBox.Text = duePrice.ToString("#,###.00")
                    End If

                    .Text = _
                    "Semi-Annual installments:" & vbCrLf & _
                    "Discount of 10% on the list price is applicable" & vbCrLf & _
                    "The amount of " & curr & duePrice.ToString("#,###.00") & _
                    " is payable now and on the anniversary day of the sixth month from now"
                Case 2 '"Quarterly instal"
                    term = 4
                    discount = 0.05
                    If Me.CurrencyComboBox.SelectedIndex > -1 AndAlso _
Me.VersionComboBox.SelectedIndex > -1 AndAlso _
Me.TermsComboBox.SelectedIndex > -1 Then
                        Call UpdateFinalPrice()
                        Me.fullPriceTextBox.Text = finalPrice.ToString("#,###.00")
                        Me.DueNowTextBox.Text = duePrice.ToString("#,###.00")
                    End If

                    .Text = _
                    "Semi-Annual installments:" & vbCrLf & _
                    "Discount of 5% on the list price is applicable" & vbCrLf & _
                    "The amount of " & curr & duePrice.ToString("#,###.00") & _
                    " is payable now and on the anniversary day of the sixth month from now"
                Case 3 '"Monthly Installments"
                    term = 12
                    discount = 0
                    If Me.CurrencyComboBox.SelectedIndex > -1 AndAlso _
Me.VersionComboBox.SelectedIndex > -1 AndAlso _
Me.TermsComboBox.SelectedIndex > -1 Then
                        Call UpdateFinalPrice()
                        Me.fullPriceTextBox.Text = finalPrice.ToString("#,###.00")
                        Me.DueNowTextBox.Text = duePrice.ToString("#,###.00")
                    End If

                    .Text = _
                    "Monthly Installments:" & vbCrLf & _
                    "There will be no discount" & vbCrLf & _
                    "Monthly amount of " & curr & duePrice.ToString("#,###.00") & _
                    " is payable now and on every " & _
                    "anniversary day of the month for 12 months"
                    '.AppendText(Text)
            End Select

            .Select(0, .Text.IndexOf(":"))
            .SelectionFont = New Font(.SelectionFont, FontStyle.Bold)
            Dim start As Integer = .Text.IndexOf("amount of ") + 10
            Dim len As Integer = (.Text.IndexOf(" is payable")) - start
            .Select(start, len)
            .SelectionFont = New Font(.SelectionFont, FontStyle.Bold)

        End With

    End Sub

    Private Sub NumberTextBox_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles NumberTextBox.DoubleClick

        If Me.CurrencyComboBox.SelectedIndex > -1 AndAlso _
        Me.VersionComboBox.SelectedIndex > -1 AndAlso _
        Me.TermsComboBox.SelectedIndex > -1 AndAlso _
        Me.PayMethodComboBox.SelectedIndex > -1 Then
            Call UpdateFinalPrice()
            Me.fullPriceTextBox.Text = finalPrice.ToString("#,###.00")
            Me.DueNowTextBox.Text = duePrice.ToString("#,###.00")
        End If

        With Me.infoRichTextBox

            .Select(0, .TextLength)
            .SelectionFont = New Font(.SelectionFont, FontStyle.Regular)

            .Text = _
            "Number of License(s):" & vbCrLf & _
            "This release is non-server version only." & vbCrLf & _
            "You will get one license per computer. " & _
            "Each additional computer will require a license at the same price"

            .Select(0, .Text.IndexOf(":"))
            .SelectionFont = New Font(.SelectionFont, FontStyle.Bold)
            Dim start As Integer = .Text.IndexOf("one")
            Dim len As Integer = (.Text.IndexOf("computer") + 8) - start
            .Select(start, len)
            .SelectionFont = New Font(.SelectionFont, FontStyle.Bold)

        End With

    End Sub

    Private Sub NumberTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles NumberTextBox.TextChanged

        If Me.NumberTextBox.Text.Length > 0 AndAlso Not IsNumeric(Me.NumberTextBox.Text) Then
            NumberTextBox.Text = Microsoft.VisualBasic.Left(Me.NumberTextBox.Text, Me.NumberTextBox.Text.Length - 1)
        Else
            If Me.CurrencyComboBox.SelectedIndex > -1 AndAlso _
            Me.VersionComboBox.SelectedIndex > -1 AndAlso _
            Me.TermsComboBox.SelectedIndex > -1 Then
                Call UpdateFinalPrice()
                Me.fullPriceTextBox.Text = finalPrice.ToString("#,###.00")
                Me.DueNowTextBox.Text = duePrice.ToString("#,###.00")
            End If

            With Me.infoRichTextBox

                .Select(0, .TextLength)
                .SelectionFont = New Font(.SelectionFont, FontStyle.Regular)

                .Text = _
                "Number of License(s):" & vbCrLf & _
                "This release is non-server version only." & vbCrLf & _
                "You will get one license per computer. " & _
                "Each additional computer will require a license at the same price"

                .Select(0, .Text.IndexOf(":"))
                .SelectionFont = New Font(.SelectionFont, FontStyle.Bold)
                Dim start As Integer = .Text.IndexOf("one")
                Dim len As Integer = (.Text.IndexOf("computer") + 8) - start
                .Select(start, len)
                .SelectionFont = New Font(.SelectionFont, FontStyle.Bold)
            End With

        End If

    End Sub

    Private Sub PayMethodComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PayMethodComboBox.SelectedIndexChanged

        With Me.infoRichTextBox

            .Select(0, .TextLength)
            .SelectionFont = New Font(.SelectionFont, FontStyle.Regular)

            Select Case Me.PayMethodComboBox.SelectedIndex
                Case 0 'PayPal, Credit Card, Debit Card
                    .Text = _
                    "PayPal:" & vbCrLf & _
                    "This will give you the license instantly once the transaction is completed" & vbCrLf & vbCr & _
                    "When you click next you will redirected to our website where you can make safe and secure transactions"
                    'ActivationSite = "http://www.MamboSoftware.com/inner/paypal.htm"
                    'ActivationSite = "http://localhost/myWebs/MamboSoftware/inner/paypal.htm"
                Case 1 '"M-Pesa/Zap/Yu Cash"
                    .Text = _
                    "M-Pesa/Zap/Yu Cash:" & vbCrLf & _
                    "This will give you the license within 24 hours once the transaction is verified." & vbCrLf & _
                    "Select 'Pay Bill' on your phone and send the amount payable to the KCB's code 522522." & _
                    "Payee account is 1120922976." & vbCrLf & _
                    "Click 'Next' to send us the M-PESA transaction code from the next screen." & vbCrLf & _
                    "We will verify this transaction in the shortest possible time and send you " & _
                    "the license to your registed email address within 24 hours"
                    'ActivationSite = "http://www.MamboSoftware.com/inner/paympesa.htm"
                    'ActivationSite = "http://localhost/myWebs/MamboSoftware/inner/paympesa.php"
                Case 2 'Cash/Cheque/Transfer
                    .Text = _
                    "Cash/Bank/Bank Transfer/PostaPay/MoneyGram, etc:" & vbCrLf & _
                    "This will give you the license within 24 hours once the transaction is verified." & vbCrLf & _
                    "Payment should be made to: " & vbCr & _
                    "MamboSoftware Limited, P O Box 70551, 00400 Nairobi, Kenya." & vbCr & _
                    "KCB, Kipande House, Account No 1120922976, Swift Code 011013." & vbCrLf & _
                    "Click 'Next' to send us the transaction code/ID from the counter foil." & vbCrLf & _
                    "We will verify this transaction in the shortest possible time and send you " & _
                    "the license to your registed email address within 24 hours"
                    'ActivationSite = "http://wwww.MamboSoftware.com/inner/paycash.htm"
                    'ActivationSite = "http://localhost/myWebs/MamboSoftware/inner/paycash.php"
            End Select

            .Select(0, .Text.IndexOf(":"))
            .SelectionFont = New Font(.SelectionFont, FontStyle.Bold)
            Dim start As Integer = .Text.IndexOf("license")
            Dim len As Integer = (.Text.IndexOf("once") - 1) - start
            .Select(start, len)
            .SelectionFont = New Font(.SelectionFont, FontStyle.Bold)

        End With

    End Sub

    Private Sub UpdateFinalPrice()

        finalPrice = Math.Round((price / xrate) * verRate * (1 - discount) * CInt(Me.NumberTextBox.Text), 2)
        duePrice = Math.Round(finalPrice / term, 2)

    End Sub

    ''' <summary>
    ''' 
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub ActivateButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        If CheckValidity() = "valid" Then

            isTrial = False
            isPaid = True
            isValid = True
            MessageBox.Show("You have successfully activate your new software" & _
            "Please proceed to use", "Activate Successful", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Me.Close()
        Else
            Dim result As DialogResult = MessageBox.Show("Sorry, the activation code you supplied is not recognised" & _
            "If you have the correct activation code, please enter it again" & vbCr & vbCr & _
            "Otherwise click Cancel to proceed to product purchase window", "Activation Failure", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation)
            If result = Windows.Forms.DialogResult.OK Then
                Return
            Else
                isTrial = True
                isValid = False
                isPaid = False
                Me.ActivateNowGroupBox.Visible = False
                Me.PayOptionGroupBox.Visible = True

                Me.NextButton.Enabled = True

            End If

        End If

    End Sub

    ''' <summary>
    ''' 
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub CodeTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)

        If Me.ActivateTextBox.Text.Length > 12 Then
            Me.ActivateNowButton.Enabled = True
        End If

    End Sub

    Private Sub ActivateTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ActivateTextBox.TextChanged

        If Me.ActivateTextBox.Text.Trim().Length = 16 Then
            Me.ActivateNowButton.Enabled = True
        End If

    End Sub

    Private Sub ActivateNowButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ActivateNowButton.Click

        Cursor.Current = Cursors.WaitCursor
        valid = CheckValidity()
        Cursor.Current = Cursors.Default

        Dim result As DialogResult

        If valid = "validcurrent" Then

            Me.LicenseMsgLabel.Text = "Congratulation! You have activated your software"
            Me.LicenseMsgLabel.Visible = True
            Me.BuyLicenseButton.Visible = True
            Me.BuyLicenseButton.Text = "Continue using software..."

            'save the license key in the database
            'Dim regRow As MainDataSet.UserRegistrationRow
            'regRow = Me.MainDataSet.UserRegistration.FindByRegID(payID)

            'With regRow
            '    .BeginEdit()

            '    .LicenseKey = Me.ActivateTextBox.Text
            '    .LastUpdated = Date.Now()

            '    .EndEdit()
            'End With

            ''save to database
            'Try
            '    Dim rowsAffected As Integer = 0
            '    rowsAffected = Me.UserRegistrationTableAdapter.Update(Me.MainDataSet.UserRegistration)
            '    If rowsAffected > 0 Then
            '        Me.StatusLabel.Text = "User Information successfully updated"
            '    Else
            '        Me.StatusLabel.Text = "Problem updating User Information"
            '    End If
            'Catch ex As Exception
            '    MessageBox.Show("Problem updating User Information: " & ex.Message)
            'End Try
            My.Settings.ProductKey = license

            isValid = True
            isPaid = True
            isActive = True
            isTrial = False
            instalDate = Today

        ElseIf valid = "validexpired" Then

            Me.LicenseMsgLabel.Text = "If you do not have a valid license key, please buy one:"
            Me.LicenseMsgLabel.Visible = True
            Me.BuyLicenseButton.Visible = True
            Me.BuyLicenseButton.Text = "Buy License..."

            isPaid = False
            isTrial = True
            isActive = False
            instalDate = Today()

            result = MessageBox.Show("Sorry, your license period has expired!" & vbCr & vbCr & _
                       "Would you like to renew your license now?" & vbCr & _
                       "Click Yes to renew, or No to return", _
                       "Expired License Key", MessageBoxButtons.YesNo, _
                       MessageBoxIcon.Question, MessageBoxDefaultButton.Button1)

            If result = Windows.Forms.DialogResult.Yes Then
                Me.payPanel.Visible = True
                Me.PayOptionGroupBox.Visible = True
            Else
                Me.Close()
            End If

        ElseIf valid = "invalid" Then

            isValid = False
            isPaid = False
            isActive = False
            isTrial = True

            result = MessageBox.Show("The license key you provided is invalid" & vbCr & vbCr & _
             "Click Retry to try again, or Cancel to purchase a license", _
             "Invalid License Key", MessageBoxButtons.RetryCancel, _
             MessageBoxIcon.Error, MessageBoxDefaultButton.Button1)

            If result = Windows.Forms.DialogResult.Retry Then
                Return
            Else
                Me.LicenseMsgLabel.Text = "If you do not have a valid license key, please buy one:"
                Me.LicenseMsgLabel.Visible = True
                Me.BuyLicenseButton.Visible = True
                Me.BuyLicenseButton.Text = "Buy License..."
            End If

        End If

    End Sub

    Private Sub LicenseYesRadioButton_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LicenseYesRadioButton.CheckedChanged

        Me.regPanel.Visible = False

    End Sub

    Private Sub LicenseNoRadioButton_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LicenseNoRadioButton.CheckedChanged

        Me.regPanel.Visible = True

    End Sub

    Private Sub payYesRadioButton_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles payYesRadioButton.CheckedChanged

        If Me.payYesRadioButton.Checked = True Then
            Me.paySkipButton.Text = "Skip this page"
            Me.YesPanel.Location = New Point(9, 135)
            Me.YesPanel.Visible = True
            Me.NoPanel.Visible = False
        End If

    End Sub

    Private Sub payNoRadioButton_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles payNoRadioButton.CheckedChanged

        If Me.payNoRadioButton.Checked = True Then
            Me.paySkipButton.Text = "Submit transaction id now"
            Me.NoPanel.Location = New Point(9, 135)
            Me.YesPanel.Visible = False
            Me.NoPanel.Visible = True
        End If

    End Sub

    Private Sub paySkipButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles paySkipButton.Click

        If Me.payYesRadioButton.Checked = True Then
            Me.ActivateNowGroupBox.Visible = True
            'Me.payPanel.Visible = False
            'Me.SubmitCodeGroupBox.Visible = False
            Me.PayOptionGroupBox.Visible = False
        Else
            Me.payPanel.Visible = False
        End If

    End Sub

    Private Sub LicenseFAQLinkLabel_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles LicenseFAQLinkLabel.LinkClicked

        'To bring up a web page ...
        System.Diagnostics.Process.Start(Me.LicenseFAQLinkLabel.Text)

    End Sub

    Private Sub ProductsLinkLabel_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles ProductsLinkLabel.LinkClicked

        'To bring up a web page ...
        System.Diagnostics.Process.Start(Me.ProductsLinkLabel.Text)

    End Sub

    Private Sub LicenseFAQ2LinkLabel_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles LicenseFAQ2LinkLabel.LinkClicked

        'To bring up a web page ...
        System.Diagnostics.Process.Start(Me.LicenseFAQ2LinkLabel.Text)

    End Sub

    Private Sub VendorLinkLabel_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles VendorLinkLabel.LinkClicked

        'To bring up a web page ...
        System.Diagnostics.Process.Start(Me.VendorLinkLabel.Text)

        'To start an email using the default email program ...
        'System.Diagnostics.Process.Start("mailto:" & "h.mambo@MamboSoftware.com")

        'To open a picture
        'System.Diagnostics.Process.Start("C:MyPicture.jpg")

        'place this in the load procedure
        'controls which part of the linklabel you want to be active link and which part should not
        'You might want to do something like this to customize links for different users. 
        'You could use code to make one group of users go to a different target than another group
        'Me.LinkLabel3.LinkArea = New LinkArea(0, 9)
        'Me.LinkLabel3.Links.Add(21, 9)

    End Sub

    Private Sub vendor2LinkLabel_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles vendor2LinkLabel.LinkClicked

        'To bring up a web page ...
        System.Diagnostics.Process.Start(Me.VendorLinkLabel.Text)

    End Sub

    Private Sub YesLicenseRadioButton_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles YesLicenseRadioButton.CheckedChanged

        If Me.YesLicenseRadioButton.Checked = True Then Me.NextButton.Enabled = True

    End Sub

    Private Sub NoLicenseRadioButton_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles NoLicenseRadioButton.CheckedChanged

        If Me.NoLicenseRadioButton.Checked = True Then Me.NextButton.Enabled = True

    End Sub

    Private Sub BuyLicenseButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BuyLicenseButton.Click

        Process.Start(WebAddress & BuySite)

    End Sub

    Private Sub KeyOne_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles KeyOne.TextChanged

        Call CompleteKey()
        If Me.KeyOne.TextLength = 5 Then
            Me.KeyTwo.Focus()
        ElseIf Me.KeyOne.TextLength > 5 Then
            Me.KeyTwo.Text = Me.KeyOne.Text.Substring(5)
            Me.KeyOne.Text = Me.KeyOne.Text.Substring(0, 5)
            Me.KeyTwo.Focus()
        End If

    End Sub


    Private Sub KeyTwo_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles KeyTwo.TextChanged

        Call CompleteKey()
        If Me.KeyTwo.TextLength = 5 Then
            Me.KeyThree.Focus()
        ElseIf Me.KeyTwo.TextLength > 5 Then
            Me.KeyThree.Text = Me.KeyTwo.Text.Substring(5)
            Me.KeyTwo.Text = Me.KeyTwo.Text.Substring(0, 5)
            Me.KeyThree.Focus()
        End If

    End Sub

    Private Sub KeyThree_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles KeyThree.TextChanged

        Call CompleteKey()
        If Me.KeyThree.TextLength = 5 Then
            Me.KeyFour.Focus()
        ElseIf Me.KeyThree.TextLength > 5 Then
            Me.KeyFour.Text = Me.KeyThree.Text.Substring(5)
            Me.KeyThree.Text = Me.KeyThree.Text.Substring(0, 5)
            Me.KeyFour.Focus()
        End If

    End Sub

    Private Sub KeyFour_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles KeyFour.TextChanged

        Call CompleteKey()
        If Me.KeyFour.TextLength = 5 Then
            Me.KeyFive.Focus()
        ElseIf Me.KeyFour.TextLength > 5 Then
            Me.KeyFive.Text = Me.KeyFour.Text.Substring(5)
            Me.KeyFour.Text = Me.KeyFour.Text.Substring(0, 5)
            Me.KeyFive.Focus()
        End If

    End Sub

    Private Sub KeyFive_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles KeyFive.TextChanged

        Call CompleteKey()
        If Me.KeyFive.TextLength = 5 Then
            Me.ActivateNowButton.Focus()
        Else
            If Me.KeyFive.TextLength > 5 Then Me.KeyFive.Text = Me.KeyFive.Text.Substring(0, 5)
            Me.ActivateNowButton.Focus()
        End If

    End Sub

    Private Sub CompleteKey()

        If Me.KeyOne.Text.Length = 5 And _
        Me.KeyTwo.Text.Length = 5 And _
        Me.KeyThree.Text.Length = 5 And _
        Me.KeyFour.Text.Length = 5 And _
        Me.KeyFive.Text.Length = 5 Then
            Me.ActivateNowButton.Enabled = True
        Else
            Me.ActivateNowButton.Enabled = False
        End If

    End Sub

End Class