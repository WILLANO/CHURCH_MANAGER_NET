Imports System.Data.OleDb
Imports System.Data.SqlClient
Imports System.Configuration
Imports Microsoft.VisualBasic
Imports System.Data.SqlTypes
Imports System.Text.RegularExpressions
Imports System.IO

Public Class MemberNotesList

    Dim FrmShown As Boolean = False
    Dim FrmClosing As Boolean = False
    Public MemberID As Integer = 0

    Private Sub MemberNotesList_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed
        Call ListForms()
    End Sub

    Private Sub MemberNotesList_SizeChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.SizeChanged
        If FrmShown Then Call MemberName()
    End Sub

    Private Sub MemberNotesList_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        If con.State = ConnectionState.Open Then con.Close()
        FrmClosing = True
    End Sub

    Private Sub MemberNotesList_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown
        FrmShown = True
        Call MemberName()
    End Sub

    Private Sub MemberNotesList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        If con.State = ConnectionState.Open Then con.Close()
        Me.CustomerNoteTableAdapter.Fill(Me.MyDataSet.CustomerNote)

    End Sub

    Private Sub MemberName()

        If con.State = ConnectionState.Closed Then con.Open()

        Dim dr As OleDbDataReader
        Dim rws As New OleDbCommand
        Dim str As String = ""
        Dim MyID As Integer = 0

        Dim FNam As String = ""
        Dim MNam As String = ""
        Dim SNam As String = ""
        Dim MebNo As String = ""
        Dim Nam As String = ""

        Dim grws As Integer = Me.CustomerNoteDataGridView.RowCount
        Dim i As Integer = 0
        Do While i < grws

            MyID = Me.CustomerNoteDataGridView(Me.dgridCustomerID.DisplayIndex, i).Value

            FNam = ""
            MNam = ""
            SNam = ""
            MebNo = ""
            Nam = ""

            str = "SELECT FirstName, MiddleName, Surname, MemberNo FROM Customer WHERE CustomerID = " & MyID
            rws.CommandText = str
            rws.Connection = con
            dr = rws.ExecuteReader()
            Do While dr.Read()
                If Not dr("FirstName") Is DBNull.Value Then FNam = dr("FirstName")
                If Not dr("MiddleName") Is DBNull.Value Then MNam = dr("MiddleName")
                If Not dr("Surname") Is DBNull.Value Then SNam = dr("Surname")
                If Not dr("MemberNo") Is DBNull.Value Then MebNo = " (" & dr("MemberNo") & ")"
                Nam = FNam & " " & MNam & " " & SNam & MebNo
                Exit Do
            Loop
            If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()
            rws.Dispose()
            Me.CustomerNoteDataGridView(Me.dgridMemberName.DisplayIndex, i).Value = Nam

            'Update the Grid

            i += 1
        Loop

        If con.State = ConnectionState.Open Then con.Close()

    End Sub


    Private Sub AddButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddButton.Click

        Call AddMemberNote(MemberID)

    End Sub

    Private Sub EditButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditButton.Click

        If Me.CustomerNoteDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else

            Dim MyID As Integer = Me.CustomerNoteDataGridView.CurrentRow.Cells(Me.dgridNoteID.DisplayIndex).Value

            Call EditMemberNote(MyID)

        End If

    End Sub

    Private Sub CloneButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloneButton.Click

        If Me.CustomerNoteDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else

            Dim MyID As Integer = Me.CustomerNoteDataGridView.CurrentRow.Cells(Me.dgridNoteID.DisplayIndex).Value

            Call CloneMemberNote(MyID)

        End If

    End Sub

    Private Sub DeleteButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DeleteButton.Click

        If Me.CustomerNoteDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else

            Dim MyID As Integer = Me.CustomerNoteDataGridView.CurrentRow.Cells(Me.dgridNoteID.DisplayIndex).Value

            Call DeleteMemberNote(MyID)

        End If

    End Sub

End Class