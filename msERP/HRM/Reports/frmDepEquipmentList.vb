Public Class frmDepEquipmentList

    Private Sub frmdepEquipment_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.CompanyInfoTableAdapter.Fill(Me.MyDataset.CompanyInfo)
        Me.EquipmentsTableAdapter.Fill(Me.MyDataset.Equipments)
        Me.DepartmentsTableAdapter.Fill(Me.MyDataset.Department)

        Dim cryRpt As New crDepEquipmentList
        Dim myDataset As DataSet
        myDataset = Me.MyDataset
        cryRpt.SetDataSource(myDataset)

        crViewer.ReportSource = cryRpt


    End Sub

    Private Sub DepartmentsBindingNavigatorSaveItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Validate()
        Me.DepartmentsBindingSource.EndEdit()
        Me.DepartmentsTableAdapter.Update(Me.MyDataset.Department)

    End Sub
End Class