Public Class ConversionStatusDialog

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

    Private Sub ConversionStatusDialog_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()

    End Sub

    Private Sub ConversionStatusDialog_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load


        If _myID > 0 Then
            Me.ConversionStatusTableAdapter.Fill(Me.MyDataSet.ConversionStatus)

            With ConversionStatusBindingSource
                .DataSource = MyDataSet
                .DataMember = "ConversionStatus"
                .Filter = "ConversionStatusID = " & _myID.ToString()
                .ResetBindings(True)
            End With

        End If

    End Sub


    Private Sub SaveButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveButton.Click

        Dim ReturnID As Integer = 0

        If Me.ConversionStatusTextBox.Text = "" Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Specify Conversion Status"
            Me.ConversionStatusTextBox.Focus()
            Exit Sub
        End If

        Dim MyRow As MainDataSet.ConversionStatusRow
        Dim rowsAffected As Integer = 0
        Dim NewRec As Boolean = False

        If Me.CloneCheckBox.Checked Then _myID = 0

        If _myID = 0 Then
            NewRec = True
            MyRow = MyDataSet.ConversionStatus.NewConversionStatusRow()
        Else
            ReturnID = _myID
            MyRow = MyDataSet.ConversionStatus.FindByConversionStatusID(_myID)
        End If


        With MyRow

            If Not NewRec Then .BeginEdit()

            .ConversionStatus = Me.ConversionStatusTextBox.Text
            .Description = Me.DescriptionTextBox.Text
            .LastUpdated = Date.Now()

            If Not NewRec Then .EndEdit()

        End With

        If NewRec Then MyDataSet.ConversionStatus.AddConversionStatusRow(MyRow)

        Try
            rowsAffected = Me.ConversionStatusTableAdapter.Update(Me.MyDataSet)
            If rowsAffected > 0 Then

                If NewRec Then ReturnID = GetMyTableNewID("ConversionStatusID", "ConversionStatus")
                MainMDI.StatusLabel.Text = "Record successfully updated."
            Else
                MainMDI.StatusLabel.Text = "Problem updating Record."
            End If
        Catch ex As Exception
            MessageBox.Show("Problem creating Conversion Status: " & ex.Message)
        End Try


        'If _fromAnotherForm = "CustomerDialog" Then
        '    CustomerDialog.ConversionStatusIDComboBox.Tag = ReturnID
        'End If

        Call RefreshConversionStatusList()
        Me.Close()

    End Sub

    Private Sub CancelBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CancelBtn.Click
        Me.Close()
    End Sub

    Private Sub ConversionStatusTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ConversionStatusTextBox.TextChanged
        MainMDI.StatusLabel.Text = "Ready"
    End Sub

End Class