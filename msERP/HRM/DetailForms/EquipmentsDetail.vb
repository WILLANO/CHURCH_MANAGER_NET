Public Class EquipmentsDetail

#Region "Declarations"

    Dim MyEquipmentID As Integer

    Dim _employeeID As Integer
    Dim _branchID As Integer
    Dim _DepartmentsID As Integer

    Dim Employeecount As Integer
    Dim Branchcount As Integer
    Dim Departmentscount As Integer

    Dim ValEmployeeID As Integer
    Dim ValBranchID As Integer
    Dim ValDepartmentsID As Integer

#End Region

#Region "Property Settings"

    ''' <summary>
    ''' EquipmentID Property
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property EquipmentID() As Integer

        Get
            Return MyEquipmentID
        End Get

        Set(ByVal value As Integer)
            MyEquipmentID = value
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
    ''' Departments ID property
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property DepartmentsID() As Integer
        Get
            Return _DepartmentsID

        End Get

        Set(ByVal value As Integer)

            _DepartmentsID = value

        End Set
    End Property

#End Region

    ''' <summary>
    ''' Equipments Detail Disposed
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub EquipmentsDetail_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()

    End Sub

    ''' <summary>
    ''' Form Load Procedure
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub EquipmentsDetail_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.DepartmentsTableAdapter.Fill(Me.MyDataset.Department)

        If EquipmentID > 0 Then

            Me.EquipmentsTableAdapter.Fill(Me.MyDataset.Equipments)

            With EquipmentsBindingSource
                .Filter = "EquipmentID = " & MyEquipmentID
                .ResetBindings(True)
            End With
        Else

            Me.DeptIDComboBox.SelectedIndex = -1
            Me.DeptIDComboBox.Text = "-Select-"
        End If

        Call LoadDepartmentsList()

    End Sub

    ''' <summary>
    '''Get Current IDs
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub GetCurrentIDs()

        If Me.DeptIDComboBox.SelectedIndex > -1 And Me.DeptIDComboBox.SelectedIndex < Departmentscount Then
            ValDepartmentsID = GetCurrentDepartmentsID()
        End If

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

#Region "Get Currently Selected IDs"

    ''' <summary>
    ''' Get Current Departments ID
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Private Function GetCurrentDepartmentsID() As Integer

        If Me.DeptIDComboBox.SelectedIndex = -1 Then
            ' no account exist!
            Return -1
        Else
            Return CType(CType(Me.DeptIDComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function

#End Region

#Region "Combobox"

    ''' <summary>
    ''' Departments Combobox
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub DeptIDComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DeptIDComboBox.SelectedIndexChanged

        Me.DeptIDComboBox.ForeColor = Color.Black
        MainMDI.StatusLabel.Text = "Ready"

        If Me.DeptIDComboBox.SelectedIndex = Departmentscount Then
            Me.DeptIDComboBox.SelectedIndex = -1
            Me.DeptIDComboBox.Text = "-Select Departments-"
            Exit Sub

        ElseIf Me.DeptIDComboBox.SelectedIndex = Departmentscount + 1 Then

            Call AddMessage()

            Dim frm As New DepartmentDialog

            With frm

                .DataSource = .MyDataset
                .DepartID = 0
                'reset to NOT Clone, in case clone had been run before
                .CloneCheckBox.Checked = False

            End With

            frm.ShowDialog()
            frm = Nothing

            Call LoadDepartmentsList()
        End If
    End Sub

#End Region

#Region "List Load Procedures"

    ''' <summary>
    ''' Load Departments List
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub LoadDepartmentsList()

        Me.DepartmentsTableAdapter.Fill(Me.MyDataset.Department)

        Dim item As ListItem 'this is a class file
        Departmentscount = 0
        Dim myRow As MainDataSet.DepartmentRow

        Try
            ' due to foreign key constraints, must first need to clear up related tables
            Me.DepartmentsTableAdapter.Fill(Me.MyDataset.Department)

            Me.DeptIDComboBox.Items.Clear()
            Me.DeptIDComboBox.BeginUpdate()

            Dim selIndex As Integer = 0

            For Each myRow In Me.MyDataset.Department

                ' we want to display both the shortname and 
                ' the longname as a single item
                If myRow.Department.Trim.Length > 0 Then

                    ' Add item to combobox
                    item = New ListItem(myRow.Department.Trim, myRow.DepartID)
                    Departmentscount += 1

                    If myRow.DepartID = _DepartmentsID Then
                        selIndex = Departmentscount
                    End If
                    Me.DeptIDComboBox.Items.Add(item)
                End If

            Next

            Me.DeptIDComboBox.Items.Add("   - - -   ")
            Me.DeptIDComboBox.Items.Add("Add Departments...")
            Me.DeptIDComboBox.EndUpdate()

            If _DepartmentsID > 0 Then
                Me.DeptIDComboBox.SelectedIndex = selIndex - 1

            Else
                Me.DeptIDComboBox.SelectedIndex = -1
                Me.DeptIDComboBox.Text = "-Select Departments-"

            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load Departments", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End Try

    End Sub

#End Region

#Region "List Edit Buttons"

    ''' <summary>
    ''' Edit Departments List Button
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub DeptEditBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DeptEditBtn.Click

        If DeptIDComboBox.SelectedIndex = -1 Or Me.DeptIDComboBox.SelectedIndex >= Departmentscount Then
            Call NoRecordMessage()
        Else

            Dim MyID As Integer = GetCurrentDepartmentsID()
            Me.DepartmentsID = MyID
            Dim MyRow As MainDataSet.DepartmentRow
            MyRow = MyDataset.Department.FindByDepartID(MyID)

            Call EditRecordMessage()

            Dim frm As New DepartmentDialog

            With frm

                .DataSource = .MyDataset
                .DepartID = MyID
                'reset to NOT Clone, in case clone had been run before
                .CloneCheckBox.Checked = False
                ' .EmployeeDataGridView.Visible = False


            End With

            frm.ShowDialog()
            frm = Nothing

            Call LoadDepartmentsList()

        End If

    End Sub

#End Region

    ''' <summary>
    ''' Save Button
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub SaveBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveBtn.Click

        Call GetCurrentIDs()

        Dim RowsAffected As Integer
        Dim EquipmentsRow As MainDataset.EquipmentsRow

        If CloneCheckBox.Checked = True Then
            MyEquipmentID = 0
        End If

        If MyEquipmentID = 0 Then

            EquipmentsRow = MyDataset.Equipments.NewEquipmentsRow

            With EquipmentsRow

                .Equipment = Me.EquipmentTextBox.Text
                .Model = Me.ModelTextBox.Text
                .SerialNo = Me.SerialNoTextBox.Text
                .DeptID = ValDepartmentsID
                .DateAquired = Me.DateAquiredDateTimePicker.Text
                .Description = Me.DescriptionTextBox.Text
                .LastUpdated = Date.Now


            End With

            Me.MyDataset.Equipments.AddEquipmentsRow(EquipmentsRow)
            RowsAffected = Me.EquipmentsTableAdapter.Update(Me.MyDataset.Equipments)

        Else ' Edit egins Here
            EquipmentsRow = MyDataset.Equipments.FindByEquipmentID(MyEquipmentID)

            With EquipmentsRow

                .BeginEdit()

                .Equipment = Me.EquipmentTextBox.Text
                .Model = Me.ModelTextBox.Text
                .SerialNo = Me.SerialNoTextBox.Text
                .DeptID = ValDepartmentsID
                .DateAquired = Me.DateAquiredDateTimePicker.Text
                .Description = Me.DescriptionTextBox.Text
                .LastUpdated = Date.Now

                .EndEdit()

            End With

            RowsAffected = Me.EquipmentsTableAdapter.Update(Me.MyDataset.Equipments)

        End If

        If RowsAffected > 0 Then
            MainMDI.StatusLabel.Text = "Record succesfully Updated"
        Else
            MainMDI.StatusLabel.Text = "No record was updated"
        End If

        Call RefreshEquipmentsList()

        Me.Close()
    End Sub

End Class