Public Class LeaveDetail

#Region "Declarations"

    Dim MyLeaveID As Integer
    Dim MyAppID As Integer
    Dim Leavecount As Integer

#End Region

#Region "Form Properties"

    ''' <summary>
    ''' ID property
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property LeaveID() As Integer
        Get
            Return MyLeaveID

        End Get
        Set(ByVal value As Integer)

            MyLeaveID = value

        End Set
    End Property

    Public Property LeaveAppID() As Integer
        Get
            Return MyAppID

        End Get
        Set(ByVal value As Integer)

            MyAppID = value

        End Set
    End Property

    ''' <summary>
    ''' Data Source property
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property DataSource() As MainDataSet
        Get
            Return MyDataset

        End Get
        Set(ByVal value As MainDataSet)
            MyDataset = value

        End Set
    End Property

    ''' <summary>
    ''' Dispose Procedure
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub BranchesDetail_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()

    End Sub

#End Region

    Private Sub LeaveDetail_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.LeaveAppTableAdapter.Fill(Me.MyDataset.LeaveApp)

        If MyLeaveID > 0 Then

            Me.LeaveTableAdapter.Fill(Me.MyDataset.Leave)

            With LeaveBindingSource
                .Filter = "LeaveID = " & MyLeaveID
                .ResetBindings(True)
            End With

        End If

        Call LoadLeaveAppNoList()
    End Sub

    Private Sub SaveBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveBtn.Click

        Dim RowsAffected As Integer = 0
        Dim LeaveRow As MainDataSet.LeaveRow

        If CloneCheckBox.Checked = True Then
            MyLeaveID = 0
        End If

        If MyLeaveID = 0 Then
            LeaveRow = MyDataset.Leave.NewLeaveRow

            With LeaveRow
                .LAppID = GetCurrentLeaveAppID()
                .Description = Me.DescriptionTextBox.Text
                .LastUpdated = Date.Now

            End With

            Me.MyDataset.Leave.AddLeaveRow(LeaveRow)

            RowsAffected = Me.LeaveTableAdapter.Update(Me.MyDataset.Leave)

        Else ' Edit begins Here

            LeaveRow = MyDataset.Leave.FindByLeaveID(MyLeaveID)

            With LeaveRow

                .BeginEdit()
                .LAppID = GetCurrentLeaveAppID()
                .Description = Me.DescriptionTextBox.Text
                .LastUpdated = Date.Now

                .EndEdit()

            End With

            RowsAffected = Me.LeaveTableAdapter.Update(Me.MyDataset.Leave)

        End If

        If RowsAffected > 0 Then

            MainMDI.StatusLabel.Text = "Record succesfully Updated"
            Me.LeaveTableAdapter.Update(Me.MyDataset.Leave)
        Else
            MainMDI.StatusLabel.Text = "No record was updated"
        End If

        Call RefreshLeaveList()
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

    Private Sub LoadLeaveAppNoList()

        Me.LeaveAppTableAdapter.Fill(Me.MyDataset.LeaveApp)

        Dim item As ListItem 'this is a class file
        Leavecount = 0
        Dim myRow As MainDataSet.LeaveAppRow

        Try
            ' due to foreign key constraints, must first need to clear up related tables
            Me.LeaveAppTableAdapter.Fill(Me.MyDataset.LeaveApp)

            Me.LAppIDComboBox.Items.Clear()
            Me.LAppIDComboBox.BeginUpdate()

            Dim selIndex As Integer = 0

            For Each myRow In Me.MyDataset.LeaveApp

                ' we want to display both the shortname and 
                ' the longname as a single item
                If myRow.AppNo.Trim.Length > 0 Then

                    ' Add item to combobox
                    item = New ListItem(myRow.AppNo.Trim, myRow.LeaveAppID)
                    Leavecount += 1

                    If myRow.LeaveAppID = MyAppID Then
                        selIndex = Leavecount
                    End If

                    Me.LAppIDComboBox.Items.Add(item)
                End If

            Next


            Me.LAppIDComboBox.EndUpdate()

            If MyAppID > 0 Then
                Me.LAppIDComboBox.SelectedIndex = selIndex - 1

            Else
                Me.LAppIDComboBox.SelectedIndex = -1
                Me.LAppIDComboBox.Text = "-Select LeaveApplication No.:-"

            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load Application Numbers", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End Try

    End Sub

    ''' <summary>
    ''' Get Current Employee ID
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    ''' 

    Private Function GetCurrentLeaveAppID() As Integer

        If Me.LAppIDComboBox.SelectedIndex = -1 Then
            ' no account exist!
            Return -1
        Else
            Return CType(CType(Me.LAppIDComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function

    Private Sub LAppIDComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LAppIDComboBox.SelectedIndexChanged

        Me.LAppIDComboBox.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"

        If Me.LAppIDComboBox.SelectedIndex = Leavecount Then
            Me.LAppIDComboBox.SelectedIndex = -1
            Me.LAppIDComboBox.Text = "-Select Leave App No.:-"
            Exit Sub

        ElseIf Me.LAppIDComboBox.SelectedIndex = Leavecount + 1 Then

            Call AddMessage()

            Dim frm As New LeaveAppDetail

            With frm

                .DataSource = .MyDataset
                .LeaveAppID = 0
                'reset to NOT Clone, in case clone had been run before
                .CloneCheckBox.Checked = False

            End With

            frm.ShowDialog()
            frm = Nothing

            Call LoadLeaveAppNoList()
        End If
    End Sub
End Class