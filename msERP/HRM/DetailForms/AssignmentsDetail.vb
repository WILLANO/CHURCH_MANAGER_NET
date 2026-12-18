Public Class AssignmentsDetail

    Dim MyAssignmentID As Integer

    Dim _assmntTypeID As Integer
    Dim AssmntTypecount As Integer
    Dim ValAssmntTypeID As Integer

    ''' <summary>
    ''' Form ID Property
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property AssignmentID() As Integer

        Get
            Return MyAssignmentID
        End Get

        Set(ByVal value As Integer)
            MyAssignmentID = value
        End Set

    End Property

    ''' <summary>
    ''' DataSource Property
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property DataSource() As MainDataset

        Get
            Return MyDataset
        End Get

        Set(ByVal value As MainDataset)
            MyDataset = value
        End Set

    End Property

    ''' <summary>
    ''' Assignments ID Property
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property AssmntTypeID() As Integer

        Get
            Return _assmntTypeID
        End Get

        Set(ByVal value As Integer)
            _assmntTypeID = value
        End Set

    End Property

    ''' <summary>
    '''Get Current IDs
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub GetCurrentIDs()

        If Me.AssmntTypeIDComboBox.SelectedIndex > -1 And Me.AssmntTypeIDComboBox.SelectedIndex < AssmntTypecount Then
            ValAssmntTypeID = GetCurrentAssmnttypeID()
        End If

    End Sub

    ''' <summary>
    ''' Get the ID of the currently selected Assignment Type
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Private Function GetCurrentAssmntTypeID() As Integer

        If Me.AssmntTypeIDComboBox.SelectedIndex = -1 Then
            ' no account exist!
            Return -1
        Else
            Return CType(CType(Me.AssmntTypeIDComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function

    ''' <summary>
    ''' Save Procedure
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub SaveBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveBtn.Click

        Call GetCurrentIDs()

        Dim RowsAffected As Integer
        Dim AssignmentsRow As MainDataset.AssignmentsRow

        If CloneCheckBox.Checked = True Then
            MyAssignmentID = 0
        End If

        If MyAssignmentID = 0 Then

            AssignmentsRow = MyDataset.Assignments.NewAssignmentsRow

            With AssignmentsRow

                .Assmnt = Me.AssmntTextBox.Text
                .AssmntTypeID = ValAssmntTypeID
                .StartDate = Me.StartDateDateTimePicker.Text
                .CompletionDate = Me.CompletionDateDateTimePicker.Text
                .Description = Me.DescriptionTextBox.Text
                .LastUpdated = Date.Now()

            End With

            Me.MyDataset.Assignments.AddAssignmentsRow(AssignmentsRow)
            RowsAffected = Me.AssignmentsTableAdapter.Update(Me.MyDataset.Assignments)

        Else ' Edit egins Here
            AssignmentsRow = MyDataset.Assignments.FindByAssignmentID(MyAssignmentID)

            With AssignmentsRow

                .BeginEdit()

                .Assmnt = Me.AssmntTextBox.Text
                .AssmntTypeID = ValAssmntTypeID
                .StartDate = Me.StartDateDateTimePicker.Text
                .CompletionDate = Me.CompletionDateDateTimePicker.Text
                .Description = Me.DescriptionTextBox.Text
                .LastUpdated = Date.Now()

                .EndEdit()

            End With

            RowsAffected = Me.AssignmentsTableAdapter.Update(Me.MyDataset.Assignments)

        End If

        If RowsAffected > 0 Then
            MainMDI.StatusLabel.Text = "Record succesfully Updated"

        Else
            MainMDI.StatusLabel.Text = "No record was updated"
        End If

        Call RefreshAssignmentsList()

        Me.Close()

    End Sub


    Private Sub CancelBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CancelBtn.Click

        Dim Result As DialogResult

        Result = MessageBox.Show("Are you Sure you want to close this form?", "Confirm close", _
        MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If Result = Windows.Forms.DialogResult.Yes Then
            Me.Close()
        End If

    End Sub


    Private Sub AssignmentsDetail_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.AssignmentTypesTableAdapter.Fill(Me.MyDataset.AssignmentTypes)

        If AssignmentID > 0 Then

            Me.AssignmentsTableAdapter.Fill(Me.MyDataset.Assignments)

            With AssignmentsBindingSource
                .Filter = "AssignmentID = " & MyAssignmentID
                .ResetBindings(True)
            End With

            Me.AssmntTypeIDComboBox.SelectedIndex = -1
            Me.AssmntTypeIDComboBox.Text = "-Select-"

        End If

        Call LoadAssmntTypesList()

    End Sub


    Private Sub AssmntTypeIDComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)

        Me.AssmntTypeIDComboBox.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"

        If Me.AssmntTypeIDComboBox.SelectedIndex = AssmntTypecount Then
            Me.AssmntTypeIDComboBox.SelectedIndex = -1
            Me.AssmntTypeIDComboBox.Text = "-Select Assignment Type-"
            Exit Sub

        ElseIf Me.AssmntTypeIDComboBox.SelectedIndex = AssmntTypecount + 1 Then

            Call AddMessage()

            Dim frm As New AssignmentsDetail

            With frm

                .DataSource = .MyDataset
                .AssmntTypeID = 0
                'reset to NOT Clone, in case clone had been run before
                .CloneCheckBox.Checked = False

            End With

            frm.ShowDialog()
            frm = Nothing

            Call LoadAssmntTypesList()

        End If
    End Sub

   
    Private Sub LoadAssmntTypesList()

        Me.AssignmentTypesTableAdapter.Fill(Me.MyDataset.AssignmentTypes)

        Dim item As ListItem 'this is a class file
        AssmntTypecount = 0
        Dim myRow As MainDataset.AssignmentTypesRow

        Try
            ' due to foreign key constraints, must first need to clear up related tables
            Me.AssignmentTypesTableAdapter.Fill(Me.MyDataset.AssignmentTypes)

            Me.AssmntTypeIDComboBox.Items.Clear()
            Me.AssmntTypeIDComboBox.BeginUpdate()

            Dim selIndex As Integer = 0

            For Each myRow In Me.MyDataset.AssignmentTypes

                ' we want to display both the shortname and 
                ' the longname as a single item
                If myRow.AssmntType.Trim.Length > 0 Then

                    ' Add item to ComboBox
                    item = New ListItem(myRow.AssmntType.Trim, myRow.AssmntTypeID)
                    AssmntTypecount += 1

                    If myRow.AssmntTypeID = _assmntTypeID Then
                        selIndex = AssmntTypecount
                    End If
                    Me.AssmntTypeIDComboBox.Items.Add(item)
                End If

            Next

            Me.AssmntTypeIDComboBox.Items.Add("   - - -   ")
            Me.AssmntTypeIDComboBox.Items.Add("Add Assignment Type...")
            Me.AssmntTypeIDComboBox.EndUpdate()

            If _assmntTypeID > 0 Then
                Me.AssmntTypeIDComboBox.SelectedIndex = selIndex - 1

            Else
                Me.AssmntTypeIDComboBox.SelectedIndex = -1
                Me.AssmntTypeIDComboBox.Text = "-Select Assignment Type-"

            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load Assignment Type", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End Try

    End Sub

End Class