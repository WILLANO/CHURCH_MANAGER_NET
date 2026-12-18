Public Class EquipmentsControlDetail

#Region "Declaration"

    Dim MyEquipmentsControlID As Integer

    Dim _empID As Integer
    Dim _EquipmentID As Integer

    Dim Empcount As Integer
    Dim Equipmentcount As Integer

    Dim ValEmpID As Integer
    Dim ValEquipmentID As Integer

#End Region

#Region "ID Properties"

    ''' <summary>
    ''' Form ID Property
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property EquipmentsControlID() As Integer

        Get
            Return MyEquipmentsControlID
        End Get

        Set(ByVal value As Integer)
            MyEquipmentsControlID = value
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
    ''' Employee ID Property
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    ''' 
    Public Property EmployeeID() As Integer

        Get
            Return _empID
        End Get

        Set(ByVal value As Integer)
            _empID = value
        End Set

    End Property

    ''' <summary>
    ''' Equipments ID Property
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property EquipmentID() As Integer

        Get
            Return _EquipmentID
        End Get

        Set(ByVal value As Integer)
            _EquipmentID = value
        End Set

    End Property

#End Region

    ''' <summary>
    ''' Equipments Control Detail Disposed
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub EquipmentsControlDetail_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()

    End Sub

    ''' <summary>
    ''' Form Load
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub EquipmentsControlDetail_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.EmployeeTableAdapter.Fill(Me.MyDataset.Employee)
        Me.EquipmentsTableAdapter.Fill(Me.MyDataset.Equipments)

        If EquipmentsControlID > 0 Then

            Me.EquipmentsControlTableAdapter.Fill(Me.MyDataset.EquipmentsControl)

            With EquipmentsControlBindingSource

                .Filter = "EquipmentsControlID = " & MyEquipmentsControlID
                .ResetBindings(True)

            End With

        Else
            Me.EquipmentIDComboBox.SelectedText = -1
            Me.EquipmentIDComboBox.Text = "-Select Equipment-"

            Me.EmpIDComboBox.SelectedText = -1
            Me.EmpIDComboBox.Text = "-Select Employee-"

        End If

        Call LoadEmpList()
        Call LoadEquipmentsList()

    End Sub

#Region "Get Current Selected IDs Procedure"

    ''' <summary>
    '''Get Current IDs
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub GetCurrentIDs()

        If Me.EquipmentIDComboBox.SelectedIndex > -1 And Me.EquipmentIDComboBox.SelectedIndex < Equipmentcount Then
            ValEquipmentID = GetCurrentEquipmentID()
        End If

        If Me.EmpIDComboBox.SelectedIndex > -1 And Me.EmpIDComboBox.SelectedIndex < Empcount Then
            ValEmpID = GetCurrentEmpID()
        End If

    End Sub

    ''' <summary>
    ''' Get the ID of the currently selected Emp
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Private Function GetCurrentEmpID() As Integer

        If Me.EmpIDComboBox.SelectedIndex = -1 Then
            ' no account exist!
            Return -1
        Else
            Return CType(CType(Me.EmpIDComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function

    ''' <summary>
    ''' Get the ID of the currently selected Equipment
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Private Function GetCurrentEquipmentID() As Integer

        If Me.EquipmentIDComboBox.SelectedIndex = -1 Then
            ' no account exist!
            Return -1
        Else
            Return CType(CType(Me.EquipmentIDComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function

#End Region

    ''' <summary>
    ''' Save Procedure
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub SaveBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveBtn.Click

        Call GetCurrentIDs()

        Dim RowsAffected As Integer
        Dim EquipmentsControlRow As MainDataset.EquipmentsControlRow

        If CloneCheckBox.Checked = True Then
            MyEquipmentsControlID = 0
        End If

        If MyEquipmentsControlID = 0 Then

            EquipmentsControlRow = MyDataset.EquipmentsControl.NewEquipmentsControlRow

            With EquipmentsControlRow

                .equipmentid = Me.ValEquipmentID
                .EmpID = Me.ValEmpID
                .Dated = Me.DatedDateTimePicker.Text
                .LastUpdated = Date.Now

            End With

            Me.MyDataset.EquipmentsControl.AddEquipmentsControlRow(EquipmentsControlRow)
            RowsAffected = Me.EquipmentsControlTableAdapter.Update(Me.MyDataset.EquipmentsControl)

        Else ' Edit egins Here
            EquipmentsControlRow = MyDataset.EquipmentsControl.FindByEquipmentsControlID(MyEquipmentsControlID)

            With EquipmentsControlRow

                .BeginEdit()

                .EquipmentID = Me.ValEquipmentID
                .EmpID = Me.ValEmpID
                .Dated = Me.DatedDateTimePicker.Text
                .LastUpdated = Date.Now

                .EndEdit()

            End With

            RowsAffected = Me.EquipmentsControlTableAdapter.Update(Me.MyDataset.EquipmentsControl)

        End If

        If RowsAffected > 0 Then
            MainMDI.StatusLabel.Text = "Record succesfully Updated"
        Else
            MainMDI.StatusLabel.Text = "No record was updated"
        End If

        Call RefreshEquipmentsControlList()

        Me.Close()
    End Sub

    ''' <summary>
    ''' Cancel Button
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub CancelBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CancelBtn.Click

        Dim Result As DialogResult

        Result = MessageBox.Show("Are you Sure you want to close this form?", "Confirm close", _
        MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If Result = Windows.Forms.DialogResult.Yes Then
            Me.Close()
        End If

    End Sub

#Region "ComboBox"

    ''' <summary>
    ''' Equipment ComboBox
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub EquipmentIDComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)

        Me.EquipmentIDComboBox.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"

        If Me.EquipmentIDComboBox.SelectedIndex = Equipmentcount Then
            Me.EquipmentIDComboBox.SelectedIndex = -1
            Me.EquipmentIDComboBox.Text = "-Select Equipment-"
            Exit Sub

        ElseIf Me.EquipmentIDComboBox.SelectedIndex = Equipmentcount + 1 Then

            Call AddMessage()

            Dim frm As New EquipmentsDetail

            With frm

                .DataSource = .MyDataset
                .EquipmentID = 0
                'reset to NOT Clone, in case clone had been run before
                .CloneCheckBox.Checked = False

            End With

            frm.ShowDialog()
            frm = Nothing

            Call LoadEquipmentsList()

        End If
    End Sub

    ''' <summary>
    ''' Employee ComboBox
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub EmpIDComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)

        Me.EmpIDComboBox.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"

        If Me.EmpIDComboBox.SelectedIndex = Empcount Then
            Me.EmpIDComboBox.SelectedIndex = -1
            Me.EmpIDComboBox.Text = "-Select Employee-"
            Exit Sub

        ElseIf Me.EmpIDComboBox.SelectedIndex = Empcount + 1 Then

            Call AddMessage()

            Dim frm As New EmployeeDialog

            With frm

                .DataSource = .MyDataset
                .EmployeeID = 0
                'reset to NOT Clone, in case clone had been run before
                .CloneCheckBox.Checked = False

            End With

            frm.ShowDialog()
            frm = Nothing

            Call LoadEmpList()

        End If
    End Sub

#End Region

#Region "List Load Procedures"

    ''' <summary>
    ''' Load Employee List
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub LoadEmpList()

        Me.EmployeeTableAdapter.Fill(Me.MyDataset.Employee)

        Dim item As ListItem 'this is a class file
        Empcount = 0
        Dim myRow As MainDataset.EmployeeRow

        Try
            ' due to foreign key constraints, must first need to clear up related tables
            Me.EmployeeTableAdapter.Fill(Me.MyDataset.Employee)

            Me.EmpIDComboBox.Items.Clear()
            Me.EmpIDComboBox.BeginUpdate()

            Dim selIndex As Integer = 0

            For Each myRow In Me.MyDataset.Employee

                ' we want to display both the shortname and 
                ' the longname as a single item
                If myRow.Surname.Trim.Length > 0 Then

                    ' Add item to combobox
                    item = New ListItem(myRow.Surname.Trim & " " & myRow.FirstName.Trim, myRow.EmployeeID)
                    Empcount += 1

                    If myRow.EmployeeID = _empID Then
                        selIndex = Empcount
                    End If
                    Me.EmpIDComboBox.Items.Add(item)
                End If

            Next

            Me.EmpIDComboBox.Items.Add("   - - -   ")
            Me.EmpIDComboBox.Items.Add("Add Employee...")
            Me.EmpIDComboBox.EndUpdate()

            If _empID > 0 Then
                Me.EmpIDComboBox.SelectedIndex = selIndex - 1

            Else
                Me.EmpIDComboBox.SelectedIndex = -1
                Me.EmpIDComboBox.Text = "-Select Employee-"

            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load Employee", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End Try

    End Sub

    ''' <summary>
    ''' Load Equipments List
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub LoadEquipmentsList()

        Me.EquipmentsTableAdapter.Fill(Me.MyDataset.Equipments)

        Dim item As ListItem 'this is a class file
        Equipmentcount = 0
        Dim myRow As MainDataset.EquipmentsRow

        Try
            ' due to foreign key constraints, must first need to clear up related tables
            Me.EquipmentsTableAdapter.Fill(Me.MyDataset.Equipments)

            Me.EquipmentIDComboBox.Items.Clear()
            Me.EquipmentIDComboBox.BeginUpdate()

            Dim selIndex As Integer = 0

            For Each myRow In Me.MyDataset.Equipments

                ' we want to display both the shortname and 
                ' the longname as a single item
                If myRow.Equipment.Trim.Length > 0 Then

                    ' Add item to ComboBox
                    item = New ListItem(myRow.Equipment.Trim, myRow.EquipmentID)
                    Equipmentcount += 1

                    If myRow.EquipmentID = _EquipmentID Then
                        selIndex = Equipmentcount
                    End If
                    Me.EquipmentIDComboBox.Items.Add(item)
                End If

            Next

            Me.EquipmentIDComboBox.Items.Add("   - - -   ")
            Me.EquipmentIDComboBox.Items.Add("Add Equipment...")
            Me.EquipmentIDComboBox.EndUpdate()

            If _EquipmentID > 0 Then
                Me.EquipmentIDComboBox.SelectedIndex = selIndex - 1

            Else
                Me.EquipmentIDComboBox.SelectedIndex = -1
                Me.EquipmentIDComboBox.Text = "-Select Equipment-"

            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load Equipment", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End Try

    End Sub

#End Region

#Region "Edit List Buttons"

    ''' <summary>
    ''' Equipment Edit Button
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub EquipmentEditBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        If EquipmentIDComboBox.SelectedIndex = -1 Or Me.EquipmentIDComboBox.SelectedIndex >= Equipmentcount Then
            Call NoRecordMessage()
        Else

            Dim MyID As Integer = GetCurrentEquipmentID()
            Me.EquipmentID = MyID
            Dim MyRow As MainDataset.EquipmentsRow
            MyRow = MyDataset.Equipments.FindByEquipmentID(MyID)

            Call EditRecordMessage()

            Dim frm As New EquipmentsDetail

            With frm

                .DataSource = .MyDataset
                .EquipmentID = MyID
                'reset to NOT Clone, in case clone had been run before
                .CloneCheckBox.Checked = False

            End With

            frm.ShowDialog()
            frm = Nothing

            Call LoadEquipmentsList()

        End If
    End Sub

    ''' <summary>
    ''' Emp Edit Button
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub EmpEditBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        If EmpIDComboBox.SelectedIndex = -1 Or Me.EmpIDComboBox.SelectedIndex >= Empcount Then
            Call NoRecordMessage()
        Else

            Dim MyID As Integer = GetCurrentEmpID()
            Me.EmployeeID = MyID
            Dim MyRow As MainDataset.EmployeeRow
            MyRow = MyDataset.Employee.FindByEmployeeID(MyID)

            Call EditRecordMessage()

            Dim frm As New EmployeeDialog

            With frm

                .DataSource = .MyDataset
                .EmployeeID = MyID
                'reset to NOT Clone, in case clone had been run before
                .CloneCheckBox.Checked = False

            End With

            frm.ShowDialog()
            frm = Nothing

            Call LoadEmpList()

        End If
    End Sub

#End Region

End Class