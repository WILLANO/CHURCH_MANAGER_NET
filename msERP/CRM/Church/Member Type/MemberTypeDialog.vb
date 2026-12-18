Public Class MemberTypeDialog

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

    Private Sub MemberTypeDialog_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()

    End Sub

    Private Sub MemberTypeDialog_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load


        If _myID > 0 Then
            Me.MemberTypeTableAdapter.Fill(Me.MyDataSet.MemberType)

            With MemberTypeBindingSource
                .DataSource = MyDataSet
                .DataMember = "MemberType"
                .Filter = "MemberTypeID = " & _myID.ToString()
                .ResetBindings(True)
            End With

        End If

    End Sub


    Private Sub SaveButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveButton.Click

        Dim ReturnID As Integer = 0

        If Me.MemberTypeTextBox.Text = "" Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Specify Member Type"
            Me.MemberTypeTextBox.Focus()
            Exit Sub
        End If

        Dim MyRow As MainDataSet.MemberTypeRow
        Dim rowsAffected As Integer = 0
        Dim NewRec As Boolean = False

        If Me.CloneCheckBox.Checked Then _myID = 0

        If _myID = 0 Then
            NewRec = True
            MyRow = MyDataSet.MemberType.NewMemberTypeRow()
        Else
            ReturnID = _myID
            MyRow = MyDataSet.MemberType.FindByMemberTypeID(_myID)
        End If


        With MyRow

            If Not NewRec Then .BeginEdit()

            .MemberType = Me.MemberTypeTextBox.Text
            .Description = Me.DescriptionTextBox.Text
            .LastUpdated = Date.Now()

            If Not NewRec Then .EndEdit()

        End With

        If NewRec Then MyDataSet.MemberType.AddMemberTypeRow(MyRow)

        Try
            rowsAffected = Me.MemberTypeTableAdapter.Update(Me.MyDataSet)
            If rowsAffected > 0 Then

                If NewRec Then ReturnID = GetMyTableNewID("MemberTypeID", "MemberType")
                MainMDI.StatusLabel.Text = "Record successfully updated."
            Else
                MainMDI.StatusLabel.Text = "Problem updating Record."
            End If
        Catch ex As Exception
            MessageBox.Show("Problem creating Member Type: " & ex.Message)
        End Try


        If _fromAnotherForm = "CustomerDialog" Then
            MemberDialog.MemberTypeIDComboBox.Tag = ReturnID
        End If

        Call RefreshMemberTypeList()
        Me.Close()

    End Sub

    Private Sub CancelBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CancelBtn.Click
        Me.Close()
    End Sub

    Private Sub MemberTypeTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MemberTypeTextBox.TextChanged
        MainMDI.StatusLabel.Text = "Ready"
    End Sub

End Class