Public Class EquipmentList

    Dim dEquipmentID As Integer = 0
    Dim dDepartmentsID As Integer = 0

    Private Sub EquipmentsList_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()

    End Sub

    Private Sub EquipmentsList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.DepartmentsTableAdapter.Fill(Me.MyDataset.Department)
        Me.EquipmentsTableAdapter.Fill(Me.MyDataset.Equipments)

        dEquipmentID = Me.EquipmentsDataGridViewEquipmentID.DisplayIndex
        dDepartmentsID = Me.EquipmentsDataGridViewDeptID.DisplayIndex

    End Sub

    Private Sub AddBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddBtn.Click

        Call AddEquipmentsList()
        Call RefreshEquipmentsList()

    End Sub

    Private Sub EditBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditBtn.Click

        If Me.EquipmentsDataGridView.RowCount = 0 Then

            Call NoRecordMessage()

        Else

            Dim EquipmentID As Integer = Me.EquipmentsDataGridView.CurrentRow.Cells(0).Value
            Dim DeptID As Integer = Me.EquipmentsDataGridView.CurrentRow.Cells(dDepartmentsID).Value

            Call EditEquipmentsList(EquipmentID, DeptID)
            Call RefreshEquipmentsList()

        End If

    End Sub

    Private Sub CloneBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloneBtn.Click

        If Me.EquipmentsDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else

            Dim EquipmentID As Integer = Me.EquipmentsDataGridView.CurrentRow.Cells(0).Value
            Dim DeptID As Integer = Me.EquipmentsDataGridView.CurrentRow.Cells(dDepartmentsID).Value

            Call CloneEquipmentsList(EquipmentID, DeptID)
            Call RefreshEquipmentsList()

        End If

    End Sub

    Private Sub DeleteBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DeleteBtn.Click

        If Me.EquipmentsDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else

            Dim EquipmentID As Integer = Me.EquipmentsDataGridView.CurrentRow.Cells(0).Value
            Call DeleteEquipmentsList(EquipmentID)
            Call RefreshEquipmentsList()

        End If
    End Sub

    Private Sub Closebtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        Me.Close()

    End Sub

    Private Sub AllocateButton_Click(sender As System.Object, e As System.EventArgs) Handles AllocateButton.Click

        Call OpenChildForm(EquipmentAllocation)

    End Sub
End Class