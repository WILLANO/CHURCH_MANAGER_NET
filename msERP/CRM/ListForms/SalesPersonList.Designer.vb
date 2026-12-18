<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class SalesPersonList
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then
            components.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(SalesPersonList))
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
        Me.SalesPersonDataGridView = New System.Windows.Forms.DataGridView()
        Me.SalesPersonDataGridSalesPersonID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.TitleIDDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.TitleBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.MyDataset = New ChurchManagement.MainDataSet()
        Me.FirstNameDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.MiddleNameDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SurnameDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.POBoxDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PostalCodeDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.EstateDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.RoadDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.TownDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.TelDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.FaxDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.EmailDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DateOfEmployementDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DateOfExitDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.IDNoDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.FacePhotoDataGridViewImageColumn = New System.Windows.Forms.DataGridViewImageColumn()
        Me.SalesPersonDataGridRegionID = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.SalesRegionsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.LastUpdatedDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SalesPersonBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.SplitContainer2 = New System.Windows.Forms.SplitContainer()
        Me.SalesButton = New System.Windows.Forms.Button()
        Me.CloneButton = New System.Windows.Forms.Button()
        Me.AddButton = New System.Windows.Forms.Button()
        Me.EditButton = New System.Windows.Forms.Button()
        Me.DelButton = New System.Windows.Forms.Button()
        Me.CloseButton = New System.Windows.Forms.Button()
        Me.SalesPersonTableAdapter = New ChurchManagement.MainDataSetTableAdapters.SalesPersonTableAdapter()
        Me.TitleTableAdapter = New ChurchManagement.MainDataSetTableAdapters.TitleTableAdapter()
        Me.SalesBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.SalesTableAdapter = New ChurchManagement.MainDataSetTableAdapters.SalesTableAdapter()
        Me.SalesRegionsTableAdapter = New ChurchManagement.MainDataSetTableAdapters.SalesRegionsTableAdapter()
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.Panel2.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        CType(Me.SalesPersonDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TitleBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MyDataset, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SalesRegionsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SalesPersonBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer2.Panel1.SuspendLayout()
        Me.SplitContainer2.Panel2.SuspendLayout()
        Me.SplitContainer2.SuspendLayout()
        CType(Me.SalesBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'SplitContainer1
        '
        Me.SplitContainer1.BackColor = System.Drawing.SystemColors.Control
        Me.SplitContainer1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.SplitContainer1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SplitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel2
        Me.SplitContainer1.IsSplitterFixed = True
        Me.SplitContainer1.Location = New System.Drawing.Point(0, 0)
        Me.SplitContainer1.Name = "SplitContainer1"
        '
        'SplitContainer1.Panel1
        '
        Me.SplitContainer1.Panel1.AutoScroll = True
        Me.SplitContainer1.Panel1.Controls.Add(Me.SalesPersonDataGridView)
        '
        'SplitContainer1.Panel2
        '
        Me.SplitContainer1.Panel2.Controls.Add(Me.SplitContainer2)
        Me.SplitContainer1.Size = New System.Drawing.Size(833, 587)
        Me.SplitContainer1.SplitterDistance = 725
        Me.SplitContainer1.TabIndex = 15
        '
        'SalesPersonDataGridView
        '
        Me.SalesPersonDataGridView.AllowUserToAddRows = False
        Me.SalesPersonDataGridView.AllowUserToDeleteRows = False
        Me.SalesPersonDataGridView.AllowUserToOrderColumns = True
        Me.SalesPersonDataGridView.AutoGenerateColumns = False
        Me.SalesPersonDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.SalesPersonDataGridSalesPersonID, Me.TitleIDDataGridViewTextBoxColumn, Me.FirstNameDataGridViewTextBoxColumn, Me.MiddleNameDataGridViewTextBoxColumn, Me.SurnameDataGridViewTextBoxColumn, Me.POBoxDataGridViewTextBoxColumn, Me.PostalCodeDataGridViewTextBoxColumn, Me.EstateDataGridViewTextBoxColumn, Me.RoadDataGridViewTextBoxColumn, Me.TownDataGridViewTextBoxColumn, Me.TelDataGridViewTextBoxColumn, Me.FaxDataGridViewTextBoxColumn, Me.EmailDataGridViewTextBoxColumn, Me.DateOfEmployementDataGridViewTextBoxColumn, Me.DateOfExitDataGridViewTextBoxColumn, Me.IDNoDataGridViewTextBoxColumn, Me.FacePhotoDataGridViewImageColumn, Me.SalesPersonDataGridRegionID, Me.LastUpdatedDataGridViewTextBoxColumn})
        Me.SalesPersonDataGridView.DataSource = Me.SalesPersonBindingSource
        Me.SalesPersonDataGridView.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SalesPersonDataGridView.Location = New System.Drawing.Point(0, 0)
        Me.SalesPersonDataGridView.Name = "SalesPersonDataGridView"
        Me.SalesPersonDataGridView.ReadOnly = True
        Me.SalesPersonDataGridView.RowHeadersVisible = False
        Me.SalesPersonDataGridView.Size = New System.Drawing.Size(721, 583)
        Me.SalesPersonDataGridView.TabIndex = 0
        '
        'SalesPersonDataGridSalesPersonID
        '
        Me.SalesPersonDataGridSalesPersonID.DataPropertyName = "SalesPersonID"
        Me.SalesPersonDataGridSalesPersonID.HeaderText = "SalesPersonID"
        Me.SalesPersonDataGridSalesPersonID.Name = "SalesPersonDataGridSalesPersonID"
        Me.SalesPersonDataGridSalesPersonID.ReadOnly = True
        Me.SalesPersonDataGridSalesPersonID.Visible = False
        '
        'TitleIDDataGridViewTextBoxColumn
        '
        Me.TitleIDDataGridViewTextBoxColumn.DataPropertyName = "TitleID"
        Me.TitleIDDataGridViewTextBoxColumn.DataSource = Me.TitleBindingSource
        Me.TitleIDDataGridViewTextBoxColumn.DisplayMember = "Title"
        Me.TitleIDDataGridViewTextBoxColumn.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.TitleIDDataGridViewTextBoxColumn.HeaderText = "Title"
        Me.TitleIDDataGridViewTextBoxColumn.Name = "TitleIDDataGridViewTextBoxColumn"
        Me.TitleIDDataGridViewTextBoxColumn.ReadOnly = True
        Me.TitleIDDataGridViewTextBoxColumn.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.TitleIDDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.TitleIDDataGridViewTextBoxColumn.ValueMember = "TitleID"
        '
        'TitleBindingSource
        '
        Me.TitleBindingSource.DataMember = "Title"
        Me.TitleBindingSource.DataSource = Me.MyDataset
        '
        'MyDataset
        '
        Me.MyDataset.DataSetName = "MainDataset"
        Me.MyDataset.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'FirstNameDataGridViewTextBoxColumn
        '
        Me.FirstNameDataGridViewTextBoxColumn.DataPropertyName = "FirstName"
        Me.FirstNameDataGridViewTextBoxColumn.HeaderText = "First Name"
        Me.FirstNameDataGridViewTextBoxColumn.Name = "FirstNameDataGridViewTextBoxColumn"
        Me.FirstNameDataGridViewTextBoxColumn.ReadOnly = True
        '
        'MiddleNameDataGridViewTextBoxColumn
        '
        Me.MiddleNameDataGridViewTextBoxColumn.DataPropertyName = "MiddleName"
        Me.MiddleNameDataGridViewTextBoxColumn.HeaderText = "Middle Name"
        Me.MiddleNameDataGridViewTextBoxColumn.Name = "MiddleNameDataGridViewTextBoxColumn"
        Me.MiddleNameDataGridViewTextBoxColumn.ReadOnly = True
        '
        'SurnameDataGridViewTextBoxColumn
        '
        Me.SurnameDataGridViewTextBoxColumn.DataPropertyName = "Surname"
        Me.SurnameDataGridViewTextBoxColumn.HeaderText = "Surname"
        Me.SurnameDataGridViewTextBoxColumn.Name = "SurnameDataGridViewTextBoxColumn"
        Me.SurnameDataGridViewTextBoxColumn.ReadOnly = True
        '
        'POBoxDataGridViewTextBoxColumn
        '
        Me.POBoxDataGridViewTextBoxColumn.DataPropertyName = "POBox"
        Me.POBoxDataGridViewTextBoxColumn.HeaderText = "P.O. Box"
        Me.POBoxDataGridViewTextBoxColumn.Name = "POBoxDataGridViewTextBoxColumn"
        Me.POBoxDataGridViewTextBoxColumn.ReadOnly = True
        '
        'PostalCodeDataGridViewTextBoxColumn
        '
        Me.PostalCodeDataGridViewTextBoxColumn.DataPropertyName = "PostalCode"
        Me.PostalCodeDataGridViewTextBoxColumn.HeaderText = "Postal Code"
        Me.PostalCodeDataGridViewTextBoxColumn.Name = "PostalCodeDataGridViewTextBoxColumn"
        Me.PostalCodeDataGridViewTextBoxColumn.ReadOnly = True
        '
        'EstateDataGridViewTextBoxColumn
        '
        Me.EstateDataGridViewTextBoxColumn.DataPropertyName = "Estate"
        Me.EstateDataGridViewTextBoxColumn.HeaderText = "Estate"
        Me.EstateDataGridViewTextBoxColumn.Name = "EstateDataGridViewTextBoxColumn"
        Me.EstateDataGridViewTextBoxColumn.ReadOnly = True
        '
        'RoadDataGridViewTextBoxColumn
        '
        Me.RoadDataGridViewTextBoxColumn.DataPropertyName = "Road"
        Me.RoadDataGridViewTextBoxColumn.HeaderText = "Road"
        Me.RoadDataGridViewTextBoxColumn.Name = "RoadDataGridViewTextBoxColumn"
        Me.RoadDataGridViewTextBoxColumn.ReadOnly = True
        '
        'TownDataGridViewTextBoxColumn
        '
        Me.TownDataGridViewTextBoxColumn.DataPropertyName = "Town"
        Me.TownDataGridViewTextBoxColumn.HeaderText = "Town"
        Me.TownDataGridViewTextBoxColumn.Name = "TownDataGridViewTextBoxColumn"
        Me.TownDataGridViewTextBoxColumn.ReadOnly = True
        '
        'TelDataGridViewTextBoxColumn
        '
        Me.TelDataGridViewTextBoxColumn.DataPropertyName = "Tel"
        Me.TelDataGridViewTextBoxColumn.HeaderText = "Tel"
        Me.TelDataGridViewTextBoxColumn.Name = "TelDataGridViewTextBoxColumn"
        Me.TelDataGridViewTextBoxColumn.ReadOnly = True
        '
        'FaxDataGridViewTextBoxColumn
        '
        Me.FaxDataGridViewTextBoxColumn.DataPropertyName = "Fax"
        Me.FaxDataGridViewTextBoxColumn.HeaderText = "Fax"
        Me.FaxDataGridViewTextBoxColumn.Name = "FaxDataGridViewTextBoxColumn"
        Me.FaxDataGridViewTextBoxColumn.ReadOnly = True
        '
        'EmailDataGridViewTextBoxColumn
        '
        Me.EmailDataGridViewTextBoxColumn.DataPropertyName = "Email"
        Me.EmailDataGridViewTextBoxColumn.HeaderText = "Email"
        Me.EmailDataGridViewTextBoxColumn.Name = "EmailDataGridViewTextBoxColumn"
        Me.EmailDataGridViewTextBoxColumn.ReadOnly = True
        '
        'DateOfEmployementDataGridViewTextBoxColumn
        '
        Me.DateOfEmployementDataGridViewTextBoxColumn.DataPropertyName = "DateOfEmployement"
        Me.DateOfEmployementDataGridViewTextBoxColumn.HeaderText = "Date Of Employement"
        Me.DateOfEmployementDataGridViewTextBoxColumn.Name = "DateOfEmployementDataGridViewTextBoxColumn"
        Me.DateOfEmployementDataGridViewTextBoxColumn.ReadOnly = True
        '
        'DateOfExitDataGridViewTextBoxColumn
        '
        Me.DateOfExitDataGridViewTextBoxColumn.DataPropertyName = "DateOfExit"
        Me.DateOfExitDataGridViewTextBoxColumn.HeaderText = "Date Of Exit"
        Me.DateOfExitDataGridViewTextBoxColumn.Name = "DateOfExitDataGridViewTextBoxColumn"
        Me.DateOfExitDataGridViewTextBoxColumn.ReadOnly = True
        '
        'IDNoDataGridViewTextBoxColumn
        '
        Me.IDNoDataGridViewTextBoxColumn.DataPropertyName = "IDNo"
        Me.IDNoDataGridViewTextBoxColumn.HeaderText = "IDNo"
        Me.IDNoDataGridViewTextBoxColumn.Name = "IDNoDataGridViewTextBoxColumn"
        Me.IDNoDataGridViewTextBoxColumn.ReadOnly = True
        '
        'FacePhotoDataGridViewImageColumn
        '
        Me.FacePhotoDataGridViewImageColumn.DataPropertyName = "FacePhoto"
        Me.FacePhotoDataGridViewImageColumn.HeaderText = "Face Photo"
        Me.FacePhotoDataGridViewImageColumn.Name = "FacePhotoDataGridViewImageColumn"
        Me.FacePhotoDataGridViewImageColumn.ReadOnly = True
        Me.FacePhotoDataGridViewImageColumn.Visible = False
        '
        'SalesPersonDataGridRegionID
        '
        Me.SalesPersonDataGridRegionID.DataPropertyName = "RegionID"
        Me.SalesPersonDataGridRegionID.DataSource = Me.SalesRegionsBindingSource
        Me.SalesPersonDataGridRegionID.DisplayMember = "RegionName"
        Me.SalesPersonDataGridRegionID.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.SalesPersonDataGridRegionID.HeaderText = "Region"
        Me.SalesPersonDataGridRegionID.Name = "SalesPersonDataGridRegionID"
        Me.SalesPersonDataGridRegionID.ReadOnly = True
        Me.SalesPersonDataGridRegionID.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.SalesPersonDataGridRegionID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.SalesPersonDataGridRegionID.ValueMember = "RegionsID"
        '
        'SalesRegionsBindingSource
        '
        Me.SalesRegionsBindingSource.DataMember = "SalesRegions"
        Me.SalesRegionsBindingSource.DataSource = Me.MyDataset
        '
        'LastUpdatedDataGridViewTextBoxColumn
        '
        Me.LastUpdatedDataGridViewTextBoxColumn.DataPropertyName = "LastUpdated"
        Me.LastUpdatedDataGridViewTextBoxColumn.HeaderText = "LastUpdated"
        Me.LastUpdatedDataGridViewTextBoxColumn.Name = "LastUpdatedDataGridViewTextBoxColumn"
        Me.LastUpdatedDataGridViewTextBoxColumn.ReadOnly = True
        Me.LastUpdatedDataGridViewTextBoxColumn.Visible = False
        '
        'SalesPersonBindingSource
        '
        Me.SalesPersonBindingSource.DataMember = "SalesPerson"
        Me.SalesPersonBindingSource.DataSource = Me.MyDataset
        '
        'SplitContainer2
        '
        Me.SplitContainer2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SplitContainer2.Location = New System.Drawing.Point(0, 0)
        Me.SplitContainer2.Name = "SplitContainer2"
        Me.SplitContainer2.Orientation = System.Windows.Forms.Orientation.Horizontal
        '
        'SplitContainer2.Panel1
        '
        Me.SplitContainer2.Panel1.AutoScroll = True
        Me.SplitContainer2.Panel1.Controls.Add(Me.SalesButton)
        Me.SplitContainer2.Panel1.Controls.Add(Me.CloneButton)
        Me.SplitContainer2.Panel1.Controls.Add(Me.AddButton)
        Me.SplitContainer2.Panel1.Controls.Add(Me.EditButton)
        '
        'SplitContainer2.Panel2
        '
        Me.SplitContainer2.Panel2.Controls.Add(Me.DelButton)
        Me.SplitContainer2.Panel2.Controls.Add(Me.CloseButton)
        Me.SplitContainer2.Size = New System.Drawing.Size(100, 583)
        Me.SplitContainer2.SplitterDistance = 518
        Me.SplitContainer2.TabIndex = 5
        '
        'SalesButton
        '
        Me.SalesButton.Location = New System.Drawing.Point(15, 244)
        Me.SalesButton.Name = "SalesButton"
        Me.SalesButton.Size = New System.Drawing.Size(75, 23)
        Me.SalesButton.TabIndex = 6
        Me.SalesButton.Text = "Sales"
        Me.SalesButton.UseVisualStyleBackColor = True
        '
        'CloneButton
        '
        Me.CloneButton.Location = New System.Drawing.Point(15, 69)
        Me.CloneButton.Name = "CloneButton"
        Me.CloneButton.Size = New System.Drawing.Size(75, 24)
        Me.CloneButton.TabIndex = 2
        Me.CloneButton.Text = "Clone"
        Me.CloneButton.UseVisualStyleBackColor = True
        '
        'AddButton
        '
        Me.AddButton.Location = New System.Drawing.Point(15, 10)
        Me.AddButton.Name = "AddButton"
        Me.AddButton.Size = New System.Drawing.Size(75, 24)
        Me.AddButton.TabIndex = 0
        Me.AddButton.Text = "Add"
        Me.AddButton.UseVisualStyleBackColor = True
        '
        'EditButton
        '
        Me.EditButton.Location = New System.Drawing.Point(15, 39)
        Me.EditButton.Name = "EditButton"
        Me.EditButton.Size = New System.Drawing.Size(75, 24)
        Me.EditButton.TabIndex = 1
        Me.EditButton.Text = "Edit"
        Me.EditButton.UseVisualStyleBackColor = True
        '
        'DelButton
        '
        Me.DelButton.Location = New System.Drawing.Point(15, 3)
        Me.DelButton.Name = "DelButton"
        Me.DelButton.Size = New System.Drawing.Size(75, 24)
        Me.DelButton.TabIndex = 3
        Me.DelButton.Text = "Delete"
        Me.DelButton.UseVisualStyleBackColor = True
        '
        'CloseButton
        '
        Me.CloseButton.Location = New System.Drawing.Point(15, 32)
        Me.CloseButton.Name = "CloseButton"
        Me.CloseButton.Size = New System.Drawing.Size(75, 24)
        Me.CloseButton.TabIndex = 4
        Me.CloseButton.Text = "Close"
        Me.CloseButton.UseVisualStyleBackColor = True
        '
        'SalesPersonTableAdapter
        '
        Me.SalesPersonTableAdapter.ClearBeforeFill = True
        '
        'TitleTableAdapter
        '
        Me.TitleTableAdapter.ClearBeforeFill = True
        '
        'SalesBindingSource
        '
        Me.SalesBindingSource.DataMember = "Sales"
        Me.SalesBindingSource.DataSource = Me.MyDataset
        '
        'SalesTableAdapter
        '
        Me.SalesTableAdapter.ClearBeforeFill = True
        '
        'SalesRegionsTableAdapter
        '
        Me.SalesRegionsTableAdapter.ClearBeforeFill = True
        '
        'SalesPersonList
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.ClientSize = New System.Drawing.Size(833, 587)
        Me.Controls.Add(Me.SplitContainer1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "SalesPersonList"
        Me.Text = "Sales Person List"
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel2.ResumeLayout(False)
        Me.SplitContainer1.ResumeLayout(False)
        CType(Me.SalesPersonDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TitleBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MyDataset, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SalesRegionsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SalesPersonBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer2.Panel1.ResumeLayout(False)
        Me.SplitContainer2.Panel2.ResumeLayout(False)
        Me.SplitContainer2.ResumeLayout(False)
        CType(Me.SalesBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents SplitContainer1 As System.Windows.Forms.SplitContainer
    Friend WithEvents SalesPersonDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents AddButton As System.Windows.Forms.Button
    Friend WithEvents EditButton As System.Windows.Forms.Button
    Friend WithEvents CloneButton As System.Windows.Forms.Button
    Friend WithEvents DelButton As System.Windows.Forms.Button
    Friend WithEvents CloseButton As System.Windows.Forms.Button
    Friend WithEvents MyDataset As MainDataSet
    Friend WithEvents SalesPersonBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents SalesPersonTableAdapter As MainDataSetTableAdapters.SalesPersonTableAdapter
    Friend WithEvents TitleBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents TitleTableAdapter As MainDataSetTableAdapters.TitleTableAdapter
    Friend WithEvents SplitContainer2 As System.Windows.Forms.SplitContainer
    Friend WithEvents ScannedIDDataGridViewImageColumn As System.Windows.Forms.DataGridViewImageColumn
    Friend WithEvents SalesButton As System.Windows.Forms.Button
    Friend WithEvents SalesBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents SalesTableAdapter As MainDataSetTableAdapters.SalesTableAdapter
    Friend WithEvents SalesRegionsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents SalesRegionsTableAdapter As MainDataSetTableAdapters.SalesRegionsTableAdapter
    Friend WithEvents SalesPersonDataGridSalesPersonID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents TitleIDDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents FirstNameDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents MiddleNameDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents SurnameDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents POBoxDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents PostalCodeDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents EstateDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents RoadDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents TownDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents TelDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents FaxDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents EmailDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DateOfEmployementDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DateOfExitDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents IDNoDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents FacePhotoDataGridViewImageColumn As System.Windows.Forms.DataGridViewImageColumn
    Friend WithEvents SalesPersonDataGridRegionID As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents LastUpdatedDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
End Class
