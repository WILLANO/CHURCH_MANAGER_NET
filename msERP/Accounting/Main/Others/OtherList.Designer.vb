<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class OtherList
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(OtherList))
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.OtherDataGridView = New System.Windows.Forms.DataGridView()
        Me.OtherDataGridOtherID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.OtherDataGridTitleID = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.TitleBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.MyDataSet = New ChurchManagement.MainDataSet()
        Me.OtherDataGridSurname = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.OtherDataGridFirstName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.OtherDataGridMiddleName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.OtherDataGridCompanyName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.OtherDataGridLegalName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.OtherDataGridPOBox = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.OtherDataGridPostalCode = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.OtherDataGridEstate = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.OtherDataGridRoad = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.OtherDataGridTown = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.OtherDataGridTel = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.OtherDataGridFax = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.OtherDataGridEmail = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.OtherDataGridWebsite = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.OtherDataGridIDNo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.OtherDataGridActive = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.OtherDataGridLastUpdated = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.OtherBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.SplitContainer2 = New System.Windows.Forms.SplitContainer()
        Me.AddButton = New System.Windows.Forms.Button()
        Me.CloneButton = New System.Windows.Forms.Button()
        Me.EditButton = New System.Windows.Forms.Button()
        Me.DeleteButton = New System.Windows.Forms.Button()
        Me.OtherTableAdapter = New ChurchManagement.MainDataSetTableAdapters.OtherTableAdapter()
        Me.TitleTableAdapter = New ChurchManagement.MainDataSetTableAdapters.TitleTableAdapter()
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.Panel2.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        CType(Me.OtherDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TitleBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.OtherBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        Me.SplitContainer2.Panel1.SuspendLayout()
        Me.SplitContainer2.Panel2.SuspendLayout()
        Me.SplitContainer2.SuspendLayout()
        Me.SuspendLayout()
        '
        'SplitContainer1
        '
        Me.SplitContainer1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SplitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel2
        Me.SplitContainer1.IsSplitterFixed = True
        Me.SplitContainer1.Location = New System.Drawing.Point(0, 0)
        Me.SplitContainer1.Name = "SplitContainer1"
        '
        'SplitContainer1.Panel1
        '
        Me.SplitContainer1.Panel1.Controls.Add(Me.Panel2)
        '
        'SplitContainer1.Panel2
        '
        Me.SplitContainer1.Panel2.Controls.Add(Me.Panel1)
        Me.SplitContainer1.Size = New System.Drawing.Size(662, 456)
        Me.SplitContainer1.SplitterDistance = 560
        Me.SplitContainer1.TabIndex = 0
        '
        'Panel2
        '
        Me.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Panel2.Controls.Add(Me.OtherDataGridView)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel2.Location = New System.Drawing.Point(0, 0)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(560, 456)
        Me.Panel2.TabIndex = 0
        '
        'OtherDataGridView
        '
        Me.OtherDataGridView.AllowUserToAddRows = False
        Me.OtherDataGridView.AllowUserToDeleteRows = False
        Me.OtherDataGridView.AllowUserToOrderColumns = True
        Me.OtherDataGridView.AutoGenerateColumns = False
        Me.OtherDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.OtherDataGridOtherID, Me.OtherDataGridTitleID, Me.OtherDataGridSurname, Me.OtherDataGridFirstName, Me.OtherDataGridMiddleName, Me.OtherDataGridCompanyName, Me.OtherDataGridLegalName, Me.OtherDataGridPOBox, Me.OtherDataGridPostalCode, Me.OtherDataGridEstate, Me.OtherDataGridRoad, Me.OtherDataGridTown, Me.OtherDataGridTel, Me.OtherDataGridFax, Me.OtherDataGridEmail, Me.OtherDataGridWebsite, Me.OtherDataGridIDNo, Me.OtherDataGridActive, Me.OtherDataGridLastUpdated})
        Me.OtherDataGridView.DataSource = Me.OtherBindingSource
        Me.OtherDataGridView.Dock = System.Windows.Forms.DockStyle.Fill
        Me.OtherDataGridView.Location = New System.Drawing.Point(0, 0)
        Me.OtherDataGridView.Name = "OtherDataGridView"
        Me.OtherDataGridView.ReadOnly = True
        Me.OtherDataGridView.RowHeadersVisible = False
        Me.OtherDataGridView.Size = New System.Drawing.Size(556, 452)
        Me.OtherDataGridView.TabIndex = 0
        '
        'OtherDataGridOtherID
        '
        Me.OtherDataGridOtherID.DataPropertyName = "OtherID"
        Me.OtherDataGridOtherID.HeaderText = "OtherID"
        Me.OtherDataGridOtherID.Name = "OtherDataGridOtherID"
        Me.OtherDataGridOtherID.ReadOnly = True
        Me.OtherDataGridOtherID.Visible = False
        '
        'OtherDataGridTitleID
        '
        Me.OtherDataGridTitleID.DataPropertyName = "TitleID"
        Me.OtherDataGridTitleID.DataSource = Me.TitleBindingSource
        Me.OtherDataGridTitleID.DisplayMember = "Title"
        Me.OtherDataGridTitleID.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.OtherDataGridTitleID.HeaderText = "Title"
        Me.OtherDataGridTitleID.Name = "OtherDataGridTitleID"
        Me.OtherDataGridTitleID.ReadOnly = True
        Me.OtherDataGridTitleID.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.OtherDataGridTitleID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.OtherDataGridTitleID.ValueMember = "TitleID"
        '
        'TitleBindingSource
        '
        Me.TitleBindingSource.DataMember = "Title"
        Me.TitleBindingSource.DataSource = Me.MyDataSet
        '
        'MyDataSet
        '
        Me.MyDataSet.DataSetName = "MainDataSet"
        Me.MyDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'OtherDataGridSurname
        '
        Me.OtherDataGridSurname.DataPropertyName = "Surname"
        Me.OtherDataGridSurname.HeaderText = "Surname"
        Me.OtherDataGridSurname.Name = "OtherDataGridSurname"
        Me.OtherDataGridSurname.ReadOnly = True
        '
        'OtherDataGridFirstName
        '
        Me.OtherDataGridFirstName.DataPropertyName = "FirstName"
        Me.OtherDataGridFirstName.HeaderText = "FirstName"
        Me.OtherDataGridFirstName.Name = "OtherDataGridFirstName"
        Me.OtherDataGridFirstName.ReadOnly = True
        '
        'OtherDataGridMiddleName
        '
        Me.OtherDataGridMiddleName.DataPropertyName = "MiddleName"
        Me.OtherDataGridMiddleName.HeaderText = "MiddleName"
        Me.OtherDataGridMiddleName.Name = "OtherDataGridMiddleName"
        Me.OtherDataGridMiddleName.ReadOnly = True
        '
        'OtherDataGridCompanyName
        '
        Me.OtherDataGridCompanyName.DataPropertyName = "CompanyName"
        Me.OtherDataGridCompanyName.HeaderText = "Company Name"
        Me.OtherDataGridCompanyName.Name = "OtherDataGridCompanyName"
        Me.OtherDataGridCompanyName.ReadOnly = True
        '
        'OtherDataGridLegalName
        '
        Me.OtherDataGridLegalName.DataPropertyName = "LegalName"
        Me.OtherDataGridLegalName.HeaderText = "Legal Name"
        Me.OtherDataGridLegalName.Name = "OtherDataGridLegalName"
        Me.OtherDataGridLegalName.ReadOnly = True
        '
        'OtherDataGridPOBox
        '
        Me.OtherDataGridPOBox.DataPropertyName = "POBox"
        Me.OtherDataGridPOBox.HeaderText = "PO Box"
        Me.OtherDataGridPOBox.Name = "OtherDataGridPOBox"
        Me.OtherDataGridPOBox.ReadOnly = True
        '
        'OtherDataGridPostalCode
        '
        Me.OtherDataGridPostalCode.DataPropertyName = "PostalCode"
        Me.OtherDataGridPostalCode.HeaderText = "Postal Code"
        Me.OtherDataGridPostalCode.Name = "OtherDataGridPostalCode"
        Me.OtherDataGridPostalCode.ReadOnly = True
        '
        'OtherDataGridEstate
        '
        Me.OtherDataGridEstate.DataPropertyName = "Estate"
        Me.OtherDataGridEstate.HeaderText = "Estate"
        Me.OtherDataGridEstate.Name = "OtherDataGridEstate"
        Me.OtherDataGridEstate.ReadOnly = True
        '
        'OtherDataGridRoad
        '
        Me.OtherDataGridRoad.DataPropertyName = "Road"
        Me.OtherDataGridRoad.HeaderText = "Road"
        Me.OtherDataGridRoad.Name = "OtherDataGridRoad"
        Me.OtherDataGridRoad.ReadOnly = True
        '
        'OtherDataGridTown
        '
        Me.OtherDataGridTown.DataPropertyName = "Town"
        Me.OtherDataGridTown.HeaderText = "Town"
        Me.OtherDataGridTown.Name = "OtherDataGridTown"
        Me.OtherDataGridTown.ReadOnly = True
        '
        'OtherDataGridTel
        '
        Me.OtherDataGridTel.DataPropertyName = "Tel"
        Me.OtherDataGridTel.HeaderText = "Telephone"
        Me.OtherDataGridTel.Name = "OtherDataGridTel"
        Me.OtherDataGridTel.ReadOnly = True
        '
        'OtherDataGridFax
        '
        Me.OtherDataGridFax.DataPropertyName = "Fax"
        Me.OtherDataGridFax.HeaderText = "Fax"
        Me.OtherDataGridFax.Name = "OtherDataGridFax"
        Me.OtherDataGridFax.ReadOnly = True
        '
        'OtherDataGridEmail
        '
        Me.OtherDataGridEmail.DataPropertyName = "Email"
        Me.OtherDataGridEmail.HeaderText = "Email"
        Me.OtherDataGridEmail.Name = "OtherDataGridEmail"
        Me.OtherDataGridEmail.ReadOnly = True
        '
        'OtherDataGridWebsite
        '
        Me.OtherDataGridWebsite.DataPropertyName = "Website"
        Me.OtherDataGridWebsite.HeaderText = "Website"
        Me.OtherDataGridWebsite.Name = "OtherDataGridWebsite"
        Me.OtherDataGridWebsite.ReadOnly = True
        '
        'OtherDataGridIDNo
        '
        Me.OtherDataGridIDNo.DataPropertyName = "IDNo"
        Me.OtherDataGridIDNo.HeaderText = "ID No"
        Me.OtherDataGridIDNo.Name = "OtherDataGridIDNo"
        Me.OtherDataGridIDNo.ReadOnly = True
        '
        'OtherDataGridActive
        '
        Me.OtherDataGridActive.DataPropertyName = "Active"
        Me.OtherDataGridActive.HeaderText = "Active"
        Me.OtherDataGridActive.Name = "OtherDataGridActive"
        Me.OtherDataGridActive.ReadOnly = True
        Me.OtherDataGridActive.Width = 50
        '
        'OtherDataGridLastUpdated
        '
        Me.OtherDataGridLastUpdated.DataPropertyName = "LastEdited"
        Me.OtherDataGridLastUpdated.HeaderText = "LastEdited"
        Me.OtherDataGridLastUpdated.Name = "OtherDataGridLastUpdated"
        Me.OtherDataGridLastUpdated.ReadOnly = True
        Me.OtherDataGridLastUpdated.Visible = False
        '
        'OtherBindingSource
        '
        Me.OtherBindingSource.DataMember = "Other"
        Me.OtherBindingSource.DataSource = Me.MyDataSet
        '
        'Panel1
        '
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Panel1.Controls.Add(Me.SplitContainer2)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(98, 456)
        Me.Panel1.TabIndex = 0
        '
        'SplitContainer2
        '
        Me.SplitContainer2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SplitContainer2.FixedPanel = System.Windows.Forms.FixedPanel.Panel2
        Me.SplitContainer2.IsSplitterFixed = True
        Me.SplitContainer2.Location = New System.Drawing.Point(0, 0)
        Me.SplitContainer2.Name = "SplitContainer2"
        Me.SplitContainer2.Orientation = System.Windows.Forms.Orientation.Horizontal
        '
        'SplitContainer2.Panel1
        '
        Me.SplitContainer2.Panel1.Controls.Add(Me.AddButton)
        Me.SplitContainer2.Panel1.Controls.Add(Me.CloneButton)
        Me.SplitContainer2.Panel1.Controls.Add(Me.EditButton)
        '
        'SplitContainer2.Panel2
        '
        Me.SplitContainer2.Panel2.Controls.Add(Me.DeleteButton)
        Me.SplitContainer2.Size = New System.Drawing.Size(94, 452)
        Me.SplitContainer2.SplitterDistance = 360
        Me.SplitContainer2.TabIndex = 0
        '
        'AddButton
        '
        Me.AddButton.Location = New System.Drawing.Point(7, 12)
        Me.AddButton.Name = "AddButton"
        Me.AddButton.Size = New System.Drawing.Size(75, 23)
        Me.AddButton.TabIndex = 0
        Me.AddButton.Text = "New"
        Me.AddButton.UseVisualStyleBackColor = True
        '
        'CloneButton
        '
        Me.CloneButton.Location = New System.Drawing.Point(7, 70)
        Me.CloneButton.Name = "CloneButton"
        Me.CloneButton.Size = New System.Drawing.Size(75, 23)
        Me.CloneButton.TabIndex = 2
        Me.CloneButton.Text = "Clone"
        Me.CloneButton.UseVisualStyleBackColor = True
        '
        'EditButton
        '
        Me.EditButton.Location = New System.Drawing.Point(7, 41)
        Me.EditButton.Name = "EditButton"
        Me.EditButton.Size = New System.Drawing.Size(75, 23)
        Me.EditButton.TabIndex = 1
        Me.EditButton.Text = "Edit"
        Me.EditButton.UseVisualStyleBackColor = True
        '
        'DeleteButton
        '
        Me.DeleteButton.Location = New System.Drawing.Point(7, 12)
        Me.DeleteButton.Name = "DeleteButton"
        Me.DeleteButton.Size = New System.Drawing.Size(75, 23)
        Me.DeleteButton.TabIndex = 0
        Me.DeleteButton.Text = "Delete"
        Me.DeleteButton.UseVisualStyleBackColor = True
        '
        'OtherTableAdapter
        '
        Me.OtherTableAdapter.ClearBeforeFill = True
        '
        'TitleTableAdapter
        '
        Me.TitleTableAdapter.ClearBeforeFill = True
        '
        'OtherList
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(662, 456)
        Me.Controls.Add(Me.SplitContainer1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "OtherList"
        Me.Text = "Other Clients"
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel2.ResumeLayout(False)
        Me.SplitContainer1.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        CType(Me.OtherDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TitleBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.OtherBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.SplitContainer2.Panel1.ResumeLayout(False)
        Me.SplitContainer2.Panel2.ResumeLayout(False)
        Me.SplitContainer2.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents SplitContainer1 As System.Windows.Forms.SplitContainer
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents SplitContainer2 As System.Windows.Forms.SplitContainer
    Friend WithEvents AddButton As System.Windows.Forms.Button
    Friend WithEvents CloneButton As System.Windows.Forms.Button
    Friend WithEvents EditButton As System.Windows.Forms.Button
    Friend WithEvents DeleteButton As System.Windows.Forms.Button
    Friend WithEvents MyDataSet As MainDataSet
    Friend WithEvents OtherBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents OtherTableAdapter As MainDataSetTableAdapters.OtherTableAdapter
    Friend WithEvents OtherDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents TitleBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents TitleTableAdapter As MainDataSetTableAdapters.TitleTableAdapter
    Friend WithEvents OtherDataGridOtherID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents OtherDataGridTitleID As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents OtherDataGridSurname As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents OtherDataGridFirstName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents OtherDataGridMiddleName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents OtherDataGridCompanyName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents OtherDataGridLegalName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents OtherDataGridPOBox As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents OtherDataGridPostalCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents OtherDataGridEstate As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents OtherDataGridRoad As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents OtherDataGridTown As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents OtherDataGridTel As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents OtherDataGridFax As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents OtherDataGridEmail As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents OtherDataGridWebsite As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents OtherDataGridIDNo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents OtherDataGridActive As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents OtherDataGridLastUpdated As System.Windows.Forms.DataGridViewTextBoxColumn
End Class
