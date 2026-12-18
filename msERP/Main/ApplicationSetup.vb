Public Class ApplicationSetup

    Private Sub ApplicationSetup_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        If appSet = False Then
            Global.System.Windows.Forms.Application.Exit()
        End If
    End Sub

    Private Sub ApplicationSetup_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub

    Private Sub OKButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OKButton.Click

        If Me.AccountsCheckBox.Checked = False And Me.PayrollCheckBox.Checked = False And
            Me.InventoryCheckBox.Checked = False And Me.HRCheckBox.Checked = False And
            Me.CRMCheckBox.Checked = False Then
            MessageBox.Show("You must select atleast one option", "Application Setup", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
        Else
            With My.Settings

                .appAccounts = Me.AccountsCheckBox.Checked
                .appPayroll = Me.PayrollCheckBox.Checked
                .appInventory = Me.InventoryCheckBox.Checked
                .appHR = Me.HRCheckBox.Checked
                .appCRM = Me.CRMCheckBox.Checked
                .appSet = True
                appSet = True
                .Save()
                Me.Close()

            End With

        End If

    End Sub

End Class