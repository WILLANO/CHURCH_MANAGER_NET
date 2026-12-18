Imports System.Windows.Forms
Imports System.Data.OleDb
Imports System.Text.RegularExpressions
Imports System.Windows.Forms.TextBox
Imports System.Windows.Forms.ComboBox
Imports System.Data

Public Class OtherDialog

    Private _otherImage As Byte()
    Private _otherID As Integer
    Private _titleID As Integer

    Dim Titlecount As Integer = 0

#Region "Property Settings"

    Public Property DataSource() As MainDataSet
        Get
            Return MyDataSet
        End Get
        Set(ByVal value As MainDataSet)
            MyDataSet = value
        End Set
    End Property

    Public Property OtherID() As Integer
        Get
            Return _otherID
        End Get
        Set(ByVal value As Integer)
            _otherID = value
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

    Public ReadOnly Property OtherImage() As Byte()

        Get
            If Me.FacePhotoPictureBox.Image Is Nothing Then    ' there is no image to return:
                Return Nothing
            ElseIf Me._otherImage IsNot Nothing Then ' there is an image, and we have bytes already:
                Return Me._otherImage
            Else ' we have an image, but this is the first call to get underlying bytes:
                Dim ms As System.IO.MemoryStream
                Dim image As System.Drawing.Image

                '
                ' for image, we need the raw bytes that make up the image:
                '
                ms = New System.IO.MemoryStream()
                image = Me.FacePhotoPictureBox.Image
                image.Save(ms, image.RawFormat)
                Me._otherImage = ms.GetBuffer()

                Return Me._otherImage
            End If
        End Get

    End Property

#End Region

    Private Sub OtherDialog_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
        MainMDI.StatusLabel.ForeColor = Color.Black

    End Sub

    Private Sub OtherDialog_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)
        Me.ProviderTableAdapter.Fill(Me.MyDataSet.Provider)
        Me.CustomerTableAdapter.Fill(Me.MyDataSet.Customer)
        Me.TitleTableAdapter.Fill(Me.MyDataSet.Title)

        If _otherID > 0 Then

            'fill tableadapter 
            Me.OtherTableAdapter.Fill(Me.MyDataSet.Other)

            With Me.OtherBindingSource
                .DataSource = MyDataSet
                .DataMember = "Other"
                .Filter = "OtherID = " & _otherID.ToString()
                .ResetBindings(True)
            End With

            Me.TitleIDComboBox.Visible = True

        Else

            Me.TitleIDComboBox.Visible = True

        End If


    End Sub

#Region "Buttons code"

    Private Sub SaveButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveButton.Click

        Dim Title As String = Me.TitleIDComboBox.Text
        Dim Sname As String = Me.SurnameTextBox.Text
        Dim Fname As String = Me.FirstNameTextBox.Text

        If DataValidate() = True Then

            Dim MyRow As MainDataSet.OtherRow

            'check if it is clone
            If Me.CloneCheckBox.Checked = True Then 'this is a clone
                _otherID = 0
            End If

            'check if it is a new record or edit
            If _otherID = 0 Then 'new record

                MyRow = MyDataSet.Other.NewOtherRow()

                With MyRow

                    .TitleID = Me.TitleIDComboBox.SelectedValue
                    .Surname = Me.SurnameTextBox.Text
                    .FirstName = Me.FirstNameTextBox.Text
                    .MiddleName = Me.MiddleNameTextBox.Text
                    .CompanyName = Me.CompanyNameTextBox.Text
                    .LegalName = Me.LegalNameTextBox.Text
                    .POBox = Me.POBoxTextBox.Text
                    .PostalCode = Me.PostalCodeTextBox.Text
                    .Estate = Me.EstateTextBox.Text
                    .Road = Me.RoadTextBox.Text
                    .Town = Me.TownTextBox.Text
                    .Tel = Me.TelTextBox.Text
                    .Fax = Me.FaxTextBox.Text
                    .Email = Me.EmailTextBox.Text
                    .Website = Me.WebsiteTextBox.Text
                    .IDNo = Me.IDNoTextBox.Text
                    .PPNo = Me.PPNoTextBox.Text
                    .Active = Me.ActiveCheckBox.Checked
                    .OtherDetails = Title & " " & Sname & " " & Fname
                    .FacePhoto = OtherImage

                    .CompanyID = MyCompanyID
                    .LastEdited = Date.Now()

                End With

                MyDataSet.Other.AddOtherRow(MyRow)

                Try
                    Dim rowsAffected As Integer = 0
                    rowsAffected = Me.OtherTableAdapter.Update(Me.MyDataSet)
                    If rowsAffected > 0 Then

                        MainMDI.StatusLabel.Text = "New record successfully added."

                    Else
                        MainMDI.StatusLabel.Text = "Problem updating Record."
                    End If
                Catch ex As Exception
                    MessageBox.Show("Problem updating Other Client Record: " & ex.Message)
                End Try

            Else 'editing

                MyRow = MyDataSet.Other.FindByOtherID(_otherID)

                With MyRow

                    .BeginEdit()

                    .TitleID = Me.TitleIDComboBox.SelectedValue
                    .Surname = Me.SurnameTextBox.Text
                    .FirstName = Me.FirstNameTextBox.Text
                    .MiddleName = Me.MiddleNameTextBox.Text
                    .CompanyName = Me.CompanyNameTextBox.Text
                    .LegalName = Me.LegalNameTextBox.Text
                    .POBox = Me.POBoxTextBox.Text
                    .PostalCode = Me.PostalCodeTextBox.Text
                    .Estate = Me.EstateTextBox.Text
                    .Road = Me.RoadTextBox.Text
                    .Town = Me.TownTextBox.Text
                    .Tel = Me.TelTextBox.Text
                    .Fax = Me.FaxTextBox.Text
                    .Email = Me.EmailTextBox.Text
                    .Website = Me.WebsiteTextBox.Text
                    .IDNo = Me.IDNoTextBox.Text
                    .PPNo = Me.PPNoTextBox.Text
                    .Active = Me.ActiveCheckBox.Checked
                    .OtherDetails = Title & " " & Sname & " " & Fname
                    .FacePhoto = OtherImage

                    .CompanyID = MyCompanyID
                    .LastEdited = Date.Now()

                    .EndEdit()

                End With

                Try
                    Dim rowsAffected As Integer = 0
                    rowsAffected = Me.OtherTableAdapter.Update(Me.MyDataSet)
                    If rowsAffected > 0 Then
                        MainMDI.StatusLabel.Text = "Edit record operation successful."
                    Else
                        MainMDI.StatusLabel.Text = "Problem updating Record."
                    End If
                Catch ex As Exception
                    MessageBox.Show("Problem updating Other Clients: " & ex.Message)
                End Try

            End If

            Call RefreshOtherList()
            Me.Close()

        End If

    End Sub

    Private Sub CancelBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CancelBtn.Click

        Me.Close()

    End Sub

    Private Sub cmdLoadPhoto_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdLoadPhoto.Click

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
        Me.FacePhotoPictureBox.Image = System.Drawing.Image.FromFile(Me.OpenImageFileDialog.FileName)

    End Sub

#End Region

#Region "Procedures"

    ''' <summary>
    '''  Data Entry Validation Method
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Private Function DataValidate() As Boolean

        If Me.TitleIDComboBox.SelectedIndex = -1 Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Select Title"

        ElseIf Me.SurnameTextBox.Text = "" Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Specify Surname"
            Me.SurnameTextBox.Focus()

        ElseIf Me.FirstNameTextBox.Text = "" Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Specify First Name"
            Me.FirstNameTextBox.Focus()

        ElseIf Me.TownTextBox.Text = "" Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Specify Town"
            Me.TownTextBox.Focus()

        Else
            DataValidate = True
        End If

    End Function

    Private Sub TitleIDComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TitleIDComboBox.SelectedIndexChanged
        MainMDI.StatusLabel.Text = "Ready"
    End Sub

    Private Sub SurnameTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SurnameTextBox.TextChanged
        MainMDI.StatusLabel.Text = "Ready"
    End Sub

    Private Sub FirstNameTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles FirstNameTextBox.TextChanged
        MainMDI.StatusLabel.Text = "Ready"
    End Sub

    Private Sub MiddleNameTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MiddleNameTextBox.TextChanged
        MainMDI.StatusLabel.Text = "Ready"
    End Sub

    Private Sub CompanyNameTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CompanyNameTextBox.TextChanged
        MainMDI.StatusLabel.Text = "Ready"
    End Sub

    Private Sub LegalNameTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LegalNameTextBox.TextChanged
        MainMDI.StatusLabel.Text = "Ready"
    End Sub

    Private Sub IDNoTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles IDNoTextBox.TextChanged
        MainMDI.StatusLabel.Text = "Ready"
    End Sub

    Private Sub TelTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TelTextBox.TextChanged
        MainMDI.StatusLabel.Text = "Ready"
    End Sub

    Private Sub EmailTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EmailTextBox.TextChanged
        MainMDI.StatusLabel.Text = "Ready"
    End Sub

    Private Sub WebsiteTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles WebsiteTextBox.TextChanged
        MainMDI.StatusLabel.Text = "Ready"
    End Sub

    Private Sub POBoxTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles POBoxTextBox.TextChanged
        MainMDI.StatusLabel.Text = "Ready"
    End Sub

    Private Sub PostalCodeTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PostalCodeTextBox.TextChanged
        MainMDI.StatusLabel.Text = "Ready"
    End Sub

    Private Sub EstateTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EstateTextBox.TextChanged
        MainMDI.StatusLabel.Text = "Ready"
    End Sub

    Private Sub RoadTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RoadTextBox.TextChanged
        MainMDI.StatusLabel.Text = "Ready"
    End Sub

    Private Sub TownTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TownTextBox.TextChanged
        MainMDI.StatusLabel.Text = "Ready"
    End Sub

    Private Sub FaxTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles FaxTextBox.TextChanged
        MainMDI.StatusLabel.Text = "Ready"
    End Sub

#End Region

    Private Sub ConvertButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ConvertButton.Click

        If DataValidate() = True Then

            Dim Title As String = Me.TitleIDComboBox.Text
            Dim Sname As String = Me.SurnameTextBox.Text
            Dim Fname As String = Me.FirstNameTextBox.Text

            OtherConvertSelect.ShowDialog()

            Select Case _SelectedClientID

                Case 1 'Customer

                    If CheckCustomerNo() = True Then Exit Sub

                    Dim MyRow As MainDataSet.CustomerRow
                    MyRow = MyDataSet.Customer.NewCustomerRow()

                    With MyRow

                        .TitleID = Me.TitleIDComboBox.SelectedValue
                        .Surname = Me.SurnameTextBox.Text
                        .FirstName = Me.FirstNameTextBox.Text
                        .MiddleName = Me.MiddleNameTextBox.Text
                        .CompanyName = Me.CompanyNameTextBox.Text
                        .LegalName = Me.LegalNameTextBox.Text
                        .POBox = Me.POBoxTextBox.Text
                        .PostalCode = Me.PostalCodeTextBox.Text
                        .Estate = Me.EstateTextBox.Text
                        .Road = Me.RoadTextBox.Text
                        .Town = Me.TownTextBox.Text
                        .Tel = Me.TelTextBox.Text
                        .Fax = Me.FaxTextBox.Text
                        .Email = Me.EmailTextBox.Text
                        .Website = Me.WebsiteTextBox.Text
                        .IDNo = Me.IDNoTextBox.Text
                        .Active = Me.ActiveCheckBox.Checked
                        .isCustomer = True
                        .CustomerDetails = Title & " " & Sname & " " & Fname
                        .FacePhoto = OtherImage

                        '.ARID = GetCurrentAccountID()
                        '.AcRecievableID = GetCurrentAccountID()
                        .CompanyID = MyCompanyID
                        .AROpeningBal = 0.0

                        .LastEdited = Date.Now()

                    End With

                    MyDataSet.Customer.AddCustomerRow(MyRow)

                    Dim rowsAffected As Integer = 0
                    Try

                        rowsAffected = Me.CustomerTableAdapter.Update(Me.MyDataSet)
                        If rowsAffected > 0 Then

                            MainMDI.StatusLabel.Text = "New record successfully added."

                        Else
                            MainMDI.StatusLabel.Text = "Problem updating Record."
                        End If
                    Catch ex As Exception
                        MessageBox.Show("Problem updating Customer: " & ex.Message)
                    End Try

                    If rowsAffected > 0 Then

                        'call delete other
                        Call DeleteCurrentOther(_otherID)
                        Call RefreshMemberList()
                        Call RefreshOtherList()
                        Me.Close()
                    End If

                Case 2 'Supplier

                    Dim MyRow As MainDataSet.EmployeeRow
                    MyRow = MyDataSet.Employee.NewEmployeeRow()

                    With MyRow

                        .FirstName = Me.FirstNameTextBox.Text
                        .MiddleName = Me.MiddleNameTextBox.Text
                        .Surname = Me.SurnameTextBox.Text
                        .TitleID = Me.TitleIDComboBox.SelectedValue
                        .CompanyName = Me.CompanyNameTextBox.Text
                        .LegalName = Me.LegalNameTextBox.Text
                        .POBox = Me.POBoxTextBox.Text
                        .PostalCode = Me.PostalCodeTextBox.Text
                        .Town = Me.TownTextBox.Text
                        .Tel = Me.TelTextBox.Text
                        .Email = Me.EmailTextBox.Text
                        .IDNo = Me.IDNoTextBox.Text
                        .Active = Me.ActiveCheckBox.Checked

                        '.ProviderDetails = Title & " " & Sname & " " & Fname

                        '.APID = GetCurrentAccountID()
                        '.AcPayableID = GetCurrentAccountID()
                        .isSupplier = True
                        .CompanyID = MyCompanyID
                        .APOpeningBal = 0.0
                        .LastUpdated = Date.Now()

                    End With

                    MyDataSet.Employee.AddEmployeeRow(MyRow)

                    Dim rowsAffected As Integer = 0
                    Try
                        rowsAffected = Me.EmployeeTableAdapter.Update(Me.MyDataSet)
                        If rowsAffected > 0 Then
                            MainMDI.StatusLabel.Text = "New record successfully added."

                        Else
                            MainMDI.StatusLabel.Text = "Problem updating Record."
                        End If
                    Catch ex As Exception
                        MessageBox.Show("Problem updating Supplier: " & ex.Message)
                    End Try

                    If rowsAffected > 0 Then

                        'call delete other
                        Call DeleteCurrentOther(_otherID)
                        Call RefreshSupplierList()
                        Call RefreshOtherList()
                        Me.Close()

                    End If

                    'Case 8 'Staff

                    '    Dim MyRow As MainDataSet.StaffRow

                    '    MyRow = MyDataSet.Staff.NewStaffRow

                    '    With MyRow

                    '        .TitleID = Me.TitleIDComboBox.SelectedValue
                    '        .Surname = Me.SurnameTextBox.Text
                    '        .FirstName = Me.FirstNameTextBox.Text
                    '        .MiddleName = Me.MiddleNameTextBox.Text
                    '        '.Designation = Me.DesignationTextBox.Text
                    '        '.EmpNo = Me.EmpNoTextBox.Text
                    '        '.DeptID = 
                    '        .Email = Me.EmailTextBox.Text
                    '        '.Mobile = Me.MobileTextBox.Text
                    '        .DateEmployed = Date.Today()
                    '        '.Extension = Me.ExtensionTextBox.Text
                    '        .Active = Me.ActiveCheckBox.Checked
                    '        '.Residence = Me.ResidenceTextBox.Text
                    '        .StaffDetails = Title & " " & Sname & " " & Fname
                    '        .LastUpdated = Date.Now()

                    '    End With

                    '    MyDataSet.Staff.AddStaffRow(MyRow)

                    '    Dim rowsAffected As Integer = 0
                    '    Try

                    '        rowsAffected = Me.StaffTableAdapter.Update(Me.MyDataSet)

                    '        If rowsAffected > 0 Then
                    '            Call AddSuccessMessage()
                    '        Else
                    '            Call ProblemMessage()
                    '        End If

                    '    Catch ex As Exception
                    '        MessageBox.Show("Problem creating Staff: " & ex.Message)
                    '    End Try

                    '    If rowsAffected > 0 Then

                    '        'call delete other
                    '        Call DeleteCurrentOther(_otherID)
                    '        Call RefreshStaffList()
                    '        Call RefreshOtherList()
                    '        Me.Close()

                    '    End If

                Case Else
                    MainMDI.StatusLabel.Text = "Operation Cancelled"
            End Select

        End If

    End Sub

End Class