
Imports System.Windows.Forms
Imports System.Data.OleDb

Public Class VacancyAppDetail

    Private _employeeID As Integer
    Private _vacancyID As Integer
    Private _employeeImage As Byte()
    Private _NoOfDependants As Integer = 0

#Region "PropertySettings"

    Public Property DataSource() As MainDataset
        Get
            Return MyDataset
        End Get
        Set(ByVal value As MainDataset)
            MyDataset = value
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

    Public Property VacancyID() As Integer
        Get
            Return _vacancyID
        End Get

        Set(ByVal value As Integer)
            _vacancyID = value
        End Set

    End Property

    Public ReadOnly Property EmployeeImage() As Byte()

        Get
            If Me.EmployeePictureBox.Image Is Nothing Then    ' there is no image to return:
                Return Nothing
            ElseIf Me._employeeImage IsNot Nothing Then ' there is an image, and we have bytes already:
                Return Me._employeeImage
            Else ' we have an image, but this is the first call to get underlying bytes:
                Dim ms As System.IO.MemoryStream
                Dim image As System.Drawing.Image

                '
                ' for image, we need the raw bytes that make up the image:
                '
                ms = New System.IO.MemoryStream()
                image = Me.EmployeePictureBox.Image
                image.Save(ms, image.RawFormat)
                Me._employeeImage = ms.GetBuffer()

                Return Me._employeeImage
            End If
        End Get

    End Property

#End Region

    Private Sub EmployeeDialog_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()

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

    Private Sub EmployeeDialog_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        'Hide the Payroll & Family Info Tab
        Me.EmployeeTabControl.TabPages.Remove(Me.PayrollInfoTab)
        Me.EmployeeTabControl.TabPages.Remove(Me.FamilyTab)

        'load the necessary tableadapters
        Me.ProjectTableAdapter.Fill(Me.MyDataset.Project)
        Me.EmpDependantTableAdapter.Fill(Me.MyDataset.EmpDependant)
        Me.EmpPensionTableAdapter.Fill(Me.MyDataset.EmpPension)
        Me.EmpLoanTableAdapter.Fill(Me.MyDataset.EmpLoan)
        Me.EmpEducInsureTableAdapter.Fill(Me.MyDataset.EmpEducInsure)
        Me.EmpLifeInsureTableAdapter.Fill(Me.MyDataset.EmpLifeInsure)
        Me.EmpSACCOTableAdapter.Fill(Me.MyDataset.EmpSACCO)
        Me.EmpFurnitureTableAdapter.Fill(Me.MyDataset.EmpFurniture)
        Me.EmpFeesTableAdapter.Fill(Me.MyDataset.EmpFees)
        Me.EmpCarTableAdapter.Fill(Me.MyDataset.EmpCar)
        Me.EmpHousingTableAdapter.Fill(Me.MyDataset.EmpHousing)
        Me.TitleTableAdapter.Fill(Me.MyDataset.Title)
        Me.DepartmentsTableAdapter.Fill(Me.MyDataset.Department)
        Me.DesignationsTableAdapter.Fill(Me.MyDataset.Designations)
        Me.PayGradesTableAdapter.Fill(Me.MyDataset.PayGrades)
        Me.BranchesTableAdapter.Fill(Me.MyDataset.Branches)
        Me.VacancyTableAdapter.Fill(Me.MyDataset.Vacancy)

        If _employeeID > 0 Then

            'tableadapter to refill the dialog fields
            Me.EmployeeTableAdapter.Fill(Me.MyDataset.Employee)

            With EmployeeBindingSource
                .DataSource = MyDataset
                .DataMember = "Employee"
                .Filter = "EmployeeID = " & _employeeID.ToString()
                .ResetBindings(True)
            End With

            If Me.CloneCheckBox.Checked = False Then

                Call EmployeeStatus(_employeeID)

                If EmpActiveState = False Then
                    Me.SaveButton.Enabled = False
                Else
                    Me.SaveButton.Enabled = True
                End If

            End If

        Else
            Me.DateOfBirthDateTimePicker.Value = DateAdd(DateInterval.Year, -18, Date.Now())
        End If

        ' Load(Dependants / Spouse)
        Try

            Call ResetDependant()
            Call DependantLoad()

        Catch ex As Exception
            MessageBox.Show("Problem loading dependants: " & ex.Message)
        End Try

        'set SaveButton's 'DialogResult' property to 'OK'; and CancelBtn to 'Cancel'
        SaveButton.DialogResult = Windows.Forms.DialogResult.OK
        CancelBtn.DialogResult = Windows.Forms.DialogResult.Cancel

    End Sub

    Public Sub DependantLoad()

        'select all the records in the table and 
        Me.EmpDependantTableAdapter.Fill(Me.MyDataset.EmpDependant)
        Dim myArray As Array = Me.MyDataset.EmpDependant.Select("EmployeeID = " & Me.EmployeeID.ToString())
        'put them in array or rows
        Dim myRow As MainDataset.EmpDependantRow
        Dim count As Integer = 0
        Dim MyDepID As Integer = 0
        'loop them in a
        For Each myRow In myArray

            Me.PictureBox1.Image = Nothing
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

    End Sub

    Private Sub SaveButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveButton.Click

        If ValidateEmloyee() = True Then


            Dim age As Integer = DateDiff(DateInterval.Year, Date.Now(), DateOfBirthDateTimePicker.Value)
            Call CheckTabs()

            Dim EmployeeRow As MainDataset.EmployeeRow
            Dim rowsAffected As Integer = 0

            'check if it is clone
            If Me.CloneCheckBox.Checked = True Then 'this is a clone
                _EmployeeID = 0
            End If

            'check if it is a new record or edit
            If _EmployeeID = 0 Then 'new record
                EmployeeRow = MyDataset.Employee.NewEmployeeRow()

                With EmployeeRow

                    .VacancyID = Me.VacancyIDComboBox.SelectedValue
                    .FirstName = Me.FirstNameTextBox.Text
                    .MiddleName = Me.MiddleNameTextBox.Text
                    .Surname = Me.SurnameTextBox.Text
                    .TitleID = Me.TitleIDComboBox.SelectedValue
                    .Photo = Me.EmployeeImage
                    .IDNo = Me.IDNoTextBox.Text
                    .BranchID = Me.BranchIDComboBox.SelectedValue
                    .DesigID = Me.DesigIDComboBox.SelectedValue
                    .PayGrdID = Me.PayGrdIDComboBox.SelectedValue
                    .DeptID = Me.DeptIDComboBox.SelectedValue
                    .Active = True
                    .FullTimeDirector = Me.FullTimeDirectorCheckBox.Checked
                    .OtherDirector = Me.OtherDirectorCheckBox.Checked

                    If age >= 60 Then
                        .Retired = True
                    Else
                        .Retired = False
                    End If

                    .OtherEmployment = OtherEmploymentCheckBox.Checked
                    .EmpNo = EmpNoTextBox.Text
                    .DeptID = DeptIDComboBox.SelectedValue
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
                    .VacancyAppStatusID = 2 'Pending
                    .LastUpdated = Date.Now()

                End With

                MyDataset.Employee.AddEmployeeRow(EmployeeRow)

                Try
                    rowsAffected = Me.EmployeeTableAdapter.Update(Me.MyDataset)

                    If rowsAffected > 0 Then
                        Call AddSuccessMessage()
                    Else
                        Call ProblemMessage()
                    End If
                Catch ex As Exception
                    MessageBox.Show("Problem creating Employee: " & ex.Message)
                End Try

            Else

                EmployeeRow = MyDataset.Employee.FindByEmployeeID(_EmployeeID)

                With EmployeeRow

                    .BeginEdit()

                    .VacancyID = Me.VacancyIDComboBox.SelectedValue
                    .FirstName = Me.FirstNameTextBox.Text
                    .MiddleName = Me.MiddleNameTextBox.Text
                    .Surname = Me.SurnameTextBox.Text
                    .TitleID = Me.TitleIDComboBox.SelectedValue
                    .Photo = Me.EmployeeImage
                    .IDNo = Me.IDNoTextBox.Text
                    .BranchID = Me.BranchIDComboBox.SelectedValue
                    .DesigID = Me.DesigIDComboBox.SelectedValue
                    .PayGrdID = Me.PayGrdIDComboBox.SelectedValue
                    .DeptID = Me.DeptIDComboBox.SelectedValue
                    .Active = True
                    .FullTimeDirector = Me.FullTimeDirectorCheckBox.Checked
                    .OtherDirector = Me.OtherDirectorCheckBox.Checked

                    If age >= 60 Then
                        .Retired = False
                    Else
                        .Retired = False
                    End If

                    .OtherEmployment = OtherEmploymentCheckBox.Checked
                    .EmpNo = EmpNoTextBox.Text
                    .DeptID = DeptIDComboBox.SelectedValue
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
                    .LastUpdated = Date.Now()

                    .EndEdit()

                End With

                Try
                    rowsAffected = Me.EmployeeTableAdapter.Update(Me.MyDataset)

                    If rowsAffected > 0 Then
                        Call EditSuccessMessage()
                    Else
                        Call ProblemMessage()
                    End If
                Catch ex As Exception
                    MessageBox.Show("Problem Updating Employee: " & ex.Message)
                End Try

            End If

            EmployeeList.EmployeeTableAdapter.Fill(EmployeeList.MyDataset.Employee)
            Call RefreshVacancyAppList()
            Call RefreshEmployeeList()
            Me.Close()

        End If

    End Sub

    Private Sub CancelBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CancelBtn.Click
        Me.Close()
    End Sub

    Private Sub DeptButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DeptButton.Click

        Call AddDepartment()
        Me.DepartmentsTableAdapter.Fill(Me.MyDataset.Department)

    End Sub

    Private Sub PhotoButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PhotoButton.Click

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
        Me.EmployeePictureBox.Image = System.Drawing.Image.FromFile(Me.OpenImageFileDialog.FileName)

    End Sub

    Private Sub AgriculturalCheckBox_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AgriculturalCheckBox.CheckedChanged

        'for HRM, agricultural employees can only be full time directors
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

#Region "HRMItemProcedures"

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
            Me.EmpCarTableAdapter.Fill(Me.MyDataset.EmpCar)
            Dim myArray As Array = Me.MyDataset.EmpCar.Select("EmployeeID = " & Me.EmployeeID.ToString())
            'put them in array or rows
            Dim myRow As MainDataset.EmpCarRow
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
            Me.EmpFeesTableAdapter.Fill(Me.MyDataset.EmpFees)
            Dim myArray As Array = Me.MyDataset.EmpFees.Select("EmployeeID = " & Me.EmployeeID.ToString())
            'put them in array or rows
            Dim myRow As MainDataset.EmpFeesRow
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
            Me.EmpHousingTableAdapter.Fill(Me.MyDataset.EmpHousing)
            Dim myArray As Array = Me.MyDataset.EmpHousing.Select("EmployeeID = " & Me.EmployeeID.ToString())
            'put them in array or rows
            Dim myRow As MainDataset.EmpHousingRow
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
            Me.EmpFurnitureTableAdapter.Fill(Me.MyDataset.EmpFurniture)
            Dim myArray As Array = Me.MyDataset.EmpFurniture.Select("EmployeeID = " & Me.EmployeeID.ToString())
            'put them in array or rows
            Dim myRow As MainDataset.EmpFurnitureRow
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
            Me.EmpEducInsureTableAdapter.Fill(Me.MyDataset.EmpEducInsure)
            Dim myArray As Array = Me.MyDataset.EmpEducInsure.Select("EmployeeID = " & Me.EmployeeID.ToString())
            'put them in array or rows
            Dim myRow As MainDataset.EmpEducInsureRow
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
            Me.EmpLifeInsureTableAdapter.Fill(Me.MyDataset.EmpLifeInsure)
            Dim myArray As Array = Me.MyDataset.EmpLifeInsure.Select("EmployeeID = " & Me.EmployeeID.ToString())
            'put them in array or rows
            Dim myRow As MainDataset.EmpLifeInsureRow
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
            Me.EmpSACCOTableAdapter.Fill(Me.MyDataset.EmpSACCO)
            Dim myArray As Array = Me.MyDataset.EmpSACCO.Select("EmployeeID = " & Me.EmployeeID.ToString())
            'put them in array or rows
            Dim myRow As MainDataset.EmpSACCORow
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
            MsgBox("Error: " & vbCr & ex.Source & ": " & ex.Message, MsgBoxStyle.OkOnly, "HRM Error!")
        End Try
    End Sub

    Private Sub LoanDetails()

        Try
            'select all the records in the table and 
            Me.EmpLoanTableAdapter.Fill(Me.MyDataset.EmpLoan)
            Dim myArray As Array = Me.MyDataset.EmpLoan.Select("EmployeeID = " & Me.EmployeeID.ToString())
            'put them in array or rows
            Dim myRow As MainDataset.EmpLoanRow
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

#Region "HRMItemCallers"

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

    Private Sub TitleIDButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TitleIDButton.Click

        Call AddTitle()

        Me.TitleTableAdapter.Fill(Me.MyDataset.Title)

    End Sub

    Private Sub EmployeeTabControl_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles EmployeeTabControl.SelectedIndexChanged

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

    End Sub

    Private Sub PresaveNewEmployee()

        If ValidateEmloyee() = True Then

            Dim age As Integer = DateDiff(DateInterval.Year, Date.Now(), DateOfBirthDateTimePicker.Value)

            Dim EmployeeRow As MainDataset.EmployeeRow
            Dim rowsAffected As Integer = 0

            'check if it is clone
            If Me.CloneCheckBox.Checked = True Then 'this is a clone
                _EmployeeID = 0
            End If

            'check if it is a new record or edit
            If _EmployeeID = 0 Then 'new record
                EmployeeRow = MyDataset.Employee.NewEmployeeRow()

                With EmployeeRow

                    .FirstName = FirstNameTextBox.Text
                    .MiddleName = MiddleNameTextBox.Text
                    .Surname = SurnameTextBox.Text
                    .TitleID = TitleIDComboBox.SelectedValue
                    .Photo = EmployeeImage
                    .IDNo = IDNoTextBox.Text
                    .DesigID = DesignationsTextBox.Text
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
                    .DeptID = DeptIDComboBox.SelectedValue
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
                    .LastUpdated = Date.Now()

                End With

                MyDataset.Employee.AddEmployeeRow(EmployeeRow)

                Try
                    rowsAffected = Me.EmployeeTableAdapter.Update(Me.MyDataset)

                    If rowsAffected > 0 Then
                        Call AddSuccessMessage()
                    Else
                        Call ProblemMessage()
                    End If
                Catch ex As Exception
                    MessageBox.Show("Problem creating Employee: " & ex.Message)
                End Try

                Me.EmployeeID = EmployeeRow.EmployeeID
                Call RefreshEmployeeList()
                Me.CloneCheckBox.Checked = False

            End If

        End If

    End Sub

    ''' <summary>
    ''' Employee Data Entry Validation Method
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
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

        ElseIf Me.TitleIDComboBox.SelectedValue = Nothing Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Select Title"
            Me.EmployeeTabControl.SelectedTab = Me.EmployeeDetailTab

        ElseIf Me.DeptIDComboBox.SelectedValue = Nothing Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Select Departments"
            Me.EmployeeTabControl.SelectedTab = Me.EmployeeDetailTab

        ElseIf Me.DateEmployedDateTimePicker.Value > Date.Now() Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Date Employed should not be in future"
            Me.EmployeeTabControl.SelectedTab = Me.EmployeeDetailTab

        ElseIf Me.DateEndingDateTimePicker.Value < Me.DateEmployedDateTimePicker.Value Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Date Ending should not be less than Date Employed"
            Me.EmployeeTabControl.SelectedTab = Me.EmployeeDetailTab

        Else
            ValidateEmloyee = True
        End If

    End Function

    Private Sub DependantButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DependantButton.Click

        OldMyEmpID = _EmployeeID
        Call OpenChildForm(EmpDependantList)
        Me.EmployeeTabControl.SelectedTab = Me.EmployeeDetailTab

    End Sub

    Private Sub DeptIDComboBox_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles DeptIDComboBox.GotFocus

        Dim deptID As Integer = Me.DeptIDComboBox.SelectedValue
        Me.DepartmentsTableAdapter.Fill(Me.MyDataset.Department)
        Me.DeptIDComboBox.SelectedValue = deptID

    End Sub

    Private Sub TitleIDComboBox_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles TitleIDComboBox.GotFocus

        Dim TitleID As Integer = Me.TitleIDComboBox.SelectedValue
        Me.TitleTableAdapter.Fill(Me.MyDataset.Title)
        Me.TitleIDComboBox.SelectedValue = TitleID

    End Sub

    Private Sub DeptIDComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DeptIDComboBox.SelectedIndexChanged
        MainMDI.StatusLabel.Text = "Ready"
    End Sub

    Private Sub DateOfBirthDateTimePicker_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles DateOfBirthDateTimePicker.Leave

        If Me.DateOfBirthDateTimePicker.Value > DateAdd(DateInterval.Year, -18, Date.Now()) Then
            MessageBox.Show("This Employee is under age! This may be illegal")
            Exit Sub
        End If

    End Sub

    Private Sub DateOfBirthDateTimePicker_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DateOfBirthDateTimePicker.ValueChanged

    End Sub

    Private Sub HRMInfoTab_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PayrollInfoTab.Click

    End Sub

    Private Sub SurnameTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SurnameTextBox.TextChanged
        MainMDI.StatusLabel.Text = "Ready"
    End Sub

    Private Sub FirstNameTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles FirstNameTextBox.TextChanged
        MainMDI.StatusLabel.Text = "Ready"
    End Sub

    Private Sub TitleIDComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TitleIDComboBox.SelectedIndexChanged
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

    Private Sub GroupBox2_Enter(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GroupBox2.Enter

    End Sub

End Class