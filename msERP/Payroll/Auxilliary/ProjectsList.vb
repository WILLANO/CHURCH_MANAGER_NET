Imports System.Windows.Forms
Imports System.Data.OleDb
Imports System.Text.RegularExpressions
Imports System.Windows.Forms.TextBox
Imports System.Windows.Forms.ComboBox
Imports System.Data
Imports System.Data.SqlClient.SqlCommand

Public Class ProjectsList

    Dim EmpCount As Integer
    Private _employeeID As Integer
    Public DialogActive As Boolean = False
    Public DialogEmployeeID As Integer = 0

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
            Return _employeeID
        End Get

        Set(ByVal value As Integer)
            _employeeID = value
        End Set

    End Property


#End Region


    Private Sub ProjectsList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.AccountTableAdapter.Fill(Me.MyDataSet.Account)
        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)
        Me.ProjectsTableAdapter.Fill(Me.MyDataSet.Projects)

    End Sub

    Private Sub ProjectsDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles ProjectsDataGridView.CellContentClick

    End Sub

    Private Sub ProjectsDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles ProjectsDataGridView.DataError

    End Sub

#Region "LoadCombo"

    Private Sub LoadEmployeeList()

        Dim item As ListItem 'this is a class file
        EmpCount = 0
        ' Dim _EmployeeID As Integer = 0

        Try

            'Due to foreign key constraints, must first need to clear up related tables
            Dim MyID As Integer = 0
            Dim Nam As String = ""
            Dim sNam As String = ""
            Dim fNam As String = ""
            Dim mNam As String = ""
            Dim empNo As String = ""

            If Me.EmployeeComboBox.Tag Is DBNull.Value Then Me.EmployeeComboBox.Tag = 0
            If Me.EmployeeComboBox.Tag Is Nothing Then Me.EmployeeComboBox.Tag = 0

            _employeeID = Me.EmployeeComboBox.Tag

            If Me.EmployeeComboBox.Items.Count > 0 Then Me.EmployeeComboBox.Items.Clear()
            Me.EmployeeComboBox.BeginUpdate()

            Dim selIndex As Integer = 0

            If con.State = ConnectionState.Closed Then con.Open()
            Dim dr As OleDbDataReader
            Dim rows As New OleDbCommand
            Dim mystr As String = "SELECT EmployeeID, Surname, FirstName, MiddleName, EmpNo FROM Employee WHERE isEmployee = True"
            rows.CommandText = mystr
            rows.Connection = con
            dr = rows.ExecuteReader()

            Do While dr.Read()

                MyID = 0
                Nam = ""
                If Not dr("EmployeeID") Is DBNull.Value Then MyID = dr("EmployeeID")
                If Not dr("Surname") Is DBNull.Value Then sNam = dr("Surname")
                If Not dr("FirstName") Is DBNull.Value Then fNam = dr("FirstName")
                If Not dr("MiddleName") Is DBNull.Value Then mNam = dr("MiddleName")
                If Not dr("EmpNo") Is DBNull.Value Then empNo = dr("EmpNo")
                If empNo.Length > 0 Then empNo = " - (" & empNo & ")"
                Nam = fNam & " " & mNam & " " & sNam & empNo

                item = New ListItem(Nam, MyID)
                EmpCount += 1
                If MyID = _employeeID Then selIndex = EmpCount
                Me.EmployeeComboBox.Items.Add(item)

            Loop

            If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()

            Me.EmployeeComboBox.Items.Add("   - - -   ")
            Me.EmployeeComboBox.Items.Add("Add Employee...")
            Me.EmployeeComboBox.EndUpdate()


            If _employeeID > 0 Then

                Me.EmployeeComboBox.SelectedIndex = selIndex - 1
            Else
                Me.EmployeeComboBox.SelectedIndex = -1
                Me.EmployeeComboBox.Text = "-Select Employee-"
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load Employee", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End Try

        If con.State = ConnectionState.Open Then con.Close()

    End Sub

    Private Function GetCurrentEmployeeID() As Integer

        If Me.EmployeeComboBox.SelectedIndex = -1 Then
            ' no Record exist!
            Return -1
        Else
            Return CType(CType(Me.EmployeeComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function

#End Region

    Private Sub EmployeeComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EmployeeComboBox.SelectedIndexChanged

    End Sub
End Class