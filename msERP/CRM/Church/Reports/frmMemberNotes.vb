Imports System.Windows.Forms
Imports System.Data
Imports System.Data.SqlClient
Imports System.Data.SqlClient.SqlCommand
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Imports System.Diagnostics
Imports Microsoft.VisualBasic.DateAndTime
Imports System.Data.OleDb
Imports System.Text.RegularExpressions
Imports System.Windows.Forms.TextBox
Imports System.Windows.Forms.ComboBox

Public Class frmMemberNotes

    Public MemberID As Integer = 0
    Dim frmShown As Boolean = False
    Dim frmClosing As Boolean = False

    Private Sub frmMemberNotes_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub frmMemberNotes_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        frmClosing = True

    End Sub

    Private Sub frmMemberNotes_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Call LoadMemberList()

    End Sub

    Private Sub frmMemberNotes_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown

        If MemberID > 0 Then
            Call LoadReport()
        End If
        frmShown = True

    End Sub

    Private Sub LoadMemberList()

        Dim item As ListItem 'this is a class file
        Dim count As Integer = 0

        Try
            ' due to foreign key constraints, must first need to clear up related tables
            Dim MyID As Integer = 0
            Dim FNam As String = ""
            Dim MNam As String = ""
            Dim SNam As String = ""
            Dim Nam As String = ""
            Dim RefNo As String = ""

            If Me.MemberComboBox.Items.Count > 0 Then Me.MemberComboBox.Items.Clear()
            Me.MemberComboBox.BeginUpdate()

            Me.MemberComboBox.Items.Add("All Members")

            Dim selIndex As Integer = 0

            If con.State = ConnectionState.Closed Then con.Open()
            Dim dr As OleDbDataReader
            Dim Rows As New OleDbCommand

            Dim Str As String = "SELECT CustomerID, FirstName, MiddleName, Surname, RefNo FROM Customer WHERE isMember = True"
            Rows.CommandText = Str
            Rows.Connection = con
            dr = Rows.ExecuteReader()

            Do While dr.Read()

                MyID = 0
                FNam = ""
                MNam = ""
                SNam = ""
                Nam = ""
                RefNo = ""

                If Not dr("CustomerID") Is DBNull.Value Then MyID = dr("CustomerID")
                If Not dr("FirstName") Is DBNull.Value Then FNam = dr("FirstName")
                If Not dr("MiddleName") Is DBNull.Value Then MNam = dr("MiddleName")
                If Not dr("Surname") Is DBNull.Value Then SNam = dr("Surname")
                If Not dr("RefNo") Is DBNull.Value Then RefNo = dr("RefNo")

                Nam = FNam & " " & MNam & " " & " " & SNam & " -(" & RefNo & ")"

                item = New ListItem(Nam, MyID)
                count += 1

                If MyID = MemberID Then selIndex = count

                Me.MemberComboBox.Items.Add(item)

            Loop

            If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()

            Me.MemberComboBox.EndUpdate()

            If MemberID > 0 Then
                Me.MemberComboBox.SelectedIndex = selIndex - 1
            Else
                Me.MemberComboBox.SelectedIndex = -1
                Me.MemberComboBox.Text = "-Select Member-"
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load Member", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End Try

        If con.State = ConnectionState.Open Then con.Close()

    End Sub

    Private Function GetCurrentMemberID() As Integer

        If Me.MemberComboBox.SelectedIndex = -1 Then
            ' no Record exist!
            Return -1
        Else
            Return CType(CType(Me.MemberComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function

    Private Sub LoadReport()

        crViewer.ReportSource = Nothing

        Dim MyID As Integer = 0

        If Me.MemberComboBox.SelectedIndex = -1 Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Select Ministry"
            MainMDI.StatusLabel.ForeColor = Color.Red
            Exit Sub
        End If

        If Me.MemberComboBox.SelectedIndex > 0 Then MyID = GetCurrentMemberID()

        Cursor = Cursors.WaitCursor

        'Fill all Table Adapters Related to the Report
        Me.CompanyInfoTableAdapter.Fill(Me.MyDataSet.CompanyInfo)
        Me.CustomerTableAdapter.Fill(Me.MyDataSet.Customer)

        'Declare the Report Document to bind the Embedded Report
        Dim cryRpt As New crMembersNotes
        'Set the Report Document Datasource using the form's Dataset
        cryRpt.SetDataSource(Me.MyDataSet)
        'Set the report parameters to the report Document
        cryRpt.SetParameterValue("MemberID", MyID)

        'Set the parameter fields collection into the ReportViewer
        Me.crViewer.ParameterFieldInfo = cryRpt.ParameterFields
        'Set the CrystalReportViewer ReportSource as the report Document

        'Check whether there are Records
        If cryRpt.HasRecords = True Then
            crViewer.ReportSource = cryRpt
            MainMDI.StatusLabel.Text = "Ready..."
        Else
            MessageBox.Show("No records available to View!")
            MainMDI.StatusLabel.Text = "No Records"
        End If

        Cursor = Cursors.Default

    End Sub

    Private Sub MemberComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MemberComboBox.SelectedIndexChanged

        If frmShown And Not frmClosing Then
            If Me.MemberComboBox.SelectedIndex > -1 Then
                Call LoadReport()
            End If
        End If

    End Sub

    Private Sub FiltersButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles FiltersButton.Click

        If Me.SplitContainer1.Panel1Collapsed = True Then
            Me.SplitContainer1.Panel1Collapsed = False
            Me.FiltersButton.Text = "Hide Filters"
        Else
            Me.SplitContainer1.Panel1Collapsed = True
            Me.FiltersButton.Text = "Show Filters"
        End If

    End Sub


End Class