
Imports System.Windows.Forms
Imports System.Data.OleDb
Imports System.Text.RegularExpressions
Imports System.Windows.Forms.TextBox
Imports System.Windows.Forms.ComboBox
Imports System.Data
Imports System.Data.SqlClient.SqlCommand
Imports System.Text
Imports iTextSharp.text
Imports System.IO

Public Class MemberDialog

    Dim docFolder As String = AppPath & "\CustomerDocs\"
    Dim newFile As String = ""

    Private _customerID As Integer
    Private _accountID As Integer
    Private _titleID As Integer
    Dim Actcount As Integer = 0
    Dim Titlecount As Integer = 0

    Dim MemberTypecount As Integer = 0
    Dim _memberType As Integer = 0

    Dim BaptismStatuscount As Integer = 0
    Dim _baptismStatus As Integer = 0

    Dim ConversionStatuscount As Integer = 0
    Dim _conversionStatus As Integer = 0

    Dim NewMyID As Integer = 0

    Dim FrmShown As Boolean = False
    Dim FrmClosing As Boolean = False

    Dim isChurch As Boolean = True

    Dim isMember As Boolean = True


#Region "Journal"

    'Journal
    Dim jisNew As Boolean = True
    Dim jmyJID As Integer
    Dim jdtd As Date = Date.Today()
    Dim jjNo As String = "Cust/Open/Bal "
    Dim jPONo As String = ""
    Dim jchqNo As String = ""
    Dim jttpID As Integer = 16 'Capital
    Dim jactID As Integer
    Dim jmainActID As Integer
    Dim jundepGp As Boolean = False
    Dim jdepTo As Boolean = True
    Dim jdepToID As Integer = 0
    Dim jDrCrID As Integer
    Dim jtAmt As Double = 0.0
    Dim jsuppID As Integer = 0
    Dim jcustID As Integer = 0
    Dim jtenID As Integer = 0
    Dim jlldID As Integer = 0
    Dim jamtpd As Double = 0.0
    Dim jbal As Double = 0.0
    Dim jamtdue As Double = 0.0
    Dim jcredits As Double = 0.0
    Dim jpymt As Double = 0.0
    Dim jnameID As Integer
    Dim jtblID As Integer = 1
    Dim jtblName As String = "Customer"
    Dim jclsID As Integer = 1
    Dim jpymthID As Integer
    Dim jaddress As String = ""
    Dim jmemo As String = ""
    Dim jcusMsg As String = ""
    Dim jbillRcd As Boolean = False
    Dim jbilled As Boolean = False
    Dim jcredit As Boolean = False
    Dim jincVAT As Boolean = False
    Dim jtoPrint As Boolean = False
    Dim junDep As Boolean = False
    Dim jdelvd As Boolean = True
    Dim jpaid As Boolean = False
    Dim jvoid As Boolean = False
    Dim jrefund As Boolean = False
    Dim jrefunded As Boolean = False
    Dim jreconciled As Boolean = False
    Dim jopening As Boolean = False
    Dim jposted As Boolean = True
    Dim jactive As Boolean = True
    Dim jFYclose As Boolean = False
    Dim jConvJID As Integer = 0
    Dim jConv As Boolean = False
    Dim jExchRate As Double = 1.0
    Dim jlinkedto As Integer = 0
    Dim jCurr As Integer = 0

    'BS
    Dim jmyBSID As Integer = 0
    Dim jjID As Integer
    Dim jitemID As Integer = 0
    Dim jdesc As String = ""
    Dim jquan As Double = 0.0
    Dim jrate As Double = 0.0
    Dim jamt As Double = 0.0
    Dim jtaxID As Integer = 0
    Dim jtaxAmt As Double
    Dim jItmactID As Integer = 0

    'ActPost
    Dim jjBSID As Integer
    Dim jjPLID As Integer
    Dim jdated As Date = Date.Today()
    Dim jPostactID As Integer
    Dim jrtnOwner As Integer
    Dim jrtnUnit As Integer

    Dim jInvNewID As Integer
    Dim jPayNewID As Integer
    Dim jRefNo As String
    Dim jInvNo As String

#End Region

#Region "Property Settings"

    Public Property DataSource() As MainDataSet
        Get
            Return MyDataSet
        End Get
        Set(ByVal value As MainDataSet)
            MyDataSet = value
        End Set
    End Property

    Public Property CustomerID() As Integer
        Get
            Return _customerID
        End Get
        Set(ByVal value As Integer)
            _customerID = value
        End Set
    End Property

    Public Property AccountID() As Integer
        Get
            Return _accountID
        End Get
        Set(ByVal value As Integer)
            _accountID = value
        End Set
    End Property

    Public Property TitleID() As Integer
        Get
            Return _titleID
        End Get
        Set(ByVal value As Integer)
            _titleID = value
        End Set
    End Property

#End Region

    Private Sub CustomerDialog_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
        MainMDI.StatusLabel.ForeColor = Color.Black

    End Sub

    Private Sub CustomerDialog_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        FrmClosing = True
    End Sub

    Private Sub CustomerDialog_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        'Me.OtherFamilyMembersTableAdapter.Fill(Me.MyDataSet.OtherFamilyMembers)
        Me.MaritalStatusTableAdapter.Fill(Me.MyDataSet.MaritalStatus)

        'Me.MyTabControl.TabPages.Remove(Me.MembershipDetailsTab)
        'If isChurch Then Me.MyTabControl.SelectedTab = Me.MembershipDetailsTab

        Me.MyTabControl.SelectedTab = Me.NotesTab
        Me.MyTabControl.SelectedTab = Me.DocumentManagementTab
        Me.MyTabControl.SelectedTab = Me.OtherFamilyMembersTab
        Me.MyTabControl.SelectedTab = Me.MembershipDetailsTab
        Me.MyTabControl.SelectedTab = Me.IdentificationTab

        Me.AccountsBindingSource.Filter = "AccountTypeID = 7"

        Me.CurrencyTableAdapter.Fill(Me.MyDataSet.Currency)
        Me.TitleTableAdapter.Fill(Me.MyDataSet.Title)
        Me.AccountsTableAdapter.Fill(Me.MyDataSet.Accounts)

        If con.State = ConnectionState.Open Then con.Close()
        Me.CustomerBindingSource.DataSource = myGetData("SELECT * FROM Customer WHERE CustomerID = " & _customerID)
        If con.State = ConnectionState.Open Then con.Close()
        Me.OtherMemberBindingSource.DataSource = myGetData("SELECT * FROM Customer WHERE CustomerID <> " & _customerID & " ORDER BY CustomerDetails")
        If con.State = ConnectionState.Open Then con.Close()
        Me.OtherFamilyMembersBindingSource.DataSource = myGetData("SELECT * FROM OtherFamilyMembers WHERE MemberID = " & _customerID & " ORDER BY ID")
        If con.State = ConnectionState.Open Then con.Close()

        If _customerID > 0 Then

            ''fill tableadapter 
            'Me.CustomerTableAdapter.Fill(Me.MyDataSet.Customer)

            'With Me.CustomerBindingSource
            '    .DataSource = MyDataSet
            '    .DataMember = "Customer"
            '    .Filter = "CustomerID = " & _customerID.ToString()
            '    .ResetBindings(True)
            'End With

            'Hide the Acts Details
            Me.ActGroupBox.Visible = False

            'Security Check for the notes
            If LoginUserRoleID = 1 Then
                Me.ProgressNotesRichTextBox.Enabled = True
                Me.PrintButton.Enabled = True
                Me.ExportButton.Enabled = True
            Else
                Me.ProgressNotesRichTextBox.Enabled = False
                Me.PrintButton.Enabled = False
                Me.ExportButton.Enabled = False
            End If

            mFamilyID = GetFieldVal("Customer", "FamilyID", "CustomerID = " & _customerID)


        End If

        FormatMe(Me.AROpeningBalTextBox)
        FormatMe(Me.ExchangeRateTextBox)

        Call LoadTitleList()
        Call LoadAccountsList()
        Call LoadMemberTypeList()
        f.FillCombo(Me.FamilyIDComboBox, "Customer", "CustomerID", mFamilyID, "CustomerDetails", "isFamily = True", False, True, True, "CustomerDetails")

        If Not _customerID > 0 Then Me.MaritalStatusIDComboBox.SelectedValue = 2

        Dim MyAcID As Integer = GetCurrentAccountID()
        Call GetCurrency(MyAcID)

        If _customerID = 0 Then
            Me.IDNoRadioButton.Checked = True
            Me.ActiveCheckBox.Checked = True
        End If

        If Me.IDNoRadioButton.Checked = True Then
            Me.IDNoTextBox.ReadOnly = False
        Else
            Me.IDNoTextBox.ReadOnly = True
            Me.IDNoTextBox.Text = ""
        End If

        If Me.PPNoRadioButton.Checked = True Then
            Me.PPNoTextBox.ReadOnly = False
        Else
            Me.PPNoTextBox.ReadOnly = True
            Me.PPNoTextBox.Text = ""
        End If

        'Load images and Documents
        Call LoadImage()

        Call dAddhandlers()

    End Sub

    Dim f As New FillClass

    Private Sub dAddhandlers()
        AddHandler OtherFamilyMembersDataGridView.MouseClick, AddressOf MouseEventsHandler
    End Sub

    Private Sub MouseEventsHandler(ByVal Control As Object, ByVal e As System.Windows.Forms.MouseEventArgs)

        Select Case Control.Name
            Case "OtherFamilyMembersDataGridView"
                If e.Button = Windows.Forms.MouseButtons.Right Then
                    Dim hit As DataGridView.HitTestInfo = OtherFamilyMembersDataGridView.HitTest(e.X, e.Y)
                    If hit.Type = DataGridViewHitTestType.Cell Then
                        Dim clickedCell As DataGridViewCell
                        clickedCell = OtherFamilyMembersDataGridView.Rows(hit.RowIndex).Cells(hit.ColumnIndex)
                        If Me.OtherFamilyMembersDataGridView.Rows(hit.RowIndex).Selected = True Then
                            Me.dgvContextMenu.Show(Me.OtherFamilyMembersDataGridView, New Point(e.X, e.Y))
                        Else
                            If My.Computer.Keyboard.ShiftKeyDown Or My.Computer.Keyboard.CtrlKeyDown Then
                                Me.OtherFamilyMembersDataGridView.Rows(hit.RowIndex).Selected = True
                            Else
                                Me.OtherFamilyMembersDataGridView.ClearSelection()
                                Me.OtherFamilyMembersDataGridView.Rows(hit.RowIndex).Selected = True
                            End If
                            Me.dgvContextMenu.Show(Me.OtherFamilyMembersDataGridView, New Point(e.X, e.Y))
                        End If

                    ElseIf hit.Type = DataGridViewHitTestType.ColumnHeader Then
                        'AdvancedDataGridView_SelectionChanged occurs: set the buttons enable/disable states
                        'Me.colContextMenu.Show(Me.AccountsDataGridView, New Point(e.X, e.Y))
                    End If
                End If
        End Select

    End Sub

    Private Sub CustomerDialog_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown

        If Me.ConvertedCheckBox.Checked Then
            Me.DateOfConversionDateTimePicker.Enabled = True
        Else
            Me.DateOfConversionDateTimePicker.Enabled = False
        End If
        If Me.BaptistCheckBox.Checked Then
            Me.DateOfBaptismDateTimePicker.Enabled = True
        Else
            Me.DateOfBaptismDateTimePicker.Enabled = False
        End If

        Call UpdateOtherMemberName()

        If _customerID = 0 Or Me.CloneCheckBox.Checked Then Me.SplitContainer2.Panel2Collapsed = True

        FrmShown = True

    End Sub

    Private Sub UpdateOtherMemberName()

        If con.State = ConnectionState.Closed Then con.Open()
        Dim Rows As New OleDbCommand
        Dim dr As OleDbDataReader
        Dim i As Integer = 0
        Dim rws As Integer = Me.OtherFamilyMembersDataGridView.RowCount - 1

        Dim IDIndx As Integer = Me.dgvID.DisplayIndex
        Dim OtherMemberIndx As Integer = Me.dgvOtherMemberID.DisplayIndex
        Dim OtherMemberNamIndx As Integer = Me.dgvMemberName.DisplayIndex
        Dim MyID As Integer = 0

        Dim FNam As String = ""
        Dim SNam As String = ""
        Dim MNam As String = ""

        Do While i < rws

            If Me.CloneCheckBox.Checked Then Me.OtherFamilyMembersDataGridView(IDIndx, i).Value = 0

            If Me.OtherFamilyMembersDataGridView(IDIndx, i).Value Is DBNull.Value Then
                Me.OtherFamilyMembersDataGridView(IDIndx, i).Value = 0
            End If
            If Me.OtherFamilyMembersDataGridView(IDIndx, i).Value Is Nothing Then
                Me.OtherFamilyMembersDataGridView(IDIndx, i).Value = 0
            End If

            If Me.OtherFamilyMembersDataGridView(OtherMemberIndx, i).Value Is DBNull.Value Then
                Me.OtherFamilyMembersDataGridView(OtherMemberIndx, i).Value = 0
            End If
            If Me.OtherFamilyMembersDataGridView(OtherMemberIndx, i).Value Is Nothing Then
                Me.OtherFamilyMembersDataGridView(OtherMemberIndx, i).Value = 0
            End If
            MyID = Me.OtherFamilyMembersDataGridView(OtherMemberIndx, i).Value
            Dim Str As String = "SELECT * FROM Customer WHERE CustomerID = " & MyID & " ORDER BY FirstName"

            Rows.CommandText = Str
            Rows.Connection = con
            dr = Rows.ExecuteReader()

            Do While dr.Read()
                If Not dr("FirstName") Is DBNull.Value Then FNam = dr("FirstName")
                If Not dr("MiddleName") Is DBNull.Value Then MNam = dr("MiddleName")
                If Not dr("Surname") Is DBNull.Value Then SNam = dr("Surname")
                Exit Do
            Loop
            If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()
            Rows.Dispose()

            Me.OtherFamilyMembersDataGridView.CurrentRow.Cells(OtherMemberNamIndx).Value = FNam & " " & MNam & " " & SNam

            i += 1
        Loop

        If con.State = ConnectionState.Open Then con.Close()

    End Sub

#Region "Customer Buttons"

    Private Function SaveCustomer(ByVal isNew As Boolean, _
                                ByVal MyID As Integer, _
                                ByVal TitleID As Integer, _
                                ByVal Surname As String, _
                                ByVal FirstName As String, _
                                ByVal MiddleName As String, _
                                ByVal CompanyName As String, _
                                ByVal LegalName As String, _
                                ByVal POBox As String, _
                                ByVal PostalCode As String, _
                                ByVal Estate As String, _
                                ByVal Road As String, _
                                ByVal Town As String, _
                                ByVal Tel As String, _
                                ByVal Fax As String, _
                                ByVal Email As String, _
                                ByVal Website As String, _
                                ByVal IDNo As String, _
                                ByVal PPNo As String, _
                                ByVal Active As Boolean, _
                                ByVal CustomerDetails As String, _
                                ByVal ExchangeRate As Double, _
                                ByVal ARID As Integer, _
                                ByVal AROpeningBal As Double, _
                                ByVal AcRecievableID As Integer, _
                                ByVal AttachedDocuments As String, _
                                ByVal MaritalStatusID As Integer, _
                                ByVal MaritalDesc As String, _
                                ByVal SpecialCondition As String, _
                                ByVal Baptist As Boolean, _
                                ByVal BaptismDate As Date, _
                                ByVal BaptismPlace As String, _
                                ByVal Converted As Boolean, _
                                ByVal ConversionDate As Date, _
                                ByVal ConversionCircumstances As String, _
                                ByVal LocalChurch As String, _
                                ByVal LocalChurchParticipation As String, _
                                ByVal Gifts As String, _
                                ByVal Occupation As String, _
                                ByVal Employer As String, _
                                ByVal EmployerAddress As String, _
                                ByVal DateJoined As Date, _
                                ByVal PreviousChurch As String, _
                                ByVal MinistryOfInterest As String, _
                                ByVal MemberType As Integer, _
                                ByVal DateOfBirth As Date, _
                                ByVal ProgressNotes As String, _
                                ByVal Interests As String, _
                                ByVal Hobby As String, _
                                ByVal isIDNo As Boolean, _
                                ByVal RefNo As String, _
                                ByVal isFamily As String, _
                                ByVal FamilyID As Integer, _
                                ByVal isPPNo As Boolean) As Integer


        Dim RecAffected As Integer = 0

        If con.State = ConnectionState.Closed Then con.Open()

        'Dim NewCon As New OleDbConnection(GetConString)
        'If NewCon.State = ConnectionState.Closed Then NewCon.Open()

        Try

            If isNew Then

                Dim NewRows As New OleDbCommand

                Dim str As String = "INSERT INTO Customer (TitleID, " & _
                    "Surname, " & _
                    "FirstName, " & _
                    "MiddleName, " & _
                    "CompanyName, " & _
                    "LegalName, " & _
                    "POBox, " & _
                    "PostalCode, " & _
                    "Estate, " & _
                    "Road, " & _
                    "Town, " & _
                    "Tel, " & _
                    "Fax, " & _
                    "Email, " & _
                    "Website, " & _
                    "IDNo, " & _
                    "PPNo, " & _
                    "Active, " & _
                    "CustomerDetails, " & _
                    "ExchangeRate, " & _
                    "ARID, " & _
                    "AROpeningBal, " & _
                    "AcRecievableID, " & _
                    "AttachedDocuments, " & _
                    "MaritalStatusID, " & _
                    "MaritalDesc, " & _
                    "SpecialCondition, " & _
                    "Baptist, " & _
                    "BaptismDate, " & _
                    "BaptismPlace, " & _
                    "Converted, " & _
                    "ConversionDate, " & _
                    "ConversionCircumstances, " & _
                    "LocalChurch, " & _
                    "LocalChurchParticipation, " & _
                    "Gifts, " & _
                    "Occupation, " & _
                    "Employer, " & _
                    "EmployerAddress, " & _
                    "DateJoined, " & _
                    "PreviousChurch, " & _
                    "MinistryOfInterest, " & _
                    "MemberType, " & _
                    "DateOfBirth, " & _
                    "ProgressNotes, " & _
                    "Interests, " & _
                    "Hobby, " & _
                    "RefNo, " & _
                    "isMember, " & _
                    "isIDNo, " & _
                    "isPPNo, " & _
                    "isFamily, " & _
                    "FamilyID, " & _
                    "CompanyID, " & _
                    "LastEdited" & _
                    ") VALUES (" & TitleID & _
                    ", """ & Surname & _
                    """, """ & FirstName & _
                    """, """ & MiddleName & _
                    """, """ & CompanyName & _
                    """, """ & LegalName & _
                    """, """ & POBox & _
                    """, """ & PostalCode & _
                    """, """ & Estate & _
                    """, """ & Road & _
                    """, """ & Town & _
                    """, """ & Tel & _
                    """, """ & Fax & _
                    """, """ & Email & _
                    """, """ & Website & _
                    """, """ & IDNo & _
                    """, """ & PPNo & _
                    """, " & Active & _
                    ", """ & CustomerDetails & _
                    """, " & ExchangeRate & _
                    ", " & ARID & _
                    ", " & AROpeningBal & _
                    ", " & ARID & _
                    ", """ & AttachedDocuments & _
                    """, " & MaritalStatusID & _
                    ", """ & MaritalDesc & _
                    """, """ & SpecialCondition & _
                    """, " & Baptist & _
                    ", '" & BaptismDate & _
                    "', """ & BaptismPlace & _
                    """, " & Converted & _
                    ", '" & ConversionDate & _
                    "', """ & ConversionCircumstances & _
                    """, """ & LocalChurch & _
                    """, """ & LocalChurchParticipation & _
                    """, """ & Gifts & _
                    """, """ & Occupation & _
                    """, """ & Employer & _
                    """, """ & EmployerAddress & _
                    """, '" & DateJoined & _
                    "', """ & PreviousChurch & _
                    """, """ & MinistryOfInterest & _
                    """, " & MemberType & _
                    ", '" & DateOfBirth & _
                    "', """ & ProgressNotes & _
                    """, """ & Interests & _
                    """, """ & Hobby & _
                    """, """ & RefNo & _
                    """, " & True & _
                    ", " & isIDNo & _
                    ", " & isPPNo & _
                    ", " & isFamily & _
                    ", " & FamilyID & _
                    ", " & MyCompanyID & _
                    ", '" & Date.Now() & "')"

                NewRows.CommandText = str
                NewRows.Connection = con
                RecAffected = NewRows.ExecuteNonQuery()

            Else

                'EDITED
                Dim EditRows As New OleDbCommand("UPDATE Customer SET " & _
                                                 "TitleID = " & TitleID & _
                                                 ", Surname = """ & Surname & _
                                                 """, FirstName = """ & FirstName & _
                                                 """, MiddleName = """ & MiddleName & _
                                                 """, CompanyName = """ & CompanyName & _
                                                 """, LegalName = """ & LegalName & _
                                                 """, POBox = """ & POBox & _
                                                 """, PostalCode = """ & PostalCode & _
                                                 """, Estate = """ & Estate & _
                                                 """, Road = """ & Road & _
                                                 """, Town = """ & Town & _
                                                 """, Tel = """ & Tel & _
                                                 """, Fax = """ & Fax & _
                                                 """, Email = """ & Email & _
                                                 """, Website = """ & Website & _
                                                 """, IDNo = """ & IDNo & _
                                                 """, PPNo = """ & PPNo & _
                                                 """, Active = " & Active & _
                                                 ", CustomerDetails = """ & CustomerDetails & _
                                                 """, AttachedDocuments = """ & AttachedDocuments & _
                                                 """, MaritalStatusID = " & MaritalStatusID & _
                                                 ", MaritalDesc = """ & MaritalDesc & _
                                                 """, SpecialCondition = """ & SpecialCondition & _
                                                 """, Baptist = " & Baptist & _
                                                 ", BaptismDate = '" & BaptismDate & _
                                                 "', BaptismPlace = """ & BaptismPlace & _
                                                 """, Converted = " & Converted & _
                                                 ", ConversionDate = '" & ConversionDate & _
                                                 "', ConversionCircumstances = """ & ConversionCircumstances & _
                                                 """, LocalChurch = """ & LocalChurch & _
                                                 """, LocalChurchParticipation = """ & LocalChurchParticipation & _
                                                 """, Gifts = """ & Gifts & _
                                                 """, Occupation = """ & Occupation & _
                                                 """, Employer = """ & Employer & _
                                                 """, EmployerAddress = """ & EmployerAddress & _
                                                 """, DateJoined = '" & DateJoined & _
                                                 "', PreviousChurch = """ & PreviousChurch & _
                                                 """, MinistryOfInterest = """ & MinistryOfInterest & _
                                                 """, MemberType = " & MemberType & _
                                                 ", DateOfBirth = '" & DateOfBirth & _
                                                 "', ProgressNotes = """ & ProgressNotes & _
                                                 """, Interests = """ & Interests & _
                                                 """, Hobby = """ & Hobby & _
                                                 """, isMember = " & True & _
                                                 ", isIDNo = " & isIDNo & _
                                                 ", isPPNo = " & isPPNo & _
                                                 ", isFamily = " & isFamily & _
                                                 ", FamilyID = " & FamilyID & _
                                                 ", LastEdited = '" & Date.Now() & "' WHERE (CustomerID = " & MyID & ")", con)

                RecAffected = EditRows.ExecuteNonQuery()

            End If


        Catch ex As Exception
            MessageBox.Show("Error! " & ex.Message)
        End Try

        If con.State = ConnectionState.Open Then con.Close()

        Return RecAffected

    End Function

    Dim IDNoInvalid As Boolean = False
    Dim PPNoInvalid As Boolean = False

    Private Function CheckMemberValidations(ByVal ID As Integer) As Boolean

        Dim Valid As Boolean = True

        IDNoInvalid = False
        PPNoInvalid = False

        Dim NewCon As New OleDbConnection(GetConString)
        If NewCon.State = ConnectionState.Closed Then NewCon.Open()
        Dim MyRow As New OleDbCommand
        Dim dr As OleDbDataReader
        Dim Str As String = ""
        Dim Exist As Boolean = False

        If Me.IDNoRadioButton.Checked = True Then
            If Me.IDNoTextBox.Text <> "" Then Exist = True
            Str = "SELECT Count(*) AS RowCount FROM Customer WHERE isMember = True And CustomerID <> " & ID & " And IDNo = '" & Me.IDNoTextBox.Text & "'"
        End If

        If Me.PPNoRadioButton.Checked = True Then
            If Me.PPNoTextBox.Text <> "" Then Exist = True
            Str = "SELECT Count(*) AS RowCount FROM Customer WHERE isMember = True And CustomerID <> " & ID & " And PPNo = '" & Me.PPNoTextBox.Text & "'"
        End If

        If Exist Then
            MyRow.CommandText = Str
            MyRow.Connection = NewCon
            dr = MyRow.ExecuteReader()
            Dim tRows As Integer = 0
            Do While dr.Read()
                tRows = dr("RowCount")
                Exit Do
            Loop
            If tRows > 0 Then
                Valid = False

                If Me.IDNoRadioButton.Checked = True Then
                    Me.IDNoRadioButton.ForeColor = Color.Red
                    IDNoInvalid = True
                End If

                If Me.PPNoRadioButton.Checked = True Then
                    Me.PPNoRadioButton.ForeColor = Color.Red
                    PPNoInvalid = True
                End If
            End If
        End If

        If NewCon.State = ConnectionState.Open Then NewCon.Close()



        'MainMDI.CustomerTableAdapter.Fill(MainMDI.MyDataSet.Customer)
        'Dim MyRow As MainDataSet.CustomerRow

        'Dim SchStr As String = ""
        'If Me.IDNoRadioButton.Checked = True Then SchStr = "CustomerID <> " & ID & " And IDNo = '" & Me.IDNoTextBox.Text & "'"
        'If Me.PPNoRadioButton.Checked = True Then SchStr = "CustomerID <> " & ID & " And PPNo = '" & Me.PPNoTextBox.Text & "'"

        'For Each MyRow In MainMDI.MyDataSet.Customer.Select(SchStr)

        '    Valid = False

        '    If Me.IDNoRadioButton.Checked = True Then
        '        Me.IDNoRadioButton.ForeColor = Color.Red
        '        IDNoInvalid = True
        '    End If

        '    If Me.PPNoRadioButton.Checked = True Then
        '        Me.PPNoRadioButton.ForeColor = Color.Red
        '        PPNoInvalid = True
        '    End If

        '    Exit For

        'Next

        Return Valid

    End Function

    Private Sub IDNoRadioButton_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles IDNoRadioButton.CheckedChanged

        Me.IDNoRadioButton.ForeColor = Color.Black
        Me.PPNoRadioButton.ForeColor = Color.Black

        If Me.IDNoRadioButton.Checked = True Then
            Me.IDNoTextBox.ReadOnly = False
        Else
            Me.IDNoTextBox.ReadOnly = True
            Me.IDNoTextBox.Text = ""
        End If

    End Sub

    Private Sub PPNoRadioButton_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PPNoRadioButton.CheckedChanged

        Me.IDNoRadioButton.ForeColor = Color.Black
        Me.PPNoRadioButton.ForeColor = Color.Black

        If Me.PPNoRadioButton.Checked = True Then
            Me.PPNoTextBox.ReadOnly = False
        Else
            Me.PPNoTextBox.ReadOnly = True
            Me.PPNoTextBox.Text = ""
        End If

    End Sub
    Private Sub DialogCustomerSaveButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveButton.Click

        If appCRM = False Then
            Dim Result As DialogResult = MessageBox.Show("You need to to buy CRM to access this module!" & vbCrLf & _
                            "Do you want to buy now?", "RafikiERP Consulting Group", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            If Result = Windows.Forms.DialogResult.Yes Then
                Try
                    Process.Start("http://rafikierpconsulting.com/TalkToUs")
                Catch ex As Exception
                    MsgBox("This Process encountered an Error! " & "(" & ex.Message & ")", MsgBoxStyle.Exclamation, "Error!")
                End Try
            End If
            Exit Sub
        End If


        If _customerID = 0 Or Me.CloneCheckBox.Checked = True Then
            If CheckCustomerNo() = True Then Exit Sub
        End If

        'If isChurch Then Me.MyTabControl.SelectedTab = Me.MembershipDetailsTab
        Me.MyTabControl.SelectedTab = Me.NotesTab
        Me.MyTabControl.SelectedTab = Me.DocumentManagementTab
        Me.MyTabControl.SelectedTab = Me.OtherFamilyMembersTab
        Me.MyTabControl.SelectedTab = Me.MembershipDetailsTab
        Me.MyTabControl.SelectedTab = Me.IdentificationTab

        Dim Title As String = Me.TitleIDComboBox.Text
        Dim Sname As String = Me.SurnameTextBox.Text
        Dim Fname As String = Me.FirstNameTextBox.Text

        FormatMe(Me.AROpeningBalTextBox)

        If Me.ExchangeRateTextBox.Visible = True Then
            If Me.ExchangeRateTextBox.Text <= 0 Then
                System.Console.Beep()
                MainMDI.StatusLabel.Text = "Exchange Rate should be greater than Zero"
                Exit Sub

            End If
            ExRate = Me.ExchangeRateTextBox.Text
        Else
            Me.ExchangeRateTextBox.Text = 1
            FormatMe(Me.ExchangeRateTextBox)
            ExRate = 1.0
        End If

        ' Validate phone number
        If Not ValidatePhoneNumber() Then
            Exit Sub
        End If

        ' Format the phone number before saving
        FormatPhoneNumber()

        ' Now save the record


        If CustomerValidate() = True Then

            Dim ID As Integer = _customerID
            If Me.CloneCheckBox.Checked = True Then ID = 0

            If CheckMemberValidations(ID) = False Then
                System.Console.Beep()
                'Dim result As DialogResult
                If IDNoInvalid = True Then
                    MessageBox.Show("There is another member with the same ID No!", "ID No Conflict", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Me.IDNoTextBox.Focus()
                End If

                If PPNoInvalid = True Then
                    MessageBox.Show("There is another member with the same Passport No!", "Passport No Conflict", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Me.PPNoTextBox.Focus()
                End If

                Exit Sub
            End If

            Dim m_TypedDataSet As New TypedDataset
            m_TypedDataSet = New TypedDataset

            'Populate values to save to the account posting
            JournDate = Date.Now()
            OBJournNoGen = "Cust/Open/Bal "
            _OBTransType = 16

            JournTableName = "Customer"
            JournTableID = 1
            JournARAmt = Me.AROpeningBalTextBox.Text
            JournAccountID2 = 2 'Equity account
            JFYClosed = False
            _OBPosting = True
            _OBClosedFY = False

            'check if it is clone
            If Me.CloneCheckBox.Checked = True Then 'this is a clone
                _customerID = 0
            End If

            Dim isNewRec As Boolean = False
            If _customerID = 0 Then 'new record
                isNewRec = True
            End If


            Dim TitleID As Integer = GetCurrentTitleID()
            Dim Surname As String = Me.SurnameTextBox.Text
            Dim FirstName As String = Me.FirstNameTextBox.Text
            Dim MiddleName As String = Me.MiddleNameTextBox.Text
            Dim CompanyName As String = Me.CompanyNameTextBox.Text
            Dim LegalName As String = "" 'Me.LegalNameTextBox.Text
            Dim POBox As String = Me.POBoxTextBox.Text
            Dim PostalCode As String = Me.PostalCodeTextBox.Text
            Dim Estate As String = Me.EstateTextBox.Text
            Dim Road As String = Me.RoadTextBox.Text
            Dim Town As String = Me.TownTextBox.Text
            Dim Tel As String = Me.TelTextBox.Text
            Dim Fax As String = Me.FaxTextBox.Text
            Dim Email As String = Me.EmailTextBox.Text
            Dim Website As String = Me.WebsiteTextBox.Text
            Dim IDNo As String = Me.IDNoTextBox.Text
            Dim PPNo As String = Me.PPNoTextBox.Text
            Dim Active As Boolean = Me.ActiveCheckBox.Checked
            Dim CustomerDetails As String = Fname & " " & Sname & " " & Me.MiddleNameTextBox.Text

            Dim ExchangeRate As Double = 0.0
            Dim ARID As Integer = 0
            Dim AROpeningBal As Double = 0.0

            If isNewRec Then
                ExchangeRate = Me.ExchangeRateTextBox.Text
                ARID = GetCurrentAccountID()
                AROpeningBal = Me.AROpeningBalTextBox.Text
            End If
            Dim AcRecievableID As Integer = ARID 'GetCurrentAccountID()

            If Me.FileListBox.Tag Is DBNull.Value Then Me.FileListBox.Tag = ""
            If Me.FileListBox.Tag Is Nothing Then Me.FileListBox.Tag = ""
            Dim AttachedDocuments As String = Me.FileListBox.Tag

            'Membership
            Dim MaritalStatusID As Integer = Me.MaritalStatusIDComboBox.SelectedValue
            Dim MaritalDesc As String = Me.MaritalDescTextBox.Text

            Dim SpecialCondition As String = Me.SpecialConditionTextBox.Text
            Dim Baptist As Boolean = Me.BaptistCheckBox.Checked
            Dim BaptismDate As Date = Me.DateOfBaptismDateTimePicker.Value.Date()
            Dim BaptismPlace As String = Me.PlaceOfBaptismTextBox.Text
            Dim Converted As Boolean = Me.ConvertedCheckBox.Checked
            Dim ConversionDate As Date = Me.DateOfConversionDateTimePicker.Value.Date()
            Dim ConversionCircumstances As String = Me.ConversionTestmonyTextBox.Text
            Dim LocalChurch As String = Me.LocalChurchTextBox.Text
            Dim LocalChurchParticipation As String = Me.LocalChurchParticipationTextBox.Text
            Dim Gifts As String = Me.GiftsTextBox.Text

            Dim Occupation As String = Me.OccupationTextBox.Text
            Dim Employer As String = Me.EmployerTextBox.Text
            Dim EmployerAddress As String = Me.EmployerAddressTextBox.Text

            Dim DateJoined As Date = Me.DateJoinedDateTimePicker.Value.Date
            Dim PreviousChurch As String = Me.PreviousChurchTextBox.Text
            Dim MinistryOfInterest As String = Me.MinistryofInterestTextBox.Text
            Dim MemberType As Integer = GetCurrentMemberTypeID()

            Dim DateOfBirth As Date = Me.DateOfBirthDateTimePicker.Value.Date
            Dim ProgressNotes As String = Me.ProgressNotesRichTextBox.Text

            Dim Interests As String = Me.InterestsTextBox.Text
            Dim Hobby As String = Me.HobbiesTextBox.Text

            Dim isIDNo As Boolean = Me.IDNoRadioButton.Checked
            Dim isPPNo As Boolean = Me.PPNoRadioButton.Checked
            Dim RefNo As String = "G"
            Dim rowsAffected As Integer = 0

            mFamilyID = f.SelectedID(Me.FamilyIDComboBox)
            Dim isFamily As Boolean = False

            If Me.isFamilyCheckBox.Checked Then
                isFamily = False

            Else
                isFamily = True

            End If
            RefNo = Me.RefNoTextBox.Text

            rowsAffected = SaveCustomer(isNewRec, _
                                _customerID, _
                                 TitleID, _
                                 Surname, _
                                 FirstName, _
                                 MiddleName, _
                                 CompanyName, _
                                 LegalName, _
                                 POBox, _
                                 PostalCode, _
                                 Estate, _
                                 Road, _
                                 Town, _
                                 Tel, _
                                 Fax, _
                                 Email, _
                                 Website, _
                                 IDNo, _
                                 PPNo, _
                                 Active, _
                                 CustomerDetails, _
                                 ExchangeRate, _
                                 ARID, _
                                 AROpeningBal, _
                                 AcRecievableID, _
                                 AttachedDocuments, _
                                 MaritalStatusID, _
                                 MaritalDesc, _
                                 SpecialCondition, _
                                 Baptist, _
                                 BaptismDate, _
                                 BaptismPlace, _
                                 Converted, _
                                 ConversionDate, _
                                 ConversionCircumstances, _
                                 LocalChurch, _
                                 LocalChurchParticipation, _
                                 Gifts, _
                                 Occupation, _
                                 Employer, _
                                 EmployerAddress, _
                                 DateJoined, _
                                 PreviousChurch, _
                                 MinistryOfInterest, _
                                 MemberType, _
                                 DateOfBirth, _
                                 ProgressNotes, _
                                 Interests, _
                                 Hobby, _
                                 isIDNo, _
                                 RefNo, _
                                 isPPNo, isFamily, mFamilyID)

            If con.State = ConnectionState.Open Then con.Close()

            If rowsAffected > 0 Then

                MainMDI.StatusLabel.Text = "Record successfully Updated."

                If isNewRec Then
                    NewMyID = m_TypedDataSet.GetCustomerNewID
                    JournNameID = m_TypedDataSet.GetCustomerNewID
                    'Posting Opening Balances
                    JournMemo = Title & " " & Sname & "'s" & " A/R Opening balance as on " & Date.Today()
                    JournAmount = Me.AROpeningBalTextBox.Text
                    jdtd = Date.Today()
                    jcustID = NewMyID
                    jactID = GetCurrentAccountID()
                    If con.State = ConnectionState.Open Then con.Close()

                    If RefNo = "" Then Call MemberNoGen(NewMyID, Me.RefNoTextBox.Text)

                    If con.State = ConnectionState.Open Then con.Close()
                    If JournAmount <> 0 Then
                        Call CreateDeposits(JournMemo, JournAmount)
                    End If
                    If con.State = ConnectionState.Open Then con.Close()
                Else
                    NewMyID = _customerID
                    JournNameID = Me.CustomerIDTextBox.Text
                    _JournActID = 0

                    If RefNo = "" Then Call MemberNoGen(NewMyID, Me.RefNoTextBox.Text)

                End If
                Call SaveOtherFamilyMembers(NewMyID)
            Else
                MainMDI.StatusLabel.Text = "Problem updating Record."
            End If

            Call RefreshMemberList()
            Me.Close()

        End If

    End Sub

    Private Sub SaveOtherFamilyMembers(ByVal MyID As Integer)

        If con.State = ConnectionState.Closed Then con.Open()
        Dim Rows As New OleDbCommand
        Dim str As String = ""
        Dim i As Integer = 0
        Dim rws As Integer = Me.OtherFamilyMembersDataGridView.RowCount - 1
        Dim ID As Integer = 0
        Dim OtherMemberID As Integer = 0
        Dim Rlship As String = ""

        Do While i < rws

            ID = Me.OtherFamilyMembersDataGridView(Me.dgvID.DisplayIndex, i).Value
            OtherMemberID = Me.OtherFamilyMembersDataGridView(Me.dgvOtherMemberID.DisplayIndex, i).Value
            Rlship = Me.OtherFamilyMembersDataGridView(Me.dgvRelationship.DisplayIndex, i).Value
            Dim Exist As Boolean = CheckOtherMemberExist(ID)

            If Not Exist Then
                str = "INSERT INTO OtherFamilyMembers (" & _
                                                 "MemberID, " & _
                                                 "OtherMemberID, " & _
                                                 "Relationship, " & _
                                                 "LastUpdated)" & _
                                                 " VALUES (" & MyID & ", " & _
                                                 OtherMemberID & ", """ & _
                                                 Rlship & """, '" & _
                                                 Date.Now() & "')"
            Else
                str = "UPDATE OtherFamilyMembers SET MemberID = " & MyID & _
                                                                 ", OtherMemberID = " & OtherMemberID & _
                                                                 ", Relationship = """ & Rlship & _
                                                                 """, LastUpdated = '" & Date.Now() & _
                                                                 "' WHERE (ID = " & ID & ")"
            End If

            Rows.CommandText = str
            Rows.Connection = con
            Rows.ExecuteNonQuery()

            Rows.Dispose()
            i += 1
        Loop

        If con.State = ConnectionState.Open Then con.Close()

    End Sub

    Private Function CheckOtherMemberExist(ByVal MyID) As Boolean

        Dim Exist As Boolean = False

        Dim rows As New OleDbCommand
        Dim dr As OleDbDataReader

        If con.State = ConnectionState.Closed Then con.Open()
        Dim Str As String = "SELECT Count(*) AS RowCount FROM OtherFamilyMembers WHERE ID = " & MyID
        rows.CommandText = Str
        rows.Connection = con
        Dim I As Boolean = False
        dr = rows.ExecuteReader()
        Dim tRows As Integer = 0
        Do While dr.Read()
            tRows = dr("RowCount")
            Exit Do
        Loop
        If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()

        If tRows > 0 Then Exist = True

        Return Exist

    End Function

    Private Sub DialogCustomerCancelButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CancelBtn.Click

        MainMDI.StatusLabel.Text = "Ready"
        Me.Close()

    End Sub

    Private Sub CreateDeposits(ByVal MyPassMemo As String, ByVal MyAmt As Double)

        Dim MyPassAmt As Double = 0

        If MyAmt > 0 Then
            MyPassAmt = MyAmt
        Else
            MyPassAmt = MyAmt * -1
            jactID = 45 'Prepayments
        End If

        Dim MyPassAmtDue As Double = MyPassAmt
        If MyPassAmtDue < 0 Then MyPassAmtDue = 0.0

        jjNo = "Cust/Open/Bal "
        jttpID = 16 'capitalisation

        jtAmt = MyPassAmt
        jnameID = jcustID



        ''''''TEST CODE

        jaddress = " "
        jmemo = MyPassMemo
        jdesc = MyPassMemo

        jcusMsg = "Rental"
        jquan = 1
        jrate = jtAmt
        jamt = jtAmt

        Dim frmDate As Date = Date.Today()
        Dim toDate As Date = Date.Today()
        Dim IsRental As Boolean = False

        If MyPassAmtDue <= 0.0 Then
            jpaid = True
            jrefund = True
        Else
            jpaid = False
            jrefund = False
        End If

        jamtdue = MyPassAmtDue
        jExchRate = ExRate
        Curr = FCurrencyID

        Call SaveJournal(jisNew, 0, jdtd, jjNo, jPONo, jchqNo, jttpID, jactID, jundepGp, jdepTo, jdepToID, 1, jtAmt, jsuppID, jcustID, jtenID, jlldID, jamtpd, jbal, jamtdue, jcredits, 0.0, jpymt, jnameID, jtblID, jtblName, jclsID, jpymthID, jaddress, jmemo, jcusMsg, jbillRcd, jbilled, jcredit, jincVAT, jtoPrint, junDep, jdelvd, jpaid, jvoid, jrefund, jrefunded, jreconciled, jopening, jposted, jactive, jFYclose, jConvJID, jConv, jExchRate, jCurr)

        Dim m_TypedDataSet As New TypedDataset
        m_TypedDataSet = New TypedDataset
        jmyJID = m_TypedDataSet.GetJournalNewID

        jjNo = TransactionSerialGen(jmyJID, jttpID)
        jjBSID = 0
        jjPLID = 0
        jInvNo = jjNo

        If MyAmt > 0 Then

            Call SaveActPosting(jisNew, jmyJID, jdesc, jjBSID, jjPLID, jjNo, jdtd, jttpID, jactID, 1, jtAmt, jposted, jFYclose, jnameID, jtblID, jtblName, LoginStaffID, jreconciled, jExchRate, jCurr)
            'Cr Capital: Increases capital
            jactID = 2 'Capital Account
            Call SaveActPosting(jisNew, jmyJID, jdesc, jjBSID, jjPLID, jjNo, jdtd, jttpID, jactID, 2, jtAmt, jposted, jFYclose, jnameID, jtblID, jtblName, LoginStaffID, jreconciled, jExchRate, jCurr)

        Else

            Call SaveActPosting(jisNew, jmyJID, jdesc, jjBSID, jjPLID, jjNo, jdtd, jttpID, jactID, 2, jtAmt, jposted, jFYclose, jnameID, jtblID, jtblName, LoginStaffID, jreconciled, jExchRate, jCurr)
            'Cr Capital: Increases capital
            jactID = 2 'Capital Account
            Call SaveActPosting(jisNew, jmyJID, jdesc, jjBSID, jjPLID, jjNo, jdtd, jttpID, jactID, 1, jtAmt, jposted, jFYclose, jnameID, jtblID, jtblName, LoginStaffID, jreconciled, jExchRate, jCurr)

        End If


    End Sub

    Private Sub RefNoGen(ByVal JID As Integer, ByVal No As String)

        Dim frm As New MainMDI
        Dim MyRef As String = No & JID
        jjNo = MyRef
        frm.JournalTableAdapter.Fill(frm.MyDataSet.Journal)
        Dim MyRow As MainDataSet.JournalRow
        MyRow = frm.MyDataSet.Journal.FindByJournalID(JID)

        If Not MyRow Is Nothing Then

            With MyRow
                .BeginEdit()
                .JournalNo = MyRef
                .EndEdit()
            End With
            frm.JournalTableAdapter.Update(frm.MyDataSet)

        End If

    End Sub

    Private Sub MemberNoGen(ByVal MyID As Integer, ByVal mNo As String)

        Dim RefExt As String = ""
        Dim IDLength As Integer = MyID.ToString.Length
        Select Case IDLength
            Case 1
                RefExt = "0000" & MyID
            Case 2
                RefExt = "000" & MyID
            Case 3
                RefExt = "00" & MyID
            Case 4
                RefExt = "0" & MyID
            Case Else
                RefExt = MyID
        End Select

        Dim RefNo As String = ""
        Dim MemberType As Integer = GetCurrentMemberTypeID()

        If MemberType = 2 Then
            RefNo = "SB" & "-" & RefExt
        ElseIf MemberType = 1 Then

        Else

            RefNo = "GS" & "-" & RefExt

        End If

        If con.State = ConnectionState.Closed Then con.Open()
        Dim Rows As New OleDbCommand

        Dim Str As String = "UPDATE Customer SET RefNo = """ & RefNo & _
                                                 """ WHERE (CustomerID = " & MyID & ")"

        Rows.CommandText = Str
        Rows.Connection = con
        Rows.ExecuteNonQuery()

        If con.State = ConnectionState.Open Then con.Close()

    End Sub

#End Region

#Region "Customer Procedures"

    Private Function CustomerValidate() As Boolean

        If Me.TitleIDComboBox.SelectedIndex = -1 Then
            System.Console.Beep()
            Me.TitleIDLabel.ForeColor = Color.Red
            MainMDI.StatusLabel.Text = "Select Title"
            Me.MyTabControl.SelectedTab = Me.IdentificationTab
            Me.TitleIDComboBox.Focus()

        ElseIf Me.SurnameTextBox.Text = "" Then
            System.Console.Beep()
            Me.SurnameLabel.ForeColor = Color.Red
            MainMDI.StatusLabel.Text = "Specify Surname"
            Me.MyTabControl.SelectedTab = Me.IdentificationTab
            Me.SurnameTextBox.Focus()

        ElseIf Me.FirstNameTextBox.Text = "" Then
            System.Console.Beep()
            Me.FirstNameLabel.ForeColor = Color.Red
            MainMDI.StatusLabel.Text = "Specify First Name"
            Me.MyTabControl.SelectedTab = Me.IdentificationTab
            Me.FirstNameTextBox.Focus()

        ElseIf Me.TelTextBox.Text = "" Then
            System.Console.Beep()
            Me.FirstNameLabel.ForeColor = Color.Red
            MainMDI.StatusLabel.Text = "Specify Mobile Phone Number"
            Me.MyTabControl.SelectedTab = Me.IdentificationTab
            Me.TelTextBox.Focus()

        ElseIf Me.MaritalStatusIDComboBox.SelectedIndex = -1 Then
            System.Console.Beep()
            Me.MaritalStatusIDLabel.ForeColor = Color.Red
            MainMDI.StatusLabel.Text = "Select marital status"
            Me.MyTabControl.SelectedTab = Me.IdentificationTab
            Me.MaritalStatusIDComboBox.Focus()

        ElseIf Me.DateOfBirthDateTimePicker.Value.Date > Date.Today() Then
            System.Console.Beep()
            Me.DateOfBirthLabel.ForeColor = Color.Red
            MainMDI.StatusLabel.Text = "Date of Birth should not be in future"
            Me.MyTabControl.SelectedTab = Me.IdentificationTab
            Me.DateOfBirthDateTimePicker.Focus()

        ElseIf Me.TownTextBox.Text = "" Then
            System.Console.Beep()
            Me.TownLabel.ForeColor = Color.Red
            MainMDI.StatusLabel.Text = "Specify Town"
            Me.MyTabControl.SelectedTab = Me.IdentificationTab
            Me.TownTextBox.Focus()

        ElseIf Me.ARIDComboBox.SelectedIndex = -1 AndAlso (_customerID = 0 Or Me.CloneCheckBox.Checked) Then
            System.Console.Beep()
            Me.ARIDLabel.ForeColor = Color.Red
            MainMDI.StatusLabel.Text = "Select Account Recievable"
            Me.MyTabControl.SelectedTab = Me.IdentificationTab
            Me.ARIDComboBox.Focus()

        ElseIf Me.MemberTypeIDComboBox.SelectedIndex = -1 Then
            System.Console.Beep()
            Me.MemberTypeLabel.ForeColor = Color.Red
            MainMDI.StatusLabel.Text = "Select Member Type"
            Me.MyTabControl.SelectedTab = Me.MembershipDetailsTab
            Me.MemberTypeIDComboBox.Focus()

        ElseIf Me.DateOfBaptismDateTimePicker.Value.Date > Date.Today() Then
            System.Console.Beep()
            Me.DateOfBaptismLabel.ForeColor = Color.Red
            MainMDI.StatusLabel.Text = "Date of baptism should not be in future"
            Me.MyTabControl.SelectedTab = Me.MembershipDetailsTab
            Me.DateOfBaptismDateTimePicker.Focus()

        ElseIf Me.DateOfConversionDateTimePicker.Value.Date > Date.Today() Then
            System.Console.Beep()
            Me.DateOfConversionLabel.ForeColor = Color.Red
            MainMDI.StatusLabel.Text = "Date of conversion should not be in future"
            Me.MyTabControl.SelectedTab = Me.MembershipDetailsTab
            Me.DateOfConversionDateTimePicker.Focus()

        ElseIf Not ValidateOtherMember() Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Select Other Family Member in row No (" & (OMRw + 1) & ")"
            Me.MyTabControl.SelectedTab = Me.OtherFamilyMembersTab

        Else
            CustomerValidate = True
        End If

    End Function

    Dim OMRw As Integer = 0

    Private Function ValidateOtherMember()

        Dim Valid As Boolean = True

        Dim i As Integer = 0
        Dim rws As Integer = Me.OtherFamilyMembersDataGridView.RowCount - 1

        Dim IDIndx As Integer = Me.dgvID.DisplayIndex
        Dim OtherMemberIndx As Integer = Me.dgvOtherMemberID.DisplayIndex
        Dim OtherMemberNamIndx As Integer = Me.dgvMemberName.DisplayIndex
        OMRw = 0
        Do While i < rws

            'If Me.CloneCheckBox.Checked Then Me.OtherFamilyMembersDataGridView(IDIndx, i).Value = 0
            If Me.OtherFamilyMembersDataGridView(OtherMemberIndx, i).Value Is DBNull.Value Then
                Valid = False
                Exit Do
            End If
            If Me.OtherFamilyMembersDataGridView(OtherMemberIndx, i).Value Is Nothing Then
                Valid = False
                Exit Do
            End If
            If Me.OtherFamilyMembersDataGridView(OtherMemberIndx, i).Value = 0 Then
                Valid = False
                Exit Do
            End If
            i += 1
        Loop
        OMRw = i
        Return Valid

    End Function

    Private Sub DialogCustomerTitleIDComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TitleIDComboBox.SelectedIndexChanged

        Me.TitleIDLabel.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"

        If Me.TitleIDComboBox.SelectedIndex = Titlecount Then
            Me.TitleIDComboBox.SelectedIndex = -1
            Me.TitleIDComboBox.Text = "-Select Title-"

        ElseIf Me.TitleIDComboBox.SelectedIndex = Titlecount + 1 Then

            Call AddMessage()

            Dim frm As New TitleDialog

            With frm

                .DataSource = .MyDataSet
                .TitleID = 0
                'reset to NOT Clone, in case clone had been run before
                .CloneCheckBox.Checked = False

            End With

            frm.ShowDialog()
            frm = Nothing

            Call LoadTitleList()

        End If

    End Sub

    Private Sub DialogCustomerSurnameTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SurnameTextBox.TextChanged

        Me.SurnameLabel.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub DialogCustomerFirstNameTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles FirstNameTextBox.TextChanged

        Me.FirstNameLabel.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub DialogCustomerMiddleNameTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MiddleNameTextBox.TextChanged

        Me.MiddleNameLabel.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub DialogCustomerCompanyNameTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CompanyNameTextBox.TextChanged

        Me.CompanyNameLabel.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"

    End Sub


    Private Sub DialogCustomerPOBoxTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles POBoxTextBox.TextChanged

        Me.POBoxLabel.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub DialogCustomerPostalCodeTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PostalCodeTextBox.TextChanged

        Me.PostalCodeLabel.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub DialogCustomerEstateTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EstateTextBox.TextChanged

        Me.EstateLabel.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub DialogCustomerRoadTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RoadTextBox.TextChanged

        Me.RoadLabel.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub DialogCustomerTownTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TownTextBox.TextChanged

        Me.TownLabel.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub TelTextBox_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TelTextBox.KeyPress
        ' Allow only digits, plus sign, and control characters
        If Not Char.IsDigit(e.KeyChar) AndAlso e.KeyChar <> "+"c AndAlso Not Char.IsControl(e.KeyChar) Then
            e.Handled = True
            Beep() ' Optional: audio feedback
        End If

        ' Only allow one plus sign at the beginning
        If e.KeyChar = "+"c Then
            If TelTextBox.Text.Contains("+") OrElse TelTextBox.SelectionStart > 0 Then
                e.Handled = True
                Beep()
            End If
        End If
    End Sub

    Private Sub TelTextBox_Leave(ByVal sender As Object, ByVal e As EventArgs) Handles TelTextBox.Leave
        FormatPhoneNumber()
    End Sub

    Private Sub FormatPhoneNumber()
        Try
            Dim originalText As String = TelTextBox.Text.Trim()

            If String.IsNullOrEmpty(originalText) Then
                Exit Sub
            End If

            ' Remove any non-digit characters except leading +
            Dim cleanNumber As String = ""
            For i As Integer = 0 To originalText.Length - 1
                Dim c As Char = originalText(i)
                If i = 0 AndAlso c = "+"c Then
                    cleanNumber &= c
                ElseIf Char.IsDigit(c) Then
                    cleanNumber &= c
                End If
            Next

            ' Format the number
            If cleanNumber.StartsWith("+") Then
                ' Already has international format, just ensure it's valid
                If cleanNumber.Length < 12 Then
                    MessageBox.Show("International number too short. Should be like +254712345678", "Invalid Number", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    TelTextBox.Focus()
                    Exit Sub
                End If
                TelTextBox.Text = cleanNumber
            ElseIf cleanNumber.StartsWith("0") AndAlso cleanNumber.Length = 10 Then
                ' Convert local format to international
                TelTextBox.Text = "+254" & cleanNumber.Substring(1)
            ElseIf cleanNumber.StartsWith("254") AndAlso cleanNumber.Length = 12 Then
                ' Convert to international format
                TelTextBox.Text = "+" & cleanNumber
            ElseIf cleanNumber.Length = 9 AndAlso Not cleanNumber.StartsWith("0") Then
                ' Assume it's a Kenyan number without prefix
                TelTextBox.Text = "+254" & cleanNumber
            Else
                ' Invalid format
                MessageBox.Show("Please enter a valid phone number:" & Environment.NewLine &
                              "• 07XXXXXXXX (10 digits)" & Environment.NewLine &
                              "• 2547XXXXXXXX (12 digits)" & Environment.NewLine &
                              "• +2547XXXXXXXX (international)",
                              "Invalid Phone Number", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                TelTextBox.Focus()
                TelTextBox.SelectAll()
            End If

        Catch ex As Exception
            MessageBox.Show("Error formatting phone number: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Function IsValidKenyanPhoneNumber(ByVal phoneNumber As String) As Boolean
        Try
            If String.IsNullOrEmpty(phoneNumber) Then Return False

            ' Remove any whitespace
            phoneNumber = phoneNumber.Trim()

            ' Check international format: +254712345678
            If phoneNumber.StartsWith("+254") AndAlso phoneNumber.Length = 13 Then
                Return System.Text.RegularExpressions.Regex.IsMatch(phoneNumber, "^\+254[17]\d{8}$")
            End If

            ' Check local format: 0712345678
            If phoneNumber.StartsWith("0") AndAlso phoneNumber.Length = 10 Then
                Return System.Text.RegularExpressions.Regex.IsMatch(phoneNumber, "^0[17]\d{8}$")
            End If

            ' Check without +: 254712345678
            If phoneNumber.StartsWith("254") AndAlso phoneNumber.Length = 12 Then
                Return System.Text.RegularExpressions.Regex.IsMatch(phoneNumber, "^254[17]\d{8}$")
            End If

            Return False

        Catch ex As Exception
            Return False
        End Try
    End Function

    Private Function ValidatePhoneNumber() As Boolean
        Try
            Dim phoneNumber As String = TelTextBox.Text.Trim()

            ' Check if empty (if phone is mandatory)
            If String.IsNullOrEmpty(phoneNumber) Then
                MessageBox.Show("Phone number is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                TelTextBox.Focus()
                Return False
            End If

            ' Check if already in correct format
            If phoneNumber.StartsWith("+254") AndAlso phoneNumber.Length = 13 Then
                Return True
            End If

            ' Check if starts with 0 (needs conversion)
            If phoneNumber.StartsWith("0") AndAlso phoneNumber.Length = 10 Then
                ' Auto-convert to international format
                TelTextBox.Text = "+254" & phoneNumber.Substring(1)
                Return True
            End If

            ' Check if has 254 without +
            If phoneNumber.StartsWith("254") AndAlso phoneNumber.Length = 12 Then
                TelTextBox.Text = "+" & phoneNumber
                Return True
            End If

            ' Invalid format
            MessageBox.Show("Please enter a valid Kenyan phone number:" & Environment.NewLine &
                          "• Should start with +254" & Environment.NewLine &
                          "• Should be 13 digits total (e.g., +254712345678)" & Environment.NewLine &
                          "• You can also enter 07XXXXXXXX and it will be auto-converted",
                          "Invalid Phone Number", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            TelTextBox.Focus()
            TelTextBox.SelectAll()
            Return False

        Catch ex As Exception
            MessageBox.Show("Error validating phone number: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End Try
    End Function
    Private Sub DialogCustomerTelTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TelTextBox.TextChanged

        Me.TelLabel.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub DialogCustomerFaxTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles FaxTextBox.TextChanged

        Me.FaxLabel.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub DialogCustomerEmailTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EmailTextBox.TextChanged

        Me.EmailLabel.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub DialogCustomerWebsiteTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles WebsiteTextBox.TextChanged

        Me.WebsiteLabel.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub DialogCustomerIDNoTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles IDNoTextBox.TextChanged

        Me.IDNoRadioButton.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub DialogCustomerAROpeningBalTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles AROpeningBalTextBox.Leave

        FormatMe(Me.AROpeningBalTextBox)

    End Sub

    Private Sub DialogCustomerAROpeningBalTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AROpeningBalTextBox.TextChanged

        ValidateMe(Me.AROpeningBalTextBox)
        Me.AROpeningBalLabel.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub DialogCustomerARIDComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ARIDComboBox.SelectedIndexChanged


        Me.CurrencyTableAdapter.Fill(Me.MyDataSet.Currency)
        Me.AccountsTableAdapter.Fill(Me.MyDataSet.Accounts)

        Me.ARIDLabel.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"

        If Me.ARIDComboBox.SelectedIndex = Actcount Then
            Me.ARIDComboBox.SelectedIndex = -1

        ElseIf Me.ARIDComboBox.SelectedIndex = Actcount + 1 Then

            Call AddMessage()

            Dim frm As New AccountsDialog

            With frm

                .DataSource = .MyDataSet
                .AccountID = 0
                .AccountTypeID = 7
                'reset to NOT Clone, in case clone had been run before
                .CloneCheckBox.Checked = False

            End With

            frm.ShowDialog()
            frm = Nothing

            Call LoadAccountsList()

        Else
            Dim MyAcID As Integer = GetCurrentAccountID()
            Call GetCurrency(MyAcID)
        End If

        If Me.ARIDComboBox.SelectedIndex = -1 Then
            Me.ARIDComboBox.Text = "-Select-"
        End If

    End Sub

    Private Sub GetCurrency(ByVal MyAcID As Integer)
        'Reset the CurrencyID
        FCurrencyID = 0
        Dim MyAcRow As MainDataSet.AccountsRow

        Dim CurrRow As MainDataSet.CurrencyRow
        Dim CurrSymbl As String
        Dim CurrID As Integer
        MyAcRow = Me.MyDataSet.Accounts.FindByAccountID(MyAcID)

        If MyAcRow Is Nothing Then 'hide the exchange rate
            ExRate = 1.0 'Default(Ksh)
            FCurrencyID = 0
            Me.ExchangeRateTextBox.Visible = False
            Me.ExchangeRateLabel.Visible = False
        Else
            If MyAcRow.Foreign = True Then
                CurrID = MyAcRow.CurrencyID
                FCurrencyID = CurrID
                CurrRow = Me.MyDataSet.Currency.FindByCurrencyID(CurrID)
                CurrSymbl = CurrRow.Symbol

                Me.ExchangeRateTextBox.Visible = True
                Me.ExchangeRateLabel.Visible = True
                Me.ExchangeRateLabel.Text = "Exchange Rate (" & CurrSymbl & ")"
                FormatMe(Me.ExchangeRateTextBox)
            Else
                ExRate = 1.0
                FCurrencyID = 0
                Me.ExchangeRateTextBox.Visible = False
                Me.ExchangeRateLabel.Visible = False
            End If
        End If

    End Sub

#End Region

#Region "Load List"

    Private Sub LoadTitleList()

        Dim item As ListItem 'this is a class file
        Titlecount = 0

        Dim myRow As MainDataSet.TitleRow

        Try
            ' due to foreign key constraints, must first need to clear up related tables
            Me.TitleTableAdapter.Fill(Me.MyDataSet.Title)

            Me.TitleIDComboBox.Items.Clear()
            Me.TitleIDComboBox.BeginUpdate()

            Dim selIndex As Integer = 0

            For Each myRow In Me.MyDataSet.Title

                item = New ListItem(myRow.Title.Trim, myRow.TitleID)

                Titlecount += 1

                If myRow.TitleID = _titleID Then
                    selIndex = Titlecount
                End If


                Me.TitleIDComboBox.Items.Add(item)

            Next

            Me.TitleIDComboBox.Items.Add("   - - -   ")
            Me.TitleIDComboBox.Items.Add("Add Title...")
            Me.TitleIDComboBox.EndUpdate()

            If _titleID > 0 Then
                Me.TitleIDComboBox.SelectedIndex = selIndex - 1

            Else
                Me.TitleIDComboBox.SelectedIndex = 0
                ' Me.TitleIDComboBox.Text = "-Select Title-"

            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load Title", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End Try

    End Sub

    Private Function GetCurrentTitleID() As Integer
        If Me.TitleIDComboBox.SelectedIndex = -1 Then
            ' no Record exist!
            Return -1
        Else
            Return CType(CType(Me.TitleIDComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function

    Private Sub LoadAccountsList()

        Dim item As ListItem 'this is a class file
        Dim str As String
        Actcount = 0
        Dim myRow As MainDataSet.AccountsRow

        Try
            ' due to foreign key constraints, must first need to clear up related tables
            Me.AccountsTableAdapter.Fill(Me.MyDataSet.Accounts)

            Me.ARIDComboBox.Items.Clear()
            Me.ARIDComboBox.BeginUpdate()

            Dim selIndex As Integer = 0

            For Each myRow In Me.MyDataSet.Accounts

                ' we want to display both the shortname and 
                ' the longname as a single item

                If myRow.Account.Trim.Length > 0 And myRow.AccountTypeID = 7 And myRow.AccountID <> 45 And myRow.AccountID <> 48 And myRow.AccountID <> 49 Then

                    str = " - " & myRow.AccountNo.Trim

                    ' Add item to combobox
                    item = New ListItem(myRow.Account.Trim & str, myRow.AccountID)

                    Actcount += 1

                    If myRow.AccountID = _accountID Then
                        selIndex = Actcount
                    End If


                    Me.ARIDComboBox.Items.Add(item)

                End If

            Next

            Me.ARIDComboBox.Items.Add("   - - -   ")
            Me.ARIDComboBox.Items.Add("Add Account...")
            Me.ARIDComboBox.EndUpdate()

            If _accountID > 0 Then
                Me.ARIDComboBox.SelectedIndex = selIndex - 1
            Else
                If Actcount > 0 Then
                    Me.ARIDComboBox.SelectedIndex = 0
                Else
                    Me.ARIDComboBox.SelectedIndex = -1
                    Me.ARIDComboBox.Text = "-Select Account-"
                End If
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load Accounts", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End Try

    End Sub

    Private Function GetCurrentAccountID() As Integer
        If Me.ARIDComboBox.SelectedIndex = -1 Then
            ' no account exist!
            Return -1
        Else
            Return CType(CType(Me.ARIDComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function


    Private Sub LoadMemberTypeList()

        Dim item As ListItem 'this is a class file
        MemberTypecount = 0

        Try
            ' due to foreign key constraints, must first need to clear up related tables
            Dim MyID As Integer = 0
            Dim Nam As String = ""

            If Me.MemberTypeIDComboBox.Tag Is DBNull.Value Then Me.MemberTypeIDComboBox.Tag = 0
            If Me.MemberTypeIDComboBox.Tag Is Nothing Then Me.MemberTypeIDComboBox.Tag = 0

            _memberType = Me.MemberTypeIDComboBox.Tag

            If Me.MemberTypeIDComboBox.Items.Count > 0 Then Me.MemberTypeIDComboBox.Items.Clear()
            Me.MemberTypeIDComboBox.BeginUpdate()

            Dim selIndex As Integer = 0

            If con.State = ConnectionState.Closed Then con.Open()
            Dim dr As OleDbDataReader
            Dim Rows As New OleDbCommand

            Dim Str As String = "SELECT MemberTypeID, MemberType FROM MemberType"
            Rows.CommandText = Str
            Rows.Connection = con
            dr = Rows.ExecuteReader()

            Do While dr.Read()

                MyID = 0
                Nam = ""
                If Not dr("MemberTypeID") Is DBNull.Value Then MyID = dr("MemberTypeID")
                If Not dr("MemberType") Is DBNull.Value Then Nam = dr("MemberType")

                item = New ListItem(Nam, MyID)
                MemberTypecount += 1
                If MyID = _memberType Then selIndex = MemberTypecount
                Me.MemberTypeIDComboBox.Items.Add(item)

            Loop

            If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()

            Me.MemberTypeIDComboBox.Items.Add("   - - -   ")
            Me.MemberTypeIDComboBox.Items.Add("Add New Member Type...")
            Me.MemberTypeIDComboBox.EndUpdate()

            'If _memberType > 0 Then
            '    Me.MemberTypeIDComboBox.SelectedIndex = selIndex - 1
            'Else
            Me.MemberTypeIDComboBox.SelectedIndex = 0
            ' Me.MemberTypeIDComboBox.Text = "-Select Member Type-"
            '    End If

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load Member Type", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End Try

        If con.State = ConnectionState.Open Then con.Close()

    End Sub

    Private Function GetCurrentMemberTypeID() As Integer

        If Me.MemberTypeIDComboBox.SelectedIndex = -1 Then
            ' no Record exist!
            Return -1
        Else
            Return CType(CType(Me.MemberTypeIDComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function


    'Private Sub LoadBaptismStatusList()

    '    Dim item As ListItem 'this is a class file
    '    BaptismStatuscount = 0

    '    Try
    '        ' due to foreign key constraints, must first need to clear up related tables
    '        Dim MyID As Integer = 0
    '        Dim Nam As String = ""

    '        If Me.BaptismStatusIDComboBox.Tag Is DBNull.Value Then Me.BaptismStatusIDComboBox.Tag = 0
    '        If Me.BaptismStatusIDComboBox.Tag Is Nothing Then Me.BaptismStatusIDComboBox.Tag = 0

    '        _baptismStatus = Me.BaptismStatusIDComboBox.Tag

    '        If Me.BaptismStatusIDComboBox.Items.Count > 0 Then Me.BaptismStatusIDComboBox.Items.Clear()
    '        Me.BaptismStatusIDComboBox.BeginUpdate()

    '        Dim selIndex As Integer = 0

    '        If con.State = ConnectionState.Closed Then con.Open()
    '        Dim dr As OleDbDataReader
    '        Dim Rows As New OleDbCommand

    '        Dim Str As String = "SELECT BaptismStatusID, BaptismStatus FROM BaptismStatus"
    '        Rows.CommandText = Str
    '        Rows.Connection = con
    '        dr = Rows.ExecuteReader()

    '        Do While dr.Read()

    '            MyID = 0
    '            Nam = ""
    '            If Not dr("BaptismStatusID") Is DBNull.Value Then MyID = dr("BaptismStatusID")
    '            If Not dr("BaptismStatus") Is DBNull.Value Then Nam = dr("BaptismStatus")

    '            item = New ListItem(Nam, MyID)
    '            BaptismStatuscount += 1
    '            If MyID = _baptismStatus Then selIndex = BaptismStatuscount
    '            Me.BaptismStatusIDComboBox.Items.Add(item)

    '        Loop

    '        If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()

    '        Me.BaptismStatusIDComboBox.Items.Add("   - - -   ")
    '        Me.BaptismStatusIDComboBox.Items.Add("Add New Baptism Status...")
    '        Me.BaptismStatusIDComboBox.EndUpdate()

    '        If _baptismStatus > 0 Then
    '            Me.BaptismStatusIDComboBox.SelectedIndex = selIndex - 1
    '        Else
    '            Me.BaptismStatusIDComboBox.SelectedIndex = -1
    '            Me.BaptismStatusIDComboBox.Text = "-Select Baptism Status-"
    '        End If

    '    Catch ex As Exception
    '        MessageBox.Show(ex.Message, "Load Baptism Status", MessageBoxButtons.OK, MessageBoxIcon.Stop)
    '    End Try

    '    If con.State = ConnectionState.Open Then con.Close()

    'End Sub

    'Private Function GetCurrentBaptismStatusID() As Integer

    '    If Me.BaptismStatusIDComboBox.SelectedIndex = -1 Then
    '        ' no Record exist!
    '        Return -1
    '    Else
    '        Return CType(CType(Me.BaptismStatusIDComboBox.SelectedItem, ListItem).Value, Integer)
    '    End If

    'End Function


    'Private Sub LoadConversionStatusList()

    '    Dim item As ListItem 'this is a class file
    '    ConversionStatuscount = 0

    '    Try
    '        ' due to foreign key constraints, must first need to clear up related tables
    '        Dim MyID As Integer = 0
    '        Dim Nam As String = ""

    '        If Me.ConversionStatusIDComboBox.Tag Is DBNull.Value Then Me.ConversionStatusIDComboBox.Tag = 0
    '        If Me.ConversionStatusIDComboBox.Tag Is Nothing Then Me.ConversionStatusIDComboBox.Tag = 0

    '        _conversionStatus = Me.ConversionStatusIDComboBox.Tag

    '        If Me.ConversionStatusIDComboBox.Items.Count > 0 Then Me.ConversionStatusIDComboBox.Items.Clear()
    '        Me.ConversionStatusIDComboBox.BeginUpdate()

    '        Dim selIndex As Integer = 0

    '        If con.State = ConnectionState.Closed Then con.Open()
    '        Dim dr As OleDbDataReader
    '        Dim Rows As New OleDbCommand

    '        Dim Str As String = "SELECT ConversionStatusID, ConversionStatus FROM ConversionStatus"
    '        Rows.CommandText = Str
    '        Rows.Connection = con
    '        dr = Rows.ExecuteReader()

    '        Do While dr.Read()

    '            MyID = 0
    '            Nam = ""
    '            If Not dr("ConversionStatusID") Is DBNull.Value Then MyID = dr("ConversionStatusID")
    '            If Not dr("ConversionStatus") Is DBNull.Value Then Nam = dr("ConversionStatus")

    '            item = New ListItem(Nam, MyID)
    '            ConversionStatuscount += 1
    '            If MyID = _conversionStatus Then selIndex = ConversionStatuscount
    '            Me.ConversionStatusIDComboBox.Items.Add(item)

    '        Loop

    '        If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()

    '        Me.ConversionStatusIDComboBox.Items.Add("   - - -   ")
    '        Me.ConversionStatusIDComboBox.Items.Add("Add New Conversion Status...")
    '        Me.ConversionStatusIDComboBox.EndUpdate()

    '        If _conversionStatus > 0 Then
    '            Me.ConversionStatusIDComboBox.SelectedIndex = selIndex - 1
    '        Else
    '            Me.ConversionStatusIDComboBox.SelectedIndex = -1
    '            Me.ConversionStatusIDComboBox.Text = "-Select Conversion Status-"
    '        End If

    '    Catch ex As Exception
    '        MessageBox.Show(ex.Message, "Load Conversion Status", MessageBoxButtons.OK, MessageBoxIcon.Stop)
    '    End Try

    '    If con.State = ConnectionState.Open Then con.Close()

    'End Sub

    'Private Function GetCurrentConversionStatusID() As Integer

    '    If Me.ConversionStatusIDComboBox.SelectedIndex = -1 Then
    '        ' no Record exist!
    '        Return -1
    '    Else
    '        Return CType(CType(Me.ConversionStatusIDComboBox.SelectedItem, ListItem).Value, Integer)
    '    End If

    'End Function


#End Region


    Private Sub ExchangeRateTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles ExchangeRateTextBox.Leave
        FormatMe(Me.ExchangeRateTextBox)
    End Sub

    Private Sub ExchangeRateTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ExchangeRateTextBox.TextChanged
        ValidateMe(Me.ExchangeRateTextBox)
    End Sub

    '#Region "Other File Managers"


    '    Private Sub RemoveFile(ByVal file As String)

    '        Try

    '            'Confirm whether the directory is valid
    '            Dim filePos As Integer = Me.FileListBox.SelectedIndex
    '            Dim splitter As String = ""
    '            If filePos > 0 Then splitter = "|"

    '            Dim oldName As String = docFolder & Me.FileListBox.SelectedItem
    '            Dim myDir As String = System.IO.Path.GetDirectoryName(oldName)

    '            'remove the file from the ListBox
    '            Me.FileListBox.Items.Remove(file)

    '            'Remove the file from the tags
    '            Me.FileListBox.Tag = ""
    '            Dim c As Integer = 0
    '            For Each item As String In Me.FileListBox.Items
    '                If Me.FileListBox.Tag = "" Then Me.FileListBox.Tag = item Else Me.FileListBox.Tag &= "|" & item
    '                c += 1
    '            Next

    '            'keep the old filename in the trash been to delete when system refreshes
    '            If System.IO.File.Exists(oldName) = True Then
    '                If trashCan = "" Then trashCan = oldName Else trashCan &= "|" & oldName
    '                'System.IO.File.Delete(oldName)'wont work; keep file in trash until refresh
    '            End If

    '            MainMDI.StatusStrip.Text = file & " successfully deleted"

    '            If Me.FileListBox.Items.Count > 0 Then
    '                If Me.FileListBox.Items.Count - 1 > filePos Then
    '                    Me.FileListBox.SelectedIndex = filePos
    '                Else
    '                    Me.FileListBox.SelectedIndex = filePos - 1
    '                End If
    '            End If

    '        Catch ex As Exception
    '            MessageBox.Show("Error!  " & ex.Message)
    '        End Try

    '    End Sub
    '    'This variable will be the loop stopper
    '    Private stopped As Boolean = False
    '    Private direction As String = "Forward"

    '    Private Sub AddFile(ByVal image As Boolean)

    '        Try

    '            'check whether there is another file with the same Name
    '            Dim dialog As New OpenFileDialog
    '            'if it is image file the filter the dialog listing
    '            If image Then dialog.Filter = "Pictures (*.JPG;*.JPEG;*.BMP;*.PNG;*.GIF)|*.JPG;*.JPEG;*.BMP;*.PNG;*.GIF"
    '            Dim result As DialogResult = dialog.ShowDialog
    '            'Check to make sure the user didn't click cancel.
    '            If result = Windows.Forms.DialogResult.OK Then
    '                'Recursively build the folder structure.
    '                Dim fileSource As String = dialog.FileName
    '                Dim len As Integer = fileSource.Length
    '                Dim pos As Integer = fileSource.LastIndexOf(".")
    '                Dim ext As String = fileSource.Substring(pos, len - pos)

    '                'Check whether the folder (Project) exist if not, create a new folder
    '                Dim MyFolder As String = docFolder
    '                If System.IO.Directory.Exists(MyFolder) = False Then
    '                    System.IO.Directory.CreateDirectory(MyFolder)
    '                End If

    '                'Check whether the file exists
    '                Dim tempFile As String = MyFolder & newFile & ext

    '                If System.IO.File.Exists(tempFile) = True Then

    '                    Dim msg As DialogResult = MessageBox.Show("Another file with the same name exists" & vbCr & _
    '                    "Please try a different name", "File name error", MessageBoxButtons.OKCancel)
    '                    If msg = Windows.Forms.DialogResult.OK Then
    '                        Call CheckName(image, False) 'not rename
    '                    Else
    '                        Exit Sub
    '                    End If

    '                Else 'no similar file exists

    '                    'Copy the selected file to the selected folder
    '                    System.IO.File.Copy(fileSource, tempFile)
    '                    Dim cTime As DateTime = System.IO.File.GetCreationTime(tempFile)

    '                    'Assign the ListBox tag for storage
    '                    If Me.FileListBox.Tag.ToString() = "" Then
    '                        Me.FileListBox.Tag = newFile & ext
    '                        'ReDim files(0)
    '                        'files(0) = Me.FileListBox.Tag
    '                    Else
    '                        Me.FileListBox.Tag &= "|" & newFile & ext
    '                        'ReDim files(UBound(files) + 1)
    '                        'files = Me.FileListBox.Tag.ToString.Split("|")
    '                    End If

    '                    MainMDI.StatusStrip.Text = newFile & " successfully added..."

    '                    Me.FileListBox.Items.Add(newFile & ext)
    '                    Me.FileListBox.SelectedItem = newFile & ext

    '                End If

    '            End If

    '        Catch ex As Exception
    '            MessageBox.Show("Error!  " & ex.Message)
    '        End Try

    '    End Sub

    '    Private Sub RenameFile()

    '        Try

    '            'Recursively build the folder structure.
    '            Dim oldName As String = docFolder & Me.FileListBox.SelectedItem
    '            Dim myFolder As String = docFolder
    '            Dim index As Integer = Me.FileListBox.SelectedIndex

    '            Dim len As Integer = oldName.Length
    '            Dim pos As Integer = oldName.LastIndexOf(".")
    '            Dim ext As String = oldName.Substring(pos, len - pos)

    '            Dim newName As String = docFolder & newFile & ext

    '            'Copy the selected file to the selected folder
    '            System.IO.File.Copy(oldName, newName, True)

    '            RemoveFile(Me.FileListBox.SelectedItem)
    '            Me.FileListBox.Items.Insert(index, newFile & ext)
    '            Me.FileListBox.SelectedIndex = index

    '            MainMDI.StatusStrip.Text = "File successfully renamed..."

    '        Catch ex As Exception
    '            MessageBox.Show("Error!  " & ex.Message)
    '        End Try

    '    End Sub

    '    Dim IsChanged As Boolean = False

    '    Public Sub CheckName(ByVal image As Boolean, ByVal rename As Boolean)

    '        Dim ErrorMsg As String = ""
    '        Dim nameUsed As Boolean = False

    '        Try

    '            newFile = InputBox("Type the name of the file to add...", "File Name")

    '            If newFile <> "" Then

    '                'Check if this name is already used
    '                If Me.FileListBox.Tag Is DBNull.Value Then Me.FileListBox.Tag = ""
    '                If Me.FileListBox.Tag Is Nothing Then Me.FileListBox.Tag = ""

    '                nameUsed = Me.FileListBox.Tag.ToString.Contains(newFile)

    '                If nameUsed Then
    '                    ErrorMsg = "This name is already used. Please try another name"
    '                ElseIf newFile.Contains("|") Then
    '                    ErrorMsg = "The character ""|"" cannot be used as part of the file name"
    '                End If

    '                If ErrorMsg <> "" Then
    '                    Dim msg As DialogResult = MsgBox(ErrorMsg, MsgBoxStyle.Exclamation, "File name error")
    '                    If msg = Windows.Forms.DialogResult.OK Then
    '                        Call CheckName(image, rename)
    '                    ElseIf msg = Windows.Forms.DialogResult.Cancel Then
    '                        Exit Sub
    '                    End If
    '                End If

    '                If rename Then Call RenameFile() Else Call AddFile(image) 'not image file
    '                IsChanged = True
    '            Else
    '                MainMDI.MainStatusLabel.Text = "No Name supplied!"
    '            End If

    '        Catch ex As Exception
    '            MessageBox.Show("Error!  " & ex.Message)
    '        End Try

    '    End Sub

    '    Private Sub CheckPath(ByVal fileName As String, ByVal pos As Integer)

    '        If Not Me.FileListBox.SelectedItem Is Nothing Then

    '            Dim myFile As String = docFolder & Me.FileListBox.SelectedItem.ToString()

    '            If System.IO.File.Exists(myFile) = False Then

    '                Dim msg As DialogResult = MessageBox.Show("The selected file " & Me.FileListBox.SelectedItem & " is either corrupted or does not exist" & _
    '                vbCr & vbCr & "Please remove it from the list", "Missing file", MessageBoxButtons.OK, _
    '                MessageBoxIcon.Information, MessageBoxDefaultButton.Button1)
    '                'If msg = Windows.Forms.DialogResult.Yes Then
    '                RemoveFile(Me.FileListBox.SelectedItem)

    '                If Me.FileListBox.Items.Count > 0 Then
    '                    Me.FileListBox.SelectedIndex = 0
    '                    Me.FileListBox.SelectedItem = pos
    '                    Call CheckPath(Me.FileListBox.SelectedItem, Me.FileListBox.SelectedIndex)
    '                End If

    '                'End If

    '            Else
    '                Return
    '            End If
    '        End If

    '    End Sub

    '    Private Sub AddFileButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddFileButton1.Click

    '        Call CheckName(False, False) 'not image file, not rename
    '        MainMDI.StatusStrip.Text = "Ready"

    '        If IsChanged Then
    '            MsgBox("You will have to SAVE to Effect the Change!", MsgBoxStyle.OkOnly, "Add File ")
    '        Else
    '            MainMDI.MainStatusLabel.Text = "No Picture Added"
    '        End If

    '    End Sub

    '    Private Sub RenameFileButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RenameFileButton.Click

    '        If Not Me.FileListBox.SelectedItem Is Nothing Then
    '            Call CheckName(False, True) 'not image file, is rename
    '        End If
    '        If IsChanged Then
    '            MsgBox("You will have to SAVE to Effect the Change!", MsgBoxStyle.OkOnly, "Rename File ")
    '        Else
    '            MainMDI.MainStatusLabel.Text = "No Picture Selected for Renaming"
    '        End If

    '    End Sub

    '    Private Sub DelFileButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DelFileButton.Click

    '        If Not Me.FileListBox.SelectedItem Is Nothing Then

    '            Dim result As DialogResult = _
    '                MessageBox.Show("Are you sure you want to delete the selected file(s)?  ", "Delete file(s)", _
    '                MessageBoxButtons.YesNo, MessageBoxIcon.Question)

    '            If result = Windows.Forms.DialogResult.Yes Then
    '                'For Each file As String In Me.FileListBox.SelectedItems
    '                Call RemoveFile(Me.FileListBox.SelectedItem)

    '            End If

    '        End If

    '    End Sub

    '    Private Sub MoveButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MoveButton.Click

    '        stopped = True

    '        If Not Me.FileListBox.SelectedItem Is Nothing Then

    '            'If Me.FileListBox.Items.Count > 0 Then
    '            Dim sel As Integer = Me.FileListBox.SelectedIndex
    '            Dim count As Integer = Me.FileListBox.Items.Count
    '            Dim dir As Integer = 1
    '            Dim rItem As String = Me.FileListBox.SelectedItem

    '            If sel = 0 Then

    '                Me.FileListBox.Items.Remove(rItem)
    '                Me.FileListBox.SelectedIndex = sel

    '                If count = 2 Then
    '                    Me.FileListBox.Items.Add(rItem)
    '                    Me.FileListBox.SelectedIndex = sel - 1
    '                    Me.MoveButton.Tag = "up"
    '                    Me.MoveButton.Image = Global.msERP.My.Resources.Resources.moveup
    '                Else
    '                    Me.FileListBox.Items.Insert(Me.FileListBox.SelectedIndex + 1, rItem)
    '                    Me.FileListBox.SelectedIndex = Me.FileListBox.SelectedIndex + 1
    '                    Me.MoveButton.Tag = "down"
    '                    Me.MoveButton.Image = Global.msERP.My.Resources.Resources.movedown
    '                End If

    '            ElseIf sel = 1 Then

    '                If Me.MoveButton.Tag = "up" Then

    '                    Me.FileListBox.Items.Remove(rItem)
    '                    Me.FileListBox.SelectedIndex = sel - 1

    '                    Me.FileListBox.Items.Insert(Me.FileListBox.SelectedIndex, rItem)
    '                    Me.FileListBox.SelectedIndex = Me.FileListBox.SelectedIndex - 1
    '                    Me.MoveButton.Tag = "down"
    '                    Me.MoveButton.Image = Global.msERP.My.Resources.Resources.movedown

    '                Else

    '                    Me.FileListBox.Items.Remove(rItem)
    '                    Me.FileListBox.SelectedIndex = sel

    '                    Me.FileListBox.Items.Insert(Me.FileListBox.SelectedIndex + 1, rItem)
    '                    Me.FileListBox.SelectedIndex = Me.FileListBox.SelectedIndex + 1
    '                    Me.MoveButton.Tag = "down"
    '                    Me.MoveButton.Image = Global.msERP.My.Resources.Resources.movedown

    '                End If

    '            ElseIf sel = count - 1 Then

    '                Me.FileListBox.Items.Remove(rItem)
    '                Me.FileListBox.SelectedIndex = sel - 1

    '                Me.FileListBox.Items.Insert(Me.FileListBox.SelectedIndex, rItem)
    '                Me.FileListBox.SelectedIndex = sel - 1
    '                Me.MoveButton.Tag = "up"
    '                Me.MoveButton.Image = Global.msERP.My.Resources.Resources.moveup

    '            ElseIf sel = count - 2 Then

    '                If Me.MoveButton.Tag = "up" Then

    '                    Me.FileListBox.Items.Remove(rItem)
    '                    Me.FileListBox.SelectedIndex = sel

    '                    Me.FileListBox.Items.Insert(sel - 1, rItem)
    '                    Me.FileListBox.SelectedIndex = Me.FileListBox.SelectedIndex - 2
    '                    Me.MoveButton.Tag = "up"
    '                    Me.MoveButton.Image = Global.msERP.My.Resources.Resources.moveup

    '                Else

    '                    Me.FileListBox.Items.Remove(rItem)
    '                    Me.FileListBox.SelectedIndex = sel

    '                    Me.FileListBox.Items.Add(rItem)
    '                    Me.FileListBox.SelectedIndex = Me.FileListBox.SelectedIndex + 1
    '                    Me.MoveButton.Tag = "up"
    '                    Me.MoveButton.Image = Global.msERP.My.Resources.Resources.moveup

    '                End If

    '            ElseIf Me.MoveButton.Tag = "down" Then

    '                Me.FileListBox.Items.Remove(rItem)
    '                Me.FileListBox.SelectedIndex = sel

    '                If Me.FileListBox.SelectedIndex = Me.FileListBox.Items.Count - 1 Then
    '                    Me.FileListBox.Items.Add(rItem)
    '                    Me.FileListBox.SelectedIndex = Me.FileListBox.SelectedIndex + 1
    '                    Me.MoveButton.Tag = "up"
    '                    Me.MoveButton.Image = Global.msERP.My.Resources.Resources.moveup
    '                Else
    '                    Me.FileListBox.Items.Insert(Me.FileListBox.SelectedIndex + 1, rItem)
    '                    Me.FileListBox.SelectedIndex = Me.FileListBox.SelectedIndex + 1
    '                    Me.MoveButton.Tag = "down"
    '                    Me.MoveButton.Image = Global.msERP.My.Resources.Resources.movedown
    '                End If

    '            ElseIf Me.MoveButton.Tag = "up" Then

    '                Me.FileListBox.Items.Remove(rItem)
    '                Me.FileListBox.SelectedIndex = sel - 1

    '                If Me.FileListBox.SelectedIndex = Me.FileListBox.Items.Count - 1 Then
    '                    Me.FileListBox.Items.Add(rItem)
    '                    Me.MoveButton.Tag = "down"
    '                    Me.MoveButton.Image = Global.msERP.My.Resources.Resources.movedown
    '                Else
    '                    Me.FileListBox.Items.Insert(sel - 1, rItem)
    '                    Me.FileListBox.SelectedIndex = Me.FileListBox.SelectedIndex - 1
    '                    Me.MoveButton.Tag = "up"
    '                    Me.MoveButton.Image = Global.msERP.My.Resources.Resources.moveup
    '                End If

    '            End If

    '        End If

    '    End Sub

    '    Private Sub BackPlayButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BackPlayButton.Click

    '        If Not Me.FileListBox.SelectedItem Is Nothing Then

    '            Me.StopButton.Enabled = True
    '            Me.BackPlayButton.Image = Global.msERP.My.Resources.Resources.backplayed
    '            ' Me.BackPlayButton.Enabled = False
    '            Me.StopButton.Image = Global.msERP.My.Resources.Resources.stopplay
    '            Me.PlayButton.Image = Global.msERP.My.Resources.Resources.play
    '            direction = "backward"
    '            Call SlideShow()

    '        End If

    '    End Sub

    '    Private Sub StopButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles StopButton.Click

    '        If Not Me.FileListBox.SelectedItem Is Nothing Then

    '            Me.StopButton.Image = Global.msERP.My.Resources.Resources.stopped
    '            ' Me.StopButton.Enabled = False
    '            Me.PlayButton.Image = Global.msERP.My.Resources.Resources.play
    '            Me.BackPlayButton.Image = Global.msERP.My.Resources.Resources.backplay
    '            stopped = True

    '        End If


    '    End Sub

    '    Private Sub PlayButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PlayButton.Click

    '        If Not Me.FileListBox.SelectedItem Is Nothing Then

    '            Me.StopButton.Enabled = True
    '            Me.PlayButton.Image = Global.msERP.My.Resources.Resources.played
    '            ' Me.PlayButton.Enabled = False
    '            Me.StopButton.Image = Global.msERP.My.Resources.Resources.stopplay
    '            Me.BackPlayButton.Image = Global.msERP.My.Resources.Resources.backplay
    '            direction = "Forward"
    '            Call SlideShow()

    '        End If

    '    End Sub

    '    Private Sub EnlargeButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EnlargeButton.Click

    '        stopped = True

    '        If Me.FileListBox.SelectedIndex = -1 Then
    '            MainMDI.StatusStrip.Text = "No File selected!"
    '        Else

    '            If Not Me.FileListBox.SelectedItem Is Nothing Then

    '                Dim file As String = Me.FileListBox.SelectedItem
    '                Dim len As Integer = file.Length
    '                Dim pos As Integer = file.IndexOf(".")
    '                Dim ext As String = file.Substring(pos, len - pos)

    '                Dim frm As New EnlargeForm

    '                If ext = ".jpg" Or ext = ".bmp" Or ext = ".jpeg" Or ext = ".png" Or ext = ".gif" Then

    '                    frm.Image = docFolder & Me.FileListBox.SelectedItem
    '                    frm.ShowDialog()

    '                Else

    '                    frm.Image = NoImage
    '                    frm.ShowDialog()

    '                End If

    '            End If

    '        End If
    '    End Sub

    '    Private Sub SlideShow()

    '        ' Run this procedure in an appropriate event.
    '        Call Showing()

    '        stopped = False
    '        Timer.Interval = 1500
    '        Timer.Enabled = True

    '    End Sub

    '    Private Sub Timer_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer.Tick

    '        'this is a loop that runs in every second
    '        If stopped = False Then

    '            Call Showing()

    '        End If

    '    End Sub
    '#End Region

    '#Region "File Management"

    '    Private Sub LoadImage()

    '        If Me.FileListBox.Tag Is DBNull.Value Then Me.FileListBox.Tag = ""
    '        If Me.FileListBox.Tag Is Nothing Then Me.FileListBox.Tag = ""

    '        If Me.FileListBox.Tag <> "" Then

    '            Dim pic() As String = Me.FileListBox.Tag.ToString.Split("|")
    '            For Each p As String In pic
    '                Me.FileListBox.Items.Add(p)
    '            Next

    '            If Me.FileListBox.Items.Count > 0 Then Me.FileListBox.SelectedIndex = 0

    '        End If

    '    End Sub

    '    Private Sub FileListBox_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles FileListBox.DoubleClick

    '        If Me.FileListBox.SelectedItems.Count = 1 Then
    '            CheckPath(Me.FileListBox.SelectedItem, Me.FileListBox.SelectedIndex) 'make sure the path is valid before opening the file
    '            Dim myFile As String = docFolder & Me.FileListBox.SelectedItem.ToString()
    '            Dim p As Process = Process.Start(myFile)

    '        End If
    '    End Sub

    '    Private Sub FileListBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles FileListBox.SelectedIndexChanged

    '        If Me.FileListBox.SelectedItems.Count = 1 Then

    '            Me.RenameFileButton.Enabled = True
    '            Me.DelFileButton.Enabled = True
    '            Me.EnlargeButton.Enabled = True

    '            CheckPath(Me.FileListBox.SelectedItem, Me.FileListBox.SelectedIndex) 'make sure the path is valid before opening the file

    '            If Not Me.FileListBox.SelectedItem Is Nothing Then

    '                Dim file As String = Me.FileListBox.SelectedItem
    '                Dim len As Integer = file.Length
    '                Dim pos As Integer = file.LastIndexOf(".")
    '                Dim ext As String = file.Substring(pos, len - pos)

    '                If ext = ".jpg" Or ext = ".bmp" Or ext = ".jpeg" Or ext = ".png" Or ext = ".gif" Then
    '                    Me.FilePictureBox.Image = System.Drawing.Image.FromFile(docFolder & file)
    '                    ' Me.FileListBox.Dispose()
    '                Else
    '                    'Place icon of the file
    '                    Me.FilePictureBox.Image = System.Drawing.Image.FromFile(NoImage)
    '                End If

    '            End If

    '        ElseIf Me.FileListBox.SelectedItems.Count > 1 Then

    '            Me.RenameFileButton.Enabled = False
    '            Me.DelFileButton.Enabled = True
    '            Me.EnlargeButton.Enabled = False

    '            CheckPath(Me.FileListBox.SelectedItem, Me.FileListBox.SelectedIndex) 'make sure the path is valid before opening the file

    '        ElseIf Me.FileListBox.SelectedItems.Count = 0 Then

    '            Me.RenameFileButton.Enabled = False
    '            Me.DelFileButton.Enabled = False
    '            Me.EnlargeButton.Enabled = False
    '            Me.FilePictureBox.Image = System.Drawing.Image.FromFile(NoImage)

    '        End If

    '        If Me.FileListBox.SelectedIndex = 0 Then
    '            Me.MoveButton.Image = Global.msERP.My.Resources.Resources.movedown
    '            Me.MoveButton.Tag = "down"
    '        ElseIf Me.FileListBox.SelectedIndex = Me.FileListBox.Items.Count - 1 Then
    '            Me.MoveButton.Image = Global.msERP.My.Resources.Resources.moveup
    '            Me.MoveButton.Tag = "up"
    '        End If
    '    End Sub

    '    Private Sub FileListBox_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles FileListBox.TextChanged

    '        If Me.FileListBox.Items.Count = 0 Then

    '            Me.PlayButton.Enabled = False
    '            Me.BackPlayButton.Enabled = False

    '        ElseIf Me.FileListBox.Items.Count = 1 Then

    '            Me.BackPlayButton.Enabled = False
    '            Me.PlayButton.Enabled = False

    '        ElseIf Me.FileListBox.Items.Count > 1 Then

    '            Me.BackPlayButton.Enabled = True
    '            Me.PlayButton.Enabled = True

    '        End If
    '    End Sub

    '    Private Sub Showing()

    '        If direction = "Forward" Then

    '            Dim sel As Integer = Me.FileListBox.SelectedIndex
    '            If Me.FileListBox.Items.Count > sel + 1 Then
    '                Me.FileListBox.SelectedIndex = sel + 1
    '            Else 'No listed files
    '                Me.FileListBox.SelectedIndex = -1
    '            End If

    '        Else 'back

    '            Dim sel As Integer = Me.FileListBox.SelectedIndex
    '            If Me.FileListBox.SelectedIndex = 0 Then
    '                Me.FileListBox.SelectedIndex = Me.FileListBox.Items.Count - 1
    '            Else
    '                If sel > 0 Then
    '                    Me.FileListBox.SelectedIndex = sel - 1
    '                ElseIf sel = 0 Then
    '                    Me.FileListBox.SelectedIndex = sel 'First image
    '                Else

    '                End If

    '            End If

    '        End If

    '    End Sub

    '#End Region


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
        System.IO.File.Copy(oldName, newName, True)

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

        newFile = InputBox("Type the name of the file to add...", "File Name")

        If newFile <> "" Then

            'Check if this name is already used
            If Me.FileListBox.Tag Is DBNull.Value Then Me.FileListBox.Tag = ""
            If Me.FileListBox.Tag Is Nothing Then Me.FileListBox.Tag = ""

            nameUsed = Me.FileListBox.Tag.ToString.Contains(newFile)

            If nameUsed Then
                ErrorMsg = "This name is already used. Please try another name"
            ElseIf newFile.Contains("|") Then
                ErrorMsg = "The character ""|"" cannot be used as part of the file name"
            End If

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

                Dim msg As DialogResult = MessageBox.Show("Another file with the same name exists" & vbCr & _
                "Please try a different name", "File name error", MessageBoxButtons.OKCancel)
                If msg = Windows.Forms.DialogResult.OK Then
                    Call CheckName(image, False) 'not rename
                Else
                    Exit Sub
                End If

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
                    Me.FileListBox.Tag &= "|" & newFile & ext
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


    Dim MemberTypeTextChanged As Boolean = False
    Dim BaptismStatusTextChanged As Boolean = False
    Dim ConversionStatusTextChanged As Boolean = False

    Private Sub MemberTypeIDComboBox_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles MemberTypeIDComboBox.LostFocus

        If FrmShown And Not FrmClosing And MemberTypeTextChanged Then
            Dim exists As Boolean = TestComboItems(Me.MemberTypeIDComboBox)
            If Not exists Then
                Beep()
                Call InvalidComboValue(Me.MemberTypeIDComboBox)
            End If
        End If

        MemberTypeTextChanged = False

    End Sub

    Private Sub MemberTypeIDComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MemberTypeIDComboBox.SelectedIndexChanged

        Me.MemberTypeLabel.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"

        If Me.MemberTypeIDComboBox.SelectedIndex = MemberTypecount Then
            Me.MemberTypeIDComboBox.SelectedIndex = -1
            Me.MemberTypeIDComboBox.Text = "-Select Member Type-"

        ElseIf Me.MemberTypeIDComboBox.SelectedIndex = MemberTypecount + 1 Then

            Call AddMessage()

            Me.MemberTypeIDComboBox.Tag = 0

            If con.State = ConnectionState.Open Then con.Close()

            Dim frm As New MemberTypeDialog

            With frm

                .DataSource = .MyDataSet
                .MyID = 0
                'reset to NOT Clone, in case clone had been run before
                .CloneCheckBox.Checked = False

            End With

            frm.ShowDialog()
            frm = Nothing

            Call LoadMemberTypeList()

        End If

    End Sub

    Private Sub MemberTypeIDComboBox_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles MemberTypeIDComboBox.TextChanged

        If FrmShown And Not FrmClosing Then
            MemberTypeTextChanged = True
        End If

    End Sub


    Private Sub InvalidComboValue(ByVal myCombo As ComboBox)

        If con.State = ConnectionState.Open Then con.Close()

        Beep()
        Dim result As DialogResult

        If myCombo Is Me.MemberTypeIDComboBox Then

            result = MessageBox.Show("The Member Type does not Exist! Do you want to create it? ", "Member Type", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            If result = Windows.Forms.DialogResult.Yes Then

                Call AddMessage()

                Me.MemberTypeIDComboBox.Tag = 0


                Dim frm As New MemberTypeDialog

                With frm
                    .FromAnotherForm = "CustomerDialog"
                    .MemberTypeTextBox.Text = Me.MemberTypeIDComboBox.Text
                    .DataSource = .MyDataSet
                    .MyID = 0
                    'reset to NOT Clone, in case clone had been run before
                    .CloneCheckBox.Checked = False
                End With

                frm.ShowDialog()
                frm = Nothing

                Call LoadMemberTypeList()

            Else
                Me.MemberTypeIDComboBox.SelectedIndex = -1
                Me.MemberTypeIDComboBox.Text = "-Select Member Type-"
            End If

            'ElseIf myCombo Is Me.BaptismStatusIDComboBox Then

            '    result = MessageBox.Show("The Baptism Status does not Exist! Do you want to create it? ", "Baptism Status", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            '    If result = Windows.Forms.DialogResult.Yes Then

            '        Call AddMessage()

            '        Me.BaptismStatusIDComboBox.Tag = 0

            '        Dim frm As New BaptismStatusDialog

            '        With frm
            '            .FromAnotherForm = "CustomerDialog"
            '            .BaptismStatusTextBox.Text = Me.BaptismStatusIDComboBox.Text
            '            .DataSource = .MyDataSet
            '            .MyID = 0
            '            'reset to NOT Clone, in case clone had been run before
            '            .CloneCheckBox.Checked = False
            '        End With

            '        frm.ShowDialog()
            '        frm = Nothing

            '        Call LoadBaptismStatusList()

            '    Else
            '        Me.BaptismStatusIDComboBox.SelectedIndex = -1
            '        Me.BaptismStatusIDComboBox.Text = "-Select Baptism Status-"
            '    End If

            'ElseIf myCombo Is Me.ConversionStatusIDComboBox Then

            '    result = MessageBox.Show("The Conversion Status does not Exist! Do you want to create it? ", "Conversion Status", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            '    If result = Windows.Forms.DialogResult.Yes Then

            '        Call AddMessage()

            '        Me.ConversionStatusIDComboBox.Tag = 0

            '        Dim frm As New ConversionStatusDialog

            '        With frm
            '            .FromAnotherForm = "CustomerDialog"
            '            .ConversionStatusTextBox.Text = Me.ConversionStatusIDComboBox.Text
            '            .DataSource = .MyDataSet
            '            .MyID = 0
            '            'reset to NOT Clone, in case clone had been run before
            '            .CloneCheckBox.Checked = False
            '        End With

            '        frm.ShowDialog()
            '        frm = Nothing

            '        Call LoadConversionStatusList()

            '    Else
            '        Me.ConversionStatusIDComboBox.SelectedIndex = -1
            '        Me.ConversionStatusIDComboBox.Text = "-Select Conversion Status-"
            '    End If

        End If

    End Sub

    Private Sub BaptistCheckBox_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BaptistCheckBox.CheckedChanged

        If FrmShown Then
            If Me.BaptistCheckBox.Checked Then
                Me.DateOfBaptismDateTimePicker.Enabled = True
            Else
                Me.DateOfBaptismDateTimePicker.Enabled = False
                Me.DateOfBaptismDateTimePicker.Value = Date.Today()
            End If
        End If

    End Sub
    Private Sub ConvertedCheckBox_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ConvertedCheckBox.CheckedChanged

        If FrmShown Then
            If Me.ConvertedCheckBox.Checked Then
                Me.DateOfConversionDateTimePicker.Enabled = True
            Else
                Me.DateOfConversionDateTimePicker.Enabled = False
                Me.DateOfConversionDateTimePicker.Value = Date.Today()
            End If
        End If

    End Sub

    Private Sub OtherFamilyMembersDataGridView_CellBeginEdit(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellCancelEventArgs) Handles OtherFamilyMembersDataGridView.CellBeginEdit

        If Me.OtherFamilyMembersDataGridView.CurrentRow.IsNewRow Then
            Me.OtherFamilyMembersDataGridView.CurrentRow.Cells(Me.dgvID.DisplayIndex).Value = 0
            Me.OtherFamilyMembersDataGridView.CurrentRow.Cells(Me.dgvMemberID.DisplayIndex).Value = _customerID
        End If

    End Sub

    Private Sub OtherFamilyMembersDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles OtherFamilyMembersDataGridView.CellContentClick

    End Sub

    Private Sub OtherFamilyMembersDataGridView_CellLeave(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles OtherFamilyMembersDataGridView.CellLeave

        Try

            If Me.OtherFamilyMembersDataGridView.IsCurrentCellInEditMode = True Then

                If OtherFamilyMembersDataGridView.IsCurrentCellDirty Then
                    OtherFamilyMembersDataGridView.CommitEdit(DataGridViewDataErrorContexts.Commit)
                End If

                MainMDI.StatusLabel.ForeColor = Color.Black
                MainMDI.StatusLabel.Text = "Ready"

                Dim IDIndx As Integer = Me.dgvID.DisplayIndex
                Dim OtherMemberIndx As Integer = Me.dgvOtherMemberID.DisplayIndex
                Dim OtherMemberNamIndx As Integer = Me.dgvMemberName.DisplayIndex

                If Me.OtherFamilyMembersDataGridView.CurrentRow.Cells(IDIndx).Value Is DBNull.Value Then
                    Me.OtherFamilyMembersDataGridView.CurrentRow.Cells(IDIndx).Value = 0
                End If
                If Me.OtherFamilyMembersDataGridView.CurrentRow.Cells(IDIndx).Value Is Nothing Then
                    Me.OtherFamilyMembersDataGridView.CurrentRow.Cells(IDIndx).Value = 0
                End If

                If Me.OtherFamilyMembersDataGridView.CurrentRow.Cells(OtherMemberIndx).Value Is DBNull.Value Then
                    Me.OtherFamilyMembersDataGridView.CurrentRow.Cells(OtherMemberIndx).Value = 0
                End If
                If Me.OtherFamilyMembersDataGridView.CurrentRow.Cells(OtherMemberIndx).Value Is Nothing Then
                    Me.OtherFamilyMembersDataGridView.CurrentRow.Cells(OtherMemberIndx).Value = 0
                End If

                Dim MyID As Integer = Me.OtherFamilyMembersDataGridView.CurrentRow.Cells(OtherMemberIndx).Value

                Dim FNam As String = ""
                Dim SNam As String = ""
                Dim MNam As String = ""

                If con.State = ConnectionState.Closed Then con.Open()
                Dim Rows As New OleDbCommand
                Dim dr As OleDbDataReader
                Dim Str As String = "SELECT * FROM Customer WHERE CustomerID = " & MyID

                Rows.CommandText = Str
                Rows.Connection = con
                dr = Rows.ExecuteReader()

                Do While dr.Read()
                    If Not dr("FirstName") Is DBNull.Value Then FNam = dr("FirstName")
                    If Not dr("MiddleName") Is DBNull.Value Then MNam = dr("MiddleName")
                    If Not dr("Surname") Is DBNull.Value Then SNam = dr("Surname")
                    Exit Do
                Loop

                Me.OtherFamilyMembersDataGridView.CurrentRow.Cells(OtherMemberNamIndx).Value = FNam & " " & MNam & " " & SNam

                If con.State = ConnectionState.Open Then con.Close()

            End If

        Catch ex As Exception

        End Try

    End Sub

    Private Sub DocumentManagementTab_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DocumentManagementTab.Click

    End Sub

    Private Sub MyTabControl_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyTabControl.SelectedIndexChanged
        If Me.MyTabControl.SelectedTab Is Me.OtherFamilyMembersTab Then
            Me.dgvID.Visible = False
            Me.OtherFamilyMembersDataGridView.Focus()
        End If
    End Sub

    Private Sub MyTabControl_TabIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyTabControl.TabIndexChanged

    End Sub

    Private Sub OtherFamilyMembersDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles OtherFamilyMembersDataGridView.DataError

    End Sub

    Private Sub DateOfBirthDateTimePicker_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DateOfBirthDateTimePicker.ValueChanged

        Me.DateOfBirthLabel.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub MaritalStatusIDComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MaritalStatusIDComboBox.SelectedIndexChanged

        Me.MaritalStatusIDLabel.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub DeleteToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DeleteToolStripMenuItem.Click

        Try
            If Me.OtherFamilyMembersDataGridView.CurrentRow.IsNewRow = False Then
                Dim result As DialogResult

                result = MessageBox.Show("Are you sure you want to Remove the Current Row?  " & _
                "You cannot undo once deleted.", _
                "Delete Row", _
                MessageBoxButtons.YesNo, _
                MessageBoxIcon.Question, _
                MessageBoxDefaultButton.Button2)

                If result = Windows.Forms.DialogResult.Yes Then
                    Me.Validate()
                    Dim ID As Integer = Me.OtherFamilyMembersDataGridView.CurrentRow.Cells(Me.dgvID.DisplayIndex).Value
                    Me.OtherFamilyMembersDataGridView.Rows.Remove(Me.OtherFamilyMembersDataGridView.CurrentRow)
                    If con.State = ConnectionState.Closed Then con.Open()
                    Dim rws As New OleDbCommand
                    Dim str As String = ""
                    'Get the Balance BF
                    str = "DELETE FROM OtherFamilyMembers WHERE ID = " & ID
                    rws.CommandText = str
                    rws.Connection = con
                    rws.ExecuteNonQuery()
                    If con.State = ConnectionState.Open Then con.Close()
                    MainMDI.StatusLabel.Text = "Row Successfully Removed"
                End If

            Else
                System.Console.Beep()
                MainMDI.StatusLabel.Text = "You cannot delete an empty row!"
            End If

        Catch ex As Exception
            MessageBox.Show("Problem Deleting Row: " & ex.Message, "Delete Row!")
        End Try

    End Sub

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


    Private Sub PrintButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PrintButton.Click

        Try

            If ProgressNotesRichTextBox.Text = "" Then
                System.Console.Beep()
                MainMDI.StatusLabel.Text = "No notes to print"
                Exit Sub
            End If

            Dim MyID As Integer = _customerID

            If CustomerValidate() Then

                Call PresaveMember()

                Call PrintSetting()

                If PrintSet = True Then 'print settings is True i.e OK

                    MainMDI.StatusLabel.Text = "Printing ..."

                    Me.Cursor = Cursors.WaitCursor

                    MainMDI.CompanyInfoTableAdapter.Fill(MainMDI.MyDataSet.CompanyInfo)
                    MainMDI.CustomerTableAdapter.Fill(MainMDI.MyDataSet.Customer)

                    'Instantiate the Report
                    Dim cryRpt As New crMemberNotes
                    'Declare a variable of the type Dataset
                    cryRpt.SetDataSource(MainMDI.MyDataSet)
                    'Assign Parameters
                    cryRpt.SetParameterValue("MemberID", MyID)

                    cryRpt.PrintOptions.PrinterName = PrinterName
                    cryRpt.PrintToPrinter(nCopy, False, sPage, ePage)

                    MainMDI.StatusLabel.Text = "Print Successful"

                    Me.Cursor = Cursors.Default

                End If

            End If

        Catch ex As Exception
            MainMDI.StatusLabel.Text = "Ready"
        End Try

        Me.Cursor = Cursors.Default

    End Sub

    Private Sub ExportButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ExportButton.Click

        Try

            If ProgressNotesRichTextBox.Text = "" Then
                System.Console.Beep()
                MainMDI.StatusLabel.Text = "No notes to print"
                Exit Sub
            End If

            Dim MyID As Integer = _customerID

            If CustomerValidate() Then

                Dim Sel As Integer = 0
                Dim frm As New SelectExportMode
                frm.ShowDialog()
                Sel = frm.Sel
                frm = Nothing

                If Sel = 0 Then
                    MainMDI.StatusLabel.Text = "No export mode selected!"
                    Exit Sub
                End If

                Call PresaveMember()

                Call SaveSettings()

                If SaveSet = True Then 'Save settings is True i.e OK

                    MainMDI.StatusLabel.Text = "Exporting ..."
                    Me.Cursor = Cursors.WaitCursor

                    MainMDI.CompanyInfoTableAdapter.Fill(MainMDI.MyDataSet.CompanyInfo)
                    MainMDI.CustomerTableAdapter.Fill(MainMDI.MyDataSet.Customer)

                    'Instantiate the Report
                    Dim cryRpt As New crMemberNotes

                    cryRpt.SetDataSource(MainMDI.MyDataSet)
                    'Assign Parameters
                    cryRpt.SetParameterValue("MemberID", MyID)

                    If Sel = 1 Then
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, destinationPath & "\MemberNotes.pdf")
                    ElseIf Sel = 2 Then
                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.WordForWindows, destinationPath & "\MemberNotes.doc")
                    End If



                    MainMDI.StatusLabel.Text = "Export Successful"

                    Me.Cursor = Cursors.Default

                End If

            End If

        Catch ex As Exception
            MainMDI.StatusLabel.Text = "Ready"
        End Try

        Me.Cursor = Cursors.Default

    End Sub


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

    Private Sub PresaveMember()

        Dim NewCon As New OleDbConnection(GetConString)
        If NewCon.State = ConnectionState.Closed Then NewCon.Open()

        Try

            Dim Rows As New OleDbCommand

            Dim Str As String = "UPDATE Customer SET FirstName = """ & Me.FirstNameTextBox.Text & _
                                        """, MiddleName = """ & Me.MiddleNameTextBox.Text & _
                                        """, Surname = """ & Me.SurnameTextBox.Text & _
                                        """, ProgressNotes = """ & Me.ProgressNotesRichTextBox.Text & _
                                        """, TitleID = " & GetCurrentTitleID() & _
                                         " WHERE (CustomerID = " & _customerID & ")"

            Rows.CommandText = Str
            Rows.Connection = NewCon
            Rows.ExecuteNonQuery()

        Catch ex As Exception
            'MessageBox.Show("Error! " & ex.Message)
        End Try

        If NewCon.State = ConnectionState.Open Then NewCon.Close()

    End Sub

    ' Variable to store the selected Excel file path
    Private excelFilePath As String = ""
    Dim mdT As DataTable = Nothing

    Private Sub ImportButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ImportButton.Click


        ' Check if an Excel file is loaded
        If String.IsNullOrEmpty(excelFilePath) Then
            MessageBox.Show("Please load an Excel file first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        ' Get the selected sheet name
        Dim sheetNamed As String = ComboBox1.SelectedItem.ToString()

        ' Use the selected Excel file path
        Dim connectionString As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & excelFilePath & ";Extended Properties='Excel 12.0 Xml;HDR=YES;'"

        ' Read data from the selected sheet
        Using conn As New OleDbConnection(connectionString)
            conn.Open()
            Dim query As String = "SELECT * FROM [" & sheetNamed & "]"
            Dim cmd As New OleDbCommand(query, conn)
            Dim adapter As New OleDbDataAdapter(cmd)
            Dim dt As New DataTable()
            adapter.Fill(dt)

            ' Display data in DataGridView (optional)
            DataGridView1.DataSource = dt
            mdT = dt

            ' Save data to Access database
            '  SaveToAccessDatabase(dt)
        End Using
    End Sub


    ' Function to save data to the Access database
    Private Sub SaveToAccessDatabase(ByVal dt As DataTable)
        Dim accessConnectionString As String = GetConString()
        Using conn As New OleDbConnection(accessConnectionString)
            conn.Open()
            For Each row As DataRow In dt.Rows


                Dim ID As Integer = _customerID


                'Populate values to save to the account posting
                JournDate = Date.Now()
                OBJournNoGen = "Cust/Open/Bal "
                _OBTransType = 16

                JournTableName = "Customer"
                JournTableID = 1
                JournARAmt = Me.AROpeningBalTextBox.Text
                JournAccountID2 = 2 'Equity account
                JFYClosed = False
                _OBPosting = True
                _OBClosedFY = False

                'check if it is clone
                If Me.CloneCheckBox.Checked = True Then 'this is a clone
                    _customerID = 0
                End If

                Dim isNewRec As Boolean = False
                If _customerID = 0 Then 'new record
                    isNewRec = True
                End If


                Dim TitleID As Integer = If(IsDBNull(row("Title")), 1, row("Title").ToString()) 'row("Title")
                Dim Surname As String = If(IsDBNull(row("Surname")), "", row("Surname").ToString()) 'row("Surname")
                Dim FirstName As String = If(IsDBNull(row("FirstName")), 1, row("FirstName").ToString()) 'row("FirstName")
                Dim MiddleName As String = row("MiddleName")
                Dim CompanyName As String = row("FullNames")
                Dim LegalName As String = "" 'Me.LegalNameTextBox.Text
                Dim POBox As String = ""
                Dim PostalCode As String = "00100"
                Dim Estate As String = row("Estate")
                Dim Road As String = "ChurchRoad"
                Dim Town As String = "Nairobi"
                '  Dim Tel As String = row("Tel")
                Dim Tel As String = If(IsDBNull(row("Tel")), "000", row("Tel").ToString())
                Dim Fax As String = ""
                Dim Email As String = If(IsDBNull(row("Email")), "Emails", row("Email").ToString()) 'row("Email")
                Dim Website As String = ""
                Dim IDNo As String = row("IDNo")
                Dim PPNo As String = ""
                Dim Active As Boolean = True
                Dim CustomerDetails As String = CompanyName

                Dim ExchangeRate As Double = 1
                Dim ARID As Integer = 0
                Dim AROpeningBal As Double = 0.0
                Dim MTypeID As Integer = row("MemberType")

                '  If isNewRec Then
                ExchangeRate = 1
                ARID = 11
                AROpeningBal = 0
                ' End If
                Dim AcRecievableID As Integer = ARID 'GetCurrentAccountID()

                If Me.FileListBox.Tag Is DBNull.Value Then Me.FileListBox.Tag = ""
                If Me.FileListBox.Tag Is Nothing Then Me.FileListBox.Tag = ""
                Dim AttachedDocuments As String = Me.FileListBox.Tag

                'Membership
                Dim MaritalStatusID As Integer = 1
                Dim MaritalDesc As String = ""

                Dim SpecialCondition As String = "NA"
                Dim Baptist As Boolean = True
                Dim BaptismDate As Date = row("BaptisimDate")
                Dim BaptismPlace As String = "Nairobi"
                Dim Converted As Boolean = True
                Dim ConversionDate As Date = Date.Today() 'row("ConversionDate")
                Dim ConversionCircumstances As String = "NA"
                Dim LocalChurch As String = "NA"
                Dim LocalChurchParticipation As String = "NA"
                Dim Gifts As String = "NA"

                Dim Occupation As String = "NA"
                Dim Employer As String = "NA"
                Dim EmployerAddress As String = "NA"

                Dim DateJoined As Date = row("DateJoined")
                Dim PreviousChurch As String = "NA"
                Dim MinistryOfInterest As String = "NA"
                Dim MemberType As Integer = 1

                Dim DateOfBirth As Date = row("DateOfBirth")
                Dim ProgressNotes As String = "NA"

                Dim Interests As String = "NA"
                Dim Hobby As String = "NA"

                Dim isIDNo As Boolean = True
                Dim RefNo As String = row("MemberNo")

                'Dim ItemIDs here
                'Save the member First then 

                Dim rowsAffected As Integer = 0
                Dim isPPNo As Boolean = False
                isNewRec = True
                _customerID = 0
                rowsAffected = SaveCustomer(isNewRec, _
                                    _customerID, _
                                     TitleID, _
                                     Surname, _
                                     FirstName, _
                                     MiddleName, _
                                     CompanyName, _
                                     LegalName, _
                                     POBox, _
                                     PostalCode, _
                                     Estate, _
                                     Road, _
                                     Town, _
                                     Tel, _
                                     Fax, _
                                     Email, _
                                     Website, _
                                     IDNo, _
                                     PPNo, _
                                     Active, _
                                     CustomerDetails, _
                                     ExchangeRate, _
                                     ARID, _
                                     AROpeningBal, _
                                     AcRecievableID, _
                                     AttachedDocuments, _
                                     MaritalStatusID, _
                                     MaritalDesc, _
                                     SpecialCondition, _
                                     Baptist, _
                                     BaptismDate, _
                                     BaptismPlace, _
                                     Converted, _
                                     ConversionDate, _
                                     ConversionCircumstances, _
                                     LocalChurch, _
                                     LocalChurchParticipation, _
                                     Gifts, _
                                     Occupation, _
                                     Employer, _
                                     EmployerAddress, _
                                     DateJoined, _
                                     PreviousChurch, _
                                     MinistryOfInterest, _
                                     MemberType, _
                                     DateOfBirth, _
                                     ProgressNotes, _
                                     Interests, _
                                     Hobby, _
                                     isIDNo, _
                                     RefNo, _
                                     isPPNo, isFamilyCheckBox.Checked, mFamilyID)

                If con.State = ConnectionState.Open Then con.Close()

                If rowsAffected > 0 Then

                    MainMDI.StatusLabel.Text = "Record successfully Updated."
                    isNewRec = True
                    If isNewRec Then
                        NewMyID = GetMyTableNewID("CustomerID", "Customer")
                        CustomerID = NewMyID
                        JournNameID = NewMyID

                        'Posting Opening Balances
                        JournMemo = Surname & "'s" & " A/R Opening balance as on " & Date.Today()
                        jdtd = Date.Today()
                        jcustID = NewMyID
                        jactID = 11

                        If con.State = ConnectionState.Open Then con.Close()
                        '  Call MemberNoGen(NewMyID)
                        If con.State = ConnectionState.Open Then con.Close()

                    End If
                    '  Call SaveOtherFamilyMembers(NewMyID)
                Else
                    Exit Sub
                End If
                'Dim Tithe As Decimal = row("Tithes")
                'Dim DevFund As Decimal = row("BuildingDevelopment")
                'Dim ChurchOffering As Decimal = row("ChurchBudget")
                'Dim WorldMission As Decimal = row("WorldMission")
                'Dim ConferenceEducation As Decimal = row("ConferenceEducation")
                'Dim SpecialOffering As Decimal = row("Special Offering")
                'Dim ChurchBudget As Decimal = row("ChurchBudget")
                'Dim hSabbath As Decimal = row("13thSabbath")

                Dim Tithe As Decimal = 0
                Dim DevFund As Decimal = 0
                Dim ChurchOffering As Decimal = 0
                Dim WorldMission As Decimal = 0
                Dim ConferenceEducation As Decimal = 0
                Dim SpecialOffering As Decimal = 0
                Dim ChurchBudget As Decimal = 0
                Dim hSabbath As Decimal = 0

                Dim iItemname As String = "Tithe"
                Dim iIncomeActID As Integer = 2
                Dim jMemo As String = JournMemo

                If Tithe <> 0 Then

                    'Call the JournalPostings then
                    itemID = 1
                    iItemname = "Tithe"
                    iIncomeActID = GetFieldVal("Items", "IncACID", "ItemID = " & itemID)
                    jMemo = Surname & " " & iItemname & "'s" & " Contribution as on " & Date.Today()
                    Call PostJournals(itemID, NewMyID, Tithe, iItemname, iIncomeActID, jMemo)
                End If

                If DevFund <> 0 Then

                    'Call the JournalPostings then
                    itemID = 27
                    iItemname = "Development Fund"
                    iIncomeActID = GetFieldVal("Items", "IncACID", "ItemID = " & itemID)
                    jMemo = Surname & " " & iItemname & "'s" & " Contribution as on " & Date.Today()
                    Call PostJournals(itemID, NewMyID, DevFund, iItemname, iIncomeActID, jMemo)
                End If

                If hSabbath <> 0 Then

                    'Call the JournalPostings then
                    itemID = 20
                    iItemname = "13thSabbath"
                    iIncomeActID = GetFieldVal("Items", "IncACID", "ItemID = " & itemID)
                    jMemo = Surname & " " & iItemname & "'s" & " Contribution as on " & Date.Today()
                    Call PostJournals(itemID, NewMyID, hSabbath, iItemname, iIncomeActID, jMemo)
                End If

                'Dim query As String = "INSERT INTO Journal (CustomerID, TitheID, TitheName, Amount, Dated, PaymentMethodID, Description, Active, AttachedDocument) " &
                '                      "VALUES (@CustomerID, @TitheID, @TitheName, @Amount, @Dated, @PaymentMethodID, @Description, @Active, @AttachedDocument)"

                'Using cmd As New OleDbCommand(query, conn)
                '    cmd.Parameters.AddWithValue("@CustomerID", row("CustomerID"))
                '    cmd.Parameters.AddWithValue("@TitheID", row("TitheID"))
                '    cmd.Parameters.AddWithValue("@TitheName", row("TitheName"))
                '    cmd.Parameters.AddWithValue("@Amount", row("Amount"))
                '    cmd.Parameters.AddWithValue("@Dated", row("Dated"))
                '    cmd.Parameters.AddWithValue("@PaymentMethodID", row("PaymentMethodID"))
                '    cmd.Parameters.AddWithValue("@Description", row("Description"))
                '    cmd.Parameters.AddWithValue("@Active", True) ' Set Active to True by default
                '    cmd.Parameters.AddWithValue("@AttachedDocument", DBNull.Value) ' Set AttachedDocument to NULL by default

                '    cmd.ExecuteNonQuery()
                'End Using
            Next
        End Using
        MessageBox.Show("Data saved to Access database successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub


    Dim ActivityID As Integer = 1

    Private Sub PostJournals(ByVal ItemIDs As Integer, ByVal mCustomerID As Integer, ByVal iAmount As Double, ByVal iItemName As String, ByVal iItemActID As Integer, ByVal iCustmsg As String)

        suppID = 0
        jNo = "Collections "
        ttpID = 8
        tblID = 1 'Company
        actID = 4 'Treasury
        ActivityID = 1
        custID = mCustomerID

        nameID = custID

        desc = iCustmsg

        tblName = "Member"

        ItmactID = iItemActID 'Ministry Expense

        cusMsg = desc
        memo = desc
        quan = 1
        itemID = ItemIDs

        rate = iAmount
        amt = iAmount
        tAmt = amt
        amtdue = 0.0

        paid = True
        'ExchRate = ExRate
        'Curr = FCurrencyID
        dtd = Date.Today()
        active = True


        'check not to post journal if Pay groupbox is disabled

        Call SaveJournal(isNew, 0, dtd.Date, jNo, PONo, chqNo, ttpID, actID, undepGp, depTo, depToID, 1, tAmt, suppID, custID, tenID, lldID, amtpd, bal, amtdue, credits, 0.0, pymt, nameID, tblID, tblName, clsID, pymthID, address, memo, cusMsg, billRcd, billed, credit, incVAT, toPrint, unDep, delvd, paid, void, refund, refunded, reconciled, opening, posted, active, FYclose, ConvJID, Conv, ExchRate, Curr)

        If con.State = ConnectionState.Open Then con.Close()
        myJID = GetMyTableNewID("JournalID", "Journal")
        If con.State = ConnectionState.Open Then con.Close()

        jNo = TransactionSerialGen(myJID, 8)
        jBSID = 0
        jPLID = 0
        InvNo = jNo

        'Dr Bank
        Call SaveActPosting(isNew, myJID, desc, jBSID, jPLID, jNo, dtd, ttpID, actID, 1, tAmt, posted, FYclose, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr)

        '7: Salary Expense account
        'Save Details
        ''
        Call SaveJournalBSSQL(isNew, _
                    jBSID, _
                    myJID, _
                    itemID, _
                    desc, _
                    quan, _
                    rate, _
                    tAmt, _
                    taxID, _
                    taxAmt, _
                     ItmactID, _
                   2, _
                    8, _
                    ActivityID, _
                    False, _
                    0)

        If con.State = ConnectionState.Open Then con.Close()
        jBSID = GetMyTableNewID("JournalBSID", "JournalBS")
        If con.State = ConnectionState.Open Then con.Close()

        'Dr Ministry Expense
        'Ministry/Activity Posting

        Call SaveActPosting(isNew, myJID, desc, jBSID, jPLID, jNo, dtd, ttpID, ItmactID, 2, tAmt, posted, FYclose, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr)


        If con.State = ConnectionState.Open Then con.Close()


        'Reset the JournalID and all the parameters here

    End Sub
#Region ""
#Region "Journal"

    'Journal
    Dim isNew As Boolean = True
    Dim myJID As Integer = 0
    Dim dtd As Date = Date.Today()
    Dim jNo As String = "Ref"
    Dim PONo As String = ""
    Dim chqNo As String = ""
    Dim ttpID As Integer = 0
    Dim actID As Integer = 0
    Dim mainActID As Integer = 0
    Dim undepGp As Boolean = False
    Dim depTo As Boolean = True
    Dim depToID As Integer = 0
    Dim DrCrID As Integer = 0
    Dim tAmt As Double = 0.0
    Dim suppID As Integer = 0
    Dim custID As Integer = 0
    Dim tenID As Integer = 0
    Dim lldID As Integer = 0
    Dim amtpd As Double = 0.0
    Dim bal As Double = 0.0
    Dim amtdue As Double = 0.0
    Dim credits As Double = 0.0
    Dim pymt As Double = 0.0
    Dim nameID As Integer = 0
    Dim tblID As Integer = 2
    Dim tblName As String = "Company"
    Dim clsID As Integer = 1
    Dim pymthID As Integer = 0
    Dim address As String = ""
    Dim memo As String = ""
    Dim cusMsg As String = ""
    Dim billRcd As Boolean = False
    Dim billed As Boolean = False
    Dim credit As Boolean = False
    Dim incVAT As Boolean = False
    Dim toPrint As Boolean = False
    Dim unDep As Boolean = False
    Dim delvd As Boolean = True
    Dim paid As Boolean = False
    Dim void As Boolean = False
    Dim refund As Boolean = False
    Dim refunded As Boolean = False
    Dim reconciled As Boolean = False
    Dim opening As Boolean = False
    Dim posted As Boolean = True
    Dim active As Boolean = True
    Dim FYclose As Boolean = False
    Dim ConvJID As Integer = 0
    Dim Conv As Boolean = False
    Dim ExchRate As Double = 1.0
    Dim linkedto As Integer = 0
    Dim Curr As Integer = CoHomeCurrID

    'BS
    Dim myBSID As Integer = 0
    Dim jID As Integer = 0
    Dim itemID As Integer = 38 'Rental Service
    Dim desc As String = ""
    Dim quan As Double = 0.0
    Dim rate As Double = 0.0
    Dim amt As Double = 0.0
    Dim taxID As Integer = 0
    Dim taxAmt As Double = 0.0
    Dim ItmactID As Integer = 48 'Rental Income

    'ActPost
    Dim jBSID As Integer = 0
    Dim jPLID As Integer = 0
    Dim dated As Date = Date.Today()
    Dim PostactID As Integer = 0

    Dim InvNewID As Integer = 0
    Dim PayNewID As Integer = 0
    Dim RefNo As String = ""
    Dim InvNo As String = ""

#End Region

#End Region
    Private Sub DataGridView1_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick

    End Sub

    Private Sub LoadExcelSheetButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LoadExcelSheetButton.Click
        Dim openFileDialog As New OpenFileDialog()
        openFileDialog.Filter = "Excel Files|*.xlsx"
        openFileDialog.Title = "Select an Excel File"

        If openFileDialog.ShowDialog() = DialogResult.OK Then
            ' Store the selected file path
            excelFilePath = openFileDialog.FileName

            Dim connectionString As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & excelFilePath & ";Extended Properties='Excel 12.0 Xml;HDR=YES;'"

            Using conn As New OleDbConnection(connectionString)
                conn.Open()

                ' Get the list of sheets in the Excel file
                Dim schemaTable As DataTable = conn.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, Nothing)
                Dim sheetNames As New List(Of String)()

                For Each row As DataRow In schemaTable.Rows
                    Dim sheetName As String = row("TABLE_NAME").ToString()
                    sheetNames.Add(sheetName)
                Next

                ' Populate the ComboBox with sheet names
                ComboBox1.DataSource = sheetNames
                ComboBox1.SelectedIndex = 0 ' Select the first sheet by default
            End Using

        End If

    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Call SaveToAccessDatabase(mdT)

    End Sub

    Dim mFamilyID As Integer = 0

    Private Sub isFamilyCheckBox_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles isFamilyCheckBox.CheckedChanged
        If isFamilyCheckBox.Checked = False Then
            Me.FamilyIDComboBox.Enabled = False
            '  Me.FamilyIDComboBox.SelectedIndex = 0
            Me.FamilyIDComboBox.Text = "Family Account"
            Me.isFamilyCheckBox.Text = "isFamily"
        Else
            Me.FamilyIDComboBox.Enabled = True
            '  Me.FamilyIDComboBox.SelectedIndex = -1
            Me.FamilyIDComboBox.Text = "Select Family Account"
            Me.isFamilyCheckBox.Text = "isIndividual"

        End If

    End Sub

    Private Sub LastTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LastTextBox.TextChanged

    End Sub

#Region "NEW PB IMPORT"

    Private Sub ImportExcelData()
        Try
            If String.IsNullOrEmpty(FileNameTextBox.Text) Then
                MessageBox.Show("Please select an Excel file first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End If

            If WorkSheetsComboBox.SelectedIndex = -1 Then
                MessageBox.Show("Please select a worksheet.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End If

            ' Clear existing data
            ImportsDataGridView.Rows.Clear()

            Dim excelFilePath As String = FileNameTextBox.Text
            Dim sheetName As String = WorkSheetsComboBox.Text
            Dim startRange As String = FirstTextBox.Text.Trim() ' e.g., "A5"
            Dim endRange As String = LastTextBox.Text.Trim()   ' e.g., "F10"

            ' Read Excel data
            Dim excelData As DataTable = ReadExcelRange(excelFilePath, sheetName, startRange, endRange)
            If excelData Is Nothing OrElse excelData.Rows.Count = 0 Then
                MessageBox.Show("No data found in the specified range.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If

            ' Process and import data
            Dim importResults As ImportResults = ProcessExcelData(excelData)

            ' Display results
            DisplayImportResults(importResults)

        Catch ex As Exception
            MessageBox.Show("Error importing data: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Function ReadExcelRange(ByVal filePath As String, ByVal sheetName As String, ByVal startRange As String, ByVal endRange As String) As DataTable
        Try
            Dim excelConnString As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & filePath & ";Extended Properties='Excel 12.0 Xml;HDR=NO;IMEX=1';"

            Using conn As New OleDbConnection(excelConnString)
                conn.Open()

                ' Debug: Show what we're receiving
                MessageBox.Show("Sheet name received: '" & sheetName & "'" & Environment.NewLine &
                              "Start range: " & startRange & Environment.NewLine &
                              "End range: " & endRange, "Debug Info", MessageBoxButtons.OK, MessageBoxIcon.Information)

                ' Remove any existing $ from sheet name and add it properly
                Dim cleanSheetName As String = sheetName.TrimEnd("$"c)
                Dim query As String = "SELECT * FROM [" & cleanSheetName & "$" & startRange & ":" & endRange & "]"

                MessageBox.Show("Final query: " & query, "Debug Query", MessageBoxButtons.OK, MessageBoxIcon.Information)

                Dim dataTable As New DataTable()

                Using adapter As New OleDbDataAdapter(query, conn)
                    adapter.Fill(dataTable)
                End Using

                MessageBox.Show("Rows read: " & dataTable.Rows.Count, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

                Return dataTable

            End Using

        Catch ex As Exception
            MessageBox.Show("Error reading Excel range: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function
    Private Function ProcessExcelData(ByVal excelData As DataTable) As ImportResults
        Dim results As New ImportResults()

        For Each row As DataRow In excelData.Rows
            Try
                ' Skip empty rows
                If IsRowEmpty(row) Then
                    results.SkippedEmpty += 1
                    Continue For
                End If

                ' Extract data from Excel columns
                Dim excelDate As String = GetColumnValue(row, 0) ' Column A - Date
                Dim mpesaTransID As String = GetColumnValue(row, 1) ' Column B - Mpesa Transaction ID
                Dim payerMobile As String = GetColumnValue(row, 2) ' Column C - Payer Mobile
                Dim merchantID As String = GetColumnValue(row, 3) ' Column D - Merchant Id
                Dim description As String = GetColumnValue(row, 4) ' Column E - Description
                Dim amount As String = GetColumnValue(row, 5) ' Column F - Amount

                ' In your main processing loop
                ' Dim description As String = "254722874892tithes" ' From Excel
                Dim descParts As DescParts = ParseDescription(description)

                ' Now you have both parts:
                Dim extractedPhone As String = descParts.PhonePart ' "+254722874892"
                Dim extractedText As String = descParts.TextPart   ' "tithes"

                ' Use them in your grid

                ' Process phone number
                Dim processedPhone As String = extractedPhone 'ProcessPhoneNumber(payerMobile)
                If String.IsNullOrEmpty(processedPhone) Then
                    results.SkippedInvalidPhone += 1
                    Continue For
                End If


                ' Find customer in database
                Dim customerInfo As CustomerInfo = FindCustomerByPhone(processedPhone)

                ' Parse description to separate number and text
                '  Dim descParts As DescParts = ParseDescription(description)

                ' Add to DataGridView
                AddToDataGridView(customerInfo, processedPhone, excelDate, mpesaTransID, description, descParts.TextPart, amount)

                results.Imported += 1
                If customerInfo.CustomerID > 0 Then
                    results.Matched += 1
                Else
                    results.Unmatched += 1
                End If

            Catch ex As Exception
                results.Errors += 1
                Debug.WriteLine("Error processing row: " & ex.Message)
            End Try
        Next

        ' Calculate total
        CalculateTotalAmount()

        Return results
    End Function

    Private Function ProcessPhoneNumber(ByVal phoneFromExcel As String) As String
        Try
            If String.IsNullOrEmpty(phoneFromExcel) Then Return ""

            ' Handle scientific notation (2.54723E+11)
            Dim cleanPhone As String = phoneFromExcel.Trim()

            ' Convert scientific notation to normal number
            If cleanPhone.Contains("E+") Then
                Try
                    Dim numericValue As Double = Convert.ToDouble(cleanPhone)
                    cleanPhone = numericValue.ToString("F0") ' Convert to integer without decimals
                Catch
                    Return ""
                End Try
            End If

            ' Remove any non-digit characters
            Dim digitsOnly As String = ""
            For Each c As Char In cleanPhone
                If Char.IsDigit(c) Then
                    digitsOnly &= c
                End If
            Next

            ' Format as international number
            If digitsOnly.StartsWith("254") AndAlso digitsOnly.Length = 12 Then
                Return "+" & digitsOnly
            ElseIf digitsOnly.StartsWith("0") AndAlso digitsOnly.Length = 10 Then
                Return "+254" & digitsOnly.Substring(1)
            ElseIf digitsOnly.Length = 9 Then
                Return "+254" & digitsOnly
            Else
                Return "" ' Invalid format
            End If

        Catch ex As Exception
            Return ""
        End Try
    End Function

    Private Function FindCustomerByPhone(ByVal phoneNumber As String) As CustomerInfo
        Dim customerInfo As New CustomerInfo()

        Try
            Using conn As New OleDbConnection(GetConString())
                conn.Open()

                Dim query As String = "SELECT CustomerID, CustomerDetails, Tel FROM Customer WHERE Tel = @PhoneNumber"

                Using cmd As New OleDbCommand(query, conn)
                    cmd.Parameters.AddWithValue("@PhoneNumber", phoneNumber)

                    Using reader As OleDbDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            customerInfo.CustomerID = Convert.ToInt32(reader("CustomerID"))
                            customerInfo.CustomerName = reader("CustomerDetails").ToString()
                            customerInfo.PhoneNumber = reader("Tel").ToString()
                        Else
                            ' No match found
                            customerInfo.CustomerID = 0
                            customerInfo.CustomerName = "No Member"
                            customerInfo.PhoneNumber = phoneNumber
                        End If
                    End Using
                End Using
            End Using

        Catch ex As Exception
            customerInfo.CustomerID = 0
            customerInfo.CustomerName = "No Member"
            customerInfo.PhoneNumber = phoneNumber
        End Try

        Return customerInfo
    End Function

    Private Function ParseDescription1(ByVal description As String) As DescParts
        Dim parts As New DescParts()

        Try
            If String.IsNullOrEmpty(description) Then
                parts.TextPart = ""
                Return parts
            End If

            ' Find where numbers end and text begins
            Dim textStartIndex As Integer = 0
            For i As Integer = 0 To description.Length - 1
                If Not Char.IsDigit(description(i)) Then
                    textStartIndex = i
                    Exit For
                End If
            Next

            ' Extract text part (everything after the numbers)
            If textStartIndex > 0 Then
                parts.TextPart = description.Substring(textStartIndex).Trim()
            Else
                parts.TextPart = description.Trim()
            End If

        Catch ex As Exception
            parts.TextPart = description.Trim()
        End Try

        Return parts
    End Function

    Private Function ParseDescription(ByVal description As String) As DescParts
        Dim parts As New DescParts()

        Try
            If String.IsNullOrEmpty(description) Then
                parts.PhonePart = ""
                parts.TextPart = ""
                Return parts
            End If

            ' Find where numbers end and text begins
            Dim textStartIndex As Integer = description.Length
            For i As Integer = 0 To description.Length - 1
                If Not Char.IsDigit(description(i)) Then
                    textStartIndex = i
                    Exit For
                End If
            Next

            ' Extract phone part
            If textStartIndex > 0 Then
                Dim rawPhone As String = description.Substring(0, textStartIndex).Trim()
                parts.PhonePart = FormatExtractedPhone(rawPhone)
            Else
                parts.PhonePart = ""
            End If

            ' Extract text part
            If textStartIndex < description.Length Then
                parts.TextPart = description.Substring(textStartIndex).Trim()
            Else
                parts.TextPart = ""
            End If

        Catch ex As Exception
            parts.PhonePart = ""
            parts.TextPart = description.Trim()
        End Try

        Return parts
    End Function

    Private Function FormatExtractedPhone(ByVal rawPhone As String) As String
        If String.IsNullOrEmpty(rawPhone) Then Return ""

        ' Remove any non-digit characters without LINQ
        Dim digitsOnly As String = ""
        For Each c As Char In rawPhone
            If Char.IsDigit(c) Then
                digitsOnly &= c
            End If
        Next

        ' Format as international number
        If digitsOnly.StartsWith("0") AndAlso digitsOnly.Length = 10 Then
            Return "+254" & digitsOnly.Substring(1)
        ElseIf digitsOnly.StartsWith("254") AndAlso digitsOnly.Length = 12 Then
            Return "+" & digitsOnly
        ElseIf digitsOnly.Length = 9 Then
            Return "+254" & digitsOnly
        Else
            Return digitsOnly ' Return as is if doesn't match expected formats
        End If
    End Function

    Public Class DescParts
        Public Property PhonePart As String
        Public Property TextPart As String
    End Class
    Private Sub AddToDataGridView(ByVal customerInfo As CustomerInfo, ByVal telPB As String, ByVal dated As String, ByVal transNo As String, ByVal description As String, ByVal descText As String, ByVal amount As String)
        Try
            Dim rowIndex As Integer = ImportsDataGridView.Rows.Add()

            With ImportsDataGridView.Rows(rowIndex)
                .Cells("dgvCustomerID").Value = customerInfo.CustomerID
                .Cells("dgvTelPB").Value = telPB
                .Cells("dgvTelERP").Value = customerInfo.PhoneNumber
                .Cells("dgvCustomerName").Value = customerInfo.CustomerName
                .Cells("dgvDated").Value = dated
                .Cells("dgvTransNo").Value = transNo
                .Cells("dgvDescription").Value = description
                .Cells("dgvDesc").Value = descText

                ' Parse amount
                Dim amountValue As Decimal
                If Decimal.TryParse(amount, amountValue) Then
                    .Cells("dgvAmount").Value = amountValue
                Else
                    .Cells("dgvAmount").Value = 0
                End If
            End With

        Catch ex As Exception
            Debug.WriteLine("Error adding row to DataGridView: " & ex.Message)
        End Try
    End Sub

    Private Sub CalculateTotalAmount()
        Try
            Dim total As Decimal = 0

            For Each row As DataGridViewRow In ImportsDataGridView.Rows
                If Not row.IsNewRow Then
                    Dim amountValue As Object = row.Cells("dgvAmount").Value
                    If amountValue IsNot Nothing AndAlso IsNumeric(amountValue) Then
                        total += Convert.ToDecimal(amountValue)
                    End If
                End If
            Next

            ' Add total row or update display
            AddTotalRow(total)

        Catch ex As Exception
            Debug.WriteLine("Error calculating total: " & ex.Message)
        End Try
    End Sub

    Private Sub AddTotalRow(ByVal total As Decimal)
        ' Add a total row at the bottom
        Dim totalRowIndex As Integer = ImportsDataGridView.Rows.Add()

        With ImportsDataGridView.Rows(totalRowIndex)
            .Cells("dgvCustomerName").Value = "TOTAL GRAND"
            .Cells("dgvAmount").Value = total
            .DefaultCellStyle.Font = New System.Drawing.Font(ImportsDataGridView.DefaultCellStyle.Font, FontStyle.Bold)
            .DefaultCellStyle.BackColor = Color.LightGray
        End With

        ' Update worksheet total textbox
        wTotalTextBox.Text = total.ToString("N2")
    End Sub

    Public Class ImportResults
        Public Property Imported As Integer
        Public Property Matched As Integer
        Public Property Unmatched As Integer
        Public Property SkippedEmpty As Integer
        Public Property SkippedInvalidPhone As Integer
        Public Property Errors As Integer
    End Class

    Public Class CustomerInfo
        Public Property CustomerID As Integer
        Public Property CustomerName As String
        Public Property PhoneNumber As String
    End Class

    Private Sub DisplayImportResults(ByVal results As ImportResults)
        Dim message As New StringBuilder()
        message.AppendLine("IMPORT RESULTS")
        message.AppendLine("==============")
        message.AppendLine("Records imported: " & results.Imported)
        message.AppendLine("Customers matched: " & results.Matched)
        message.AppendLine("Customers not found: " & results.Unmatched)
        message.AppendLine("Skipped (empty rows): " & results.SkippedEmpty)
        message.AppendLine("Skipped (invalid phone): " & results.SkippedInvalidPhone)
        message.AppendLine("Errors: " & results.Errors)
        message.AppendLine("")
        message.AppendLine("Total in grid: " & ImportsDataGridView.Rows.Count - 1) ' Exclude total row

        Me.ExportToPDFButton.Enabled = True
        Me.exportBtn.Enabled = False

        MessageBox.Show(message.ToString(), "Import Complete", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Function IsRowEmpty(ByVal row As DataRow) As Boolean
        For Each item As Object In row.ItemArray
            If item IsNot Nothing AndAlso Not String.IsNullOrEmpty(item.ToString().Trim()) Then
                Return False
            End If
        Next
        Return True
    End Function

    Private Function GetColumnValue(ByVal row As DataRow, ByVal columnIndex As Integer) As String
        If columnIndex < row.ItemArray.Length AndAlso row.ItemArray(columnIndex) IsNot Nothing Then
            Return row.ItemArray(columnIndex).ToString().Trim()
        End If
        Return ""
    End Function
#End Region
    'New Importations'

    Private Sub exportBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles exportBtn.Click
        Me.ExportToPDFButton.Enabled = False
        Me.exportBtn.Enabled = True

        ImportExcelData()
    End Sub


    Private Sub OpenFileButton_Click(ByVal sender As Object, ByVal e As EventArgs) Handles OpenFileButton.Click
        Using openFileDialog As New OpenFileDialog()
            openFileDialog.Filter = "Excel Files|*.xlsx;*.csv"
            openFileDialog.Title = "Select Excel File"

            If openFileDialog.ShowDialog() = DialogResult.OK Then
                FileNameTextBox.Text = openFileDialog.FileName
                LoadWorksheetNames(openFileDialog.FileName)
            End If
        End Using
    End Sub

    Private Sub LoadWorksheetNames1(ByVal filePath As String)
        Try
            WorkSheetsComboBox.Items.Clear()

            Dim excelConnString As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & filePath & ";Extended Properties='Excel 12.0 Xml;HDR=NO;IMEX=1';"

            Using conn As New OleDbConnection(excelConnString)
                conn.Open()
                Dim schemaTable As DataTable = conn.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, Nothing)

                For Each row As DataRow In schemaTable.Rows
                    Dim tableName As String = row("TABLE_NAME").ToString()
                    If tableName.EndsWith("$") Then
                        Dim sheetName As String = tableName.TrimEnd("$"c)
                        WorkSheetsComboBox.Items.Add(sheetName)
                    End If
                Next
            End Using

        Catch ex As Exception
            MessageBox.Show("Error loading worksheet names: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub LoadWorksheetNames(ByVal filePath As String)
        Try
            WorkSheetsComboBox.Items.Clear()

            Dim excelConnString As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & filePath & ";Extended Properties='Excel 12.0 Xml;HDR=NO;IMEX=1';"

            Using conn As New OleDbConnection(excelConnString)
                conn.Open()
                Dim schemaTable As DataTable = conn.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, Nothing)

                For Each row As DataRow In schemaTable.Rows
                    Dim tableName As String = row("TABLE_NAME").ToString()
                    ' Add ALL sheets, they will be properly quoted when used
                    WorkSheetsComboBox.Items.Add(tableName)
                Next
            End Using

            ' Auto-select if only one sheet exists
            If WorkSheetsComboBox.Items.Count = 1 Then
                WorkSheetsComboBox.SelectedIndex = 0
            End If

        Catch ex As Exception
            MessageBox.Show("Error loading worksheet names: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
#Region "Export Now"

#End Region

    Private Sub ExportToPDFButton_Click(ByVal sender As Object, ByVal e As EventArgs) Handles ExportToPDFButton.Click
        Try
            If ImportsDataGridView.Rows.Count = 0 OrElse ImportsDataGridView.Rows.Count = 1 AndAlso ImportsDataGridView.Rows(0).IsNewRow Then
                MessageBox.Show("No data to export.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If

            ' Create save file dialog
            Using saveDialog As New SaveFileDialog()
                saveDialog.Filter = "PDF Files|*.pdf"
                saveDialog.Title = "Save PDF Report"
                saveDialog.FileName = "MembersSabbath_Transactions_Report_" & DateTime.Now.ToString("yyyyMMdd_HHmmss") & ".pdf"

                If saveDialog.ShowDialog() = DialogResult.OK Then
                    Cursor = Cursors.WaitCursor
                    GeneratePDFReport(saveDialog.FileName)
                    Cursor = Cursors.Default

                    MessageBox.Show("PDF report generated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

                    ' Optionally open the PDF
                    If MessageBox.Show("Do you want to open the PDF file?", "Open PDF", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                        Process.Start(saveDialog.FileName)
                    End If
                End If
            End Using

        Catch ex As Exception
            Cursor = Cursors.Default
            MessageBox.Show("Error generating PDF: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub


    Private Sub GeneratePDFReport(ByVal filePath As String)
        ' Create document - PORTRAIT orientation
        Dim document As New iTextSharp.text.Document(iTextSharp.text.PageSize.A4) ' Portrait
        Dim writer As iTextSharp.text.pdf.PdfWriter = iTextSharp.text.pdf.PdfWriter.GetInstance(document, New FileStream(filePath, FileMode.Create))

        document.Open()

        ' Add title
        Dim titleFont = iTextSharp.text.FontFactory.GetFont(iTextSharp.text.FontFactory.HELVETICA_BOLD, 16, iTextSharp.text.BaseColor.BLACK)
        Dim title As New iTextSharp.text.Paragraph("Members TRANSACTIONS REPORT", titleFont)
        title.Alignment = iTextSharp.text.Element.ALIGN_CENTER
        title.SpacingAfter = 10.0F
        document.Add(title)

        ' Add date
        Dim dateFont = iTextSharp.text.FontFactory.GetFont(iTextSharp.text.FontFactory.HELVETICA, 10, iTextSharp.text.BaseColor.BLACK)
        Dim dateText As New iTextSharp.text.Paragraph("Generated on: " & DateTime.Now.ToString("dd/MM/yyyy HH:mm"), dateFont)
        dateText.Alignment = iTextSharp.text.Element.ALIGN_CENTER
        dateText.SpacingAfter = 15.0F
        document.Add(dateText)

        ' Calculate actual column count (excluding CustomerID)
        Dim columnCount As Integer = 0
        For Each column As DataGridViewColumn In ImportsDataGridView.Columns
            If column.Name <> "dgvCustomerID" Then
                columnCount += 1
            End If
        Next

        ' Create table with correct column count
        Dim dataTable As New iTextSharp.text.pdf.PdfPTable(columnCount)
        dataTable.WidthPercentage = 100 ' Full width
        dataTable.SpacingBefore = 10.0F
        dataTable.SpacingAfter = 10.0F

        ' Dynamic column widths based on actual column count
        Dim columnWidths As Single() = CalculateColumnWidths(columnCount)
        dataTable.SetWidths(columnWidths)

        ' Add table headers (excluding CustomerID)
        Dim headerFont = iTextSharp.text.FontFactory.GetFont(iTextSharp.text.FontFactory.HELVETICA_BOLD, 8, iTextSharp.text.BaseColor.WHITE)
        For Each column As DataGridViewColumn In ImportsDataGridView.Columns
            If column.Name <> "dgvCustomerID" Then
                Dim cell As New iTextSharp.text.pdf.PdfPCell(New iTextSharp.text.Phrase(GetColumnHeader(column.HeaderText), headerFont))
                cell.BackgroundColor = New iTextSharp.text.BaseColor(70, 130, 180) ' Steel blue
                cell.HorizontalAlignment = iTextSharp.text.Element.ALIGN_CENTER
                cell.Padding = 3.0F
                dataTable.AddCell(cell)
            End If
        Next

        ' Get sorted data (excluding total row)
        Dim sortedRows As List(Of DataGridViewRow) = GetSortedData()

        ' Add data rows
        Dim dataFont = iTextSharp.text.FontFactory.GetFont(iTextSharp.text.FontFactory.HELVETICA, 7, iTextSharp.text.BaseColor.BLACK)
        Dim totalAmount As Decimal = 0

        For Each row As DataGridViewRow In sortedRows
            If Not row.IsNewRow AndAlso row.Cells("dgvCustomerName").Value.ToString() <> "TOTAL GRAND" Then
                For Each cell As DataGridViewCell In row.Cells
                    If cell.OwningColumn.Name <> "dgvCustomerID" Then
                        Dim cellValue As String = If(cell.Value Is Nothing, "", cell.Value.ToString())

                        ' Format amount column
                        If cell.OwningColumn.Name = "dgvAmount" AndAlso IsNumeric(cellValue) Then
                            cellValue = Convert.ToDecimal(cellValue).ToString("N2")
                            totalAmount += Convert.ToDecimal(cellValue)
                        End If

                        ' Wrap long text for better fit in portrait
                        If cellValue.Length > 30 Then
                            cellValue = cellValue.Substring(0, 27) & "..."
                        End If

                        Dim pdfCell As New iTextSharp.text.pdf.PdfPCell(New iTextSharp.text.Phrase(cellValue, dataFont))
                        pdfCell.Padding = 2.0F

                        ' Alternate row colors for better readability
                        If row.Index Mod 2 = 0 Then
                            pdfCell.BackgroundColor = New iTextSharp.text.BaseColor(240, 240, 240)
                        End If

                        dataTable.AddCell(pdfCell)
                    End If
                Next
            End If
        Next

        ' Add total row
        AddTotalRowToPDF(dataTable, totalAmount, dataFont, columnCount)

        document.Add(dataTable)

        ' Add summary
        AddSummary(document, sortedRows.Count, totalAmount)

        document.Close()
        writer.Close()
    End Sub


    Private Function CalculateColumnWidths(ByVal columnCount As Integer) As Single()
        ' Define widths based on column count and importance
        Select Case columnCount
            Case 7 ' Your expected columns: TelPB, TelERP, CustomerName, Dated, TransNo, Description, Desc, Amount
                Return New Single() {10.0F, 10.0F, 18.0F, 10.0F, 12.0F, 15.0F, 10.0F}
            Case 8 ' If you have 8 columns (including all)
                Return New Single() {9.0F, 9.0F, 16.0F, 9.0F, 11.0F, 13.0F, 13.0F, 10.0F}
            Case 6 ' If you have 6 columns
                Return New Single() {12.0F, 12.0F, 20.0F, 12.0F, 14.0F, 15.0F}
            Case 5 ' If you have 5 columns
                Return New Single() {15.0F, 15.0F, 25.0F, 15.0F, 20.0F}
            Case Else
                ' Equal distribution for unexpected column counts
                Dim equalWidth As Single = 100.0F / columnCount
                Dim widths(columnCount - 1) As Single
                For i As Integer = 0 To columnCount - 1
                    widths(i) = equalWidth
                Next
                Return widths
        End Select
    End Function

    Private Sub AddTotalRowToPDF(ByRef dataTable As iTextSharp.text.pdf.PdfPTable, ByVal totalAmount As Decimal, ByVal dataFont As iTextSharp.text.Font, ByVal columnCount As Integer)
        Dim totalFont = iTextSharp.text.FontFactory.GetFont(iTextSharp.text.FontFactory.HELVETICA_BOLD, 7, iTextSharp.text.BaseColor.BLACK)

        ' Add empty cells for all columns except the last two
        For i As Integer = 0 To columnCount - 3
            Dim emptyCell As New iTextSharp.text.pdf.PdfPCell(New iTextSharp.text.Phrase("", totalFont))
            emptyCell.BackgroundColor = New iTextSharp.text.BaseColor(220, 220, 220)
            emptyCell.Padding = 2.0F
            dataTable.AddCell(emptyCell)
        Next

        ' Add "TOTAL" label
        Dim totalLabelCell As New iTextSharp.text.pdf.PdfPCell(New iTextSharp.text.Phrase("TOTAL GRAND", totalFont))
        totalLabelCell.BackgroundColor = New iTextSharp.text.BaseColor(220, 220, 220)
        totalLabelCell.Padding = 2.0F
        totalLabelCell.HorizontalAlignment = iTextSharp.text.Element.ALIGN_RIGHT
        dataTable.AddCell(totalLabelCell)

        ' Add total amount
        Dim totalAmountCell As New iTextSharp.text.pdf.PdfPCell(New iTextSharp.text.Phrase(totalAmount.ToString("N2"), totalFont))
        totalAmountCell.BackgroundColor = New iTextSharp.text.BaseColor(220, 220, 220)
        totalAmountCell.Padding = 2.0F
        totalAmountCell.HorizontalAlignment = iTextSharp.text.Element.ALIGN_RIGHT
        dataTable.AddCell(totalAmountCell)
    End Sub

    Private Function GetSortedData() As List(Of DataGridViewRow)
        Dim rows As New List(Of DataGridViewRow)()

        ' Collect all rows except new row and total row
        For Each row As DataGridViewRow In ImportsDataGridView.Rows
            If Not row.IsNewRow AndAlso row.Cells("dgvCustomerName").Value IsNot Nothing Then
                Dim customerName As String = row.Cells("dgvCustomerName").Value.ToString()
                If customerName <> "TOTAL GRAND" Then
                    rows.Add(row)
                End If
            End If
        Next

        ' Sort by CustomerName (dgvCustomerName)
        rows.Sort(Function(x, y)
                      Dim xValue As String = If(x.Cells("dgvCustomerName").Value Is Nothing, "", x.Cells("dgvCustomerName").Value.ToString())
                      Dim yValue As String = If(y.Cells("dgvCustomerName").Value Is Nothing, "", y.Cells("dgvCustomerName").Value.ToString())
                      Return String.Compare(xValue, yValue, StringComparison.OrdinalIgnoreCase)
                  End Function)

        Return rows
    End Function

    Private Sub AddTotalRowToPDF(ByRef dataTable As iTextSharp.text.pdf.PdfPTable, ByVal totalAmount As Decimal, ByVal dataFont As iTextSharp.text.Font)
        Dim totalFont = iTextSharp.text.FontFactory.GetFont(iTextSharp.text.FontFactory.HELVETICA_BOLD, 9, iTextSharp.text.BaseColor.BLACK)

        ' Add empty cells for all columns except the last two
        For i As Integer = 0 To dataTable.NumberOfColumns - 3
            Dim emptyCell As New iTextSharp.text.pdf.PdfPCell(New iTextSharp.text.Phrase("", totalFont))
            emptyCell.BackgroundColor = New iTextSharp.text.BaseColor(220, 220, 220)
            emptyCell.Padding = 4.0F
            dataTable.AddCell(emptyCell)
        Next

        ' Add "TOTAL" label
        Dim totalLabelCell As New iTextSharp.text.pdf.PdfPCell(New iTextSharp.text.Phrase("TOTAL GRAND", totalFont))
        totalLabelCell.BackgroundColor = New iTextSharp.text.BaseColor(220, 220, 220)
        totalLabelCell.Padding = 4.0F
        totalLabelCell.HorizontalAlignment = iTextSharp.text.Element.ALIGN_RIGHT
        dataTable.AddCell(totalLabelCell)

        ' Add total amount
        Dim totalAmountCell As New iTextSharp.text.pdf.PdfPCell(New iTextSharp.text.Phrase(totalAmount.ToString("N2"), totalFont))
        totalAmountCell.BackgroundColor = New iTextSharp.text.BaseColor(220, 220, 220)
        totalAmountCell.Padding = 4.0F
        totalAmountCell.HorizontalAlignment = iTextSharp.text.Element.ALIGN_RIGHT
        dataTable.AddCell(totalAmountCell)
    End Sub
    Private Sub AddSummary(ByRef document As iTextSharp.text.Document, ByVal recordCount As Integer, ByVal totalAmount As Decimal)
        Dim summaryFont = iTextSharp.text.FontFactory.GetFont(iTextSharp.text.FontFactory.HELVETICA, 10, iTextSharp.text.BaseColor.BLACK)
        Dim summaryFontBold = iTextSharp.text.FontFactory.GetFont(iTextSharp.text.FontFactory.HELVETICA_BOLD, 10, iTextSharp.text.BaseColor.BLACK)

        document.Add(New iTextSharp.text.Chunk(" ")) ' Add some space

        Dim summaryTable As New iTextSharp.text.pdf.PdfPTable(2)
        summaryTable.WidthPercentage = 50
        summaryTable.HorizontalAlignment = iTextSharp.text.Element.ALIGN_LEFT
        summaryTable.SpacingBefore = 20.0F

        ' Record Count
        summaryTable.AddCell(CreateSummaryCell("Total Records:", summaryFontBold))
        summaryTable.AddCell(CreateSummaryCell(recordCount.ToString(), summaryFont))

        ' Total Amount
        summaryTable.AddCell(CreateSummaryCell("Total Amount:", summaryFontBold))
        summaryTable.AddCell(CreateSummaryCell(totalAmount.ToString("N2"), summaryFont))

        ' Export Date
        summaryTable.AddCell(CreateSummaryCell("Export Date:", summaryFontBold))
        summaryTable.AddCell(CreateSummaryCell(DateTime.Now.ToString("dd/MM/yyyy HH:mm"), summaryFont))

        document.Add(summaryTable)
    End Sub

    Private Function CreateSummaryCell(ByVal text As String, ByVal font As iTextSharp.text.Font) As iTextSharp.text.pdf.PdfPCell
        Dim cell As New iTextSharp.text.pdf.PdfPCell(New iTextSharp.text.Phrase(text, font))
        cell.Border = iTextSharp.text.Rectangle.NO_BORDER
        cell.Padding = 3.0F
        Return cell
    End Function

    Private Function GetColumnHeader(ByVal headerText As String) As String
        ' Convert DataGridView column names to friendly names
        Select Case headerText
            Case "dgvTelPB"
                Return "Phone (PB)"
            Case "dgvTelERP"
                Return "Phone (ERP)"
            Case "dgvCustomerName"
                Return "Customer Name"
            Case "dgvDated"
                Return "Date"
            Case "dgvTransNo"
                Return "Transaction No"
            Case "dgvDescription"
                Return "Description"
            Case "dgvDesc"
                Return "Details"
            Case "dgvAmount"
                Return "Amount"
            Case Else
                Return headerText
        End Select
    End Function

    Private Sub AddSerialNumbersToPDF(ByRef dataTable As iTextSharp.text.pdf.PdfPTable, ByVal sortedRows As List(Of DataGridViewRow), ByVal dataFont As iTextSharp.text.Font)
        Dim serialNumber As Integer = 1

        For Each row As DataGridViewRow In sortedRows
            If Not row.IsNewRow AndAlso row.Cells("dgvCustomerName").Value.ToString() <> "TOTAL GRAND" Then
                ' Add serial number as first column
                Dim serialCell As New iTextSharp.text.pdf.PdfPCell(New iTextSharp.text.Phrase(serialNumber.ToString(), dataFont))
                serialCell.Padding = 4.0F
                If row.Index Mod 2 = 0 Then
                    serialCell.BackgroundColor = New iTextSharp.text.BaseColor(240, 240, 240)
                End If
                dataTable.AddCell(serialCell)

                ' Add the rest of the data (excluding CustomerID)
                For Each cell As DataGridViewCell In row.Cells
                    If cell.OwningColumn.Name <> "dgvCustomerID" Then
                        ' ... rest of cell adding code ...
                    End If
                Next

                serialNumber += 1
            End If
        Next
    End Sub

    Private Sub WorkSheetsComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles WorkSheetsComboBox.SelectedIndexChanged

    End Sub
End Class