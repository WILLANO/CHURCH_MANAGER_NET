
Public Class CountryDialog

    Private _countryID As Integer

#Region "PropertySettings"

    Public Property DataSource() As MainDataSet
        Get
            Return MyDataSet
        End Get
        Set(ByVal value As MainDataSet)
            MyDataSet = value
        End Set
    End Property

    Public Property CountryID() As Integer
        Get
            Return _countryID
        End Get
        Set(ByVal value As Integer)
            _countryID = value
        End Set

    End Property

#End Region

    Private Sub CountryDialog_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()

    End Sub

    Private Sub CountryDialog_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        If _countryID > 0 Then
            'tableadapter to refill the dialog fields
            Me.CountryTableAdapter.Fill(Me.MyDataSet.Country)

            With Me.CountryBindingSource
                .DataSource = MyDataSet
                .DataMember = "Country"
                .Filter = "CountryID = " & _countryID.ToString()
                .ResetBindings(True)
            End With

        End If

        'set SaveButton's 'DialogResult' property to 'OK'; and CancelBtn to 'Cancel'
        SaveButton.DialogResult = Windows.Forms.DialogResult.OK
        CancelBtn.DialogResult = Windows.Forms.DialogResult.Cancel

    End Sub

    Private Sub SaveButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveButton.Click

        If Me.CountryTextBox.Text = "" Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Specify Country Name"
            Me.CountryTextBox.Focus()
            Exit Sub
        End If

        Dim CountryRow As MainDataSet.CountryRow

        'check if it is clone
        If Me.CloneCheckBox.Checked = True Then 'this is a clone
            _countryID = 0
        End If

        'check if it is a new record or edit
        If _countryID = 0 Then 'new record
            CountryRow = MyDataSet.Country.NewCountryRow()

            With CountryRow

                .Country = Me.CountryTextBox.Text
                .LastUpdated = Date.Now()

            End With

            MyDataSet.Country.AddCountryRow(CountryRow)

        Else

            'possible errors: table primary key not set; form's dataset not renamed
            CountryRow = MyDataSet.Country.FindByCountryID(_countryID)

            With CountryRow

                .BeginEdit()

                .Country = Me.CountryTextBox.Text
                .LastUpdated = Date.Now()

                .EndEdit()

            End With

        End If

        Me.Close()

    End Sub

    Private Sub CancelBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CancelBtn.Click

        Me.Close()

    End Sub

    Private Sub CountryTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CountryTextBox.TextChanged
        MainMDI.StatusLabel.Text = "Ready"
    End Sub
End Class