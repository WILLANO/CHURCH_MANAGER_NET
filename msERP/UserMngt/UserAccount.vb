Public Class UserAccount

    Private Sub UserAccount_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load


        Me.AcceptButton = Nothing

        Me.UsersTableAdapter.Fill(Me.MyDataSet.Users)

        Me.TaskPanel.Visible = True
        Me.PasswordPanel.Visible = False
        Me.UserNamePanel.Visible = False

        If UsrPasswd = "" Then
            Me.PasswordLinkLabel.Text = "Create a password"
        Else
            Me.PasswordLinkLabel.Text = "Change my password"
        End If

        Me.TaskPanel.Dock = DockStyle.Fill
        Me.PasswordPanel.Dock = DockStyle.Fill
        Me.UserNamePanel.Dock = DockStyle.Fill

        Me.Size = New Size(450, 330)

    End Sub

    Private Sub PasswordLinkLabel_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles PasswordLinkLabel.LinkClicked

        Me.AcceptButton = Me.PasswordButton

        Me.TaskPanel.Visible = False
        Me.PasswordPanel.Visible = True
        Me.UserNamePanel.Visible = False
        Me.CurrentPasswordTextBox.Text = ""
        Me.NewPasswordTextBox.Text = ""
        Me.ConfirmNewPasswordTextBox.Text = ""

        If UsrPasswd = "" Then

            Me.CurrPassLabel.Visible = False
            Me.CurrentPasswordTextBox.Visible = False

            Me.NewPassLabel.Location = New Point(35, 72)
            Me.NewPasswordTextBox.Location = New Point(38, 88)
            Me.ConfirmNewPassLabel.Location = New Point(35, 129)
            Me.ConfirmNewPasswordTextBox.Location = New Point(38, 145)

            Me.NewPasswordTextBox.Focus()

        Else

            Me.NewPassLabel.Location = New Point(35, 129)
            Me.NewPasswordTextBox.Location = New Point(38, 145)
            Me.ConfirmNewPassLabel.Location = New Point(35, 182)
            Me.ConfirmNewPasswordTextBox.Location = New Point(38, 198)

            Me.CurrPassLabel.Visible = True
            Me.CurrentPasswordTextBox.Visible = True

            Me.CurrentPasswordTextBox.Focus()

        End If

    End Sub

    Private Sub UserNameLinkLabel_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles UserNameLinkLabel.LinkClicked

        Me.AcceptButton = Me.UsernameButton

        Me.TaskPanel.Visible = False
        Me.PasswordPanel.Visible = False
        Me.UserNamePanel.Visible = True
        Me.CurrentUsernameTextBox.Text = UsrName
        Me.NewUsernameTextBox.Text = ""
        Me.NewUsernameTextBox.Focus()

    End Sub

#Region "Password"

    Private Sub PasswordButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PasswordButton.Click

        Dim UsersRow As MainDataSet.UsersRow

        If Me.CurrentPasswordTextBox.Visible = True And Me.CurrentPasswordTextBox.Text <> UsrPasswd Then
            Me.CurrentPasswordTextBox.Text = ""
            Me.NewPasswordTextBox.Text = ""
            Me.ConfirmNewPasswordTextBox.Text = ""
            MessageBox.Show("Incorrect password. Please retype your current password", "User Account")

        ElseIf Me.NewPasswordTextBox.Text <> Me.ConfirmNewPasswordTextBox.Text Then
            Me.NewPasswordTextBox.Text = ""
            Me.ConfirmNewPasswordTextBox.Text = ""
            MessageBox.Show("The passwords you typed do not match. Please retype the password in both boxes", "User Account")

        Else


            'Update changes
            Try

                UsersRow = MyDataSet.Users.FindByUsersID(LoggedID)
                With UsersRow
                    .BeginEdit()
                    .Password = Me.NewPasswordTextBox.Text
                    .EndEdit()
                End With
                Me.UsersTableAdapter.Update(Me.MyDataSet)
                UsrPasswd = Me.NewPasswordTextBox.Text

            Catch ex As Exception
                MessageBox.Show("Problem creating password: " & ex.Message)
            End Try

            If UsrPasswd = "" Then
                Me.PasswordLinkLabel.Text = "Create a password"
            Else
                Me.PasswordLinkLabel.Text = "Change my password"
            End If

            Me.TaskPanel.Visible = True
            Me.PasswordPanel.Visible = False
            Me.UserNamePanel.Visible = False

        End If

    End Sub

    Private Sub PassCancelButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PassCancelButton.Click

        Me.AcceptButton = Nothing

        Me.TaskPanel.Visible = True
        Me.PasswordPanel.Visible = False
        Me.UserNamePanel.Visible = False

    End Sub

#End Region

#Region "User Name"

    Private Sub UsernameButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UsernameButton.Click

        Dim UsersRow As MainDataSet.UsersRow

        If Me.CurrentUsernameTextBox.Text <> UsrName Then
            Me.CurrentUsernameTextBox.Text = ""
            MessageBox.Show("Incorrect user name. Please retype your current user name", "User Account")

        ElseIf Me.NewUsernameTextBox.Text = "" Then
            Me.NewUsernameTextBox.Text = ""
            MessageBox.Show("Invalid user name. Please retype new user name", "User Account")

        Else

            'Update changes
            Try

                UsersRow = MyDataSet.Users.FindByUsersID(LoggedID)
                With UsersRow
                    .BeginEdit()
                    .Username = Me.NewUsernameTextBox.Text
                    .EndEdit()
                End With
                Me.UsersTableAdapter.Update(Me.MyDataSet)
                UsrName = Me.NewUsernameTextBox.Text

            Catch ex As Exception
                MessageBox.Show("Problem creating user name: " & ex.Message)
            End Try

            Me.TaskPanel.Visible = True
            Me.PasswordPanel.Visible = False
            Me.UserNamePanel.Visible = False

        End If

    End Sub

    Private Sub UserCancelButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UserCancelButton.Click

        Me.AcceptButton = Nothing

        Me.TaskPanel.Visible = True
        Me.PasswordPanel.Visible = False
        Me.UserNamePanel.Visible = False

    End Sub

#End Region

End Class