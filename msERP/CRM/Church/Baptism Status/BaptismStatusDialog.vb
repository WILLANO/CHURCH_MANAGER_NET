Public Class BaptismStatusDialog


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

    Private Sub BaptismStatusDialog_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()

    End Sub

    Private Sub BaptismStatusDialog_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        If _myID > 0 Then
            Me.BaptismStatusTableAdapter.Fill(Me.MyDataSet.BaptismStatus)

            With BaptismStatusBindingSource
                .DataSource = MyDataSet
                .DataMember = "BaptismStatus"
                .Filter = "BaptismStatusID = " & _myID.ToString()
                .ResetBindings(True)
            End With

        End If

    End Sub

    Private Sub SaveButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveButton.Click

        Dim ReturnID As Integer = 0

        If Me.BaptismStatusTextBox.Text = "" Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Specify Baptism Status"
            Me.BaptismStatusTextBox.Focus()
            Exit Sub
        End If

        Dim MyRow As MainDataSet.BaptismStatusRow
        Dim rowsAffected As Integer = 0
        Dim NewRec As Boolean = False

        If Me.CloneCheckBox.Checked Then _myID = 0

        If _myID = 0 Then
            NewRec = True
            MyRow = MyDataSet.BaptismStatus.NewBaptismStatusRow()
        Else
            ReturnID = _myID
            MyRow = MyDataSet.BaptismStatus.FindByBaptismStatusID(_myID)
        End If


        With MyRow

            If Not NewRec Then .BeginEdit()

            .BaptismStatus = Me.BaptismStatusTextBox.Text
            .Description = Me.DescriptionTextBox.Text
            .LastUpdated = Date.Now()

            If Not NewRec Then .EndEdit()

        End With

        If NewRec Then MyDataSet.BaptismStatus.AddBaptismStatusRow(MyRow)

        Try
            rowsAffected = Me.BaptismStatusTableAdapter.Update(Me.MyDataSet)
            If rowsAffected > 0 Then

                If NewRec Then ReturnID = GetMyTableNewID("BaptismStatusID", "BaptismStatus")

                MainMDI.StatusLabel.Text = "Record successfully updated."
            Else
                MainMDI.StatusLabel.Text = "Problem updating Record."
            End If
        Catch ex As Exception
            MessageBox.Show("Problem creating Baptism Status: " & ex.Message)
        End Try


        'If _fromAnotherForm = "CustomerDialog" Then
        '    CustomerDialog.BaptismStatusIDComboBox.Tag = ReturnID
        'End If

        Call RefreshBaptismStatusList()
        Me.Close()

    End Sub

    Private Sub CancelBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CancelBtn.Click
        Me.Close()
    End Sub

    Private Sub BaptismStatusTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BaptismStatusTextBox.TextChanged
        MainMDI.StatusLabel.Text = "Ready"
    End Sub

End Class