Public Class Login

    ''' <summary>
    ''' Loads the form and Adds Handlers
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub Login_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        'Me.Label1.Text = My.Settings.SecretMessage
        Me.UserTableAdapter.Fill(Me.LoginDataSet.Users)
        Me.Text = My.Application.Info.Title & " Login"
        Me.Text = "ImaniFedha Church FMS Login"
        AddHandler UsernameTextBox.GotFocus, AddressOf CheckChange
        AddHandler PasswordTextBox.GotFocus, AddressOf CheckChange

        AddHandler UsernameTextBox.TextChanged, AddressOf CheckChange
        AddHandler PasswordTextBox.TextChanged, AddressOf CheckChange

        Me.UsernameTextBox.Text = myUser
        Me.PasswordTextBox.Text = myPass

        Me.UsernameCheckBox.Checked = SaveUser
        Me.PasswordCheckBox.Checked = SavePass

    End Sub

    ''' <summary>
    ''' Check if change has been made to Username/Password, Call Login Module
    ''' </summary>
    ''' <param name="Control"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub CheckChange(ByVal Control As Object, ByVal e As EventArgs)

        If String.IsNullOrEmpty(Me.UsernameTextBox.Text) Or String.IsNullOrEmpty(Me.PasswordTextBox.Text) Then
            Me.LoginButton.Enabled = False
            Me.PasswordCheckBox.Enabled = False
            Me.PasswordCheckBox.Checked = False
        Else
            Me.LoginButton.Enabled = True
            If Me.UsernameCheckBox.Checked = True Then
                Me.PasswordCheckBox.Enabled = True
            Else
                Me.PasswordCheckBox.Enabled = True
            End If
        End If

    End Sub

    ''' <summary>
    ''' Enables/Disables Save PasswordCheckBox
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub UsernameCheckBox_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UsernameCheckBox.CheckedChanged

        If Me.UsernameCheckBox.Checked Then
            SaveUser = True
            If String.IsNullOrEmpty(Me.PasswordTextBox.Text) Then
                Me.PasswordCheckBox.Enabled = False
                Me.PasswordCheckBox.Checked = False
            Else
                Me.PasswordCheckBox.Enabled = True
            End If
        Else
            SaveUser = False
            Me.PasswordCheckBox.Enabled = False
            Me.PasswordCheckBox.Checked = False
        End If

    End Sub

    ''' <summary>
    ''' Enable/Disables SavePass
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub PasswordCheckBox_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PasswordCheckBox.CheckedChanged

        If Me.PasswordCheckBox.Checked Then
            SavePass = True
        Else
            SavePass = False
        End If

    End Sub

    Private Sub LoginButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LoginButton.Click

    End Sub

End Class