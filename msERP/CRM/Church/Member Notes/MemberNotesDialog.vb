Imports System.Windows.Forms
Imports System.Data.OleDb
Imports System.Text.RegularExpressions
Imports System.Windows.Forms.TextBox
Imports System.Windows.Forms.ComboBox
Imports System.Data
Imports Microsoft.VisualBasic.DateAndTime
Imports System.Math

Public Class MemberNotesDialog

    Dim FrmShown As Boolean = False
    Dim FrmClosing As Boolean = False
    Dim MemberCount As Integer = 0

#Region "Property Settings"

    Public Property DataSource() As MainDataSet
        Get
            Return MyDataSet
        End Get
        Set(ByVal value As MainDataSet)
            MyDataSet = value
        End Set
    End Property

    Dim _noteID As Integer = 0
    Public Property NoteID() As Integer
        Get
            Return _noteID
        End Get
        Set(ByVal value As Integer)
            _noteID = value
        End Set
    End Property

#End Region

    Private Sub MemberNotesDialog_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed
        Call ListForms()
    End Sub

    Private Sub MemberNotesDialog_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        FrmClosing = True
        If con.State = ConnectionState.Open Then con.Close()
        For Each ChildForm As Form In MainMDI.MainSplitContainer.Panel2.Controls
            If ChildForm.Name = "MemberNotesList" Then
                ChildForm.BringToFront()
                ChildForm.WindowState = FormWindowState.Minimized
                ChildForm.WindowState = FormWindowState.Maximized
                Exit For
            End If
        Next

    End Sub

    Private Sub MemberNotesDialog_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown
        FrmShown = True
    End Sub

    Private Sub MemberNotesDialog_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        If _noteID > 0 Then

            'fill tableadapter 
            Me.CustomerNoteTableAdapter.Fill(Me.MyDataSet.CustomerNote)

            With Me.CustomerNoteBindingSource
                .DataSource = MyDataSet
                .DataMember = "CustomerNote"
                .Filter = "NoteID = " & _noteID
                .ResetBindings(True)
            End With



          
        End If

        Call LoadMemberList()

    End Sub

    Private Sub LoadMemberList()

        Dim item As ListItem 'this is a class file
        MemberCount = 0

        Try

            Dim MemberID As Integer = 0

            If Me.CustomerIDComboBox.Tag Is DBNull.Value Then Me.CustomerIDComboBox.Tag = 0
            If Me.CustomerIDComboBox.Tag Is Nothing Then Me.CustomerIDComboBox.Tag = 0
            MemberID = Me.CustomerIDComboBox.Tag

            Me.CustomerIDComboBox.Items.Clear()
            Me.CustomerIDComboBox.BeginUpdate()


            Dim selIndex As Integer = 0

            Dim MyID As Integer = 0
            Dim coNam As String = ""
            Dim SNam As String = ""
            Dim FNam As String = ""
            Dim MNam As String = ""
            Dim Nam As String = ""
            Dim RefNo As String = ""

            'Me.LandlordComboBox.Items.Add("All Landlords")

            If con.State = ConnectionState.Closed Then con.Open()
            Dim dr As OleDbDataReader
            Dim rows As New OleDbCommand
            Dim MyStr As String = "SELECT CustomerID, Surname, FirstName, MiddleName, MemberNo FROM Customer"
            rows.CommandText = MyStr
            rows.Connection = con
            dr = rows.ExecuteReader()

            Do While dr.Read()

                MyID = 0
                SNam = ""
                FNam = ""
                MNam = ""
                coNam = ""
                Nam = ""

                If Not dr("CustomerID") Is DBNull.Value Then MyID = dr("CustomerID")
                If Not dr("Surname") Is DBNull.Value Then SNam = dr("Surname")
                If Not dr("FirstName") Is DBNull.Value Then FNam = dr("FirstName")
                If Not dr("MiddleName") Is DBNull.Value Then MNam = dr("MiddleName")
                If Not dr("MemberNo") Is DBNull.Value Then RefNo = " (" & dr("MemberNo") & ")"
                Nam = FNam & " " & MNam & " " & SNam & RefNo


                MemberCount += 1

                If MyID = MemberID Then selIndex = MemberCount

                item = New ListItem(Nam, MyID)
                Me.CustomerIDComboBox.Items.Add(item)

            Loop

            If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()

            Me.CustomerIDComboBox.EndUpdate()

            If MemberID > 0 Then
                Me.CustomerIDComboBox.SelectedIndex = selIndex - 1
            Else
                Me.CustomerIDComboBox.SelectedIndex = -1
                Me.CustomerIDComboBox.Text = "-Select Member-"
            End If



        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load Member", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End Try

        If con.State = ConnectionState.Open Then con.Close()

    End Sub

    Private Function GetCurrentMemberID() As Integer
        If Me.CustomerIDComboBox.SelectedIndex = -1 Then
            ' no account exist!
            Return -1
        Else
            Return CType(CType(Me.CustomerIDComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function

    Private Sub SaveButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveButton.Click

        If Me.CustomerIDComboBox.SelectedIndex = -1 Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Select the Member"
            Me.CustomerIDLabel.ForeColor = Color.Red
            Me.CustomerIDComboBox.Focus()
            Exit Sub
        End If
        If Me.DatedDateTimePicker.Value.Date > Date.Today() Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Date should not be in future"
            Me.DatedLabel.ForeColor = Color.Red
            Me.DatedDateTimePicker.Focus()
            Exit Sub
        End If
        If Me.NoteTextBox.Text = "" Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Note should not be blank"
            Me.NoteLabel.ForeColor = Color.Red
            Me.NoteTextBox.Focus()
            Exit Sub
        End If

        Dim MyRow As MainDataSet.CustomerNoteRow
        Dim NewRc As Boolean = False
        'check if it is clone
        If Me.CloneCheckBox.Checked = True Then 'this is a clone
            _noteID = 0
        End If
        If _noteID = 0 Then 'new record
            MyRow = MyDataSet.CustomerNote.NewCustomerNoteRow()
            NewRc = True
        Else
            MyRow = MyDataSet.CustomerNote.FindByNoteID(_noteID)
            NewRc = False
        End If

        With MyRow
            If Not NewRc Then .BeginEdit()

            .CustomerID = GetCurrentMemberID()
            .Dated = Me.DatedDateTimePicker.Value.Date
            .Note = Me.NoteTextBox.Text

            If Not NewRc Then .EndEdit()
        End With

        If NewRc Then MyDataSet.CustomerNote.AddCustomerNoteRow(MyRow)

        Try
            Dim rowsAffected As Integer = 0
            rowsAffected = Me.CustomerNoteTableAdapter.Update(Me.MyDataSet)
            If rowsAffected > 0 Then
                MainMDI.StatusLabel.Text = "Record successfully updated."
            Else
                MainMDI.StatusLabel.Text = "Problem updating Record."
            End If
        Catch ex As Exception
            MessageBox.Show("Problem updating Member Note: " & ex.Message)
        End Try

        MemberNotesList.CustomerNoteTableAdapter.Fill(MemberNotesList.MyDataSet.CustomerNote)
        Me.Close()

    End Sub

    Private Sub CancelBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CancelBtn.Click
        Me.Close()
    End Sub

    Private Sub CustomerIDComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CustomerIDComboBox.SelectedIndexChanged
        MainMDI.StatusLabel.Text = "Ready"
        Me.CustomerIDLabel.ForeColor = Color.Black
    End Sub

    Private Sub CustomerIDComboBox_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles CustomerIDComboBox.TextChanged
        MainMDI.StatusLabel.Text = "Ready"
        Me.CustomerIDLabel.ForeColor = Color.Black
    End Sub

    Private Sub DatedDateTimePicker_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DatedDateTimePicker.ValueChanged
        MainMDI.StatusLabel.Text = "Ready"
        Me.DatedLabel.ForeColor = Color.Black
    End Sub

    Private Sub NoteTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles NoteTextBox.TextChanged
        MainMDI.StatusLabel.Text = "Ready"
        Me.NoteLabel.ForeColor = Color.Black
    End Sub

End Class