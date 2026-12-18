
Imports System.Windows.Forms
Imports System.Data.OleDb

Public Class EmployeeDialog

    Dim docFolder As String = AppPath & "\EmployeeDocs\"
    Dim newFile As String = ""

    Dim FrmShown As Boolean = False

    Private _EmployeeID As Integer
    Private _employeeImage As Byte()
    Private _NoOfDependants As Integer = 0

    Dim NewMyID As Integer
    Dim _desigID As Integer
    Dim Desigcount As Integer
    Dim ValDesigID As Integer

    Dim _titleID As Integer
    Dim Titlecount As Integer
    Dim ValTitleID As Integer

    Dim _deptID As Integer
    Dim Deptcount As Integer
    Dim ValDeptID As Integer

    Dim _branchID As Integer
    Dim Branchcount As Integer
    Dim ValBranchID As Integer

    Dim _paygrdID As Integer
    Dim PayGrdcount As Integer
    Dim ValPayGrdID As Integer

    Dim _empStatusID As Integer
    Dim EmpStatuscount As Integer
    Dim ValEmpStatusID As Integer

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
            Return _EmployeeID
        End Get
        Set(ByVal value As Integer)
            _EmployeeID = value
        End Set
    End Property

    Public Property BranchID() As Integer
        Get
            Return _branchID
        End Get
        Set(ByVal value As Integer)
            _branchID = value
        End Set
    End Property

    Public Property PayGradeID As Integer
        Get
            Return _paygrdID
        End Get
        Set(ByVal value As Integer)
            _paygrdID = value
        End Set
    End Property

    'Public ReadOnly Property EmployeeImage() As Byte()

    '    Get
    '        If Me.EmployeePictureBox.Image Is Nothing Then    ' there is no image to return:
    '            Return Nothing
    '        ElseIf Me._employeeImage IsNot Nothing Then ' there is an image, and we have bytes already:
    '            Return Me._employeeImage
    '        Else ' we have an image, but this is the first call to get underlying bytes:
    '            Dim ms As System.IO.MemoryStream
    '            Dim image As System.Drawing.Image

    '            '
    '            ' for image, we need the raw bytes that make up the image:
    '            '
    '            ms = New System.IO.MemoryStream()
    '            image = Me.EmployeePictureBox.Image
    '            image.Save(ms, image.RawFormat)
    '            Me._employeeImage = ms.GetBuffer()

    '            Return Me._employeeImage
    '        End If
    '    End Get

    'End Property

    Dim _fromAnotherForm As String = ""

    Public Property FromAnotherForm() As String
        Get
            Return _fromAnotherForm
        End Get
        Set(ByVal value As String)
            _fromAnotherForm = value
        End Set
    End Property

#End Region

    Private Sub EmployeeDialog_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
        MainMDI.StatusLabel.ForeColor = Color.Black

    End Sub

    Private Sub EmployeeDialog_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.GotFocus

        'Load Dependants/Spouse
        Try

            Call ResetDependant()
            Call DependantLoad()

        Catch ex As Exception
            MessageBox.Show("Problem loading dependants: " & ex.Message)
        End Try

    End Sub

    Private Sub EmployeeDialog_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown

        If Not CoGenerateNo Then Me.EmpNoTextBox.ReadOnly = False

        If Me.DateEndingCheckBox.Checked = True Then
            Me.DateEndingDateTimePicker.Visible = True
        Else
            Me.DateEndingDateTimePicker.Visible = False
        End If

        FrmShown = True

    End Sub

    Private Sub EmployeeDialog_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.EmployeeTabControl.SelectedTab = Me.DocumentsTab
        Me.EmployeeTabControl.SelectedTab = Me.FamilyTab
        Me.EmployeeTabControl.SelectedTab = Me.PayrollInfoTab
        Me.EmployeeTabControl.SelectedTab = Me.EmployeeDetailTab

        'load the necessary tableadapters
        Me.ProjectTableAdapter.Fill(Me.MyDataSet.Project)
        Me.EmpDependantTableAdapter.Fill(Me.MyDataSet.EmpDependant)
        Me.EmpPensionTableAdapter.Fill(Me.MyDataSet.EmpPension)
        Me.EmpLoanTableAdapter.Fill(Me.MyDataSet.EmpLoan)
        Me.EmpEducInsureTableAdapter.Fill(Me.MyDataSet.EmpEducInsure)
        Me.EmpLifeInsureTableAdapter.Fill(Me.MyDataSet.EmpLifeInsure)
        Me.EmpSACCOTableAdapter.Fill(Me.MyDataSet.EmpSACCO)
        Me.EmpFurnitureTableAdapter.Fill(Me.MyDataSet.EmpFurniture)
        Me.EmpFeesTableAdapter.Fill(Me.MyDataSet.EmpFees)
        Me.EmpCarTableAdapter.Fill(Me.MyDataSet.EmpCar)
        Me.EmpHousingTableAdapter.Fill(Me.MyDataSet.EmpHousing)
        Me.TitleTableAdapter.Fill(Me.MyDataSet.Title)
        Me.DepartmentTableAdapter.Fill(Me.MyDataSet.Department)
        Me.BranchesTableAdapter.Fill(Me.MyDataSet.Branches)
        Me.PayGradesTableAdapter.Fill(Me.MyDataSet.PayGrades)
        Me.DesignationsTableAdapter.Fill(Me.MyDataSet.Designations)
        Me.EmploymentStatusTableAdapter.Fill(Me.MyDataSet.EmploymentStatus)

        If _EmployeeID > 0 Then

            'tableadapter to refill the dialog fields
            Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)

            With EmployeeBindingSource
                .DataSource = MyDataSet
                .DataMember = "Employee"
                .Filter = "EmployeeID = " & _EmployeeID.ToString()
                .ResetBindings(True)
            End With

            If Me.CloneCheckBox.Checked = False Then

                Call EmployeeStatus(_EmployeeID)

                If EmpActiveState = False Then
                    Me.SaveButton.Enabled = False
                Else
                    Me.SaveButton.Enabled = True
                End If

            End If

        Else
            Me.DateOfBirthDateTimePicker.Value = DateAdd(DateInterval.Year, -18, Date.Now())
        End If



        'Load Dependants/Spouse
        Try

            Call ResetDependant()
            Call DependantLoad()



        Catch ex As Exception
            MessageBox.Show("Problem loading dependants: " & ex.Message)
        End Try

        'set SaveButton's 'DialogResult' property to 'OK'; and CancelBtn to 'Cancel'
        SaveButton.DialogResult = Windows.Forms.DialogResult.OK
        CancelBtn.DialogResult = Windows.Forms.DialogResult.Cancel

        Call LoadTitleList()
        Call LoadDepartmentList()
        Call LoadBranchList()
        Call LoadPayGradesList()
        Call LoadDesigList()

        'Call LoadEmpStatusList()

        'Load images and Documents
        Call LoadImage()

    End Sub

#Region "List"

    Private Sub LoadTitleList()


        Dim item As ListItem 'this is a class file
        Titlecount = 0
        Dim myRow As MainDataSet.TitleRow

        Try

            If Me.TitleIDComboBox.Tag Is DBNull.Value Then Me.TitleIDComboBox.Tag = 0
            If Me.TitleIDComboBox.Tag Is Nothing Then Me.TitleIDComboBox.Tag = 0
            _titleID = Me.TitleIDComboBox.Tag

            ' due to foreign key constraints, must first need to clear up related tables
            Me.TitleTableAdapter.Fill(Me.MyDataSet.Title)

            Me.TitleIDComboBox.Items.Clear()
            Me.TitleIDComboBox.BeginUpdate()

            Dim selIndex As Integer = 0

            For Each myRow In Me.MyDataSet.Title

                ' we want to display both the shortname and 
                ' the longname as a single item
                If myRow.Title.Trim.Length > 0 Then

                    ' Add item to combobox
                    item = New ListItem(myRow.Title.Trim, myRow.TitleID)
                    Titlecount += 1

                    If myRow.TitleID = _titleID Then
                        selIndex = Titlecount
                    End If
                    Me.TitleIDComboBox.Items.Add(item)
                End If

            Next

            Me.TitleIDComboBox.Items.Add("   - - -   ")
            Me.TitleIDComboBox.Items.Add("Add Title...")
            Me.TitleIDComboBox.EndUpdate()

            If _titleID > 0 Then
                Me.TitleIDComboBox.SelectedIndex = selIndex - 1
            Else
                Me.TitleIDComboBox.SelectedIndex = 0
                '  Me.TitleIDComboBox.Text = "-Select Title-"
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

    Private Sub LoadDesigList()


        Dim item As ListItem 'this is a class file
        Desigcount = 0
        Dim myRow As MainDataset.DesignationsRow

        Try

            If Me.DesigIDComboBox.Tag Is DBNull.Value Then Me.DesigIDComboBox.Tag = 0
            If Me.DesigIDComboBox.Tag Is Nothing Then Me.DesigIDComboBox.Tag = 0
            _desigID = Me.DesigIDComboBox.Tag

            ' due to foreign key constraints, must first need to clear up related tables
            Me.DesignationsTableAdapter.Fill(Me.MyDataSet.Designations)

            Me.DesigIDComboBox.Items.Clear()
            Me.DesigIDComboBox.BeginUpdate()

            Dim selIndex As Integer = 0

            For Each myRow In Me.MyDataSet.Designations

                ' we want to display both the shortname and 
                ' the longname as a single item
                If myRow.Desig.Trim.Length > 0 Then

                    ' Add item to combobox
                    item = New ListItem(myRow.Desig.Trim, myRow.DesignationID)
                    Desigcount += 1

                    If myRow.DesignationID = _desigID Then
                        selIndex = Desigcount
                    End If
                    Me.DesigIDComboBox.Items.Add(item)
                End If

            Next

            Me.DesigIDComboBox.Items.Add("   - - -   ")
            Me.DesigIDComboBox.Items.Add("Add Designation...")
            Me.DesigIDComboBox.EndUpdate()

            If _desigID > 0 Then
                Me.DesigIDComboBox.SelectedIndex = selIndex - 1
            Else
                Me.DesigIDComboBox.SelectedIndex = 0
                '  Me.DesigIDComboBox.Text = "-Select Designation-"
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load Designation", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End Try

    End Sub

    Private Function GetCurrentDesigID() As Integer
        If Me.DesigIDComboBox.SelectedIndex = -1 Then
            ' no Record exist!
            Return -1
        Else
            Return CType(CType(Me.DesigIDComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function

    Private Sub LoadBranchList()


        Dim item As ListItem 'this is a class file
        Branchcount = 0
        Dim myRow As MainDataset.BranchesRow

        Try

            If Me.BranchIDComboBox.Tag Is DBNull.Value Then Me.BranchIDComboBox.Tag = 0
            If Me.BranchIDComboBox.Tag Is Nothing Then Me.BranchIDComboBox.Tag = 0
            _branchID = Me.BranchIDComboBox.Tag

            ' due to foreign key constraints, must first need to clear up related tables
            Me.BranchesTableAdapter.Fill(Me.MyDataSet.Branches)

            Me.BranchIDComboBox.Items.Clear()
            Me.BranchIDComboBox.BeginUpdate()

            Dim selIndex As Integer = 0

            For Each myRow In Me.MyDataSet.Branches

                ' we want to display both the shortname and 
                ' the longname as a single item
                If myRow.Branch.Trim.Length > 0 Then

                    ' Add item to combobox
                    item = New ListItem(myRow.Branch.Trim, myRow.BranchID)
                    Branchcount += 1

                    If myRow.BranchID = _branchID Then
                        selIndex = Branchcount
                    End If
                    Me.BranchIDComboBox.Items.Add(item)
                End If

            Next

            Me.BranchIDComboBox.Items.Add("   - - -   ")
            Me.BranchIDComboBox.Items.Add("Add Branch...")
            Me.BranchIDComboBox.EndUpdate()

            If _branchID > 0 Then
                Me.BranchIDComboBox.SelectedIndex = selIndex - 1

            Else
                Me.BranchIDComboBox.SelectedIndex = 0
                ' Me.BranchIDComboBox.Text = "-Select Branch-"

            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load Branch", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End Try

    End Sub

    Private Function GetCurrentBranchID() As Integer
        If Me.BranchIDComboBox.SelectedIndex = -1 Then
            ' no Record exist!
            Return -1
        Else
            Return CType(CType(Me.BranchIDComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function

    Private Sub LoadPayGradesList()


        Dim item As ListItem 'this is a class file

        PayGrdcount = 0

        Dim myRow As MainDataset.PayGradesRow

        Try

            If Me.PayGrdIDComboBox.Tag Is DBNull.Value Then Me.PayGrdIDComboBox.Tag = 0
            If Me.PayGrdIDComboBox.Tag Is Nothing Then Me.PayGrdIDComboBox.Tag = 0
            _paygrdID = Me.PayGrdIDComboBox.Tag

            ' due to foreign key constraints, must first need to clear up related tables
            Me.PayGradesTableAdapter.Fill(Me.MyDataSet.PayGrades)

            Me.PayGrdIDComboBox.Items.Clear()
            Me.PayGrdIDComboBox.BeginUpdate()

            Dim selIndex As Integer = 0

            For Each myRow In Me.MyDataSet.PayGrades

                ' we want to display both the shortname and 
                ' the longname as a single item
                If myRow.PayGrd.Trim.Length > 0 Then

                    ' Add item to combobox
                    item = New ListItem(myRow.PayGrd.Trim, myRow.PayGradeID)
                    PayGrdcount += 1

                    If myRow.PayGradeID = _paygrdID Then
                        selIndex = PayGrdcount
                    End If
                    Me.PayGrdIDComboBox.Items.Add(item)
                End If

            Next

            Me.PayGrdIDComboBox.Items.Add("   - - -   ")
            Me.PayGrdIDComboBox.Items.Add("Add PayGrade...")
            Me.PayGrdIDComboBox.EndUpdate()

            If _paygrdID > 0 Then
                Me.PayGrdIDComboBox.SelectedIndex = selIndex - 1

            Else
                Me.PayGrdIDComboBox.SelectedIndex = 0
                '  Me.PayGrdIDComboBox.Text = "-Select PayGrade-"

            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load PayGrade", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End Try

    End Sub

    Private Function GetCurrentPayGradesID() As Integer
        If Me.PayGrdIDComboBox.SelectedIndex = -1 Then
            ' no Record exist!
            Return -1
        Else
            Return CType(CType(Me.PayGrdIDComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function

    Private Sub LoadEmpStatusList()

        Dim item As ListItem 'this is a class file
        EmpStatuscount = 0
        Dim myRow As MainDataset.EmploymentStatusRow

        Try

            If Me.EmpStatusIDComboBox.Tag Is DBNull.Value Then Me.EmpStatusIDComboBox.Tag = 0
            If Me.EmpStatusIDComboBox.Tag Is Nothing Then Me.EmpStatusIDComboBox.Tag = 0
            _empStatusID = Me.EmpStatusIDComboBox.Tag

            ' due to foreign key constraints, must first need to clear up related tables
            Me.EmploymentStatusTableAdapter.Fill(Me.MyDataSet.EmploymentStatus)

            Me.EmpStatusIDComboBox.Items.Clear()
            Me.EmpStatusIDComboBox.BeginUpdate()

            Dim selIndex As Integer = 0

            For Each myRow In Me.MyDataSet.EmploymentStatus

                ' we want to display both the shortname and 
                ' the longname as a single item
                If myRow.EmpStatus.Trim.Length > 0 Then

                    ' Add item to combobox
                    item = New ListItem(myRow.EmpStatus.Trim, myRow.EmpStatusID)
                    EmpStatuscount += 1

                    If myRow.EmpStatusID = _empStatusID Then
                        selIndex = EmpStatuscount
                    End If
                    Me.EmpStatusIDComboBox.Items.Add(item)
                End If

            Next

            Me.EmpStatusIDComboBox.Items.Add("   - - -   ")
            Me.EmpStatusIDComboBox.Items.Add("Add Employment Status...")
            Me.EmpStatusIDComboBox.EndUpdate()

            If _empStatusID > 0 Then
                Me.EmpStatusIDComboBox.SelectedIndex = selIndex - 1

            Else
                Me.EmpStatusIDComboBox.SelectedIndex = 0
                '    Me.EmpStatusIDComboBox.Text = "-Select Employment Status-"

            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load EmpStatus", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End Try

    End Sub

    Private Function GetCurrentEmpStatusID() As Integer

        If Me.EmpStatusIDComboBox.SelectedIndex = -1 Then
            ' no Record exist!
            Return -1
        Else
            Return CType(CType(Me.EmpStatusIDComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function

    Private Sub LoadDepartmentList()

        Dim item As ListItem 'this is a class file
        Deptcount = 0
        Dim myRow As MainDataSet.DepartmentRow

        Try

            If Me.DeptIDComboBox.Tag Is DBNull.Value Then Me.DeptIDComboBox.Tag = 0
            If Me.DeptIDComboBox.Tag Is Nothing Then Me.DeptIDComboBox.Tag = 0
            _deptID = Me.DeptIDComboBox.Tag

            ' due to foreign key constraints, must first need to clear up related tables
            Me.DepartmentTableAdapter.Fill(Me.MyDataSet.Department)

            Me.DeptIDComboBox.Items.Clear()
            Me.DeptIDComboBox.BeginUpdate()

            Dim selIndex As Integer = 0

            For Each myRow In Me.MyDataSet.Department

                ' we want to display both the shortname and 
                ' the longname as a single item
                If myRow.Department.Trim.Length > 0 Then

                    ' Add item to combobox
                    item = New ListItem(myRow.Department.Trim, myRow.DepartID)
                    Deptcount += 1
                    If myRow.DepartID = _deptID Then
                        selIndex = Deptcount
                    End If
                    Me.DeptIDComboBox.Items.Add(item)
                End If

            Next

            Me.DeptIDComboBox.Items.Add("   - - -   ")
            Me.DeptIDComboBox.Items.Add("Add Department...")
            Me.DeptIDComboBox.EndUpdate()

            If _deptID > 0 Then
                Me.DeptIDComboBox.SelectedIndex = selIndex - 1
            Else
                Me.DeptIDComboBox.SelectedIndex = 0
                '  Me.DeptIDComboBox.Text = "-Select Department-"
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load Department", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End Try

    End Sub

    Private Function GetCurrentDepartmentID() As Integer

        If Me.DeptIDComboBox.SelectedIndex = -1 Then
            ' no Record exist!
            Return -1
        Else
            Return CType(CType(Me.DeptIDComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function

#End Region

    Public Sub DependantLoad()

        Me.PictureBox1.Image = Nothing
        'select all the records in the table and 
        Me.EmpDependantTableAdapter.Fill(Me.MyDataSet.EmpDependant)
        Dim myArray As Array = Me.MyDataSet.EmpDependant.Select("EmployeeID = " & Me.EmployeeID.ToString())
        'put them in array or rows
        Dim myRow As MainDataSet.EmpDependantRow
        Dim count As Integer = 0
        Dim MyDepID As Integer = 0
        'loop them in a
        For Each myRow In myArray


            MyDepID = myRow.EmpDependantID
            Me.DependantLoadBindingSource.Filter = ("EmpDependantID = " & MyDepID.ToString())

            If myRow.Spouse = False Then

                count += 1

                If count = 1 Then '1st Dependant

                    Me.Dependant1FirstNameTextBox.Text = myRow.FirstName
                    Me.Dependant1DateTimePicker.Value = myRow.DateOfBirth
                    Me.Dependant1PictureBox.Image = Me.PictureBox1.Image

                ElseIf count = 2 Then '2nd Dependant

                    Me.Dependant2FirstNameTextBox.Text = myRow.FirstName
                    Me.Dependant2DateTimePicker.Value = myRow.DateOfBirth
                    Dependant2PictureBox.Image = Me.PictureBox1.Image

                ElseIf count = 3 Then '3rd Dependant

                    Me.Dependant3FirstNameTextBox.Text = myRow.FirstName
                    Me.Dependant3DateTimePicker.Value = myRow.DateOfBirth
                    Me.Dependant3PictureBox.Image = Me.PictureBox1.Image

                ElseIf count = 4 Then '4th Dependant

                    Me.Dependant4FirstNameTextBox.Text = myRow.FirstName
                    Me.Dependant4DateTimePicker.Value = myRow.DateOfBirth
                    Me.Dependant4PictureBox.Image = Me.PictureBox1.Image

                End If

            Else

                Me.SpouseFirstNameTextBox.Text = myRow.FirstName
                Me.SpouseDateTimePicker.Value = myRow.DateOfBirth
                Me.SpousePictureBox.Image = Me.PictureBox1.Image

            End If

        Next

    End Sub

    Public Sub ResetDependant()

        Me.SpouseFirstNameTextBox.Text = ""
        Me.SpouseDateTimePicker.Value = Date.Now()
        Me.SpousePictureBox.Image = Nothing

        Me.Dependant1FirstNameTextBox.Text = ""
        Me.Dependant1DateTimePicker.Value = Date.Now()
        Me.Dependant1PictureBox.Image = Nothing

        Me.Dependant2FirstNameTextBox.Text = ""
        Me.Dependant2DateTimePicker.Value = Date.Now()
        Me.Dependant2PictureBox.Image = Nothing

        Me.Dependant3FirstNameTextBox.Text = ""
        Me.Dependant3DateTimePicker.Value = Date.Now()
        Me.Dependant3PictureBox.Image = Nothing

        Me.Dependant4FirstNameTextBox.Text = ""
        Me.Dependant4DateTimePicker.Value = Date.Now()
        Me.Dependant4PictureBox.Image = Nothing

    End Sub

    Private Sub CheckTabs()

        Me.EmployeeTabControl.SelectedTab = Me.EmployeeDetailTab
        Me.EmployeeTabControl.SelectedTab = Me.PayrollInfoTab
        Me.EmployeeTabControl.SelectedTab = Me.FamilyTab
        Me.EmployeeTabControl.SelectedTab = Me.DocumentsTab
        Me.EmployeeTabControl.SelectedTab = Me.EmployeeDetailTab

    End Sub


    Private Sub SaveButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveButton.Click

        If appPayroll = False Then
            Dim Result As DialogResult = MessageBox.Show("You need to to buy payroll to access this module!" & vbCrLf & _
                            "Do you want to buy now?", "Mambo Software", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            If Result = Windows.Forms.DialogResult.Yes Then
                Try
                    Process.Start("http://mambosoftware.com/products")
                Catch ex As Exception
                    MsgBox("This Process encountered an Error! " & "(" & ex.Message & ")", MsgBoxStyle.Exclamation, "Error!")
                End Try
            End If
            Exit Sub
        End If

        If _EmployeeID = 0 Or Me.CloneCheckBox.Checked = True Then
            If CheckEmployeeNo() = True Then Exit Sub
        End If

        Dim ReturnID As Integer = 0

        If ValidateEmloyee() = True Then


            Dim age As Integer = DateDiff(DateInterval.Year, Date.Now(), DateOfBirthDateTimePicker.Value)
            Call CheckTabs()

            Dim EmployeeRow As MainDataSet.EmployeeRow
            Dim rowsAffected As Integer = 0

            'check if it is clone
            If Me.CloneCheckBox.Checked = True Then 'this is a clone
                _EmployeeID = 0
            End If

            'check if it is a new record or edit
            If _EmployeeID = 0 Then 'new record
                EmployeeRow = MyDataSet.Employee.NewEmployeeRow()

                With EmployeeRow

                    If Not CoGenerateNo Then .EmpNo = Me.EmpNoTextBox.Text
                    .FirstName = FirstNameTextBox.Text
                    .MiddleName = MiddleNameTextBox.Text
                    .Surname = SurnameTextBox.Text

                    .TitleID = GetCurrentTitleID()
                    .DesigID = GetCurrentDesigID()
                    .DeptID = GetCurrentDepartmentID()
                    .BranchID = GetCurrentBranchID()
                    .PayGrdID = GetCurrentPayGradesID()

                    '.Photo = EmployeeImage
                    .IDNo = IDNoTextBox.Text
                    .Active = True
                    .FullTimeDirector = FullTimeDirectorCheckBox.Checked
                    .OtherDirector = OtherDirectorCheckBox.Checked

                    If age >= 60 Then
                        .Retired = False
                    Else
                        .Retired = False
                    End If

                    .OtherEmployment = OtherEmploymentCheckBox.Checked
                    .EmpNo = EmpNoTextBox.Text
                    .Agricultural = AgriculturalCheckBox.Checked
                    .Email = EmailTextBox.Text
                    .Mobile = MobileTextBox.Text
                    .DateOfBirth = DateOfBirthDateTimePicker.Value
                    .DateEmployed = DateEmployedDateTimePicker.Value
                    .DateEnding = DateEndingDateTimePicker.Value
                    .DateExited = DateEndingDateTimePicker.Value
                    .Tel = TelTextBox.Text
                    .Extension = ExtensionTextBox.Text
                    .PINNo = PINNoTextBox.Text
                    .NSSFNo = NSSFNoTextBox.Text
                    .NHIFNo = NHIFNoTextBox.Text
                    .BankAcNo = BankAcNoTextBox.Text
                    .Bank = BankTextBox.Text
                    .SACCO = SaccoCheckBox.Checked
                    .Loan = LoanCheckBox.Checked
                    .Car = CarCheckBox.Checked
                    .HELBBeneficiary = HELBBeneficiaryCheckBox.Checked
                    '.HospContr = HospContrCheckBox.Checked
                    .ClosedContract = False
                    .LifeInsure = LifeInsureCheckBox.Checked
                    .EducInsure = EducInsureCheckBox.Checked
                    .HomeOwner = HomeOwnerCheckBox.Checked
                    .HOSPlan = HOSPlanCheckBox.Checked
                    .NextofKin = NextofKinTextBox.Text
                    .NextPhone = NextPhoneTextBox.Text
                    .NextEmail = NextEmailTextBox.Text
                    .Residence = ResidenceTextBox.Text
                    .Watchman = WatchmanCheckBox.Checked
                    .Gardener = GardenerCheckBox.Checked
                    .Househelp = HousehelpCheckBox.Checked
                    .Telephone = TelephoneCheckBox.Checked
                    .Housing = HousingCheckBox.Checked
                    .Electricity = ElectricityCheckBox.Checked
                    .Water = WaterCheckBox.Checked
                    .Furniture = FurnitureCheckBox.Checked
                    .SchoolFees = SchoolFeesCheckBox.Checked
                    .Medical = MedicalCheckBox.Checked
                    .Pension = PensionCheckBox.Checked

                    If Me.FileListBox.Tag Is DBNull.Value Then Me.FileListBox.Tag = ""
                    If Me.FileListBox.Tag Is Nothing Then Me.FileListBox.Tag = ""
                    .AttachedDocuments = Me.FileListBox.Tag

                    .EndDateChecked = Me.DateEndingCheckBox.Checked

                    .isEmployee = True
                    .APID = 21
                    .AcPayableID = 21
                    .CompanyName = Me.FirstNameTextBox.Text & " " & Me.SurnameTextBox.Text & " " & Me.MiddleNameTextBox.Text
                    .LastUpdated = Date.Now()

                End With

                MyDataSet.Employee.AddEmployeeRow(EmployeeRow)

                Try
                    rowsAffected = Me.EmployeeTableAdapter.Update(Me.MyDataSet)

                    If rowsAffected > 0 Then
                        ReturnID = GetMyTableNewID("EmployeeID", "Employee")
                        If CoGenerateNo Then Call EmpNoGen(ReturnID)
                        Call AddSuccessMessage()
                        'NewMyID = m_TypedDataSet.GetEmployeeNewID

                    Else
                        Call ProblemMessage()
                    End If
                Catch ex As Exception
                    MessageBox.Show("Problem creating Employee: " & ex.Message)
                End Try

            Else

                EmployeeRow = MyDataSet.Employee.FindByEmployeeID(_EmployeeID)
                ReturnID = _EmployeeID

                With EmployeeRow
                    .BeginEdit()

                    If Not CoGenerateNo Then .EmpNo = Me.EmpNoTextBox.Text

                    .FirstName = FirstNameTextBox.Text
                    .MiddleName = MiddleNameTextBox.Text
                    .Surname = SurnameTextBox.Text

                    .TitleID = GetCurrentTitleID()
                    .DesigID = GetCurrentDesigID()
                    .DeptID = GetCurrentDepartmentID()
                    .BranchID = GetCurrentBranchID()
                    .PayGrdID = GetCurrentPayGradesID()

                    '.Photo = EmployeeImage
                    .IDNo = IDNoTextBox.Text
                    '.Active = ActiveCheckBox.Checked
                    .FullTimeDirector = FullTimeDirectorCheckBox.Checked
                    .OtherDirector = OtherDirectorCheckBox.Checked

                    If age >= 60 Then
                        .Retired = False
                    Else
                        .Retired = False
                    End If

                    .OtherEmployment = OtherEmploymentCheckBox.Checked
                    .EmpNo = EmpNoTextBox.Text
                    .Agricultural = AgriculturalCheckBox.Checked
                    .Email = EmailTextBox.Text
                    .Mobile = MobileTextBox.Text
                    .DateOfBirth = DateOfBirthDateTimePicker.Value
                    .DateEmployed = DateEmployedDateTimePicker.Value
                    .DateEnding = DateEndingDateTimePicker.Value
                    .DateExited = DateEndingDateTimePicker.Value
                    .Tel = TelTextBox.Text
                    .Extension = ExtensionTextBox.Text
                    .PINNo = PINNoTextBox.Text
                    .NSSFNo = NSSFNoTextBox.Text
                    .NHIFNo = NHIFNoTextBox.Text
                    .BankAcNo = BankAcNoTextBox.Text
                    .Bank = BankTextBox.Text
                    .SACCO = SaccoCheckBox.Checked
                    .Loan = LoanCheckBox.Checked
                    .Car = CarCheckBox.Checked
                    .HELBBeneficiary = HELBBeneficiaryCheckBox.Checked
                    '.HospContr = HospContrCheckBox.Checked

                    .LifeInsure = LifeInsureCheckBox.Checked
                    .EducInsure = EducInsureCheckBox.Checked
                    .HomeOwner = HomeOwnerCheckBox.Checked
                    .HOSPlan = HOSPlanCheckBox.Checked
                    .NextofKin = NextofKinTextBox.Text
                    .NextPhone = NextPhoneTextBox.Text
                    .NextEmail = NextEmailTextBox.Text
                    .Residence = ResidenceTextBox.Text
                    .Watchman = WatchmanCheckBox.Checked
                    .Gardener = GardenerCheckBox.Checked
                    .Househelp = HousehelpCheckBox.Checked
                    .Telephone = TelephoneCheckBox.Checked
                    .Housing = HousingCheckBox.Checked
                    .Electricity = ElectricityCheckBox.Checked
                    .Water = WaterCheckBox.Checked
                    .Furniture = FurnitureCheckBox.Checked
                    .SchoolFees = SchoolFeesCheckBox.Checked
                    .Medical = MedicalCheckBox.Checked
                    .Pension = PensionCheckBox.Checked

                    .EndDateChecked = Me.DateEndingCheckBox.Checked

                    .isEmployee = True
                    .APID = 21
                    .AcPayableID = 21

                    If Me.FileListBox.Tag Is DBNull.Value Then Me.FileListBox.Tag = ""
                    If Me.FileListBox.Tag Is Nothing Then Me.FileListBox.Tag = ""
                    .AttachedDocuments = Me.FileListBox.Tag
                    .CompanyName = Me.FirstNameTextBox.Text & " " & Me.SurnameTextBox.Text & " " & Me.MiddleNameTextBox.Text

                    .LastUpdated = Date.Now()

                    .EndEdit()

                End With

                Try
                    rowsAffected = Me.EmployeeTableAdapter.Update(Me.MyDataSet)

                    If rowsAffected > 0 Then
                        Call EditSuccessMessage()
                        'Call EmpNoGen(ReturnID)
                    Else
                        Call ProblemMessage()
                    End If
                Catch ex As Exception
                    MessageBox.Show("Problem Updating Employee: " & ex.Message)
                End Try

            End If


            Select Case _fromAnotherForm

                Case "EmpFurnitureDialog"
                    EmpFurnitureDialog.EmployeeIDComboBox.Tag = ReturnID

            End Select

            EmployeeList.EmployeeTableAdapter.Fill(EmployeeList.MyDataSet.Employee)
            RefreshEmployeeList()
            Me.Close()

            PaySlipItemsList.EmployeeTableAdapter.Fill(PaySlipItemsList.MyDataSet.Employee)

        End If

    End Sub

    Private Sub CancelBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CancelBtn.Click
        Me.Close()
    End Sub

    Private Sub PhotoButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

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
        'Me.EmployeePictureBox.Image = System.Drawing.Image.FromFile(Me.OpenImageFileDialog.FileName)

    End Sub

    Private Sub AgriculturalCheckBox_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AgriculturalCheckBox.CheckedChanged

        'for payroll, agricultural employees can only be full time directors
        If Me.AgriculturalCheckBox.Checked = True Then
            Me.OtherDirectorCheckBox.Checked = False
            Me.OtherDirectorCheckBox.Enabled = False
        Else
            Me.OtherDirectorCheckBox.Enabled = True
        End If

    End Sub
    Private Sub FullTimeDirectorCheckBox_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles FullTimeDirectorCheckBox.CheckedChanged

        If Me.FullTimeDirectorCheckBox.Checked = True Then Me.OtherDirectorCheckBox.Checked = False

    End Sub
    Private Sub OtherDirectorCheckBox_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OtherDirectorCheckBox.CheckedChanged

        If Me.OtherDirectorCheckBox.Checked = True Then Me.FullTimeDirectorCheckBox.Checked = False

    End Sub

#Region "PayrollItemProcedures"

    Private Sub HELBDetails()

        Try

            Dim myID As Integer = 0


            If con.State = ConnectionState.Closed Then
                con.Open() 'Open connection
            End If

            Dim dr As OleDbDataReader

            Dim checkHELB As New OleDbCommand("SELECT EmpHELB.HELBID FROM EmpHELB WHERE EmpHELB.EmployeeID = " & EmployeeID, con)
            dr = checkHELB.ExecuteReader()

            Do While dr.Read()
                myID = dr("HELBID")
            Loop
            dr.Close() 'close the dr
            con.Close() 'Close connection

            'check if gridview has a list for action. if not, report take no action
            If myID = 0 Then
                'there is no HELB record for this employee 
                Call AddEmpHELB()
            Else
                'if a list exists and a row is selected, start editing
                Call EditEmpHELB(myID)
            End If

        Catch ex As Exception
            MsgBox("Error: " & vbCr & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "HELB Error!")
        End Try

    End Sub

    Private Sub HomeOwnerDetails()

        Try

            Dim myID As Integer = 0


            If con.State = ConnectionState.Closed Then
                con.Open() 'Open connection
            End If

            Dim dr As OleDbDataReader

            Dim checkOwnerOccupied As New OleDbCommand("SELECT EmpOwnerOccupied.EmpOwnerOccupiedID FROM EmpOwnerOccupied WHERE EmpOwnerOccupied.EmployeeID = " & EmployeeID, con)
            dr = checkOwnerOccupied.ExecuteReader()

            Do While dr.Read()
                myID = dr("EmpOwnerOccupiedID")
            Loop
            dr.Close() 'close the dr
            con.Close() 'Close connection

            If myID = 0 Then
                'there is no HELB record for this employee 
                Call AddEmpOwnerOccupied()
            Else
                'if a list exists and a row is selected, start editing
                Call EditEmpOwnerOccupied(myID)
            End If

        Catch ex As Exception
            MsgBox("Error: " & vbCr & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Owner Error!")
        End Try

    End Sub

    Private Sub MedicalDetails()

        Try


            Dim myID As Integer = 0


            If con.State = ConnectionState.Closed Then
                con.Open() 'Open connection
            End If

            Dim dr As OleDbDataReader

            Dim checkMedical As New OleDbCommand("SELECT EmpMedical.EmpMedicalID FROM EmpMedical WHERE EmpMedical.EmployeeID = " & EmployeeID, con)
            dr = checkMedical.ExecuteReader()

            Do While dr.Read()
                myID = dr("EmpMedicalID")
            Loop
            dr.Close() 'close the dr
            con.Close() 'Close connection

            'check if gridview has a list for action. if not, report take no action
            If myID = 0 Then
                'there is no HELB record for this employee 
                Call AddEmpMedical()
            Else
                'if a list exists and a row is selected, start editing
                Call EditEmpMedical(myID)
            End If

        Catch ex As Exception
            MsgBox("Error: " & vbCr & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Medical Error!")
        End Try

    End Sub

    Private Sub PensionDetails()

        Try

            Dim myID As Integer = 0


            If con.State = ConnectionState.Closed Then
                con.Open() 'Open connection
            End If

            Dim dr As OleDbDataReader

            Dim checkMyTable As New OleDbCommand("SELECT EmpPension.EmpPensionID FROM EmpPension WHERE EmpPension.EmployeeID = " & EmployeeID, con)
            dr = checkMyTable.ExecuteReader()

            Do While dr.Read()
                myID = dr("EmpPensionID")
            Loop
            dr.Close() 'close the dr
            con.Close() 'Close connection


            If myID = 0 Then
                'there is no HELB record for this employee 
                Call AddEmpPension()
            Else
                'if a list exists and a row is selected, start editing
                Call EditEmpPension(myID)
            End If

        Catch ex As Exception
            MsgBox("Error: " & vbCr & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Pension Error!")
        End Try

    End Sub

    Private Sub HOSPDetails()

        Try

            Dim myID As Integer = 0


            If con.State = ConnectionState.Closed Then
                con.Open() 'Open connection
            End If

            Dim dr As OleDbDataReader

            Dim checkMyTable As New OleDbCommand("SELECT EmpHOSP.EmpHOSPID FROM EmpHOSP WHERE EmpHOSP.EmployeeID = " & EmployeeID, con)
            dr = checkMyTable.ExecuteReader()

            Do While dr.Read()
                myID = dr("EmpHOSPID")
            Loop
            dr.Close() 'close the dr
            con.Close() 'Close connection

            'check if gridview has a list for action. if not, report take no action
            If myID = 0 Then
                'there is no HELB record for this employee 
                Call AddEmpHOSP()
            Else
                'if a list exists and a row is selected, start editing
                Call EditEmpHOSP(myID)
            End If

        Catch ex As Exception
            MsgBox("Error: " & vbCr & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Pension Error!")
        End Try

    End Sub

    Private Sub CarDetails()

        Try
            'select all the records in the table and 
            Me.EmpCarTableAdapter.Fill(Me.MyDataSet.EmpCar)
            Dim myArray As Array = Me.MyDataSet.EmpCar.Select("EmployeeID = " & Me.EmployeeID.ToString())
            'put them in array or rows
            Dim myRow As MainDataSet.EmpCarRow
            Dim count As Integer = 0
            Dim myID As Integer

            'loop them in a
            For Each myRow In myArray
                myID = myRow.EmpCarID
                count += 1
            Next

            'check if gridview has a list for action. if not, report take no action
            If count = 0 Then
                'there is no HELB record for this employee 
                Call AddEmpCar()
            Else
                'if a list exists and a row is selected, start editing
                Call EditEmpCar(myID)
            End If

        Catch ex As Exception
            MsgBox("Error: " & vbCr & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Car Error!")
        End Try

    End Sub

    Private Sub FeesDetails()

        Try
            'select all the records in the table and 
            Me.EmpFeesTableAdapter.Fill(Me.MyDataSet.EmpFees)
            Dim myArray As Array = Me.MyDataSet.EmpFees.Select("EmployeeID = " & Me.EmployeeID.ToString())
            'put them in array or rows
            Dim myRow As MainDataSet.EmpFeesRow
            Dim count As Integer = 0
            Dim myID As Integer

            'loop them in a
            For Each myRow In myArray
                myID = myRow.EmpFeesID
                count += 1
            Next

            'check if gridview has a list for action. if not, report take no action
            If count = 0 Then
                'there is no HELB record for this employee 
                Call AddEmpFees()
            Else
                'if a list exists and a row is selected, start editing
                Call EditEmpFees(myID)
            End If

        Catch ex As Exception
            MsgBox("Error: " & vbCr & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Fees Error!")
        End Try
    End Sub

    Private Sub HousingDetails()

        Try
            'select all the records in the table and 
            Me.EmpHousingTableAdapter.Fill(Me.MyDataSet.EmpHousing)
            Dim myArray As Array = Me.MyDataSet.EmpHousing.Select("EmployeeID = " & Me.EmployeeID.ToString())
            'put them in array or rows
            Dim myRow As MainDataSet.EmpHousingRow
            Dim count As Integer = 0
            Dim myID As Integer

            'loop them in a
            For Each myRow In myArray
                myID = myRow.EmpHouseID
                count += 1
            Next

            'check if gridview has a list for action. if not, report take no action
            If count = 0 Then
                'there is no HELB record for this employee 
                Call AddEmpHousing()
            Else
                'if a list exists and a row is selected, start editing
                Call EditEmpHousing(myID)
            End If

        Catch ex As Exception
            MsgBox("Error: " & vbCr & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Housing Error!")
        End Try

    End Sub

    Private Sub FurnitureDetails()

        Try
            'select all the records in the table and 
            Me.EmpFurnitureTableAdapter.Fill(Me.MyDataSet.EmpFurniture)
            Dim myArray As Array = Me.MyDataSet.EmpFurniture.Select("EmployeeID = " & Me.EmployeeID.ToString())
            'put them in array or rows
            Dim myRow As MainDataSet.EmpFurnitureRow
            Dim count As Integer = 0
            Dim myID As Integer

            'loop them in a
            For Each myRow In myArray
                myID = myRow.EmpFurnitureID
                count += 1
            Next

            'check if gridview has a list for action. if not, report take no action
            If count = 0 Then
                'there is no HELB record for this employee 
                Call AddEmpFurniture()
            Else
                'if a list exists and a row is selected, start editing
                Call EditEmpFurniture(myID)
            End If

        Catch ex As Exception
            MsgBox("Error: " & vbCr & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Furniture Error!")
        End Try
    End Sub

    Private Sub EducInsureDetails()

        Try
            'select all the records in the table and 
            Me.EmpEducInsureTableAdapter.Fill(Me.MyDataSet.EmpEducInsure)
            Dim myArray As Array = Me.MyDataSet.EmpEducInsure.Select("EmployeeID = " & Me.EmployeeID.ToString())
            'put them in array or rows
            Dim myRow As MainDataSet.EmpEducInsureRow
            Dim count As Integer = 0
            Dim myID As Integer

            'loop them in a
            For Each myRow In myArray
                myID = myRow.EmpEducInsureID
                count += 1
            Next

            'check if gridview has a list for action. if not, report take no action
            If count = 0 Then
                'there is no HELB record for this employee 
                Call AddEmpEducInsure()
            Else
                'if a list exists and a row is selected, start editing
                Call EditEmpEducInsure(myID)
            End If

        Catch ex As Exception
            MsgBox("Error: " & vbCr & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Education Insurance Error!")
        End Try
    End Sub

    Private Sub LIfeInsureDetails()

        Try
            'select all the records in the table and 
            Me.EmpLifeInsureTableAdapter.Fill(Me.MyDataSet.EmpLifeInsure)
            Dim myArray As Array = Me.MyDataSet.EmpLifeInsure.Select("EmployeeID = " & Me.EmployeeID.ToString())
            'put them in array or rows
            Dim myRow As MainDataSet.EmpLifeInsureRow
            Dim count As Integer = 0
            Dim myID As Integer

            'loop them in a
            For Each myRow In myArray
                myID = myRow.EmpLifeInsureID
                count += 1
            Next

            'check if gridview has a list for action. if not, report take no action
            If count = 0 Then
                'there is no HELB record for this employee 
                Call AddEmpLifeInsure()
            Else
                'if a list exists and a row is selected, start editing
                Call EditEmpLifeInsure(myID)
            End If

        Catch ex As Exception
            MsgBox("Error: " & vbCr & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Life Insurance Error!")
        End Try
    End Sub

    Private Sub SaccoDetails()

        Try
            'select all the records in the table and 
            Me.EmpSACCOTableAdapter.Fill(Me.MyDataSet.EmpSACCO)
            Dim myArray As Array = Me.MyDataSet.EmpSACCO.Select("EmployeeID = " & Me.EmployeeID.ToString())
            'put them in array or rows
            Dim myRow As MainDataSet.EmpSACCORow
            Dim count As Integer = 0
            Dim myID As Integer

            'loop them in a
            For Each myRow In myArray
                myID = myRow.EmpSACCOID
                count += 1
            Next

            'check if gridview has a list for action. if not, report take no action
            If count = 0 Then
                'there is no HELB record for this employee 
                Call AddEmpSACCO()
            Else
                'if a list exists and a row is selected, start editing
                Call EditEmpSACCO(myID)
            End If

        Catch ex As Exception
            MsgBox("Error: " & vbCr & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Sacco Error!")
        End Try
    End Sub

    Private Sub LoanDetails()

        Try
            'select all the records in the table and 
            Me.EmpLoanTableAdapter.Fill(Me.MyDataSet.EmpLoan)
            Dim myArray As Array = Me.MyDataSet.EmpLoan.Select("EmployeeID = " & Me.EmployeeID.ToString())
            'put them in array or rows
            Dim myRow As MainDataSet.EmpLoanRow
            Dim count As Integer = 0
            Dim myID As Integer

            'loop them in a
            For Each myRow In myArray
                myID = myRow.LoanID
                count += 1
            Next

            'check if gridview has a list for action. if not, report take no action
            If count = 0 Then
                'there is no HELB record for this employee 
                Call AddEmpLoan()
            Else
                'if a list exists and a row is selected, start editing
                Call EditEmpLoan(myID)
            End If

        Catch ex As Exception
            MsgBox("Error: " & vbCr & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "Loan Error!")
        End Try
    End Sub

#End Region

#Region "PayrollItemCallers"

    Private Sub HELBButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles HELBButton.Click

        If Me.HELBBeneficiaryCheckBox.Checked = True Then Call HELBDetails()

    End Sub

    Private Sub OccupierButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OccupierButton.Click

        If Me.HomeOwnerCheckBox.Checked = True Then Call HomeOwnerDetails()

    End Sub

    Private Sub HOSPButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles HOSPButton.Click

        If Me.HOSPlanCheckBox.Checked = True Then Call HOSPDetails()

    End Sub

    Private Sub PensionButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PensionButton.Click

        If Me.PensionCheckBox.Checked = True Then Call PensionDetails()

    End Sub

    Private Sub CarButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CarButton.Click

        If Me.CarCheckBox.Checked = True Then Call CarDetails()

    End Sub

    Private Sub HousingButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles HousingButton.Click

        If Me.HousingCheckBox.Checked = True Then Call HousingDetails()

    End Sub

    Private Sub MedicalButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MedicalButton.Click

        If Me.MedicalCheckBox.Checked = True Then Call MedicalDetails()

    End Sub

    Private Sub FurnitureButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles FurnitureButton.Click

        If Me.FurnitureCheckBox.Checked = True Then Call FurnitureDetails()

    End Sub

    Private Sub FeesButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles FeesButton.Click

        If Me.SchoolFeesCheckBox.Checked = True Then Call FeesDetails()

    End Sub

    Private Sub SaccoButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaccoButton.Click

        If Me.SaccoCheckBox.Checked = True Then Call SaccoDetails()

    End Sub

    Private Sub LifeInsureButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LifeInsureButton.Click

        If Me.LifeInsureCheckBox.Checked = True Then Call LIfeInsureDetails()

    End Sub

    Private Sub EducInsureButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EducInsureButton.Click

        If Me.EducInsureCheckBox.Checked = True Then Call EducInsureDetails()

    End Sub

    Private Sub LoanButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LoanButton.Click

        If Me.LoanCheckBox.Checked = True Then Call LoanDetails()

    End Sub


    Private Sub ActiveCheckBox_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub


    Private Sub HELBBeneficiaryCheckBox_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles HELBBeneficiaryCheckBox.MouseClick

        If Me.HELBBeneficiaryCheckBox.Checked = True Then Call HELBDetails()

    End Sub

    Private Sub HomeOwnerCheckBox_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles HomeOwnerCheckBox.MouseClick

        If Me.HomeOwnerCheckBox.Checked = True Then Call HomeOwnerDetails()

    End Sub

    Private Sub HOSPlanCheckBox_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles HOSPlanCheckBox.MouseClick

        If Me.HOSPlanCheckBox.Checked = True Then Call HOSPDetails()

    End Sub

    Private Sub PensionCheckBox_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles PensionCheckBox.MouseClick

        If Me.PensionCheckBox.Checked = True Then Call PensionDetails()

    End Sub

    Private Sub CarCheckBox_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles CarCheckBox.MouseClick

        If Me.CarCheckBox.Checked = True Then Call CarDetails()

    End Sub

    Private Sub HousingCheckBox_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles HousingCheckBox.MouseClick

        If Me.HousingCheckBox.Checked = True Then Call HousingDetails()

    End Sub

    Private Sub MedicalCheckBox_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles MedicalCheckBox.MouseClick

        If Me.MedicalCheckBox.Checked = True Then Call MedicalDetails()

    End Sub

    Private Sub FurnitureCheckBox_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles FurnitureCheckBox.MouseClick

        If Me.FurnitureCheckBox.Checked = True Then Call FurnitureDetails()

    End Sub

    Private Sub SchoolFeesCheckBox_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles SchoolFeesCheckBox.MouseClick

        If Me.SchoolFeesCheckBox.Checked = True Then Call FeesDetails()

    End Sub

    Private Sub SaccoCheckBox_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles SaccoCheckBox.MouseClick

        If Me.SaccoCheckBox.Checked = True Then Call SaccoDetails()

    End Sub

    Private Sub LifeInsureCheckBox_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles LifeInsureCheckBox.MouseClick

        If Me.LifeInsureCheckBox.Checked = True Then Call LIfeInsureDetails()

    End Sub

    Private Sub EducInsureCheckBox_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles EducInsureCheckBox.MouseClick

        If Me.EducInsureCheckBox.Checked = True Then Call EducInsureDetails()

    End Sub

    Private Sub LoanCheckBox_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles LoanCheckBox.MouseClick

        If Me.LoanCheckBox.Checked = True Then Call LoanDetails()

    End Sub

#End Region

    Private Sub EmployeeTabControl_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles EmployeeTabControl.SelectedIndexChanged

        If FrmShown Then
            If Me.EmployeeTabControl.SelectedTab Is Me.FamilyTab Then

                Call PresaveNewEmployee()

                'Load Dependants/Spouse
                Try

                    Call ResetDependant()
                    Call DependantLoad()

                Catch ex As Exception
                    MessageBox.Show("Problem loading dependants: " & ex.Message)
                End Try

            ElseIf Me.EmployeeTabControl.SelectedTab Is Me.PayrollInfoTab Then
                Call PresaveNewEmployee()
            End If
        End If


    End Sub

    Private Sub PresaveNewEmployee()

        If appPayroll = False Then
            Dim Result As DialogResult = MessageBox.Show("You need to to buy payroll to access this module!" & vbCrLf & _
                             "Do you want to buy now?", "Mambo Software", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            If Result = Windows.Forms.DialogResult.Yes Then
                Try
                    Process.Start("http://mambosoftware.com/products")
                Catch ex As Exception
                    MsgBox("This Process encountered an Error! " & "(" & ex.Message & ")", MsgBoxStyle.Exclamation, "Error!")
                End Try
            End If
            Exit Sub
        End If

        If _EmployeeID = 0 Or Me.CloneCheckBox.Checked = True Then
            If CheckEmployeeNo() = True Then Exit Sub
        End If


        If ValidateEmloyee() = True Then

            Dim age As Integer = DateDiff(DateInterval.Year, Date.Now(), DateOfBirthDateTimePicker.Value)

            Dim EmployeeRow As MainDataSet.EmployeeRow
            Dim rowsAffected As Integer = 0

            'check if it is clone
            If Me.CloneCheckBox.Checked = True Then 'this is a clone
                _EmployeeID = 0
                Me.CloneCheckBox.Checked = False
            End If

            'check if it is a new record or edit
            If _EmployeeID = 0 Then 'new record
                EmployeeRow = MyDataSet.Employee.NewEmployeeRow()

                With EmployeeRow

                    .FirstName = FirstNameTextBox.Text
                    .MiddleName = MiddleNameTextBox.Text
                    .Surname = SurnameTextBox.Text

                    .TitleID = GetCurrentTitleID()
                    .DesigID = GetCurrentDesigID()
                    .DeptID = GetCurrentDepartmentID()
                    .BranchID = GetCurrentBranchID()
                    .PayGrdID = GetCurrentPayGradesID()

                    ' .Photo = EmployeeImage
                    .IDNo = IDNoTextBox.Text
                    .Active = True
                    .FullTimeDirector = FullTimeDirectorCheckBox.Checked
                    .OtherDirector = OtherDirectorCheckBox.Checked

                    If age >= 60 Then
                        .Retired = False
                    Else
                        .Retired = False
                    End If

                    .OtherEmployment = OtherEmploymentCheckBox.Checked
                    .Agricultural = AgriculturalCheckBox.Checked
                    .Email = EmailTextBox.Text
                    .Mobile = MobileTextBox.Text
                    .DateOfBirth = DateOfBirthDateTimePicker.Value
                    .DateEmployed = DateEmployedDateTimePicker.Value
                    .DateEnding = DateEndingDateTimePicker.Value
                    .Tel = TelTextBox.Text
                    .Extension = ExtensionTextBox.Text
                    .PINNo = PINNoTextBox.Text
                    .NSSFNo = NSSFNoTextBox.Text
                    .NHIFNo = NHIFNoTextBox.Text
                    .BankAcNo = BankAcNoTextBox.Text
                    .Bank = BankTextBox.Text
                    .SACCO = SaccoCheckBox.Checked
                    .Loan = LoanCheckBox.Checked
                    .Car = CarCheckBox.Checked
                    .HELBBeneficiary = HELBBeneficiaryCheckBox.Checked
                    '.HospContr = HospContrCheckBox.Checked
                    .ClosedContract = False
                    .LifeInsure = LifeInsureCheckBox.Checked
                    .EducInsure = EducInsureCheckBox.Checked
                    .HomeOwner = HomeOwnerCheckBox.Checked
                    .HOSPlan = HOSPlanCheckBox.Checked
                    .NextofKin = NextofKinTextBox.Text
                    .NextPhone = NextPhoneTextBox.Text
                    .NextEmail = NextEmailTextBox.Text
                    .Residence = ResidenceTextBox.Text
                    .Watchman = WatchmanCheckBox.Checked
                    .Gardener = GardenerCheckBox.Checked
                    .Househelp = HousehelpCheckBox.Checked
                    .Telephone = TelephoneCheckBox.Checked
                    .Housing = HousingCheckBox.Checked
                    .Electricity = ElectricityCheckBox.Checked
                    .Water = WaterCheckBox.Checked
                    .Furniture = FurnitureCheckBox.Checked
                    .SchoolFees = SchoolFeesCheckBox.Checked
                    .Medical = MedicalCheckBox.Checked
                    .Pension = PensionCheckBox.Checked

                    .EndDateChecked = Me.DateEndingCheckBox.Checked

                    If Me.FileListBox.Tag Is DBNull.Value Then Me.FileListBox.Tag = ""
                    If Me.FileListBox.Tag Is Nothing Then Me.FileListBox.Tag = ""
                    .AttachedDocuments = Me.FileListBox.Tag

                    .isEmployee = True
                    .APID = 21
                    .AcPayableID = 21

                    .LastUpdated = Date.Now()

                End With

                MyDataSet.Employee.AddEmployeeRow(EmployeeRow)

                Try
                    rowsAffected = Me.EmployeeTableAdapter.Update(Me.MyDataSet)

                    If rowsAffected > 0 Then
                        NewMyID = GetMyTableNewID("EmployeeID", "Employee")
                        Me.EmployeeID = NewMyID
                        If CoGenerateNo Then Call EmpNoGen(EmployeeID)
                        Call AddSuccessMessage()

                    Else
                        Call ProblemMessage()
                    End If
                Catch ex As Exception
                    MessageBox.Show("Problem creating Employee: " & ex.Message)
                End Try



                'tableadapter to refill the dialog fields
                Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)

                With EmployeeBindingSource
                    .DataSource = MyDataSet
                    .DataMember = "Employee"
                    .Filter = "EmployeeID = " & _EmployeeID.ToString()
                    .ResetBindings(True)
                End With


                Call RefreshEmployeeList()
                Me.CloneCheckBox.Checked = False

            End If

        End If

        EmployeeList.EmployeeTableAdapter.Fill(EmployeeList.MyDataSet.Employee)
        PaySlipItemsList.EmployeeTableAdapter.Fill(PaySlipItemsList.MyDataSet.Employee)

    End Sub

    Private Function ValidateEmloyee() As Boolean

        If Me.SurnameTextBox.Text = "" Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Specify Surname"
            Me.EmployeeTabControl.SelectedTab = Me.EmployeeDetailTab
            Me.SurnameTextBox.Focus()

        ElseIf Me.FirstNameTextBox.Text = "" Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Specify First Name"
            Me.EmployeeTabControl.SelectedTab = Me.EmployeeDetailTab
            Me.FirstNameTextBox.Focus()

        ElseIf Me.TitleIDComboBox.SelectedIndex = -1 Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Select Title"
            Me.EmployeeTabControl.SelectedTab = Me.EmployeeDetailTab
            Me.TitleIDComboBox.Focus()

        ElseIf Me.DeptIDComboBox.SelectedIndex = -1 Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Select Department"
            Me.EmployeeTabControl.SelectedTab = Me.EmployeeDetailTab
            Me.DeptIDComboBox.Focus()

        ElseIf Me.BranchIDComboBox.SelectedIndex = -1 Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Select Branch"
            Me.EmployeeTabControl.SelectedTab = Me.EmployeeDetailTab
            Me.BranchIDComboBox.Focus()

        ElseIf Me.PayGrdIDComboBox.SelectedIndex = -1 Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Select Pay Grade"
            Me.EmployeeTabControl.SelectedTab = Me.EmployeeDetailTab
            Me.PayGrdIDComboBox.Focus()

        ElseIf Me.DesigIDComboBox.SelectedIndex = -1 Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Select Designation"
            Me.EmployeeTabControl.SelectedTab = Me.EmployeeDetailTab
            Me.DesigIDComboBox.Focus()

        ElseIf Me.DateEmployedDateTimePicker.Value.Date() > Date.Today() Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Date Employed should not be in future"
            Me.EmployeeTabControl.SelectedTab = Me.EmployeeDetailTab

        ElseIf Me.DateEndingDateTimePicker.Value.Date() < Me.DateEmployedDateTimePicker.Value.Date() Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Date Ending should not be less than Date Employed"
            Me.EmployeeTabControl.SelectedTab = Me.EmployeeDetailTab

        Else
            ValidateEmloyee = True
        End If

    End Function


    Private Sub DependantButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DependantButton.Click

        OldMyEmpID = _EmployeeID
        EmpDependantList.Close()
        OldMyEmpID = _EmployeeID
        EmpDependantList._employeeID = _EmployeeID
        EmpDependantList.EmpDependantBindingSource.Filter = "EmployeeID = " & _EmployeeID
        Call OpenChildForm(EmpDependantList)
        Me.EmployeeTabControl.SelectedTab = Me.EmployeeDetailTab

    End Sub

    Private Sub DeptIDComboBox_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles DeptIDComboBox.GotFocus

        Dim deptID As Integer = Me.DeptIDComboBox.SelectedValue
        Me.DepartmentTableAdapter.Fill(Me.MyDataSet.Department)
        Me.DeptIDComboBox.SelectedValue = deptID

    End Sub

    Private Sub TitleIDComboBox_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles TitleIDComboBox.GotFocus

        Dim TitleID As Integer = Me.TitleIDComboBox.SelectedValue
        Me.TitleTableAdapter.Fill(Me.MyDataSet.Title)
        Me.TitleIDComboBox.SelectedValue = TitleID

    End Sub
    Private Sub DateOfBirthDateTimePicker_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles DateOfBirthDateTimePicker.Leave

        If Me.DateOfBirthDateTimePicker.Value > DateAdd(DateInterval.Year, -18, Date.Now()) Then
            MessageBox.Show("This Employee is under age! This may be illegal")
            Exit Sub
        End If

    End Sub
    Private Sub DateOfBirthDateTimePicker_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DateOfBirthDateTimePicker.ValueChanged

    End Sub

    Private Sub PayrollInfoTab_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PayrollInfoTab.Click

    End Sub

    Private Sub SurnameTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SurnameTextBox.TextChanged
        MainMDI.StatusLabel.Text = "Ready"
    End Sub
    Private Sub FirstNameTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles FirstNameTextBox.TextChanged
        MainMDI.StatusLabel.Text = "Ready"
    End Sub

    Private Sub DateEmployedDateTimePicker_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DateEmployedDateTimePicker.ValueChanged
        MainMDI.StatusLabel.Text = "Ready"
    End Sub
    Private Sub DateEndingDateTimePicker_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DateEndingDateTimePicker.ValueChanged
        MainMDI.StatusLabel.Text = "Ready"
    End Sub
    Private Sub HELBBeneficiaryCheckBox_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles HELBBeneficiaryCheckBox.CheckedChanged

    End Sub
    Private Sub DateEndingCheckBox_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DateEndingCheckBox.CheckedChanged

        If Me.DateEndingCheckBox.Checked = True Then
            Me.DateEndingDateTimePicker.Visible = True
        Else
            Me.DateEndingDateTimePicker.Visible = False
        End If

    End Sub

    Private Function EmpNoGen(ByVal MyID As Integer) As String

        Dim NewNo As String = ""

        Dim EmpNo As String = ""
        Dim OldEmpNo As String = ""
        Dim EmpCOunt As Integer = 0
        Dim EmpID As Integer = 0
        Dim i As Integer = 0

        'Find if An employee had been entered before
        'Find How many they are
        'Get the last Number assigned
        'Increase it for this id to the next
        Dim count As Integer = 0

        If con.State = ConnectionState.Closed Then con.Open()
        Dim kdr As OleDbDataReader
        Dim rows As New OleDbCommand
        Dim str As String = "SELECT COUNT(*) AS RowCount FROM Employee WHERE isEmployee = True"

        rows.CommandText = str
        rows.Connection = con
        kdr = rows.ExecuteReader()
        Do While kdr.Read()
            count = kdr("RowCount")
            Exit Do
        Loop
        If Not kdr Is Nothing Then If Not kdr.IsClosed Then kdr.Close()
        rows.Dispose()

        Dim Conc As String = ""

        If count > 1 Then 'Employee found so get the last number assigned and increament by 1
            Dim dr As OleDbDataReader
            Dim dRows As New OleDbCommand("SELECT * FROM Employee WHERE isEmployee = True", con)
            dr = dRows.ExecuteReader()

            Do While dr.Read()
                If Not dr("EmpNo") Is DBNull.Value Then EmpNo = dr("EmpNo")
                If Not dr("EmployeeID") Is DBNull.Value Then EmpID = dr("EmployeeID")
            Loop
            EmpCOunt = count

            If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()

        Else 'A new Employee hence give it the '001 Concatinate the CoInitials
            EmpCOunt = 1

        End If

        If con.State = ConnectionState.Closed Then con.Open()
        If count > 9 Then Conc = "0" Else Conc = "00"

        NewNo = CoInitials & "/" & Conc & EmpCOunt


        Try

            MainMDI.EmployeeTableAdapter.Fill(MainMDI.MyDataSet.Employee)
            Dim myRow As MainDataSet.EmployeeRow
            myRow = MainMDI.MyDataSet.Employee.FindByEmployeeID(MyID)

            'Update the Transaction
            If Not myRow Is Nothing Then
                With myRow
                    .BeginEdit()
                    myRow.EmpNo = NewNo
                    .EndEdit()
                End With
                MainMDI.EmployeeTableAdapter.Update(MainMDI.MyDataSet.Employee)
            End If

        Catch ex As Exception
            MsgBox(" Error! " & ex.Message, MsgBoxStyle.Exclamation)
        End Try

        Return NewNo

    End Function


    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        Dim mydays As Integer = 0
        Dim fDayofweek As Long = FirstDayOfWeek.Monday
        Dim Lastday As Date = Date.Now

        mydays = DateDiff(DateInterval.Day, DateEmployedDateTimePicker.Value.Date, Me.DateEndingDateTimePicker.Value.Date)


    End Sub

#Region "FileManagement"

    Private Sub AddFileButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddFileButton.Click

        Call CheckName(False, False) 'not image file, not rename
        mainMDI.StatusStrip.Text = "Ready"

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

        mainMDI.StatusStrip.Text = "File successfully renamed..."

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

                mainMDI.StatusStrip.Text = newFile & " successfully added..."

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

        mainMDI.StatusStrip.Text = file & " successfully deleted"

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

    Private Sub EmployeeDetailTab_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EmployeeDetailTab.Click

    End Sub



    Private Sub DeptIDComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DeptIDComboBox.SelectedIndexChanged

        MainMDI.StatusLabel.Text = "Ready"

        If Me.DeptIDComboBox.SelectedIndex = Deptcount Then
            Me.DeptIDComboBox.SelectedIndex = -1
            Me.DeptIDComboBox.Text = "-Select Department-"

        ElseIf Me.DeptIDComboBox.SelectedIndex = Deptcount + 1 Then

            Call AddMessage()

            Dim frm As New DepartmentDialog

            With frm

                .DataSource = .MyDataset
                .DepartID = 0
                'reset to NOT Clone, in case clone had been run before
                .CloneCheckBox.Checked = False

            End With

            frm.ShowDialog()
            frm = Nothing

            Call LoadDepartmentList()

        End If

    End Sub
    Private Sub DesigIDComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DesigIDComboBox.SelectedIndexChanged

        MainMDI.StatusLabel.Text = "Ready"

        If Me.DesigIDComboBox.SelectedIndex = Desigcount Then
            Me.DesigIDComboBox.SelectedIndex = -1
            Me.DesigIDComboBox.Text = "-Select Designation-"

        ElseIf Me.DesigIDComboBox.SelectedIndex = Desigcount + 1 Then

            Call AddMessage()

            Dim frm As New DesignationsDetail

            With frm

                .DataSource = .MyDataSet
                .DesignationID = 0
                'reset to NOT Clone, in case clone had been run before
                .CloneCheckBox.Checked = False

            End With

            frm.ShowDialog()
            frm = Nothing

            Call LoadDesigList()

        End If

    End Sub
    Private Sub BranchIDComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BranchIDComboBox.SelectedIndexChanged

        MainMDI.StatusLabel.Text = "Ready"

        If Me.BranchIDComboBox.SelectedIndex = Branchcount Then
            Me.BranchIDComboBox.SelectedIndex = -1
            Me.BranchIDComboBox.Text = "-Select Branch-"

        ElseIf Me.BranchIDComboBox.SelectedIndex = Branchcount + 1 Then

            Call AddMessage()

            Dim frm As New BranchesDetail

            With frm

                .DataSource = .MyDataset
                .BranchID = 0
                'reset to NOT Clone, in case clone had been run before
                .CloneCheckBox.Checked = False

            End With

            frm.ShowDialog()
            frm = Nothing

            Call LoadBranchList()

        End If

    End Sub
    Private Sub PayGrdIDComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PayGrdIDComboBox.SelectedIndexChanged

        MainMDI.StatusLabel.Text = "Ready"

        If Me.PayGrdIDComboBox.SelectedIndex = PayGrdcount Then
            Me.PayGrdIDComboBox.SelectedIndex = -1
            Me.PayGrdIDComboBox.Text = "-Select Pay Grade-"

        ElseIf Me.PayGrdIDComboBox.SelectedIndex = PayGrdcount + 1 Then

            Call AddMessage()

            Dim frm As New PayGradesDetail

            With frm

                .DataSource = .MyDataset
                .PayGradeID = 0
                'reset to NOT Clone, in case clone had been run before
                .CloneCheckBox.Checked = False

            End With

            frm.ShowDialog()
            frm = Nothing

            Call LoadPayGradesList()

        End If

    End Sub
    Private Sub EmpStatusIDComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EmpStatusIDComboBox.SelectedIndexChanged

        'MainMDI.MainStatusLabel.Text = "Ready"

        'If Me.EmpStatusIDComboBox.SelectedIndex = PayGrdcount Then
        '    Me.EmpStatusIDComboBox.SelectedIndex = -1
        '    Me.EmpStatusIDComboBox.Text = "-Select Employee Status-"

        'ElseIf Me.EmpStatusIDComboBox.SelectedIndex = PayGrdcount + 1 Then

        '    Call AddMessage()

        '    Dim frm As New

        '    With frm

        '        .DataSource = .MyDataset
        '        .PayGradeID = 0
        '        'reset to NOT Clone, in case clone had been run before
        '        .CloneCheckBox.Checked = False

        '    End With

        '    frm.ShowDialog()
        '    frm = Nothing

        '    Call LoadPayGradesList()

        'End If

    End Sub
    Private Sub TitleIDComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TitleIDComboBox.SelectedIndexChanged

        MainMDI.StatusLabel.Text = "Ready"

        If Me.TitleIDComboBox.SelectedIndex = Titlecount Then
            Me.TitleIDComboBox.SelectedIndex = -1
            Me.TitleIDComboBox.Text = "-Select Title-"

        ElseIf Me.TitleIDComboBox.SelectedIndex = Titlecount + 1 Then

            Call AddMessage()

            Dim frm As New TitleDialog

            With frm

                .DataSource = .MyDataset
                .TitleID = 0
                'reset to NOT Clone, in case clone had been run before
                .CloneCheckBox.Checked = False

            End With

            frm.ShowDialog()
            frm = Nothing

            Call LoadTitleList()

        End If

    End Sub


    Private Sub TitleIDButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TitleIDButton.Click

        If Me.TitleIDComboBox.SelectedIndex > -1 Then

            Dim MyID As Integer = GetCurrentTitleID()

            Call EditRecordMessage()

            Dim frm As New TitleDialog

            With frm

                .DataSource = .MyDataSet
                .TitleID = MyID
                'reset to NOT Clone, in case clone had been run before
                .CloneCheckBox.Checked = False

            End With

            frm.ShowDialog()
            frm = Nothing

            Call LoadTitleList()

        End If

    End Sub

    Private Sub DeptButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DeptButton.Click

        If Me.DeptIDComboBox.SelectedIndex > -1 Then

            Dim MyID As Integer = GetCurrentDepartmentID()

            Call EditRecordMessage()

            Dim frm As New DepartmentDialog

            With frm

                .DataSource = .MyDataSet
                .DepartID = MyID
                'reset to NOT Clone, in case clone had been run before
                .CloneCheckBox.Checked = False

            End With

            frm.ShowDialog()
            frm = Nothing

            Call LoadDepartmentList()

        End If

    End Sub

    Private Sub BranchEditBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BranchEditBtn.Click

        If Me.BranchIDComboBox.SelectedIndex > -1 Then

            Dim MyID As Integer = GetCurrentBranchID()

            Call EditRecordMessage()

            Dim frm As New BranchesDetail

            With frm

                .DataSource = .MyDataSet
                .BranchID = MyID
                'reset to NOT Clone, in case clone had been run before
                .CloneCheckBox.Checked = False

            End With

            frm.ShowDialog()
            frm = Nothing

            Call LoadBranchList()

        End If

    End Sub

    Private Sub PayGrdEditBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PayGrdEditBtn.Click

        If Me.PayGrdIDComboBox.SelectedIndex > -1 Then

            Dim MyID As Integer = GetCurrentPayGradesID()

            Call EditRecordMessage()

            Dim frm As New PayGradesDetail

            With frm

                .DataSource = .MyDataset
                .PayGradeID = MyID
                'reset to NOT Clone, in case clone had been run before
                .CloneCheckBox.Checked = False

            End With

            frm.ShowDialog()
            frm = Nothing

            Call LoadPayGradesList()

        End If

    End Sub

    Private Sub DesigEditBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DesigEditBtn.Click

        If Me.DesigIDComboBox.SelectedIndex > -1 Then

            Dim MyID As Integer = GetCurrentDesigID()

            Call EditRecordMessage()

            Dim frm As New DesignationsDetail

            With frm

                .DataSource = .MyDataset
                .DesignationID = MyID
                'reset to NOT Clone, in case clone had been run before
                .CloneCheckBox.Checked = False

            End With

            frm.ShowDialog()
            frm = Nothing

            Call LoadDesigList()

        End If

    End Sub

End Class
