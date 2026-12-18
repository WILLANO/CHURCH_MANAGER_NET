Public Class DesignationsDetail

    Dim MyDesignationID As Integer

    Dim _employeeID As Integer

    ''' <summary>
    ''' DataSource property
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
    ''' ID property
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property DesignationID() As Integer

        Get
            Return MyDesignationID
        End Get

        Set(ByVal value As Integer)
            MyDesignationID = value
        End Set

    End Property

    ''' <summary>
    ''' ID Employee
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property EmployeeID() As Integer

        Get
            Return _employeeID
        End Get

        Set(ByVal value As Integer)
            _employeeID = value
        End Set

    End Property

    ''' <summary>
    ''' Form Load Procedure
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub DesignationssDetail_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        'Me.DepartmentsTableAdapter.Fill(Me.MyDataset.Departments)
        'Me.BranchesTableAdapter.Fill(Me.MyDataset.Branches)
        'Me.PayGradesTableAdapter.Fill(Me.MyDataset.PayGrades)
        'Me.TitleTableAdapter.Fill(Me.MyDataset.Title)
        'Me.EmployeeTableAdapter.Fill(Me.MyDataset.Employee)

        'Me.EmployeeBindingSource.Filter = "DesigID = " & MyDesignationID

        If DesignationID > 0 Then

            Me.DesignationsTableAdapter.Fill(Me.MyDataset.Designations)

            With DesignationsBindingSource

                .Filter = "DesignationID = " & MyDesignationID
                .ResetBindings(True)

            End With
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

    Private Sub SaveBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveBtn.Click

        Dim RowsAffected As Integer
        Dim DesignationsRow As MainDataset.DesignationsRow

        If MyDesignationID = 0 Then
            DesignationsRow = MyDataset.Designations.NewDesignationsRow

            With DesignationsRow

                .Desig = Me.DesigTextBox.Text

            End With

            Me.MyDataset.Designations.AddDesignationsRow(DesignationsRow)
            RowsAffected = Me.DesignationsTableAdapter.Update(Me.MyDataset.Designations)
        Else ' Edit begins Here
            DesignationsRow = MyDataset.Designations.FindByDesignationID(MyDesignationID)
            With DesignationsRow

                .BeginEdit()
                .Desig = Me.DesigTextBox.Text
                .EndEdit()

            End With
            RowsAffected = Me.DesignationsTableAdapter.Update(Me.MyDataset.Designations)
        End If
        If RowsAffected > 0 Then
            MainMDI.StatusLabel.Text = "Record succesfully Updated"
        Else
            MainMDI.StatusLabel.Text = "No record was updated"
        End If
        Call RefreshDesignationsList()
        Me.Close()

    End Sub

End Class