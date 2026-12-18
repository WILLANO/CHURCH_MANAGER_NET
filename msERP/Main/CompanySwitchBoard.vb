Public Class CompanySwitchBoard

    Dim Count As Integer = 0

    Private Sub CompanySwitchBoard_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        UserSwitched = False
        Me.CompanyInfoTableAdapter.Fill(Me.MyDataSet.CompanyInfo)
        Call LoadCompanyList()
        Me.StatusLabel.Text = "Ready"

    End Sub

    ''' <summary>
    ''' Read records from database, format them, and load into combobox
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub LoadCompanyList()

        Me.CompanyInfoTableAdapter.Fill(Me.MyDataSet.CompanyInfo)

        Dim item As ListItem 'this is a class file
        Count = 0
        Dim myRow As MainDataSet.CompanyInfoRow

        Try
            Me.CompanyInfoTableAdapter.Fill(Me.MyDataSet.CompanyInfo)

            Me.CompanyIDComboBox.Items.Clear()
            Me.CompanyIDComboBox.BeginUpdate()

            Dim selIndex As Integer = 0

            For Each myRow In Me.MyDataSet.CompanyInfo

                Count += 1
                item = New ListItem(myRow.CompanyName.Trim, myRow.CompanyID)
                Me.CompanyIDComboBox.Items.Add(item)

            Next

            Me.CompanyIDComboBox.Items.Add("   - - -   ")
            Me.CompanyIDComboBox.Items.Add("Add a new Company...")
            Me.CompanyIDComboBox.EndUpdate()

            Me.CompanyIDComboBox.SelectedIndex = -1
            Me.CompanyIDComboBox.Text = "-Select Company-"

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Load Company", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End Try

    End Sub

    ''' <summary>
    ''' Get the ID of the currently selected Item
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Private Function GetCurrentCompanyID() As Integer
        If Me.CompanyIDComboBox.SelectedIndex = -1 Then
            ' no Record exist!
            Return -1
        Else
            Return CType(CType(Me.CompanyIDComboBox.SelectedItem, ListItem).Value, Integer)
        End If

    End Function

    Private Sub CompanyIDComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CompanyIDComboBox.SelectedIndexChanged

        Me.CompanyInfoBindingSource.Filter = "CompanyID =" & 0

        If Me.CompanyIDComboBox.SelectedIndex = Count Then
            Me.CompanyIDComboBox.SelectedIndex = -1
            Me.CompanyIDComboBox.Text = "-Select Company-"

        ElseIf Me.CompanyIDComboBox.SelectedIndex = Count + 1 Then

            Call AddMessage()

            Dim frm As New CompanyInfoDialog

            With frm

                .DataSource = .MyDataSet
                .CompanyID = 0
                'reset to NOT Clone, in case clone had been run before
                .CloneCheckBox.Checked = False

            End With

            frm.ShowDialog()
            frm = Nothing

            Call LoadCompanyList()

            Dim myID As Integer = GetCurrentCompanyID()

            If myID > 0 Then
                Me.CompanyInfoBindingSource.Filter = "CompanyID =" & myID
            Else
                Me.CompanyInfoBindingSource.Filter = "CompanyID =" & 0
            End If

            Me.CompanyInfoTableAdapter.Fill(Me.MyDataSet.CompanyInfo)

        End If

    End Sub

    Private Sub OKButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OKButton.Click

        If Me.CompanyIDComboBox.SelectedIndex = -1 Then
            Me.StatusLabel.Text = "Select Company"
            System.Console.Beep()
            Exit Sub
        Else
            Dim MyID As Integer = GetCurrentCompanyID()
            MyCompanyID = MyID
            UserSwitched = True
            Me.Close()
        End If

    End Sub

    Private Sub CloseButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloseButton.Click

        UserSwitched = False
        Me.Close()

    End Sub

End Class