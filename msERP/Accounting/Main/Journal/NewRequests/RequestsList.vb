Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Imports System.Data.SqlClient
Imports System.Data.SqlClient.OleDbCommand
Imports System.Data
Imports System.Data.OleDb
Imports System.Configuration

''' <summary>
''' Notes:
''' Show type of request column
''' add filter for type of request
''' show details in the relevant tabs in the lower grid
''' open the detail of the request when double clicked/view details
''' Change colour of the requisition when a request for quotation has been sent
''' </summary>
''' <remarks></remarks>

Public Class RequestsList
    Dim vAcLevel As Integer = 0
    Dim vAcProjID As Integer = 0
    Dim AcLevel As Integer = 0
    Dim sAcLevel As Integer = 0
    Dim sAcProjID As Integer = 0
    Dim AcProjID As Integer = 0
    Dim FrmShown As Boolean = False
    Dim FrmClosing As Boolean = False
    Private employeeCount As Integer = 0
    Dim _EmployeeID As Integer = 0
    Dim f As New FillClass

#Region "Journal"


    'Journal Purchase Inquiry
    Dim isNew As Boolean = True
    Dim myJID As Integer
    Dim dtd As Date = Date.Today()
    Dim jNo As String = "Ref"
    Dim PONo As String = ""
    Dim chqNo As String = ""
    Dim ttpID As Integer = 29
    Dim actID As Integer = 21
    Dim mainActID As Integer = 0
    Dim undepGp As Boolean = False
    Dim depTo As Boolean = False
    Dim depToID As Integer = 16
    Dim DrCrID As Integer = 1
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
    Dim tblName As String = "Supplier"
    Dim clsID As Integer = 2
    Dim pymthID As Integer = 1
    Dim address As String = ""
    Dim memo As String = ""
    Dim cusMsg As String = ""
    Dim billRcd As Boolean = False
    Dim billed As Boolean = False
    Dim credit As Boolean = False
    Dim incVAT As Boolean = False
    Dim toPrint As Boolean = False
    Dim unDep As Boolean = False
    Dim delvd As Boolean = False
    Dim paid As Boolean = False
    Dim void As Boolean = False
    Dim refund As Boolean = False
    Dim refunded As Boolean = False
    Dim reconciled As Boolean = False
    Dim opening As Boolean = False
    Dim posted As Boolean = False
    Dim active As Boolean = True
    Dim FYclose As Boolean = False
    Dim ConvJID As Integer = 0
    Dim Conv As Boolean = False
    Dim ExchRate As Double = 1.0
    Dim linkedto As Integer = 0
    Dim Curr As Integer = CoHomeCurrID
    Dim isForeign As Boolean = False
    Dim isJust As String = ""
    Dim isDocs As String = ""

    'BS
    Dim myBSID As Integer = 0
    Dim jID As Integer = 0
    Dim itemID As Integer = 1 'Rental Service
    Dim desc As String = ""
    Dim quan As Double = 0.0
    Dim rate As Double = 0.0
    Dim amt As Double = 0.0
    Dim taxID As Integer = 1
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

    'Grants
    Dim ProjectID As Integer = 0
    Dim GrantID As Integer = 0
    Dim LevelID As Integer = 0


#End Region

    Private Sub RequestsList_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed
        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready..."
    End Sub

    Private Sub LoadForm()
        Me.CurrencyTableAdapter.Fill(Me.MyDataSet.Currency)
        Me.ItemTypesTableAdapter.Fill(Me.MyDataSet.ItemTypes)
        Me.ItemsTableAdapter.Fill(Me.MyDataSet.Items)
        Me.ActivityTableAdapter.Fill(Me.MyDataSet.Activity)

        Me.POItemsRequestStatusTableAdapter.Fill(Me.MyDataSet.POItemsRequestStatus)
        '  Me.InquiryEmployeeBindingSource.Filter = "isSupplier = True And CurrencyID = 1"
        Me.ProjectsTableAdapter.Fill(Me.MyDataSet.Projects)
        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)
        Me.POItemsRequestTableAdapter.Fill(Me.MyDataSet.POItemsRequest)
        ' Me.SupplierComboBox.SelectedIndex = -1
        '  Me.SupplierComboBox.Text = "-Select Supplier-"
        Call LoadSuppliers()
        Me.PONumberTextBox.Text = "PONoRequest"
        Call GridColor()
        Call Naming()

        If LoginGroupID = 10 Then
            Me.InquiryBtn.Enabled = False
            Me.DelButton.Enabled = False
        End If


    End Sub
    Private Function GetEmployeeName(ByVal isEmployee As Boolean, ByVal MyID As Integer) As String

        Dim rtnVal As String = 0.0
        Dim FName As String = ""
        Dim SName As String = ""

        Dim NewCon As New OleDbConnection(GetConString)
        If NewCon.State = ConnectionState.Closed Then NewCon.Open()
        Dim dr As OleDbDataReader = Nothing

        Try
            Dim rows As New OleDbCommand
            Dim myStr As String = ""
            If isEmployee Then
            Else
                myStr = "SELECT * FROM Users WHERE UsersID = " & MyID
            End If

            myStr = "SELECT * FROM Employee WHERE EmployeeID = " & MyID

            rows.CommandText = myStr
            rows.Connection = NewCon
            dr = rows.ExecuteReader()
            Do While dr.Read()

                If isEmployee Then
                Else
                    If Not dr("FirstName") Is DBNull.Value Then FName = dr("FirstName")
                    If Not dr("Surname") Is DBNull.Value Then SName = dr("Surname")

                    rtnVal = FName & " " & SName
                End If
                If Not dr("CompanyName") Is DBNull.Value Then rtnVal = dr("CompanyName")


                Exit Do
            Loop

        Catch ex As Exception
            MessageBox.Show("Unable to ReminderID! " & ex.Message, "ReminderID")
        End Try

        If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()
        If NewCon.State = ConnectionState.Open Then NewCon.Close()

        Return rtnVal

    End Function

    Private Sub Naming()

        'Dim i As Integer = 0
        'Dim Rws As Integer = POItemsRequestDataGridView.RowCount
        'Dim MyID As Integer = 0
        'Do While i < Rws
        '    MyID = Me.POItemsRequestDataGridView(Me.dgvRequestEmployeeID.DisplayIndex, i).Value

        '    If MyID = 0 Then
        '        MyID = Me.POItemsRequestDataGridView(Me.dgvUsersID.DisplayIndex, i).Value
        '        Me.POItemsRequestDataGridView(Me.dgvEmployeeName.DisplayIndex, i).Value = GetEmployeeName(False, MyID)

        '    Else
        '        MyID = Me.POItemsRequestDataGridView(Me.dgvRequestEmployeeID.DisplayIndex, i).Value
        '        Me.POItemsRequestDataGridView(Me.dgvEmployeeName.DisplayIndex, i).Value = GetEmployeeName(True, MyID)
        '    End If
        '    i += 1
        'Loop

    End Sub

    Private Sub LoadSuppliers(Optional ByVal isSuppID As Integer = 0)

        Dim item As ListItem 'this is a class file
        employeeCount = 0
        Dim newCon As New OleDbConnection(GetConString)
        Try

            'Due to foreign key constraints, must first need to clear up related tables
            Dim MyID As Integer = 0
            Dim Nam As String = ""
            Dim sNam As String = ""
            Dim fNam As String = ""
            Dim mNam As String = ""
            Dim empNo As String = ""

            If Me.SupplierComboBox.Tag Is DBNull.Value Then Me.SupplierComboBox.Tag = 0
            If Me.SupplierComboBox.Tag Is Nothing Then Me.SupplierComboBox.Tag = 0

            If _EmployeeID = 0 Then _EmployeeID = Me.SupplierComboBox.Tag

            If isSuppID > 0 Then _EmployeeID = isSuppID

            If Me.SupplierComboBox.Items.Count > 0 Then Me.SupplierComboBox.Items.Clear()
            Me.SupplierComboBox.BeginUpdate()

            Dim selIndex As Integer = 0

            If newCon.State = ConnectionState.Closed Then newCon.Open()
            Dim dr As OleDbDataReader
            Dim rows As New OleDbCommand
            Dim mystr As String = "SELECT * FROM Employee WHERE isSupplier = True  ORDER BY CompanyName ASC"
            rows.CommandText = mystr
            rows.Connection = newCon
            dr = rows.ExecuteReader()

            Do While dr.Read()

                MyID = 0
                Nam = ""
                If Not dr("CompanyName") Is DBNull.Value Then empNo = dr("CompanyName")
                If empNo <> "" Then
                    If Not dr("EmployeeID") Is DBNull.Value Then MyID = dr("EmployeeID")
                    If Not dr("Surname") Is DBNull.Value Then sNam = dr("Surname")
                    If Not dr("FirstName") Is DBNull.Value Then fNam = dr("FirstName")
                    If Not dr("MiddleName") Is DBNull.Value Then mNam = dr("MiddleName")
                    If Not dr("CompanyName") Is DBNull.Value Then empNo = dr("CompanyName")
                Else
                    Continue Do
                End If
                Nam = empNo

                If Nam.Length > 0 Then Nam = Nam

                item = New ListItem(Nam, MyID)
                employeeCount += 1
                If MyID = _EmployeeID Then selIndex = employeeCount
                Me.SupplierComboBox.Items.Add(item)

            Loop

            If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()


            Me.SupplierComboBox.EndUpdate()

            If _EmployeeID > 0 Then
                Me.SupplierComboBox.SelectedIndex = selIndex - 1
            Else
                Me.SupplierComboBox.Text = "-Select Department/Supplier-"
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load Suppliers", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        Finally
            If newCon.State = ConnectionState.Open Then newCon.Close()
        End Try


    End Sub

    Private Function GetCurrentSupplierID() As Integer

        If Me.SupplierComboBox.SelectedIndex = -1 Then
            ' no account exist!
            Return -1
        Else
            Return CType(CType(Me.SupplierComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function

    Private Sub RequestsList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.LocationsTableAdapter.Fill(Me.MyDataSet.Locations)
        Me.TaxCodeTableAdapter.Fill(Me.MyDataSet.TaxCode)
        Me.AccountsTableAdapter.Fill(Me.MyDataSet.Accounts)

        Me.MyTabControl.TabPages.Remove(Me.ItemTabPage)


        Me.CurrencyTableAdapter.Fill(Me.MyDataSet.Currency)
        Me.ItemTypesTableAdapter.Fill(Me.MyDataSet.ItemTypes)
        Me.ItemsTableAdapter.Fill(Me.MyDataSet.Items)
        Me.PORequestTypeTableAdapter.Fill(Me.MyDataSet.PORequestType)
        Me.POItemsRequestStatusTableAdapter.Fill(Me.MyDataSet.POItemsRequestStatus)
        '  Me.InquiryEmployeeBindingSource.Filter = "isSupplier  = 1 And CurrencyID = 1"
        Me.ProjectsTableAdapter.Fill(Me.MyDataSet.Projects)
        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)
        Me.POItemsRequestTableAdapter.Fill(Me.MyDataSet.POItemsRequest)
        '  Me.InquiryEmployeeBindingSource.Sort = "CompanyName ASC"

        '  Me.SupplierComboBox.SelectedIndex = -1
        '  Me.SupplierComboBox.Text = "-Select Supplier-"
        Call LoadSuppliers()

        If LoginGroupID = 8 Then
            Me.dgvReceive.Visible = True
            Me.dgvQuanRequested.Visible = True
            Me.dgvQuantsIssued.Visible = True
        Else
            Me.dgvReceive.Visible = False
            Me.dgvQuanRequested.Visible = False
            Me.dgvQuantsIssued.Visible = False
        End If



        If LoginGroupID = 9 Then 'Transport
            Me.MyTabControl.TabPages.Add(Me.ItemTabPage)

            Me.SupplierLabel.Visible = False

        ElseIf LoginGroupID = 7 Or LoginGroupID = 5 Then 'Procurement
            Me.MyTabControl.TabPages.Add(Me.ItemTabPage)
            Me.SupplierComboBox.Visible = True
            Me.SupplierLabel.Visible = True
            Me.SearchButton.Visible = True
            Me.MPESACheckBox.Visible = True

        Else 'Otheres
            Me.MyTabControl.TabPages.Add(Me.ItemTabPage)
            Me.SupplierComboBox.Visible = False
            Me.SupplierLabel.Visible = False

        End If

        Call GridColor()
        '  Call Naming()
        If LoginGroupID = 10 Then
            Me.InquiryBtn.Enabled = False
            Me.DelButton.Enabled = False

        End If

        Me.PurchasesRadioButton.Visible = False
        Me.StoresRadioButton.Visible = False
        Me.VehRadioButton.Visible = False

        Me.AllRadioButton.Visible = True

        Select Case LoginGroupID
            Case 2 'Program Officers
                If RoleID = 1 Then 'Admin
                    Me.POItemsRequestBindingSource.Filter = "ProjectID > 0"
                Else
                    Me.POItemsRequestBindingSource.Filter = "UserID = " & LoginStaffID
                End If
            Case 1
                Me.POItemsRequestBindingSource.Filter = "ProjectID > 1 And EmployeeID = " & LoginEmployeeID
            Case 7 'Procurement
                Me.POItemsRequestBindingSource.Filter = "RequestTypeID = 2 OR EmployeeID = " & LoginEmployeeID
            Case 8 'Stores
                Me.POItemsRequestBindingSource.Filter = "RequestTypeID = 1 OR EmployeeID = " & LoginEmployeeID

            Case 3, 4
                Me.POItemsRequestBindingSource.Filter = "DepartmentID = " & LoginDeptID

            Case 9 'Transport
                Me.POItemsRequestBindingSource.Filter = "RequestTypeID = 3"
                Me.PurchasesRadioButton.Visible = False
                Me.StoresRadioButton.Visible = False
                Me.AllRadioButton.Visible = False
                Me.SupplierComboBox.Visible = False
                Me.VehRadioButton.Enabled = False
            Case Else
                '  Me.POItemsRequestBindingSource.Filter = "ProjectID > 0 OR EmployeeID = " & LoginEmployeeID
        End Select

        Me.POItemsRequestBindingSource.Sort = "DateRequested DESC"

    End Sub

    Private Sub GetJustifi(ByVal POID As Integer)

        Dim NewCon As New OleDbConnection(GetConString)
        If NewCon.State = ConnectionState.Closed Then NewCon.Open()
        Dim dr As OleDbDataReader
        Dim Rows As New OleDbCommand
        Dim str As String = ""
        str = "SELECT Memo, AttachedDocuments FROM [POItemsRequest] WHERE PORequestID = " & POID
        Rows.CommandText = str
        Rows.Connection = NewCon
        dr = Rows.ExecuteReader()

        Do While dr.Read()
            isJust = ""
            isDocs = ""
            If Not dr("Memo") Is DBNull.Value Then isJust = dr("Memo")
            If Not dr("AttachedDocuments") Is DBNull.Value Then isDocs = dr("AttachedDocuments")

            Exit Do
        Loop
        If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()
        If NewCon.State = ConnectionState.Open Then NewCon.Close()

    End Sub

    Private Sub POItemsRequestDataGridView_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles POItemsRequestDataGridView.CellClick

        MainMDI.StatusLabel.Text = "Ready..."
        If FrmShown Then

            If Me.POItemsRequestDataGridView.RowCount = 0 Then
                Call NoRecordMessage()
            Else
                Dim MyID As Integer = Me.POItemsRequestDataGridView.CurrentRow.Cells(Me.dgvPOrequestID.DisplayIndex).Value
                Dim MyTypeID As Integer = Me.POItemsRequestDataGridView.CurrentRow.Cells(Me.dgvRequestTypeID.DisplayIndex).Value
                Dim isPOCreated As Boolean = Me.POItemsRequestDataGridView.CurrentRow.Cells(Me.dgvPOCreated.DisplayIndex).Value
                Dim isIssued As Boolean = Me.POItemsRequestDataGridView.CurrentRow.Cells(Me.dgvIssued.DisplayIndex).Value
                Dim CStatusID As Integer = Me.POItemsRequestDataGridView.CurrentRow.Cells(Me.dgvCStatusID.DisplayIndex).Value
                Dim AstatusID As Integer = Me.POItemsRequestDataGridView.CurrentRow.Cells(Me.dgvApStatusID.DisplayIndex).Value
                Dim AuStatusID As Integer = Me.POItemsRequestDataGridView.CurrentRow.Cells(Me.dgvAuStatusID.DisplayIndex).Value
                Dim CLStatusID As Integer = Me.POItemsRequestDataGridView.CurrentRow.Cells(Me.dgvClStatusID.DisplayIndex).Value
                Dim myAmt As Double = Me.POItemsRequestDataGridView.CurrentRow.Cells(Me.dgvTotalAmount.DisplayIndex).Value
                Dim RequestNo As String = Me.POItemsRequestDataGridView.CurrentRow.Cells(Me.dgvPONumber.DisplayIndex).Value
                Dim Dated As Date = Me.POItemsRequestDataGridView.CurrentRow.Cells(Me.dgvRequested.DisplayIndex).Value
                Dim DateDue As Date = Me.POItemsRequestDataGridView.CurrentRow.Cells(Me.dgvRequired.DisplayIndex).Value

                Dim myDeptID As Integer = Me.POItemsRequestDataGridView.CurrentRow.Cells(Me.dgvRequestDepartID.DisplayIndex).Value 'DeptID/SupplierID

                Select Case MyTypeID
                    Case 1
                        Me.MyTabControl.SelectedTab = Me.ItemTabPage

                    Case 2
                        Me.MyTabControl.SelectedTab = Me.ItemTabPage

                    Case 3

                End Select
                'Get those here using the MyID

                Me.TotalAmtTextBox.Text = myAmt
                Me.PONumberTextBox.Text = RequestNo
                Me.DatedDateTimePicker.Value = Dated.Date
                Me.DateDueDateTimePicker.Value = DateDue.Date

                If LoginGroupID = 7 Or LoginGroupID = 5 Then 'Procurement/ Purchases
                    If Not isPOCreated And Not isIssued Then
                        If AuStatusID = 2 And CLStatusID = 2 Then Call LoadItemsPORequest(MyID, True) Else Call LoadItemsPORequest(MyID)
                        If AuStatusID = 2 And CLStatusID = 2 Then Call LoadServicesPORequest(MyID) Else Call LoadServicesPORequest(MyID)
                        If AuStatusID = 2 And CLStatusID = 2 Then Call LoadVehiclesPORequest(MyID) Else Call LoadVehiclesPORequest(MyID)

                        If MyTypeID = 2 Then
                            '  If CStatusID = 2 And AstatusID = 2 And AuStatusID = 2 And CLStatusID = 2 Then Me.InquiryBtn.Enabled = True Else Me.InquiryBtn.Enabled = False

                            If AuStatusID = 2 And CLStatusID = 2 Then Me.InquiryBtn.Enabled = True Else Me.InquiryBtn.Enabled = False
                            Me.SupplierComboBox.Visible = True
                            Me.SupplierLabel.Visible = True
                            Me.SupplierComboBox.Enabled = True

                        Else
                            Me.InquiryBtn.Enabled = False
                            Me.SupplierComboBox.Visible = False
                            Me.SupplierLabel.Visible = False

                        End If
                        Me.ItemDataGridView.Enabled = True

                        'addedCode

                        'Call this only when you want to do an inquiry//As a customer message
                        GetJustifi(MyID)
                        Me.TestRichTextBox.Text = isJust
                        Me.AttachTextBox.Text = isDocs

                        Call DgridColor()

                        Call LoadSuppliers(myDeptID)
                        '  f.FillCombo(Me.DeptComboBox, "Employee", "EmployeeID", ValDepartmentID, "CompannyName", "isSupplier = True", False, True, True, "Employee")


                    Else 'Already Issued or created
                        If CStatusID = 2 And AstatusID = 2 And AuStatusID = 2 And CLStatusID = 2 Then Call LoadItemsPORequest(MyID, True) Else Call LoadItemsPORequest(MyID, True)

                        If CStatusID = 2 And AstatusID = 2 And AuStatusID = 2 And CLStatusID = 2 Then Call LoadServicesPORequest(MyID) Else Call LoadServicesPORequest(MyID)

                        '  If CStatusID = 2 And AstatusID = 2 And AuStatusID = 2 And CLStatusID = 2 Then Call LoadItemsPORequest(MyID) Else Call LoadItemsPORequest(MyID)

                        Me.InquiryBtn.Enabled = True
                        Me.SupplierComboBox.Visible = True
                        Me.ItemDataGridView.Enabled = False
                        Me.SupplierLabel.Visible = True

                        GetJustifi(MyID)
                        Me.TestRichTextBox.Text = isJust
                        Me.AttachTextBox.Text = isDocs

                        Call DgridColor()
                    End If

                ElseIf LoginGroupID = 8 Then 'Storemaan //From Stores

                    If Not isPOCreated And Not isIssued Then
                        If AuStatusID = 2 Or AstatusID = 2 Then Call LoadItemsPORequest(MyID) Else Call LoadItemsPORequest(MyID)

                        If AuStatusID = 2 Or CLStatusID = 2 Then Call LoadVehiclesPORequest(MyID) Else Call LoadVehiclesPORequest(MyID)

                        If CStatusID = 2 And AstatusID = 2 And AuStatusID = 2 And CLStatusID = 2 Then Call LoadServicesPORequest(MyID) Else Call LoadServicesPORequest(MyID)

                        If MyTypeID = 1 Then Call StockCheck()
                        CalculateTotals()

                        If MyTypeID = 1 Then
                            If CStatusID = 2 Or AstatusID = 2 Or AuStatusID = 2 Then Me.InquiryBtn.Enabled = True Else Me.InquiryBtn.Enabled = False
                        Else
                            Me.InquiryBtn.Enabled = False
                        End If
                        Me.SupplierComboBox.Visible = False
                        Me.SupplierLabel.Visible = False

                        Me.ItemDataGridView.Enabled = True

                    Else 'Already Issued or created
                        If CStatusID = 2 And AstatusID = 2 Then Call LoadItemsPORequest(MyID) Else Call LoadItemsPORequest(MyID)

                        If AuStatusID = 2 And CLStatusID = 2 Then Call LoadServicesPORequest(MyID) Else Call LoadServicesPORequest(MyID)
                        If AuStatusID = 2 And CLStatusID = 2 Then Call LoadVehiclesPORequest(MyID) Else Call LoadVehiclesPORequest(MyID)

                        Call StockCheck()
                        CalculateTotals()
                        Me.InquiryBtn.Enabled = False
                        Me.ItemDataGridView.Enabled = False
                        Me.SupplierComboBox.Visible = False
                        Me.SupplierLabel.Visible = False

                    End If

                ElseIf LoginGroupID = 9 Then 'Transprt
                    If Not isPOCreated And Not isIssued Then
                        If AuStatusID = 2 Or CLStatusID = 2 Then Call LoadVehiclesPORequest(MyID) Else Call LoadVehiclesPORequest(MyID)

                        If AuStatusID = 2 Or CLStatusID = 2 Then Call LoadItemsPORequest(MyID) Else Call LoadItemsPORequest(MyID)
                        If AuStatusID = 2 Or CLStatusID = 2 Then Call LoadServicesPORequest(MyID) Else Call LoadServicesPORequest(MyID)

                        If MyTypeID = 3 Then
                            If AstatusID = 2 Or AuStatusID = 2 Or CLStatusID = 2 Then Me.InquiryBtn.Enabled = True Else Me.InquiryBtn.Enabled = False
                        Else
                            Me.InquiryBtn.Enabled = False
                        End If
                        Me.SupplierComboBox.Visible = False
                        Me.SupplierLabel.Visible = False
                        Me.ItemDataGridView.Enabled = True
                    Else 'Already Issued or created
                        If CStatusID = 2 And AstatusID = 2 And AuStatusID = 2 And CLStatusID = 2 Then Call LoadVehiclesPORequest(MyID) Else Call LoadVehiclesPORequest(MyID)
                        If CStatusID = 2 And AstatusID = 2 And AuStatusID = 2 And CLStatusID = 2 Then Call LoadItemsPORequest(MyID) Else Call LoadItemsPORequest(MyID)

                        If CStatusID = 2 And AstatusID = 2 And AuStatusID = 2 And CLStatusID = 2 Then Call LoadServicesPORequest(MyID) Else Call LoadServicesPORequest(MyID)

                        Me.InquiryBtn.Enabled = False
                        Me.ItemDataGridView.Enabled = False
                        Me.SupplierComboBox.Visible = False
                        Me.SupplierLabel.Visible = False

                        Call DgridColor()
                    End If

                Else  'Other Users// Finance
                    'Other Users
                    Call LoadItemsPORequest(MyID)
                    Call LoadVehiclesPORequest(MyID)
                    Call LoadServicesPORequest(MyID)
                    Me.InquiryBtn.Enabled = False
                    Me.SupplierComboBox.Visible = False
                    Me.SupplierLabel.Visible = False
                    Me.ItemDataGridView.Enabled = False


                    'If LoginGroupID = 2 Then
                    '    If CStatusID = 1 Then Me.DelButton.Enabled = True Else Me.DelButton.Enabled = False
                    'Else
                    '    Me.DelButton.Enabled = False
                    'End If
                    '  Call DgridColor()

                End If

                'If Not isPOCreated And LoginGroupID = 7 Then
                '    If CStatusID = 2 And AstatusID = 2 And AuStatusID = 2 And CLStatusID = 2 Then Call LoadItemsPORequest(MyID) Else Call LoadItemsPORequest(0)
                'End If

                'If Not isPOCreated And Not isIssued And LoginGroupID = 8 Then
                '    If CStatusID = 2 And AstatusID = 2 Then Call LoadItemsPORequest(MyID) Else Call LoadItemsPORequest(0)
                '    Call StockCheck()
                '    CalculateTotals()
                'End If

                'If Not isPOCreated And Not isIssued And LoginGroupID = 9 Then
                '    If CStatusID = 2 And AstatusID = 2 And AuStatusID = 2 And CLStatusID = 2 Then Call LoadVehiclesPORequest(MyID) Else Call LoadVehiclesPORequest(0)
                'End If

            End If
        End If

    End Sub

    Private Sub CalculateTotals()

        Dim i As Integer = 0
        Dim Rws As Integer = ItemDataGridView.RowCount
        Dim s As Integer = 0
        Dim Amt As Double = 0.0
        Dim SAmt As Double = 0
        Dim vAmt As Double = 0.0
        Dim TotalAmt As Double = 0
        Dim myQuants As Integer = 0
        Do While i < Rws
            If LoginGroupID = 8 Then myQuants = Me.ItemDataGridView(Me.dgvReceive.DisplayIndex, i).Value Else myQuants = Me.ItemDataGridView(Me.dgridQuantity.DisplayIndex, i).Value
            Dim Rate As Double = Me.ItemDataGridView(Me.dgridPurchaseCost.DisplayIndex, i).Value
            Dim Amount As Double = myQuants * Rate
            Me.ItemDataGridView(Me.dgvTotal.DisplayIndex, i).Value = Amount

            TotalAmt += Amount
            i += 1
        Loop

        If LoginGroupID = 8 Then Me.TotalAmtTextBox.Text = TotalAmt
    End Sub

    Private Sub POItemsRequestDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles POItemsRequestDataGridView.CellContentClick

        'If FrmShown Then

        '    If Me.POItemsRequestDataGridView.RowCount = 0 Then
        '        Call NoRecordMessage()
        '    Else
        '        Dim MyID As Integer = Me.POItemsRequestDataGridView.CurrentRow.Cells(Me.dgvPOrequestID.DisplayIndex).Value
        '        Dim MyTypeID As Integer = Me.POItemsRequestDataGridView.CurrentRow.Cells(Me.dgvRequestTypeID.DisplayIndex).Value
        '        Dim isPOCreated As Boolean = Me.POItemsRequestDataGridView.CurrentRow.Cells(Me.dgvPOCreated.DisplayIndex).Value
        '        Dim isIssued As Boolean = Me.POItemsRequestDataGridView.CurrentRow.Cells(Me.dgvIssued.DisplayIndex).Value
        '        Dim CStatusID As Integer = Me.POItemsRequestDataGridView.CurrentRow.Cells(Me.dgvCStatusID.DisplayIndex).Value
        '        Dim AstatusID As Integer = Me.POItemsRequestDataGridView.CurrentRow.Cells(Me.dgvApStatusID.DisplayIndex).Value
        '        Dim AuStatusID As Integer = Me.POItemsRequestDataGridView.CurrentRow.Cells(Me.dgvAuStatusID.DisplayIndex).Value
        '        Dim CLStatusID As Integer = Me.POItemsRequestDataGridView.CurrentRow.Cells(Me.dgvClStatusID.DisplayIndex).Value
        '        Dim myAmt As Double = Me.POItemsRequestDataGridView.CurrentRow.Cells(Me.dgvTotalAmt.DisplayIndex).Value
        '        Me.TotalAmtTextBox.Text = myAmt

        '        If LoginGroupID = 7 Then 'Procurement
        '            If Not isPOCreated And Not isIssued Then
        '                If CStatusID = 2 And AstatusID = 2 And AuStatusID = 2 And CLStatusID = 2 Then Call LoadItemsPORequest(MyID) Else Call LoadItemsPORequest(MyID)
        '                If CStatusID = 2 And AstatusID = 2 And AuStatusID = 2 And CLStatusID = 2 Then Call LoadServicesPORequest(MyID) Else Call LoadServicesPORequest(MyID)

        '                If MyTypeID = 2 Then Me.InquiryBtn.Enabled = True Else Me.InquiryBtn.Enabled = False
        '                Me.SupplierComboBox.Enabled = True
        '                Me.ItemDataGridView.Enabled = True
        '                Me.VehiclesDataGridView.Enabled = True
        '                Me.ServicesDataGridView.Enabled = True

        '            Else 'Already Issued or created
        '                If CStatusID = 2 And AstatusID = 2 And AuStatusID = 2 And CLStatusID = 2 Then Call LoadItemsPORequest(MyID) Else Call LoadItemsPORequest(0)
        '                If CStatusID = 2 And AstatusID = 2 And AuStatusID = 2 And CLStatusID = 2 Then Call LoadServicesPORequest(MyID) Else Call LoadServicesPORequest(0)

        '                Me.InquiryBtn.Enabled = False
        '                Me.SupplierComboBox.Enabled = False
        '                Me.ItemDataGridView.Enabled = False
        '                Me.VehiclesDataGridView.Enabled = False
        '                Me.ServicesDataGridView.Enabled = False

        '                Call DgridColor()
        '            End If

        '        ElseIf LoginGroupID = 8 Then 'Store
        '            If Not isPOCreated And Not isIssued Then
        '                If CStatusID = 2 And AstatusID = 2 Then Call LoadItemsPORequest(MyID) Else Call LoadItemsPORequest(0)
        '                Call StockCheck()
        '                CalculateTotals()

        '                If MyTypeID = 1 Then Me.InquiryBtn.Enabled = True Else Me.InquiryBtn.Enabled = False
        '                Me.SupplierComboBox.Enabled = True
        '                Me.ItemDataGridView.Enabled = True
        '                Me.VehiclesDataGridView.Enabled = True
        '                Me.ServicesDataGridView.Enabled = True

        '            Else 'Already Issued or created
        '                If CStatusID = 2 And AstatusID = 2 Then Call LoadItemsPORequest(MyID) Else Call LoadItemsPORequest(0)
        '                Call StockCheck()
        '                CalculateTotals()
        '                Me.InquiryBtn.Enabled = False
        '                Me.ItemDataGridView.Enabled = False
        '                Me.VehiclesDataGridView.Enabled = False
        '                Me.SupplierComboBox.Enabled = False
        '                Me.ServicesDataGridView.Enabled = False

        '            End If

        '        ElseIf LoginGroupID = 9 Then 'Vehicles
        '            If Not isPOCreated And Not isIssued Then
        '                If CStatusID = 2 And AstatusID = 2 And AuStatusID = 2 And CLStatusID = 2 Then Call LoadVehiclesPORequest(MyID) Else Call LoadVehiclesPORequest(0)
        '                If MyTypeID = 3 Then Me.InquiryBtn.Enabled = True Else Me.InquiryBtn.Enabled = False
        '                Me.SupplierComboBox.Enabled = True
        '                Me.ItemDataGridView.Enabled = True
        '                Me.VehiclesDataGridView.Enabled = True
        '                Me.ServicesDataGridView.Enabled = False

        '            Else 'Already Issued or created
        '                If CStatusID = 2 And AstatusID = 2 And AuStatusID = 2 And CLStatusID = 2 Then Call LoadVehiclesPORequest(MyID) Else Call LoadVehiclesPORequest(0)

        '                Me.InquiryBtn.Enabled = False
        '                Me.ItemDataGridView.Enabled = False
        '                Me.VehiclesDataGridView.Enabled = False
        '                Me.SupplierComboBox.Enabled = False
        '                Call DgridColor()
        '                Me.dgvSelect.HeaderText = "Issued"
        '            End If

        '        End If



        ' End If
        '  End If
    End Sub

    Public Sub GridColor()

        Dim i As Integer = 0
        Dim Rws As Integer = Me.POItemsRequestDataGridView.RowCount
        Dim isIssued As Boolean = False
        Dim MyDepartID As Integer = 0
        Dim MyEmpID As Integer = 0
        Dim RPID As Integer = 0

        Do While i < Rws
            Dim RTypeID As Integer = Me.POItemsRequestDataGridView(Me.dgvRequestTypeID.DisplayIndex, i).Value
            RPID = Me.POItemsRequestDataGridView(Me.dgvPOrequestID.DisplayIndex, i).Value
            MyDepartID = Me.POItemsRequestDataGridView(Me.dgvRequestDepartID.DisplayIndex, i).Value
            MyEmpID = Me.POItemsRequestDataGridView(Me.dgvRequestEmployeeID.DisplayIndex, i).Value

            Me.POItemsRequestDataGridView(Me.dgvEmployeeName.DisplayIndex, i).Value = GetFieldVal("Employee", "CompanyName", "EmployeeID = " & MyEmpID, "EmployeeID > 0", )
            Me.POItemsRequestDataGridView(Me.dgvDepartmentName.DisplayIndex, i).Value = GetFieldVal("Employee", "CompanyName", "EmployeeID = " & MyDepartID, "EmployeeID > 0", )

            If RTypeID = 2 Then
                isIssued = Me.POItemsRequestDataGridView(Me.dgvPOCreated.DisplayIndex, i).Value
            Else
                isIssued = Me.POItemsRequestDataGridView(Me.dgvIssued.DisplayIndex, i).Value
            End If


            If isIssued Then
                Me.POItemsRequestDataGridView.Rows(i).DefaultCellStyle.BackColor = Color.LightGreen
            Else
                Me.POItemsRequestDataGridView.Rows(i).DefaultCellStyle.BackColor = Color.White

            End If
            i += 1
        Loop

    End Sub

    Public Sub DgridColor()

        Dim i As Integer = 0
        Dim count As Integer = 0
        Dim rws As Integer = Me.ItemDataGridView.RowCount
        Dim Issued As Boolean = False
        Dim ItemIssued As Boolean = False
        Dim s As Integer = 0

        Dim v As Integer = 0

        Do While i < rws
            If Me.ItemDataGridView(Me.dgvQuantsIssued.DisplayIndex, i).Value >= Me.ItemDataGridView(Me.dgridQuantity.DisplayIndex, i).Value Then
                Me.ItemDataGridView.Rows(i).DefaultCellStyle.BackColor = Color.SandyBrown
                If Not LoginGroupID = 5 Then Me.ItemDataGridView.Rows(i).ReadOnly = True Else Me.ItemDataGridView.Rows(i).ReadOnly = False
                If LoginGroupID = 5 Then Me.ItemDataGridView.Enabled = True

            Else
                Me.ItemDataGridView.Rows(i).DefaultCellStyle.BackColor = Color.WhiteSmoke
                Me.ItemDataGridView.Rows(i).ReadOnly = False

            End If
            i += 1
        Loop

        'Services

    End Sub

    Private Sub POItemsRequestDataGridView_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles POItemsRequestDataGridView.CellDoubleClick

        If Me.POItemsRequestDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else
            Dim CStatusID As Integer = Me.POItemsRequestDataGridView.CurrentRow.Cells(Me.dgvCStatusID.DisplayIndex).Value
            Dim AstatusID As Integer = Me.POItemsRequestDataGridView.CurrentRow.Cells(Me.dgvApStatusID.DisplayIndex).Value
            Dim AuStatusID As Integer = Me.POItemsRequestDataGridView.CurrentRow.Cells(Me.dgvAuStatusID.DisplayIndex).Value
            Dim CLStatusID As Integer = Me.POItemsRequestDataGridView.CurrentRow.Cells(Me.dgvClStatusID.DisplayIndex).Value
            Dim AudStatus As Integer = Me.POItemsRequestDataGridView.CurrentRow.Cells(Me.dgvAudStatusID.DisplayIndex).Value
            Dim MyID As Integer = Me.POItemsRequestDataGridView.CurrentRow.Cells(Me.dgvPOrequestID.DisplayIndex).Value
            Dim RTypeID As Integer = Me.POItemsRequestDataGridView.CurrentRow.Cells(Me.dgvPOrequestID.DisplayIndex).Value
            Dim isPOCreated As Boolean = Me.POItemsRequestDataGridView.CurrentRow.Cells(Me.dgvPOCreated.DisplayIndex).Value
            Dim isIssued As Boolean = Me.POItemsRequestDataGridView.CurrentRow.Cells(Me.dgvIssued.DisplayIndex).Value
            Dim RByID As Integer = Me.POItemsRequestDataGridView.CurrentRow.Cells(Me.dgvRequestEmployeeID.DisplayIndex).Value

            Select Case LoginGroupID

                Case 2 'ProgramManager

                    If LoginEmployeeID = RByID Then
                        If CStatusID = 1 And Not isIssued Then
                            Call EditRequest(MyID, isPOCreated, isIssued)
                        Else 'Disable stuffs
                            Call EditRequest(MyID, isPOCreated, isIssued)
                            RequestForm.ItemDataGridView.Enabled = False
                            RequestForm.ItemDataGridView.AllowUserToAddRows = False
                            RequestForm.dgvItemID.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing
                            If Not CStatusID = 1 Then RequestForm.SaveButton.Enabled = False Else RequestForm.SaveButton.Enabled = True
                            RequestForm.ItemDataGridView.BackgroundColor = Color.PeachPuff
                            RequestForm.DoctsRichTextBox.Enabled = False
                            RequestForm.PhotosGroupBox.Enabled = False
                            RequestForm.DeptComboBox.Enabled = False
                            RequestForm.CountyComboBox.Enabled = False
                            RequestForm.ReDateTimePicker.Enabled = False
                            RequestForm.RequiredByDateTimePicker.Enabled = False

                        End If

                    Else
                        Call EditRequest(MyID, isPOCreated, isIssued)
                        RequestForm.ItemDataGridView.Enabled = False
                        RequestForm.ItemDataGridView.AllowUserToAddRows = False
                        RequestForm.dgvItemID.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing
                        '  If Not CStatusID = 1 Then RequestForm.SaveButton.Enabled = False Else RequestForm.SaveButton.Enabled = True

                        If CLStatusID = 2 Or AuStatusID = 2 Or CStatusID = 2 Or AstatusID = 2 Or LoginEmployeeID <> RByID Then RequestForm.SaveButton.Enabled = False Else RequestForm.SaveButton.Enabled = True

                        RequestForm.ItemDataGridView.BackgroundColor = Color.PeachPuff
                        RequestForm.DoctsRichTextBox.Enabled = False
                        RequestForm.PhotosGroupBox.Enabled = False
                        RequestForm.DeptComboBox.Enabled = False
                        RequestForm.CountyComboBox.Enabled = False
                        RequestForm.ReDateTimePicker.Enabled = False
                        RequestForm.RequiredByDateTimePicker.Enabled = False

                    End If


                Case 3 'HeadOfUnit

                    If AuStatusID = 2 Or CLStatusID = 2 Then
                        Call EditRequest(MyID, isPOCreated, isIssued)
                        RequestForm.ItemDataGridView.Enabled = False
                        RequestForm.ItemDataGridView.AllowUserToAddRows = False
                        RequestForm.dgvItemID.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing
                        If AstatusID = 2 Or AuStatusID = 2 Or CLStatusID = 2 Then
                            RequestForm.SaveButton.Enabled = False
                        Else
                            RequestForm.SaveButton.Enabled = True
                        End If

                        RequestForm.ItemDataGridView.BackgroundColor = Color.PeachPuff
                        RequestForm.DoctsRichTextBox.Enabled = False
                        RequestForm.PhotosGroupBox.Enabled = False
                        RequestForm.DeptComboBox.Enabled = False
                        RequestForm.CountyComboBox.Enabled = False
                        RequestForm.ReDateTimePicker.Enabled = False
                        RequestForm.RequiredByDateTimePicker.Enabled = False



                    Else

                        If Not AuStatusID = 2 And CLStatusID = 1 And Not isIssued And LoginEmployeeID = RByID Then
                            Call EditRequest(MyID, isPOCreated, isIssued)
                        Else
                            Call EditRequest(MyID, isPOCreated, isIssued)
                            RequestForm.ItemDataGridView.Enabled = False
                            RequestForm.ItemDataGridView.AllowUserToAddRows = False
                            RequestForm.dgvItemID.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing

                            If AstatusID = 2 Or AuStatusID = 2 Or CLStatusID = 2 Or RequestForm.GetCurrentOManagerID > -1 Or RequestForm.GetCurrentFinanceID > -1 Then
                                RequestForm.SaveButton.Enabled = False
                                RequestForm.RequestTypeComboBox.Enabled = False
                            Else
                                RequestForm.SaveButton.Enabled = True
                                If LoginEmployeeID <> RByID Then RequestForm.RequestTypeComboBox.Enabled = False
                            End If

                            RequestForm.ItemDataGridView.BackgroundColor = Color.PeachPuff
                            RequestForm.DoctsRichTextBox.Enabled = False
                            RequestForm.PhotosGroupBox.Enabled = False
                            RequestForm.DeptComboBox.Enabled = False
                            RequestForm.CountyComboBox.Enabled = False
                            RequestForm.ReDateTimePicker.Enabled = False
                            RequestForm.RequiredByDateTimePicker.Enabled = False


                        End If

                    End If

                Case 4 'Operations

                    If AuStatusID <> 2 And Not CLStatusID = 2 And Not isIssued And LoginEmployeeID = RByID Then
                        isNewReq = True
                        Call EditRequest(MyID, isPOCreated, isIssued)

                    Else
                        Call EditRequest(MyID, isPOCreated, isIssued)
                        RequestForm.ItemDataGridView.Enabled = False
                        RequestForm.ItemDataGridView.AllowUserToAddRows = False
                        RequestForm.dgvItemID.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing
                        If CStatusID = 2 And Not AuStatusID = 2 And Not isIssued Then
                            RequestForm.SaveButton.Enabled = True
                        Else
                            RequestForm.SaveButton.Enabled = False

                        End If

                        'If CStatusID = 2 Or AuStatusID <> 2 Or isIssued = False Or RequestForm.GetCurrentHoUID > -1 Then
                        '    RequestForm.SaveButton.Enabled = True

                        'Else
                        '    RequestForm.SaveButton.Enabled = False

                        'End If


                        RequestForm.ItemDataGridView.BackgroundColor = Color.PeachPuff
                        RequestForm.DoctsRichTextBox.Enabled = False
                        RequestForm.PhotosGroupBox.Enabled = False
                        RequestForm.DeptComboBox.Enabled = False
                        RequestForm.CountyComboBox.Enabled = False
                        RequestForm.ReDateTimePicker.Enabled = False
                        RequestForm.RequiredByDateTimePicker.Enabled = False


                    End If
                Case 5 'Finance


                    ' If Not CLStatusID = 2 And Not isIssued Then
                    If Not AstatusID = 2 And Not CLStatusID = 2 And Not isIssued Then
                        If LoginEmployeeID = RByID Then
                            RequestForm.SaveButton.Enabled = True
                            Call EditRequest(MyID, isPOCreated, isIssued)
                        Else
                            Call EditRequest(MyID, isPOCreated, isIssued)
                            RequestForm.SaveButton.Enabled = False

                        End If


                    Else
                        Call EditRequest(MyID, isPOCreated, isIssued)
                        RequestForm.ItemDataGridView.Enabled = False
                        RequestForm.ItemDataGridView.AllowUserToAddRows = False
                        RequestForm.dgvItemID.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing
                        If AstatusID = 2 And Not CLStatusID = 2 And Not isIssued Then
                            RequestForm.SaveButton.Enabled = True
                        Else
                            RequestForm.SaveButton.Enabled = False

                        End If

                        RequestForm.ItemDataGridView.BackgroundColor = Color.PeachPuff
                        RequestForm.DoctsRichTextBox.Enabled = False
                        RequestForm.PhotosGroupBox.Enabled = False
                        RequestForm.DeptComboBox.Enabled = False
                        RequestForm.CountyComboBox.Enabled = False
                        RequestForm.ReDateTimePicker.Enabled = False
                        RequestForm.RequiredByDateTimePicker.Enabled = False


                    End If
                Case 6 'PI
                    If AuStatusID = 2 And Not isPOCreated And Not isIssued And LoginEmployeeID = RByID Then
                        Call EditRequest(MyID, isPOCreated, isIssued)
                    Else
                        Call EditRequest(MyID, isPOCreated, isIssued)
                        RequestForm.ItemDataGridView.Enabled = False
                        RequestForm.ItemDataGridView.AllowUserToAddRows = False
                        RequestForm.dgvItemID.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing
                        If AuStatusID = 2 And Not isPOCreated And Not isIssued Then
                            RequestForm.SaveButton.Enabled = True
                        Else
                            RequestForm.SaveButton.Enabled = False

                        End If
                        RequestForm.ItemDataGridView.BackgroundColor = Color.PeachPuff
                        RequestForm.DoctsRichTextBox.Enabled = False
                        RequestForm.PhotosGroupBox.Enabled = False
                        RequestForm.DeptComboBox.Enabled = False
                        RequestForm.CountyComboBox.Enabled = False
                        RequestForm.ReDateTimePicker.Enabled = False
                        RequestForm.RequiredByDateTimePicker.Enabled = False


                    End If

                Case 7 'Procure
                    If LoginEmployeeID = RByID Then ' he requested and not yet approved he can edit
                        If CStatusID = 1 And Not isIssued Then 'Let him Edit
                            Call EditRequest(MyID, isPOCreated, isIssued)


                        Else 'Already approved and he requested
                            Call EditRequest(MyID, isPOCreated, isIssued)
                            RequestForm.ItemDataGridView.Enabled = False
                            RequestForm.ItemDataGridView.AllowUserToAddRows = False
                            RequestForm.dgvItemID.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing
                            RequestForm.SaveButton.Enabled = False
                            RequestForm.ItemDataGridView.BackgroundColor = Color.PeachPuff
                            RequestForm.DoctsRichTextBox.Enabled = False
                            RequestForm.PhotosGroupBox.Enabled = False
                            RequestForm.DeptComboBox.Enabled = False
                            RequestForm.CountyComboBox.Enabled = False
                            RequestForm.ReDateTimePicker.Enabled = False
                            RequestForm.RequiredByDateTimePicker.Enabled = False

                        End If

                    Else ' He did not request it and hence he needs no  other thing 
                        Call EditRequest(MyID, isPOCreated, isIssued)
                        RequestForm.ItemDataGridView.Enabled = False
                        RequestForm.ItemDataGridView.AllowUserToAddRows = False
                        RequestForm.dgvItemID.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing
                        RequestForm.SaveButton.Enabled = False
                        RequestForm.ItemDataGridView.BackgroundColor = Color.PeachPuff
                        RequestForm.DoctsRichTextBox.Enabled = False
                        RequestForm.PhotosGroupBox.Enabled = False
                        RequestForm.DeptComboBox.Enabled = False
                        RequestForm.CountyComboBox.Enabled = False
                        RequestForm.ReDateTimePicker.Enabled = False
                        RequestForm.RequiredByDateTimePicker.Enabled = False
                    End If


                    'Call EditRequest(MyID, isPOCreated, isIssued)
                    'RequestForm.ItemDataGridView.Enabled = False
                    'RequestForm.ItemDataGridView.AllowUserToAddRows = False
                    'RequestForm.JournalPLDataGridView.Enabled = False
                    'RequestForm.JournalPLDataGridView.AllowUserToAddRows = False
                    'RequestForm.VehiclesDataGridView.Enabled = False
                    'RequestForm.VehiclesDataGridView.AllowUserToAddRows = False
                    'RequestForm.dgvItemID.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing
                    'RequestForm.BSButtonCol1.Visible = False
                    'RequestForm.VBSButtonCol1.Visible = False
                    'RequestForm.PLButtonCol.Visible = False
                    'RequestForm.PLButtonCol1.Visible = False
                    'RequestForm.dgvVItemsID.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing
                    'RequestForm.SaveButton.Enabled = False
                    'RequestForm.ItemDataGridView.BackgroundColor = Color.PeachPuff
                    'RequestForm.DoctsRichTextBox.Enabled = False
                    'RequestForm.PhotosGroupBox.Enabled = False
                    'RequestForm.DeptComboBox.Enabled = False
                    'RequestForm.CountyComboBox.Enabled = False
                    'RequestForm.ReDateTimePicker.Enabled = False
                    'RequestForm.RequiredByDateTimePicker.Enabled = False
                    'RequestForm.JournalPLDataGridView.BackgroundColor = Color.PeachPuff
                    'RequestForm.VehiclesDataGridView.BackgroundColor = Color.PeachPuff


                Case 8 'Store

                    If LoginEmployeeID = RByID Then ' he requested and not yet approved he can edit
                        If CStatusID = 1 And Not isIssued Then 'Let him Edit
                            Call EditRequest(MyID, isPOCreated, isIssued)

                        Else 'Already approved and he requested
                            Call EditRequest(MyID, isPOCreated, isIssued)
                            RequestForm.ItemDataGridView.Enabled = False
                            RequestForm.ItemDataGridView.AllowUserToAddRows = False
                            RequestForm.dgvItemID.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing
                            RequestForm.SaveButton.Enabled = False

                            RequestForm.ItemDataGridView.BackgroundColor = Color.PeachPuff
                            RequestForm.DoctsRichTextBox.Enabled = False
                            RequestForm.PhotosGroupBox.Enabled = False
                            RequestForm.DeptComboBox.Enabled = False
                            RequestForm.CountyComboBox.Enabled = False
                            RequestForm.ReDateTimePicker.Enabled = False
                            RequestForm.RequiredByDateTimePicker.Enabled = False



                        End If

                    Else ' He did not request it and hence he needs no  other thing 
                        Call EditRequest(MyID, isPOCreated, isIssued)
                        RequestForm.ItemDataGridView.Enabled = False
                        RequestForm.ItemDataGridView.AllowUserToAddRows = False
                        RequestForm.dgvItemID.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing
                        RequestForm.SaveButton.Enabled = False

                        RequestForm.ItemDataGridView.BackgroundColor = Color.PeachPuff
                        RequestForm.DoctsRichTextBox.Enabled = False
                        RequestForm.PhotosGroupBox.Enabled = False
                        RequestForm.DeptComboBox.Enabled = False
                        RequestForm.CountyComboBox.Enabled = False
                        RequestForm.ReDateTimePicker.Enabled = False
                        RequestForm.RequiredByDateTimePicker.Enabled = False




                    End If

                    'Call EditRequest(MyID, isPOCreated, isIssued)
                    'RequestForm.ItemDataGridView.Enabled = False
                    'RequestForm.ItemDataGridView.AllowUserToAddRows = False
                    'RequestForm.JournalPLDataGridView.Enabled = False
                    'RequestForm.JournalPLDataGridView.AllowUserToAddRows = False
                    'RequestForm.VehiclesDataGridView.Enabled = False
                    'RequestForm.VehiclesDataGridView.AllowUserToAddRows = False
                    'RequestForm.dgvItemID.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing
                    'RequestForm.BSButtonCol1.Visible = False
                    'RequestForm.VBSButtonCol1.Visible = False
                    'RequestForm.PLButtonCol.Visible = False
                    'RequestForm.PLButtonCol1.Visible = False
                    'RequestForm.dgvVItemsID.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing
                    'RequestForm.SaveButton.Enabled = False

                    'RequestForm.ItemDataGridView.BackgroundColor = Color.PeachPuff
                    'RequestForm.DoctsRichTextBox.Enabled = False
                    'RequestForm.PhotosGroupBox.Enabled = False
                    'RequestForm.DeptComboBox.Enabled = False
                    'RequestForm.CountyComboBox.Enabled = False
                    'RequestForm.ReDateTimePicker.Enabled = False
                    'RequestForm.RequiredByDateTimePicker.Enabled = False

                    'RequestForm.JournalPLDataGridView.BackgroundColor = Color.PeachPuff
                    'RequestForm.VehiclesDataGridView.BackgroundColor = Color.PeachPuff

                Case 9 'Transport

                    If LoginEmployeeID = RByID Then ' he requested and not yet approved he can edit
                        If CStatusID = 1 And Not isIssued Then 'Let him Edit
                            Call EditRequest(MyID, isPOCreated, isIssued)

                        Else 'Already approved and he requested

                            Call EditRequest(MyID, isPOCreated, isIssued)
                            RequestForm.ItemDataGridView.Enabled = False
                            RequestForm.ItemDataGridView.AllowUserToAddRows = False
                            RequestForm.dgvItemID.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing
                            RequestForm.SaveButton.Enabled = False
                            RequestForm.ItemDataGridView.BackgroundColor = Color.PeachPuff
                            RequestForm.DoctsRichTextBox.Enabled = False
                            RequestForm.PhotosGroupBox.Enabled = False
                            RequestForm.DeptComboBox.Enabled = False
                            RequestForm.CountyComboBox.Enabled = False
                            RequestForm.ReDateTimePicker.Enabled = False
                            RequestForm.RequiredByDateTimePicker.Enabled = False



                        End If

                    Else ' He did not request it and hence he needs no  other thing 

                        Call EditRequest(MyID, isPOCreated, isIssued)
                        RequestForm.ItemDataGridView.Enabled = False
                        RequestForm.ItemDataGridView.AllowUserToAddRows = False
                        RequestForm.dgvItemID.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing
                        RequestForm.SaveButton.Enabled = False
                        RequestForm.ItemDataGridView.BackgroundColor = Color.PeachPuff
                        RequestForm.DoctsRichTextBox.Enabled = False
                        RequestForm.PhotosGroupBox.Enabled = False
                        RequestForm.DeptComboBox.Enabled = False
                        RequestForm.CountyComboBox.Enabled = False
                        RequestForm.ReDateTimePicker.Enabled = False
                        RequestForm.RequiredByDateTimePicker.Enabled = False



                    End If


            End Select


        End If

    End Sub

    Private Sub LoadVehiclesPORequest(ByVal PORID As Integer)



    End Sub

    Private Sub LoadItemsPORequest(ByVal PORID As Integer, Optional ByVal isPO As Boolean = False)

        Me.ItemDataGridView.Rows.Clear()
        Dim allowsNewRws As Boolean = True

        If Me.ItemDataGridView.AllowUserToAddRows = False Then
            allowsNewRws = False
        End If
        'TODO: Filter the search by the Department of the Login User

        Dim NewCon As New OleDbConnection(GetConString)
        If NewCon.State = ConnectionState.Closed Then NewCon.Open()

        Dim RecAffected As Integer = 0
        Dim dr As OleDbDataReader
        If isPO Then
            Dim Rows As New OleDbCommand("SELECT * FROM POStore WHERE PIID =  " & PORID, NewCon)
            dr = Rows.ExecuteReader
        Else
            Dim Rows As New OleDbCommand("SELECT * FROM POStore WHERE Quantity > TotalIssued And PIID =  " & PORID, NewCon)
            dr = Rows.ExecuteReader

        End If

        If allowsNewRws = False Then Me.ItemDataGridView.AllowUserToAddRows = True

        Dim POStoreID As Integer = 0
        Dim ItemID As Integer = 0
        Dim CurrID As Integer = 1
        Dim Quantity As Double = 0.0
        Dim TotalQuantsDelvrd As Double = 0.0
        Dim QuantsNow As Double = 0.0
        Dim Rate As Double = 0.0
        Dim Desc As String = ""
        Dim UserID As Integer = 0
        Dim DateRequested As Date = Date.Today()
        Dim DateRequired As Date = Date.Today()
        Dim BSProjectID As Integer = 0
        Dim BSGrantID As Integer = 0
        Dim BSLevel As Integer = 0
        Dim EmpID As Integer = 0
        Dim TotalAmt As Double = 0.0
        Dim LUpdated As Date = Date.Today
        Dim isIssued As Boolean = False


        Do While dr.Read()

            POStoreID = 0
            ItemID = 0
            CurrID = 1
            Quantity = 0.0
            TotalQuantsDelvrd = 0.0
            Rate = 0.0
            Desc = ""
            UserID = 0
            DateRequested = Date.Today()
            DateRequired = Date.Today()
            BSProjectID = 0
            BSGrantID = 0
            BSLevel = 0
            EmpID = 0
            TotalAmt = 0
            LUpdated = Date.Today()
            isIssued = False

            If Not dr("POStoreID") Is DBNull.Value Then POStoreID = dr("POStoreID")
            If Not dr("ItemID") Is DBNull.Value Then ItemID = dr("ItemID")
            If Not dr("CurrencyID") Is DBNull.Value Then CurrID = dr("CurrencyID")
            If Not dr("Quantity") Is DBNull.Value Then Quantity = dr("Quantity")
            If Not dr("Rate") Is DBNull.Value Then Rate = dr("Rate")
            If Not dr("Description") Is DBNull.Value Then Desc = dr("Description")
            If Not dr("UserID") Is DBNull.Value Then UserID = dr("UserID")
            If Not dr("DateRequested") Is DBNull.Value Then DateRequested = dr("DateRequested")
            If Not dr("DateRequired") Is DBNull.Value Then DateRequired = dr("DateRequired")
            If Not dr("ProjectID") Is DBNull.Value Then BSProjectID = dr("ProjectID")
            If Not dr("GrantID") Is DBNull.Value Then BSGrantID = dr("GrantID")
            If Not dr("Level") Is DBNull.Value Then BSLevel = dr("Level")
            If Not dr("EmployeeID") Is DBNull.Value Then EmpID = dr("EmployeeID")
            If Not dr("TotalAmt") Is DBNull.Value Then TotalAmt = dr("TotalAmt")
            If Not dr("TotalIssued") Is DBNull.Value Then TotalQuantsDelvrd = dr("TotalIssued")
            If Not dr("LastUpdated") Is DBNull.Value Then LUpdated = dr("LastUpdated")

            'Get the Item Details
            'Get the Status Of The respective Depts
            'Get the Projects Names

            Me.ItemDataGridView.Rows.Add()
            Dim newRw As Integer = Me.ItemDataGridView.NewRowIndex - 1
            Me.ItemDataGridView(Me.dgvPOStoreID.DisplayIndex, newRw).Value = POStoreID
            Me.ItemDataGridView(Me.dgvItemID.DisplayIndex, newRw).Value = ItemID
            Me.ItemDataGridView(Me.dgvCurrencyID.DisplayIndex, newRw).Value = CurrID
            Me.ItemDataGridView(Me.dgridQuantity.DisplayIndex, newRw).Value = Quantity
            Me.ItemDataGridView(Me.dgridPurchaseCost.DisplayIndex, newRw).Value = Rate
            Me.ItemDataGridView(Me.dgridPurchaseDesc.DisplayIndex, newRw).Value = Desc
            Me.ItemDataGridView(Me.DialogJournalBSDataGridNodeLevel.DisplayIndex, newRw).Value = BSLevel
            Me.ItemDataGridView(Me.dgvItemtype.DisplayIndex, newRw).Value = GetItemType(ItemID)
            Me.ItemDataGridView(Me.dgvTotal.DisplayIndex, newRw).Value = TotalAmt
            Me.ItemDataGridView(Me.dgvInqID.DisplayIndex, newRw).Value = PORID
            Me.ItemDataGridView(Me.dgvQuanRequested.DisplayIndex, newRw).Value = Quantity
            Me.ItemDataGridView(Me.dgvEmpID.DisplayIndex, newRw).Value = EmpID
            Me.ItemDataGridView(Me.dgvQuantsIssued.DisplayIndex, newRw).Value = TotalQuantsDelvrd

            custID = EmpID
            Me.TextBox1.Text = EmpID
            'Get either the Project/Activity
            AcLevel = BSLevel

            If BSLevel > 1 Then 'Activity/BudgetLines
                Me.ItemDataGridView(Me.DialogJournalBSDataGridProjectID.DisplayIndex, newRw).Value = BSProjectID
                Me.ItemDataGridView(Me.DialogJournalBSDataGridProject.DisplayIndex, newRw).Value = MySelectedName(BSProjectID, 1)
                Me.ItemDataGridView(Me.dgvActivity.DisplayIndex, newRw).Value = MySelectedName(BSGrantID, BSLevel)
                Me.ItemDataGridView(Me.dgvActID.DisplayIndex, newRw).Value = BSGrantID

                AcProjID = BSGrantID

            Else 'Project
                Me.ItemDataGridView(Me.DialogJournalBSDataGridProjectID.DisplayIndex, newRw).Value = BSProjectID
                Me.ItemDataGridView(Me.DialogJournalBSDataGridProject.DisplayIndex, newRw).Value = MySelectedName(BSProjectID, 1)
                Me.ItemDataGridView(Me.dgvActivity.DisplayIndex, newRw).Value = "-No Activity-"
                Me.ItemDataGridView(Me.dgvActID.DisplayIndex, newRw).Value = 0

                AcProjID = BSProjectID

            End If

            Call GetStockQuans(ItemID)

            Me.ItemDataGridView(Me.dgvStockInHand.DisplayIndex, newRw).Value = StockInHand

            StockInHand = 0.0
            StockInTransIn = 0.0


        Loop

        If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()
        If NewCon.State = ConnectionState.Open Then NewCon.Close()

        If allowsNewRws = False Then Me.ItemDataGridView.AllowUserToAddRows = False

    End Sub

    Private Sub LoadServicesPORequest(ByVal PORID As Integer)



    End Sub

    Dim StockInHand As Double = 0.0
    Dim StockInTransIn As Double = 0.0
    Dim StockInTransOut As Double = 0.0

    Public Sub GetStockQuans(ByVal MyID As Integer)

        'Sum the Stock Quantities from the Stock Table
        'Me.StockTableAdapter.Fill(Me.MyDataSet.Stock)
        'Dim StockRow As MainDataSet.StockRow
        'Dim StockArray As Array = Me.MyDataSet.Tables("Stock").Select("ItemID = " & MyID)

        'For Each StockRow In StockArray
        '    If StockRow.TransTypeID = 2 Or StockRow.TransTypeID = 6 Or StockRow.TransTypeID = 14 Or StockRow.TransTypeID = 16 Then
        '        If StockRow.StockStatus = 1 Then 'Stock in Hand
        '            StockInHand += StockRow.StockBal
        '        Else
        '            StockInTransIn += StockRow.StockBal
        '        End If
        '    End If

        '    If StockRow.TransTypeID = 1 Or StockRow.TransTypeID = 8 Or StockRow.TransTypeID = 13 Then
        '        If StockRow.StockStatus = 3 Then 'Stock in Transit (Out)
        '            StockInTransOut += StockRow.Quantity
        '        End If
        '    End If

        'Next
        StockInHand = 99
    End Sub

    Private Function MySelectedName(ByVal MyID As Integer, ByVal MyLevel As Integer) As String

        Dim myName As String = "General"
        'Dim PActivityID As Integer = 0
        'Dim NewCon As New OleDbConnection(GetConString)
        'If NewCon.State = ConnectionState.Closed Then NewCon.Open()
        'Dim dr As OleDbDataReader
        'Dim rows As New OleDbCommand
        'Dim myStr As String = ""

        'If MyLevel = 0 Then MyLevel = 1
        'Select Case MyLevel
        '    Case 1 'Projects
        '        myStr = "SELECT ProjectName AS SelName FROM Projects WHERE ProjectID = " & MyID
        '    Case 2 'Activity
        '        ' myStr = "SELECT Memo AS SelName FROM Journal WHERE ActivityID = " & MyID
        '        myStr = "SELECT Activity AS SelName FROM Activity WHERE ActivityID = " & MyID
        '        PActivityID = myParentActivityID(MyID)

        '    Case 3 'CostLine
        '        'myStr = "SELECT BudgetLine AS SelName FROM ActPosting WHERE ActPostID = " & MyID
        '        myStr = "SELECT Description AS SelName FROM Activity WHERE ParentActivityID > 0 And ActivityID = " & MyID

        'End Select

        'rows.CommandText = myStr
        'rows.Connection = NewCon
        'dr = rows.ExecuteReader()
        'Do While dr.Read()
        '    If Not dr("SelName") Is DBNull.Value Then myName = dr("SelName")
        '    Exit Do
        'Loop
        'If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()
        'If NewCon.State = ConnectionState.Open Then NewCon.Close()

        Return myName

    End Function

    Private Function myParentActivityID(ByVal myID As Integer) As Integer

        'Get the ParentActivityID

        Dim ParentActivityID As Integer = 1
        'If myID > 0 Then
        '    Me.ActivityTableAdapter.Fill(Me.MyDataSet.Activity)
        '    Dim MyCustRow As MainDataSet.ActivityRow
        '    Dim MyCustArray As Array = Me.MyDataSet.Tables("Activity").Select("ParentActivityID =" & myID)
        '    For Each MyCustRow In MyCustArray
        '        ParentActivityID = MyCustRow.ParentActivityID
        '        myID = MyCustRow.ActivityID
        '        Exit For
        '    Next

        'End If
        Return ParentActivityID

    End Function

    Private Sub RequestsList_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown
        FrmShown = True
        Call GridColor()
        Call Naming()
    End Sub

    Private Sub IssueVehicle()



        Me.Close()

    End Sub

    Private Function ValidateGrid()

        Dim Valid As Boolean = True
        Dim RwCount As Integer = ItemDataGridView.RowCount
        Dim i As Integer = 0

        If RwCount = 0 Then
            Valid = False
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "No Items listed"
            Return Valid
            Exit Function
        End If

        Do While i < RwCount

            If Me.ItemDataGridView(Me.dgridQuantity.DisplayIndex, i).Value Is Nothing Then
                Valid = False
                System.Console.Beep()
                MainMDI.StatusLabel.Text = "No item selected: Row (" & i + 1 & ")"
                Return Valid
                Exit Function

            End If

            If LoginGroupID = 8 Then 'Stores man "itemsvalidation 
                If Me.ItemDataGridView(Me.IdgvSelect.DisplayIndex, i).Value = True Then
                    If Me.ItemDataGridView(Me.dgridQuantity.DisplayIndex, i).Value = 0 Then
                        If Me.ItemDataGridView(Me.dgvItemtype.DisplayIndex, i).Value <> 1 Then
                            Valid = False
                            System.Console.Beep()
                            MainMDI.StatusLabel.Text = "Check Item Quantity in Items list (Row No: " & i + 1 & ") ...!"
                            Return Valid
                            Exit Function
                        End If
                    End If
                End If
            End If


            i += 1
        Loop

        Return Valid

    End Function


    Private Sub StockCheck()

        Dim rowCount As Integer

        If _TransType = 31 Or _TransType = 13 Then
            rowCount = Me.ItemDataGridView.RowCount
        Else
            rowCount = Me.ItemDataGridView.RowCount
        End If


        Dim i As Integer = 0
        Try
            Do While i < rowCount


                Dim ItemType As Integer = 0

                'get the selected item id
                If Not Me.ItemDataGridView(Me.dgvItemID.DisplayIndex, i).Value Is DBNull.Value Then

                    If Me.ItemDataGridView(Me.dgvItemID.DisplayIndex, i).Value >= 1 Then

                        Dim ItmID = Me.ItemDataGridView(Me.dgvItemID.DisplayIndex, i).Value
                        If Me.ItemDataGridView(Me.dgridQuantity.DisplayIndex, i).Value Is DBNull.Value Then
                            Me.ItemDataGridView(Me.dgridQuantity.DisplayIndex, i).Value = 0.0
                        ElseIf Me.ItemDataGridView(Me.dgridQuantity.DisplayIndex, i).Value Is Nothing Then
                            Me.ItemDataGridView(Me.dgridQuantity.DisplayIndex, i).Value = 0.0
                        End If
                        Dim ItmQuantity As Double = Me.ItemDataGridView(Me.dgridQuantity.DisplayIndex, i).Value

                        'Get the item Valuation Method
                        If Con.State = ConnectionState.Closed Then Con.Open()
                        Dim dr As OleDbDataReader
                        Dim rows As New OleDbCommand

                        Dim Str As String = "SELECT ItemTypeID, ValuationID FROM Items WHERE ItemID = " & ItmID
                        rows.CommandText = Str
                        rows.Connection = Con
                        dr = rows.ExecuteReader()
                        Dim myValuation As Integer = 0
                        Do While dr.Read()
                            If Not dr("ItemTypeID") Is DBNull.Value Then ItemType = dr("ItemTypeID")
                            If Not dr("ValuationID") Is DBNull.Value Then myValuation = dr("ValuationID")
                            Exit Do
                        Loop
                        If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()



                        If Con.State = ConnectionState.Closed Then Con.Open()
                        If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()
                        Str = "SELECT StockBal FROM Stock WHERE ItemID = " & ItmID & " And StockBal > 0 And StockStatus = 1 And TransTypeID IN (2, 6, 14, 16)"
                        rows.CommandText = Str
                        rows.Connection = Con
                        dr = rows.ExecuteReader()
                        Dim StkBal As Double = 0
                        Do While dr.Read()
                            If Not dr("StockBal") Is DBNull.Value Then StkBal += dr("StockBal")
                        Loop
                        If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()

                        If ItmQuantity > StkBal And ItemType <> 1 Then 'Access stock
                            System.Console.Beep()
                            MainMDI.StatusLabel.Text = "Items On-Stock(" & StkBal & ") is less than the quantity required"
                            Me.ItemDataGridView(Me.dgridQuantity.DisplayIndex, i).Value = StkBal

                        End If
                    End If

                End If
                i += 1

            Loop

        Catch ex As Exception
            MessageBox.Show("Problem Occurred" & ex.ToString(), "Error")
        End Try

    End Sub


    'Private Sub CreateMPESABill()

    '    suppID = 9355 'MPESASUPPLIER

    '    tAmt = Me.TotalAmtTextBox.Text
    '    isJust = Me.TestRichTextBox.Text
    '    isDocs = ""
    '    jNo = "PI "
    '    ttpID = 4
    '    tblID = 2 'Supplier
    '    actID = 21 'Account Payable

    '    nameID = suppID
    '    address = ""

    '    tblName = "Supplier"

    '    cusMsg = isJust
    '    memo = cusMsg
    '    desc = memo
    '    amtdue = tAmt

    '    paid = False
    '    dtd = Me.DatedDateTimePicker.Value.Date
    '    active = True

    '    If Curr <> 1 Then isForeign = True Else isForeign = False
    '    FCurrencyID = CoHomeCurrID
    '    ExRate = 1

    '    Curr = Curr
    '    ExchRate = ExRate

    '    FCurrencyID = Curr
    '    ProjectID = 1
    '    GrantID = 0
    '    LevelID = 1
    '    Dim MyGUID As String = UCase(System.Guid.NewGuid().ToString())
    '    chqNo = Me.PONumberTextBox.Text 'Request Naumber
    '    PONo = chqNo
    '    Dim DateDue As Date = Me.DateDueDateTimePicker.Value.Date

    '    'Use the FYClose field as a sign of MPESA Bills
    '    'If Yes then MPESA Bills
    '    FYclose = True
    '    custID = 0
    '    posted = 1
    '    memo = "MPESA Payments Invoice/Bill"
    '    cusMsg = memo
    '    depToID = 0

    '    Call SaveJournal(isNew, 0, dtd.Date, DateDue, jNo, PONo, chqNo, ttpID, actID, undepGp, depTo, depToID, 1, tAmt, suppID, custID, tenID, lldID, 0, amtpd, bal, tAmt, credits, 0.0, pymt, nameID, tblID, tblName, clsID, pymthID, address, memo, cusMsg, billRcd, billed, credit, incVAT, toPrint, unDep, delvd, paid, void, refund, refunded, reconciled, opening, posted, active, FYclose, 1, ConvJID, Conv, ExchRate, Curr, isForeign, 0, ProjectID, LevelID, GrantID, 0, 0, 0, "", 0.0, 0.0, MyGUID, 0, isDocs)

    '    myJID = GetMyTablePK_GUID("MyGUID", MyGUID, "JournalID", "Journal")
    '    jNo = TransactionSerialGen(myJID, 4)


    '    jBSID = 0
    '    jPLID = 0
    '    InvNo = jNo

    '    'Post BS LinePosting
    '    'Post PL Line line
    '    Dim RwCount As Integer = ItemDataGridView.RowCount
    '    Dim i As Integer = 0

    '    Do While i < RwCount

    '        If Me.ItemDataGridView(Me.IdgvSelect.DisplayIndex, i).Value = True Then

    '            Dim ItemID As Integer = Me.ItemDataGridView(Me.dgvItemID.DisplayIndex, i).Value
    '            taxAmt = 0.0
    '            taxID = 1
    '            Dim PORegID As Integer = Me.ItemDataGridView(Me.dgvInqID.DisplayIndex, i).Value
    '            Dim PassedStoreID As Integer = Me.ItemDataGridView(Me.dgvPOStoreID.DisplayIndex, i).Value
    '            Dim Quantity As Double = Me.ItemDataGridView(Me.dgridQuantity.DisplayIndex, i).Value
    '            Dim Cost As Double = Me.ItemDataGridView(Me.dgridPurchaseCost.DisplayIndex, i).Value
    '            Dim TaxableAmt As Double = Me.ItemDataGridView(Me.dgvTotal.DisplayIndex, i).Value
    '            Dim TxAmt As Double = 0.0
    '            taxID = 1
    '            'Get the Projects/Grants/Etsc
    '            GrantID = 0
    '            LevelID = Me.ItemDataGridView(Me.DialogJournalBSDataGridNodeLevel.DisplayIndex, i).Value
    '            ProjectID = Me.ItemDataGridView(Me.DialogJournalBSDataGridProjectID.DisplayIndex, i).Value
    '            GrantID = Me.ItemDataGridView(Me.dgvActID.DisplayIndex, i).Value
    '            If LevelID = 0 Then LevelID = 1
    '            taxAmt = TxAmt
    '            desc = Me.ItemDataGridView(Me.dgridPurchaseDesc.DisplayIndex, i).Value
    '            amt = TaxableAmt '(Quantity * Cost)

    '            'Call the Update Procedure
    '            Call UpdatePODone(PORegID)

    '            Dim ItmTypID As Integer = 0
    '            Dim StockInHID As Integer = 0
    '            Dim StockInTrsID As Integer = 0
    '            Dim COGSID As Integer = 0
    '            Dim IncomeAcID As Integer = 0
    '            Dim AssetAcID As Integer = 0
    '            Dim MyItemName As String = ""

    '            Dim NewCon As New OleDbConnection(GetConString)
    '            If NewCon.State = ConnectionState.Closed Then NewCon.Open()
    '            Dim dr As OleDbDataReader
    '            Dim Rows As New OleDbCommand
    '            Dim str As String = "SELECT * FROM Items WHERE ItemID = " & ItemID
    '            Rows.CommandText = str
    '            Rows.Connection = NewCon
    '            dr = Rows.ExecuteReader()

    '            Do While dr.Read()
    '                If Not dr("ItemTypeID") Is DBNull.Value Then ItmTypID = dr("ItemTypeID")
    '                If Not dr("StockInHandID") Is DBNull.Value Then StockInHID = dr("StockInHandID")
    '                If Not dr("StockInTransID") Is DBNull.Value Then StockInTrsID = dr("StockInTransID")
    '                If Not dr("COGSAcID") Is DBNull.Value Then COGSID = dr("COGSAcID")
    '                If Not dr("IncAcID") Is DBNull.Value Then IncomeAcID = dr("IncAcID")
    '                If Not dr("AssetAcID") Is DBNull.Value Then AssetAcID = dr("AssetAcID")
    '                If Not dr("ItemName") Is DBNull.Value Then MyItemName = dr("ItemName")
    '                If Not dr("CurrencyID") Is DBNull.Value Then Curr = dr("CurrencyID")
    '                If Not dr("fxRate") Is DBNull.Value Then ExchRate = dr("fxRate")
    '                If Curr = 1 Then isForeign = False Else isForeign = True

    '                Exit Do
    '            Loop
    '            If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()
    '            If NewCon.State = ConnectionState.Open Then NewCon.Close()


    '            'POST THE PLS
    '            'Post Account Payable
    '            desc = "MPESA Payments Invoce/Bill"
    '            Call SaveActPosting(isNew, myJID, desc, 0, jBSID, jPLID, jNo, dtd, ttpID, actID, 2, amt, posted, FYclose, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr, 0, 1, ProjectID, LevelID, GrantID)


    '            '7: Salary Expense account
    '            'Save Details
    '            If ItmTypID = 1 Then 'Services (To be Confirmed

    '                'Save Details
    '                Dim tGUID As String = UCase(System.Guid.NewGuid().ToString())
    '                SaveJournalBS(isNew, 0, myJID, ItemID, desc, Quantity, Cost, 0, taxID, taxAmt, AssetAcID, 1, 1, ttpID, False, ExchRate, Curr, isForeign, "", tGUID, ProjectID, GrantID, LevelID, Date.Today(), 0)

    '            ElseIf ItmTypID = 2 Then 'Stock Items

    '                'Save Details
    '                Dim tGUID As String = UCase(System.Guid.NewGuid().ToString())
    '                SaveJournalBS(isNew, 0, myJID, ItemID, desc, Quantity, Cost, 0, taxID, taxAmt, AssetAcID, 1, 1, ttpID, False, ExchRate, Curr, isForeign, "", tGUID, ProjectID, GrantID, LevelID, Date.Today(), 0)

    '            ElseIf ItmTypID = 3 Then 'Non-Stock Items (Company Assets)

    '                Dim tGUID As String = UCase(System.Guid.NewGuid().ToString())
    '                SaveJournalBS(isNew, 0, myJID, ItemID, desc, Quantity, Cost, 0, taxID, taxAmt, AssetAcID, 1, 1, ttpID, False, ExchRate, Curr, isForeign, "", tGUID, ProjectID, GrantID, LevelID, Date.Today(), 0)

    '            End If

    '            jBSID = GetMyTableNewID("JournalBSID", "JournalBS")

    '            'Post Details
    '            ''Posted Travel ActID to cater for the MPESA
    '            Call SaveActPosting(isNew, myJID, desc, 0, jBSID, jPLID, jNo, dtd, ttpID, 35, 1, amt, posted, FYclose, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr, 0, 1, ProjectID, LevelID, GrantID)

    '        End If

    '        i += 1
    '    Loop

    '    'Approve procedure
    '    If myJID > 0 Then 'Update the Journals

    '        Dim NewCons1 As New OleDbConnection(GetConString)
    '        If NewCons1.State = ConnectionState.Closed Then NewCons1.Open()
    '        Dim AcProws1 As New OleDbCommand
    '        Dim AcPstr1 As String = "UPDATE Journal SET Approved = " & 1 & " WHERE JournalID = " & myJID
    '        AcProws1.CommandText = AcPstr1
    '        AcProws1.Connection = NewCons1
    '        AcProws1.ExecuteNonQuery()
    '        If NewCons1.State = ConnectionState.Open Then NewCons1.Close()

    '        'Update the Table
    '        Dim NewCons As New OleDbConnection(GetConString)
    '        If NewCons.State = ConnectionState.Closed Then NewCons.Open()
    '        Dim AcProws As New OleDbCommand
    '        Dim AcPstr As String = "UPDATE ActPosting SET Approved = " & 1 & " WHERE JournalID = " & myJID
    '        AcProws.CommandText = AcPstr
    '        AcProws.Connection = NewCons
    '        Dim k As Integer = AcProws.ExecuteNonQuery()
    '        If NewCons.State = ConnectionState.Open Then NewCons.Close()
    '    End If

    '    'plposting
    '    If Con.State = ConnectionState.Open Then Con.Close()

    '    'Send the Email Here

    'End Sub

    Private Sub CreatePInquiry()
        'Post BS LinePosting
        'Post PL Line line
        Dim RwCount As Integer = ItemDataGridView.RowCount
        Dim i As Integer = 0

        Do While i < RwCount

            If Me.ItemDataGridView(Me.IdgvSelect.DisplayIndex, i).Value = True Then

                Dim ItemID As Integer = Me.ItemDataGridView(Me.dgvItemID.DisplayIndex, i).Value
                taxAmt = 0.0
                taxID = 1
                Dim PORegID As Integer = Me.ItemDataGridView(Me.dgvInqID.DisplayIndex, i).Value
                Dim PassedStoreID As Integer = Me.ItemDataGridView(Me.dgvPOStoreID.DisplayIndex, i).Value
                Dim Quantity As Double = Me.ItemDataGridView(Me.dgridQuantity.DisplayIndex, i).Value
                Dim Cost As Double = Me.ItemDataGridView(Me.dgridPurchaseCost.DisplayIndex, i).Value
                Dim TaxableAmt As Double = Me.ItemDataGridView(Me.dgvTotal.DisplayIndex, i).Value
                Dim TxAmt As Double = 0.0
                taxID = 1
                'Get the Projects/Grants/Etsc
                GrantID = 0
                LevelID = Me.ItemDataGridView(Me.DialogJournalBSDataGridNodeLevel.DisplayIndex, i).Value
                ProjectID = Me.ItemDataGridView(Me.DialogJournalBSDataGridProjectID.DisplayIndex, i).Value
                GrantID = Me.ItemDataGridView(Me.dgvActID.DisplayIndex, i).Value
                If LevelID = 0 Then LevelID = 1
                taxAmt = TxAmt
                desc = Me.ItemDataGridView(Me.dgridPurchaseDesc.DisplayIndex, i).Value
                amt = TaxableAmt '(Quantity * Cost)

                'Updaate requests/PO Dones
                If Quantity > 0 Then
                    Dim NewCon5 As New OleDbConnection(GetConString)
                    If NewCon5.State = ConnectionState.Closed Then NewCon5.Open()
                    Dim sRows As New OleDbCommand("UPDATE POStore SET TotalIssued = " & Quantity & _
                                                  " WHERE (POStoreID = " & PassedStoreID & ")", NewCon5)
                    sRows.ExecuteNonQuery()
                    sRows.Dispose()
                    If NewCon5.State = ConnectionState.Open Then NewCon5.Close()
                End If

                'Call the Update Procedure
                Call UpdatePODone(PORegID)


            End If

            i += 1
        Loop

        i = 0

        'plposting
        If Con.State = ConnectionState.Open Then Con.Close()

        'Send the Email Here
    End Sub

    'Private Sub IssueStock(ByVal myAmount As Double, ByVal QuanReq As Double)

    '    jNo = "SII "
    '    ttpID = 13
    '    tblID = 2 'Employee
    '    actID = 21 'AP 
    '    tAmt = myAmount
    '    depToID = ProjectAcID

    '    suppID = Me.TextBox1.Text
    '    nameID = suppID
    '    custID = 0
    '    address = ""
    '    desc = "Stock Issuance"
    '    memo = desc
    '    tblName = "Employee"
    '    cusMsg = "Stock Issuance"

    '    amtdue = 0

    '    paid = False
    '    dtd = Date.Today()
    '    active = True


    '    FCurrencyID = CoHomeCurrID
    '    ExRate = 1.0
    '    Curr = FCurrencyID
    '    ExchRate = ExRate
    '    posted = True

    '    Dim MyGUID As String = UCase(System.Guid.NewGuid().ToString())
    '    Call SaveJournal(isNew, 0, dtd.Date, dtd.Date, jNo, PONo, chqNo, ttpID, actID, undepGp, depTo, depToID, 1, tAmt, suppID, custID, tenID, lldID, 0, amtpd, bal, amtdue, credits, 0.0, pymt, nameID, tblID, tblName, clsID, pymthID, address, memo, cusMsg, billRcd, billed, credit, incVAT, toPrint, unDep, delvd, paid, void, refund, refunded, reconciled, opening, posted, active, FYclose, 1, ConvJID, Conv, ExchRate, Curr, isForeign, 0, 1, 1, 0, 0, 0, 0, "", 0, QuanReq, MyGUID)


    '    myJID = GetMyTablePK_GUID("MyGUID", MyGUID, "JournalID", "Journal")
    '    jNo = TransactionSerialGen(myJID, 13)
    '    jBSID = 0
    '    jPLID = 0
    '    InvNo = jNo


    '    Dim i As Integer = 0
    '    Dim RwCount As Integer = Me.ItemDataGridView.RowCount
    '    Dim PassedPORegID As Integer = 0

    '    Do While i < RwCount

    '        If Me.ItemDataGridView(Me.IdgvSelect.DisplayIndex, i).Value = True Then

    '            PassedPORegID = Me.ItemDataGridView(Me.dgvInqID.DisplayIndex, i).Value
    '            Dim PassedStoreID As Integer = Me.ItemDataGridView(Me.dgvPOStoreID.DisplayIndex, i).Value
    '            Dim ItemID As Integer = Me.ItemDataGridView(Me.dgvItemID.DisplayIndex, i).Value
    '            Dim Cost As Double = Me.ItemDataGridView(Me.dgridPurchaseCost.DisplayIndex, i).Value
    '            Dim Amt As Double = Me.ItemDataGridView(Me.dgvTotal.DisplayIndex, i).Value
    '            Dim Quantity As Double = Me.ItemDataGridView(Me.dgvReceive.DisplayIndex, i).Value
    '            Dim QuanDelivered As Double = Me.ItemDataGridView(Me.dgvQuantsIssued.DisplayIndex, i).Value
    '            desc = Me.ItemDataGridView(Me.dgridPurchaseDesc.DisplayIndex, i).Value
    '            Dim myNowQuan As Double = Quantity
    '            Dim MainAmt As Double = Quantity * Cost
    '            Dim Qdelvd As Double = 0.0
    '            Dim myGrantID As Integer = 0
    '            Dim myLevelID As Integer = 0
    '            Dim myProjectID As Integer = 0
    '            Dim TaxAmt As Double = 0.0
    '            'Updaate requests
    '            If Quantity > 0 Then
    '                Qdelvd = QuanDelivered + Quantity
    '                Dim NewCon As New OleDbConnection(GetConString)
    '                If NewCon.State = ConnectionState.Closed Then NewCon.Open()
    '                Dim sRows As New OleDbCommand("UPDATE POStore SET TotalIssued = " & Qdelvd & ", QuantityIssued = " & myNowQuan & ", CurrencyID = " & 1 & ", TotalAmt = " & MainAmt & ", Description = '" & desc & _
    '                                              "' WHERE (POStoreID = " & PassedStoreID & ")", NewCon)
    '                sRows.ExecuteNonQuery()
    '                sRows.Dispose()
    '                If NewCon.State = ConnectionState.Open Then NewCon.Close()

    '            End If


    '            'Added Fields Here
    '            myGrantID = 0
    '            myLevelID = Me.ItemDataGridView(Me.DialogJournalBSDataGridNodeLevel.DisplayIndex, i).Value
    '            myProjectID = Me.ItemDataGridView(Me.DialogJournalBSDataGridProjectID.DisplayIndex, i).Value
    '            myGrantID = Me.ItemDataGridView(Me.dgvActID.DisplayIndex, i).Value

    '            taxID = 1
    '            TaxAmt = 0.0

    '            ProjectAcID = ProjectsAccID(myGrantID)

    '            If ProjectAcID <= 0 Then ProjectAcID = 59

    '            Dim ItmTypID As Integer = 0
    '            Dim StockInHID As Integer = 0
    '            Dim StockInTrsID As Integer = 0
    '            Dim COGSID As Integer = 0
    '            Dim IncomeAcID As Integer = 0
    '            Dim AssetAcID As Integer = 0
    '            Dim MyItemName As String = ""

    '            Dim NewCon1 As New OleDbConnection(GetConString)
    '            If NewCon1.State = ConnectionState.Closed Then NewCon1.Open()
    '            Dim dr As OleDbDataReader
    '            Dim Rows As New OleDbCommand
    '            Dim str As String = "SELECT * FROM Items WHERE ItemID = " & ItemID
    '            Rows.CommandText = str
    '            Rows.Connection = NewCon1
    '            dr = Rows.ExecuteReader()

    '            Do While dr.Read()
    '                If Not dr("ItemTypeID") Is DBNull.Value Then ItmTypID = dr("ItemTypeID")
    '                If Not dr("StockInHandID") Is DBNull.Value Then StockInHID = dr("StockInHandID")
    '                If Not dr("StockInTransID") Is DBNull.Value Then StockInTrsID = dr("StockInTransID")
    '                If Not dr("COGSAcID") Is DBNull.Value Then COGSID = dr("COGSAcID")
    '                If Not dr("IncAcID") Is DBNull.Value Then IncomeAcID = dr("IncAcID")
    '                If Not dr("AssetAcID") Is DBNull.Value Then AssetAcID = dr("AssetAcID")
    '                If Not dr("ItemName") Is DBNull.Value Then MyItemName = dr("ItemName")

    '                'Added
    '                If Not dr("CurrencyID") Is DBNull.Value Then Curr = dr("CurrencyID")
    '                If Not dr("fxRate") Is DBNull.Value Then ExchRate = dr("fxRate")
    '                If Curr = 1 Then isForeign = False Else isForeign = True

    '                Exit Do
    '            Loop

    '            If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()
    '            If NewCon1.State = ConnectionState.Open Then NewCon1.Close()

    '            'Save Details
    '            Dim tGUID As String = UCase(System.Guid.NewGuid().ToString())
    '            If ItmTypID = 2 Then IncomeAcID = ProjectAcID Else IncomeAcID = 56

    '            SaveJournalBS(isNew, 0, myJID, ItemID, desc, Quantity, Cost, Amt, taxID, TaxAmt, IncomeAcID, 1, 1, ttpID, 0, ExchRate, Curr, isForeign, "", tGUID, myProjectID, myGrantID, myLevelID, Date.Today(), 0)

    '            jBSID = GetMyTablePK_GUID("MyGUID", tGUID, "JournalBSID", "JournalBS")

    '            If ItmTypID = 1 Or ItmTypID = 4 Then 'Services or Other Charge
    '                'Post Details
    '                Call SaveActPosting(isNew, myJID, desc, 0, jBSID, jPLID, jNo, dtd, ttpID, IncomeAcID, 2, Amt, posted, FYclose, nameID, tblID, tblName, LoginStaffID, reconciled, ExchRate, Curr, 0, 1, myProjectID, myLevelID, myGrantID)

    '            ElseIf ItmTypID = 2 Then 'Stock Items

    '            End If

    '            Call ItemsValuation(ItemID, Quantity, Cost, 13, isNew, jBSID, dtd, myJID, 0, jBSID, 0, desc, jNo, Date.Today(), 13, nameID, tblID, tblName, Curr, , myProjectID, myGrantID, myLevelID, 0, ProjectAcID)

    '        End If 'Just selected Items
    '        i += 1
    '    Loop

    '    'Update the Tables respective
    '    If myJID > 0 Then 'Update the Journals

    '        Dim NewCons1 As New OleDbConnection(GetConString)
    '        If NewCons1.State = ConnectionState.Closed Then NewCons1.Open()
    '        Dim AcProws1 As New OleDbCommand
    '        Dim AcPstr1 As String = "UPDATE Journal SET Approved = " & 1 & " WHERE JournalID = " & myJID
    '        AcProws1.CommandText = AcPstr1
    '        AcProws1.Connection = NewCons1
    '        AcProws1.ExecuteNonQuery()
    '        If NewCons1.State = ConnectionState.Open Then NewCons1.Close()

    '        'Update the Table
    '        Dim NewCons As New OleDbConnection(GetConString)
    '        If NewCons.State = ConnectionState.Closed Then NewCons.Open()
    '        Dim AcProws As New OleDbCommand
    '        Dim AcPstr As String = "UPDATE ActPosting SET Approved = " & 1 & " WHERE JournalID = " & myJID
    '        AcProws.CommandText = AcPstr
    '        AcProws.Connection = NewCons
    '        Dim k As Integer = AcProws.ExecuteNonQuery()
    '        If NewCons.State = ConnectionState.Open Then NewCons.Close()

    '    End If

    '    'Track the AuditTrail
    '    Dim NewCon2 As New OleDbConnection(GetConString)
    '    If NewCon2.State = ConnectionState.Closed Then NewCon2.Open()

    '    Dim AuditdDr As OleDbDataReader
    '    Dim myRows As New OleDbCommand
    '    Dim Query As String = ""
    '    Dim MyPOCredits As Double = 0.0
    '    Query = "SELECT Credits, JournalNo, TransTypeID, TotalAmt, CurrencyID FROM Journal WHERE JournalID = " & myJID
    '    myRows.CommandText = Query
    '    myRows.Connection = NewCon2
    '    AuditdDr = myRows.ExecuteReader()
    '    'Get the Pending Commissions and Remit Dues
    '    Do While AuditdDr.Read()
    '        If Not AuditdDr("Credits") Is DBNull.Value Then MyPOCredits = AuditdDr("Credits")
    '        If Not AuditdDr("JournalNo") Is DBNull.Value Then AuditTransNo = AuditdDr("JournalNo")
    '        If Not AuditdDr("TransTypeID") Is DBNull.Value Then AuditTransTypeID = AuditdDr("TransTypeID")
    '        If Not AuditdDr("TotalAmt") Is DBNull.Value Then AuditAmount = AuditdDr("TotalAmt")
    '        If Not AuditdDr("CurrencyID") Is DBNull.Value Then AuditCurrencyID = AuditdDr("CurrencyID")
    '        Exit Do
    '    Loop
    '    If Not AuditdDr Is Nothing Then If Not AuditdDr.IsClosed Then AuditdDr.Close()
    '    If NewCon2.State = ConnectionState.Open Then NewCon2.Close()

    '    Call TransactionAudit()
    '    Call UpdatePO(PassedPORegID)

    'End Sub

    Private Function ValidateItemValues() As Boolean

        Dim Valid As Boolean = True

        Dim rws As Integer = Me.ItemDataGridView.RowCount
        Dim i As Integer = 0

        Dim RateIndex As Integer = Me.dgridPurchaseCost.DisplayIndex
        Dim QuanIndex As Integer = Me.dgvReceive.DisplayIndex
        Dim ItmIDIndex As Integer = Me.dgvItemID.DisplayIndex

        Dim myStockArray(0, 2) As String
        Dim Rcount As Integer = 0
        Dim NoItms As Integer = 0


        Do While i < rws

            If Me.ItemDataGridView(Me.IdgvSelect.DisplayIndex, i).Value = True Then

                If Me.ItemDataGridView(ItmIDIndex, i).Value Is DBNull.Value Then
                    System.Console.Beep()
                    MainMDI.StatusLabel.Text = "Select Item to continue (row " & (i + 1) & ")"
                    Valid = False
                    Exit Do
                ElseIf Me.ItemDataGridView(ItmIDIndex, i).Value Is Nothing Then
                    System.Console.Beep()
                    MainMDI.StatusLabel.Text = "Select Item to continue (row " & (i + 1) & ")"
                    Valid = False
                    Exit Do
                ElseIf Me.ItemDataGridView(QuanIndex, i).Value Is DBNull.Value Then
                    System.Console.Beep()
                    MainMDI.StatusLabel.Text = "Specify quantity (row " & (i + 1) & ")"
                    Valid = False
                    Exit Do
                ElseIf Me.ItemDataGridView(QuanIndex, i).Value Is Nothing Then
                    System.Console.Beep()
                    MainMDI.StatusLabel.Text = "Specify quantity (row " & (i + 1) & ")"
                    Valid = False
                    Exit Do
                ElseIf Me.ItemDataGridView(QuanIndex, i).Value = 0 Then
                    System.Console.Beep()
                    MainMDI.StatusLabel.Text = "Specify quantity (row " & (i + 1) & ")"
                    Valid = False
                    Exit Do
                ElseIf Me.ItemDataGridView(RateIndex, i).Value Is DBNull.Value Then
                    System.Console.Beep()
                    MainMDI.StatusLabel.Text = "Specify rate (row " & (i + 1) & ")"
                    Valid = False
                    Exit Do
                ElseIf Me.ItemDataGridView(RateIndex, i).Value Is Nothing Then
                    System.Console.Beep()
                    MainMDI.StatusLabel.Text = "Specify rate (row " & (i + 1) & ")"
                    Valid = False
                    Exit Do
                ElseIf Me.ItemDataGridView(RateIndex, i).Value = 0 Then
                    System.Console.Beep()
                    MainMDI.StatusLabel.Text = "Specify rate (row " & (i + 1) & ")"
                    Valid = False
                    Exit Do
                End If


                'Check the Stock if Items for sale
                Dim ItemID As Integer = Me.ItemDataGridView(ItmIDIndex, i).Value
                Dim ItmTypeID As Integer = GetItemType(ItemID)
                Dim Quan As Double = Me.ItemDataGridView(QuanIndex, i).Value

                If ItmTypeID = 2 Or ItmTypeID = 3 Then
                    If Rcount = 0 Then
                        myStockArray(Rcount, 0) = ItemID
                        myStockArray(Rcount, 1) = Quan
                        myStockArray(Rcount, 2) = i
                    Else
                        Dim itm As Integer = 0
                        Dim SameItm As Boolean = False
                        For itm = 0 To NoItms
                            If myStockArray(itm, 0) = ItemID Then
                                Dim NewQ As Double = CDec(myStockArray(itm, 1)) + Quan
                                Dim newAmt As Double = 0.0
                                myStockArray(itm, 1) = NewQ
                                myStockArray(itm, 2) = i
                                SameItm = True
                                Exit For
                            End If
                        Next
                        If SameItm = False Then
                            NoItms += 1
                            Dim myTempArray(NoItms, 2) As String
                            For itm = 0 To NoItms
                                If itm = NoItms Then
                                    myTempArray(itm, 0) = ItemID
                                    myTempArray(itm, 1) = Quan
                                    myTempArray(itm, 2) = i
                                Else
                                    myTempArray(itm, 0) = myStockArray(itm, 0)
                                    myTempArray(itm, 1) = myStockArray(itm, 1)
                                    myTempArray(itm, 2) = myStockArray(itm, 2)
                                End If
                            Next
                            ReDim myStockArray(NoItms, 2)
                            myStockArray = myTempArray
                        End If
                    End If
                    Rcount += 1
                End If

            End If ' Only selected Items

            i += 1

        Loop

        If Rcount > 0 Then
            Dim itmIndx As Integer = 0
            For itmIndx = 0 To NoItms
                Dim StkBal As Double = StockBal(CDec(myStockArray(itmIndx, 0)))
                If StkBal < CDec(myStockArray(itmIndx, 1)) Then
                    System.Console.Beep()
                    MessageBox.Show("Items quantity is more than the stock quantity !",
                                     "Items Quantity", MessageBoxButtons.OK)

                    MainMDI.StatusLabel.Text = "Items quantity is more than the stock quantity (" & StkBal & ") available (row " & (CDec(myStockArray(itmIndx, 2)) + 1) & ")"

                    Valid = False
                    Return Valid
                    Exit Function
                End If
            Next
        End If


        Return Valid

    End Function

    Private Function StockBal(ByVal ItmID As Integer) As Double

        Dim NewCon1 As New OleDbConnection(GetConString)
        If NewCon1.State = ConnectionState.Closed Then NewCon1.Open()
        Dim dr As OleDbDataReader
        Dim rows As New OleDbCommand
        Dim Str As String = "SELECT StockBal FROM Stock WHERE ItemID = " & ItmID & " And StockBal > 0 And TransTypeID IN (6, 14, 16)"
        rows.CommandText = Str
        rows.Connection = NewCon1
        dr = rows.ExecuteReader()
        Dim StkBal As Double = 0
        Do While dr.Read()
            If Not dr("StockBal") Is DBNull.Value Then StkBal += dr("StockBal")
        Loop
        If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()
        If NewCon1.State = ConnectionState.Open Then NewCon1.Close()

        Return StkBal

    End Function

    Private Function GetMyTablePK_GUID(ByVal GUIDField As String, ByVal MyGUID As String, ByVal MyPK As String, ByVal MyTable As String)

        Dim myNewID As Integer = 0
        Dim NewCon As New OleDbConnection(GetConString)
        If NewCon.State = ConnectionState.Closed Then NewCon.Open()
        Dim myRows As New OleDbCommand
        Dim dr As OleDbDataReader
        Dim myStr As String = "SELECT " & MyPK & " AS NewID FROM " & MyTable & " WHERE " & GUIDField & " LIKE '" & MyGUID & "'"
        myRows.CommandText = myStr
        myRows.Connection = NewCon
        dr = myRows.ExecuteReader()

        Do While dr.Read
            myNewID = dr("NewID")
            Exit Do
        Loop

        If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()
        If NewCon.State = ConnectionState.Open Then NewCon.Close()

        Return myNewID

    End Function

    Private Sub UpdateIncomeAcc(ByVal RequestID As Integer)

        Dim NewCon As New OleDbConnection(GetConString)
        If NewCon.State = ConnectionState.Closed Then NewCon.Open()
        Dim rows As New OleDbCommand
        Dim mystr As String = "UPDATE POItemsRequest SET POCreated = 1 WHERE PORequestID = " & RequestID
        rows.CommandText = mystr
        rows.Connection = NewCon
        rows.ExecuteNonQuery()
        If NewCon.State = ConnectionState.Open Then NewCon.Close()

    End Sub


    Private Sub UpdatePODone(ByVal RequestID As Integer)

        'Check the Intial Total Number
        'Loop through the grid and check if the Deliverd+Recievd now matched matches
        Dim count As Double = 0
        Dim No As Double = 0
        Dim TotNo As Double = 0
        Dim NewCon4 As New OleDbConnection(GetConString)
        If NewCon4.State = ConnectionState.Closed Then NewCon4.Open()
        Dim kdr As OleDbDataReader
        Dim rows As New OleDbCommand
        Dim str As String = "SELECT Quantity, TotalIssued FROM POStore WHERE PIID = " & RequestID
        rows.CommandText = str
        rows.Connection = NewCon4
        kdr = rows.ExecuteReader()
        Do While kdr.Read()
            If Not kdr("Quantity") Is DBNull.Value Then No += kdr("Quantity")
            If Not kdr("TotalIssued") Is DBNull.Value Then TotNo += kdr("TotalIssued")
        Loop

        If Not kdr Is Nothing Then If Not kdr.IsClosed Then kdr.Close()
        If NewCon4.State = ConnectionState.Closed Then NewCon4.Open()
        If No = TotNo Then
            'Update Deliverd
            Dim NewCon As New OleDbConnection(GetConString)
            If NewCon.State = ConnectionState.Closed Then NewCon.Open()
            Dim jrows As New OleDbCommand
            Dim mystr As String = "UPDATE POItemsRequest SET POCreated = True WHERE PORequestID = " & RequestID
            jrows.CommandText = mystr
            jrows.Connection = NewCon
            jrows.ExecuteNonQuery()
            jrows.Dispose()
            If NewCon.State = ConnectionState.Open Then NewCon.Close()
        End If


    End Sub


    Private Sub UpdatePO(ByVal myJID As Integer)
        'Check the Intial Total Number
        'Loop through the grid and check if the Deliverd+Recievd now matched matches
        Dim count As Double = 0
        Dim No As Double = 0
        Dim NewCon4 As New OleDbConnection(GetConString)
        If NewCon4.State = ConnectionState.Closed Then NewCon4.Open()
        Dim kdr As OleDbDataReader
        Dim rows As New OleDbCommand
        Dim str As String = "SELECT Quantity FROM POStore WHERE PIID = " & myJID
        rows.CommandText = str
        rows.Connection = NewCon4
        kdr = rows.ExecuteReader()
        Do While kdr.Read()
            If Not kdr("Quantity") Is DBNull.Value Then No = kdr("Quantity")
            count += No
        Loop

        If Not kdr Is Nothing Then If Not kdr.IsClosed Then kdr.Close()
        If NewCon4.State = ConnectionState.Closed Then NewCon4.Open()

        Dim i As Integer = 0
        Dim QOrderd As Double = count
        Dim QRecvd As Double = 0.0
        Dim QDelvd As Double = 0.0
        Dim myTotal As Double = 0.0

        Dim Rws As Integer = Me.ItemDataGridView.RowCount
        Do While i < Rws
            If Me.ItemDataGridView(Me.IdgvSelect.DisplayIndex, i).Value = True Then
                QRecvd += Me.ItemDataGridView(Me.dgvReceive.DisplayIndex, i).Value
                QDelvd += Me.ItemDataGridView(Me.dgvQuantsIssued.DisplayIndex, i).Value
            End If
            i += 1
        Loop

        myTotal = QRecvd + QDelvd


        If myTotal = QOrderd Then
            'Update Deliverd
            Dim NewCon As New OleDbConnection(GetConString)
            If NewCon.State = ConnectionState.Closed Then NewCon.Open()
            Dim jrows As New OleDbCommand
            Dim mystr As String = "UPDATE POItemsRequest SET Issued = 1 WHERE PORequestID = " & myJID
            jrows.CommandText = mystr
            jrows.Connection = NewCon
            jrows.ExecuteNonQuery()
            jrows.Dispose()
            If NewCon.State = ConnectionState.Open Then NewCon.Close()


        End If
    End Sub

    Private Sub UpdateVO(ByVal myID As Integer)

        'How many vehicles in that PO
        'Count the Returned
        'If same set Issued

        Dim count As Integer = 0
        Dim AlreadyIssued As Integer = 0
        Dim NewCon2 As New OleDbConnection(GetConString)
        If NewCon2.State = ConnectionState.Closed Then NewCon2.Open()
        Dim kdr As OleDbDataReader
        Dim krows As New OleDbCommand
        Dim str As String = "SELECT COUNT(*) AS RowsCount FROM POVehicleRequest WHERE PIID = " & myID
        krows.CommandText = str
        krows.Connection = NewCon2
        kdr = krows.ExecuteReader()
        Do While kdr.Read()
            count = kdr("RowsCount")
            Exit Do
        Loop
        If Not kdr Is Nothing Then If Not kdr.IsClosed Then kdr.Close()
        If NewCon2.State = ConnectionState.Open Then NewCon2.Close()

        Dim NewCon As New OleDbConnection(GetConString)
        If NewCon.State = ConnectionState.Closed Then NewCon.Open()
        Dim tkdr As OleDbDataReader
        Dim tkrows As New OleDbCommand
        Dim tstr As String = "SELECT COUNT(*) AS RowsCount FROM POVehicleRequest WHERE Issued = True And PIID = " & myID
        tkrows.CommandText = tstr
        tkrows.Connection = NewCon
        tkdr = tkrows.ExecuteReader()
        Do While tkdr.Read()
            AlreadyIssued = tkdr("RowsCount")
            Exit Do
        Loop
        If Not tkdr Is Nothing Then If Not tkdr.IsClosed Then tkdr.Close()

        Dim NewCons As New OleDbConnection(GetConString)
        If NewCons.State = ConnectionState.Closed Then NewCons.Open()
        If AlreadyIssued = count Then
            Dim rows As New OleDbCommand
            Dim mystr As String = "UPDATE POItemsRequest SET Issued = True WHERE PORequestID = " & myID
            rows.CommandText = mystr
            rows.Connection = NewCons
            rows.ExecuteNonQuery()

        End If
        If NewCon.State = ConnectionState.Open Then NewCon.Close()
        If NewCons.State = ConnectionState.Open Then NewCons.Close()

    End Sub

    Dim ProjectAcID As Integer = 0

    Public Function ObjectivesID(ByVal myID As Integer) As Integer
        'Get the ParentActivityID
        Dim ProjectID As Integer = 1
        'ProjectAcID = 0
        'If myID > 0 Then
        '    Me.ActivityTableAdapter.Fill(Me.MyDataSet.Activity)
        '    Dim MyCustRow As MainDataSet.ActivityRow
        '    Dim MyCustArray As Array = Me.MyDataSet.Tables("Activity").Select("ActivityID =" & myID)
        '    For Each MyCustRow In MyCustArray
        '        ProjectID = MyCustRow.ProjectID
        '        myID = MyCustRow.ActivityID
        '        ProjectAcID = MyCustRow.AccountID
        '        Exit For
        '    Next

        'End If
        Return ProjectID

    End Function

    Private Function ProjectsAccID(ByVal myID As Integer) As Integer
        'Get the ParentActivityID
        Dim ProjectID As Integer = 1
        'ProjectAcID = 0
        'If myID > 0 Then
        '    Me.ActivityTableAdapter.Fill(Me.MyDataSet.Activity)
        '    Dim MyCustRow As MainDataSet.ActivityRow
        '    Dim MyCustArray As Array = Me.MyDataSet.Tables("Activity").Select("ActivityID =" & myID)
        '    For Each MyCustRow In MyCustArray
        '        ProjectID = MyCustRow.ProjectID
        '        myID = MyCustRow.ActivityID
        '        ProjectAcID = MyCustRow.AccountID
        '        Exit For
        '    Next
        'End If
        Return ProjectAcID

    End Function

    Private Sub POItemsRequestDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles POItemsRequestDataGridView.DataError

    End Sub

    Private Sub ItemDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles ItemDataGridView.CellContentClick

    End Sub

    Private Sub ItemDataGridView_CellLeave(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles ItemDataGridView.CellLeave

        Try
            If FrmShown Then

                If Me.ItemDataGridView.IsCurrentCellInEditMode = True Then
                    If ItemDataGridView.IsCurrentCellDirty Then
                        ItemDataGridView.CommitEdit(DataGridViewDataErrorContexts.Commit)
                    End If

                    MainMDI.StatusLabel.ForeColor = Color.Black
                    MainMDI.StatusLabel.Text = "Ready"

                    Dim ItmQuanIndex As Integer = Me.dgvReceive.DisplayIndex
                    Dim ItmIDIndex As Integer = Me.dgvItemID.DisplayIndex
                    Dim BSIDIndex As Integer = dgvPOStoreID.DisplayIndex
                    Dim ItmOrderIndex As Integer = Me.dgvQuanRequested.DisplayIndex
                    Dim ItmRecvdIndex As Integer = Me.dgvQuantsIssued.DisplayIndex
                    Dim ItmIssueIndex As Integer = Me.dgridQuantity.DisplayIndex

                    Dim QOrderd As Double = 0.0
                    Dim QRcvd As Double = 0.0
                    Dim QBal As Double = 0.0

                    If Me.ItemDataGridView.CurrentRow.Cells(ItmQuanIndex).Value Is DBNull.Value Then
                        Me.ItemDataGridView.CurrentRow.Cells(ItmQuanIndex).Value = 0
                    End If

                    If Me.ItemDataGridView.CurrentRow.Cells(ItmQuanIndex).Value Is Nothing Then
                        Me.ItemDataGridView.CurrentRow.Cells(ItmQuanIndex).Value = 0
                    End If

                    If Me.ItemDataGridView.CurrentRow.Cells(ItmQuanIndex).Value = 0 Then
                        Me.ItemDataGridView.CurrentRow.Cells(ItmQuanIndex).Value = 0
                    End If

                    If Me.ItemDataGridView.CurrentRow.Cells(ItmQuanIndex).Value < 0 Then
                        Me.ItemDataGridView.CurrentRow.Cells(ItmQuanIndex).Value = 0
                    End If


                    If Me.ItemDataGridView.CurrentRow.Cells(BSIDIndex).Value Is DBNull.Value Then
                        Me.ItemDataGridView.CurrentRow.Cells(BSIDIndex).Value = 0
                    End If
                    If Me.ItemDataGridView.CurrentRow.Cells(BSIDIndex).Value Is Nothing Then
                        Me.ItemDataGridView.CurrentRow.Cells(BSIDIndex).Value = 0
                    End If

                    'Check the quantity and report
                    QOrderd = Me.ItemDataGridView.CurrentRow.Cells(ItmOrderIndex).Value
                    QRcvd = Me.ItemDataGridView.CurrentRow.Cells(ItmRecvdIndex).Value
                    QBal = QOrderd - QRcvd

                    Dim myQuants As Double = 0.0
                    myQuants = Me.ItemDataGridView.CurrentRow.Cells(ItmQuanIndex).Value
                    Me.ItemDataGridView.CurrentRow.Cells(ItmQuanIndex).Value = myQuants
                    If myQuants > QBal Then
                        System.Console.Beep()
                        myQuants = QBal
                        Me.ItemDataGridView.CurrentRow.Cells(ItmQuanIndex).Value = myQuants
                    End If

                    If LoginGroupID = 8 Then Call CalculateTotals()
                End If

            End If
        Catch ex As Exception

        End Try

    End Sub

    Private Sub ItemDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles ItemDataGridView.DataError

    End Sub

    Private Sub VehiclesDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs)

    End Sub

    Private Sub VehiclesDataGridView_CellLeave(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs)

    End Sub

    Private Sub VehiclesDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs)
        MainMDI.StatusLabel.Text = "Ready..."
    End Sub

    Private Sub LoadGrids()

    End Sub

    Private Sub EditButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditButton.Click

        'If Me.POItemsRequestDataGridView.RowCount = 0 Then
        '    Call NoRecordMessage()
        'Else
        '    Dim CStatusID As Integer = Me.POItemsRequestDataGridView.CurrentRow.Cells(Me.dgvCStatusID.DisplayIndex).Value
        '    Dim AstatusID As Integer = Me.POItemsRequestDataGridView.CurrentRow.Cells(Me.dgvApStatusID.DisplayIndex).Value
        '    Dim AuStatusID As Integer = Me.POItemsRequestDataGridView.CurrentRow.Cells(Me.dgvAuStatusID.DisplayIndex).Value
        '    Dim CLStatusID As Integer = Me.POItemsRequestDataGridView.CurrentRow.Cells(Me.dgvClStatusID.DisplayIndex).Value
        '    Dim AudStatus As Integer = Me.POItemsRequestDataGridView.CurrentRow.Cells(Me.dgvAudStatusID.DisplayIndex).Value
        '    Dim MyID As Integer = Me.POItemsRequestDataGridView.CurrentRow.Cells(Me.dgvPOrequestID.DisplayIndex).Value
        '    Dim RTypeID As Integer = Me.POItemsRequestDataGridView.CurrentRow.Cells(Me.dgvPOrequestID.DisplayIndex).Value
        '    Dim isPOCreated As Boolean = Me.POItemsRequestDataGridView.CurrentRow.Cells(Me.dgvPOCreated.DisplayIndex).Value
        '    Dim isIssued As Boolean = Me.POItemsRequestDataGridView.CurrentRow.Cells(Me.dgvIssued.DisplayIndex).Value

        '    Select Case LoginGroupID

        '        Case 2 'ProgramManager
        '            If CStatusID = 1 And Not isIssued Then
        '                Call EditRequest(MyID, isPOCreated, isIssued)
        '            Else 'Disable stuffs
        '                Call EditRequest(MyID, isPOCreated, isIssued)
        '                RequestForm.ItemDataGridView.Enabled = False
        '                RequestForm.ItemDataGridView.AllowUserToAddRows = False
        '                RequestForm.JournalPLDataGridView.Enabled = False
        '                RequestForm.JournalPLDataGridView.AllowUserToAddRows = False
        '                RequestForm.VehiclesDataGridView.Enabled = False
        '                RequestForm.VehiclesDataGridView.AllowUserToAddRows = False
        '                RequestForm.dgvItemID.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing
        '                RequestForm.BSButtonCol1.Visible = False
        '                RequestForm.VBSButtonCol1.Visible = False
        '                RequestForm.PLButtonCol.Visible = False
        '                RequestForm.PLButtonCol1.Visible = False
        '                RequestForm.dgvVItemsID.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing
        '                If Not CStatusID = 1 Then RequestForm.SaveButton.Enabled = False Else RequestForm.SaveButton.Enabled = True
        '                RequestForm.ItemDataGridView.BackgroundColor = Color.PeachPuff
        '                RequestForm.DoctsRichTextBox.Enabled = False
        '                RequestForm.PhotosGroupBox.Enabled = False
        '                RequestForm.DeptComboBox.Enabled = False
        '                RequestForm.CountyComboBox.Enabled = False
        '                RequestForm.ReDateTimePicker.Enabled = False
        '                RequestForm.RequiredByDateTimePicker.Enabled = False
        '                RequestForm.JournalPLDataGridView.BackgroundColor = Color.PeachPuff
        '                RequestForm.VehiclesDataGridView.BackgroundColor = Color.PeachPuff

        '            End If
        '        Case 3 'HeadOfUnit

        '            If Not AstatusID = 2 Or CStatusID = 1 And Not isIssued Then
        '                Call EditRequest(MyID, isPOCreated, isIssued)

        '            Else
        '                Call EditRequest(MyID, isPOCreated, isIssued)
        '                RequestForm.ItemDataGridView.Enabled = False
        '                RequestForm.ItemDataGridView.AllowUserToAddRows = False
        '                RequestForm.JournalPLDataGridView.Enabled = False
        '                RequestForm.JournalPLDataGridView.AllowUserToAddRows = False
        '                RequestForm.VehiclesDataGridView.Enabled = False
        '                RequestForm.VehiclesDataGridView.AllowUserToAddRows = False
        '                RequestForm.dgvItemID.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing
        '                RequestForm.BSButtonCol1.Visible = False
        '                RequestForm.VBSButtonCol1.Visible = False
        '                RequestForm.PLButtonCol.Visible = False
        '                RequestForm.PLButtonCol1.Visible = False
        '                RequestForm.dgvVItemsID.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing
        '                If AstatusID = 2 Then
        '                    RequestForm.SaveButton.Enabled = False
        '                Else
        '                    RequestForm.SaveButton.Enabled = True
        '                End If

        '                RequestForm.ItemDataGridView.BackgroundColor = Color.PeachPuff
        '                RequestForm.DoctsRichTextBox.Enabled = False
        '                RequestForm.PhotosGroupBox.Enabled = False
        '                RequestForm.DeptComboBox.Enabled = False
        '                RequestForm.CountyComboBox.Enabled = False
        '                RequestForm.ReDateTimePicker.Enabled = False
        '                RequestForm.RequiredByDateTimePicker.Enabled = False
        '                RequestForm.JournalPLDataGridView.BackgroundColor = Color.PeachPuff
        '                RequestForm.VehiclesDataGridView.BackgroundColor = Color.PeachPuff


        '            End If
        '        Case 4 'Operations
        '            If CStatusID = 2 And Not AstatusID = 2 And Not isIssued Then
        '                Call EditRequest(MyID, isPOCreated, isIssued)
        '            Else
        '                Call EditRequest(MyID, isPOCreated, isIssued)
        '                RequestForm.ItemDataGridView.Enabled = False
        '                RequestForm.ItemDataGridView.AllowUserToAddRows = False
        '                RequestForm.JournalPLDataGridView.Enabled = False
        '                RequestForm.JournalPLDataGridView.AllowUserToAddRows = False
        '                RequestForm.VehiclesDataGridView.Enabled = False
        '                RequestForm.VehiclesDataGridView.AllowUserToAddRows = False
        '                RequestForm.dgvItemID.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing
        '                RequestForm.BSButtonCol1.Visible = False
        '                RequestForm.VBSButtonCol1.Visible = False
        '                RequestForm.PLButtonCol.Visible = False
        '                RequestForm.PLButtonCol1.Visible = False
        '                RequestForm.dgvVItemsID.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing
        '                If CStatusID = 2 And Not AuStatusID = 2 And Not isIssued Then
        '                    RequestForm.SaveButton.Enabled = True
        '                Else
        '                    RequestForm.SaveButton.Enabled = False

        '                End If

        '                RequestForm.ItemDataGridView.BackgroundColor = Color.PeachPuff
        '                RequestForm.DoctsRichTextBox.Enabled = False
        '                RequestForm.PhotosGroupBox.Enabled = False
        '                RequestForm.DeptComboBox.Enabled = False
        '                RequestForm.CountyComboBox.Enabled = False
        '                RequestForm.ReDateTimePicker.Enabled = False
        '                RequestForm.RequiredByDateTimePicker.Enabled = False
        '                RequestForm.JournalPLDataGridView.BackgroundColor = Color.PeachPuff
        '                RequestForm.VehiclesDataGridView.BackgroundColor = Color.PeachPuff


        '            End If
        '        Case 5 'Finance
        '            If AstatusID = 2 And Not AuStatusID = 2 And Not isIssued Then
        '                Call EditRequest(MyID, isPOCreated, isIssued)
        '            Else
        '                Call EditRequest(MyID, isPOCreated, isIssued)
        '                RequestForm.ItemDataGridView.Enabled = False
        '                RequestForm.ItemDataGridView.AllowUserToAddRows = False
        '                RequestForm.JournalPLDataGridView.Enabled = False
        '                RequestForm.JournalPLDataGridView.AllowUserToAddRows = False
        '                RequestForm.VehiclesDataGridView.Enabled = False
        '                RequestForm.VehiclesDataGridView.AllowUserToAddRows = False
        '                RequestForm.dgvItemID.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing
        '                RequestForm.BSButtonCol1.Visible = False
        '                RequestForm.VBSButtonCol1.Visible = False
        '                RequestForm.PLButtonCol.Visible = False
        '                RequestForm.PLButtonCol1.Visible = False
        '                '  RequestForm.dgvServiceItemsID.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing
        '                RequestForm.dgvVItemsID.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing
        '                If AstatusID = 2 And Not CLStatusID = 2 And Not isIssued Then
        '                    RequestForm.SaveButton.Enabled = True
        '                Else
        '                    RequestForm.SaveButton.Enabled = False

        '                End If

        '                RequestForm.ItemDataGridView.BackgroundColor = Color.PeachPuff
        '                RequestForm.DoctsRichTextBox.Enabled = False
        '                RequestForm.PhotosGroupBox.Enabled = False
        '                RequestForm.DeptComboBox.Enabled = False
        '                RequestForm.CountyComboBox.Enabled = False
        '                RequestForm.ReDateTimePicker.Enabled = False
        '                RequestForm.RequiredByDateTimePicker.Enabled = False

        '                RequestForm.JournalPLDataGridView.BackgroundColor = Color.PeachPuff
        '                RequestForm.VehiclesDataGridView.BackgroundColor = Color.PeachPuff

        '            End If
        '        Case 6 'PI
        '            If AuStatusID = 2 And Not isPOCreated And Not isIssued Then
        '                Call EditRequest(MyID, isPOCreated, isIssued)

        '            Else
        '                Call EditRequest(MyID, isPOCreated, isIssued)
        '                RequestForm.ItemDataGridView.Enabled = False
        '                RequestForm.ItemDataGridView.AllowUserToAddRows = False
        '                RequestForm.JournalPLDataGridView.Enabled = False
        '                RequestForm.JournalPLDataGridView.AllowUserToAddRows = False
        '                RequestForm.VehiclesDataGridView.Enabled = False
        '                RequestForm.VehiclesDataGridView.AllowUserToAddRows = False
        '                RequestForm.dgvItemID.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing
        '                RequestForm.BSButtonCol1.Visible = False
        '                RequestForm.VBSButtonCol1.Visible = False
        '                RequestForm.PLButtonCol.Visible = False
        '                RequestForm.PLButtonCol1.Visible = False
        '                RequestForm.dgvVItemsID.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing
        '                If AuStatusID = 2 And Not isPOCreated And Not isIssued Then
        '                    RequestForm.SaveButton.Enabled = True
        '                Else
        '                    RequestForm.SaveButton.Enabled = False

        '                End If
        '                RequestForm.ItemDataGridView.BackgroundColor = Color.PeachPuff
        '                RequestForm.DoctsRichTextBox.Enabled = False
        '                RequestForm.PhotosGroupBox.Enabled = False
        '                RequestForm.DeptComboBox.Enabled = False
        '                RequestForm.CountyComboBox.Enabled = False
        '                RequestForm.ReDateTimePicker.Enabled = False
        '                RequestForm.RequiredByDateTimePicker.Enabled = False

        '                RequestForm.JournalPLDataGridView.BackgroundColor = Color.PeachPuff
        '                RequestForm.VehiclesDataGridView.BackgroundColor = Color.PeachPuff

        '            End If

        '        Case 7 'Procure
        '            Call EditRequest(MyID, isPOCreated, isIssued)
        '            RequestForm.ItemDataGridView.Enabled = False
        '            RequestForm.ItemDataGridView.AllowUserToAddRows = False
        '            RequestForm.JournalPLDataGridView.Enabled = False
        '            RequestForm.JournalPLDataGridView.AllowUserToAddRows = False
        '            RequestForm.VehiclesDataGridView.Enabled = False
        '            RequestForm.VehiclesDataGridView.AllowUserToAddRows = False
        '            RequestForm.dgvItemID.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing
        '            RequestForm.BSButtonCol1.Visible = False
        '            RequestForm.VBSButtonCol1.Visible = False
        '            RequestForm.PLButtonCol.Visible = False
        '            RequestForm.PLButtonCol1.Visible = False
        '            RequestForm.dgvVItemsID.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing
        '            RequestForm.SaveButton.Enabled = False
        '            RequestForm.ItemDataGridView.BackgroundColor = Color.PeachPuff
        '            RequestForm.DoctsRichTextBox.Enabled = False
        '            RequestForm.PhotosGroupBox.Enabled = False
        '            RequestForm.DeptComboBox.Enabled = False
        '            RequestForm.CountyComboBox.Enabled = False
        '            RequestForm.ReDateTimePicker.Enabled = False
        '            RequestForm.RequiredByDateTimePicker.Enabled = False
        '            RequestForm.JournalPLDataGridView.BackgroundColor = Color.PeachPuff
        '            RequestForm.VehiclesDataGridView.BackgroundColor = Color.PeachPuff


        '        Case 8 'Store
        '            Call EditRequest(MyID, isPOCreated, isIssued)
        '            RequestForm.ItemDataGridView.Enabled = False
        '            RequestForm.ItemDataGridView.AllowUserToAddRows = False
        '            RequestForm.JournalPLDataGridView.Enabled = False
        '            RequestForm.JournalPLDataGridView.AllowUserToAddRows = False
        '            RequestForm.VehiclesDataGridView.Enabled = False
        '            RequestForm.VehiclesDataGridView.AllowUserToAddRows = False
        '            RequestForm.dgvItemID.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing
        '            RequestForm.BSButtonCol1.Visible = False
        '            RequestForm.VBSButtonCol1.Visible = False
        '            RequestForm.PLButtonCol.Visible = False
        '            RequestForm.PLButtonCol1.Visible = False
        '            RequestForm.dgvVItemsID.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing
        '            RequestForm.SaveButton.Enabled = False

        '            RequestForm.ItemDataGridView.BackgroundColor = Color.PeachPuff
        '            RequestForm.DoctsRichTextBox.Enabled = False
        '            RequestForm.PhotosGroupBox.Enabled = False
        '            RequestForm.DeptComboBox.Enabled = False
        '            RequestForm.CountyComboBox.Enabled = False
        '            RequestForm.ReDateTimePicker.Enabled = False
        '            RequestForm.RequiredByDateTimePicker.Enabled = False

        '            RequestForm.JournalPLDataGridView.BackgroundColor = Color.PeachPuff
        '            RequestForm.VehiclesDataGridView.BackgroundColor = Color.PeachPuff

        '        Case 9 'Transport

        '            Call EditRequest(MyID, isPOCreated, isIssued)
        '            RequestForm.ItemDataGridView.Enabled = False
        '            RequestForm.ItemDataGridView.AllowUserToAddRows = False
        '            RequestForm.JournalPLDataGridView.Enabled = False
        '            RequestForm.JournalPLDataGridView.AllowUserToAddRows = False
        '            RequestForm.VehiclesDataGridView.Enabled = False
        '            RequestForm.VehiclesDataGridView.AllowUserToAddRows = False
        '            RequestForm.dgvItemID.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing
        '            RequestForm.BSButtonCol1.Visible = False
        '            RequestForm.VBSButtonCol1.Visible = False
        '            RequestForm.PLButtonCol.Visible = False
        '            RequestForm.PLButtonCol1.Visible = False
        '            RequestForm.dgvVItemsID.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing
        '            RequestForm.SaveButton.Enabled = True
        '            RequestForm.ItemDataGridView.BackgroundColor = Color.PeachPuff
        '            RequestForm.DoctsRichTextBox.Enabled = False
        '            RequestForm.PhotosGroupBox.Enabled = False
        '            RequestForm.DeptComboBox.Enabled = False
        '            RequestForm.CountyComboBox.Enabled = False
        '            RequestForm.ReDateTimePicker.Enabled = False
        '            RequestForm.RequiredByDateTimePicker.Enabled = False

        '            RequestForm.JournalPLDataGridView.BackgroundColor = Color.PeachPuff
        '            RequestForm.VehiclesDataGridView.BackgroundColor = Color.PeachPuff

        '    End Select


        'End If


        'NEW CODE
        If Me.POItemsRequestDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else
            Dim CStatusID As Integer = Me.POItemsRequestDataGridView.CurrentRow.Cells(Me.dgvCStatusID.DisplayIndex).Value
            Dim AstatusID As Integer = Me.POItemsRequestDataGridView.CurrentRow.Cells(Me.dgvApStatusID.DisplayIndex).Value
            Dim AuStatusID As Integer = Me.POItemsRequestDataGridView.CurrentRow.Cells(Me.dgvAuStatusID.DisplayIndex).Value
            Dim CLStatusID As Integer = Me.POItemsRequestDataGridView.CurrentRow.Cells(Me.dgvClStatusID.DisplayIndex).Value
            Dim AudStatus As Integer = Me.POItemsRequestDataGridView.CurrentRow.Cells(Me.dgvAudStatusID.DisplayIndex).Value
            Dim MyID As Integer = Me.POItemsRequestDataGridView.CurrentRow.Cells(Me.dgvPOrequestID.DisplayIndex).Value
            Dim RTypeID As Integer = Me.POItemsRequestDataGridView.CurrentRow.Cells(Me.dgvPOrequestID.DisplayIndex).Value
            Dim isPOCreated As Boolean = Me.POItemsRequestDataGridView.CurrentRow.Cells(Me.dgvPOCreated.DisplayIndex).Value
            Dim isIssued As Boolean = Me.POItemsRequestDataGridView.CurrentRow.Cells(Me.dgvIssued.DisplayIndex).Value
            Dim RByID As Integer = Me.POItemsRequestDataGridView.CurrentRow.Cells(Me.dgvRequestEmployeeID.DisplayIndex).Value

            Select Case LoginGroupID

                Case 2 'ProgramManager

                    If LoginEmployeeID = RByID Then
                        If CStatusID = 1 And Not isIssued Then
                            Call EditRequest(MyID, isPOCreated, isIssued)
                        Else 'Disable stuffs
                            Call EditRequest(MyID, isPOCreated, isIssued)
                            RequestForm.ItemDataGridView.Enabled = False
                            RequestForm.ItemDataGridView.AllowUserToAddRows = False
                            RequestForm.dgvItemID.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing
                            If Not CStatusID = 1 Then RequestForm.SaveButton.Enabled = False Else RequestForm.SaveButton.Enabled = True
                            RequestForm.ItemDataGridView.BackgroundColor = Color.PeachPuff
                            RequestForm.DoctsRichTextBox.Enabled = False
                            RequestForm.PhotosGroupBox.Enabled = False
                            RequestForm.DeptComboBox.Enabled = False
                            RequestForm.CountyComboBox.Enabled = False
                            RequestForm.ReDateTimePicker.Enabled = False
                            RequestForm.RequiredByDateTimePicker.Enabled = False

                        End If

                    Else
                        Call EditRequest(MyID, isPOCreated, isIssued)
                        RequestForm.ItemDataGridView.Enabled = False
                        RequestForm.ItemDataGridView.AllowUserToAddRows = False
                        RequestForm.dgvItemID.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing
                        '  If Not CStatusID = 1 Then RequestForm.SaveButton.Enabled = False Else RequestForm.SaveButton.Enabled = True

                        If CLStatusID = 2 Or AuStatusID = 2 Or CStatusID = 2 Or AstatusID = 2 Or LoginEmployeeID <> RByID Then RequestForm.SaveButton.Enabled = False Else RequestForm.SaveButton.Enabled = True

                        RequestForm.ItemDataGridView.BackgroundColor = Color.PeachPuff
                        RequestForm.DoctsRichTextBox.Enabled = False
                        RequestForm.PhotosGroupBox.Enabled = False
                        RequestForm.DeptComboBox.Enabled = False
                        RequestForm.CountyComboBox.Enabled = False
                        RequestForm.ReDateTimePicker.Enabled = False
                        RequestForm.RequiredByDateTimePicker.Enabled = False

                    End If


                Case 3 'HeadOfUnit

                    If AuStatusID = 2 Or CLStatusID = 2 Then
                        Call EditRequest(MyID, isPOCreated, isIssued)
                        RequestForm.ItemDataGridView.Enabled = False
                        RequestForm.ItemDataGridView.AllowUserToAddRows = False
                        RequestForm.dgvItemID.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing

                        If AstatusID = 2 Or AuStatusID = 2 Or CLStatusID = 2 Then
                            RequestForm.SaveButton.Enabled = False
                        Else
                            RequestForm.SaveButton.Enabled = True
                        End If

                        RequestForm.ItemDataGridView.BackgroundColor = Color.PeachPuff
                        RequestForm.DoctsRichTextBox.Enabled = False
                        RequestForm.PhotosGroupBox.Enabled = False
                        RequestForm.DeptComboBox.Enabled = False
                        RequestForm.CountyComboBox.Enabled = False
                        RequestForm.ReDateTimePicker.Enabled = False
                        RequestForm.RequiredByDateTimePicker.Enabled = False


                    Else

                        If Not AuStatusID = 2 And CLStatusID = 1 And Not isIssued And LoginEmployeeID = RByID Then
                            Call EditRequest(MyID, isPOCreated, isIssued)
                        Else
                            Call EditRequest(MyID, isPOCreated, isIssued)
                            RequestForm.ItemDataGridView.Enabled = False
                            RequestForm.ItemDataGridView.AllowUserToAddRows = False
                            RequestForm.dgvItemID.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing

                            If AstatusID = 2 Or AuStatusID = 2 Or CLStatusID = 2 Or RequestForm.GetCurrentOManagerID > -1 Or RequestForm.GetCurrentFinanceID > -1 Then
                                RequestForm.SaveButton.Enabled = False
                                RequestForm.RequestTypeComboBox.Enabled = False
                            Else
                                RequestForm.SaveButton.Enabled = True
                                If LoginEmployeeID <> RByID Then RequestForm.RequestTypeComboBox.Enabled = False
                            End If

                            RequestForm.ItemDataGridView.BackgroundColor = Color.PeachPuff
                            RequestForm.DoctsRichTextBox.Enabled = False
                            RequestForm.PhotosGroupBox.Enabled = False
                            RequestForm.DeptComboBox.Enabled = False
                            RequestForm.CountyComboBox.Enabled = False
                            RequestForm.ReDateTimePicker.Enabled = False
                            RequestForm.RequiredByDateTimePicker.Enabled = False


                        End If

                    End If

                Case 4 'Operations

                    If AuStatusID <> 2 And Not CLStatusID = 2 And Not isIssued And LoginEmployeeID = RByID Then
                        isNewReq = True
                        Call EditRequest(MyID, isPOCreated, isIssued)

                    Else
                        Call EditRequest(MyID, isPOCreated, isIssued)
                        RequestForm.ItemDataGridView.Enabled = False
                        RequestForm.ItemDataGridView.AllowUserToAddRows = False
                        RequestForm.dgvItemID.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing
                        If CStatusID = 2 And Not AuStatusID = 2 And Not isIssued Then
                            RequestForm.SaveButton.Enabled = True
                        Else
                            RequestForm.SaveButton.Enabled = False

                        End If

                        'If CStatusID = 2 Or AuStatusID <> 2 Or isIssued = False Or RequestForm.GetCurrentHoUID > -1 Then
                        '    RequestForm.SaveButton.Enabled = True

                        'Else
                        '    RequestForm.SaveButton.Enabled = False

                        'End If


                        RequestForm.ItemDataGridView.BackgroundColor = Color.PeachPuff
                        RequestForm.DoctsRichTextBox.Enabled = False
                        RequestForm.PhotosGroupBox.Enabled = False
                        RequestForm.DeptComboBox.Enabled = False
                        RequestForm.CountyComboBox.Enabled = False
                        RequestForm.ReDateTimePicker.Enabled = False
                        RequestForm.RequiredByDateTimePicker.Enabled = False


                    End If
                Case 5 'Finance


                    ' If Not CLStatusID = 2 And Not isIssued Then
                    If Not AstatusID = 2 And Not CLStatusID = 2 And Not isIssued Then
                        If LoginEmployeeID = RByID Then
                            RequestForm.SaveButton.Enabled = True
                            Call EditRequest(MyID, isPOCreated, isIssued)
                        Else
                            Call EditRequest(MyID, isPOCreated, isIssued)
                            RequestForm.SaveButton.Enabled = False

                        End If

                    Else

                        Call EditRequest(MyID, isPOCreated, isIssued)
                        RequestForm.ItemDataGridView.Enabled = False
                        RequestForm.ItemDataGridView.AllowUserToAddRows = False

                        RequestForm.dgvItemID.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing
                        If AstatusID = 2 And Not CLStatusID = 2 And Not isIssued Then
                            RequestForm.SaveButton.Enabled = True
                        Else
                            RequestForm.SaveButton.Enabled = False

                        End If

                        RequestForm.ItemDataGridView.BackgroundColor = Color.PeachPuff
                        RequestForm.DoctsRichTextBox.Enabled = False
                        RequestForm.PhotosGroupBox.Enabled = False
                        RequestForm.DeptComboBox.Enabled = False
                        RequestForm.CountyComboBox.Enabled = False
                        RequestForm.ReDateTimePicker.Enabled = False
                        RequestForm.RequiredByDateTimePicker.Enabled = False


                    End If
                Case 6 'PI
                    If AuStatusID = 2 And Not isPOCreated And Not isIssued And LoginEmployeeID = RByID Then
                        Call EditRequest(MyID, isPOCreated, isIssued)
                    Else
                        Call EditRequest(MyID, isPOCreated, isIssued)
                        RequestForm.ItemDataGridView.Enabled = False
                        RequestForm.ItemDataGridView.AllowUserToAddRows = False
                        RequestForm.dgvItemID.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing
                        If AuStatusID = 2 And Not isPOCreated And Not isIssued Then
                            RequestForm.SaveButton.Enabled = True
                        Else
                            RequestForm.SaveButton.Enabled = False

                        End If
                        RequestForm.ItemDataGridView.BackgroundColor = Color.PeachPuff
                        RequestForm.DoctsRichTextBox.Enabled = False
                        RequestForm.PhotosGroupBox.Enabled = False
                        RequestForm.DeptComboBox.Enabled = False
                        RequestForm.CountyComboBox.Enabled = False
                        RequestForm.ReDateTimePicker.Enabled = False
                        RequestForm.RequiredByDateTimePicker.Enabled = False


                    End If

                Case 7 'Procure
                    If LoginEmployeeID = RByID Then ' he requested and not yet approved he can edit
                        If CStatusID = 1 And Not isIssued Then 'Let him Edit
                            Call EditRequest(MyID, isPOCreated, isIssued)


                        Else 'Already approved and he requested
                            Call EditRequest(MyID, isPOCreated, isIssued)
                            RequestForm.ItemDataGridView.Enabled = False
                            RequestForm.ItemDataGridView.AllowUserToAddRows = False
                            RequestForm.dgvItemID.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing
                            RequestForm.SaveButton.Enabled = False
                            RequestForm.ItemDataGridView.BackgroundColor = Color.PeachPuff
                            RequestForm.DoctsRichTextBox.Enabled = False
                            RequestForm.PhotosGroupBox.Enabled = False
                            RequestForm.DeptComboBox.Enabled = False
                            RequestForm.CountyComboBox.Enabled = False
                            RequestForm.ReDateTimePicker.Enabled = False
                            RequestForm.RequiredByDateTimePicker.Enabled = False

                        End If

                    Else ' He did not request it and hence he needs no  other thing 
                        Call EditRequest(MyID, isPOCreated, isIssued)
                        RequestForm.ItemDataGridView.Enabled = False
                        RequestForm.ItemDataGridView.AllowUserToAddRows = False
                        RequestForm.dgvItemID.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing
                        RequestForm.SaveButton.Enabled = False
                        RequestForm.ItemDataGridView.BackgroundColor = Color.PeachPuff
                        RequestForm.DoctsRichTextBox.Enabled = False
                        RequestForm.PhotosGroupBox.Enabled = False
                        RequestForm.DeptComboBox.Enabled = False
                        RequestForm.CountyComboBox.Enabled = False
                        RequestForm.ReDateTimePicker.Enabled = False
                        RequestForm.RequiredByDateTimePicker.Enabled = False

                    End If


                    'Call EditRequest(MyID, isPOCreated, isIssued)
                    'RequestForm.ItemDataGridView.Enabled = False
                    'RequestForm.ItemDataGridView.AllowUserToAddRows = False
                    'RequestForm.JournalPLDataGridView.Enabled = False
                    'RequestForm.JournalPLDataGridView.AllowUserToAddRows = False
                    'RequestForm.VehiclesDataGridView.Enabled = False
                    'RequestForm.VehiclesDataGridView.AllowUserToAddRows = False
                    'RequestForm.dgvItemID.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing
                    'RequestForm.BSButtonCol1.Visible = False
                    'RequestForm.VBSButtonCol1.Visible = False
                    'RequestForm.PLButtonCol.Visible = False
                    'RequestForm.PLButtonCol1.Visible = False
                    'RequestForm.dgvVItemsID.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing
                    'RequestForm.SaveButton.Enabled = False
                    'RequestForm.ItemDataGridView.BackgroundColor = Color.PeachPuff
                    'RequestForm.DoctsRichTextBox.Enabled = False
                    'RequestForm.PhotosGroupBox.Enabled = False
                    'RequestForm.DeptComboBox.Enabled = False
                    'RequestForm.CountyComboBox.Enabled = False
                    'RequestForm.ReDateTimePicker.Enabled = False
                    'RequestForm.RequiredByDateTimePicker.Enabled = False
                    'RequestForm.JournalPLDataGridView.BackgroundColor = Color.PeachPuff
                    'RequestForm.VehiclesDataGridView.BackgroundColor = Color.PeachPuff


                Case 8 'Store

                    If LoginEmployeeID = RByID Then ' he requested and not yet approved he can edit
                        If CStatusID = 1 And Not isIssued Then 'Let him Edit
                            Call EditRequest(MyID, isPOCreated, isIssued)

                        Else 'Already approved and he requested
                            Call EditRequest(MyID, isPOCreated, isIssued)
                            RequestForm.ItemDataGridView.Enabled = False
                            RequestForm.ItemDataGridView.AllowUserToAddRows = False
                            RequestForm.dgvItemID.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing
                            RequestForm.SaveButton.Enabled = False

                            RequestForm.ItemDataGridView.BackgroundColor = Color.PeachPuff
                            RequestForm.DoctsRichTextBox.Enabled = False
                            RequestForm.PhotosGroupBox.Enabled = False
                            RequestForm.DeptComboBox.Enabled = False
                            RequestForm.CountyComboBox.Enabled = False
                            RequestForm.ReDateTimePicker.Enabled = False
                            RequestForm.RequiredByDateTimePicker.Enabled = False


                        End If

                    Else ' He did not request it and hence he needs no  other thing 
                        Call EditRequest(MyID, isPOCreated, isIssued)
                        RequestForm.ItemDataGridView.Enabled = False
                        RequestForm.ItemDataGridView.AllowUserToAddRows = False
                        RequestForm.dgvItemID.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing
                        RequestForm.SaveButton.Enabled = False

                        RequestForm.ItemDataGridView.BackgroundColor = Color.PeachPuff
                        RequestForm.DoctsRichTextBox.Enabled = False
                        RequestForm.PhotosGroupBox.Enabled = False
                        RequestForm.DeptComboBox.Enabled = False
                        RequestForm.CountyComboBox.Enabled = False
                        RequestForm.ReDateTimePicker.Enabled = False
                        RequestForm.RequiredByDateTimePicker.Enabled = False




                    End If

                    'Call EditRequest(MyID, isPOCreated, isIssued)
                    'RequestForm.ItemDataGridView.Enabled = False
                    'RequestForm.ItemDataGridView.AllowUserToAddRows = False
                    'RequestForm.JournalPLDataGridView.Enabled = False
                    'RequestForm.JournalPLDataGridView.AllowUserToAddRows = False
                    'RequestForm.VehiclesDataGridView.Enabled = False
                    'RequestForm.VehiclesDataGridView.AllowUserToAddRows = False
                    'RequestForm.dgvItemID.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing
                    'RequestForm.BSButtonCol1.Visible = False
                    'RequestForm.VBSButtonCol1.Visible = False
                    'RequestForm.PLButtonCol.Visible = False
                    'RequestForm.PLButtonCol1.Visible = False
                    'RequestForm.dgvVItemsID.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing
                    'RequestForm.SaveButton.Enabled = False

                    'RequestForm.ItemDataGridView.BackgroundColor = Color.PeachPuff
                    'RequestForm.DoctsRichTextBox.Enabled = False
                    'RequestForm.PhotosGroupBox.Enabled = False
                    'RequestForm.DeptComboBox.Enabled = False
                    'RequestForm.CountyComboBox.Enabled = False
                    'RequestForm.ReDateTimePicker.Enabled = False
                    'RequestForm.RequiredByDateTimePicker.Enabled = False

                    'RequestForm.JournalPLDataGridView.BackgroundColor = Color.PeachPuff
                    'RequestForm.VehiclesDataGridView.BackgroundColor = Color.PeachPuff

                Case 9 'Transport

                    If LoginEmployeeID = RByID Then ' he requested and not yet approved he can edit
                        If CStatusID = 1 And Not isIssued Then 'Let him Edit
                            Call EditRequest(MyID, isPOCreated, isIssued)

                        Else 'Already approved and he requested

                            Call EditRequest(MyID, isPOCreated, isIssued)
                            RequestForm.ItemDataGridView.Enabled = False
                            RequestForm.ItemDataGridView.AllowUserToAddRows = False
                            RequestForm.dgvItemID.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing
                            RequestForm.SaveButton.Enabled = False
                            RequestForm.ItemDataGridView.BackgroundColor = Color.PeachPuff
                            RequestForm.DoctsRichTextBox.Enabled = False
                            RequestForm.PhotosGroupBox.Enabled = False
                            RequestForm.DeptComboBox.Enabled = False
                            RequestForm.CountyComboBox.Enabled = False
                            RequestForm.ReDateTimePicker.Enabled = False
                            RequestForm.RequiredByDateTimePicker.Enabled = False


                        End If

                    Else ' He did not request it and hence he needs no  other thing 

                        Call EditRequest(MyID, isPOCreated, isIssued)
                        RequestForm.ItemDataGridView.Enabled = False
                        RequestForm.ItemDataGridView.AllowUserToAddRows = False
                        RequestForm.dgvItemID.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing
                        RequestForm.SaveButton.Enabled = False
                        RequestForm.ItemDataGridView.BackgroundColor = Color.PeachPuff
                        RequestForm.DoctsRichTextBox.Enabled = False
                        RequestForm.PhotosGroupBox.Enabled = False
                        RequestForm.DeptComboBox.Enabled = False
                        RequestForm.CountyComboBox.Enabled = False
                        RequestForm.ReDateTimePicker.Enabled = False
                        RequestForm.RequiredByDateTimePicker.Enabled = False



                    End If


            End Select


        End If

    End Sub


    Private Sub CancelBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CancelBtn.Click
        MainMDI.StatusLabel.Text = "Ready..."
        Me.Close()

    End Sub

    Private Sub InquiryBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles InquiryBtn.Click

        'Write the code to do the mail once on quotation

        If LoginGroupID = 7 Or LoginGroupID = 5 Then 'Procure
            Dim rws As Integer = Me.ItemDataGridView.RowCount
            Dim myRwCount As Integer = 0
            Dim mi As Integer = 0
            Do While mi < rws
                If Me.ItemDataGridView(Me.IdgvSelect.DisplayIndex, mi).Value = True Then
                    myRwCount += 1
                End If
                mi += 1
            Loop
            MainMDI.StatusLabel.Text = "Ready..."

            If myRwCount = 0 Then
                System.Console.Beep()
                MainMDI.StatusLabel.Text = "Select at least an item from the requisitions..."
                Exit Sub
            End If

            If rws > 0 Then
                If Me.TotalAmtTextBox.Text > 0 Then

                    If Me.SupplierComboBox.Enabled Then
                        If Me.SupplierComboBox.SelectedIndex > -1 Then
                            Call CreatePInquiry()
                            Call LoadForm()
                            Call LoadItemsPORequest(0)
                            MainMDI.StatusLabel.Text = "Ready..."
                        Else
                            System.Console.Beep()
                            MainMDI.StatusLabel.Text = "-Select the Department-"
                            Exit Sub
                        End If
                    Else 'MPESA
                        If Me.MPESACheckBox.Checked Then
                            '  Call CreateMPESABill()
                            Call LoadForm()
                            Call LoadItemsPORequest(0)
                            MainMDI.StatusLabel.Text = "Ready..."

                        End If

                    End If


                End If
            Else
                System.Console.Beep()
                MainMDI.StatusLabel.Text = "No Requests Available"
            End If



        ElseIf LoginGroupID = 8 Then 'Stores

            Dim rws As Integer = Me.ItemDataGridView.RowCount
            If rws > 0 Then
                If Me.TotalAmtTextBox.Text > 0 Then

                    If ValidateGrid() Then
                        If ValidateItemValues() = False Then Exit Sub
                        'If Not IsNumeric(Me.FacilityIDTextBox.Text) Then
                        '    MainMDI.StatusLabel.Text = "No Requests Selected"
                        '    Exit Sub
                        'End If
                        'Get the TotalRequested
                        Dim k As Integer = 0
                        Dim QuanRe As Double = 0.0
                        Do While k < rws
                            If Me.ItemDataGridView(Me.IdgvSelect.DisplayIndex, k).Value = True Then
                                QuanRe += Me.ItemDataGridView(Me.dgvQuanRequested.DisplayIndex, k).Value
                            End If
                            k += 1
                        Loop

                        Dim myAmt As Double = CDec(Me.TotalAmtTextBox.Text)
                        ' Call IssueStock(myAmt, QuanRe)
                        Call LoadForm()
                        Call LoadItemsPORequest(0)
                        MainMDI.StatusLabel.Text = "Ready..."
                    End If
                Else
                    System.Console.Beep()
                    MainMDI.StatusLabel.Text = "No Items available, Wait for the Purchase"
                End If
            Else
                System.Console.Beep()
                MainMDI.StatusLabel.Text = "No Requests Available"
            End If

        ElseIf LoginGroupID = 9 Then 'Transport guy

        Else
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "No Requests Available"
        End If


    End Sub

    Private Sub Filter()

        Select Case LoginGroupID
            Case 2 'Program Officers
                If RoleID = 1 Then 'Admin
                    Me.POItemsRequestBindingSource.Filter = "ProjectID > 0"
                    If Me.PurchasesRadioButton.Checked Then
                        Me.POItemsRequestBindingSource.Filter = "RequestTypeID = 2"
                    ElseIf Me.StoresRadioButton.Checked Then
                        Me.POItemsRequestBindingSource.Filter = "RequestTypeID = 1"
                    ElseIf Me.VehRadioButton.Checked Then
                        Me.POItemsRequestBindingSource.Filter = "RequestTypeID = 3"
                    ElseIf Me.AllRadioButton.Checked Then
                        Me.POItemsRequestBindingSource.Filter = "RequestTypeID > 0"
                    End If

                Else
                    If Me.PurchasesRadioButton.Checked Then
                        Me.POItemsRequestBindingSource.Filter = "RequestTypeID = 2 And ProjectID > 1 And ProjectID IN (" & LoginProjectIDs & ")"
                    ElseIf Me.StoresRadioButton.Checked Then
                        Me.POItemsRequestBindingSource.Filter = "RequestTypeID = 1 And ProjectID > 1 And ProjectID IN (" & LoginProjectIDs & ")"
                    ElseIf Me.VehRadioButton.Checked Then
                        Me.POItemsRequestBindingSource.Filter = "RequestTypeID = 3 And ProjectID > 1 And ProjectID IN (" & LoginProjectIDs & ")"
                    ElseIf Me.AllRadioButton.Checked Then
                        Me.POItemsRequestBindingSource.Filter = "RequestTypeID > 0 And ProjectID > 1 And ProjectID IN (" & LoginProjectIDs & ")"
                    End If
                End If

            Case 1
                If Me.PurchasesRadioButton.Checked Then
                    Me.POItemsRequestBindingSource.Filter = "RequestTypeID = 2 And EmployeeID = " & LoginEmployeeID
                ElseIf Me.StoresRadioButton.Checked Then
                    Me.POItemsRequestBindingSource.Filter = "RequestTypeID = 1 And EmployeeID = " & LoginEmployeeID
                ElseIf Me.VehRadioButton.Checked Then
                    Me.POItemsRequestBindingSource.Filter = "RequestTypeID = 3 And EmployeeID = " & LoginEmployeeID
                ElseIf Me.AllRadioButton.Checked Then
                    Me.POItemsRequestBindingSource.Filter = "RequestTypeID > 0 And EmployeeID = " & LoginEmployeeID
                End If
            Case 7 'Procurement

                If Me.PurchasesRadioButton.Checked Then
                    Me.POItemsRequestBindingSource.Filter = "RequestTypeID = 2 OR EmployeeID = " & LoginEmployeeID
                ElseIf Me.StoresRadioButton.Checked Then
                    Me.POItemsRequestBindingSource.Filter = "RequestTypeID = 1 And EmployeeID = " & LoginEmployeeID
                ElseIf Me.VehRadioButton.Checked Then
                    Me.POItemsRequestBindingSource.Filter = "RequestTypeID = 3 And EmployeeID = " & LoginEmployeeID
                ElseIf Me.AllRadioButton.Checked Then
                    Me.POItemsRequestBindingSource.Filter = "RequestTypeID > 0 And EmployeeID = " & LoginEmployeeID
                End If

            Case 8 'Stores
                ' Me.POItemsRequestBindingSource.Filter = "RequestTypeID = 1 OR EmployeeID = " & LoginEmployeeID

                If Me.PurchasesRadioButton.Checked Then
                    Me.POItemsRequestBindingSource.Filter = "RequestTypeID = 2 And EmployeeID = " & LoginEmployeeID
                ElseIf Me.StoresRadioButton.Checked Then
                    Me.POItemsRequestBindingSource.Filter = "RequestTypeID = 1 OR EmployeeID = " & LoginEmployeeID
                ElseIf Me.VehRadioButton.Checked Then
                    Me.POItemsRequestBindingSource.Filter = "RequestTypeID = 3 And EmployeeID = " & LoginEmployeeID
                ElseIf Me.AllRadioButton.Checked Then
                    Me.POItemsRequestBindingSource.Filter = "RequestTypeID > 0 And EmployeeID = " & LoginEmployeeID
                End If
            Case 9 'Transport
                If Me.PurchasesRadioButton.Checked Then
                    Me.POItemsRequestBindingSource.Filter = "RequestTypeID = 2 And EmployeeID = " & LoginEmployeeID
                ElseIf Me.StoresRadioButton.Checked Then
                    Me.POItemsRequestBindingSource.Filter = "RequestTypeID = 1 And EmployeeID = " & LoginEmployeeID
                ElseIf Me.VehRadioButton.Checked Then
                    Me.POItemsRequestBindingSource.Filter = "RequestTypeID = 3 OR EmployeeID = " & LoginEmployeeID
                ElseIf Me.AllRadioButton.Checked Then
                    Me.POItemsRequestBindingSource.Filter = "RequestTypeID > 0 And EmployeeID = " & LoginEmployeeID
                End If
                '  Me.POItemsRequestBindingSource.Filter = "RequestTypeID = 3 OR EmployeeID = " & LoginEmployeeID
            Case Else
                If Me.PurchasesRadioButton.Checked Then
                    Me.POItemsRequestBindingSource.Filter = "RequestTypeID = 2 And EmployeeID = " & LoginEmployeeID
                ElseIf Me.StoresRadioButton.Checked Then
                    Me.POItemsRequestBindingSource.Filter = "RequestTypeID = 1 And EmployeeID = " & LoginEmployeeID
                ElseIf Me.VehRadioButton.Checked Then
                    Me.POItemsRequestBindingSource.Filter = "RequestTypeID = 3 And EmployeeID = " & LoginEmployeeID
                ElseIf Me.AllRadioButton.Checked Then
                    Me.POItemsRequestBindingSource.Filter = "RequestTypeID > 0 And EmployeeID = " & LoginEmployeeID
                End If
                ' Me.POItemsRequestBindingSource.Filter = "ProjectID > 0 And EmployeeID = " & LoginEmployeeID
        End Select


        Call GridColor()
        Call LoadItemsPORequest(0)
        Call LoadVehiclesPORequest(0)
        Call LoadServicesPORequest(0)
        Call Naming()

    End Sub
    Private Sub PurchasesRadioButton_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PurchasesRadioButton.CheckedChanged
        If FrmShown Then
            Call Filter()
        End If
    End Sub

    Private Sub StoresRadioButton_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles StoresRadioButton.CheckedChanged
        If FrmShown Then Filter()
    End Sub

    Private Sub VehRadioButton_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles VehRadioButton.CheckedChanged
        If FrmShown Then Filter()

    End Sub

    Private Sub AllRadioButton_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AllRadioButton.CheckedChanged
        If FrmShown Then Filter()

    End Sub

    Private Sub ServicesDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs)

    End Sub

    Private Sub ServicesDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs)

    End Sub

    Private Sub DelButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DelButton.Click

        If Me.POItemsRequestDataGridView.RowCount = 0 Then
            NoRecordMessage()
        Else

            Dim MyID As Integer = Me.POItemsRequestDataGridView.CurrentRow.Cells(Me.dgvPOrequestID.DisplayIndex).Value
            Dim CStatusID As Integer = Me.POItemsRequestDataGridView.CurrentRow.Cells(Me.dgvCStatusID.DisplayIndex).Value
            Dim AstatusID As Integer = Me.POItemsRequestDataGridView.CurrentRow.Cells(Me.dgvApStatusID.DisplayIndex).Value
            Dim AuStatusID As Integer = Me.POItemsRequestDataGridView.CurrentRow.Cells(Me.dgvAuStatusID.DisplayIndex).Value
            Dim CLStatusID As Integer = Me.POItemsRequestDataGridView.CurrentRow.Cells(Me.dgvClStatusID.DisplayIndex).Value
            Dim AudStatus As Integer = Me.POItemsRequestDataGridView.CurrentRow.Cells(Me.dgvAudStatusID.DisplayIndex).Value
            Dim RTypeID As Integer = Me.POItemsRequestDataGridView.CurrentRow.Cells(Me.dgvPOrequestID.DisplayIndex).Value
            Dim isPOCreated As Boolean = Me.POItemsRequestDataGridView.CurrentRow.Cells(Me.dgvPOCreated.DisplayIndex).Value
            Dim isIssued As Boolean = Me.POItemsRequestDataGridView.CurrentRow.Cells(Me.dgvIssued.DisplayIndex).Value
            Dim RByID As Integer = Me.POItemsRequestDataGridView.CurrentRow.Cells(Me.dgvRequestEmployeeID.DisplayIndex).Value

            If CStatusID <> 2 Or AstatusID <> 2 Or AuStatusID <> 2 Or CLStatusID <> 2 Then
                'if a list exists and a row is selected, start deleting
                If LoginEmployeeID = RByID Then

                    Select Case LoginGroupID

                        Case 2 'PM
                            If CStatusID = 2 Or AstatusID = 2 Or AuStatusID = 2 Or CLStatusID = 2 Then
                                System.Console.Beep()
                                MainMDI.StatusLabel.Text = "The Requisition has been Approved! You are Unable to Delete it"
                                Exit Sub
                            End If
                        Case 3 'HU
                            If AuStatusID = 2 Or CLStatusID = 2 Then
                                System.Console.Beep()
                                MainMDI.StatusLabel.Text = "The Requisition has been Approved! You are Unable to Delete it"
                                Exit Sub
                            End If

                        Case 4 'Opera
                            If AuStatusID = 2 Or CLStatusID = 2 Then
                                System.Console.Beep()
                                MainMDI.StatusLabel.Text = "The Requisition has been Approved! You are Unable to Delete it"
                                Exit Sub
                            End If

                        Case 5 'Finace
                            If CStatusID = 2 Or CLStatusID = 2 Then
                                System.Console.Beep()
                                MainMDI.StatusLabel.Text = "The Requisition has been Approved! You are Unable to Delete it"
                                Exit Sub

                            End If

                        Case 6 'PI
                            If isPOCreated Or isIssued Then
                                System.Console.Beep()
                                MainMDI.StatusLabel.Text = "The Requisition has been Approved! You are Unable to Delete it"
                                Exit Sub
                            End If

                        Case 7 'Procure
                            If CStatusID = 2 Or AstatusID = 2 Or AuStatusID = 2 Or CLStatusID = 2 Then
                                System.Console.Beep()
                                MainMDI.StatusLabel.Text = "The Requisition has been Approved! You are Unable to Delete it"
                                Exit Sub
                            End If

                        Case 8 'store 
                            If CStatusID = 2 Or AstatusID = 2 Or AuStatusID = 2 Or CLStatusID = 2 Then
                                System.Console.Beep()
                                MainMDI.StatusLabel.Text = "The Requisition has been Approved! You are Unable to Delete it"
                                Exit Sub

                            End If

                        Case 9  'transport
                            If CStatusID = 2 Or AstatusID = 2 Or AuStatusID = 2 Or CLStatusID = 2 Then
                                System.Console.Beep()
                                MainMDI.StatusLabel.Text = "The Requisition has been Approved! You are Unable to Delete it"
                                Exit Sub

                            End If

                    End Select

                    MainMDI.StatusLabel.Text = "Deleting record ... "

                    Dim result As DialogResult

                    result = MessageBox.Show("Are you sure you want to delete the current Requisition?  " & _
                    "You cannot undo once deleted.", _
                    "Delete Requisition", _
                    MessageBoxButtons.YesNo, _
                    MessageBoxIcon.Question, _
                    MessageBoxDefaultButton.Button2)

                    If result = Windows.Forms.DialogResult.Yes Then

                        Try
                            'Call procedure to delete all the Transactions 

                            Call DelPurchaseRequisition(MyID)
                            Call DelStoreRequisition(MyID)
                            Call DelVehicleRequisition(MyID)

                            Dim NewCon As New OleDbConnection(GetConString)
                            If NewCon.State = ConnectionState.Closed Then NewCon.Open()

                            Dim rows As New OleDbCommand
                            Dim mystr As String = "DELETE FROM POItemsRequest WHERE PORequestID = " & MyID
                            rows.CommandText = mystr
                            rows.Connection = NewCon
                            Dim d As Integer = rows.ExecuteNonQuery()

                            If NewCon.State = ConnectionState.Open Then NewCon.Close()

                            If d > 0 Then
                                MainMDI.StatusLabel.Text = "Record deleted successfully."
                                Call RefreshPORequests()
                            Else
                                MainMDI.StatusLabel.Text = "Problem deleting Requisition."
                            End If


                            Call LoadItemsPORequest(MyID)
                            Call LoadVehiclesPORequest(MyID)
                            Call LoadServicesPORequest(MyID)

                        Catch ex As Exception
                            MessageBox.Show("Problem deleting Requisition: " & ex.Message)
                        End Try


                    Else
                        MainMDI.StatusLabel.Text = "Delete record operation cancelled"
                    End If

                Else
                    System.Console.Beep()
                    MainMDI.StatusLabel.Text = "You have no rights to delete the Selected Requisition"

                End If

            Else
                System.Console.Beep()
                MainMDI.StatusLabel.Text = "The Selected Requisition has been Approved"

            End If
        End If
    End Sub


    Private Sub SearchButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SearchButton.Click
        ' Dim tOwnerID As Integer = GetFieldVal("TransType", "TransOwnerID", "TransTypeID = " & _TransType)
        Dim tOwnerID As Integer = 3

        Dim frm As New SearchName
        Dim result As DialogResult
        Select Case tOwnerID
            Case 2 'Customer
                frm._table = "Customer"
                frm._fields = {"CustomerID", "MemberNo", "FirstName", "Surname", "MiddleName", "Tel", "Town"}
                frm._criteria = "Surname"
            Case 3 'Supplier
                frm._table = "Employee"
                frm.dgvRefNo.HeaderText = "Company Name"
                frm.dgvRefNo.Width = 250
                frm._fields = {"EmployeeID", "CompanyName", "FirstName", "Surname", "MiddleName", "Tel", "Town"}
                frm._filter1 = "isSupplier = 1"

            Case 4 'Employee
                frm._table = "Employee"
                frm._fields = {"EmployeeID", "EmpNo", "FirstName", "Surname", "MiddleName", "Tel", "Town"}
                frm._filter1 = "isEmployee  = 1"
                frm._criteria = "FirstName"
            Case 5 'PAYE
                frm._table = "Employee"
                frm._fields = {"EmployeeID", "EmpNo", "FirstName", "MiddleName", "Surname", "Tel", "Town"}
                frm._filter1 = "isPAYE  = 1"
        End Select

        result = frm.ShowDialog
        Dim SearchID As Integer = frm._myID

        If SearchID > 0 Then
            Select Case tOwnerID
                Case 2 'Customer
                Case 3 'Supplier
                    _EmployeeID = SearchID
                    Me.SupplierComboBox.SelectedValue = _EmployeeID
                Case 4

                Case 5

            End Select

        End If

    End Sub

    Private Sub RefreshButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RefreshButton.Click
        If FrmShown Then
            Call LoadForm()
            Call LoadItemsPORequest(0)
            MainMDI.StatusLabel.Text = "Ready..."
        End If

    End Sub

    Private Sub MPESACheckBox_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MPESACheckBox.CheckedChanged
        If FrmShown And Not FrmClosing Then

            If Me.MPESACheckBox.Checked Then
                'Load the supplier dedicated for this and filter the others
                'Disbable supplier selection
                Me.SupplierComboBox.Enabled = False
                Me.SearchButton.Enabled = False
                Me.SupplierComboBox.Text = "MPESA"
                Me.InquiryBtn.Text = "MPESA Invoice/Bill"

            Else
                Me.SupplierComboBox.Enabled = True
                Me.SearchButton.Enabled = True
                Me.SupplierComboBox.Text = "-Select Supplier-"
                Me.InquiryBtn.Text = "Issue PettyCash"

            End If
        End If

    End Sub

    Private Sub PreviewReportBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PreviewReportBtn.Click

    End Sub
End Class