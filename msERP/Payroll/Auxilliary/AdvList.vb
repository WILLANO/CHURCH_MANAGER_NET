Public Class AdvList

    Private _adv As Double

    Private _employeeID As Integer

#Region "PropertySettings"

    Public Property EmployeeID() As Integer
        Get
            Return _employeeID
        End Get
        Set(ByVal value As Integer)
            _employeeID = value
        End Set

    End Property

#End Region

    Public Property AdvCalc() As Double
        Get
            Return _adv
        End Get
        Set(ByVal value As Double)
            _adv = value
        End Set
    End Property

    Private Sub AdvList_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready"


    End Sub

    Private Sub AdvList_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        Dim rowIndex As Integer = 0
        Dim totalRows As Integer = Me.AdvancesDataGridView.Rows.Count
        Dim added As Integer = 0

        If Me.AdvancesDataGridView.Rows.Count > 0 Then

            Do While rowIndex < totalRows

                added += Me.AdvancesDataGridView(5, rowIndex).Value

                rowIndex += 1

            Loop

        End If

        _adv = added

    End Sub

    Private Sub AdvancesList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        'Dim i As Integer = 0

        Me.EmployeeBindingSource.Filter = "isEmployee = True"

        'fill the tableadapters
        Me.EmployeeTableAdapter.Fill(Me.MyDataSet.Employee)
        ' Do While i < 1
        'filter so that only balance > 0 are displayed
        If _employeeID > 0 Then

            Me.AdvancesBindingSource.Filter = "Balance > 0 And EmployeeID = " & _employeeID
            Me.AdvancesTableAdapter.Fill(Me.MyDataSet.Advances)
        Else

            Me.AdvancesTableAdapter.Fill(Me.MyDataSet.Advances)

        End If
        'i += 1
        'Loop
    End Sub

    Private Sub AddButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddButton.Click

        Call AddAdvance()
        Call RefreshAdvance()

    End Sub

    Private Sub EditButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditButton.Click

        Call EditAdvance()
        Call RefreshAdvance()

    End Sub

    Private Sub DelButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DelButton.Click

        Call DeleteAdvance()
        Call RefreshAdvance()

    End Sub

    Private Sub AdvancesDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles AdvancesDataGridView.CellContentClick

    End Sub

    Private Sub AdvancesDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles AdvancesDataGridView.DataError
        MainMDI.StatusLabel.Text = "Data is missing in the list!"
    End Sub

    Private Sub SplitContainer2_Panel1_Paint(ByVal sender As System.Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles SplitContainer2.Panel1.Paint

    End Sub
    Private Sub SplitContainer3_Panel1_Paint(ByVal sender As System.Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles SplitContainer3.Panel1.Paint

    End Sub
End Class