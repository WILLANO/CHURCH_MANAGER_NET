Imports System.Windows.Forms
Imports System.Data.OleDb
Imports System.Text.RegularExpressions
Imports System.Windows.Forms.TextBox
Imports System.Windows.Forms.ComboBox
Imports System.Data
Imports System.Data.SqlClient
Public Class AuditorComments

    Public AJID As Integer = 0
    Public AuditedByID As Integer = 0
    Public AuditedDate As Date = Date.Today()
    Public AuditeNtes As String = ""
    ' Public PayrolBills As Boolean = False
    Public MyMonthID As Integer = 0
    Public MySdated As Date = Date.Today
    Public MyeDated As Date = Date.Today
    Public MyTransID As Integer = 0

    Dim FrmShown As Boolean = False
    Dim FrmClosing As Boolean = False
    Private Sub MemoTextBox_TextChanged(sender As System.Object, e As System.EventArgs) Handles MemoTextBox.TextChanged

    End Sub

    Private Sub AuditorComments_FormClosing(sender As Object, e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

    End Sub

    Private Sub AuditorComments_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load

        'Fill the Controls
        'If it had been audited Load the contents of the Control
        'If not then let the be blank
        If Not LoginGroupID = 10 Then
            Me.OKButton.Enabled = False
            Me.MemoTextBox.Enabled = False
        Else
            Me.OKButton.Enabled = True
            Me.MemoTextBox.Enabled = True
        End If

        Call LoadComments()

    End Sub

    Private Sub OKButton_Click(sender As System.Object, e As System.EventArgs) Handles OKButton.Click

        Dim NewCon As New OleDbConnection(GetConString)
        If NewCon.State = ConnectionState.Closed Then NewCon.Open()

        Try

            Dim rows As New OleDbCommand
            Dim Str As String = ""
            Dim JournalID As Integer = AJID
            Dim Comments As String = Me.MemoTextBox.Text
            Dim AuditedByID As Integer = GetCurrentFinanceID()
            Dim AuditedDate As Date = Date.Now()

            'If PayrolBills = True Then 'PAyroll Bills Updates all them all

            '    Str = "UPDATE Journal SET [AuditedNote] = '" & Comments & _
            '             "', AuditedByID = " & AuditedByID & _
            '              ", AuditedStatusID = " & 1 & _
            '             ", AuditedDate = '" & AuditedDate & _
            '             "' WHERE (TransTypeID = " & MyTransID & " And SlipID > 0 And ProjectID = 10 And DateDue >= '" & MySdated & "' And DateDue <= '" & MyeDated & "')"

            'Else
            Str = "UPDATE Journal SET [AuditedNote] = '" & Comments & _
                                     "', AuditedByID = " & AuditedByID & _
                                      ", AuditedStatusID = " & 1 & _
                                     ", AuditedDate = '" & AuditedDate & _
                                     "' WHERE (JournalID = " & AJID & ")"

            '   End If

            rows.CommandText = Str
            rows.Connection = NewCon
            rows.ExecuteNonQuery()

        Catch ex As Exception
        End Try

        If NewCon.State = ConnectionState.Open Then NewCon.Close()

        Me.Close()

    End Sub

    Private Sub LoadComments()

        Dim NewCon As New OleDbConnection(GetConString)
        If NewCon.State = ConnectionState.Closed Then NewCon.Open()

        Try
            Dim AuditedByID As Integer = 0
            Dim AuditedNote As String = ""
            Dim AuditedDate As Date = Date.Today()
            Dim dr As OleDbDataReader
            Dim rows As New OleDbCommand
            Dim Str As String = "SELECT AuditedByID, AuditedNote, AuditedDate FROM Journal WHERE JournalID = " & AJID

            rows.CommandText = Str
            rows.Connection = NewCon
            dr = rows.ExecuteReader()

            Do While dr.Read()
                AuditedByID = 0
                AuditedNote = ""
                AuditedDate = Date.Today

                If Not dr("AuditedByID") Is DBNull.Value Then AuditedByID = dr("AuditedByID")
                If Not dr("AuditedNote") Is DBNull.Value Then AuditedNote = dr("AuditedNote")
                If Not dr("AuditedDate") Is DBNull.Value Then AuditedDate = dr("AuditedDate")

                'Fill the fields
                Me.FinanceComboBox.Tag = AuditedByID
                Me.MemoTextBox.Text = AuditedNote
                Me.DateTimePicker1.Value = AuditedDate
                Call LoadFinanceList()
                Exit Do
            Loop

        Catch ex As Exception
        End Try

        If NewCon.State = ConnectionState.Open Then NewCon.Close()

    End Sub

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
            If LoginGroupID = 10 Then _FinanceID = LoginEmployeeID Else _FinanceID = Me.FinanceComboBox.Tag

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
                Me.FinanceComboBox.Text = "-Select Auditor-"
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load Auditor", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End Try

    End Sub

    Public Function GetCurrentFinanceID() As Integer

        If Me.FinanceComboBox.SelectedIndex = -1 Then
            Return -1
        Else
            Return CType(CType(Me.FinanceComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function

    Private Sub EmployeeBindingNavigatorSaveItem_Click(sender As System.Object, e As System.EventArgs)
        Me.Validate()
        Me.EmployeeBindingSource.EndEdit()
        Me.TableAdapterManager.UpdateAll(Me.MyDataSet)

    End Sub

    Private Sub CancButton_Click(sender As System.Object, e As System.EventArgs) Handles CancButton.Click
        MainMDI.StatusLabel.Text = "Ready..."
        Me.Close()

    End Sub
End Class