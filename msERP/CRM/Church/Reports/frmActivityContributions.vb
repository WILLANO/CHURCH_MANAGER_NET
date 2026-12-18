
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

Public Class frmActivityContributions

    Dim frmCrStatus As Boolean = False

    Private Sub frmActivityContributions_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub frmActivityContributions_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load



        'Cursor = Cursors.WaitCursor
        'Me.Hide()

        ''Fill all Table Adapters Related to the Report
        'Me.CompanyInfoTableAdapter.Fill(Me.MyDataSet.CompanyInfo)
        'Me.ActivityContributionsQueryTableAdapter.Fill(Me.MyDataSet.ActivityContributionsQuery)

        ''Declare the Report Document to bind the Embedded Report
        'Dim cryRpt As New crActivityContributions
        ''Set the Report Document Datasource using the form's Dataset
        'cryRpt.SetDataSource(Me.MyDataSet)
        ''Set the report parameters to the report Document
        ''cryRpt.SetParameterValue("StartDate", rptStartDate)

        ''Set the parameter fields collection into the ReportViewer
        'Me.crViewer.ParameterFieldInfo = cryRpt.ParameterFields
        ''Set the CrystalReportViewer ReportSource as the report Document

        ''Check whether there are Records
        'If cryRpt.HasRecords = True Then
        '    crViewer.ReportSource = cryRpt
        '    Me.Show()
        'Else
        '    MessageBox.Show("No Records available!")
        '    frmCrStatus = True
        'End If

        'Cursor = Cursors.Default

        Call LoadMinistryList()

    End Sub

    Private Sub frmActivityContributions_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown

        'If frmCrStatus = True Then
        '    Me.Close()
        'End If

    End Sub

    Private Sub LoadReportButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LoadReportButton.Click

        Dim MyID As Integer = 0
        Dim MyStatus As Integer = 0
        If Me.MinistryComboBox.SelectedIndex = -1 Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Select Ministry"
            MainMDI.StatusLabel.ForeColor = Color.Red
            Exit Sub
        End If

        If Me.StatusComboBox.SelectedIndex = -1 Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Select Status"
            MainMDI.StatusLabel.ForeColor = Color.Red
            Exit Sub
        End If

        '  MyStatus = Me.MinistryComboBox.SelectedIndex
        MyStatus = Me.StatusComboBox.SelectedIndex

        'If Me.MinistryComboBox.SelectedIndex = 0 Then 'All Activities
        '    MyStatus = 0
        'ElseIf Me.MinistryComboBox.SelectedIndex = 1 Then 'Church Activities
        '    MyStatus = 1
        'Else 'Selected Ministry Activity
        '    MyID = GetCurrentMinistryID()
        'End If


        'New Code 
        If Me.MinistryComboBox.SelectedIndex = 0 Then 'All Activities
            MyID = -1
        ElseIf Me.MinistryComboBox.SelectedIndex = 1 Then 'Church Activities
            MyID = 0
        Else 'Selected Ministry Activity
            MyID = GetCurrentMinistryID()
        End If
        crViewer.ReportSource = Nothing

        Cursor = Cursors.WaitCursor

        'Fill all Table Adapters Related to the Report
        Me.ActivityTableAdapter.Fill(Me.MyDataSet.Activity)
        Me.DrCrTableAdapter.Fill(Me.MyDataSet.DrCr)
        Me.ItemsTableAdapter.Fill(Me.MyDataSet.Items)
        Me.MinistryTableAdapter.Fill(Me.MyDataSet.Ministry)
        Me.CustomerTableAdapter.Fill(Me.MyDataSet.Customer)
        Me.JournalTableAdapter.Fill(Me.MyDataSet.Journal)
        Me.JournalBSTableAdapter.Fill(Me.MyDataSet.JournalBS)
        Me.CompanyInfoTableAdapter.Fill(Me.MyDataSet.CompanyInfo)
        Me.ActivityContributionsQueryTableAdapter.Fill(Me.MyDataSet.ActivityContributionsQuery)

        'Declare the Report Document to bind the Embedded Report
        Dim cryRpt As New crActivityContributions
        'Set the Report Document Datasource using the form's Dataset
        cryRpt.SetDataSource(Me.MyDataSet)
        'Set the report parameters to the report Document
        cryRpt.SetParameterValue("MinistryID", MyID)
        cryRpt.SetParameterValue("Status", MyStatus)

        'Set the parameter fields collection into the ReportViewer
        Me.crViewer.ParameterFieldInfo = cryRpt.ParameterFields
        'Set the CrystalReportViewer ReportSource as the report Document

        'Check whether there are Records
        If cryRpt.HasRecords = True Then
            crViewer.ReportSource = cryRpt
        Else
            MessageBox.Show("No Records available!")
        End If

        Cursor = Cursors.Default

    End Sub

    Private Sub LoadMinistryList()

        Dim item As ListItem 'this is a class file
        Dim Ministrycount As Integer = 0

        Try
            ' due to foreign key constraints, must first need to clear up related tables
            Dim MyID As Integer = 0
            Dim Nam As String = ""

            If Me.MinistryComboBox.Items.Count > 0 Then Me.MinistryComboBox.Items.Clear()
            Me.MinistryComboBox.BeginUpdate()

            Me.MinistryComboBox.Items.Add("All Ministries")
            Me.MinistryComboBox.Items.Add("Church (General)")

            Dim selIndex As Integer = 0

            If con.State = ConnectionState.Closed Then con.Open()
            Dim dr As OleDbDataReader
            Dim Rows As New OleDbCommand

            Dim Str As String = "SELECT MinistryID, Ministry FROM Ministry"
            Rows.CommandText = Str
            Rows.Connection = con
            dr = Rows.ExecuteReader()

            Do While dr.Read()

                MyID = 0
                Nam = ""
                If Not dr("MinistryID") Is DBNull.Value Then MyID = dr("MinistryID")
                If Not dr("Ministry") Is DBNull.Value Then Nam = dr("Ministry")

                item = New ListItem(Nam, MyID)
                Ministrycount += 1

                Me.MinistryComboBox.Items.Add(item)

            Loop

            If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()

            Me.MinistryComboBox.EndUpdate()

            Me.MinistryComboBox.SelectedIndex = -1
            Me.MinistryComboBox.Text = "-Select Ministry-"

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load Ministry", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End Try

        If con.State = ConnectionState.Open Then con.Close()

    End Sub

    Private Function GetCurrentMinistryID() As Integer

        If Me.MinistryComboBox.SelectedIndex = -1 Then
            ' no Record exist!
            Return -1
        Else
            Return CType(CType(Me.MinistryComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function

    Private Sub FiltersButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles FiltersButton.Click

        If Me.SplitContainer1.Panel1Collapsed = True Then
            Me.SplitContainer1.Panel1Collapsed = False
            Me.FiltersButton.Text = "Hide Filters"
        Else
            Me.SplitContainer1.Panel1Collapsed = True
            Me.FiltersButton.Text = "Show Filters"
        End If

    End Sub

    
    Private Sub crViewer_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles crViewer.Load

    End Sub
End Class