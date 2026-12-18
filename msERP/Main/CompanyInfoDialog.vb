Public Class CompanyInfoDialog

    Private _companyID As Integer
    Private _logoImage As Byte()
    Dim docFolder As String = AppPath & "\CoInfoSign\"
    Dim newFile As String = ""

#Region "PropertySettings"

    Public Property DataSource() As MainDataSet
        Get
            Return MyDataSet
        End Get
        Set(ByVal value As MainDataSet)
            MyDataSet = value
        End Set
    End Property

    Public Property CompanyID() As Integer
        Get
            Return _companyID
        End Get
        Set(ByVal value As Integer)
            _companyID = value
        End Set

    End Property

    Public ReadOnly Property LogoImage() As Byte()

        Get
            If Me.CompanyLogoPictureBox.Image Is Nothing Then    ' there is no image to return:
                Return Nothing
            ElseIf Me._logoImage IsNot Nothing Then ' there is an image, and we have bytes already:
                Return Me._logoImage
            Else ' we have an image, but this is the first call to get underlying bytes:
                Dim ms As System.IO.MemoryStream
                Dim image As System.Drawing.Image
                ' for image, we need the raw bytes that make up the image:
                ms = New System.IO.MemoryStream()
                image = Me.CompanyLogoPictureBox.Image
                image.Save(ms, image.RawFormat)
                Me._logoImage = ms.GetBuffer()

                Return Me._logoImage
            End If
        End Get

    End Property

#End Region

    Private Sub CompanyInfoDialog_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms() 'resets list of open forms (removes this form from list)
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub CompanyInfoDialog_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.MyTab.SelectedTab = Me.EmailTab
        Me.MyTab.SelectedTab = Me.CoInfoTab


        Me.EmailCredentialsTableAdapter.Fill(Me.MyDataSet.EmailCredentials)
        Me.CurrencyTableAdapter.Fill(Me.MyDataSet.Currency)
        Me.CalendarMonthTableAdapter.Fill(Me.MyDataSet.CalendarMonth)
        Me.CalendarDayTableAdapter.Fill(Me.MyDataSet.CalendarDay)

        If _companyID > 0 Then

            'tableadapter to refill the dialog fields
            Me.CompanyInfoTableAdapter.Fill(Me.MyDataSet.CompanyInfo)

            With Me.CompanyInfoBindingSource
                .DataSource = MyDataSet
                .DataMember = "CompanyInfo"
                .Filter = "CompanyID = " & _companyID.ToString()
                .ResetBindings(True)
            End With


            'Reminder Settings
            If Me.LessThan1WkIDComboBox.Text = "" Then
                Me.LessThan1WkIDComboBox.SelectedIndex = -1
                Me.LessThan1WkIDComboBox.Text = "-Select Period-"
            End If
            If Me.LessThan1MonthIDComboBox.Text = "" Then
                Me.LessThan1MonthIDComboBox.SelectedIndex = -1
                Me.LessThan1MonthIDComboBox.Text = "-Select Period-"
            End If
            If Me.Oneto3MonthsIDComboBox.Text = "" Then
                Me.Oneto3MonthsIDComboBox.SelectedIndex = -1
                Me.Oneto3MonthsIDComboBox.Text = "-Select Period-"
            End If
            If Me.Threeto12MonthsIDComboBox.Text = "" Then
                Me.Threeto12MonthsIDComboBox.SelectedIndex = -1
                Me.Threeto12MonthsIDComboBox.Text = "-Select Period-"
            End If
            If Me.Over1YrIDLabelIDComboBox.Text = "" Then
                Me.Over1YrIDLabelIDComboBox.SelectedIndex = -1
                Me.Over1YrIDLabelIDComboBox.Text = "-Select Period-"
            End If


            ' Call LoadImage()

            If Me.FileListBox.Items.Count > 0 Then
                Me.AddFileButton.Enabled = False
                Me.RenameFileButton.Enabled = True
                Me.DelFileButton.Enabled = True

            Else
                Me.AddFileButton.Enabled = True
                Me.RenameFileButton.Enabled = False
                Me.DelFileButton.Enabled = False
            End If

            If LoginUserRoleID <> 1 Then
                Me.MyTab.TabPages.Remove(Me.EmailTab)
            Else
                '  Me.MyTab.TabPages.Add(Me.EmailTab)
            End If
        End If

        If Me.VATRegCheckBox.Checked = True Then
            Me.VATNoTextBox.ReadOnly = False
        Else
            Me.VATNoTextBox.ReadOnly = True
            Me.VATNoTextBox.Text = ""
        End If

        'set SaveButton's 'DialogResult' property to 'OK'; and CancelBtn to 'Cancel'
        SaveButton.DialogResult = Windows.Forms.DialogResult.OK
        CancelBtn.DialogResult = Windows.Forms.DialogResult.Cancel

    End Sub

    Private Sub SaveButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveButton.Click

        Dim myHomeCurrID As Integer = 0

        If ValidateInfo() = True Then

            Dim TrnsApprove As Boolean = Me.ApproveCheckBox.Checked

            myHomeCurrID = Me.CurrencyIDComboBox.SelectedValue

            Dim myCoInitial As String = Me.CoInitialsTextBox.Text
            Dim myCoMemberInitial As String = Me.MemberNoInitialsTextBox.Text

            Dim PettyCashMax As Double = Me.PettyCashMaxTextBox.Text
            Dim PettyCashMin As Double = Me.PettyCashMinTextBox.Text

            Dim rowsAffected As Integer
            Dim CompanyRow As MainDataSet.CompanyInfoRow
            Dim EmailRow As MainDataSet.EmailCredentialsRow
            'check if it is clone
            If Me.CloneCheckBox.Checked = True Then 'this is a clone
                _companyID = 0
            End If

            'check if it is a new record or edit
            If _companyID = 0 Then 'new record
                CompanyRow = MyDataSet.CompanyInfo.NewCompanyInfoRow()
                EmailRow = MyDataSet.EmailCredentials.NewEmailCredentialsRow()
                With CompanyRow

                    .CompanyName = Me.CompanyNameTextBox.Text
                    .LegalName = Me.LegalNameTextBox.Text
                    .CompanyInitials = Me.CoInitialsTextBox.Text
                    .NSSFNo = Me.NSSFNoTextBox.Text
                    .NHIFNo = Me.NHIFNoTextBox.Text
                    .DateID = Me.DateComboBox.SelectedValue
                    .MonthID = Me.MonthComboBox.SelectedValue
                    .CurrencyID = myHomeCurrID
                    .GenerateNo = Me.GenerateNoCheckBox.Checked
                    .PinNo = Me.PinNoTextBox.Text
                    .POBox = Me.POBoxTextBox.Text
                    .Building = Me.BuildingTextBox.Text
                    .Road = Me.RoadTextBox.Text
                    .Town = Me.TownTextBox.Text
                    .PostalCode = Me.PostalCodeTextBox.Text
                    .EmailAddress = Me.EmailAddressTextBox.Text
                    .Website = Me.WebsiteTextBox.Text
                    .Tel1 = Me.Tel1TextBox.Text
                    .Tel2 = Me.Tel2TextBox.Text
                    .Tel3 = Me.Tel3TextBox.Text
                    .FYEnd = Me.FYEndDateDateTimePicker.Value
                    .CompanyLogo = Me.LogoImage
                    .Approve = Me.ApproveCheckBox.Checked

                    .PettyCashMax = Me.PettyCashMaxTextBox.Text
                    .PettyCashMin = Me.PettyCashMinTextBox.Text

                    .MemberNoFormat = Me.MemberNoInitialsTextBox.Text

                    .RegNo = Me.RegNoTextBox.Text
                    .VATReg = Me.VATRegCheckBox.Checked
                    .VATNo = Me.VATNoTextBox.Text

                    'Reminder Settings
                    If Me.LessThan1WkIDComboBox.SelectedIndex = -1 Then
                        .LessThan1Wk = ""
                    Else
                        .LessThan1Wk = Me.LessThan1WkIDComboBox.Text
                    End If
                    If Me.LessThan1MonthIDComboBox.SelectedIndex = -1 Then
                        .LessThan1Month = ""
                    Else
                        .LessThan1Month = Me.LessThan1MonthIDComboBox.Text
                    End If
                    If Me.Oneto3MonthsIDComboBox.SelectedIndex = -1 Then
                        .Oneto3Months = ""
                    Else
                        .Oneto3Months = Me.Oneto3MonthsIDComboBox.Text
                    End If
                    If Me.Threeto12MonthsIDComboBox.SelectedIndex = -1 Then
                        .Threeto12Months = ""
                    Else
                        .Threeto12Months = Me.Threeto12MonthsIDComboBox.Text
                    End If
                    If Me.Over1YrIDLabelIDComboBox.SelectedIndex = -1 Then
                        .Over1Yr = ""
                    Else
                        .Over1Yr = Me.Over1YrIDLabelIDComboBox.Text
                    End If

                    .ShowToall = Me.ShowToAllCheckBox.Checked

                    .LastUpdated = Date.Now()

                End With

                MyDataSet.CompanyInfo.AddCompanyInfoRow(CompanyRow)

                Try
                    rowsAffected = Me.CompanyInfoTableAdapter.Update(Me.MyDataSet)
                    If rowsAffected > 0 Then
                        CoInitials = myCoInitial 'Reset the initials
                        coMemberNoFormat = myCoMemberInitial
                        CoHomeCurrID = myHomeCurrID
                        CoGenerateNo = Me.GenerateNoCheckBox.Checked
                        CoApproveTransactions = TrnsApprove

                        CoMaxPettyCash = PettyCashMax
                        CoMinPettyCash = PettyCashMin

                        Call AddSuccessMessage()

                    Else
                        Call ProblemMessage()
                    End If
                Catch ex As Exception
                    MessageBox.Show("Problem creating Company Info: " & ex.Message)
                End Try

            Else

                'possible errors: table primary key not set; form's dataset not renamed
                CompanyRow = MyDataSet.CompanyInfo.FindByCompanyID(_companyID)
                EmailRow = MyDataSet.EmailCredentials.FindByID(1)
                With CompanyRow

                    .BeginEdit()

                    .CompanyName = Me.CompanyNameTextBox.Text
                    .LegalName = Me.LegalNameTextBox.Text
                    .CompanyInitials = Me.CoInitialsTextBox.Text
                    .NSSFNo = Me.NSSFNoTextBox.Text
                    .NHIFNo = Me.NHIFNoTextBox.Text
                    .DateID = Me.DateComboBox.SelectedValue
                    .MonthID = Me.MonthComboBox.SelectedValue
                    .GenerateNo = Me.GenerateNoCheckBox.Checked
                    .CurrencyID = myHomeCurrID
                    .PinNo = Me.PinNoTextBox.Text
                    .POBox = Me.POBoxTextBox.Text
                    .Building = Me.BuildingTextBox.Text
                    .Road = Me.RoadTextBox.Text
                    .Town = Me.TownTextBox.Text
                    .PostalCode = Me.PostalCodeTextBox.Text
                    .EmailAddress = Me.EmailAddressTextBox.Text
                    .Website = Me.WebsiteTextBox.Text
                    .Tel1 = Me.Tel1TextBox.Text
                    .Tel2 = Me.Tel2TextBox.Text
                    .Tel3 = Me.Tel3TextBox.Text
                    .FYEnd = Me.FYEndDateDateTimePicker.Value
                    .CompanyLogo = Me.LogoImage
                    .Approve = Me.ApproveCheckBox.Checked

                    .PettyCashMax = Me.PettyCashMaxTextBox.Text
                    .PettyCashMin = Me.PettyCashMinTextBox.Text

                    .MemberNoFormat = Me.MemberNoInitialsTextBox.Text

                    .RegNo = Me.RegNoTextBox.Text
                    .VATReg = Me.VATRegCheckBox.Checked
                    .VATNo = Me.VATNoTextBox.Text

                    'Reminder Settings
                    If Me.LessThan1WkIDComboBox.SelectedIndex = -1 Then
                        .LessThan1Wk = ""
                    Else
                        .LessThan1Wk = Me.LessThan1WkIDComboBox.Text
                    End If
                    If Me.LessThan1MonthIDComboBox.SelectedIndex = -1 Then
                        .LessThan1Month = ""
                    Else
                        .LessThan1Month = Me.LessThan1MonthIDComboBox.Text
                    End If
                    If Me.Oneto3MonthsIDComboBox.SelectedIndex = -1 Then
                        .Oneto3Months = ""
                    Else
                        .Oneto3Months = Me.Oneto3MonthsIDComboBox.Text
                    End If
                    If Me.Threeto12MonthsIDComboBox.SelectedIndex = -1 Then
                        .Threeto12Months = ""
                    Else
                        .Threeto12Months = Me.Threeto12MonthsIDComboBox.Text
                    End If
                    If Me.Over1YrIDLabelIDComboBox.SelectedIndex = -1 Then
                        .Over1Yr = ""
                    Else
                        .Over1Yr = Me.Over1YrIDLabelIDComboBox.Text
                    End If

                    .ShowToall = Me.ShowToAllCheckBox.Checked

                    .LastUpdated = Date.Now()

                    .EndEdit()

                End With

                Try
                    rowsAffected = Me.CompanyInfoTableAdapter.Update(Me.MyDataSet)
                    If rowsAffected > 0 Then

                        CoInitials = myCoInitial 'Reset the initials
                        coMemberNoFormat = myCoMemberInitial
                        CoGenerateNo = Me.GenerateNoCheckBox.Checked
                        CoHomeCurrID = myHomeCurrID
                        CoApproveTransactions = TrnsApprove

                        CoMaxPettyCash = PettyCashMax
                        CoMinPettyCash = PettyCashMin


                        With EmailRow
                            .BeginEdit()
                            .SenderName = Me.SenderNameTextBox.Text
                            .SenderEmail = Me.SenderEmailTextBox.Text
                            .SendingHost = Me.SendingHostTextBox.Text
                            .IncomingSMTP = Me.IncomingSMTPTextBox.Text
                            .Username = Me.UsernameTextBox.Text
                            .Password = Me.PasswordTextBox.Text
                            .ReplyToEmail = Me.ReplyToEmailTextBox.Text
                            .ReplyToName = Me.ReplyToNameTextBox.Text
                            .CompanyNameID = _companyID

                            '.MaxHour = 24
                            '.StartTime = Me.StartTimeDateTimePicker.Value
                            '.EndTime = Me.EndTimeDateTimePicker.Value


                            'If Me.FileListBox.Tag Is DBNull.Value Then Me.FileListBox.Tag = ""
                            'If Me.FileListBox.Tag Is Nothing Then Me.FileListBox.Tag = ""
                            '.Signature = Me.FileListBox.Tag

                            .LastUpdated = Date.Now()

                            .EndEdit()

                        End With

                        rowsAffected = Me.EmailCredentialsTableAdapter.Update(Me.MyDataSet.EmailCredentials)

                        Call EditSuccessMessage()

                    Else
                        Call ProblemMessage()
                    End If
                Catch ex As Exception
                    MessageBox.Show("Problem updating Company Info: " & ex.Message)
                End Try

            End If

            Me.Close()

        End If

    End Sub


    Private Sub UpdateLettingRates()

        'Me.LettingTableAdapter.Fill(Me.MyDataSet.Letting)
        'Dim myRow As MainDataSet.LettingRow
        'Dim MyArray As Array = Me.MyDataSet.Letting.Select("GlobalRate = True")
        'For Each myRow In MyArray

        '    With myRow
        '        .BeginEdit()

        '        .LatePymtInt = Me.LatePymtIntTextBox.Text
        '        .LatePymtIntChk = Me.LatePymtIntCheckBox.Checked
        '        .Commission = Me.CommissionTextBox.Text
        '        .CommissionChk = Me.CommissionCheckBox.Checked
        '        .ContractFee = Me.ContractFeeTextBox.Text
        '        .ContractFeeChk = Me.ContractFeeCheckBox.Checked

        '        .EndEdit()
        '    End With

        '    Me.LettingTableAdapter.Update(Me.MyDataSet)
        'Next

    End Sub


    Private Sub CancelBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CancelBtn.Click
        Me.Close()
    End Sub

    Private Function ValidateInfo() As Boolean

        Dim Valid As Boolean = False

        If Me.CompanyNameTextBox.Text = "" Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Specify Company Name"
            Me.CompanyNameTextBox.Focus()
        ElseIf Me.CoInitialsTextBox.Text = "" Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Specify Company Initials"
            Me.CoInitialsTextBox.Focus()
        ElseIf Me.MemberNoInitialsTextBox.Text = "" Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Specify Member No Initials"
            Me.MemberNoInitialsTextBox.Focus()

            'ElseIf Me.StartTimeDateTimePicker.Value > Date.Now() Or Me.EndTimeDateTimePicker.Value > Date.Now() Then
            '    System.Console.Beep()
            '    Me.StartTimeDateTimePicker.Focus()
            '    '  Me.EndTimeDateTimePicker.Focus()

            '    MainMDI.MainStatusLabel.Text = "'Start Date' or 'End Date' should not be in future"
            '    MainMDI.MainStatusLabel.ForeColor = Color.Red

            'ElseIf Me.StartTimeDateTimePicker.Value > Me.EndTimeDateTimePicker.Value Then
            '    System.Console.Beep()
            '    ' Me.StartTimeDateTimePicker.Focus()
            '    Me.EndTimeDateTimePicker.Focus()

            '    MainMDI.MainStatusLabel.Text = "'Start Date' should not be greater than 'End Date'"
            '    MainMDI.MainStatusLabel.ForeColor = Color.Red
        Else
            Valid = True
        End If

        Return Valid

    End Function

    Private Sub CompanyNameTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CompanyNameTextBox.TextChanged
        MainMDI.StatusLabel.Text = "Ready"
    End Sub

    Private Sub LogoButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LogoButton.Click

        Dim result As System.Windows.Forms.DialogResult
        ' set filter to just show .jpg and .bmp image files:
        Me.OpenImageFileDialog.Filter = "Pictures (*.JPG;*.BMP)|*.JPG;*.BMP"
        ' clear filename from last time:
        Me.OpenImageFileDialog.FileName = ""
        ' now show standard file open dialog and request a file name:
        result = Me.OpenImageFileDialog.ShowDialog()
        ' did user cancel?
        If result = Windows.Forms.DialogResult.Cancel Then
            Return
        End If
        ' ok, display image in picture box:
        Me.CompanyLogoPictureBox.Image = System.Drawing.Image.FromFile(Me.OpenImageFileDialog.FileName)

    End Sub


    Private Sub VATRegCheckBox_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles VATRegCheckBox.CheckedChanged

        If Me.VATRegCheckBox.Checked = True Then
            Me.VATNoTextBox.ReadOnly = False
        Else
            Me.VATNoTextBox.ReadOnly = True
            Me.VATNoTextBox.Text = ""
        End If

    End Sub

    Private Sub CoInitialsTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles CoInitialsTextBox.Leave
        Me.CoInitialsTextBox.Text = UCase(Me.CoInitialsTextBox.Text)
    End Sub


    Private Sub ResetDBaseButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ResetDBaseButton.Click

        Call ConfigureServer(False, AllowImport)

    End Sub

    Private Sub DateComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DateComboBox.SelectedIndexChanged

    End Sub

    Private Sub MonthComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MonthComboBox.SelectedIndexChanged

    End Sub

    Private Sub CurrencyIDComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CurrencyIDComboBox.SelectedIndexChanged

    End Sub

    Private Sub PettyCashMinTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles PettyCashMinTextBox.Leave
        FormatMe(Me.PettyCashMinTextBox)
    End Sub


    Private Sub PettyCashMinTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PettyCashMinTextBox.TextChanged

        If Me.PettyCashMinTextBox.Focused Then
            ValidateMe(Me.PettyCashMinTextBox)
            If Me.PettyCashMinTextBox.Text = "" Then Me.PettyCashMinTextBox.Text = 0
            If CDec(Me.PettyCashMinTextBox.Text) < 0 Then Me.PettyCashMinTextBox.Text = 0
        End If

    End Sub

    Private Sub PettyCashMaxTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles PettyCashMaxTextBox.Leave
        FormatMe(Me.PettyCashMaxTextBox)
    End Sub

    Private Sub PettyCashMaxTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PettyCashMaxTextBox.TextChanged

        If Me.PettyCashMaxTextBox.Focused Then
            ValidateMe(Me.PettyCashMaxTextBox)
            If Me.PettyCashMaxTextBox.Text = "" Then Me.PettyCashMaxTextBox.Text = 0
            If CDec(Me.PettyCashMaxTextBox.Text) < 0 Then Me.PettyCashMaxTextBox.Text = 0
        End If

    End Sub

#Region "FileManagement"

    Private Sub AddFileButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddFileButton.Click

        Call CheckName(False, False) 'not image file, not rename
        MainMDI.StatusStrip.Text = "Ready"

    End Sub

    Private Sub RenameFileButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RenameFileButton.Click

        Call CheckName(False, True) 'not image file, is rename

    End Sub

    Private Sub DelFileButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DelFileButton.Click

        Dim result As DialogResult = _
MessageBox.Show("Are you sure you want to delete the selected file(s)?  ", "Delete file(s)", _
MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If result = Windows.Forms.DialogResult.Yes Then
            'For Each file As String In Me.FileListBox.SelectedItems
            Call RemoveFile(Me.FileListBox.SelectedItem)

        End If

    End Sub

    Private Sub EmailFileButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EmailFileButton.Click


    End Sub

    Private Sub PrintFileButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PrintFileButton.Click


    End Sub

    Private Sub FileListBox_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles FileListBox.DoubleClick

        If Me.FileListBox.SelectedItems.Count = 1 Then
            CheckPath(Me.FileListBox.SelectedItem, Me.FileListBox.SelectedIndex) 'make sure the path is valid before opening the file
            Dim myFile As String = docFolder & Me.FileListBox.SelectedItem.ToString()
            Dim p As Process = Process.Start(myFile)
        End If

    End Sub

    Private Sub FileListBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles FileListBox.SelectedIndexChanged

        If Me.FileListBox.SelectedItems.Count = 1 Then

            Me.RenameFileButton.Enabled = True
            Me.DelFileButton.Enabled = True
            Me.EnlargeButton.Enabled = True

            CheckPath(Me.FileListBox.SelectedItem, Me.FileListBox.SelectedIndex) 'make sure the path is valid before opening the file

            If Not Me.FileListBox.SelectedItem Is Nothing Then

                Dim file As String = Me.FileListBox.SelectedItem
                Dim len As Integer = file.Length
                Dim pos As Integer = file.LastIndexOf(".")
                Dim ext As String = file.Substring(pos, len - pos)

                If ext = ".jpg" Or ext = ".bmp" Or ext = ".jpeg" Or ext = ".png" Or ext = ".gif" Then
                    Me.FilePictureBox.Image = System.Drawing.Image.FromFile(docFolder & file)
                    ' Me.FileListBox.Dispose()
                Else
                    'Place icon of the file
                    Me.FilePictureBox.Image = System.Drawing.Image.FromFile(NoImage)
                End If

            End If

        ElseIf Me.FileListBox.SelectedItems.Count > 1 Then

            Me.RenameFileButton.Enabled = False
            Me.DelFileButton.Enabled = True
            Me.EnlargeButton.Enabled = False

            CheckPath(Me.FileListBox.SelectedItem, Me.FileListBox.SelectedIndex) 'make sure the path is valid before opening the file

        ElseIf Me.FileListBox.SelectedItems.Count = 0 Then

            Me.RenameFileButton.Enabled = False
            Me.DelFileButton.Enabled = False
            Me.EnlargeButton.Enabled = False
            Me.FilePictureBox.Image = System.Drawing.Image.FromFile(NoImage)

        End If

        If Me.FileListBox.SelectedIndex = 0 Then
            Me.MoveButton.Image = Global.ChurchManagement.My.Resources.Resources.movedown
            Me.MoveButton.Tag = "down"
        ElseIf Me.FileListBox.SelectedIndex = Me.FileListBox.Items.Count - 1 Then
            Me.MoveButton.Image = Global.ChurchManagement.My.Resources.Resources.moveup
            Me.MoveButton.Tag = "up"
        End If

    End Sub

    Private Sub CheckPath(ByVal fileName As String, ByVal pos As Integer)

        If Not Me.FileListBox.SelectedItem Is Nothing Then

            Dim myFile As String = docFolder & Me.FileListBox.SelectedItem.ToString()

            If System.IO.File.Exists(myFile) = False Then

                Dim msg As DialogResult = MessageBox.Show("The selected file " & Me.FileListBox.SelectedItem & " is either corrupted or does not exist" & _
                vbCr & vbCr & "Please remove it from the list", "Missing file", MessageBoxButtons.OK, _
                MessageBoxIcon.Information, MessageBoxDefaultButton.Button1)
                'If msg = Windows.Forms.DialogResult.Yes Then
                RemoveFile(Me.FileListBox.SelectedItem)

                If Me.FileListBox.Items.Count > 0 Then
                    Me.FileListBox.SelectedIndex = 0
                    Me.FileListBox.SelectedItem = pos
                    Call CheckPath(Me.FileListBox.SelectedItem, Me.FileListBox.SelectedIndex)
                End If

                'End If

            Else
                Return
            End If
        End If

    End Sub

    Private Sub RenameFile()

        'Recursively build the folder structure.
        Dim oldName As String = docFolder & Me.FileListBox.SelectedItem
        Dim myFolder As String = docFolder
        Dim index As Integer = Me.FileListBox.SelectedIndex

        Dim len As Integer = oldName.Length
        Dim pos As Integer = oldName.LastIndexOf(".")
        Dim ext As String = oldName.Substring(pos, len - pos)

        Dim newName As String = docFolder & newFile & ext

        'Copy the selected file to the selected folder
        '      System.IO.File.Copy(oldName, newName, True)

        RemoveFile(Me.FileListBox.SelectedItem)
        Me.FileListBox.Items.Insert(index, newFile & ext)
        Me.FileListBox.SelectedIndex = index

        MainMDI.StatusStrip.Text = "File successfully renamed..."

    End Sub

    Public Shared Function FindIndexInUnsortedArray(ByVal vArray As Object(), ByVal vToSearch As Object) As Boolean

        Dim retVal As Boolean = False
        Dim myArray As Array = DirectCast(vArray, Array)
        Dim found As Integer = Array.IndexOf(myArray, vToSearch)

        'If found <> -1 Then
        If found >= 0 Then
            retVal = True
        End If

        Return retVal

    End Function

    Public Sub CheckName(ByVal image As Boolean, ByVal rename As Boolean)

        Dim ErrorMsg As String = ""
        Dim nameUsed As Boolean = False

        If Not rename Then newFile = InputBox("Signature Saved as...", "Signature Name", "Signature")
        If rename Then newFile = "Signature"

        If newFile <> "" Then

            'Check if this name is already used
            If Me.FileListBox.Tag Is DBNull.Value Then Me.FileListBox.Tag = ""
            If Me.FileListBox.Tag Is Nothing Then Me.FileListBox.Tag = ""

            nameUsed = Me.FileListBox.Tag.ToString.Contains(newFile)

            'If nameUsed Then

            '    System.IO.File.Delete(newFile)

            '    ' ErrorMsg = "This name is already used. Please try another name"
            'ElseIf newFile.Contains("|") Then
            '    ErrorMsg = "The character ""|"" cannot be used as part of the file name"
            'End If

            If ErrorMsg <> "" Then
                Dim msg As DialogResult = MsgBox(ErrorMsg, MsgBoxStyle.Exclamation, "File name error")
                If msg = Windows.Forms.DialogResult.OK Then
                    Call CheckName(image, rename)
                ElseIf msg = Windows.Forms.DialogResult.Cancel Then
                    Exit Sub
                End If
            End If

            If rename Then Call RenameFile() Else Call AddFile(image) 'not image file

        Else
            MainMDI.StatusLabel.Text = "No Name supplied!"
        End If

    End Sub

    Private Sub AddFile(ByVal image As Boolean)

        'check whether there is another file with the same Name
        Dim dialog As New OpenFileDialog
        'if it is image file the filter the dialog listing
        If image Then dialog.Filter = "Pictures (*.JPG;*.JPEG;*.BMP;*.PNG;*.GIF;*.TIFF)|*.JPG;*.JPEG;*.BMP;*.PNG;*.GIF;*.TIFF"
        Dim result As DialogResult = dialog.ShowDialog
        'Check to make sure the user didn't click cancel.
        If result = Windows.Forms.DialogResult.OK Then
            'Recursively build the folder structure.
            Dim fileSource As String = dialog.FileName
            Dim len As Integer = fileSource.Length
            Dim pos As Integer = fileSource.LastIndexOf(".")
            Dim ext As String = fileSource.Substring(pos, len - pos)

            'Check whether the folder (Project) exist if not, create a new folder
            Dim MyFolder As String = docFolder
            If System.IO.Directory.Exists(MyFolder) = False Then
                System.IO.Directory.CreateDirectory(MyFolder)
            End If

            'Check whether the file exists
            Dim tempFile As String = MyFolder & newFile & ext

            If System.IO.File.Exists(tempFile) = True Then

                'Dim msg As DialogResult = MessageBox.Show("Another file with the same name exists" & vbCr & _
                '"Please try a different name", "File name error", MessageBoxButtons.OKCancel)
                'If msg = Windows.Forms.DialogResult.OK Then
                '    Call CheckName(image, False) 'not rename
                'Else
                '    Exit Sub
                'End If

            Else 'no similar file exists

                'Copy the selected file to the selected folder
                System.IO.File.Copy(fileSource, tempFile)
                Dim cTime As DateTime = System.IO.File.GetCreationTime(tempFile)

                'Assign the ListBox tag for storage
                If Me.FileListBox.Tag.ToString() = "" Then
                    Me.FileListBox.Tag = newFile & ext
                    'ReDim files(0)
                    'files(0) = Me.FileListBox.Tag
                Else

                    'Me.FileListBox.Tag &= "|" & newFile & ext

                    Me.FileListBox.Tag &= "Signature.jpeg"

                    'ReDim files(UBound(files) + 1)
                    'files = Me.FileListBox.Tag.ToString.Split("|")
                End If

                MainMDI.StatusStrip.Text = newFile & " successfully added..."

                Me.FileListBox.Items.Add(newFile & ext)
                Me.FileListBox.SelectedItem = newFile & ext

            End If

        End If

    End Sub

    Private Sub RemoveFile(ByVal file As String)

        'Confirm whether the directory is valid
        Dim filePos As Integer = Me.FileListBox.SelectedIndex
        Dim splitter As String = ""
        If filePos > 0 Then splitter = "|"

        Dim oldName As String = docFolder & Me.FileListBox.SelectedItem
        Dim myDir As String = System.IO.Path.GetDirectoryName(oldName)

        'remove the file from the ListBox
        Me.FileListBox.Items.Remove(file)

        'Remove the file from the tags
        Me.FileListBox.Tag = ""
        Dim c As Integer = 0
        For Each item As String In Me.FileListBox.Items
            If Me.FileListBox.Tag = "" Then Me.FileListBox.Tag = item Else Me.FileListBox.Tag &= "|" & item
            c += 1
        Next

        'keep the old filename in the trash been to delete when system refreshes
        If System.IO.File.Exists(oldName) = True Then
            If trashCan = "" Then trashCan = oldName Else trashCan &= "|" & oldName
            'System.IO.File.Delete(oldName)'wont work; keep file in trash until refresh
        End If

        MainMDI.StatusStrip.Text = file & " successfully deleted"

        If Me.FileListBox.Items.Count > 0 Then
            If Me.FileListBox.Items.Count - 1 > filePos Then
                Me.FileListBox.SelectedIndex = filePos
            Else
                Me.FileListBox.SelectedIndex = filePos - 1
            End If
        End If

    End Sub

    'This variable will be the loop stopper
    Private stopped As Boolean = False
    Private direction As String = "Forward"

    ''' <summary>
    ''' Starts the slide show in the backward direction
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    ''' 
    Private Sub BackButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BackPlayButton.Click

        Me.StopButton.Enabled = True
        Me.BackPlayButton.Image = Global.ChurchManagement.My.Resources.Resources.backplayed
        ' Me.BackPlayButton.Enabled = False
        Me.StopButton.Image = Global.ChurchManagement.My.Resources.Resources.stopplay
        Me.PlayButton.Image = Global.ChurchManagement.My.Resources.Resources.play
        direction = "backward"
        Call SlideShow()

    End Sub

    ''' <summary>
    ''' Stops the slideshow
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub StopButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles StopButton.Click

        Me.StopButton.Image = Global.ChurchManagement.My.Resources.Resources.stopped
        ' Me.StopButton.Enabled = False
        Me.PlayButton.Image = Global.ChurchManagement.My.Resources.Resources.play
        Me.BackPlayButton.Image = Global.ChurchManagement.My.Resources.Resources.backplay
        stopped = True

    End Sub

    Private Sub PlayButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PlayButton.Click

        Me.StopButton.Enabled = True
        Me.PlayButton.Image = Global.ChurchManagement.My.Resources.Resources.played
        ' Me.PlayButton.Enabled = False
        Me.StopButton.Image = Global.ChurchManagement.My.Resources.Resources.stopplay
        Me.BackPlayButton.Image = Global.ChurchManagement.My.Resources.Resources.backplay
        direction = "Forward"
        Call SlideShow()

    End Sub

    ''' <summary>
    ''' Initialises the timer variable and calls the slide showing procedure
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SlideShow()

        ' Run this procedure in an appropriate event.
        Call Showing()

        stopped = False
        Timer.Interval = 1500
        Timer.Enabled = True

    End Sub

    ''' <summary>
    ''' Checks system time and executes procedures in every second
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub Timer_Tick(ByVal sender As Object, ByVal e As System.EventArgs) Handles Timer.Tick

        If stopped = False Then Call Showing() Else Timer.Enabled = False

    End Sub


    ''' <summary>
    ''' Displays the slides either forward or backward depending on direction set
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub Showing()

        If direction = "Forward" Then

            Dim sel As Integer = Me.FileListBox.SelectedIndex
            If Me.FileListBox.Items.Count > sel + 1 Then
                Me.FileListBox.SelectedIndex = sel + 1
            Else 'No listed files
                Me.FileListBox.SelectedIndex = -1
            End If

        Else 'back

            Dim sel As Integer = Me.FileListBox.SelectedIndex
            If Me.FileListBox.SelectedIndex = 0 Then
                Me.FileListBox.SelectedIndex = Me.FileListBox.Items.Count - 1
            Else
                If sel > 0 Then
                    Me.FileListBox.SelectedIndex = sel - 1
                ElseIf sel = 0 Then
                    Me.FileListBox.SelectedIndex = sel 'First image
                Else

                End If

            End If

        End If

    End Sub

    ''' <summary>
    ''' Moves the visible slide either up or down depending on the position in teh list
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub MoveButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MoveButton.Click

        stopped = True

        'If Me.FileListBox.Items.Count > 0 Then
        Dim sel As Integer = Me.FileListBox.SelectedIndex
        Dim count As Integer = Me.FileListBox.Items.Count
        Dim dir As Integer = 1
        Dim rItem As String = Me.FileListBox.SelectedItem

        If sel = 0 Then

            Me.FileListBox.Items.Remove(rItem)
            Me.FileListBox.SelectedIndex = sel

            If count = 2 Then
                Me.FileListBox.Items.Add(rItem)
                Me.FileListBox.SelectedIndex = sel - 1
                Me.MoveButton.Tag = "up"
                Me.MoveButton.Image = Global.ChurchManagement.My.Resources.Resources.moveup
            Else
                Me.FileListBox.Items.Insert(Me.FileListBox.SelectedIndex + 1, rItem)
                Me.FileListBox.SelectedIndex = Me.FileListBox.SelectedIndex + 1
                Me.MoveButton.Tag = "down"
                Me.MoveButton.Image = Global.ChurchManagement.My.Resources.Resources.movedown
            End If

        ElseIf sel = 1 Then

            If Me.MoveButton.Tag = "up" Then

                Me.FileListBox.Items.Remove(rItem)
                Me.FileListBox.SelectedIndex = sel - 1

                Me.FileListBox.Items.Insert(Me.FileListBox.SelectedIndex, rItem)
                Me.FileListBox.SelectedIndex = Me.FileListBox.SelectedIndex - 1
                Me.MoveButton.Tag = "down"
                Me.MoveButton.Image = Global.ChurchManagement.My.Resources.Resources.movedown

            Else

                Me.FileListBox.Items.Remove(rItem)
                Me.FileListBox.SelectedIndex = sel

                Me.FileListBox.Items.Insert(Me.FileListBox.SelectedIndex + 1, rItem)
                Me.FileListBox.SelectedIndex = Me.FileListBox.SelectedIndex + 1
                Me.MoveButton.Tag = "down"
                Me.MoveButton.Image = Global.ChurchManagement.My.Resources.Resources.movedown

            End If

        ElseIf sel = count - 1 Then

            Me.FileListBox.Items.Remove(rItem)
            Me.FileListBox.SelectedIndex = sel - 1

            Me.FileListBox.Items.Insert(Me.FileListBox.SelectedIndex, rItem)
            Me.FileListBox.SelectedIndex = sel - 1
            Me.MoveButton.Tag = "up"
            Me.MoveButton.Image = Global.ChurchManagement.My.Resources.Resources.moveup

        ElseIf sel = count - 2 Then

            If Me.MoveButton.Tag = "up" Then

                Me.FileListBox.Items.Remove(rItem)
                Me.FileListBox.SelectedIndex = sel

                Me.FileListBox.Items.Insert(sel - 1, rItem)
                Me.FileListBox.SelectedIndex = Me.FileListBox.SelectedIndex - 2
                Me.MoveButton.Tag = "up"
                Me.MoveButton.Image = Global.ChurchManagement.My.Resources.Resources.moveup

            Else

                Me.FileListBox.Items.Remove(rItem)
                Me.FileListBox.SelectedIndex = sel

                Me.FileListBox.Items.Add(rItem)
                Me.FileListBox.SelectedIndex = Me.FileListBox.SelectedIndex + 1
                Me.MoveButton.Tag = "up"
                Me.MoveButton.Image = Global.ChurchManagement.My.Resources.Resources.moveup

            End If

        ElseIf Me.MoveButton.Tag = "down" Then

            Me.FileListBox.Items.Remove(rItem)
            Me.FileListBox.SelectedIndex = sel

            If Me.FileListBox.SelectedIndex = Me.FileListBox.Items.Count - 1 Then
                Me.FileListBox.Items.Add(rItem)
                Me.FileListBox.SelectedIndex = Me.FileListBox.SelectedIndex + 1
                Me.MoveButton.Tag = "up"
                Me.MoveButton.Image = Global.ChurchManagement.My.Resources.Resources.moveup
            Else
                Me.FileListBox.Items.Insert(Me.FileListBox.SelectedIndex + 1, rItem)
                Me.FileListBox.SelectedIndex = Me.FileListBox.SelectedIndex + 1
                Me.MoveButton.Tag = "down"
                Me.MoveButton.Image = Global.ChurchManagement.My.Resources.Resources.movedown
            End If

        ElseIf Me.MoveButton.Tag = "up" Then

            Me.FileListBox.Items.Remove(rItem)
            Me.FileListBox.SelectedIndex = sel - 1

            If Me.FileListBox.SelectedIndex = Me.FileListBox.Items.Count - 1 Then
                Me.FileListBox.Items.Add(rItem)
                Me.MoveButton.Tag = "down"
                Me.MoveButton.Image = Global.ChurchManagement.My.Resources.Resources.movedown
            Else
                Me.FileListBox.Items.Insert(sel - 1, rItem)
                Me.FileListBox.SelectedIndex = Me.FileListBox.SelectedIndex - 1
                Me.MoveButton.Tag = "up"
                Me.MoveButton.Image = Global.ChurchManagement.My.Resources.Resources.moveup
            End If

        End If

    End Sub

    Private Sub EnlargeButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EnlargeButton.Click

        stopped = True

        If Me.FileListBox.SelectedIndex = -1 Then
            MainMDI.StatusLabel.Text = "No File selected!"
        Else
            Dim frm As New EnlargeForm
            frm.Image = docFolder & Me.FileListBox.SelectedItem
            frm.ShowDialog()
        End If

    End Sub

    Private Sub LoadImage()

        If Me.FileListBox.Tag Is DBNull.Value Then Me.FileListBox.Tag = ""
        If Me.FileListBox.Tag Is Nothing Then Me.FileListBox.Tag = ""

        If Me.FileListBox.Tag <> "" Then

            Dim pic() As String = Me.FileListBox.Tag.ToString.Split("|")
            For Each p As String In pic
                Me.FileListBox.Items.Add(p)
            Next

            If Me.FileListBox.Items.Count > 0 Then Me.FileListBox.SelectedIndex = 0

        End If

    End Sub

    Private Sub FileListBox_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles FileListBox.TextChanged

        If Me.FileListBox.Items.Count = 0 Then

            Me.PlayButton.Enabled = False
            Me.BackPlayButton.Enabled = False

        ElseIf Me.FileListBox.Items.Count = 1 Then

            Me.BackPlayButton.Enabled = False
            Me.PlayButton.Enabled = False

        ElseIf Me.FileListBox.Items.Count > 1 Then

            Me.BackPlayButton.Enabled = True
            Me.PlayButton.Enabled = True

        End If

    End Sub

#End Region

    Private Sub SignsBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SignsBtn.Click
        Dim frm As New CompanyInfosign
        frm.ShowDialog()

    End Sub
End Class