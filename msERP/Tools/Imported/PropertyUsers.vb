Imports System.Data.OleDb


Public Class PropertyUsers

    Private _customerID As Integer

    Public Property CustomerID() As Integer
        Get
            Return _customerID
        End Get
        Set(ByVal value As Integer)
            _customerID = value
        End Set
    End Property


    Private Sub PropertyUsers_Load(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Load

        Call FillComboBoxes()
        Call FillUserGroup()
        If _customerID > 0 Then
            Call FillPropertyGrid(_customerID)

        Else
            Call FillPropertyGrid(0)

        End If
    End Sub

    Dim fc As New FillClass

    Dim UserGroupTable As DataTable
    Private Sub FillComboBoxes()

        Call fc.FillCombo(Me.PropertyIDComboBox, "Customer", "CustomerID", _customerID, "CustomerDetails", "CustomerID > 0 And isMember = " & True, False) ', "CompanyID = " & myCompanyID)
    End Sub
    Private Sub FillUserGroup()

        UserGroupTable = GetDataTable("[Employee]", "EmployeeID, CompanyName", {"EmployeeID > " & 1, "isEmployee =  True"})

        If UserGroupTable.Rows.Count > 0 Then
            Me.UserGroupCheckedListBox.DataSource = UserGroupTable
            Me.UserGroupCheckedListBox.DisplayMember = "CompanyName"
            Me.UserGroupCheckedListBox.ValueMember = "EmployeeID"
        End If


    End Sub

    Private Sub SaveButton_Click(ByVal sender As Object, ByVal e As EventArgs) Handles SaveButton.Click

        ' Dim id As Integer = Me.UserGroupCheckedListBox.Items(0)
        Dim UserGroupID As Integer = fc.SelectedID(Me.PropertyIDComboBox)
        Dim mPropertyID As Integer = 1
        Dim PayeeIDs As String = "0"
        Dim Count As Integer = 0
        Dim PID As Integer = 0
        Dim myGuid As String = String.Empty
        Dim LastUpdated As DateTime = Date.Now()



        Dim rws As Integer = Me.PayeesDataGridView.RowCount
        Dim j As Integer = 0
        Do While j < rws
            If Me.PayeesDataGridView(dgvSelect.DisplayIndex, j).Value = True Then
                PID = Me.PayeesDataGridView(dgvPayeeID.DisplayIndex, j).Value
                If Count = 0 Then PayeeIDs = PID Else PayeeIDs = PayeeIDs & "," & PID
                Count += 1
            End If
            j += 1
        Loop

        Dim CID As String = GetFieldVal("UserGroupProperty", "UserGroupPropertyID", "UserGroupID = " & UserGroupID)
        If Not String.IsNullOrEmpty(CID) Then
            UserGroupPropertyID = CInt(CID)
        Else
            UserGroupPropertyID = 0
        End If

        Call SaveUserGroupProperty(UserGroupPropertyID, UserGroupID, PayeeIDs, myGuid, AppDate)
    End Sub

    Private Sub CancelButton_Click(ByVal sender As Object, ByVal e As EventArgs) Handles CancelButton.Click
        Me.Close()

    End Sub

    Private Sub FillPropertyGrid(ByVal UsersID As Integer)


        Dim MyID As Integer = 0
        Dim Nam As String = ""
        Dim SNam As String = ""

        Dim source As String = GetFieldVal("UserGroupProperty", "PropertyID", "UserGroupID = " & UsersID, "UserGroupID > 0")
        Dim IDs() As String = Split(source, ",")
        Array.Sort(IDs)

        Me.PayeesDataGridView.Rows.Clear()
        Me.PayeesDataGridView.AllowUserToAddRows = True

        Dim NewCon As New OleDbConnection(GetConString)
        If NewCon.State = ConnectionState.Closed Then NewCon.Open()
        Dim dr As OleDbDataReader
        Dim rows As New OleDbCommand
        Dim str As String = ""
        str = "SELECT EmployeeID, CompanyName, LegalName FROM Employee WHERE isSupplier = True ORDER BY CompanyName ASC"

        rows.CommandText = str
        rows.Connection = NewCon
        dr = rows.ExecuteReader()

        Do While dr.Read()

            MyID = 0
            Nam = ""
            SNam = ""


            If Not dr("EmployeeID") Is DBNull.Value Then MyID = dr("EmployeeID")
            If Not dr("CompanyName") Is DBNull.Value Then SNam = dr("CompanyName")

            Nam = SNam

            Me.PayeesDataGridView.Rows.Add()
            Dim newRw As Integer = Me.PayeesDataGridView.NewRowIndex - 1

            If UsersID > 0 Then 'Edit mode

                If Array.BinarySearch(Of String)(IDs, MyID) >= 0 Then
                    Me.PayeesDataGridView(Me.dgvSelect.DisplayIndex, newRw).Value = True
                    Me.PayeesDataGridView(Me.dgvPayeeID.DisplayIndex, newRw).Value = MyID
                    Me.PayeesDataGridView(Me.dgvPayee.DisplayIndex, newRw).Value = Nam

                Else
                    'Fill the fields
                    Me.PayeesDataGridView(Me.dgvSelect.DisplayIndex, newRw).Value = False
                    Me.PayeesDataGridView(Me.dgvPayeeID.DisplayIndex, newRw).Value = MyID
                    Me.PayeesDataGridView(Me.dgvPayee.DisplayIndex, newRw).Value = Nam

                End If

            Else 'New
                'Fill the fields
                Me.PayeesDataGridView(Me.dgvSelect.DisplayIndex, newRw).Value = False
                Me.PayeesDataGridView(Me.dgvPayeeID.DisplayIndex, newRw).Value = MyID
                Me.PayeesDataGridView(Me.dgvPayee.DisplayIndex, newRw).Value = Nam

            End If

        Loop

        If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()
        If NewCon.State = ConnectionState.Open Then NewCon.Close()

        Me.PayeesDataGridView.AllowUserToAddRows = False

    End Sub

    Dim UserGroupPropertyID As Integer = 0

    Private Sub PropertyIDComboBox_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles PropertyIDComboBox.SelectedIndexChanged
        If Not frmShown Then Exit Sub

        Dim UsersID As Integer = fc.SelectedID(Me.PropertyIDComboBox)
        Dim PIDs As String = ""

        Call FillPropertyGrid(UsersID)


    End Sub
    Dim frmShown As Boolean = False

    Private Sub PropertyUsers_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown
        frmShown = True
    End Sub
End Class