Imports System.Windows.Forms
Imports System.Data.OleDb
Imports System.Text.RegularExpressions
Imports System.Windows.Forms.TextBox
Imports System.Windows.Forms.ComboBox
Imports System.Data
Imports System.Data.SqlClient
Imports System.Data.SqlClient.OleDbCommand
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Imports System.Net
Imports System.Text
Imports System.IO

Public Class RequestForm

    Private _POID As Integer
    Dim PassedPOID As Integer
    Dim Journcount As Integer
    Dim docFolder As String = AppPath & "\RequestsDocuments\"
    '   Dim docFolder1 As String = AppPath & "\PaymentAttachments\"
    Dim newFile As String = ""
    Private _isPOCreated As Boolean = False
    Private _isIssued As Boolean = False

    Dim rtnProjectID As Integer = 0
    Dim rtnSubActivityID As Integer = 0

    'PL

    Dim TaxableAmt As Double = 0

    Dim Amt As Double = 0
    Dim Rate As Double = 0
    Dim Quan As Double = 0
    Dim TaxAmt As Double = 0
    Dim TaxRate As Double = 0

    Dim PLAmt As Double = 0
    Dim PLTaxAmt As Double = 0
    Dim BSTaxAmt As Double = 0
    Dim PLTaxRate As Double = 0
    Dim BSTaxRate As Double = 0

    Dim TotalAmt As Double = 0
    Dim PLTotalAmt As Double = 0
    Dim BSTotalAmt As Double = 0

    Dim TotalAmtNoDisc As Double = 0
    Dim BSTotalAmtNoDisc As Double = 0
    Dim BSTaxAmtNoDisc As Double = 0


    Dim PLdJPLID As Integer
    Dim PLdJID As Integer
    Dim PLdDesc As Integer
    Dim PLdAct As Integer
    Dim PLdAmt As Integer
    Dim PLdTax As Integer
    Dim PLdTAmt As Integer
    Dim PLdDrCr As Integer
    Dim PLdRecon As Integer
    Dim PLdLUpdated As Integer
    Dim PLdGrantID As Integer

    Dim PLdBal As Integer
    Dim PLdSpent As Integer
    Dim PLdBudget As Integer
    Dim f As New FillClass


    Public Property DataSource() As MainDataSet
        Get
            Return MyDataSet
        End Get
        Set(ByVal value As MainDataSet)
            MyDataSet = value
        End Set
    End Property

    Public Property POID() As Integer
        Get
            Return _POID
        End Get
        Set(ByVal value As Integer)
            _POID = value
        End Set
    End Property

    Public Property POCreated() As Boolean
        Get
            Return _isPOCreated
        End Get
        Set(ByVal value As Boolean)
            _isPOCreated = value
        End Set
    End Property

    Public Property Issued() As Boolean
        Get
            Return _isIssued
        End Get
        Set(ByVal value As Boolean)
            _isIssued = value
        End Set
    End Property

    Dim FrmShown As Boolean = False

    Private Sub RequestForm_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed
        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready..."
    End Sub

    Private Sub RequestForm_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown
        FrmShown = True
        Call IndexAssignment()
        If LoginGroupID = 10 Then
            Me.SaveButton.Enabled = False
        End If


    End Sub

    Private Sub LoadForm()

        'Me.VehicleItemsBindingSource.Filter = "ItemTypeID = 3"
        ItemsItemsBindingSource.Filter = "ItemTypeID = 2 OR (ItemTypeID = 1 AND PymtMethodID = 4)"
        Me.ItemsTableAdapter.Fill(Me.MyDataSet.Items)
        Me.ItemTypesTableAdapter.Fill(Me.MyDataSet.ItemTypes)
        Me.CurrencyTableAdapter.Fill(Me.MyDataSet.Currency)
        Me.ProjectsTableAdapter.Fill(Me.MyDataSet.Projects)
        Me.POItemsRequestStatusTableAdapter.Fill(Me.MyDataSet.POItemsRequestStatus)
        Me.PORequestTypeTableAdapter.Fill(Me.MyDataSet.PORequestType)
        Me.AccountsTableAdapter.Fill(Me.MyDataSet.Accounts)
        Me.BasisTableAdapter.Fill(Me.MyDataSet.Basis)
        Me.TaxCodeTableAdapter.Fill(Me.MyDataSet.TaxCode)

        Call LoadGrids()

    End Sub

    Dim ValDepartmentID As Integer = 0

    Private Sub RequestForm_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.UsersTableAdapter.Fill(Me.MyDataSet.Users)

        Me.BasisTableAdapter.Fill(Me.MyDataSet.Basis)
        Me.TaxCodeTableAdapter.Fill(Me.MyDataSet.TaxCode)
        Dim RTypeID As Integer = Me.RequestTypeComboBox.SelectedValue

        If LoginGroupID = 2 Then
            If RoleID = 1 Then 'Admin
                ItemsItemsBindingSource.Filter = "ItemTypeID = 2 OR (ItemTypeID = 1 AND PymtMethodID = 4)"
            Else
                ItemsItemsBindingSource.Filter = "ItemTypeID = 2 OR (ItemTypeID = 1 AND PymtMethodID = 4)"

            End If
        Else
            ItemsItemsBindingSource.Filter = "ItemTypeID = 2 OR (ItemTypeID = 1 AND PymtMethodID = 4)"
        End If

        Me.DepartmentBindingSource.Filter = "DepartID > 0"
        Me.ItemsTableAdapter.Fill(Me.MyDataSet.Items)
        Me.ItemTypesTableAdapter.Fill(Me.MyDataSet.ItemTypes)
        Me.CurrencyTableAdapter.Fill(Me.MyDataSet.Currency)
        Me.ProjectsTableAdapter.Fill(Me.MyDataSet.Projects)
        Me.POItemsRequestStatusTableAdapter.Fill(Me.MyDataSet.POItemsRequestStatus)
        Me.PORequestTypeTableAdapter.Fill(Me.MyDataSet.PORequestType)
        Me.BranchesTableAdapter.Fill(Me.MyDataSet.Branches)
        Me.DepartmentTableAdapter.Fill(Me.MyDataSet.Department)
        Me.AccountsTableAdapter.Fill(Me.MyDataSet.Accounts)
        Me.LocationsTableAdapter.Fill(Me.MyDataSet.Locations)
        Me.PONamesTableAdapter.Fill(Me.MyDataSet.PONames)


        Me.UserIDTextBox.Text = 0
        Me.DepartmentIDTextBox.Text = 0

        Me.PIRequestStatusBindingSource.Filter = "StatusID <> 4"
        If _POID > 0 Then

            'fill tableadapter 
            Me.POItemsRequestTableAdapter.Fill(Me.MyDataSet.POItemsRequest)

            With Me.POItemsRequestBindingSource
                .DataSource = MyDataSet
                .DataMember = "POItemsRequest"
                .Filter = "PORequestID = " & _POID.ToString()
                .ResetBindings(True)
            End With

            '  Me.RequestTypeComboBox.Enabled = False


            Call LoadItemsPORequest(_POID)
            '  Call GetTotals()

            'test the code here to invalidate a grid
            ValDepartmentID = Me.DeptComboBox.Tag

        Else

            Me.RequestTypeComboBox.Enabled = True
            Call LoadItemsPORequest(0)

            Me.RequestTypeComboBox.SelectedIndex = 1
            Me.CountyComboBox.SelectedIndex = 3

            'Me.TripGroupBox.Visible = False
            'Me.TripLabel.Visible = False

            Me.DaysTextBox.Text = 0
            Me.isPetrolCheckBox.Checked = False
            Me.KmTextBox.Text = 0
            Me.lperkmTextBox.Text = 0
            Me.FuelLitresTextBox.Text = 0
            Me.FuelRateTextBox.Text = 0
            Me.OilLitresTextBox.Text = 0
            Me.OilRateTextBox.Text = 0
            Me.FuelOilBudgetTextBox.Text = 0
            Me.DSABudgetTextBox.Text = 0
            Me.ContingencyBudgetTextBox.Text = 0
            Me.TotalBudgetTextBox.Text = 0


            'Control Tabs

        End If

        '   Me.PONamesBindingSource.Filter = "PIID = " & _POID
        '  Me.POBudgetAllocationBindingSource.Filter = "PIID = " & _POID
        '  Me.POEventsAllocationBindingSource.Filter = "PIID = " & _POID

        Call LoadPManagerList()
        Call LoadFinanceList()
        Call LoadHoUnitList()
        Call LoadInvestigatorList()
        Call LoadOManagerList()
        Call ControlsCheck()

        f.FillCombo(Me.DeptComboBox, "Employee", "EmployeeID", ValDepartmentID, "CompanyName", "isSupplier = True", False, True, True, "Department")


        Call LoadGrids()
        'Load images and Documents
        Call LoadImage()

        Call CalculateTotals()


        If Me.isPetrolCheckBox.Checked Then Me.isPetrolComboBox.SelectedIndex = 0 Else Me.isPetrolComboBox.SelectedIndex = 1

        If LoginGroupID = 10 Then
            Me.SaveButton.Enabled = False
        End If


    End Sub

    Private Sub IndexAssignment()



    End Sub

    Private Sub RequestTypeComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RequestTypeComboBox.SelectedIndexChanged

        If Not FrmShown Then Exit Sub
        If Me.RequestTypeComboBox.SelectedIndex > -1 Then 'Reset all the Grids if new
            If _POID = 0 Then
                Me.ItemDataGridView.Rows.Clear()

            End If


            Me.TabControl.TabPages.Remove(Me.ItemsTabPage)
            Me.TabControl.TabPages.Remove(Me.DocTabPage)
            Me.TabControl.Visible = True
            Me.TotalAmtPanel.Visible = False

            Select Case Me.RequestTypeComboBox.SelectedValue

                Case 1 'stores 

                    Me.PrinInvestApprovalComboBox.Enabled = False
                    Me.PrinInvestRichTextBox.Enabled = False
                    Me.PrinInvestApprovalComboBox.Enabled = False
                    'Me.PrinInvestApprovalComboBox.SelectedIndex = -1
                    'Me.PrinInvestApprovalComboBox.Text = "Pending"

                    Me.FinanceApprovalComboBox.Enabled = False
                    Me.FinanceRichTextBox.Enabled = False
                    Me.FinanceApprovalComboBox.Enabled = False
                    'Me.FinanceApprovalComboBox.SelectedIndex = -1
                    'Me.FinanceApprovalComboBox.Text = "Pending"

                    Me.FinanceComboBox.Enabled = False
                    'Me.FinanceComboBox.SelectedIndex = -1
                    'Me.FinanceComboBox.Text = "-Select Finance Officer-"

                    Me.PrinInvestigatorComboBox.Enabled = False
                    'Me.PrinInvestigatorComboBox.SelectedIndex = -1
                    'Me.PrinInvestigatorComboBox.Text = "-Select ElderInCharge(Treasury)-"

                    'Me.TabControl.TabPages.Remove(Me.VehiclesTabPage)
                    'Me.TabControl.TabPages.Remove(Me.ServiceTabPage)
                    Me.TabControl.TabPages.Add(Me.ItemsTabPage)
                    Me.TabControl.TabPages.Add(Me.DocTabPage)
                    'Me.TripGroupBox.Visible = False
                    'Me.TripLabel.Visible = False
                    Me.BudgetAllocationGridView.Visible = False
                    Me.TotalAmtPanel.Visible = True

                Case 2 'purchase

                    Me.PrinInvestApprovalComboBox.Enabled = True
                    Me.PrinInvestRichTextBox.Enabled = True
                    Me.PrinInvestApprovalComboBox.Enabled = True

                    Me.FinanceApprovalComboBox.Enabled = True
                    Me.FinanceRichTextBox.Enabled = True
                    Me.FinanceApprovalComboBox.Enabled = True

                    Me.FinanceComboBox.Enabled = True

                    Me.PrinInvestigatorComboBox.Enabled = True

                    If LoginGroupID = 5 Then
                        Me.TabControl.TabPages.Add(Me.ItemsTabPage)
                        Me.TabControl.TabPages.Add(Me.DocTabPage)

                    Else
                        Me.TabControl.TabPages.Add(Me.ItemsTabPage)
                        Me.TabControl.TabPages.Add(Me.DocTabPage)


                    End If

                    Me.BudgetAllocationGridView.Visible = True
                    Me.TotalAmtPanel.Visible = True

                Case 3 'vehicle 

                    Me.PrinInvestApprovalComboBox.Enabled = False
                    Me.PrinInvestRichTextBox.Enabled = False
                    Me.PrinInvestApprovalComboBox.Enabled = False
                    Me.FinanceApprovalComboBox.Enabled = False
                    Me.FinanceRichTextBox.Enabled = False
                    Me.FinanceApprovalComboBox.Enabled = False
                    'Me.FinanceApprovalComboBox.SelectedIndex = -1
                    'Me.FinanceApprovalComboBox.Text = "Pending"

                    Me.FinanceComboBox.Enabled = False
                    'Me.FinanceComboBox.SelectedIndex = -1
                    'Me.FinanceComboBox.Text = "-Select Finance Officer-"

                    Me.PrinInvestigatorComboBox.Enabled = False
                    'Me.PrinInvestigatorComboBox.SelectedIndex = -1
                    'Me.PrinInvestigatorComboBox.Text = "-Select ElderInCharge(Treasury)-"

                    'Me.TabControl.TabPages.Remove(Me.ServiceTabPage)
                    'Me.TabControl.TabPages.Remove(Me.ItemsTabPage)
                    Me.TabControl.TabPages.Add(Me.DocTabPage)
                    'Me.TripGroupBox.Visible = True
                    'Me.TripLabel.Visible = True
                    Me.BudgetAllocationGridView.Visible = True
                    Me.TotalAmtPanel.Visible = False


            End Select

            Call ControlsCheck()

        End If

    End Sub

    Private Sub LoadGrids()

        If Me.RequestTypeComboBox.SelectedIndex > -1 Then

            Me.TabControl.TabPages.Remove(Me.ItemsTabPage)
            Me.TabControl.TabPages.Remove(Me.DocTabPage)

            Select Case Me.RequestTypeComboBox.SelectedValue

                Case 1 'stores 

                    Me.PrinInvestApprovalComboBox.Enabled = False
                    Me.PrinInvestRichTextBox.Enabled = False
                    Me.PrinInvestApprovalComboBox.Enabled = False
                    'Me.PrinInvestApprovalComboBox.SelectedIndex = -1
                    'Me.PrinInvestApprovalComboBox.Text = "Pending"

                    Me.FinanceApprovalComboBox.Enabled = False
                    Me.FinanceRichTextBox.Enabled = False
                    Me.FinanceApprovalComboBox.Enabled = False
                    'Me.FinanceApprovalComboBox.SelectedIndex = -1
                    'Me.FinanceApprovalComboBox.Text = "Pending"

                    Me.FinanceComboBox.Enabled = False
                    'Me.FinanceComboBox.SelectedIndex = -1
                    'Me.FinanceComboBox.Text = "-Select Finance Officer-"

                    Me.PrinInvestigatorComboBox.Enabled = False
                    'Me.PrinInvestigatorComboBox.SelectedIndex = -1
                    'Me.PrinInvestigatorComboBox.Text = "-Select ElderInCharge(Treasury)-"
                    Me.TabControl.Visible = True
                    Me.TabControl.TabPages.Add(Me.ItemsTabPage)
                    Me.TabControl.TabPages.Add(Me.DocTabPage)


                Case 2 'purchase

                    Me.PrinInvestApprovalComboBox.Enabled = True
                    Me.PrinInvestRichTextBox.Enabled = True
                    Me.PrinInvestApprovalComboBox.Enabled = True

                    Me.FinanceApprovalComboBox.Enabled = True
                    Me.FinanceRichTextBox.Enabled = True
                    Me.FinanceApprovalComboBox.Enabled = True

                    Me.FinanceComboBox.Enabled = True
                    'Me.FinanceComboBox.SelectedIndex = -1
                    'Me.FinanceComboBox.Text = "-Select Finance Officer-"

                    Me.PrinInvestigatorComboBox.Enabled = True
                    'Me.PrinInvestigatorComboBox.SelectedIndex = -1
                    'Me.PrinInvestigatorComboBox.Text = "-Select ElderInCharge(Treasury)-"
                    If LoginGroupID = 5 Then
                        Me.TabControl.TabPages.Add(Me.ItemsTabPage)
                        Me.TabControl.TabPages.Add(Me.DocTabPage)


                    Else
                        Me.TabControl.TabPages.Add(Me.ItemsTabPage)
                        Me.TabControl.TabPages.Add(Me.DocTabPage)


                    End If
                    Me.TabControl.Visible = True

                Case 3 'vehicle 

                    Me.PrinInvestApprovalComboBox.Enabled = False
                    Me.PrinInvestRichTextBox.Enabled = False
                    Me.PrinInvestApprovalComboBox.Enabled = False
                    'Me.PrinInvestApprovalComboBox.SelectedIndex = -1
                    'Me.PrinInvestApprovalComboBox.Text = "Pending"

                    Me.FinanceApprovalComboBox.Enabled = False
                    Me.FinanceRichTextBox.Enabled = False
                    Me.FinanceApprovalComboBox.Enabled = False
                    'Me.FinanceApprovalComboBox.SelectedIndex = -1
                    'Me.FinanceApprovalComboBox.Text = "Pending"

                    Me.FinanceComboBox.Enabled = False
                    'Me.FinanceComboBox.SelectedIndex = -1
                    'Me.FinanceComboBox.Text = "-Select Finance Officer-"

                    Me.PrinInvestigatorComboBox.Enabled = False
                    'Me.PrinInvestigatorComboBox.SelectedIndex = -1
                    'Me.PrinInvestigatorComboBox.Text = "-Select ElderInCharge(Treasury)-"
                    Me.TabControl.Visible = True

                    Me.TabControl.TabPages.Add(Me.DocTabPage)
                    Me.TotalAmtPanel.Visible = False

            End Select

            Call ControlsCheck()
        End If

    End Sub

    Private Sub ControlsCheck()

        Select Case LoginGroupID


            Case 1 'Staff
                System.Console.Beep()
                MainMDI.StatusLabel.Text = "Not Permitted"

            Case 2 ' Programme Officer

                Me.HoUComboBox.Enabled = False
                Me.HOULabel.Enabled = False
                Me.HoUApprovalComboBox.Enabled = False
                Me.HOURichTextBox.Enabled = False
                Me.OperationsRichTextBox.Enabled = False
                Me.OperApprovalComboBox.Enabled = False
                Me.OperationsComboBox.Enabled = False
                Me.OperationsLabel.Enabled = False
                Me.FinanceApprovalComboBox.Enabled = False
                Me.FinanceComboBox.Enabled = False
                Me.FinanceLabel.Enabled = False
                Me.FinanceRichTextBox.Enabled = False
                Me.PILabel.Enabled = False
                Me.PrinInvestigatorComboBox.Enabled = False
                Me.PrinInvestApprovalComboBox.Enabled = False
                Me.PrinInvestRichTextBox.Enabled = False

                If _isIssued Or _isPOCreated Then

                    Me.PONoTextBox.Enabled = False
                    Me.ProgManagerComboBox.Enabled = False
                    Me.ReDateTimePicker.Enabled = False
                    Me.RequiredByDateTimePicker.Enabled = False

                Else
                    Me.PONoTextBox.Enabled = True
                    Me.ProgManagerComboBox.Enabled = False
                    Me.ReDateTimePicker.Enabled = True
                    Me.RequiredByDateTimePicker.Enabled = True
                End If

                Me.HoUDateTimePicker.Enabled = False
                Me.OperationsDateTimePicker.Enabled = False
                Me.FinaceDateTimePicker.Enabled = False
                Me.PIDateTimePicker.Enabled = False

            Case 3 'Departmental Leader

                If _isIssued Or _isPOCreated Then
                    Me.HoUComboBox.Enabled = False
                    Me.HOULabel.Enabled = False
                    Me.HoUApprovalComboBox.Enabled = False
                    Me.HOURichTextBox.Enabled = False
                    Me.HoUDateTimePicker.Enabled = False
                    Me.SaveButton.Enabled = False

                    Me.ReDateTimePicker.Enabled = False
                    Me.RequiredByDateTimePicker.Enabled = False
                    Me.RequestTypeComboBox.Enabled = False

                Else
                    Me.HoUComboBox.Enabled = False
                    Me.HOULabel.Enabled = True
                    Me.HoUApprovalComboBox.Enabled = True
                    Me.HOURichTextBox.Enabled = True
                    Me.HoUDateTimePicker.Enabled = True
                    Me.SaveButton.Enabled = True

                    Me.ReDateTimePicker.Enabled = True
                    Me.RequiredByDateTimePicker.Enabled = True
                    If Me.SaveButton.Enabled = True Then Me.RequestTypeComboBox.Enabled = True Else Me.RequestTypeComboBox.Enabled = False

                End If

                Me.OperationsRichTextBox.Enabled = False
                Me.OperApprovalComboBox.Enabled = False
                Me.OperationsComboBox.Enabled = False
                Me.OperationsLabel.Enabled = False
                Me.FinanceApprovalComboBox.Enabled = False
                Me.FinanceComboBox.Enabled = False
                Me.FinanceLabel.Enabled = False
                Me.FinanceRichTextBox.Enabled = False
                Me.PILabel.Enabled = False
                Me.PrinInvestigatorComboBox.Enabled = False
                Me.PrinInvestApprovalComboBox.Enabled = False
                Me.PrinInvestRichTextBox.Enabled = False

                Me.PONoTextBox.Enabled = False
                Me.ProgManagerComboBox.Enabled = False
                'Me.ReDateTimePicker.Enabled = False
                'Me.RequiredByDateTimePicker.Enabled = False

                Me.OperationsDateTimePicker.Enabled = False
                Me.FinaceDateTimePicker.Enabled = False
                Me.PIDateTimePicker.Enabled = False

            Case 4 ' Operations
                Me.HoUComboBox.Enabled = False
                Me.HOULabel.Enabled = False
                Me.HoUApprovalComboBox.Enabled = False
                Me.HOURichTextBox.Enabled = False

                If _isIssued Or _isPOCreated Then
                    Me.OperationsRichTextBox.Enabled = False
                    Me.OperApprovalComboBox.Enabled = False
                    Me.OperationsComboBox.Enabled = False
                    Me.OperationsLabel.Enabled = False
                    Me.OperationsDateTimePicker.Enabled = False
                    Me.SaveButton.Enabled = False

                    Me.ReDateTimePicker.Enabled = False
                    Me.RequiredByDateTimePicker.Enabled = False
                    Me.RequestTypeComboBox.Enabled = False
                Else
                    Me.OperationsRichTextBox.Enabled = True
                    Me.OperApprovalComboBox.Enabled = True
                    Me.OperationsComboBox.Enabled = False
                    Me.OperationsLabel.Enabled = True
                    Me.OperationsDateTimePicker.Enabled = True
                    Me.SaveButton.Enabled = True


                    Me.ReDateTimePicker.Enabled = True
                    Me.RequiredByDateTimePicker.Enabled = True
                    If isNewReq Then Me.RequestTypeComboBox.Enabled = True Else Me.RequestTypeComboBox.Enabled = False

                End If


                Me.FinanceApprovalComboBox.Enabled = False
                Me.FinanceComboBox.Enabled = False
                Me.FinanceLabel.Enabled = False
                Me.FinanceRichTextBox.Enabled = False
                Me.PILabel.Enabled = False
                Me.PrinInvestigatorComboBox.Enabled = False
                Me.PrinInvestApprovalComboBox.Enabled = False
                Me.PrinInvestRichTextBox.Enabled = False

                Me.PONoTextBox.Enabled = False
                Me.ProgManagerComboBox.Enabled = False
                'Me.ReDateTimePicker.Enabled = False
                'Me.RequiredByDateTimePicker.Enabled = False

                Me.HoUDateTimePicker.Enabled = False
                Me.FinaceDateTimePicker.Enabled = False
                Me.PIDateTimePicker.Enabled = False


            Case 5 'Finance
                Me.HoUComboBox.Enabled = False
                Me.HOULabel.Enabled = False
                Me.HoUApprovalComboBox.Enabled = False
                Me.HOURichTextBox.Enabled = False
                Me.OperationsRichTextBox.Enabled = False
                Me.OperApprovalComboBox.Enabled = False
                Me.OperationsComboBox.Enabled = False
                Me.OperationsLabel.Enabled = False

                If _isIssued Or _isPOCreated Then
                    Me.FinanceApprovalComboBox.Enabled = False
                    Me.FinanceComboBox.Enabled = False
                    Me.FinanceLabel.Enabled = False
                    Me.FinanceRichTextBox.Enabled = False
                    Me.FinaceDateTimePicker.Enabled = False
                    Me.SaveButton.Enabled = False

                    Me.ReDateTimePicker.Enabled = False
                    Me.RequiredByDateTimePicker.Enabled = False
                    Me.RequestTypeComboBox.Enabled = False

                Else
                    Me.FinanceApprovalComboBox.Enabled = True
                    Me.FinanceComboBox.Enabled = False
                    Me.FinanceLabel.Enabled = True
                    Me.FinanceRichTextBox.Enabled = True
                    Me.FinaceDateTimePicker.Enabled = True
                    Me.SaveButton.Enabled = True

                    Me.ReDateTimePicker.Enabled = True
                    Me.RequiredByDateTimePicker.Enabled = True
                    If isNewReq Then Me.RequestTypeComboBox.Enabled = True Else Me.RequestTypeComboBox.Enabled = False

                End If


                Me.PILabel.Enabled = False
                Me.PrinInvestigatorComboBox.Enabled = False
                Me.PrinInvestApprovalComboBox.Enabled = False
                Me.PrinInvestRichTextBox.Enabled = False

                Me.PONoTextBox.Enabled = False
                Me.ProgManagerComboBox.Enabled = False

                Me.HoUDateTimePicker.Enabled = False
                Me.OperationsDateTimePicker.Enabled = False
                Me.PIDateTimePicker.Enabled = False

            Case 6 'ElderInCharge(Treasury)
                Me.HoUComboBox.Enabled = False
                Me.HOULabel.Enabled = False
                Me.HoUApprovalComboBox.Enabled = False
                Me.HOURichTextBox.Enabled = False
                Me.OperationsRichTextBox.Enabled = False
                Me.OperApprovalComboBox.Enabled = False
                Me.OperationsComboBox.Enabled = False
                Me.OperationsLabel.Enabled = False
                Me.FinanceApprovalComboBox.Enabled = False
                Me.FinanceComboBox.Enabled = False
                Me.FinanceLabel.Enabled = False
                Me.FinanceRichTextBox.Enabled = False

                If _isIssued Or _isPOCreated Then
                    Me.PILabel.Enabled = False
                    Me.PrinInvestigatorComboBox.Enabled = False
                    Me.PrinInvestApprovalComboBox.Enabled = False
                    Me.PrinInvestRichTextBox.Enabled = False
                    Me.PIDateTimePicker.Enabled = False
                    Me.SaveButton.Enabled = False

                Else
                    Me.PILabel.Enabled = True
                    Me.PrinInvestigatorComboBox.Enabled = False
                    Me.PrinInvestApprovalComboBox.Enabled = True
                    Me.PrinInvestRichTextBox.Enabled = True
                    Me.PIDateTimePicker.Enabled = True
                    Me.SaveButton.Enabled = True
                    If isNewReq Then Me.RequestTypeComboBox.Enabled = True Else Me.RequestTypeComboBox.Enabled = False

                End If


                Me.PONoTextBox.Enabled = False
                Me.ProgManagerComboBox.Enabled = False
                Me.ReDateTimePicker.Enabled = False
                Me.RequiredByDateTimePicker.Enabled = False

                Me.HoUDateTimePicker.Enabled = False
                Me.OperationsDateTimePicker.Enabled = False
                Me.FinaceDateTimePicker.Enabled = False

            Case 7 'Proc
                Me.HoUComboBox.Enabled = False
                Me.HOULabel.Enabled = False
                Me.HoUApprovalComboBox.Enabled = False
                Me.HOURichTextBox.Enabled = False
                Me.OperationsRichTextBox.Enabled = False
                Me.OperApprovalComboBox.Enabled = False
                Me.OperationsComboBox.Enabled = False
                Me.OperationsLabel.Enabled = False
                Me.FinanceApprovalComboBox.Enabled = False
                Me.FinanceComboBox.Enabled = False
                Me.FinanceLabel.Enabled = False
                Me.FinanceRichTextBox.Enabled = False
                Me.PILabel.Enabled = False
                Me.PrinInvestigatorComboBox.Enabled = False
                Me.PrinInvestApprovalComboBox.Enabled = False
                Me.PrinInvestRichTextBox.Enabled = False

                If _isIssued Or _isPOCreated Then

                    Me.PONoTextBox.Enabled = False
                    Me.ProgManagerComboBox.Enabled = False
                    Me.ReDateTimePicker.Enabled = False
                    Me.RequiredByDateTimePicker.Enabled = False
                    Me.RequestTypeComboBox.Enabled = False
                Else
                    Me.PONoTextBox.Enabled = True
                    Me.ProgManagerComboBox.Enabled = False
                    Me.ReDateTimePicker.Enabled = True
                    Me.RequiredByDateTimePicker.Enabled = True
                    Me.RequestTypeComboBox.Enabled = True
                End If

                Me.HoUDateTimePicker.Enabled = False
                Me.OperationsDateTimePicker.Enabled = False
                Me.FinaceDateTimePicker.Enabled = False
                Me.PIDateTimePicker.Enabled = False

            Case 8 'Store
                Me.HoUComboBox.Enabled = False
                Me.HOULabel.Enabled = False
                Me.HoUApprovalComboBox.Enabled = False
                Me.HOURichTextBox.Enabled = False
                Me.OperationsRichTextBox.Enabled = False
                Me.OperApprovalComboBox.Enabled = False
                Me.OperationsComboBox.Enabled = False
                Me.OperationsLabel.Enabled = False
                Me.FinanceApprovalComboBox.Enabled = False
                Me.FinanceComboBox.Enabled = False
                Me.FinanceLabel.Enabled = False
                Me.FinanceRichTextBox.Enabled = False
                Me.PILabel.Enabled = False
                Me.PrinInvestigatorComboBox.Enabled = False
                Me.PrinInvestApprovalComboBox.Enabled = False
                Me.PrinInvestRichTextBox.Enabled = False

                If _isIssued Or _isPOCreated Then

                    Me.PONoTextBox.Enabled = False
                    Me.ProgManagerComboBox.Enabled = False
                    Me.ReDateTimePicker.Enabled = False
                    Me.RequiredByDateTimePicker.Enabled = False
                    Me.RequestTypeComboBox.Enabled = False
                Else
                    Me.PONoTextBox.Enabled = True
                    Me.ProgManagerComboBox.Enabled = False
                    Me.ReDateTimePicker.Enabled = True
                    Me.RequiredByDateTimePicker.Enabled = True
                    Me.RequestTypeComboBox.Enabled = True
                End If

                Me.HoUDateTimePicker.Enabled = False
                Me.OperationsDateTimePicker.Enabled = False
                Me.FinaceDateTimePicker.Enabled = False
                Me.PIDateTimePicker.Enabled = False


            Case 9 'Transport
                Me.HoUComboBox.Enabled = False
                Me.HOULabel.Enabled = False
                Me.HoUApprovalComboBox.Enabled = False
                Me.HOURichTextBox.Enabled = False
                Me.OperationsRichTextBox.Enabled = False
                Me.OperApprovalComboBox.Enabled = False
                Me.OperationsComboBox.Enabled = False
                Me.OperationsLabel.Enabled = False
                Me.FinanceApprovalComboBox.Enabled = False
                Me.FinanceComboBox.Enabled = False
                Me.FinanceLabel.Enabled = False
                Me.FinanceRichTextBox.Enabled = False
                Me.PILabel.Enabled = False
                Me.PrinInvestigatorComboBox.Enabled = False
                Me.PrinInvestApprovalComboBox.Enabled = False
                Me.PrinInvestRichTextBox.Enabled = False

                If _isIssued Or _isPOCreated Then

                    Me.PONoTextBox.Enabled = False
                    Me.ProgManagerComboBox.Enabled = False
                    Me.ReDateTimePicker.Enabled = False
                    Me.RequiredByDateTimePicker.Enabled = False
                    Me.RequestTypeComboBox.Enabled = False
                Else
                    Me.PONoTextBox.Enabled = True
                    Me.ProgManagerComboBox.Enabled = False
                    Me.ReDateTimePicker.Enabled = True
                    Me.RequiredByDateTimePicker.Enabled = True
                    Me.RequestTypeComboBox.Enabled = True
                End If

                Me.HoUDateTimePicker.Enabled = False
                Me.OperationsDateTimePicker.Enabled = False
                Me.FinaceDateTimePicker.Enabled = False
                Me.PIDateTimePicker.Enabled = False

            Case Else

                Me.HoUComboBox.Enabled = False
                Me.HOULabel.Enabled = False
                Me.HoUApprovalComboBox.Enabled = False
                Me.HOURichTextBox.Enabled = False
                Me.OperationsRichTextBox.Enabled = False
                Me.OperApprovalComboBox.Enabled = False
                Me.OperationsComboBox.Enabled = False
                Me.OperationsLabel.Enabled = False
                Me.FinanceApprovalComboBox.Enabled = False
                Me.FinanceComboBox.Enabled = False
                Me.FinanceLabel.Enabled = False
                Me.FinanceRichTextBox.Enabled = False
                Me.PILabel.Enabled = False
                Me.PrinInvestigatorComboBox.Enabled = False
                Me.PrinInvestApprovalComboBox.Enabled = False
                Me.PrinInvestRichTextBox.Enabled = False

                Me.HoUDateTimePicker.Enabled = False
                Me.OperationsDateTimePicker.Enabled = False
                Me.FinaceDateTimePicker.Enabled = False
                Me.PONoTextBox.Enabled = False
                Me.ProgManagerComboBox.Enabled = False
                Me.ReDateTimePicker.Enabled = False
                Me.RequiredByDateTimePicker.Enabled = False
                Me.PIDateTimePicker.Enabled = False

        End Select

    End Sub

#Region "LoadLists"

    Private Sub LoadPManagerList()

        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)
        Dim _MangerID As Integer = 0
        Dim item As ListItem 'this is a class file
        Dim myRow As MainDataSet.EmployeeRow
        Dim SuppCount As Integer = 0
        Try
            If Me.ProgManagerComboBox.Tag Is DBNull.Value Then Me.ProgManagerComboBox.Tag = 0
            If Me.ProgManagerComboBox.Tag Is Nothing Then Me.ProgManagerComboBox.Tag = 0
            If LoginGroupID = 2 Then _MangerID = LoginEmployeeID Else _MangerID = Me.ProgManagerComboBox.Tag
            Me.ProgManagerComboBox.Items.Clear()
            Me.ProgManagerComboBox.BeginUpdate()

            Dim selIndex As Integer = 0

            For Each myRow In Me.MyDataSet.Tables("Employee").Select("isEmployee = True", "isEmployee DESC")

                Dim coNam As String = ""
                Dim FNam As String = ""
                Dim SNam As String = ""
                Dim MNam As String = ""
                Dim EmpNo As String = ""
                If myRow.IsCompanyNameNull = False Then coNam = myRow.CompanyName
                If myRow.IsFirstNameNull = False Then FNam = myRow.FirstName
                If myRow.IsSurnameNull = False Then SNam = myRow.Surname
                If myRow.IsMiddleNameNull = False Then MNam = myRow.MiddleName
                If myRow.IsEmpNoNull = False Then EmpNo = myRow.EmpNo
                Dim myName As String = SNam & " " & FNam & " " & MNam

                ' Add item to combobox
                item = New ListItem(myName, myRow.EmployeeID)

                SuppCount += 1
                If myRow.EmployeeID = _MangerID Then selIndex = SuppCount

                Me.ProgManagerComboBox.Items.Add(item)

            Next

            Me.ProgManagerComboBox.EndUpdate()

            If _MangerID > 0 Then
                Me.ProgManagerComboBox.SelectedIndex = selIndex - 1
            Else
                Me.ProgManagerComboBox.SelectedIndex = -1
                Me.ProgManagerComboBox.Text = "-Employee Name-"

            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load Employee", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End Try

    End Sub

    Private Function GetCurrentPMangerID() As Integer

        If Me.ProgManagerComboBox.SelectedIndex = -1 Then
            Return -1
        Else
            Return CType(CType(Me.ProgManagerComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function
    Private Sub LoadHoUnitList()

        '  Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)
        Me.UsersTableAdapter.Fill(Me.MyDataSet.Users)
        Dim _HOUID As Integer = 0
        Dim item As ListItem 'this is a class file
        ' Dim myRow As MainDataSet.EmployeeRow
        Dim myRow As MainDataSet.UsersRow
        Dim SuppCount As Integer = 0
        Try
            If Me.HoUComboBox.Tag Is DBNull.Value Then Me.HoUComboBox.Tag = 0
            If Me.HoUComboBox.Tag Is Nothing Then Me.HoUComboBox.Tag = 0
            ' _HOUID = Me.HoUComboBox.Tag
            '  If LoginGroupID = 3 Then _HOUID = LoginEmployeeID Else _HOUID = Me.HoUComboBox.Tag
            If LoginGroupID = 3 Then _HOUID = LoginStaffID Else _HOUID = Me.HoUComboBox.Tag

            Me.HoUComboBox.Items.Clear()
            Me.HoUComboBox.BeginUpdate()

            Dim selIndex As Integer = 0

            For Each myRow In Me.MyDataSet.Tables("Users").Select("UsersID > 0", "FirstName ASC")

                ' For Each myRow In Me.MyDataSet.Tables("Employee").Select("isEmployee = True", "isEmployee DESC")

                Dim coNam As String = ""
                Dim FNam As String = ""
                Dim SNam As String = ""
                Dim MNam As String = ""
                Dim EmpNo As String = ""
                '   If myRow.IsCompanyNameNull = False Then coNam = myRow.CompanyName
                If myRow.IsFirstNameNull = False Then FNam = myRow.FirstName
                If myRow.IsSurnameNull = False Then SNam = myRow.Surname
                '  If myRow.IsMiddleNameNull = False Then MNam = myRow.MiddleName
                '  If myRow.IsEmpNoNull = False Then EmpNo = myRow.EmpNo
                Dim myName As String = SNam & " " & FNam & " " & MNam

                ' Add item to combobox
                'item = New ListItem(myName, myRow.EmployeeID)
                item = New ListItem(myName, myRow.UsersID)

                SuppCount += 1
                '    If myRow.EmployeeID = _HOUID Then selIndex = SuppCount
                If myRow.UsersID = _HOUID Then selIndex = SuppCount

                Me.HoUComboBox.Items.Add(item)

            Next

            Me.HoUComboBox.EndUpdate()

            If _HOUID > 0 Then
                Me.HoUComboBox.SelectedIndex = selIndex - 1
            Else
                Me.HoUComboBox.SelectedIndex = -1
                Me.HoUComboBox.Text = "-Select Departmental Leader-"

            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load Departmental Lead", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End Try

    End Sub

    Public Function GetCurrentHoUID() As Integer

        If Me.HoUComboBox.SelectedIndex = -1 Then
            Return -1
        Else
            Return CType(CType(Me.HoUComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function

    Public Sub LoadOManagerList()

        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)
        Dim count As Integer = 0
        Dim _OmanagerID As Integer = 0
        Dim item As ListItem 'this is a class file
        Dim myRow As MainDataSet.EmployeeRow

        Try
            If Me.OperationsComboBox.Tag Is DBNull.Value Then Me.OperationsComboBox.Tag = 0
            If Me.OperationsComboBox.Tag Is Nothing Then Me.OperationsComboBox.Tag = 0
            If LoginGroupID = 4 Then _OmanagerID = LoginEmployeeID Else _OmanagerID = Me.OperationsComboBox.Tag
            Me.OperationsComboBox.Items.Clear()
            Me.OperationsComboBox.BeginUpdate()

            Dim selIndex As Integer = 0

            For Each myRow In Me.MyDataSet.Tables("Employee").Select("isEmployee = True", "isEmployee DESC")

                Dim coNam As String = ""
                Dim FNam As String = ""
                Dim SNam As String = ""
                Dim MNam As String = ""
                Dim EmpNo As String = ""
                If myRow.IsCompanyNameNull = False Then coNam = myRow.CompanyName
                If myRow.IsFirstNameNull = False Then FNam = myRow.FirstName
                If myRow.IsSurnameNull = False Then SNam = myRow.Surname
                If myRow.IsMiddleNameNull = False Then MNam = myRow.MiddleName
                Dim myName As String = SNam & " " & FNam & " " & MNam


                ' Add item to combobox
                item = New ListItem(myName, myRow.EmployeeID)
                count += 1

                If myRow.EmployeeID = _OmanagerID Then selIndex = count
                Me.OperationsComboBox.Items.Add(item)

            Next

            Me.OperationsComboBox.EndUpdate()

            If _OmanagerID > 0 Then
                Me.OperationsComboBox.SelectedIndex = selIndex - 1
            Else
                Me.OperationsComboBox.SelectedIndex = -1
                Me.OperationsComboBox.Text = "-Select ElderInCharge-"

            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load Operations Manager", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End Try

    End Sub

    Public Function GetCurrentOManagerID() As Integer

        If Me.OperationsComboBox.SelectedIndex = -1 Then
            Return -1
        Else
            Return CType(CType(Me.OperationsComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function

    Private Sub LoadFinanceList()

        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)
        Dim _FinanceID As Integer = 0
        Dim item As ListItem 'this is a class file
        Dim myRow As MainDataSet.EmployeeRow
        Dim SuppCount As Integer = 0
        Try
            If Me.FinanceComboBox.Tag Is DBNull.Value Then Me.FinanceComboBox.Tag = 0
            If Me.FinanceComboBox.Tag Is Nothing Then Me.FinanceComboBox.Tag = 0
            _FinanceID = Me.FinanceComboBox.Tag
            If LoginGroupID = 5 Then _FinanceID = LoginEmployeeID Else _FinanceID = Me.FinanceComboBox.Tag

            Me.FinanceComboBox.Items.Clear()
            Me.FinanceComboBox.BeginUpdate()

            Dim selIndex As Integer = 0


            For Each myRow In Me.MyDataSet.Tables("Employee").Select("isEmployee = True", "isEmployee DESC")

                Dim coNam As String = ""
                Dim FNam As String = ""
                Dim SNam As String = ""
                Dim MNam As String = ""
                Dim EmpNo As String = ""
                If myRow.IsCompanyNameNull = False Then coNam = myRow.CompanyName
                If myRow.IsFirstNameNull = False Then FNam = myRow.FirstName
                If myRow.IsSurnameNull = False Then SNam = myRow.Surname
                If myRow.IsMiddleNameNull = False Then MNam = myRow.MiddleName
                Dim myName As String = SNam & " " & FNam & " " & MNam

                ' Add item to combobox
                item = New ListItem(myName, myRow.EmployeeID)

                SuppCount += 1

                If myRow.EmployeeID = _FinanceID Then selIndex = SuppCount

                Me.FinanceComboBox.Items.Add(item)

            Next

            Me.FinanceComboBox.EndUpdate()

            If _FinanceID > 0 Then
                Me.FinanceComboBox.SelectedIndex = selIndex - 1
            Else
                Me.FinanceComboBox.SelectedIndex = -1
                Me.FinanceComboBox.Text = "-Select ChurchTreasurer-"

            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load FinanceOfficer", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End Try

    End Sub

    Public Function GetCurrentFinanceID() As Integer

        If Me.FinanceComboBox.SelectedIndex = -1 Then
            Return -1
        Else
            Return CType(CType(Me.FinanceComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function

    Public Sub LoadInvestigatorList()

        '  Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)
        Me.UsersTableAdapter.Fill(Me.MyDataSet.Users)

        Dim count As Integer = 0
        Dim _InvID As Integer = 0
        Dim item As ListItem 'this is a class file
        Dim myRow As MainDataSet.UsersRow

        Try
            If Me.PrinInvestigatorComboBox.Tag Is DBNull.Value Then Me.PrinInvestigatorComboBox.Tag = 0
            If Me.PrinInvestigatorComboBox.Tag Is Nothing Then Me.PrinInvestigatorComboBox.Tag = 0
            '  If LoginGroupID = 6 Then _InvID = LoginEmployeeID Else _InvID = Me.PrinInvestigatorComboBox.Tag
            If LoginGroupID = 6 Then _InvID = LoginStaffID Else _InvID = Me.PrinInvestigatorComboBox.Tag

            Me.PrinInvestigatorComboBox.Items.Clear()
            Me.PrinInvestigatorComboBox.BeginUpdate()

            Dim selIndex As Integer = 0

            '   For Each myRow In Me.MyDataSet.Tables("Employee").Select("isEmployee = True", "isEmployee DESC")
            For Each myRow In Me.MyDataSet.Tables("Users").Select("UsersID > 0", "FirstName ASC")

                Dim coNam As String = ""
                Dim FNam As String = ""
                Dim SNam As String = ""
                Dim MNam As String = ""
                Dim EmpNo As String = ""
                '   If myRow.IsCompanyNameNull = False Then coNam = myRow.CompanyName
                If myRow.IsFirstNameNull = False Then FNam = myRow.FirstName
                If myRow.IsSurnameNull = False Then SNam = myRow.Surname
                '   If myRow.IsMiddleNameNull = False Then MNam = myRow.MiddleName
                '   If myRow.IsEmpNoNull = False Then EmpNo = myRow.EmpNo
                Dim myName As String = SNam & " " & FNam & " " & MNam

                ' Add item to combobox
                item = New ListItem(myName, myRow.UsersID)
                count += 1
                If myRow.UsersID = _InvID Then selIndex = count

                Me.PrinInvestigatorComboBox.Items.Add(item)

            Next
            Me.PrinInvestigatorComboBox.EndUpdate()

            If _InvID > 0 Then
                Me.PrinInvestigatorComboBox.SelectedIndex = selIndex - 1
            Else

                Me.PrinInvestigatorComboBox.SelectedIndex = -1
                Me.PrinInvestigatorComboBox.Text = "-Select ElderInCharge(Treasury)-"
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load ElderInCharge(Treasury)", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End Try

    End Sub

    Public Function GetCurrentPInvestigatiorID() As Integer

        If Me.PrinInvestigatorComboBox.SelectedIndex = -1 Then
            Return -1
        Else
            Return CType(CType(Me.PrinInvestigatorComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function

#End Region

    Dim ProjectID As Integer = 0
    Dim jActivityID As Integer = 0
    Dim FreqID As Integer = 1
    Dim Nos As Integer = 1
    Dim RateFre As Double = 0
    Dim FreTotal As Double = 0.0
    Dim ProjectAcID As Integer = 0


    Public Function ObjectivesID(ByVal myID As Integer) As Integer

        'Find the ProjectID(ActivityID)/ ProjectAccountID- Send to the Save Procedure then Reset
        Dim ProjectID As Integer = 0
        ProjectAcID = 1

        FreqID = 1
        Nos = 1
        RateFre = 0
        FreTotal = 0.0

        'If myID > 0 Then
        '    Dim dr As OleDbDataReader
        '    Dim rows As New OleDbCommand
        '    Dim NewCon As New OleDbConnection(GetConString)
        '    If NewCon.State = ConnectionState.Closed Then NewCon.Open()
        '    Dim myStr As String = "SELECT ProjectID, ActivityID, AccountID, Frequency, Number, Rate, Budget FROM Activity WHERE ActivityID = " & myID
        '    rows.CommandText = myStr
        '    rows.Connection = NewCon
        '    dr = rows.ExecuteReader()
        '    Do While dr.Read()
        '        If Not dr("ProjectID") Is DBNull.Value Then ProjectID = dr("ProjectID")
        '        If Not dr("ActivityID") Is DBNull.Value Then myID = dr("ActivityID")
        '        If Not dr("AccountID") Is DBNull.Value Then ProjectAcID = dr("AccountID")

        '        If Not dr("Frequency") Is DBNull.Value Then FreqID = dr("Frequency")
        '        If Not dr("Number") Is DBNull.Value Then Nos = dr("Number")
        '        If Not dr("Rate") Is DBNull.Value Then RateFre = dr("Rate")
        '        If Not dr("Budget") Is DBNull.Value Then FreTotal = dr("Budget")

        '        Exit Do
        '    Loop
        '    If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()
        '    If NewCon.State = ConnectionState.Open Then NewCon.Close()

        'End If
        Return ProjectID

    End Function


    Private Function myParentActivityID(ByVal myID As Integer) As Integer

        Dim ParentActivityID As Integer = 0
        'If myID > 0 Then
        '    Dim dr As OleDbDataReader
        '    Dim rows As New OleDbCommand
        '    Dim NewCon As New OleDbConnection(GetConString)
        '    If NewCon.State = ConnectionState.Closed Then NewCon.Open()
        '    Dim myStr As String = "SELECT ParentActivityID, ActivityID FROM Activity WHERE ParentActivityID = " & myID
        '    rows.CommandText = myStr
        '    rows.Connection = NewCon
        '    dr = rows.ExecuteReader()
        '    Do While dr.Read()
        '        If Not dr("ParentActivityID") Is DBNull.Value Then ParentActivityID = dr("ParentActivityID")
        '        If Not dr("ActivityID") Is DBNull.Value Then myID = dr("ActivityID")
        '        Exit Do
        '    Loop
        '    If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()
        '    If NewCon.State = ConnectionState.Open Then NewCon.Close()
        'End If
        Return ParentActivityID

    End Function

#Region "TreeViews"




#End Region


    Dim col As Integer = 0 'Me.DataGridView1.Columns("ButtonCol").Index
    Dim row As Integer = 0 ' Me.DataGridView1.CurrentRow.Index

    Dim x As Integer = 0
    Dim y As Integer = 0

    Dim DftYaxis As Integer = 0

    Private Function CleanInputNumber(ByVal str As String) As String
        Return System.Text.RegularExpressions.Regex.Replace(str, "[03456789]", "1")
    End Function

    Private Sub ItemDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles ItemDataGridView.CellContentClick


    End Sub

    Private Sub ItemDataGridView_CellLeave(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles ItemDataGridView.CellLeave

        If Me.ItemDataGridView.IsCurrentCellInEditMode = True Then
            Dim ItmIDIndex As Integer = Me.dgvItemID.DisplayIndex

            If Me.ItemDataGridView.CurrentCell.ColumnIndex = ItmIDIndex Then Call LoadItems(1)

            Dim myQuants As Double = 0.0
            Dim myRate As Double = 0

            myQuants = Me.ItemDataGridView.CurrentRow.Cells(Me.dgridQuantity.DisplayIndex).Value
            Me.ItemDataGridView.CurrentRow.Cells(Me.dgridQuantity.DisplayIndex).Value = myQuants
            myRate = Me.ItemDataGridView.CurrentRow.Cells(Me.dgridPurchaseCost.DisplayIndex).Value
            Me.ItemDataGridView.CurrentRow.Cells(Me.dgridPurchaseCost.DisplayIndex).Value = myRate

            Dim Rate As Double = Me.ItemDataGridView.CurrentRow.Cells(Me.dgridPurchaseCost.DisplayIndex).Value
            Dim Amount As Double = myQuants * Rate
            Me.ItemDataGridView.CurrentRow.Cells(Me.dgvTotal.DisplayIndex).Value = Amount

            Call CalculateTotals()

        End If

    End Sub

    Private Sub CalculateTotals()
        Dim i As Integer = 0
        Dim Rws As Integer = ItemDataGridView.RowCount
        Dim s As Integer = 0
        Dim v As Integer = 0

        Dim Amt As Double = 0.0
        Dim SAmt As Double = 0
        Dim vAmt As Double = 0.0
        Dim TotalAmt As Double = 0.0

        Do While i < Rws
            Amt += Me.ItemDataGridView(Me.dgvTotal.DisplayIndex, i).Value
            i += 1
        Loop


        TotalAmt = Amt + SAmt + vAmt

        Me.TotalAmtTextBox.Text = Amt
        Call FormatMe(Me.TotalAmtTextBox)
    End Sub

    Private Sub ItemDataGridView_CurrentCellDirtyStateChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ItemDataGridView.CurrentCellDirtyStateChanged

        If ItemDataGridView.IsCurrentCellDirty Then
            ItemDataGridView.CommitEdit(DataGridViewDataErrorContexts.Commit)
        End If
        MainMDI.StatusLabel.Text = "Ready"
        MainMDI.StatusLabel.ForeColor = Color.Black

    End Sub

    Private Sub ItemDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles ItemDataGridView.DataError
        MainMDI.StatusLabel.Text = "Ready..."
    End Sub

    'Private Sub VehiclesDataGridView_CellBeginEdit(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellCancelEventArgs) Handles VehiclesDataGridView.CellBeginEdit

    '    Dim POIndex As Integer = Me.dgvPOVehicleID.DisplayIndex
    '    Dim ItmIDIndex As Integer = Me.dgvVItemsID.DisplayIndex
    '    Dim DistIndex As Integer = Me.dgvRegNo.DisplayIndex
    '    Dim WeightIndex As Integer = Me.VdgridDescription.DisplayIndex
    '    Dim PaxIndex As Integer = Me.dgvPax.DisplayIndex
    '    Dim ProjIDIndex As Integer = Me.VDialogJournalBSDataGridProjectID.DisplayIndex
    '    Dim FromIndex As Integer = Me.dgvFrom.DisplayIndex
    '    Dim ToIndex As Integer = Me.dgvTo.DisplayIndex

    '    If Me.VehiclesDataGridView.CurrentRow.Cells(POIndex).Value Is DBNull.Value Then
    '        Me.VehiclesDataGridView.CurrentRow.Cells(POIndex).Value = 0
    '    End If
    '    If Me.VehiclesDataGridView.CurrentRow.Cells(POIndex).Value Is Nothing Then
    '        Me.VehiclesDataGridView.CurrentRow.Cells(POIndex).Value = 0
    '    End If
    '    If Me.VehiclesDataGridView.CurrentRow.Cells(ProjIDIndex).Value Is DBNull.Value Then
    '        Me.VehiclesDataGridView.CurrentRow.Cells(ProjIDIndex).Value = 1
    '    End If
    '    If Me.VehiclesDataGridView.CurrentRow.Cells(ProjIDIndex).Value Is Nothing Then
    '        Me.VehiclesDataGridView.CurrentRow.Cells(ProjIDIndex).Value = 1
    '    End If


    '    If Me.VehiclesDataGridView.CurrentRow.IsNewRow Then
    '        Dim rws As Integer = Me.VehiclesDataGridView.RowCount - 1
    '        Me.VehiclesDataGridView.CurrentRow.Cells(dgvPOVehicleID.DisplayIndex).Value = -1
    '        Me.VehiclesDataGridView.CurrentRow.Cells(Me.VDialogJournalBSDataGridProject.DisplayIndex).Value = "-Select Programme-"
    '        Me.VehiclesDataGridView.CurrentRow.Cells(ItmIDIndex).Value = 0
    '        Me.VehiclesDataGridView.CurrentRow.Cells(DistIndex).Value = 0
    '        Me.VehiclesDataGridView.CurrentRow.Cells(WeightIndex).Value = 0
    '        Me.VehiclesDataGridView.CurrentRow.Cells(PaxIndex).Value = 0
    '        Me.VehiclesDataGridView.CurrentRow.Cells(FromIndex).Value = 1
    '        Me.VehiclesDataGridView.CurrentRow.Cells(ToIndex).Value = 1
    '        If rws > 0 Then Me.VehiclesDataGridView.AllowUserToAddRows = False

    '    End If

    'End Sub

    Private Sub VehiclesDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs)





    End Sub



    Private Sub VehiclesDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs)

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

    Private Sub LoadItems(ByVal myGridValue As Integer)

        Try
            Dim mySelect As Integer = myGridValue
            Dim ItemID As Integer = 0
            Dim Quants As Double = 0
            Dim Total As Double = 0.0
            Select Case mySelect
                Case 1
                    ItemID = Me.ItemDataGridView.CurrentRow.Cells(Me.dgvItemID.DisplayIndex).Value
                Case 2
                Case 3
                    ItemID = 0
            End Select

            Dim Cost As Double = 0.0
            Dim ItemName As String = String.Empty
            Dim Desc As String = ""
            Dim CurrSymb As String = "Kshs."
            Dim CurrID As Integer = 1
            Dim ItemTypeID As Integer = 0
            Dim Count As Integer = 0
            Dim RegNo As String = String.Empty
            Dim dr As OleDbDataReader
            If con.State = ConnectionState.Closed Then con.Open() 'Open connection
            Dim selItems As New OleDbCommand("SELECT * FROM Items WHERE ItemID = " & ItemID, con)
            dr = selItems.ExecuteReader()

            Do While dr.Read()
                'Get also the SP of the service Item
                If dr("ItemName") IsNot DBNull.Value Then ItemName = dr("ItemName")
                If dr("PurchaseDesc") IsNot DBNull.Value Then Desc = dr("PurchaseDesc")
                ' If dr("CurrencyID") IsNot DBNull.Value Then CurrID = dr("CurrencyID")
                If dr("ItemTypeID") IsNot DBNull.Value Then ItemTypeID = dr("ItemTypeID")
                '   If dr("OEMNo") IsNot DBNull.Value Then RegNo = dr("OEMNo")
                If ItemTypeID = 1 Then
                    If dr("SalePrice") IsNot DBNull.Value Then Cost = dr("SalePrice")
                Else
                    If dr("Cost") IsNot DBNull.Value Then Cost = dr("Cost")
                End If
                ' Call GetRated(CurrID)
                Count += 1
                Exit Do
            Loop

            Select Case mySelect

                Case 1 'Items
                    Me.ItemDataGridView.CurrentRow.Cells(Me.dgridPurchaseCost.DisplayIndex).Value = Cost
                    Me.ItemDataGridView.CurrentRow.Cells(Me.dgridPurchaseDesc.DisplayIndex).Value = Desc
                    Me.ItemDataGridView.CurrentRow.Cells(Me.dgridQuantity.DisplayIndex).Value = 1.0
                    Quants = Me.ItemDataGridView.CurrentRow.Cells(Me.dgridQuantity.DisplayIndex).Value
                    Total = Quants * Cost
                    Me.ItemDataGridView.CurrentRow.Cells(Me.dgvTotal.DisplayIndex).Value = Total
                    Me.ItemDataGridView.CurrentRow.Cells(Me.dgvItemtype.DisplayIndex).Value = ItemTypeID

                    ' Call GetStockQuans(ItemID)
                    StockInHand = 99
                    StockInTransIn = 0
                    Me.ItemDataGridView.CurrentRow.Cells(Me.dgvStockInHand.DisplayIndex).Value = StockInHand
                    Me.ItemDataGridView.CurrentRow.Cells(Me.dgvInTransit.DisplayIndex).Value = StockInTransIn


                Case 2 'Services


            End Select


            StockInHand = 0.0
            StockInTransIn = 0.0


            If Count = 0 Then
                System.Console.Beep()
                MainMDI.StatusLabel.Text = "Item Not found!"
                MainMDI.StatusLabel.ForeColor = Color.Red
            End If

            'close the dr
            dr.Close()
            If con.State = ConnectionState.Open Then con.Close()

        Catch ex As Exception
            MessageBox.Show("Problem " & ex.ToString(), "Problem")
        End Try

    End Sub

    Dim mySelCurrSymbol As String = "Kshs."

    Private Sub GetRated(ByVal myID As Integer)

        If con.State = ConnectionState.Closed Then con.Open()
        Dim dr As OleDbDataReader
        Dim Rows As New OleDbCommand
        Dim str As String = ""

        str = "SELECT * FROM [Currency] WHERE CurrencyID = " & myID
        Rows.CommandText = str
        Rows.Connection = con
        dr = Rows.ExecuteReader()
        mySelCurrSymbol = "Kshs."
        Do While dr.Read()
            If Not dr("Symbol") Is DBNull.Value Then mySelCurrSymbol = dr("Symbol")
            Exit Do
        Loop
        If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()
        '  If con.State = ConnectionState.Open Then con.Close()

    End Sub

    Dim AcLevel As Integer = 0
    Dim AcProjID As Integer = 0
    Dim sAcLevel As Integer = 0
    Dim sAcProjID As Integer = 0
    Dim vAcLevel As Integer = 0
    Dim vAcProjID As Integer = 0


    Private Sub BSProjectTreeList_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Dim EmailProjectID As Integer = 0
    Dim EmailActivityID As Integer = 0

    Private Sub SaveItems(ByVal PassedPID As Integer)

        Dim RwCount As Integer = ItemDataGridView.RowCount - 1
        Dim i As Integer = 0
        isApproved = 0
        If FinanceApprovalComboBox.SelectedValue = 2 Then
            isApproved = -1
        End If

        If con.State = ConnectionState.Closed Then con.Open()
        EmailProjectID = 0
        EmailActivityID = 0

        'Added for when approving so I can read the Project ID/ActIDs

        If Me.ItemDataGridView.Enabled = False Then
            RwCount = ItemDataGridView.RowCount
            Do While i < RwCount
                EmailProjectID = Me.ItemDataGridView(Me.DialogJournalBSDataGridProjectID.DisplayIndex, i).Value 'Get the ProjectID
                EmailActivityID = Me.ItemDataGridView(Me.dgvActID.DisplayIndex, i).Value ' ActivityID
                Exit Do
            Loop
            Exit Sub
        End If
        Do While i < RwCount
            Dim PStoreID As Integer = Me.ItemDataGridView(Me.dgvPOStoreID.DisplayIndex, i).Value
            Dim Cost As Double = Me.ItemDataGridView(Me.dgridPurchaseCost.DisplayIndex, i).Value
            Dim ItemID As Integer = Me.ItemDataGridView(Me.dgvItemID.DisplayIndex, i).Value
            Dim Quantity As Double = Me.ItemDataGridView(Me.dgridQuantity.DisplayIndex, i).Value
            Dim Desc As String = Me.ItemDataGridView(Me.dgridPurchaseDesc.DisplayIndex, i).Value
            Dim PONo As String = Me.PONoTextBox.Text
            Dim mGrantID As Integer = 0
            Dim ActivityLevel2ID As Integer = 0

            Dim mLevelID As Integer = Me.ItemDataGridView(Me.DialogJournalBSDataGridNodeLevel.DisplayIndex, i).Value 'Get the Project levelID
            Dim mProjectID As Integer = Me.ItemDataGridView(Me.DialogJournalBSDataGridProjectID.DisplayIndex, i).Value 'Get the ProjectID
            mGrantID = Me.ItemDataGridView(Me.dgvActID.DisplayIndex, i).Value ' ActivityID

            EmailProjectID = mProjectID
            EmailActivityID = mGrantID

            Dim RequiredDate As Date = Me.ItemDataGridView(Me.dgvRequiredBy.DisplayIndex, i).Value
            Dim myTotal As Double = Me.ItemDataGridView(Me.dgvTotal.DisplayIndex, i).Value
            RequiredDate = RequiredDate.Date
            Dim tMemo As String = "Items Request"
            Dim EmpID As Integer = LoginEmployeeID
            Dim DOfRequisition As Date = Me.ReDateTimePicker.Value.Date

            If PONo = "" Then PONo = "Requisition 001"

            If mLevelID = 0 Then mLevelID = 1
            Dim isNewR As Boolean = False
            If PStoreID > 0 Then isNewR = False Else isNewR = True
            If mLevelID = 3 Then
                'Find its parentActiviy
                ActivityLevel2ID = GetLevel2ID(mGrantID)
            Else
                ActivityLevel2ID = mGrantID
            End If

            SavePSSQL(isNewR, _
                      PStoreID, _
                      PassedPID, _
                      ItemID, _
                      Desc, _
                      Quantity, _
                      Cost, _
                      myTotal, _
                      LoginStaffID, _
                      EmpID, _
                      mProjectID, _
                      1, mGrantID, mLevelID, tMemo, DOfRequisition, RequiredDate, isApproved, ActivityLevel2ID)


            i += 1
        Loop

        If con.State = ConnectionState.Open Then con.Close()


    End Sub

    Private Function GetLevel2ID(ByVal ItemID As Integer) As String

        Dim ActivityID As Integer = 1
        'If con.State = ConnectionState.Closed Then con.Open()
        'Dim dr As OleDbDataReader

        'Dim Rows As New OleDbCommand

        'Dim myStr As String = "SELECT ParentActivityID FROM Activity WHERE ActivityID = " & ItemID
        'Rows.CommandText = myStr
        'Rows.Connection = con
        'dr = Rows.ExecuteReader()

        'Do While dr.Read()
        '    If Not dr("ParentActivityID") Is DBNull.Value Then ActivityID = dr("ParentActivityID")
        '    Exit Do
        'Loop

        'If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()
        'If con.State = ConnectionState.Open Then con.Close()

        Return ActivityID

    End Function


    Dim isApproved As Boolean = False



    '#Region "Fill the Grids"
    Public Function MySelectedName(ByVal MyID As Integer, ByVal MyLevel As Integer) As String

        Dim myName As String = ""
        Dim PActivityID As Integer = 0

        Dim dr As OleDbDataReader
        Dim rows As New OleDbCommand
        Dim myStr As String = ""
        If MyLevel = 0 Then MyLevel = 1
        Dim NewCon As New OleDbConnection(GetConString)
        If NewCon.State = ConnectionState.Closed Then NewCon.Open()
        Select Case MyLevel
            Case 1 'Projects
                myStr = "SELECT ProjectName AS SelName FROM Projects WHERE ProjectID = " & MyID
            Case 2 'Activity
                ' myStr = "SELECT Memo AS SelName FROM Journal WHERE ActivityID = " & MyID
                myStr = "SELECT Activity AS SelName FROM Activity WHERE ActivityID = " & MyID
                PActivityID = myParentActivityID(MyID)

            Case 3 'CostLine
                'myStr = "SELECT BudgetLine AS SelName FROM ActPosting WHERE ActPostID = " & MyID
                myStr = "SELECT Description AS SelName FROM Activity WHERE ParentActivityID > 0 And ActivityID = " & MyID

        End Select

        rows.CommandText = myStr
        rows.Connection = NewCon
        dr = rows.ExecuteReader()
        Do While dr.Read()
            If Not dr("SelName") Is DBNull.Value Then myName = dr("SelName")
            Exit Do
        Loop
        If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()
        If NewCon.State = ConnectionState.Open Then NewCon.Close()

        Return myName

    End Function



    Private Sub LoadItemsPORequest(ByVal PORID As Integer)

        Me.ItemDataGridView.Rows.Clear()
        Dim allowsNewRws As Boolean = True

        If Me.ItemDataGridView.AllowUserToAddRows = False Then
            allowsNewRws = False
        End If

        'TODO: Filter the search by the Department of the Login User
        If con.State = ConnectionState.Closed Then con.Open()
        Dim NewCon As New OleDbConnection(GetConString)
        If NewCon.State = ConnectionState.Closed Then NewCon.Open()
        Dim dr As OleDbDataReader
        Dim Rows As New OleDbCommand
        Dim str As String = "SELECT * FROM POStore WHERE PIID =  " & PORID
        Rows.CommandText = str
        Rows.Connection = NewCon
        dr = Rows.ExecuteReader

        If LoginGroupID <> 2 Then
            If allowsNewRws = False Then Me.ItemDataGridView.AllowUserToAddRows = False
        Else
            If allowsNewRws = False Then Me.ItemDataGridView.AllowUserToAddRows = True

        End If

        Dim POStoreID As Integer = 0
        Dim ItemID As Integer = 0
        Dim CurrID As Integer = 1
        Dim Quantity As Double = 0.0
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

        Do While dr.Read()

            POStoreID = 0
            ItemID = 0
            CurrID = 1
            Quantity = 0.0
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
            If Not dr("LastUpdated") Is DBNull.Value Then LUpdated = dr("LastUpdated")

            'Get the Item Details
            'Get the Status Of The respective Depts
            'Get the Projects Names

            Me.ItemDataGridView.Rows.Add()
            Dim newRw As Integer = Me.ItemDataGridView.NewRowIndex - 1
            Me.ItemDataGridView(Me.dgvPOStoreID.DisplayIndex, newRw).Value = POStoreID
            Me.ItemDataGridView(Me.dgvItemID.DisplayIndex, newRw).Value = ItemID
            Me.ItemDataGridView(Me.dgridQuantity.DisplayIndex, newRw).Value = Quantity
            Me.ItemDataGridView(Me.dgridPurchaseCost.DisplayIndex, newRw).Value = Rate
            Me.ItemDataGridView(Me.dgridPurchaseDesc.DisplayIndex, newRw).Value = Desc
            Me.ItemDataGridView(Me.dgvRequiredBy.DisplayIndex, newRw).Value = DateRequired
            Me.ItemDataGridView(Me.DialogJournalBSDataGridNodeLevel.DisplayIndex, newRw).Value = BSLevel
            Me.ItemDataGridView(Me.dgvItemtype.DisplayIndex, newRw).Value = GetItemType(ItemID)
            Me.ItemDataGridView(Me.dgvTotal.DisplayIndex, newRw).Value = TotalAmt

            AcLevel = BSLevel

            'If BSLevel > 1 Then 'Activity
            '    Me.ItemDataGridView(Me.DialogJournalBSDataGridProjectID.DisplayIndex, newRw).Value = BSGrantID
            '    Me.ItemDataGridView(Me.DialogJournalBSDataGridProject.DisplayIndex, newRw).Value = MySelectedName(BSGrantID, BSLevel)
            '    AcProjID = BSGrantID

            'Else 'Project
            '    Me.ItemDataGridView(Me.DialogJournalBSDataGridProjectID.DisplayIndex, newRw).Value = BSProjectID
            '    Me.ItemDataGridView(Me.DialogJournalBSDataGridProject.DisplayIndex, newRw).Value = MySelectedName(BSProjectID, BSLevel)
            '    AcProjID = BSProjectID

            'End If

            If BSLevel > 1 Then 'Activity/BudgetLines
                Me.ItemDataGridView(Me.DialogJournalBSDataGridProjectID.DisplayIndex, newRw).Value = BSProjectID
                Me.ItemDataGridView(Me.dgvActID.DisplayIndex, newRw).Value = BSGrantID

                AcProjID = BSGrantID
                Call ObjectivesID(AcProjID)

            Else 'Project
                Me.ItemDataGridView(Me.DialogJournalBSDataGridProjectID.DisplayIndex, newRw).Value = BSProjectID
                Me.ItemDataGridView(Me.dgvActID.DisplayIndex, newRw).Value = 0

                AcProjID = BSProjectID
                Call ObjectivesID(AcProjID)

            End If

            '   Call GetStockQuans(ItemID)
            StockInHand = 99

            Me.ItemDataGridView(Me.dgvStockInHand.DisplayIndex, newRw).Value = StockInHand
            Me.ItemDataGridView(Me.dgvInTransit.DisplayIndex, newRw).Value = StockInTransIn

            StockInHand = 0.0
            StockInTransIn = 0.0

        Loop
        If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()
        If con.State = ConnectionState.Open Then con.Close()
        If NewCon.State = ConnectionState.Closed Then NewCon.Open()

        If allowsNewRws = False Then Me.ItemDataGridView.AllowUserToAddRows = False

    End Sub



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
                        If con.State = ConnectionState.Closed Then con.Open()
                        Dim dr As OleDbDataReader
                        Dim rows As New OleDbCommand

                        Dim Str As String = "SELECT ItemTypeID, ValuationID FROM Items WHERE ItemID = " & ItmID
                        rows.CommandText = Str
                        rows.Connection = con
                        dr = rows.ExecuteReader()
                        Dim myValuation As Integer = 0
                        Do While dr.Read()
                            If Not dr("ItemTypeID") Is DBNull.Value Then ItemType = dr("ItemTypeID")
                            If Not dr("ValuationID") Is DBNull.Value Then myValuation = dr("ValuationID")
                            Exit Do
                        Loop
                        If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()



                        If con.State = ConnectionState.Closed Then con.Open()
                        If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()
                        Str = "SELECT StockBal FROM Stock WHERE ItemID = " & ItmID & " And StockBal > 0 And StockStatus = 1 And TransTypeID IN (2, 6, 14, 16)"
                        rows.CommandText = Str
                        rows.Connection = con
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



    Dim allAttachments As ArrayList
    Dim toAddress As String
    Dim fromAddress As String
    Dim emailSubject As String
    Dim emailBody As String
    Dim attachedFile As String
    Dim attach As String = ""
    Dim fromPass As String = ""
    Dim emailHosts As String = ""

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

    Private Sub SaveButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveButton.Click

        Try

            If ValidateGrid() Then

                'Save the PO
                Dim isNewRec As Boolean = True
                If _POID > 0 Then
                    isNewRec = False
                End If
                'check if it is a new record or edit
                Dim MyGUID As String = UCase(System.Guid.NewGuid().ToString())
                Dim isPetrol As Boolean = False
                Dim Km As Integer = 0
                Dim lperkm As Integer = 0
                Dim FuelLitres As Integer = 0
                Dim FuelRate As Integer = 0
                Dim OilLitres As Integer = 0
                Dim OilRate As Integer = 0
                Dim FuelOilBudget As Double = 0.0
                Dim DSABudget As Double = 0.0
                Dim ContingencyBudget As Double = 0.0
                Dim TotalBudget As Double = 0.0

                Dim PONumber As String = Me.PONoTextBox.Text
                Dim UserID As Integer = LoginStaffID
                Dim CurrencyID As Integer = 1
                Dim DateRequested As Date = Me.ReDateTimePicker.Value.Date
                Dim DateRequired As Date = Me.RequiredByDateTimePicker.Value.Date
                Dim ProjectID As Integer = 1
                Dim GrantID As Integer = 0
                Dim Level As Integer = 1
                Dim RequestTypeID As Integer = Me.RequestTypeComboBox.SelectedValue
                Dim Description As String = Me.RequestTypeComboBox.Text
                Dim EmployeeID As Integer = LoginEmployeeID 'When its a new record

                Dim DepartmentID = f.SelectedID(Me.DeptComboBox)

                If isNewRec Then
                    EmployeeID = LoginEmployeeID
                    If EmployeeID <= 0 Then EmployeeID = 0
                Else
                    EmployeeID = GetCurrentPMangerID()
                    UserID = Me.UserIDTextBox.Text
                    If EmployeeID <= 0 Then
                        EmployeeID = GetFieldVal("POItemsRequest", "EmployeeID", "PORequestID = " & _POID, "PORequestID > 0", )
                    End If
                    ' EmployeeID = 0
                    DepartmentID = Me.DepartmentIDTextBox.Text
                End If

                Dim CheckedStatusID As Integer = Me.HoUApprovalComboBox.SelectedValue
                Dim CheckedByID As Integer = GetCurrentHoUID()
                Dim CheckedNote As String = Me.HOURichTextBox.Text
                Dim CheckedDate As Date = Me.HoUDateTimePicker.Value.Date

                Dim ApprovedStatusID As Integer = Me.OperApprovalComboBox.SelectedValue
                Dim ApprovedByID As Integer = GetCurrentOManagerID()
                Dim ApprovedNote As String = Me.OperationsRichTextBox.Text
                Dim ApprovedDate As Date = Me.OperationsDateTimePicker.Value.Date

                'Finance
                Dim AuthorisedStatusID As Integer = Me.FinanceApprovalComboBox.SelectedValue
                Dim AuthorisedByID As Integer = GetCurrentFinanceID()
                Dim AuthorisedNote As String = Me.FinanceRichTextBox.Text
                Dim AuthorisedDate As Date = Me.FinaceDateTimePicker.Value.Date
                'End of Finance

                'If the Finance Approves then Let him Approve for PI
                'Check if the Finace loggedin
                'PI
                Dim ClearedStatusID As Integer = 0
                Dim ClearedByID As Integer = 0
                Dim ClearedNote As String = ""
                Dim ClearedDate As Date = Date.Today()

                '  If LoginGroupID = 5 Then
                'If Me.FinanceApprovalComboBox.SelectedValue = 2 Then
                '    ClearedStatusID = 2
                '    ClearedByID = GetCurrentPInvestigatiorID()
                '    ClearedNote = Me.FinanceRichTextBox.Text
                '    ClearedDate = Me.FinaceDateTimePicker.Value.Date
                'Else
                '    ClearedStatusID = Me.PrinInvestApprovalComboBox.SelectedValue
                '    ClearedByID = GetCurrentPInvestigatiorID()
                '    ClearedNote = Me.PrinInvestRichTextBox.Text
                '    ClearedDate = Me.PIDateTimePicker.Value.Date

                'End If
                '  Else 'Other Users

                ClearedStatusID = Me.PrinInvestApprovalComboBox.SelectedValue
                ClearedByID = GetCurrentPInvestigatiorID()
                ClearedNote = Me.PrinInvestRichTextBox.Text
                ClearedDate = Me.PIDateTimePicker.Value.Date
                '  End If
                'End of PI

                Dim AuditedStatusID = 0
                Dim AuditedByID = 0
                Dim AuditedNote = "Audited"
                Dim AuditedDate = Date.Today()
                Dim Memo = Me.DoctsRichTextBox.Text
                Dim CountyID = Me.CountyComboBox.SelectedValue

                If Me.FileListBox.Tag Is DBNull.Value Then Me.FileListBox.Tag = ""
                If Me.FileListBox.Tag Is Nothing Then Me.FileListBox.Tag = ""
                Dim AttachedDocuments As String = Me.FileListBox.Tag

                Dim TotalAmt As Double = 0.0
                If Me.RequestTypeComboBox.SelectedValue = 3 Then TotalAmt = 0 Else TotalAmt = Me.TotalAmtTextBox.Text
                Dim LastUpdated As Date = Date.Now()


                If Me.RequestTypeComboBox.SelectedValue = 3 Then
                    If String.IsNullOrEmpty(Me.DaysTextBox.Text) Then Days = 0 Else Days = Me.DaysTextBox.Text
                    isPetrol = Me.isPetrolCheckBox.Checked
                    If String.IsNullOrEmpty(Me.KmTextBox.Text) Then Km = 0 Else Km = Me.KmTextBox.Text
                    If String.IsNullOrEmpty(Me.lperkmTextBox.Text) Then lperkm = 0 Else lperkm = Me.lperkmTextBox.Text
                    If String.IsNullOrEmpty(Me.FuelLitresTextBox.Text) Then FuelLitres = 0 Else FuelLitres = Me.FuelLitresTextBox.Text
                    If String.IsNullOrEmpty(Me.FuelRateTextBox.Text) Then FuelRate = 0 Else FuelRate = Me.FuelRateTextBox.Text
                    If String.IsNullOrEmpty(Me.OilLitresTextBox.Text) Then OilLitres = 0 Else OilLitres = Me.OilLitresTextBox.Text
                    If String.IsNullOrEmpty(Me.OilRateTextBox.Text) Then OilRate = 0 Else OilRate = Me.OilRateTextBox.Text
                    If String.IsNullOrEmpty(Me.FuelOilBudgetTextBox.Text) Then FuelOilBudget = 0 Else FuelOilBudget = Me.FuelOilBudgetTextBox.Text
                    If String.IsNullOrEmpty(Me.DSABudgetTextBox.Text) Then DSABudget = 0 Else DSABudget = Me.DSABudgetTextBox.Text
                    If String.IsNullOrEmpty(Me.ContingencyBudgetTextBox.Text) Then ContingencyBudget = 0 Else ContingencyBudget = Me.ContingencyBudgetTextBox.Text
                    If String.IsNullOrEmpty(Me.TotalBudgetTextBox.Text) Then TotalBudget = 0 Else TotalBudget = Me.TotalBudgetTextBox.Text

                    Km = Km
                    isPetrol = isPetrol
                    lperkm = lperkm
                    FuelLitres = FuelLitres
                    FuelRate = FuelRate
                    OilLitres = OilLitres
                    OilRate = OilRate
                    FuelOilBudget = FuelOilBudget
                    DSABudget = DSABudget
                    ContingencyBudget = ContingencyBudget
                    TotalBudget = TotalBudget
                Else
                    isPetrol = 0
                    Km = 0
                    lperkm = 0
                    FuelLitres = 0
                    FuelRate = 0
                    OilLitres = 0
                    OilRate = 0
                    FuelOilBudget = 0.0
                    DSABudget = 0.0
                    ContingencyBudget = 0.0
                    TotalBudget = 0.0

                End If
                Dim rowsAffected As Integer = 0

                Dim myREQNo As String = ""

                rowsAffected = SavePOItemsRequest(_POID, MyGUID, RequestTypeID, PONumber, CurrencyID, Description, UserID, DateRequested, DateRequired, Issued, POCreated, 0, 0, 0, 0, 0, Memo, ProjectID, GrantID, Level, EmployeeID, CheckedStatusID, CheckedByID, CheckedNote, CheckedDate, ApprovedStatusID, ApprovedByID, ApprovedNote, ApprovedDate, AuthorisedStatusID, AuthorisedByID, AuthorisedNote, AuthorisedDate, ClearedStatusID, ClearedByID, ClearedNote, ClearedDate, AuditedStatusID, AuditedByID, AuditedNote, AuditedDate, TotalAmt, DepartmentID, AttachedDocuments, CountyID, isPetrol, Km, lperkm, FuelLitres, FuelRate, OilLitres, OilRate, FuelOilBudget, DSABudget, ContingencyBudget, TotalBudget)
                Try

                    If rowsAffected > 0 Then
                        PassedPOID = GetMyTablePK_GUID("MyGUID", MyGUID, "PORequestID", "POItemsRequest")
                        If isNewRec Then
                            myREQNo = GenNos(PassedPOID)

                        Else
                            myREQNo = Me.PONoTextBox.Text

                        End If
                        '  Call GenNos(PassedPOID)
                        Call AddSuccessMessage()
                    Else
                        Call ProblemMessage()
                    End If

                Catch ex As Exception
                    MessageBox.Show("Problem Updating POREquest: " & ex.Message)
                End Try
                ' If LoginGroupID = 2 Then
                If Not isNewRec Then PassedPOID = _POID
                Call SaveItems(PassedPOID)

                Dim myMessage As String = ""
                Dim phone As String = ""
                Dim NextLoginGroupID As Integer = 1
                Dim wasSent As Boolean = False
                Dim myDeptID As Integer = f.SelectedID(Me.DeptComboBox)

                'Get the EmployeeID of the next Dept in question
                'Get the phoneNumber of the Employee
                'Send the message
                Select Case LoginGroupID

                    Case 3
                        NextLoginGroupID = 4
                        myMessage = "Req #" & myREQNo & "|Dated " & Me.ReDateTimePicker.Text & " | Pending your initial approval. Please review."
                    Case 4
                        NextLoginGroupID = 5

                        myMessage = "Req #" & myREQNo & "|Dated " & Me.ReDateTimePicker.Text & " |Approved by DepartmentalLeader. Check funds availability."

                        '  "Requisition #REQ123 dated 20/04/2025 is ready for funds availability check."
                    Case 5 'Treasurer
                        NextLoginGroupID = 6
                        myMessage = "Req #" & myREQNo & "|Dated " & Me.ReDateTimePicker.Text & " | Funds available. Please approve."


                    Case 6 'Elder in Charge oF Treasury
                        NextLoginGroupID = 5
                        myMessage = "Req #" & myREQNo & "|Dated " & Me.ReDateTimePicker.Text & " | Approved. Disburse PettyCash if available"

                End Select
                Call GetNumber(NextLoginGroupID, myDeptID)
                phone = SendNumber

                'Check if there's an Opening Balance first
                Dim Gp As DataTable = Nothing
                Dim rowsk As Integer = 0
                Dim JournalIDs As Integer = 0
                Gp = GetDataTable("SMS_Sent", "*", {"DepartmentID = " & myDeptID, "JournalID = " & LoginGroupID, "RequestID = " & PassedPOID})
                If IsNothing(Gp) OrElse Gp.Rows.Count = 0 Then
                    ' SendNumber = "0728172134"
                End If
                rowsk = Gp.Rows.Count

                If rowsk > 0 Then

                Else

                    'Check if we had sent a message

                    ' 👉 Update popup form

                    ' Optional: Check length of message
                    If phone.Length > 0 Then
                        If myMessage.Length <= 160 Then
                            SendSMSAndTrack(LoginGroupID, phone, myMessage, myDeptID, PassedPOID)
                        Else
                            ' You can choose to send as is, split, or trim - for now we just send it
                            SendSMSAndTrack(LoginGroupID, phone, myMessage, myDeptID, PassedPOID)
                        End If

                    End If
                End If
                


                '  End If
                'Take the PO passed ID and use it to save the othere grids

                If ClearedStatusID = 66 Then 'Send the mail

                    fromAddress = ""

                    'call procedure to send the mail
                    'select all the records in the table and 
                    Dim emailSubject As String = ""
                    Dim emailBody As String = ""
                    Dim eHosts As String = ""
                    Dim NewCon2 As New OleDbConnection(GetConString)
                    If NewCon2.State = ConnectionState.Closed Then NewCon2.Open()
                    Dim rows As New OleDbCommand
                    Dim dr As OleDbDataReader = Nothing
                    Dim myStr As String = "SELECT * FROM [EmailSettings] WHERE ID = 2"
                    rows.CommandText = myStr
                    rows.Connection = NewCon2
                    dr = rows.ExecuteReader()
                    Do While dr.Read()
                        If Not dr("Subject") Is DBNull.Value Then emailSubject = dr("Subject")
                        If Not dr("Group") Is DBNull.Value Then emailBody = dr("Group")
                        If Not dr("OutgoingServer") Is DBNull.Value Then eHosts = dr("OutgoingServer")
                        If Not dr("SenderEmail") Is DBNull.Value Then fromAddress = dr("SenderEmail")
                        If Not dr("Password") Is DBNull.Value Then fromPass = dr("Password")
                        Exit Do
                    Loop
                    If NewCon2.State = ConnectionState.Open Then NewCon2.Close()

                    Call SaveSettings()

                    If SaveSet = True Then 'Save settings is True i.e OK

                        attach = ""
                        toAddress = GetEmailAdress(UserID)

                        MainMDI.StatusLabel.Text = "Exporting ..."
                        Me.Cursor = Cursors.WaitCursor

                        Dim count As Integer = 0
                        'Instantiate the Report

                        Me.ProjectsTableAdapter.Fill(Me.MyDataSet.Projects)
                        Me.POItemsRequestStatusTableAdapter.Fill(Me.MyDataSet.POItemsRequestStatus)
                        Me.POItemsRequestTableAdapter.Fill(Me.MyDataSet.POItemsRequest)
                        Me.UsersTableAdapter.Fill(Me.MyDataSet.Users)
                        Me.CompanyInfoTableAdapter.Fill(Me.MyDataSet.CompanyInfo)
                        Me.ActivityTableAdapter.Fill(Me.MyDataSet.Activity)
                        Me.POStoreTableAdapter.Fill(Me.MyDataSet.POStore)
                        Me.ActivityTableAdapter.Fill(Me.MyDataSet.Activity)

                        'Parameters
                        Dim RequestType As String = Me.RequestTypeComboBox.Text
                        Dim RequestNumber As String = Me.PONoTextBox.Text
                        Dim Project As String = "General"
                        Dim Activity As String = "General Church Budget"
                        Dim ScheduledFor As String = Me.ReDateTimePicker.Text & " To " & Me.RequiredByDateTimePicker.Text
                        Dim Location As String = Me.CountyComboBox.Text
                        Dim Amount As Double = Me.TotalAmtTextBox.Text

                        'Declare the Report Document to bind the Embedded Report
                        Dim cryRpt As New crEmailNotifications
                        'Set the Report Document Datasource using the form's Dataset
                        cryRpt.SetDataSource(Me.MyDataSet)
                        cryRpt.SetParameterValue("RequestType", RequestType)
                        cryRpt.SetParameterValue("RequestNumber", RequestNumber)
                        cryRpt.SetParameterValue("Project", Project)
                        cryRpt.SetParameterValue("Activity", Activity)
                        cryRpt.SetParameterValue("ScheduledFor", ScheduledFor)
                        cryRpt.SetParameterValue("Location", Location)
                        cryRpt.SetParameterValue("Amount", Amount)

                        cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, destinationPath & "\" & "REQUISITION" & " (" & PassedPOID & ")" & ".pdf")

                        attach = destinationPath & "\" & "REQUISITION" & " (" & PassedPOID & ")" & ".pdf"
                        '  attach = "C:\Users\administrator\Desktop\CheckMay" & ".pdf"

                        'call procedure to send the mail
                        Call EmailSending(toAddress, attach, emailSubject, emailBody, eHosts)

                        MainMDI.StatusLabel.Text = "Emailing Successful"
                    End If
                End If
                Call RefreshPORequests()

                Me.Close()

            End If

        Catch ex As Exception
            MessageBox.Show("Error! " & ex.Message)
        End Try

    End Sub

    Dim SendNumber As String = "0728172134"


    Private Sub GetNumber(ByVal mGroupID As Integer, ByVal myDeptID As Integer)

        'Check if there's an Opening Balance first
        Dim Gp As DataTable = Nothing
        SendNumber = "0728172134"
        Dim rows As Integer = 0
        Dim JournalIDs As Integer = 0

        If mGroupID = 5 Or mGroupID = 6 Then
            Gp = GetDataTable("Users", "*", {"GroupID = " & mGroupID})

        Else
            Gp = GetDataTable("Users", "*", {"DepartmentID = " & myDeptID, "GroupID = " & mGroupID})

        End If
        If IsNothing(Gp) OrElse Gp.Rows.Count = 0 Then
            SendNumber = "0728172134"
        End If
        rows = Gp.Rows.Count

        For g As Integer = 0 To rows - 1
            SendNumber = Gp.Rows(g)("LoginPoint")
            Exit For
        Next

    End Sub
    Public Function GetMyTablePK_GUID(ByVal GUIDField As String, ByVal MyGUID As String, ByVal MyPK As String, ByVal MyTable As String)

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

#Region "Email Procedures"

    Private Sub EmailSending(ByVal toAddrss As String, ByVal attach As String, ByVal eSubject As String, ByVal eBody As String, ByVal emHosts As String)

        'Reset Variables
        toAddress = ""
        emailSubject = ""
        emailBody = ""
        emailHosts = ""
        attachedFile = ""
        Dim i As Integer = 0

        toAddress = toAddrss

        'emailSubject = "Payslip"
        'emailBody = "Payslip attached"

        emailSubject = eSubject
        emailBody = eBody
        attachedFile = attach
        emailHosts = emHosts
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
                        Call NowSend(fromAddress, emailSubject, emailBody, eachTo, allAttachments, fromPass, emailHosts)

                        'allTo = New ArrayList()
                        'if address is valid, populate the recipient arraylist
                        '***************************************************************
                        'allTo.Add(eachTo)
                    End If

                End If

            Next i

        End If

    End Sub

    Public Sub NowSend(ByVal fromaddress As String, ByVal emailsubject As String, ByVal emailbody As String, ByVal toaddress As String, ByVal allAttachments As ArrayList, ByVal frompassword As String, ByVal MyHostss As String)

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
        Dim result = em.SendEmail(fromaddress, toaddress, emailsubject, emailbody, allAttachments, frompassword, MyHostss)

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
            '  If (expression.IsMatch(TextToValidate)) Then
            ' is valid email address
            Return True
            'Else
            '    ' is not valid email address
            '    Return False
            'End If

        Catch ex As Exception

            Throw ex

        End Try

    End Function

#End Region


    Public Function SendSMS(ByVal phoneNumber As String, ByVal message As String) As Boolean
        Try
            ' Force TLS 1.2 for security
            ServicePointManager.SecurityProtocol = CType(3072, SecurityProtocolType) ' TLS 1.2

            Dim username As String = "EMBACENTSDA"
            Dim apiKey As String = "atsk_b5a4f36d6dfd0a835dd3c359aca437fd530def02fcc898351a313d6d6b59a640cfcfcf07"
            Dim senderId As String = "EMBACENTSDA" ' Add your approved sender ID here
            Dim url As String = "https://api.africastalking.com/version1/messaging"

            ' Prepare POST data with senderId (added 'from' parameter)
            Dim postData As String = String.Format("username={0}&to={1}&message={2}&from={3}",
                                                 username,
                                                 phoneNumber,
                                                 Uri.EscapeDataString(message),
                                                 senderId)

            ' Create request
            Dim request As HttpWebRequest = CType(WebRequest.Create(url), HttpWebRequest)
            request.Method = "POST"
            request.Headers.Add("apiKey", apiKey)
            request.ContentType = "application/x-www-form-urlencoded"

            ' Write data
            Dim byteArray As Byte() = Encoding.UTF8.GetBytes(postData)
            request.ContentLength = byteArray.Length

            Using stream As Stream = request.GetRequestStream()
                stream.Write(byteArray, 0, byteArray.Length)
            End Using


            ' Get response
            Using response As HttpWebResponse = CType(request.GetResponse(), HttpWebResponse)
                Using reader As New StreamReader(response.GetResponseStream())
                    Dim result As String = reader.ReadToEnd()

                    ' Check for XML response format
                    If result.Contains("<AfricasTalkingResponse>") Then
                        ' Check for success (look for "Sent to 1/1" in the message)
                        If result.Contains("<Message>Sent to 1/1") Then
                            Return True
                        ElseIf result.Contains("<status>UserInBlacklist</status>") Then
                            ' Check if this is a premium/shortcode number that can bypass restrictions
                            If phoneNumber.StartsWith("+2547") Or phoneNumber.StartsWith("+2541") Then ' Kenyan mobile number
                                ' Attempt to unblock via USSD (this may not work for all carriers)
                                Dim ussdCode As String = "*456*9#"
                                MsgBox("Number {phoneNumber} is blocked. Ask recipient to dial {ussdCode} to unblock promotional messages")

                                ' Optionally try resending as transactional SMS
                                ' You would need to check with Africa's Talking for proper implementation
                                ' Dim transactionalResult = SendTransactionalSMS(phoneNumber, message)
                            End If

                            ' Refund wallet since message wasn't delivered
                            '  RefundWalletDeduction(phoneNumber, message.Length) ' Implement this function

                            Return False
                        Else
                            ' Try to extract the error message from XML
                            Dim msgStart As Integer = result.IndexOf("<Message>") + 9
                            Dim msgEnd As Integer = result.IndexOf("</Message>", msgStart)
                            If msgStart >= 0 AndAlso msgEnd > msgStart Then
                                Dim errorMsg As String = result.Substring(msgStart, msgEnd - msgStart)
                                MsgBox("SMS sending failed: " & errorMsg)
                            Else
                                MsgBox("SMS sending failed. Response: " & result)
                            End If
                            Return False
                        End If
                    Else
                        ' Handle non-XML responses
                        MsgBox("Unexpected response format: " & result)
                        Return False
                    End If
                End Using
            End Using


        Catch ex As WebException
            ' Handle web exceptions specifically
            If ex.Response IsNot Nothing Then
                Using stream As Stream = ex.Response.GetResponseStream()
                    Using reader As New StreamReader(stream)
                        Dim errorResponse As String = reader.ReadToEnd()
                        If errorResponse.Contains("<AfricasTalkingResponse>") Then
                            Dim msgStart As Integer = errorResponse.IndexOf("<Message>") + 9
                            Dim msgEnd As Integer = errorResponse.IndexOf("</Message>", msgStart)
                            If msgStart >= 0 AndAlso msgEnd > msgStart Then
                                MsgBox("API Error: " & errorResponse.Substring(msgStart, msgEnd - msgStart))
                            Else
                                MsgBox("API Error: " & errorResponse)
                            End If
                        Else
                            MsgBox("API Error: " & errorResponse)
                        End If
                    End Using
                End Using
            Else
                MsgBox("Network Error: " & ex.Message)
            End If
            Return False

        Catch ex As Exception
            MsgBox("Error sending SMS: " & ex.Message)
            Return False
        End Try
    End Function

    Sub SendSMSAndTrack(ByVal journalID As Integer, ByVal phone As String, ByVal message As String, ByVal myDepartmentID As Integer, ByVal myPassedRequestID As Integer)
        ' Example SMS sending function (replace this with your actual API call)
        ' Assuming SendSMS returns True if the SMS was successfully sent
        If SendSMS(phone, message) Then
            ' If SMS was sent successfully, insert the record into SMS_Sent table

            Dim NewCon As New OleDbConnection(GetConString)
            Try
                If NewCon.State = ConnectionState.Closed Then NewCon.Open()

                ' Use parameterized query with proper date handling
                Dim insertSMS As New OleDbCommand("INSERT INTO SMS_Sent (JournalID, PhoneNumber, Message, DateSent, Status, IsFailed, DepartmentID, RequestID) VALUES (?, ?, ?, ?, ?, ?, ?, ?)", NewCon)

                ' Add parameters in EXACT same order as columns in SQL
                insertSMS.Parameters.AddWithValue("?", journalID)
                insertSMS.Parameters.AddWithValue("?", phone)
                insertSMS.Parameters.AddWithValue("?", message)

                ' Critical fix for MS Access dates:
                insertSMS.Parameters.Add("?", OleDbType.DBDate).Value = DateTime.Now ' Special handling for Access dates

                insertSMS.Parameters.AddWithValue("?", "Sent")
                insertSMS.Parameters.AddWithValue("?", False) ' False means not failed
                insertSMS.Parameters.AddWithValue("?", myDepartmentID)
                insertSMS.Parameters.AddWithValue("?", myPassedRequestID)

                Dim Ks As Integer = insertSMS.ExecuteNonQuery()

                'Update Field Val of the Journal
                Dim kp As Integer = UpdateFieldVal("Journal", "JournalID", journalID, "isSent = " & True)

            Catch ex As Exception
                ' Always log errors
                MsgBox("Error saving SMS record: " & ex.Message, MsgBoxStyle.Critical)
                ' Consider rolling back any related transactions here
            Finally
                ' Ensure connection is closed even if error occurs
                If NewCon.State = ConnectionState.Open Then NewCon.Close()
            End Try
        Else
            Dim NewCon As New OleDbConnection(GetConString)
            Try
                If NewCon.State = ConnectionState.Closed Then NewCon.Open()

                ' Use parameterized query with proper date handling
                Dim insertSMS As New OleDbCommand("INSERT INTO SMS_Sent (JournalID, PhoneNumber, Message, DateSent, Status, IsFailed, DepartmentID, RequestID) VALUES (?, ?, ?, ?, ?, ?, ?, ?)", NewCon)

                ' Add parameters in EXACT same order as columns in SQL
                insertSMS.Parameters.AddWithValue("?", journalID)
                insertSMS.Parameters.AddWithValue("?", phone)
                insertSMS.Parameters.AddWithValue("?", message)

                ' Critical fix for MS Access dates:
                insertSMS.Parameters.Add("?", OleDbType.DBDate).Value = DateTime.Now ' Special handling for Access dates

                insertSMS.Parameters.AddWithValue("?", "Failed")
                insertSMS.Parameters.AddWithValue("?", True) ' False means not failed
                insertSMS.Parameters.AddWithValue("?", myDepartmentID)
                insertSMS.Parameters.AddWithValue("?", myPassedRequestID)

                Dim Ks As Integer = insertSMS.ExecuteNonQuery()

                'Update Field Val of the Journal
                Dim kp As Integer = UpdateFieldVal("Journal", "JournalID", journalID, "isSent = " & True)

            Catch ex As Exception
                ' Always log errors
                MsgBox("Error saving SMS record: " & ex.Message, MsgBoxStyle.Critical)
                ' Consider rolling back any related transactions here
            Finally
                ' Ensure connection is closed even if error occurs
                If NewCon.State = ConnectionState.Open Then NewCon.Close()
            End Try

        End If
    End Sub

    Private Function GenNos(ByVal MyID As Integer) As String

        Dim NewNo As String = ""
        Dim Conc As String = ""
        Try

            NewNo = CoInitials & "/" & MyID

            If MyID > 999 Then
                Conc = ""
            ElseIf MyID > 99 Then
                Conc = "0"
            ElseIf MyID > 9 Then
                Conc = "0"
            Else
                Conc = "000"
            End If

            NewNo = "REQ.No " & CoInitials & "/" & Conc & MyID

            'Update Procedure
            Dim RecAffected As Integer = 0
            Dim NewCon As New OleDbConnection(GetConString)
            If NewCon.State = ConnectionState.Closed Then NewCon.Open()

            Dim Rows As New OleDbCommand("UPDATE POItemsRequest SET PONumber = '" & NewNo & _
                                        "', LastUpdated = '" & Date.Now() & _
                                         "' WHERE (PORequestID = " & MyID & ")", NewCon)

            RecAffected = Rows.ExecuteNonQuery

            If NewCon.State = ConnectionState.Open Then NewCon.Close()

        Catch ex As Exception
            MsgBox(" Error! " & ex.Message, MsgBoxStyle.Exclamation)
        End Try

        Return NewNo

    End Function

    Private Function ValidateGrid()

        Dim Valid As Boolean = True
        Dim ItemsRwCount As Integer = 0
        Dim i As Integer = 0
        Dim Dated As Date = Date.Today()
        Dim RequiredByDate As Date = Me.RequiredByDateTimePicker.Value.Date
        Dim DRequested As Date = Me.ReDateTimePicker.Value.Date

        Dim SRowCount As Integer = 0
        Dim s As Integer = 0

        Dim vRows As Integer = 0
        Dim v As Integer = 0

        'Count on grids if its n approval or an editing/add or such

        If Me.ItemDataGridView.Enabled = False Then
            ItemsRwCount = ItemDataGridView.RowCount
            ' SRowCount = Me.JournalPLDataGridView.RowCount
        Else 'Editing
            ItemsRwCount = ItemDataGridView.RowCount - 1

        End If


        Dim RTypeID As Integer = Me.RequestTypeComboBox.SelectedValue

        'If DRequested > Dated Then
        '    Valid = False
        '    System.Console.Beep()
        '    MainMDI.StatusLabel.Text = "Date of Requisition should not be in the future"
        '    Return Valid
        '    Exit Function

        'End If

        'Allow any dates
        'If _POID = 0 Then
        '    If DRequested < Dated Then
        '        Valid = False
        '        System.Console.Beep()
        '        MainMDI.StatusLabel.Text = "Date of Requisition should be todays date"
        '        Return Valid
        '        Exit Function

        '    End If
        'End If

        'If Me.PONoTextBox.Text = "" Then
        '    Valid = False
        '    System.Console.Beep()
        '    MainMDI.StatusLabel.Text = "Provide the Requisition Number"
        '    Return Valid
        '    Exit Function

        'End If
        If DRequested > RequiredByDate Then
            Valid = False
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Check the Required By Date"
            Return Valid
            Exit Function
        End If

        If Me.ProgManagerComboBox.Enabled And Me.ProgManagerComboBox.SelectedIndex = -1 Then
            Valid = False
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "No Program Manager Selected"
            Return Valid
            Exit Function
        End If

        If Me.HoUComboBox.Enabled And Me.HoUComboBox.SelectedIndex = -1 Then
            Valid = False
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "No Departmental Leader Selected"
            Return Valid
            Exit Function
        End If

        If Me.OperationsComboBox.Enabled And Me.OperationsComboBox.SelectedIndex = -1 Then
            Valid = False
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "No ElderInCharge Selected"
            Return Valid
            Exit Function
        End If

        If Me.FinanceComboBox.Enabled And Me.FinanceComboBox.SelectedIndex = -1 Then
            Valid = False
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "No Church Treasurer Selected"
            Return Valid
            Exit Function
        End If

        If Me.PrinInvestigatorComboBox.Enabled And Me.PrinInvestigatorComboBox.SelectedIndex = -1 Then
            Valid = False
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "No ElderInCharge(Treasury) Selected"
            Return Valid
            Exit Function
        End If

        ' If LoginGroupID = 2 Then
        Select Case RTypeID

            Case 1 'Store
                If Me.CountyComboBox.Enabled = True Or Me.RequestTypeComboBox.Enabled = True Then

                    If ItemsRwCount = 0 Then
                        Valid = False
                        System.Console.Beep()
                        MainMDI.StatusLabel.Text = "No Items is listed"
                        Return Valid
                        Exit Function
                    End If
                End If

            Case 2 'PO
                If Me.CountyComboBox.Enabled = True Or Me.RequestTypeComboBox.Enabled = True Then

                    If ItemsRwCount = 0 And SRowCount = 0 Then
                        Valid = False
                        System.Console.Beep()
                        MainMDI.StatusLabel.Text = "No Items Or Services is listed"
                        Return Valid
                        Exit Function

                    End If
                End If
            Case 3 'Vehicle
                If Me.CountyComboBox.Enabled = True Or Me.RequestTypeComboBox.Enabled = True Then
                    If vRows = 0 Then
                        Valid = False
                        System.Console.Beep()
                        MainMDI.StatusLabel.Text = "No Vehicles is listed"
                        Return Valid
                        Exit Function
                    End If

                End If
        End Select

        Do While i < ItemsRwCount
            If Me.ItemDataGridView(Me.dgvItemID.DisplayIndex, i).Value Is Nothing Then
                Valid = False
                System.Console.Beep()
                MainMDI.StatusLabel.Text = "No item selected: Row (" & i + 1 & ")"
                Return Valid
                Exit Function
            ElseIf Me.ItemDataGridView(Me.dgvItemID.DisplayIndex, i).Value = 0 Then
                Valid = False
                System.Console.Beep()
                MainMDI.StatusLabel.Text = "No item selected: Row (" & i + 1 & ")"
                Return Valid
                Exit Function

                'ElseIf Me.ItemDataGridView(Me.DialogJournalBSDataGridProjectID.DisplayIndex, i).Value = 0 Then
                '    Valid = False
                '    System.Console.Beep()
                '    MainMDI.StatusLabel.Text = "No Program selected: Row (" & i + 1 & ")"
                '    Return Valid
                '    Exit Function

                'ElseIf Me.ItemDataGridView(Me.DialogJournalBSDataGridProjectID.DisplayIndex, i).Value Is Nothing Then
                '    Valid = False
                '    System.Console.Beep()
                '    MainMDI.StatusLabel.Text = "No Program selected: Row (" & i + 1 & ")"
                '    Return Valid
                '    Exit Function

                'ElseIf Me.ItemDataGridView(Me.dgvRequiredBy.DisplayIndex, i).Value < Dated Then
                '    Valid = False
                '    System.Console.Beep()
                '    MainMDI.StatusLabel.Text = "Date Required should not be before Date of Requisition: Row (" & i + 1 & ")"
                '    Return Valid
                '    Exit Function
            End If
            i += 1
        Loop

        If RTypeID = 2 Then 'PI


        ElseIf RTypeID = 3 Then 'Vehicles


        End If
        '  End If

        Return Valid

    End Function

#Region "Other Regions"



#End Region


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

                'Added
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

            Dim RTypeID As Integer = Me.RequestTypeComboBox.SelectedValue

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
    ''' 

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
    ''' 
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
    ''' 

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
    ''' 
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

        'If Me.FileListBox.Tag Is DBNull.Value Then Me.FileListBox.Tag = ""
        'If Me.FileListBox.Tag Is Nothing Then Me.FileListBox.Tag = ""

        'If Me.FileListBox.Tag <> "" Then

        '    Dim pic() As String = Me.FileListBox.Tag.ToString.Split("|")
        '    For Each p As String In pic
        '        Me.FileListBox.Items.Add(p)
        '    Next

        '    If Me.FileListBox.Items.Count > 0 Then Me.FileListBox.SelectedIndex = 0

        'End If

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

    Private Sub CancelBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CancelBtn.Click
        MainMDI.StatusLabel.Text = "Ready..."
        Me.Close()
    End Sub

#Region "PLGrid"

    Dim ismyForward As Boolean = False
    Dim SelRate As Double = 1.0





    Dim myCustSymb As String = ""
    Dim CustRate As Double = 0.0

    Private Sub GetCustomerSymbol(ByVal myID As Integer)

        Dim NewCon As New OleDbConnection(GetConString)
        If NewCon.State = ConnectionState.Closed Then NewCon.Open()
        Dim dr As OleDbDataReader
        Dim Rows As New OleDbCommand
        Dim str As String = ""
        myCustSymb = "KES"
        str = "SELECT * FROM [Currency] WHERE CurrencyID = " & myID
        Rows.CommandText = str
        Rows.Connection = NewCon
        dr = Rows.ExecuteReader()

        Do While dr.Read()
            If Not dr("Symbol") Is DBNull.Value Then myCustSymb = dr("Symbol")
            If Not dr("Rate") Is DBNull.Value Then CustRate = dr("Rate")

            Exit Do
        Loop
        If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()
        If NewCon.State = ConnectionState.Open Then NewCon.Close()

    End Sub

    Dim ExpenseAcBal As Double = 0.0
    Dim ExpenseAcBudget As Double = 0.0
    Dim ExpenseCurrID As Integer = 1
    Dim ExpenseCurrSymbol As String = "KES"
    Dim ExpensesBal As Double = 0.0


    Private Sub AccountsBal(ByVal ProjectID As Integer, ByVal LevelID As Integer)

        Dim TotalBal As Double = 0.0
        Dim myAmt As Double = 0.0
        Dim DrCrID As Integer = 0
        Dim ActID As Integer = 21
        Dim Rate As Double = 1.0
        Dim ProjID As Integer = ProjectID
        Dim SuppID As Integer = 1.0
        ExpenseAcBal = 0.0
        ExpensesBal = 0.0
        Dim ProjCurrID As Integer = 1
        Dim TransCurrID As Integer = 1
        Dim BankCurrID As Integer = 1
        Dim ProjRate As Double = 1.0
        'Added codes for Writing/ Transfers/ other balances
        Dim SelTypeID As Integer = 27
        Dim EqTotalBal As Double = 0.0

        Dim NewCon As New OleDbConnection(GetConString)
        If NewCon.State = ConnectionState.Closed Then NewCon.Open()
        Dim dr As OleDbDataReader
        Dim rows As New OleDbCommand
        Dim Str As String = ""

        If LevelID = 1 Then
            Str = "SELECT * FROM ActPosting WHERE JournalPLID > 0 And GrantID = 0 And ProjectID = " & ProjID
        Else
            Str = "SELECT * FROM ActPosting WHERE JournalPLID > 0 And GrantID = " & ProjID

        End If
        rows.CommandText = Str
        rows.Connection = NewCon
        dr = rows.ExecuteReader()

        Do While dr.Read()
            myAmt = 0.0
            Rate = 1.0
            DrCrID = 0
            TransCurrID = 1
            If Not dr("DrCrID") Is DBNull.Value Then DrCrID = dr("DrCrID")
            If Not dr("Amount") Is DBNull.Value Then myAmt = dr("Amount")
            If Not dr("ExchangeRate") Is DBNull.Value Then Rate = dr("ExchangeRate")
            If Not dr("CurrencyID") Is DBNull.Value Then TransCurrID = dr("CurrencyID")
            If SelTypeID = 27 Then If Not dr("CurrencyID") Is DBNull.Value Then TransCurrID = dr("CurrencyID")

            'Now Find the Projects currency / Supplier CurrencyID(TransactionID)

            If SelTypeID = 27 Then


            Else
                Me.AccountsTableAdapter.Fill(Me.MyDataSet.Accounts)
                Dim MyBankRow As MainDataSet.AccountsRow
                Dim MyBankArray As Array = Me.MyDataSet.Tables("Accounts").Select("AccountID =" & ActID)
                For Each MyBankRow In MyBankArray
                    BankCurrID = MyBankRow.CurrencyID
                    Exit For
                Next

            End If


            'TestBank/ Projects


            If SelTypeID = 27 Then
                If TransCurrID <> ProjCurrID Then
                    'Get the Current Rates
                    If DrCrID = 1 Then 'Debit

                        If ProjCurrID > 1 Then
                            If TransCurrID > 1 Then
                                TotalBal += ((myAmt * Rate) / ProjRate)
                            Else
                                TotalBal += ((myAmt / Rate) / ProjRate)
                            End If
                        Else
                            TotalBal += (myAmt * Rate)

                        End If
                    ElseIf DrCrID = 2 Then 'Credit

                        If TransCurrID > 1 Then
                            TotalBal -= ((myAmt * Rate) / ProjRate)

                        Else
                            TotalBal -= ((myAmt / Rate) / ProjRate)
                        End If
                    Else
                        TotalBal -= (myAmt * Rate)
                    End If


                Else

                    If DrCrID = 1 Then 'Debit
                        TotalBal += (myAmt)
                    ElseIf DrCrID = 2 Then 'Credit
                        TotalBal -= (myAmt)
                    End If

                End If
            Else

                If TransCurrID <> BankCurrID Then
                    'Get the Current Rates
                    If DrCrID = 1 Then 'Debit
                        TotalBal += (myAmt * Rate)
                    ElseIf DrCrID = 2 Then 'Credit
                        TotalBal -= (myAmt * Rate)
                    End If

                Else

                    If DrCrID = 1 Then 'Debit
                        TotalBal += (myAmt)
                    ElseIf DrCrID = 2 Then 'Credit
                        TotalBal -= (myAmt)
                    End If

                End If
            End If

        Loop

        ExpenseAcBal = TotalBal
        ExpensesBal = ExpenseAcBudget - ExpenseAcBal

        If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()
        If NewCon.State = ConnectionState.Open Then NewCon.Close()

    End Sub

    Private Sub GetExpenseBudgetAmount(ByVal ProjectID As Integer, ByVal LevelID As Integer)

        Dim NewCon As New OleDbConnection(GetConString)
        If NewCon.State = ConnectionState.Closed Then NewCon.Open()
        Dim dr As OleDbDataReader
        Dim Rows As New OleDbCommand
        Dim str As String = ""
        ExpenseAcBudget = 0.0
        ExpenseCurrID = 1

        Dim testTotal As Double = 0.0

        Select Case LevelID

            Case 1 'ProjectTable
                str = "SELECT * FROM Projects WHERE ProjectID = " & ProjectID

            Case 2 'Activity/ParentActivityIDs
                str = "SELECT * FROM Activity WHERE isBudget = 1 And ParentActivityID = " & ProjectID

            Case 3 'Activity/ActivityID
                '   str = "SELECT * FROM Activity WHERE AccountID = " & AccountID & " And ProjectID = " & ProjectID
                str = "SELECT * FROM Activity WHERE isBudget = 1 And ActivityID = " & ProjectID

        End Select
        Rows.CommandText = str
        Rows.Connection = NewCon
        dr = Rows.ExecuteReader()

        Do While dr.Read()
            If LevelID = 1 Then
                If Not dr("Budgeted") Is DBNull.Value Then ExpenseAcBudget = dr("Budgeted")
                If Not dr("DonorCurrency") Is DBNull.Value Then ExpenseCurrID = dr("DonorCurrency")

            ElseIf LevelID = 2 Then
                If Not dr("Budget") Is DBNull.Value Then ExpenseAcBudget += dr("Budget")
                If Not dr("CurrencyID") Is DBNull.Value Then ExpenseCurrID = dr("CurrencyID")

            Else
                If Not dr("Budget") Is DBNull.Value Then ExpenseAcBudget = dr("Budget")
                If Not dr("CurrencyID") Is DBNull.Value Then ExpenseCurrID = dr("CurrencyID")

            End If

        Loop

        If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()
        If NewCon.State = ConnectionState.Open Then NewCon.Close()

    End Sub



    Private Sub JournalPLDataGridView_CellLeave(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs)

    End Sub


    Private Sub PLComputation()

        'Call procedures
        'Call AccountDescription()

        TotalAmt = BSTaxAmt + BSTotalAmt + PLTaxAmt + PLTotalAmt
        Me.TotalAmtTextBox.Text = TotalAmt

        TotalAmtNoDisc = BSTaxAmtNoDisc + BSTotalAmtNoDisc + PLTaxAmt + PLTotalAmt
        Me.DiscountedAmtTextBox.Text = TotalAmtNoDisc

        Dim ItmsTab As Decimal = BSTotalAmt + BSTaxAmt
        Dim ExpTab As Decimal = PLTotalAmt + PLTaxAmt

        FormatMe(Me.TotalAmtTextBox)

    End Sub

    Dim myNodeLevel As Integer = 0
    Dim AcPLLevel As Integer = 0
    Dim AcPLProjID As Integer = 0



    Private Sub PLProjectTreeList_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Function MyAcName(ByVal MyID As Integer) As String

        Dim Name As String = ""
        Dim AcName As String = ""
        Dim AcNo As String = ""
        Dim dr As OleDbDataReader
        Dim rows As New OleDbCommand
        Dim NewCon As New OleDbConnection(GetConString)
        If NewCon.State = ConnectionState.Closed Then NewCon.Open()
        Dim myStr As String = "SELECT AccountNo, Account FROM Accounts WHERE AccountID = " & MyID
        rows.CommandText = myStr
        rows.Connection = NewCon
        dr = rows.ExecuteReader()
        Do While dr.Read()
            If Not dr("AccountNo") Is DBNull.Value Then AcNo = dr("AccountNo")
            If Not dr("Account") Is DBNull.Value Then AcName = dr("Account")
            Exit Do
        Loop
        Name = AcName & " - " & AcNo
        If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()
        If NewCon.State = ConnectionState.Open Then NewCon.Close()

        Return Name

    End Function


#End Region

    Private Sub CloseBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloseBtn.Click
        MainMDI.StatusLabel.Text = "Ready..."
        Me.Close()

    End Sub


    Private Sub VBSProjectTreeList_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub lperkmTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lperkmTextBox.TextChanged

        myPrec = 10
        myDec = 0

        Dim mLen As Integer = 0
        Dim dLen As Integer = 0

        If Me.lperkmTextBox.Text.Contains(".") Then
            mLen = Me.lperkmTextBox.Text.Trim.Substring(0, Me.lperkmTextBox.Text.Trim.IndexOf(".")).Length
            If Me.lperkmTextBox.Text.Trim.Substring(Me.lperkmTextBox.Text.Trim.IndexOf(".") + 1).Length > 0 Then
                dLen = Me.lperkmTextBox.Text.Trim.Substring(Me.lperkmTextBox.Text.Trim.IndexOf(".") + 1).Length
            Else
                dLen = 0
                Me.lperkmTextBox.Text = Me.lperkmTextBox.Text.TrimEnd(".")
            End If
        Else
            mLen = Me.lperkmTextBox.Text.Trim.Length
        End If

        If mLen > myPrec Then
            MessageBox.Show("The figure you entered is larger than permissible" & vbCr & vbCr & _
            "Please enter figure not exceeding " & myPrec & " digits", "Data Overflow", _
            MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End If

        If dLen > myDec Then
            MessageBox.Show("The figure you entered is larger than permissible" & vbCr & vbCr & _
            "Please enter decimals not exceeding " & myDec & " digits", "Data Overflow", _
            MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End If

        Call ValidateTMe(Me.lperkmTextBox, myPrec, 1, myDec)

        'If Me.lperkmTextBox.Text.ToString.Trim() <> Me.lperkmTextBox.Tag Then

        '    isDirty = True
        '    hasChanged += 1

        '    SaveReset(True)
        '    PrintReset(True)

        '    Me.UndoNavButton.Enabled = True

        'End If

        If Me.lperkmTextBox.Text = "" Then Me.lperkmTextBox.Text = 0
        If Me.lperkmTextBox.Text < 0 Then Me.lperkmTextBox.Text = 0

        Call ComputeBudget()
    End Sub

    Private Sub FuelLitresTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles FuelLitresTextBox.TextChanged

    End Sub

    Private Sub OilLitresTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OilLitresTextBox.TextChanged
        myPrec = 10
        myDec = 0

        Dim mLen As Integer = 0
        Dim dLen As Integer = 0

        If Me.OilLitresTextBox.Text.Contains(".") Then
            mLen = Me.OilLitresTextBox.Text.Trim.Substring(0, Me.OilLitresTextBox.Text.Trim.IndexOf(".")).Length
            If Me.OilLitresTextBox.Text.Trim.Substring(Me.OilLitresTextBox.Text.Trim.IndexOf(".") + 1).Length > 0 Then
                dLen = Me.OilLitresTextBox.Text.Trim.Substring(Me.OilLitresTextBox.Text.Trim.IndexOf(".") + 1).Length
            Else
                dLen = 0
                Me.OilLitresTextBox.Text = Me.OilLitresTextBox.Text.TrimEnd(".")
            End If
        Else
            mLen = Me.OilLitresTextBox.Text.Trim.Length
        End If

        If mLen > myPrec Then
            MessageBox.Show("The figure you entered is larger than permissible" & vbCr & vbCr & _
            "Please enter figure not exceeding " & myPrec & " digits", "Data Overflow", _
            MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End If

        If dLen > myDec Then
            MessageBox.Show("The figure you entered is larger than permissible" & vbCr & vbCr & _
            "Please enter decimals not exceeding " & myDec & " digits", "Data Overflow", _
            MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End If

        Call ValidateTMe(Me.OilLitresTextBox, myPrec, 1, myDec)

        'If Me.OilLitresTextBox.Text.ToString.Trim() <> Me.OilLitresTextBox.Tag Then

        '    isDirty = True
        '    hasChanged += 1

        '    SaveReset(True)
        '    PrintReset(True)

        '    Me.UndoNavButton.Enabled = True

        'End If

        Call ComputeBudget()
    End Sub

    Private Sub OilRateTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OilRateTextBox.TextChanged
        myPrec = 10
        myDec = 0

        Dim mLen As Integer = 0
        Dim dLen As Integer = 0

        If Me.OilRateTextBox.Text.Contains(".") Then
            mLen = Me.OilRateTextBox.Text.Trim.Substring(0, Me.OilRateTextBox.Text.Trim.IndexOf(".")).Length
            If Me.OilRateTextBox.Text.Trim.Substring(Me.OilRateTextBox.Text.Trim.IndexOf(".") + 1).Length > 0 Then
                dLen = Me.OilRateTextBox.Text.Trim.Substring(Me.OilRateTextBox.Text.Trim.IndexOf(".") + 1).Length
            Else
                dLen = 0
                Me.OilRateTextBox.Text = Me.OilRateTextBox.Text.TrimEnd(".")
            End If
        Else
            mLen = Me.OilRateTextBox.Text.Trim.Length
        End If

        If mLen > myPrec Then
            MessageBox.Show("The figure you entered is larger than permissible" & vbCr & vbCr & _
            "Please enter figure not exceeding " & myPrec & " digits", "Data Overflow", _
            MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End If

        If dLen > myDec Then
            MessageBox.Show("The figure you entered is larger than permissible" & vbCr & vbCr & _
            "Please enter decimals not exceeding " & myDec & " digits", "Data Overflow", _
            MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End If

        Call ValidateTMe(Me.OilRateTextBox, myPrec, 1, myDec)

        'If Me.OilRateTextBox.Text.ToString.Trim() <> Me.OilRateTextBox.Tag Then

        '    isDirty = True
        '    hasChanged += 1

        '    SaveReset(True)
        '    PrintReset(True)

        '    Me.UndoNavButton.Enabled = True

        'End If

        Call ComputeBudget()
    End Sub

    Private Sub FuelRateTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles FuelRateTextBox.TextChanged
        myPrec = 10
        myDec = 0

        Dim mLen As Integer = 0
        Dim dLen As Integer = 0

        If Me.FuelRateTextBox.Text.Contains(".") Then
            mLen = Me.FuelRateTextBox.Text.Trim.Substring(0, Me.FuelRateTextBox.Text.Trim.IndexOf(".")).Length
            If Me.FuelRateTextBox.Text.Trim.Substring(Me.FuelRateTextBox.Text.Trim.IndexOf(".") + 1).Length > 0 Then
                dLen = Me.FuelRateTextBox.Text.Trim.Substring(Me.FuelRateTextBox.Text.Trim.IndexOf(".") + 1).Length
            Else
                dLen = 0
                Me.FuelRateTextBox.Text = Me.FuelRateTextBox.Text.TrimEnd(".")
            End If
        Else
            mLen = Me.FuelRateTextBox.Text.Trim.Length
        End If

        If mLen > myPrec Then
            MessageBox.Show("The figure you entered is larger than permissible" & vbCr & vbCr & _
            "Please enter figure not exceeding " & myPrec & " digits", "Data Overflow", _
            MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End If

        If dLen > myDec Then
            MessageBox.Show("The figure you entered is larger than permissible" & vbCr & vbCr & _
            "Please enter decimals not exceeding " & myDec & " digits", "Data Overflow", _
            MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End If

        Call ValidateTMe(Me.FuelRateTextBox, myPrec, 1, myDec)

        'If Me.FuelRateTextBox.Text.ToString.Trim() <> Me.FuelRateTextBox.Tag Then

        '    isDirty = True
        '    hasChanged += 1

        '    SaveReset(True)
        '    PrintReset(True)

        '    Me.UndoNavButton.Enabled = True

        'End If

        If Me.FuelRateTextBox.Text = "" Then Me.FuelRateTextBox.Text = 0
        If Me.FuelRateTextBox.Text < 0 Then Me.FuelRateTextBox.Text = 0


        Call ComputeBudget()

    End Sub

    Private Sub FuelOilBudgetTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles FuelOilBudgetTextBox.TextChanged

    End Sub

    Private Sub DSABudgetTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DSABudgetTextBox.TextChanged
        myPrec = 18
        myDec = 2

        Dim mLen As Integer = 0
        Dim dLen As Integer = 0

        If Me.DSABudgetTextBox.Text.Contains(".") Then
            mLen = Me.DSABudgetTextBox.Text.Trim.Substring(0, Me.DSABudgetTextBox.Text.Trim.IndexOf(".")).Length
            If Me.DSABudgetTextBox.Text.Trim.Substring(Me.DSABudgetTextBox.Text.Trim.IndexOf(".") + 1).Length > 0 Then
                dLen = Me.DSABudgetTextBox.Text.Trim.Substring(Me.DSABudgetTextBox.Text.Trim.IndexOf(".") + 1).Length
            Else
                dLen = 0
                Me.DSABudgetTextBox.Text = Me.DSABudgetTextBox.Text.TrimEnd(".")
            End If
        Else
            mLen = Me.DSABudgetTextBox.Text.Trim.Length
        End If

        If mLen > myPrec Then
            MessageBox.Show("The figure you entered is larger than permissible" & vbCr & vbCr & _
            "Please enter figure not exceeding " & myPrec & " digits", "Data Overflow", _
            MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End If

        If dLen > myDec Then
            MessageBox.Show("The figure you entered is larger than permissible" & vbCr & vbCr & _
            "Please enter decimals not exceeding " & myDec & " digits", "Data Overflow", _
            MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End If

        Call ValidateTMe(Me.DSABudgetTextBox, myPrec, 1, myDec)

        'If Me.DSABudgetTextBox.Text.ToString.Trim() <> Me.DSABudgetTextBox.Tag Then

        '    isDirty = True
        '    hasChanged += 1

        '    SaveReset(True)
        '    PrintReset(True)

        '    Me.UndoNavButton.Enabled = True

        'End If

        Call ComputeBudget()
    End Sub

    Private Sub ContingencyBudgetTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ContingencyBudgetTextBox.TextChanged
        myPrec = 18
        myDec = 2

        Dim mLen As Integer = 0
        Dim dLen As Integer = 0

        If Me.ContingencyBudgetTextBox.Text.Contains(".") Then
            mLen = Me.ContingencyBudgetTextBox.Text.Trim.Substring(0, Me.ContingencyBudgetTextBox.Text.Trim.IndexOf(".")).Length
            If Me.ContingencyBudgetTextBox.Text.Trim.Substring(Me.ContingencyBudgetTextBox.Text.Trim.IndexOf(".") + 1).Length > 0 Then
                dLen = Me.ContingencyBudgetTextBox.Text.Trim.Substring(Me.ContingencyBudgetTextBox.Text.Trim.IndexOf(".") + 1).Length
            Else
                dLen = 0
                Me.ContingencyBudgetTextBox.Text = Me.ContingencyBudgetTextBox.Text.TrimEnd(".")
            End If
        Else
            mLen = Me.ContingencyBudgetTextBox.Text.Trim.Length
        End If

        If mLen > myPrec Then
            MessageBox.Show("The figure you entered is larger than permissible" & vbCr & vbCr & _
            "Please enter figure not exceeding " & myPrec & " digits", "Data Overflow", _
            MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End If

        If dLen > myDec Then
            MessageBox.Show("The figure you entered is larger than permissible" & vbCr & vbCr & _
            "Please enter decimals not exceeding " & myDec & " digits", "Data Overflow", _
            MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End If

        Call ValidateTMe(Me.ContingencyBudgetTextBox, myPrec, 1, myDec)

        'If Me.ContingencyBudgetTextBox.Text.ToString.Trim() <> Me.ContingencyBudgetTextBox.Tag Then

        '    isDirty = True
        '    hasChanged += 1

        '    SaveReset(True)
        '    PrintReset(True)

        '    Me.UndoNavButton.Enabled = True

        'End If

        Call ComputeBudget()
    End Sub

    Private Sub OdometerTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OdometerTextBox.TextChanged

    End Sub

#Region "Manifest"
    Dim Days As Integer = 0
    Dim isPetrol As Boolean = False
    Dim Km As Integer = 0
    Dim lperkm As Integer = 0
    Dim FuelLitres As Integer = 0
    Dim FuelRate As Integer = 0
    Dim OilLitres As Integer = 0
    Dim OilRate As Integer = 0
    Dim Notes As String = String.Empty
    Dim FuelOilBudget As Integer = 0
    Dim DSABudget As Integer = 0
    Dim ContingencyBudget As Integer = 0
    Dim TotalBudget As Integer = 0
    Dim Proc As String = String.Empty
    Private isDirty As Boolean = False
    Dim hasChanged As Integer = 0
    Dim myPrec As Integer
    Dim myDec As Integer = 0

    Private Sub GetTotals()
        Dim i As Integer = 0
        Dim pass As Integer = 0
        Dim dist As Integer = 0
        Dim Kg As Double = 0.0
        Dim days As Integer = 0
        Dim Flitres As Double = 0.0
        Dim lPerKm As Integer = 0
        If String.IsNullOrEmpty(Me.lperkmTextBox.Text) Then lPerKm = 0 Else lPerKm = Me.lperkmTextBox.Text



        Me.KmTextBox.Text = dist
        Me.DaysTextBox.Text = days

        If lPerKm > 0 Then
            Flitres = dist / lPerKm
        End If
        Me.FuelLitresTextBox.Text = Flitres

    End Sub

    Private Sub ComputeBudget()

        If FrmShown Then


            If Not IsNumeric(Me.KmTextBox.Text) Then Km = 0 Else Km = CDec(Me.KmTextBox.Text)
            lperkm = CDec(Me.lperkmTextBox.Text)

            If lperkm > 0 Then FuelLitres = Km / lperkm
            Me.FuelLitresTextBox.Text = FuelLitres

            Dim OilLitrs As Decimal = 0.0
            Dim OilRate As Decimal = 0.0

            If Not IsNumeric(Me.OilLitresTextBox.Text) Then OilLitrs = 0 Else OilLitrs = CDec(Me.OilLitresTextBox.Text)
            If Not IsNumeric(Me.OilRateTextBox.Text) Then OilRate = 0 Else OilRate = CDec(Me.OilRateTextBox.Text)
            Dim OilPrice As Decimal = OilLitrs * OilRate

            FuelRate = Me.FuelRateTextBox.Text
            FuelOilBudget = (FuelLitres * FuelRate) + OilPrice
            Me.FuelOilBudgetTextBox.Text = FuelOilBudget

            If Not IsNumeric(Me.DSABudgetTextBox.Text) Then DSABudget = 0 Else DSABudget = CDec(Me.DSABudgetTextBox.Text)

            If Not IsNumeric(Me.ContingencyBudgetTextBox.Text) Then ContingencyBudget = 0 Else ContingencyBudget = CDec(Me.ContingencyBudgetTextBox.Text)

            TotalBudget = FuelOilBudget + DSABudget + ContingencyBudget
            Me.TotalBudgetTextBox.Text = TotalBudget

            'format the disabled textboxes
            FormatTMe(Me.KmTextBox)
            FormatTMe(Me.FuelLitresTextBox)
            FormatTMe(Me.FuelOilBudgetTextBox)
            FormatTMe(Me.TotalBudgetTextBox)

        End If

    End Sub

#End Region



    Private Sub TabControl_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TabControl.Click

    End Sub


    Private Sub TabControl_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles TabControl.SelectedIndexChanged

        If _POID = 0 Then

            If Me.RequestTypeComboBox.SelectedValue = 3 Then
                If FrmShown = True And ValidateInfoTab1() = False Then
                End If
            End If
        End If

    End Sub

    Private Function ValidateInfoTab1() As Boolean

        ValidateInfoTab1 = False


    End Function




    Dim myAcNodeLevel As Integer = 0
    Dim AcCPLLevel As Integer = 0
    Dim AcCPLProjID As Integer = 0

    Dim myAcNodeLevelV As Integer = 0
    Dim AcCPLLevelV As Integer = 0
    Dim AcCPLProjIDV As Integer = 0





    Private Sub PLActivitiesTree_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub



    Private Sub PLActivitiesTree1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub


    Private Sub EventLocationsDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs)

    End Sub

    Private Sub DocTabPage_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DocTabPage.Click

    End Sub

    Private Sub BudgetAllocationGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles BudgetAllocationGridView.CellContentClick

    End Sub


    Private Sub PersonnelDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs)

    End Sub

    Private Sub PersonnelDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs)

    End Sub

    Private Sub BudgetAllocationGridView_CellEndEdit(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles BudgetAllocationGridView.CellEndEdit
        If FrmShown Then
            Me.BudgetAllocationGridView.CurrentRow.Cells(dgvRequestID.DisplayIndex).Value = -1
        End If

    End Sub

    Private Sub BudgetAllocationGridView_CellLeave(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles BudgetAllocationGridView.CellLeave


        Try
            If Me.BudgetAllocationGridView.IsCurrentCellInEditMode = True Then

                If BudgetAllocationGridView.IsCurrentCellDirty Then
                    BudgetAllocationGridView.CommitEdit(DataGridViewDataErrorContexts.Commit)
                End If

                Dim DistIndex As Integer = Me.dgvAmount.DisplayIndex
                If IsNumeric(Me.BudgetAllocationGridView.CurrentRow.Cells(DistIndex).Value) = False Then
                    System.Console.Beep()
                    Me.BudgetAllocationGridView.CurrentRow.Cells(DistIndex).Value = 0
                End If
                If Me.BudgetAllocationGridView.CurrentRow.Cells(DistIndex).Value < 0 Then
                    System.Console.Beep()
                    Me.BudgetAllocationGridView.CurrentRow.Cells(DistIndex).Value = 0
                End If

                Dim Dist As Double = 0.0

                Dist = Me.BudgetAllocationGridView.CurrentRow.Cells(DistIndex).Value
                Me.BudgetAllocationGridView.CurrentRow.Cells(DistIndex).Value = Dist

            End If



        Catch ex As Exception

        End Try
    End Sub

    Private Sub BudgetAllocationGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles BudgetAllocationGridView.DataError

    End Sub


    Private Sub EventLocationsDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs)

    End Sub

    Private Sub Tabbings()
        If Me.TabControl.SelectedTab Is DocTabPage Then
            Me.dgvRequestID.Visible = False
        End If

    End Sub

    'Private Sub DeleteRowToolStripMenuItem_Click(sender As System.Object, e As System.EventArgs)

    '    Try
    '        If Me.PersonnelDataGridView.CurrentRow.IsNewRow = False Then
    '            Dim result As DialogResult

    '            result = MessageBox.Show("Are you sure you want to Remove the Participant?  " & _
    '            "You cannot undo once deleted.", _
    '            "Delete Participant", _
    '            MessageBoxButtons.YesNo, _
    '            MessageBoxIcon.Question, _
    '            MessageBoxDefaultButton.Button2)

    '            If result = Windows.Forms.DialogResult.Yes Then
    '                Me.Validate()
    '                Me.PersonnelDataGridView.Rows.Remove(Me.PersonnelDataGridView.CurrentRow)
    '                MainMDI.StatusLabel.Text = "Participant Successfully Removed"

    '            End If

    '        Else
    '            System.Console.Beep()
    '            MainMDI.StatusLabel.Text = "You cannot delete an empty row!"
    '        End If

    '    Catch ex As Exception
    '        MessageBox.Show("Problem Deleting Row: " & ex.Message, "Delete Row!")
    '    End Try

    'End Sub




    Private Sub BudgetToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BudgetToolStripMenuItem.Click
        Try
            If Me.BudgetAllocationGridView.CurrentRow.IsNewRow = False Then
                Dim result As DialogResult

                result = MessageBox.Show("Are you sure you want to Remove the Budget Costing?  " & _
                "You cannot undo once deleted.", _
                "Delete Budget", _
                MessageBoxButtons.YesNo, _
                MessageBoxIcon.Question, _
                MessageBoxDefaultButton.Button2)

                If result = Windows.Forms.DialogResult.Yes Then
                    Me.Validate()
                    Me.BudgetAllocationGridView.Rows.Remove(Me.BudgetAllocationGridView.CurrentRow)
                    MainMDI.StatusLabel.Text = "Budget Successfully Removed"

                End If

            Else
                System.Console.Beep()
                MainMDI.StatusLabel.Text = "You cannot delete an empty row!"
            End If

        Catch ex As Exception
            MessageBox.Show("Problem Deleting Row: " & ex.Message, "Delete Row!")
        End Try

    End Sub


    Private Sub CountyComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CountyComboBox.SelectedIndexChanged

    End Sub

    Private Sub CountyLabel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CountyLabel.Click

    End Sub

    Private Sub SearchItemToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SearchItemToolStripMenuItem.Click

        Try


            Me.ItemDataGridView.Focus()

            Dim frm As New AdvanceItemSearch
            Dim mySuplierCurrencyID As Integer = 0

            'List all Items regardless of currency

            frm.CurrencyID = 1
            frm.TransTypeID = 0

            frm.ShowDialog()
            frm = Nothing
            Dim MyItemID As Integer = SrchItmID

            If Not SrchComplete Then Exit Sub


            Dim Cost As Double = 0.0
            Dim ItemName As String = String.Empty
            Dim Desc As String = ""
            Dim CurrSymb As String = "Kshs."
            Dim CurrID As Integer = 1
            Dim ItemTypeID As Integer = 0
            Dim Count As Integer = 0
            Dim RegNo As String = String.Empty
            Dim ItemID As Integer = 0


            ''''

            Dim ItmCodeIndex As Integer = Me.dgridPurchaseCost.DisplayIndex
            Dim ItmQuanIndex As Integer = Me.dgridQuantity.DisplayIndex
            Dim ItmIDIndex As Integer = Me.dgvItemID.DisplayIndex
            Dim DescIndex As Integer = Me.dgridPurchaseDesc.DisplayIndex

            Dim BSIDIndex As Integer = 0
            Dim TaxIDIndex As Integer = Me.dgvItemtype.DisplayIndex
            Dim AmtIndex As Integer = Me.dgvTotal.DisplayIndex
            Dim ActIndex As Integer = 0
            Dim ReconIndex As Integer = 0

            Dim currRowIndx As Integer = Me.ItemDataGridView.CurrentRow.Index

            Dim InHandIndex As Integer = Me.dgvStockInHand.DisplayIndex
            Dim OnHandIndex As Integer = Me.dgvInTransit.DisplayIndex


            If Me.ItemDataGridView.CurrentRow.IsNewRow Then
                If Me.ItemDataGridView.AllowUserToAddRows = False Then Me.ItemDataGridView.AllowUserToAddRows = True
                Me.ItemDataGridView.Rows.Add()
                currRowIndx = Me.ItemDataGridView.NewRowIndex - 1
            End If

            ItemDataGridView.BeginEdit(True)

            ' Me.ItemDataGridView(ItmCodeIndex, currRowIndx).Value = SrchItmCod
            Me.ItemDataGridView(ItmIDIndex, currRowIndx).Value = SrchItmID

            'Me.ItemDataGridView.Focus()
            ' Call SearchItemCode(, True, currRowIndx)
            If ItemDataGridView.IsCurrentCellDirty Then
                ItemDataGridView.CommitEdit(DataGridViewDataErrorContexts.Commit)
            End If

            'Get the Item Price

            If Me.ItemDataGridView(ItmQuanIndex, currRowIndx).Value Is DBNull.Value Then
                Me.ItemDataGridView(ItmQuanIndex, currRowIndx).Value = 1
            End If
            If Me.ItemDataGridView(ItmQuanIndex, currRowIndx).Value Is Nothing Then
                Me.ItemDataGridView(ItmQuanIndex, currRowIndx).Value = 1
            End If

            If Me.ItemDataGridView(BSIDIndex, currRowIndx).Value Is DBNull.Value Then
                Me.ItemDataGridView(BSIDIndex, currRowIndx).Value = 0
            End If
            If Me.ItemDataGridView(BSIDIndex, currRowIndx).Value Is Nothing Then
                Me.ItemDataGridView(BSIDIndex, currRowIndx).Value = 0
            End If


            If Me.ItemDataGridView(TaxIDIndex, currRowIndx).Value Is DBNull.Value Then
                Me.ItemDataGridView(TaxIDIndex, currRowIndx).Value = 1
            End If
            If Me.ItemDataGridView(TaxIDIndex, currRowIndx).Value Is Nothing Then
                Me.ItemDataGridView(TaxIDIndex, currRowIndx).Value = 1
            End If



            Me.ItemDataGridView(ItmCodeIndex, currRowIndx).Value = SrchItmCod

            Dim MyID As Integer = Me.ItemDataGridView(ItmIDIndex, currRowIndx).Value
            Dim NewCon As New OleDbConnection(GetConString)
            If NewCon.State = ConnectionState.Closed Then NewCon.Open()
            Dim dr As OleDbDataReader
            Dim rows As New OleDbCommand
            Dim myStr As String = "SELECT * FROM Items WHERE ItemID = " & MyID
            rows.CommandText = myStr
            rows.Connection = NewCon
            dr = rows.ExecuteReader()
            Dim ItmTypID As Integer = 0
            '  Dim Cost As Double = 0.0
            ' Dim SalePrice As Double = 0.0
            Dim PurchaseDesc As String = ""
            Dim SaleDesc As String = ""
            Dim Brand As String = ""
            Dim ItemImage As String = ""
            Dim ItemCode As String = ""
            Dim ModelNos As String = ""
            Dim PartNos As String = ""
            Dim OEMNos As String = ""
            Dim Quants As Integer = 1
            Dim Total As Double = 1

            Do While dr.Read()

                If dr("ItemName") IsNot DBNull.Value Then ItemName = dr("ItemName")
                If dr("PurchaseDesc") IsNot DBNull.Value Then Desc = dr("PurchaseDesc")
                '   If dr("CurrencyID") IsNot DBNull.Value Then CurrID = dr("CurrencyID")
                If dr("ItemTypeID") IsNot DBNull.Value Then ItemTypeID = dr("ItemTypeID")

                If ItemTypeID = 1 Then
                    If dr("SalePrice") IsNot DBNull.Value Then Cost = dr("SalePrice")
                Else
                    If dr("Cost") IsNot DBNull.Value Then Cost = dr("Cost")
                End If
                '  If dr("OEMNo") IsNot DBNull.Value Then RegNo = dr("OEMNo")
                Exit Do

            Loop
            If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()
            If NewCon.State = ConnectionState.Open Then NewCon.Close()

            '''''
            Me.ItemDataGridView(Me.dgridPurchaseCost.DisplayIndex, currRowIndx).Value = Cost
            Me.ItemDataGridView(Me.dgridPurchaseDesc.DisplayIndex, currRowIndx).Value = Desc
            Me.ItemDataGridView(Me.dgridQuantity.DisplayIndex, currRowIndx).Value = 1.0
            Quants = Me.ItemDataGridView(Me.dgridQuantity.DisplayIndex, currRowIndx).Value
            Total = Quants * Cost
            Me.ItemDataGridView(Me.dgvTotal.DisplayIndex, currRowIndx).Value = Total
            Me.ItemDataGridView(Me.dgvItemtype.DisplayIndex, currRowIndx).Value = ItemTypeID

            '   Call GetStockQuans(ItemID)
            StockInHand = 99

            Me.ItemDataGridView(Me.dgvStockInHand.DisplayIndex, currRowIndx).Value = StockInHand
            Me.ItemDataGridView(Me.dgvInTransit.DisplayIndex, currRowIndx).Value = StockInTransIn

            ''''''
            StockInHand = 0.0
            StockInTransIn = 0.0

            ItemDataGridView.CommitEdit(DataGridViewDataErrorContexts.Commit)

            MainMDI.StatusLabel.ForeColor = Color.Black
            MainMDI.StatusLabel.Text = "Ready"


        Catch ex As Exception
            MessageBox.Show("Alert! " & ex.Message)
        End Try

    End Sub

    Private Sub DeleteRowToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DeleteRowToolStripMenuItem.Click

        Try
            Dim RowsNo As Integer

            RowsNo = Me.ItemDataGridView.RowCount - 1

            If Me.SaveButton.Enabled = False Then
                MainMDI.StatusLabel.Text = "You are not allowed to delete any Record"
                Exit Try
                Exit Sub
            End If

            If RowsNo > 0 Then
                Dim result As DialogResult

                result = MessageBox.Show("Are you sure you want to remove the Current selected Item?  " & _
                "You cannot undo once deleted.", _
                "Remove Item Row", _
                MessageBoxButtons.YesNo, _
                MessageBoxIcon.Question, _
                MessageBoxDefaultButton.Button2)

                If result = Windows.Forms.DialogResult.Yes Then
                    Me.Validate()
                    Me.ItemDataGridView.Rows.Remove(Me.ItemDataGridView.CurrentRow)
                    Call CalculateTotals()

                    MainMDI.StatusLabel.Text = "Item Successfully Removed"
                End If
            Else
                Call NoRecordMessage()
            End If



        Catch ex As Exception
            MessageBox.Show("Problem Removing Row: " & ex.Message, "Remove Row!")
        End Try

    End Sub
End Class