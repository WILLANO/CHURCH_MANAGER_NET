Imports System.Windows.Forms
Imports System.Data.OleDb
Imports System.Text.RegularExpressions
Imports System.Windows.Forms.TextBox
Imports System.Windows.Forms.ComboBox
Imports System.Data
Imports System.Data.SqlClient.SqlCommand

Public Class ActivityDialog

    Dim FrmShown As Boolean = False
    Dim FrmClosing As Boolean = False

    Dim Ministrycount As Integer = 0
    Dim _ministry As Integer = 0

    Dim ChargePercount As Integer = 0
    Dim _chargePer As Integer = 0


#Region "Property Settings"

    Public Property DataSource() As MainDataSet
        Get
            Return MyDataSet
        End Get
        Set(ByVal value As MainDataSet)
            MyDataSet = value
        End Set
    End Property

    Dim _activityID As Integer = 0
    Public Property ActivityID() As Integer
        Get
            Return _activityID
        End Get
        Set(ByVal value As Integer)
            _activityID = value
        End Set
    End Property

#End Region

    Private Sub ActivityDialog_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed
        Call ListForms()
    End Sub

    Private Sub ActivityDialog_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        FrmClosing = True
    End Sub

    Private Sub ActivityDialog_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        If con.State = ConnectionState.Open Then con.Close()

        If _activityID > 0 Then

            'fill tableadapter 
            Me.ActivityTableAdapter.Fill(Me.MyDataSet.Activity)

            With Me.ActivityBindingSource
                .DataSource = MyDataSet
                .DataMember = "Activity"
                .Filter = "ActivityID = " & _activityID
                .ResetBindings(True)
            End With

        End If

        Call LoadChargePerList()
        Call LoadMinistryList()


        FormatMe(Me.FeeTextBox)
        FormatMe(Me.BudgetTextBox)
        FormatMe(Me.CollectionsTextBox)
        FormatMe(Me.ExpensesTextBox)
        FormatMe(Me.BalanceTextBox)

        If Me.MinistryRadioButton.Checked Then
            Me.OrganizedByIDComboBox.Enabled = True
        Else
            Me.OrganizedByIDComboBox.Enabled = False
            Me.OrganizedByIDComboBox.SelectedIndex = -1
            Me.OrganizedByIDComboBox.Text = ""
        End If

    End Sub

    Private Sub ActivityDialog_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown

        Me.CollectionsTextBox.Text = GetActivityCollections(_activityID)
        Me.ExpensesTextBox.Text = GetActivityExpenses(_activityID)

        Me.BalanceTextBox.Text = CDec(Me.CollectionsTextBox.Text) - CDec(ExpensesTextBox.Text)
        FormatMe(Me.FeeTextBox)
        FormatMe(Me.BudgetTextBox)
        FormatMe(Me.CollectionsTextBox)
        FormatMe(Me.ExpensesTextBox)
        FormatMe(Me.BalanceTextBox)

        FrmShown = True
    End Sub


    Private Sub LoadMinistryList()

        Dim item As ListItem 'this is a class file
        Ministrycount = 0

        Try
            ' due to foreign key constraints, must first need to clear up related tables
            Dim MyID As Integer = 0
            Dim Nam As String = ""

            If Me.OrganizedByIDComboBox.Tag Is DBNull.Value Then Me.OrganizedByIDComboBox.Tag = 0
            If Me.OrganizedByIDComboBox.Tag Is Nothing Then Me.OrganizedByIDComboBox.Tag = 0

            _ministry = Me.OrganizedByIDComboBox.Tag

            If Me.OrganizedByIDComboBox.Items.Count > 0 Then Me.OrganizedByIDComboBox.Items.Clear()
            Me.OrganizedByIDComboBox.BeginUpdate()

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
                If MyID = _ministry Then selIndex = Ministrycount
                Me.OrganizedByIDComboBox.Items.Add(item)

            Loop

            If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()

            Me.OrganizedByIDComboBox.Items.Add("   - - -   ")
            Me.OrganizedByIDComboBox.Items.Add("Add New Ministry...")
            Me.OrganizedByIDComboBox.EndUpdate()

            If _ministry > 0 Then
                Me.OrganizedByIDComboBox.SelectedIndex = selIndex - 1
            Else
                Me.OrganizedByIDComboBox.SelectedIndex = -1
                Me.OrganizedByIDComboBox.Text = "-Select Ministry-"
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load Ministry", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End Try

        If con.State = ConnectionState.Open Then con.Close()

    End Sub

    Private Function GetCurrentMinistryID() As Integer

        If Me.OrganizedByIDComboBox.SelectedIndex = -1 Then
            ' no Record exist!
            Return -1
        Else
            Return CType(CType(Me.OrganizedByIDComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function


    Private Sub LoadChargePerList()

        Dim item As ListItem 'this is a class file
        ChargePercount = 0

        Try
            ' due to foreign key constraints, must first need to clear up related tables
            Dim MyID As Integer = 0
            Dim Nam As String = ""

            If Me.ChargedPerComboBox.Tag Is DBNull.Value Then Me.ChargedPerComboBox.Tag = 0
            If Me.ChargedPerComboBox.Tag Is Nothing Then Me.ChargedPerComboBox.Tag = 0

            _chargePer = Me.ChargedPerComboBox.Tag

            If Me.ChargedPerComboBox.Items.Count > 0 Then Me.ChargedPerComboBox.Items.Clear()
            Me.ChargedPerComboBox.BeginUpdate()

            Dim selIndex As Integer = 0

            If con.State = ConnectionState.Closed Then con.Open()
            Dim dr As OleDbDataReader
            Dim Rows As New OleDbCommand

            Dim Str As String = "SELECT ChargePerID, ChargePer FROM ChargePer"
            Rows.CommandText = Str
            Rows.Connection = con
            dr = Rows.ExecuteReader()

            Do While dr.Read()

                MyID = 0
                Nam = ""
                If Not dr("ChargePerID") Is DBNull.Value Then MyID = dr("ChargePerID")
                If Not dr("ChargePer") Is DBNull.Value Then Nam = dr("ChargePer")

                item = New ListItem(Nam, MyID)
                ChargePercount += 1
                If MyID = _chargePer Then selIndex = ChargePercount
                Me.ChargedPerComboBox.Items.Add(item)

            Loop

            If Not dr Is Nothing Then If Not dr.IsClosed Then dr.Close()

            Me.ChargedPerComboBox.Items.Add("   - - -   ")
            Me.ChargedPerComboBox.Items.Add("Add New Record...")
            Me.ChargedPerComboBox.EndUpdate()

            If _chargePer > 0 Then
                Me.ChargedPerComboBox.SelectedIndex = selIndex - 1
            Else
                Me.ChargedPerComboBox.SelectedIndex = -1
                Me.ChargedPerComboBox.Text = "-Select Charge Per-"
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load Charge per", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End Try

        If con.State = ConnectionState.Open Then con.Close()

    End Sub

    Private Function GetCurrentChargePerID() As Integer

        If Me.ChargedPerComboBox.SelectedIndex = -1 Then
            ' no Record exist!
            Return -1
        Else
            Return CType(CType(Me.ChargedPerComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function


    Private Sub FeeTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles FeeTextBox.Leave
        FormatMe(Me.FeeTextBox)
    End Sub

    Private Sub FeeTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles FeeTextBox.TextChanged

        If FrmShown And Not FrmClosing And Me.FeeTextBox.Focused Then
            ValidateMe(Me.FeeTextBox)
            If Me.FeeTextBox.Text = "" Then Me.FeeTextBox.Text = 0
            If Me.FeeTextBox.Text < 0 Then
                System.Console.Beep()
                Me.FeeTextBox.Text = 0
            End If
        End If

    End Sub

    Private Sub ActivityTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ActivityTextBox.TextChanged
        Me.ActivityLabel.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"
    End Sub
    Private Sub StartDateDateTimePicker_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles StartDateDateTimePicker.ValueChanged

        Me.StartDateLabel.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"

        If FrmShown And Not FrmClosing Then
            If Me.StartDateDateTimePicker.Value.Date > Me.EndDateDateTimePicker.Value.Date Then
                System.Console.Beep()
            End If
        End If

    End Sub
    Private Sub EndDateDateTimePicker_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EndDateDateTimePicker.ValueChanged

        Me.EndDateLabel.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Function ValidateValues() As Boolean

        Dim Valid As Boolean = False

        If Me.ActivityTextBox.Text = "" Then
            System.Console.Beep()
            Me.ActivityLabel.ForeColor = Color.Red
            MainMDI.StatusLabel.Text = "Specify Activity Name"
            Me.ActivityTextBox.Focus()

        ElseIf Me.OrganizedByIDComboBox.Enabled And Me.OrganizedByIDComboBox.SelectedIndex = -1 Then
            System.Console.Beep()
            Me.ParticipantGroupIDLabel.ForeColor = Color.Red
            MainMDI.StatusLabel.Text = "Select Ministry"
            Me.OrganizedByIDComboBox.Focus()

        ElseIf Me.StartDateDateTimePicker.Value.Date > Me.EndDateDateTimePicker.Value.Date Then
            System.Console.Beep()
            Me.EndDateLabel.ForeColor = Color.Red
            MainMDI.StatusLabel.Text = "End Date should not be before Start Date"
            Me.EndDateDateTimePicker.Focus()

        ElseIf Me.ChargedPerComboBox.SelectedIndex = -1 Then
            System.Console.Beep()
            Me.ChargedPerLabel.ForeColor = Color.Red
            MainMDI.StatusLabel.Text = "Select Charge Per"
            Me.ChargedPerComboBox.Focus()

        Else
            Valid = True
        End If

        Return Valid

    End Function

    Private Sub SaveButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveButton.Click

        FormatMe(Me.FeeTextBox)

        If ValidateValues() Then

            Dim MyRow As MainDataSet.ActivityRow
            Dim NewRc As Boolean = False
            'check if it is clone
            If Me.CloneCheckBox.Checked = True Then 'this is a clone
                _activityID = 0
            End If
            If _activityID = 0 Then 'new record
                MyRow = MyDataSet.Activity.NewActivityRow()
                NewRc = True
            Else
                MyRow = MyDataSet.Activity.FindByActivityID(_activityID)
                NewRc = False
            End If

            With MyRow


                If Not NewRc Then .BeginEdit()
                .Activity = Me.ActivityTextBox.Text
                .Location = Me.LocationTextBox.Text
                .Description = Me.DescriptionTextBox.Text
                .StartDate = Me.StartDateDateTimePicker.Value.Date
                .EndDate = Me.EndDateDateTimePicker.Value.Date
                .Fee = Me.FeeTextBox.Text
                .Closed = Me.ClosedCheckBox.Checked

                'Added Codes Downward
                .Budget = Me.BudgetTextBox.Text
                .StaffID = LoginStaffID

                If Me.MinistryRadioButton.Checked Then .MinistryID = GetCurrentMinistryID() Else .MinistryID = 0
                .Ministry = Me.MinistryRadioButton.Checked
                .Church = Me.ChurchRadioButton.Checked

                .ChargedPerID = GetCurrentChargePerID()
                .LastUpdated = Date.Now()

                If Not NewRc Then .EndEdit()
            End With

            If NewRc Then MyDataSet.Activity.AddActivityRow(MyRow)

            Try
                Dim rowsAffected As Integer = 0
                rowsAffected = Me.ActivityTableAdapter.Update(Me.MyDataSet.Activity)
                If rowsAffected > 0 Then
                    MainMDI.StatusLabel.Text = "Record successfully updated."
                Else
                    MainMDI.StatusLabel.Text = "Problem updating Record."
                End If
            Catch ex As Exception
                MessageBox.Show("Problem updating Activity: " & ex.Message)
            End Try

            ActivityList.ActivityTableAdapter.Fill(ActivityList.MyDataSet.Activity)
            Me.Close()

        End If

    End Sub

    Private Sub CancelBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CancelBtn.Click
        Me.Close()
    End Sub


    Dim OrganizedByTextChanged As Boolean = False
    Dim ChargedPerTextChanged As Boolean = False

    Private Sub OrganizedByIDComboBox_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles OrganizedByIDComboBox.LostFocus

        If FrmShown And Not FrmClosing And OrganizedByTextChanged Then
            Dim exists As Boolean = TestComboItems(Me.OrganizedByIDComboBox)
            If Not exists Then
                Beep()
                Call InvalidComboValue(Me.OrganizedByIDComboBox)
            End If
        End If

        OrganizedByTextChanged = False

    End Sub
    Private Sub OrganizedByIDComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OrganizedByIDComboBox.SelectedIndexChanged

        Me.ParticipantGroupIDLabel.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"

        If Me.OrganizedByIDComboBox.SelectedIndex = Ministrycount Then
            Me.OrganizedByIDComboBox.SelectedIndex = -1
            Me.OrganizedByIDComboBox.Text = "-Select Ministry-"

        ElseIf Me.OrganizedByIDComboBox.SelectedIndex = Ministrycount + 1 Then

            Call AddMessage()

            Me.OrganizedByIDComboBox.Tag = 0

            If con.State = ConnectionState.Open Then con.Close()

            Dim frm As New MinistryDialog

            With frm

                .DataSource = .MyDataSet
                .MyID = 0
                'reset to NOT Clone, in case clone had been run before
                .CloneCheckBox.Checked = False

            End With

            frm.ShowDialog()
            frm = Nothing

            Call LoadMinistryList()

        End If

    End Sub
    Private Sub OrganizedByIDComboBox_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles OrganizedByIDComboBox.TextChanged

        If FrmShown And Not FrmClosing Then
            OrganizedByTextChanged = True
        End If

    End Sub
    Private Sub ChargedPerComboBox_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles ChargedPerComboBox.LostFocus

        If FrmShown And Not FrmClosing And ChargedPerTextChanged Then
            Dim exists As Boolean = TestComboItems(Me.ChargedPerComboBox)
            If Not exists Then
                Beep()
                Call InvalidComboValue(Me.ChargedPerComboBox)
            End If
        End If

        ChargedPerTextChanged = False

    End Sub
    Private Sub ChargedPerComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ChargedPerComboBox.SelectedIndexChanged

        Me.ChargedPerLabel.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"

        If Me.ChargedPerComboBox.SelectedIndex = ChargePercount Then
            Me.ChargedPerComboBox.SelectedIndex = -1
            Me.ChargedPerComboBox.Text = "-Select Charge Per-"

        ElseIf Me.ChargedPerComboBox.SelectedIndex = ChargePercount + 1 Then

            Call AddMessage()

            Me.ChargedPerComboBox.Tag = 0

            If con.State = ConnectionState.Open Then con.Close()

            Dim frm As New ChargePerDialog

            With frm

                .DataSource = .MyDataSet
                .MyID = 0
                'reset to NOT Clone, in case clone had been run before
                .CloneCheckBox.Checked = False

            End With

            frm.ShowDialog()
            frm = Nothing

            Call LoadChargePerList()

        End If

    End Sub
    Private Sub ChargedPerComboBox_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ChargedPerComboBox.TextChanged

        If FrmShown And Not FrmClosing Then
            ChargedPerTextChanged = True
        End If

    End Sub

    Private Sub InvalidComboValue(ByVal myCombo As ComboBox)

        If con.State = ConnectionState.Open Then con.Close()

        Beep()
        Dim result As DialogResult

        If myCombo Is Me.OrganizedByIDComboBox Then

            MessageBox.Show("The Ministry does not Exist! ", "Ministry", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Me.OrganizedByIDComboBox.SelectedIndex = -1
            Me.OrganizedByIDComboBox.Text = "-Select Ministry-"

        ElseIf myCombo Is Me.ChargedPerComboBox Then

            result = MessageBox.Show("The Record does not Exist! Do you want to create it? ", "Charged Per", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            If result = Windows.Forms.DialogResult.Yes Then

                Call AddMessage()

                Me.ChargedPerComboBox.Tag = 0

                Dim frm As New ChargePerDialog

                With frm
                    .FromAnotherForm = "ActivityDialog"
                    .ChargePerTextBox.Text = Me.ChargedPerComboBox.Text
                    .DataSource = .MyDataSet
                    .MyID = 0
                    'reset to NOT Clone, in case clone had been run before
                    .CloneCheckBox.Checked = False
                End With

                frm.ShowDialog()
                frm = Nothing

                Call LoadChargePerList()

            Else
                Me.ChargedPerComboBox.SelectedIndex = -1
                Me.ChargedPerComboBox.Text = "-Select Charge Per-"
            End If

        End If

    End Sub

    Private Sub BudgetTextBox_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles BudgetTextBox.Leave
        FormatMe(Me.BudgetTextBox)
    End Sub

    Private Sub BudgetTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BudgetTextBox.TextChanged

        If FrmShown And Not FrmClosing And Me.BudgetTextBox.Focused Then
            ValidateMe(Me.BudgetTextBox)
            If Me.BudgetTextBox.Text = "" Then Me.BudgetTextBox.Text = 0
            If Me.BudgetTextBox.Text < 0 Then
                System.Console.Beep()
                Me.BudgetTextBox.Text = 0
            End If
        End If

    End Sub

    Private Sub MinistryRadioButton_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MinistryRadioButton.CheckedChanged

        'Check whether the form is open or is closing
        If FrmShown And Not FrmClosing Then

            If Me.MinistryRadioButton.Checked Then
                Me.OrganizedByIDComboBox.Enabled = True
                Me.OrganizedByIDComboBox.SelectedIndex = -1
                Me.OrganizedByIDComboBox.Text = "-Select Ministry-"
            End If

        End If

    End Sub

    Private Sub ChurchRadioButton_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ChurchRadioButton.CheckedChanged

        If FrmShown And Not FrmClosing Then

            If Me.ChurchRadioButton.Checked Then
                Me.OrganizedByIDComboBox.Enabled = False
                Me.OrganizedByIDComboBox.SelectedIndex = -1
                Me.OrganizedByIDComboBox.Text = ""
            End If

        End If

    End Sub
End Class