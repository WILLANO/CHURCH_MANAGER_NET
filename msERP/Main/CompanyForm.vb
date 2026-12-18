Public Class CompanyForm

    Private Sub CompanyForm_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()

    End Sub

    Private Sub CompanyForm_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub


    Private Sub CompanyInfoButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CompanyInfoButton.Click

        Call UpdateCompanyInfo(1)

    End Sub

    Private Sub ChartOfAccountsButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ChartOfAccountsButton.Click

        AccountsList.Close()

        With AccountsList

            .AccountsBindingSource.RemoveFilter()
            .Text = "   Chart of Accounts"

        End With

        Call OpenChildForm(AccountsList)

    End Sub

    Private Sub ItemsButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ItemsButton.Click

        ItemsList.Close()
        Call OpenChildForm(ItemsList)

    End Sub

    Private Sub ClassOfTransactionsButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ClassOfTransactionsButton.Click

        ClassOfTransList.Close()
        Call OpenChildForm(ClassOfTransList)

    End Sub

    Private Sub TitleButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TitleButton.Click

        TitleList.Close()
        Call OpenChildForm(TitleList)

    End Sub

    Private Sub CapitalisationButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CapitalisationButton.Click

        MainMDI.StatusLabel.Text = "Capitalisations ... "

        'Assign Values
        _TableID = 0
        _TransType = 16 'Capitalisation
        _JCrDrID = 1 'Debit
        _JDCrDrID = 2 'Credit
        _Posting = True 'Account Posting
        _ClosedFY = False 'Closed FY
        Journ = "Capitalisation"
        JournNoGen = "Cap "

        JournalList.Close()

        With JournalList

            .JournalBindingSource.Filter = "TransTypeID = 16"
            .Text = "   Capitalisations"
            .JournalDataGridTableID.Visible = False

        End With

        Call OpenChildForm(JournalList)

    End Sub

    Private Sub DepreciationButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DepreciationButton.Click

        MainMDI.StatusLabel.Text = "Depreciations ... "

        'Assign Values
        _TableID = 0
        _TransType = 17 'Amortisation
        _JCrDrID = 2 'Credit
        _JDCrDrID = 1 'Debit
        _Posting = True 'Account Posting
        _ClosedFY = False 'Closed FY
        Journ = "Amortisation"
        JournNoGen = "Am "

        JournalList.Close()

        With JournalList

            .JournalBindingSource.Filter = "TransTypeID = 17"
            .Text = "   Depreciations"
            .JournalDataGridTableID.Visible = False

        End With

        Call OpenChildForm(JournalList)

    End Sub

    Private Sub SetupUsersButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SetupUsersButton.Click

        UsersList.Close()
        Call OpenChildForm(UsersList)

    End Sub

End Class