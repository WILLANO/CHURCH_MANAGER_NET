Public Class ChargePerDialog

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

    Private Sub ChargePerDialog_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()

    End Sub

    Private Sub ChargePerDialog_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

    End Sub

    Private Sub ChargePerDialog_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        If _myID > 0 Then
            Me.ChargePerTableAdapter.Fill(Me.MyDataSet.ChargePer)

            With ChargePerBindingSource
                .DataSource = MyDataSet
                .DataMember = "ChargePer"
                .Filter = "ChargePerID = " & _myID.ToString()
                .ResetBindings(True)
            End With

        End If

    End Sub

    Private Sub ChargePerDialog_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown

    End Sub

    Private Sub SaveButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveButton.Click

        Dim ReturnID As Integer = 0

        If Me.ChargePerTextBox.Text = "" Then
            System.Console.Beep()
            MainMDI.StatusLabel.Text = "Specify Charge Per"
            Me.ChargePerTextBox.Focus()
            Exit Sub
        End If

        Dim MyRow As MainDataSet.ChargePerRow
        Dim rowsAffected As Integer = 0
        Dim NewRec As Boolean = False

        If Me.CloneCheckBox.Checked Then _myID = 0

        If _myID = 0 Then
            NewRec = True
            MyRow = MyDataSet.ChargePer.NewChargePerRow()
        Else
            ReturnID = _myID
            MyRow = MyDataSet.ChargePer.FindByChargePerID(_myID)
        End If


        With MyRow

            If Not NewRec Then .BeginEdit()

            .ChargePer = Me.ChargePerTextBox.Text
            .Description = Me.DescriptionTextBox.Text
            .LastUpdated = Date.Now()

            If Not NewRec Then .EndEdit()

        End With

        If NewRec Then MyDataSet.ChargePer.AddChargePerRow(MyRow)

        Try
            rowsAffected = Me.ChargePerTableAdapter.Update(Me.MyDataSet.ChargePer)
            If rowsAffected > 0 Then

                If NewRec Then ReturnID = GetMyTableNewID("ChargePerID", "ChargePer")
                MainMDI.StatusLabel.Text = "Record successfully updated."
            Else
                MainMDI.StatusLabel.Text = "Problem updating Record."
            End If
        Catch ex As Exception
            MessageBox.Show("Problem creating Charge Per: " & ex.Message)
        End Try


        If _fromAnotherForm = "ActivityDialog" Then
            ActivityDialog.ChargedPerComboBox.Tag = ReturnID
        End If

        Call RefreshChargePerList()
        Me.Close()

    End Sub

    Private Sub CancelBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CancelBtn.Click
        Me.Close()
    End Sub

    Private Sub ChargePerTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ChargePerTextBox.TextChanged
        MainMDI.StatusLabel.Text = "Ready"
    End Sub

End Class