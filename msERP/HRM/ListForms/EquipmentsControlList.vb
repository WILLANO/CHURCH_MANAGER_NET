Public Class EquipmentsControlList

    Dim dEquipmentsControlID As Integer

    Dim dEquipmentID As Integer
    Dim dEmpID As Integer

    Private Sub EquipmentsControlList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        dEquipmentID = Me.EquipmentsControlDataGridViewEquipmentID.DisplayIndex
        dEmpID = Me.EquipmentsControlDataGridViewEmpID.DisplayIndex

        Me.EquipmentsControlTableAdapter.Fill(Me.MyDataset.EquipmentsControl)
        Me.EmployeeTableAdapter.Fill(Me.MyDataset.Employee)
        Me.EquipmentsTableAdapter.Fill(Me.MyDataset.Equipments)

    End Sub

    Private Sub Closebtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Close()
    End Sub

    Private Sub EditBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditBtn.Click

        If Me.EquipmentsControlDataGridView.RowCount = 0 Then

            Call NoRecordMessage()

        Else

            Dim EquipmentsControlID As Integer = Me.EquipmentsControlDataGridView.CurrentRow.Cells(0).Value

            Dim EquipmentID As Integer = Me.EquipmentsControlDataGridView.CurrentRow.Cells(dEquipmentID).Value
            Dim EmpID As Integer = Me.EquipmentsControlDataGridView.CurrentRow.Cells(dEmpID).Value

            Call EditEquipmentsControlList(EquipmentsControlID, EquipmentID, EmpID)
            Call RefreshEquipmentsControlList()

        End If

    End Sub

    Private Sub AddBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddBtn.Click

        Call AddEquipmentscontrolList()
        Call RefreshEquipmentsControlList()

    End Sub

    Private Sub CloneBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloneBtn.Click

        If Me.EquipmentsControlDataGridView.RowCount = 0 Then

            Call NoRecordMessage()

        Else

            Dim EquipmentsControlID As Integer = Me.EquipmentsControlDataGridView.CurrentRow.Cells(0).Value

            Dim EquipmentID As Integer = Me.EquipmentsControlDataGridView.CurrentRow.Cells(dEquipmentID).Value
            Dim EmpID As Integer = Me.EquipmentsControlDataGridView.CurrentRow.Cells(dEmpID).Value

            Call CloneEquipmentsControlList(EquipmentsControlID, EquipmentID, EmpID)
            Call RefreshEquipmentsControlList()

        End If
    End Sub

    Private Sub DeleteBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DeleteBtn.Click

        If Me.EquipmentsControlDataGridView.RowCount = 0 Then

            Call NoRecordMessage()

        Else

            Dim EquipmentsControlID As Integer = Me.EquipmentsControlDataGridView.CurrentRow.Cells(0).Value

            Call DeleteEquipmentsControlList(EquipmentsControlID)
            Call RefreshEquipmentsControlList()

        End If
    End Sub

End Class