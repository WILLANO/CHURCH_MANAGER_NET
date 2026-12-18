Imports System.Data.OleDb

Public Class frmGeneralLedger

    Dim frmCrStatus As Boolean = False

    Private Sub frmGeneralLedger_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub LoadReport()

    End Sub
    Dim FrmClosing As Boolean = False

    Private Sub frmGeneralLedger_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        FrmClosing = True
        MainMDI.StatusLabel.Text = "Ready"

    End Sub
    Private Sub frmGeneralLedger_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.StartDateDateTimePicker.Value = DateAdd(DateInterval.Month, -3, Date.Now())
        Call LoadTransactionList()
        Call LoadDepartmentsLIst()



    End Sub

    Dim FrmShown As Boolean = False

    Private Sub frmGeneralLedger_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown

        FrmShown = True



    End Sub

    Private Sub OKBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OK_Button.Click

        If DateValidate() = True Then
            'set parameters
            'set parameters




            rptStartDate = Me.StartDateDateTimePicker.Value.Date
            rptEndDate = Me.EndDateDateTimePicker.Value.Date
            rptStartDate = Me.StartDateDateTimePicker.Value.Date
            rptEndDate = Me.EndDateDateTimePicker.Value.Date

            'VBReport
            MyStartDate = Me.StartDateDateTimePicker.Value.Date
            MyEndDate = Me.EndDateDateTimePicker.Value.Date

            rptDateSelectRlt = 1
            Dim JID As Integer = 0

            If Me.ItemIDcombobox.SelectedIndex > 0 Then JID = GetCurrentDepartmentID()

            Dim TransTypeID As Integer = 0

            If Me.TransactionTypeComboBox.SelectedIndex = 0 Then
                TransTypeID = 0

            Else
                TransTypeID = Me.GetCurrentTransactionTypeID

            End If


            'Load the Report now
            Cursor = Cursors.WaitCursor



            Me.CurrencyTableAdapter.Fill(Me.MyDataSet.Currency)
            Me.DrCrTableAdapter.Fill(Me.MyDataSet.DrCr)
            Me.CompanyInfoTableAdapter.Fill(Me.MyDataSet.CompanyInfo)
            Me.ActPostingTableAdapter.Fill(Me.MyDataSet.ActPosting)
            Me.AcHeadingTableAdapter.Fill(Me.MyDataSet.AcHeading)
            Me.AccountTypeTableAdapter.Fill(Me.MyDataSet.AccountType)
            Me.AccountsTableAdapter.Fill(Me.MyDataSet.Accounts)
            Me.AcBSTypeTableAdapter.Fill(Me.MyDataSet.AcBSType)
            Me.TransTypeTableAdapter.Fill(Me.MyDataSet.TransType)


            'Declare the Report Document to bind the Embedded Report
            Dim cryRpt As New crGeneralLedger
            'Set the Report Document Datasource using the assigned Dataset
            cryRpt.SetDataSource(Me.MyDataSet)
            'Set the report parameters to the report Document
            cryRpt.SetParameterValue("StartDate", rptStartDate)
            cryRpt.SetParameterValue("EndDate", rptEndDate)
            cryRpt.SetParameterValue("OwnerID", JID)
            cryRpt.SetParameterValue("TransTypeID", TransTypeID)

            'Set the parameter fields collection into the ReportViewer
            Me.crViewer.ParameterFieldInfo = cryRpt.ParameterFields
            'Set the CrystalReportViewer ReportSource as the report Document

            If cryRpt.HasRecords = True Then
                crViewer.ReportSource = cryRpt
                Me.Show()
            Else
                MessageBox.Show("No records available to View!")
                frmCrStatus = True
            End If

            Cursor = Cursors.Default

            If cryRpt.HasRecords = True Then
                Me.Text = "General Ledger Statement"

                crViewer.Show()
                crViewer.ReportSource = cryRpt
                MainMDI.StatusLabel.Text = "General Ledger Statement as from " & CDate(rptStartDate).ToString(" dd-MMM-yyyy ") & " to " & CDate(rptEndDate).ToString(" dd-MMM -yyyy ")

                Me.Show()
            Else
                MessageBox.Show("No records available to View!")
                frmCrStatus = True
            End If


        Else
            'Hide the Report
            Me.Text = "General Ledger Statement"
            crViewer.Hide()
        End If

        Cursor = Cursors.Default

    End Sub

#Region ""
    Private Sub LoadDepartmentsLIst()

        Dim item As ListItem 'this is a class file
        Dim count As Integer = 0

        Try
            ' due to foreign key constraints, must first need to clear up related tables
            Dim MyID As Integer = 0
            Dim Ac As String = ""
            Dim AcNo As String = ""
            Dim Nam As String = ""

            If Me.ItemIDcombobox.Items.Count > 0 Then Me.ItemIDcombobox.Items.Clear()
            Me.ItemIDcombobox.BeginUpdate()

            Dim selIndex As Integer = 0

            If con.State = ConnectionState.Closed Then con.Open()
            Dim dr As OleDbDataReader
            Dim Rows As New OleDbCommand

            Dim StartDate As Date = Me.StartDateDateTimePicker.Value.Date
            Dim EndDate As Date = Me.EndDateDateTimePicker.Value.Date
            Dim DateStr As String = " Dated >= #" & StartDate & "# And Dated <= #" & EndDate & "#"

            Dim myTransType As String = ""
            Dim TransTypeID As Integer = 0

            If Me.TransactionTypeComboBox.SelectedIndex = 0 Then
                TransTypeID = 0
                myTransType = "TransTypeID > 0 And "
            Else
                TransTypeID = Me.GetCurrentTransactionTypeID
                myTransType = "TransTypeID = " & TransTypeID & " AND "

            End If

            Me.ItemIDcombobox.Items.Add("All Journals")

            Dim Str As String = "SELECT * FROM Journal WHERE " & myTransType & DateStr & " ORDER BY JournalID DESC"
            Rows.CommandText = Str
            Rows.Connection = con
            dr = Rows.ExecuteReader()

            Do While dr.Read()

                MyID = 0
                Nam = ""
                AcNo = ""

                If Not dr("JournalID") Is DBNull.Value Then MyID = dr("JournalID")
                If Not dr("JournalNo") Is DBNull.Value Then Ac = dr("JournalNo")
                ' If Not dr("AccountNo") Is DBNull.Value Then AcNo = dr("AccountNo")

                Nam = Ac
                item = New ListItem(Nam, MyID)
                count += 1

                Me.ItemIDcombobox.Items.Add(item)

            Loop

            If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()
            Me.ItemIDcombobox.EndUpdate()

            Me.ItemIDcombobox.SelectedIndex = 0
            If count = 0 Then
                Me.ItemIDcombobox.Text = "-No Funds-"
            Else

                Me.ItemIDcombobox.Text = "All Journals"
            End If


        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load Funds", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End Try

        If con.State = ConnectionState.Open Then con.Close()

    End Sub

    Private Function GetCurrentDepartmentID() As Integer

        If Me.ItemIDcombobox.SelectedIndex = -1 Then
            ' no Record exist!
            Return -1
        Else
            Return CType(CType(Me.ItemIDcombobox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function

#End Region


    Private Sub Cancel_Button_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Cancel_Button.Click
        Me.Close()

    End Sub

    Private Function DateValidate() As Boolean

        If Me.StartDateDateTimePicker.Value.Date > Me.EndDateDateTimePicker.Value.Date Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "'Start Date' should not be greater than 'End Date'"

        Else
            DateValidate = True
        End If

        Return DateValidate


    End Function

    Private Sub TransactionTypeComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TransactionTypeComboBox.SelectedIndexChanged
        If Not FrmShown Then Exit Sub

        If Me.TransactionTypeComboBox.SelectedIndex > -1 And Me.TransactionTypeComboBox.SelectedIndex <= Titlecount Then

            Call LoadDepartmentsLIst()
        End If

    End Sub

    Dim Titlecount As Integer = 0
    Private _TransTypeID As Integer

    Private Sub LoadTransactionList()

        Dim item As ListItem 'this is a class file
        Titlecount = 0

        Dim myRow As MainDataSet.TransTypeRow

        Try
            ' due to foreign key constraints, must first need to clear up related tables
            Me.TransTypeTableAdapter.Fill(Me.MyDataSet.TransType)

            Me.TransactionTypeComboBox.Items.Clear()
            Me.TransactionTypeComboBox.BeginUpdate()

            Me.TransactionTypeComboBox.Items.Add("All Transactions")
            Dim selIndex As Integer = 0
            Dim SrchStr As String = ""

           
                SrchStr = "TransTypeID = 16 Or TranstypeID = 1 Or TranstypeID = 8 Or TranstypeID = 20 Or TranstypeID = 29 Or TranstypeID = 5 Or TranstypeID = 11 Or TranstypeID = 14 Or TranstypeID = 22 Or TranstypeID = 3 Or TranstypeID = 4 Or TranstypeID = 6 Or TranstypeID = 2 Or TranstypeID = 22 Or TranstypeID = 30 Or TranstypeID = 28 Or TranstypeID = 27 Or TranstypeID = 29"


            For Each myRow In Me.MyDataSet.TransType.Select(SrchStr, "TransType ASC")
                item = New ListItem(myRow.TransType.Trim, myRow.TransTypeID)

                Titlecount += 1

                If myRow.TransTypeID = _TransTypeID Then
                    selIndex = Titlecount
                End If


                Me.TransactionTypeComboBox.Items.Add(item)

            Next
            Me.TransactionTypeComboBox.Sorted = True

            Me.TransactionTypeComboBox.EndUpdate()

            If _TransTypeID > 0 Then
                Me.TransactionTypeComboBox.SelectedIndex = selIndex - 1

            Else
                Me.TransactionTypeComboBox.SelectedIndex = -1
                Me.TransactionTypeComboBox.Text = "-Select Transaction-"

            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load Transation", MessageBoxButtons.OK, MessageBoxIcon.Stop)

        End Try

    End Sub
    Private Function GetCurrentTransactionTypeID() As Integer
        If Me.TransactionTypeComboBox.SelectedIndex = -1 Then
            ' no Record exist!
            Return -1
        Else
            Return CType(CType(Me.TransactionTypeComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function

End Class