Public Class UsersList

    Dim dUserID As Integer = 0
    Dim dEmpID As Integer = 0
    Dim dRoleID As Integer = 0

    Private Sub UsersList_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub UsersList_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        'If SetUserAtStart = True And Me.UsersDataGridView.RowCount = 0 Then 'No users set yet
        '    userSet = False
        'Else
        '    SetUserAtStart = False
        '    userSet = True
        '    MainMDI.SwitchUserToolStripMenuItem.Enabled = True
        'End If

    End Sub

    Private Sub UsersList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)
        Me.DepartmentTableAdapter.Fill(Me.MyDataSet.Department)
        Me.GroupTableAdapter.Fill(Me.MyDataSet.Group)
        Me.ProjectsTableAdapter.Fill(Me.MyDataSet.Projects)

        dUserID = Me.UsersDataGridUsersID.DisplayIndex
        dRoleID = Me.UsersDataGridRoleID.DisplayIndex

        Me.RoleTableAdapter.Fill(Me.MyDataSet.Role)
        Me.UsersTableAdapter.Fill(Me.MyDataSet.Users)

        Select Case CoProductID
            Case 2 'Grants
                If LoginGroupID = 2 Or LoginGroupID = 4 Then
                    Me.EditButton.Enabled = True
                    Me.CloneButton.Enabled = True
                    Me.DeleteButton.Enabled = True
                    Me.AddButton.Enabled = True
                Else
                    Me.EditButton.Enabled = False
                    Me.CloneButton.Enabled = False
                    Me.DeleteButton.Enabled = False
                    Me.AddButton.Enabled = False

                End If

            Case Else 'Other Products
                Me.EditButton.Enabled = True
                Me.CloneButton.Enabled = True
                Me.DeleteButton.Enabled = True
                Me.AddButton.Enabled = True

        End Select

    End Sub

    Private Sub AddButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddButton.Click

        Call AddUser()
        Call RefreshUserList()

        'If SetUserAtStart = True Then

        '    Dim frm As New UsersDialog
        '    With frm
        '        .DataSource = .MyDataSet
        '        .UserID = 0
        '        .RoleIDComboBox.Enabled = False
        '        'reset to NOT Clone, in case clone had been run before
        '        .CloneCheckBox.Checked = False
        '    End With
        '    frm.ShowDialog()
        '    frm = Nothing

        '    Call RefreshUserList()

        'Else
        '    Call AddUser()
        '    Call RefreshUserList()
        'End If

    End Sub

    Private Sub EditButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditButton.Click

        If Me.UsersDataGridView.RowCount = 0 Then
            NoRecordMessage()
        Else

            ' Dim ks As Integer = UpdateFieldVal("Users", "RoleID", 1, "EmployeeID = 20")
            Dim MyID As Integer = Me.UsersDataGridView.CurrentRow.Cells(dUserID).Value
            Dim MyRoleID As Integer = Me.UsersDataGridView.CurrentRow.Cells(dRoleID).Value
            Dim EmplID As Integer = Me.UsersDataGridView.CurrentRow.Cells(Me.dgvEmployeeID.DisplayIndex).Value

            Call EditUser(MyID, EmplID)
            Call RefreshUserList()

            'If SetUserAtStart = True Then

            '    Dim frm As New UsersDialog
            '    With frm
            '        .DataSource = .MyDataSet
            '        .UserID = MyID
            '        .RoleIDComboBox.Enabled = False
            '        'reset to NOT Clone, in case clone had been run before
            '        .CloneCheckBox.Checked = False
            '    End With
            '    frm.ShowDialog()
            '    frm = Nothing

            '    Call RefreshUserList()

            'Else

            '    Call EditUser(MyID)
            '    Call RefreshUserList()

            'End If

        End If

    End Sub

    Private Sub CloneButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloneButton.Click

        If Me.UsersDataGridView.RowCount = 0 Then
            NoRecordMessage()
        Else

            Dim MyID As Integer = Me.UsersDataGridView.CurrentRow.Cells(dUserID).Value
            Dim MyRoleID As Integer = Me.UsersDataGridView.CurrentRow.Cells(dRoleID).Value

            Call CloneUser(MyID)
            Call RefreshUserList()

            'If SetUserAtStart = True Then

            '    Dim frm As New UsersDialog
            '    With frm
            '        .DataSource = .MyDataSet
            '        .UserID = MyID
            '        'reset to NOT Clone, in case clone had been run before
            '        .CloneCheckBox.Checked = True
            '    End With
            '    frm.ShowDialog()
            '    frm = Nothing

            '    Call RefreshUserList()

            'Else

            '    Call CloneUser(MyID)
            '    Call RefreshUserList()

            'End If

        End If

    End Sub

    Private Sub DeleteButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DeleteButton.Click

        If Me.UsersDataGridView.RowCount = 0 Then
            NoRecordMessage()
        Else

            Dim MyID As Integer = Me.UsersDataGridView.CurrentRow.Cells(0).Value
            If MyID = LoginStaffID Then
                System.Console.Beep()
                MainMDI.StatusLabel.Text = "The system does not allow users to Delete their own User Account!"
            Else
                Call DeleteUser(MyID)
                Call RefreshUserList()
            End If

        End If

    End Sub

    Private Sub UsersDataGridView_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles UsersDataGridView.CellDoubleClick

        If Me.UsersDataGridView.RowCount = 0 Then
            NoRecordMessage()
        Else

            Dim MyID As Integer = Me.UsersDataGridView.CurrentRow.Cells(dUserID).Value
            Dim MyRoleID As Integer = Me.UsersDataGridView.CurrentRow.Cells(dRoleID).Value
            Dim myEmplID As Integer = Me.UsersDataGridView.CurrentRow.Cells(dRoleID).Value
            If SetUserAtStart = True Then

                Dim frm As New UsersDialog
                With frm
                    .DataSource = .MyDataSet
                    .UserID = MyID
                    'reset to NOT Clone, in case clone had been run before
                    .CloneCheckBox.Checked = False
                End With
                frm.ShowDialog()
                frm = Nothing

                Call RefreshUserList()

            Else

                Select Case CoProductID

                    Case 2 'Grants
                        If LoginGroupID = 2 Then
                            Call EditUser(MyID, myEmplID)
                            Call RefreshUserList()
                        End If

                    Case Else 'Other Products
                        Call EditUser(MyID, myEmplID)
                        Call RefreshUserList()

                End Select
            End If

        End If

    End Sub

    Private Sub UsersDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles UsersDataGridView.CellContentClick

    End Sub

    Private Sub UsersDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles UsersDataGridView.DataError
        MainMDI.StatusLabel.Text = "Ready..."
    End Sub

End Class