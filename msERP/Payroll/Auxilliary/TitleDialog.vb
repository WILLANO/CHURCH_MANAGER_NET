Public Class TitleDialog

    Private _titleID As Integer

#Region "PropertySettings"

    Public Property DataSource() As MainDataSet
        Get
            Return MyDataSet
        End Get
        Set(ByVal value As MainDataSet)
            MyDataSet = value
        End Set
    End Property

    Public Property TitleID() As Integer
        Get
            Return _titleID
        End Get
        Set(ByVal value As Integer)
            _titleID = value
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

    Private Sub TitleDialog_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()

    End Sub

    Private Sub TitleDialog_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        If _titleID > 0 Then
            'tableadapter to refill the dialog fields
            Me.TitleTableAdapter.Fill(Me.MyDataSet.Title)

            With TitleBindingSource
                .DataSource = MyDataSet
                .DataMember = "Title"
                .Filter = "TitleID = " & _titleID.ToString()
                .ResetBindings(True)
            End With

        End If

    End Sub

    Private Sub SaveButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveButton.Click


        Dim ReturnID As Integer = 0

        If Me.TitleTextBox.Text = "" Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Specify Title"
            Me.TitleTextBox.Focus()
            Exit Sub
        End If

        Dim MyRow As MainDataSet.TitleRow
        Dim rowsAffected As Integer = 0
        Dim NewRec As Boolean = False

        If Me.CloneCheckBox.Checked Then _titleID = 0

        If _titleID = 0 Then
            NewRec = True
            MyRow = MyDataSet.Title.NewTitleRow()
        Else
            ReturnID = _titleID
            MyRow = MyDataSet.Title.FindByTitleID(_titleID)
        End If


        With MyRow

            If Not NewRec Then .BeginEdit()

            .Title = Me.TitleTextBox.Text
            .LastEdited = Date.Now()

            If Not NewRec Then .EndEdit()

        End With

        If NewRec Then MyDataSet.Title.AddTitleRow(MyRow)

        Try
            rowsAffected = Me.TitleTableAdapter.Update(Me.MyDataSet.Title)
            If rowsAffected > 0 Then
                If NewRec Then ReturnID = GetMyTableNewID("TitleID", "Title")
                Call AddSuccessMessage()
            Else
                Call ProblemMessage()
            End If
        Catch ex As Exception
            MessageBox.Show("Problem creating Title: " & ex.Message)
        End Try


        If _fromAnotherForm = "CustomerDialog" Then
            MemberDialog.TitleIDComboBox.Tag = ReturnID
        ElseIf _fromAnotherForm = "PastoralDialog" Then
            PastoralDialog.TitleIDComboBox.Tag = ReturnID
        End If

        Call RefreshTitleList()
        Me.Close()


    End Sub

    Private Sub CancelBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CancelBtn.Click
        Me.Close()
    End Sub

    Private Sub TitleTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TitleTextBox.TextChanged
        MainMDI.StatusLabel.Text = "Ready"
    End Sub

End Class