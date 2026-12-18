Public Class MinistryDialog

    Dim FrmShown As Boolean = False
    Dim FrmClosing As Boolean = False

    Private _myID As Integer

#Region "PropertySettings"

    Public Property DataSource() As MainDataSet
        Get
            Return MyDataSet
        End Get
        Set(ByVal value As MainDataSet)
            MyDataSet = value
        End Set
    End Property

    Public Property MyID() As Integer
        Get
            Return _myID
        End Get
        Set(ByVal value As Integer)
            _myID = value
        End Set

    End Property

    Dim _fromAnotherForm As String = ""
    Public Property FromAnotherForm() As String
        Get
            Return _fromAnotherForm
        End Get
        Set(ByVal value As String)
            _fromAnotherForm = value
        End Set
    End Property

#End Region

    Private Sub MinistryDialog_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed
        Call ListForms()
    End Sub

    Private Sub MinistryDialog_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        FrmClosing = True
    End Sub

    Private Sub MinistryDialog_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        If _myID > 0 Then
            Me.MinistryTableAdapter.Fill(Me.MyDataSet.Ministry)

            With MinistryBindingSource
                .DataSource = MyDataSet
                .DataMember = "Ministry"
                .Filter = "MinistryID = " & _myID
                .ResetBindings(True)
            End With

        End If

    End Sub

    Private Sub MinistryDialog_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown
        FrmShown = True
    End Sub


    Private Sub SaveButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveButton.Click

        Dim ReturnID As Integer = 0

        If Me.MinistryTextBox.Text = "" Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Specify Ministry"
            Me.MinistryTextBox.Focus()
            Exit Sub
        End If

        Dim MyRow As MainDataSet.MinistryRow
        Dim rowsAffected As Integer = 0
        Dim NewRec As Boolean = False

        If Me.CloneCheckBox.Checked Then _myID = 0

        If _myID = 0 Then
            NewRec = True
            MyRow = MyDataSet.Ministry.NewMinistryRow()
        Else
            ReturnID = _myID
            MyRow = MyDataSet.Ministry.FindByMinistryID(_myID)
        End If


        With MyRow

            If Not NewRec Then .BeginEdit()

            .Ministry = Me.MinistryTextBox.Text
            .Description = Me.DescriptionTextBox.Text
            .LastUpdated = Date.Now()

            If Not NewRec Then .EndEdit()

        End With

        If NewRec Then MyDataSet.Ministry.AddMinistryRow(MyRow)

        Try
            rowsAffected = Me.MinistryTableAdapter.Update(Me.MyDataSet.Ministry)
            If rowsAffected > 0 Then

                If NewRec Then ReturnID = GetMyTableNewID("MinistryID", "Ministry")

                MainMDI.StatusLabel.Text = "Record successfully updated."
            Else
                MainMDI.StatusLabel.Text = "Problem updating Record."
            End If
        Catch ex As Exception
            MessageBox.Show("Problem creating Ministry: " & ex.Message)
        End Try


        'If _fromAnotherForm = "CustomerDialog" Then
        '    CustomerDialog.ConversionStatusIDComboBox.Tag = ReturnID
        'End If

        Call RefreshMinistryList()
        Me.Close()

    End Sub

    Private Sub CancelBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CancelBtn.Click
        Me.Close()
    End Sub

    Private Sub MinistryTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MinistryTextBox.TextChanged
        MainMDI.StatusLabel.Text = "Ready"
    End Sub
End Class