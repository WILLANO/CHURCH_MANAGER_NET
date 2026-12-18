<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class CustomerList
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
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle6 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(CustomerList))
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.CustomerDataGridView = New System.Windows.Forms.DataGridView()
        Me.CustomerDataGridCustomerID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CustomerDataGridTitleID = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.TitleBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.MyDataSet = New ChurchManagement.MainDataSet()
        Me.CustomerDataGridSurName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CustomerDataGridFirstName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CustomerDataGridMiddleName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CustomerDataGridCompanyName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CustomerDataGridLegalName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CustomerDataGridPOBox = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CustomerDataGridPostalCode = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CustomerDataGridEstate = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CustomerDataGridRoad = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CustomerDataGridTown = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CustomerDataGridTel = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CustomerDataGridFax = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CustomerDataGridEmail = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CustomerDataGridWebsite = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CustomerDataGridIDNo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CustomerDataGridLeaseStart = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CustomerDataGridLeaseEnd = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CustomerDataGridRatesDue = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CustomerDataGridAcRecievableID = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.AccountsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.CustomerDataGridActive = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.CustomerDataGridARID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CustomerDataGridAROpeningBal = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CustomerDataGridLastEdited = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CustomerBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.SplitContainer2 = New System.Windows.Forms.SplitContainer()
        Me.ManageButton = New System.Windows.Forms.Button()
        Me.AddButton = New System.Windows.Forms.Button()
        Me.CloneButton = New System.Windows.Forms.Button()
        Me.EditButton = New System.Windows.Forms.Button()
        Me.DeleteButton = New System.Windows.Forms.Button()
        Me.CustomerTableAdapter = New ChurchManagement.MainDataSetTableAdapters.CustomerTableAdapter()
        Me.TitleTableAdapter = New ChurchManagement.MainDataSetTableAdapters.TitleTableAdapter()
        Me.AccountsTableAdapter = New ChurchManagement.MainDataSetTableAdapters.AccountsTableAdapter()
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
        Me.Panel2.SuspendLayout()
        CType(Me.CustomerDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TitleBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AccountsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CustomerBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        Me.SplitContainer2.Panel1.SuspendLayout()
        Me.SplitContainer2.Panel2.SuspendLayout()
        Me.SplitContainer2.SuspendLayout()
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.Panel2.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel2
        '
        Me.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Panel2.Controls.Add(Me.CustomerDataGridView)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel2.Location = New System.Drawing.Point(0, 0)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(640, 416)
        Me.Panel2.TabIndex = 0
        '
        'CustomerDataGridView
        '
        Me.CustomerDataGridView.AllowUserToAddRows = False
        Me.CustomerDataGridView.AllowUserToDeleteRows = False
        Me.CustomerDataGridView.AllowUserToOrderColumns = True
        Me.CustomerDataGridView.AutoGenerateColumns = False
        Me.CustomerDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.CustomerDataGridCustomerID, Me.CustomerDataGridTitleID, Me.CustomerDataGridSurName, Me.CustomerDataGridFirstName, Me.CustomerDataGridMiddleName, Me.CustomerDataGridCompanyName, Me.CustomerDataGridLegalName, Me.CustomerDataGridPOBox, Me.CustomerDataGridPostalCode, Me.CustomerDataGridEstate, Me.CustomerDataGridRoad, Me.CustomerDataGridTown, Me.CustomerDataGridTel, Me.CustomerDataGridFax, Me.CustomerDataGridEmail, Me.CustomerDataGridWebsite, Me.CustomerDataGridIDNo, Me.CustomerDataGridLeaseStart, Me.CustomerDataGridLeaseEnd, Me.CustomerDataGridRatesDue, Me.CustomerDataGridAcRecievableID, Me.CustomerDataGridActive, Me.CustomerDataGridARID, Me.CustomerDataGridAROpeningBal, Me.CustomerDataGridLastEdited})
        Me.CustomerDataGridView.DataSource = Me.CustomerBindingSource
        Me.CustomerDataGridView.Dock = System.Windows.Forms.DockStyle.Fill
        Me.CustomerDataGridView.Location = New System.Drawing.Point(0, 0)
        Me.CustomerDataGridView.Name = "CustomerDataGridView"
        Me.CustomerDataGridView.ReadOnly = True
        Me.CustomerDataGridView.RowHeadersVisible = False
        Me.CustomerDataGridView.Size = New System.Drawing.Size(636, 412)
        Me.CustomerDataGridView.TabIndex = 0
        '
        'CustomerDataGridCustomerID
        '
        Me.CustomerDataGridCustomerID.DataPropertyName = "CustomerID"
        Me.CustomerDataGridCustomerID.HeaderText = "CustomerID"
        Me.CustomerDataGridCustomerID.Name = "CustomerDataGridCustomerID"
        Me.CustomerDataGridCustomerID.ReadOnly = True
        Me.CustomerDataGridCustomerID.Visible = False
        '
        'CustomerDataGridTitleID
        '
        Me.CustomerDataGridTitleID.DataPropertyName = "TitleID"
        Me.CustomerDataGridTitleID.DataSource = Me.TitleBindingSource
        DataGridViewCellStyle1.NullValue = "0"
        Me.CustomerDataGridTitleID.DefaultCellStyle = DataGridViewCellStyle1
        Me.CustomerDataGridTitleID.DisplayMember = "Title"
        Me.CustomerDataGridTitleID.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.CustomerDataGridTitleID.HeaderText = "Title"
        Me.CustomerDataGridTitleID.Name = "CustomerDataGridTitleID"
        Me.CustomerDataGridTitleID.ReadOnly = True
        Me.CustomerDataGridTitleID.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.CustomerDataGridTitleID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.CustomerDataGridTitleID.ValueMember = "TitleID"
        Me.CustomerDataGridTitleID.Width = 50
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
        'CustomerDataGridSurName
        '
        Me.CustomerDataGridSurName.DataPropertyName = "Surname"
        Me.CustomerDataGridSurName.HeaderText = "Surname"
        Me.CustomerDataGridSurName.Name = "CustomerDataGridSurName"
        Me.CustomerDataGridSurName.ReadOnly = True
        '
        'CustomerDataGridFirstName
        '
        Me.CustomerDataGridFirstName.DataPropertyName = "FirstName"
        Me.CustomerDataGridFirstName.HeaderText = "FirstName"
        Me.CustomerDataGridFirstName.Name = "CustomerDataGridFirstName"
        Me.CustomerDataGridFirstName.ReadOnly = True
        '
        'CustomerDataGridMiddleName
        '
        Me.CustomerDataGridMiddleName.DataPropertyName = "MiddleName"
        Me.CustomerDataGridMiddleName.HeaderText = "MiddleName"
        Me.CustomerDataGridMiddleName.Name = "CustomerDataGridMiddleName"
        Me.CustomerDataGridMiddleName.ReadOnly = True
        '
        'CustomerDataGridCompanyName
        '
        Me.CustomerDataGridCompanyName.DataPropertyName = "CompanyName"
        Me.CustomerDataGridCompanyName.HeaderText = "Company Name"
        Me.CustomerDataGridCompanyName.Name = "CustomerDataGridCompanyName"
        Me.CustomerDataGridCompanyName.ReadOnly = True
        '
        'CustomerDataGridLegalName
        '
        Me.CustomerDataGridLegalName.DataPropertyName = "LegalName"
        Me.CustomerDataGridLegalName.HeaderText = "Legal Name"
        Me.CustomerDataGridLegalName.Name = "CustomerDataGridLegalName"
        Me.CustomerDataGridLegalName.ReadOnly = True
        '
        'CustomerDataGridPOBox
        '
        Me.CustomerDataGridPOBox.DataPropertyName = "POBox"
        Me.CustomerDataGridPOBox.HeaderText = "PO Box"
        Me.CustomerDataGridPOBox.Name = "CustomerDataGridPOBox"
        Me.CustomerDataGridPOBox.ReadOnly = True
        '
        'CustomerDataGridPostalCode
        '
        Me.CustomerDataGridPostalCode.DataPropertyName = "PostalCode"
        Me.CustomerDataGridPostalCode.HeaderText = "Postal Code"
        Me.CustomerDataGridPostalCode.Name = "CustomerDataGridPostalCode"
        Me.CustomerDataGridPostalCode.ReadOnly = True
        '
        'CustomerDataGridEstate
        '
        Me.CustomerDataGridEstate.DataPropertyName = "Estate"
        Me.CustomerDataGridEstate.HeaderText = "Estate"
        Me.CustomerDataGridEstate.Name = "CustomerDataGridEstate"
        Me.CustomerDataGridEstate.ReadOnly = True
        '
        'CustomerDataGridRoad
        '
        Me.CustomerDataGridRoad.DataPropertyName = "Road"
        Me.CustomerDataGridRoad.HeaderText = "Road"
        Me.CustomerDataGridRoad.Name = "CustomerDataGridRoad"
        Me.CustomerDataGridRoad.ReadOnly = True
        '
        'CustomerDataGridTown
        '
        Me.CustomerDataGridTown.DataPropertyName = "Town"
        Me.CustomerDataGridTown.HeaderText = "Town"
        Me.CustomerDataGridTown.Name = "CustomerDataGridTown"
        Me.CustomerDataGridTown.ReadOnly = True
        '
        'CustomerDataGridTel
        '
        Me.CustomerDataGridTel.DataPropertyName = "Tel"
        Me.CustomerDataGridTel.HeaderText = "Telephone"
        Me.CustomerDataGridTel.Name = "CustomerDataGridTel"
        Me.CustomerDataGridTel.ReadOnly = True
        '
        'CustomerDataGridFax
        '
        Me.CustomerDataGridFax.DataPropertyName = "Fax"
        Me.CustomerDataGridFax.HeaderText = "Fax"
        Me.CustomerDataGridFax.Name = "CustomerDataGridFax"
        Me.CustomerDataGridFax.ReadOnly = True
        '
        'CustomerDataGridEmail
        '
        Me.CustomerDataGridEmail.DataPropertyName = "Email"
        Me.CustomerDataGridEmail.HeaderText = "Email Address"
        Me.CustomerDataGridEmail.Name = "CustomerDataGridEmail"
        Me.CustomerDataGridEmail.ReadOnly = True
        Me.CustomerDataGridEmail.Width = 150
        '
        'CustomerDataGridWebsite
        '
        Me.CustomerDataGridWebsite.DataPropertyName = "Website"
        Me.CustomerDataGridWebsite.HeaderText = "Website"
        Me.CustomerDataGridWebsite.Name = "CustomerDataGridWebsite"
        Me.CustomerDataGridWebsite.ReadOnly = True
        Me.CustomerDataGridWebsite.Width = 150
        '
        'CustomerDataGridIDNo
        '
        Me.CustomerDataGridIDNo.DataPropertyName = "IDNo"
        Me.CustomerDataGridIDNo.HeaderText = "ID No"
        Me.CustomerDataGridIDNo.Name = "CustomerDataGridIDNo"
        Me.CustomerDataGridIDNo.ReadOnly = True
        '
        'CustomerDataGridLeaseStart
        '
        Me.CustomerDataGridLeaseStart.DataPropertyName = "LeaseStart"
        DataGridViewCellStyle2.Format = "d"
        Me.CustomerDataGridLeaseStart.DefaultCellStyle = DataGridViewCellStyle2
        Me.CustomerDataGridLeaseStart.HeaderText = "Lease Start"
        Me.CustomerDataGridLeaseStart.Name = "CustomerDataGridLeaseStart"
        Me.CustomerDataGridLeaseStart.ReadOnly = True
        '
        'CustomerDataGridLeaseEnd
        '
        Me.CustomerDataGridLeaseEnd.DataPropertyName = "LeaseEnd"
        DataGridViewCellStyle3.Format = "d"
        Me.CustomerDataGridLeaseEnd.DefaultCellStyle = DataGridViewCellStyle3
        Me.CustomerDataGridLeaseEnd.HeaderText = "Lease End"
        Me.CustomerDataGridLeaseEnd.Name = "CustomerDataGridLeaseEnd"
        Me.CustomerDataGridLeaseEnd.ReadOnly = True
        '
        'CustomerDataGridRatesDue
        '
        Me.CustomerDataGridRatesDue.DataPropertyName = "RatesDue"
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle4.Format = "d"
        Me.CustomerDataGridRatesDue.DefaultCellStyle = DataGridViewCellStyle4
        Me.CustomerDataGridRatesDue.HeaderText = "Rates Due"
        Me.CustomerDataGridRatesDue.Name = "CustomerDataGridRatesDue"
        Me.CustomerDataGridRatesDue.ReadOnly = True
        '
        'CustomerDataGridAcRecievableID
        '
        Me.CustomerDataGridAcRecievableID.DataPropertyName = "ARID"
        Me.CustomerDataGridAcRecievableID.DataSource = Me.AccountsBindingSource
        DataGridViewCellStyle5.NullValue = "0"
        Me.CustomerDataGridAcRecievableID.DefaultCellStyle = DataGridViewCellStyle5
        Me.CustomerDataGridAcRecievableID.DisplayMember = "Account"
        Me.CustomerDataGridAcRecievableID.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.CustomerDataGridAcRecievableID.HeaderText = "Ac Recievable"
        Me.CustomerDataGridAcRecievableID.Name = "CustomerDataGridAcRecievableID"
        Me.CustomerDataGridAcRecievableID.ReadOnly = True
        Me.CustomerDataGridAcRecievableID.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.CustomerDataGridAcRecievableID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.CustomerDataGridAcRecievableID.ValueMember = "AccountID"
        Me.CustomerDataGridAcRecievableID.Width = 150
        '
        'AccountsBindingSource
        '
        Me.AccountsBindingSource.DataMember = "Accounts"
        Me.AccountsBindingSource.DataSource = Me.MyDataSet
        '
        'CustomerDataGridActive
        '
        Me.CustomerDataGridActive.DataPropertyName = "Active"
        Me.CustomerDataGridActive.HeaderText = "Active"
        Me.CustomerDataGridActive.Name = "CustomerDataGridActive"
        Me.CustomerDataGridActive.ReadOnly = True
        Me.CustomerDataGridActive.Visible = False
        '
        'CustomerDataGridARID
        '
        Me.CustomerDataGridARID.DataPropertyName = "ARID"
        DataGridViewCellStyle6.NullValue = "0"
        Me.CustomerDataGridARID.DefaultCellStyle = DataGridViewCellStyle6
        Me.CustomerDataGridARID.HeaderText = "ARID"
        Me.CustomerDataGridARID.Name = "CustomerDataGridARID"
        Me.CustomerDataGridARID.ReadOnly = True
        Me.CustomerDataGridARID.Visible = False
        '
        'CustomerDataGridAROpeningBal
        '
        Me.CustomerDataGridAROpeningBal.DataPropertyName = "AROpeningBal"
        Me.CustomerDataGridAROpeningBal.HeaderText = "AROpeningBal"
        Me.CustomerDataGridAROpeningBal.Name = "CustomerDataGridAROpeningBal"
        Me.CustomerDataGridAROpeningBal.ReadOnly = True
        Me.CustomerDataGridAROpeningBal.Visible = False
        '
        'CustomerDataGridLastEdited
        '
        Me.CustomerDataGridLastEdited.DataPropertyName = "LastEdited"
        Me.CustomerDataGridLastEdited.HeaderText = "LastEdited"
        Me.CustomerDataGridLastEdited.Name = "CustomerDataGridLastEdited"
        Me.CustomerDataGridLastEdited.ReadOnly = True
        Me.CustomerDataGridLastEdited.Visible = False
        '
        'CustomerBindingSource
        '
        Me.CustomerBindingSource.DataMember = "Customer"
        Me.CustomerBindingSource.DataSource = Me.MyDataSet
        '
        'Panel1
        '
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Panel1.Controls.Add(Me.SplitContainer2)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(98, 416)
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
        Me.SplitContainer2.Panel1.Controls.Add(Me.ManageButton)
        Me.SplitContainer2.Panel1.Controls.Add(Me.AddButton)
        Me.SplitContainer2.Panel1.Controls.Add(Me.CloneButton)
        Me.SplitContainer2.Panel1.Controls.Add(Me.EditButton)
        '
        'SplitContainer2.Panel2
        '
        Me.SplitContainer2.Panel2.Controls.Add(Me.DeleteButton)
        Me.SplitContainer2.Size = New System.Drawing.Size(94, 412)
        Me.SplitContainer2.SplitterDistance = 320
        Me.SplitContainer2.TabIndex = 11
        '
        'ManageButton
        '
        Me.ManageButton.Location = New System.Drawing.Point(10, 95)
        Me.ManageButton.Name = "ManageButton"
        Me.ManageButton.Size = New System.Drawing.Size(75, 23)
        Me.ManageButton.TabIndex = 3
        Me.ManageButton.Text = "Manage..."
        Me.ManageButton.UseVisualStyleBackColor = True
        '
        'AddButton
        '
        Me.AddButton.Location = New System.Drawing.Point(10, 8)
        Me.AddButton.Name = "AddButton"
        Me.AddButton.Size = New System.Drawing.Size(75, 23)
        Me.AddButton.TabIndex = 0
        Me.AddButton.Text = "New"
        Me.AddButton.UseVisualStyleBackColor = True
        '
        'CloneButton
        '
        Me.CloneButton.Location = New System.Drawing.Point(10, 66)
        Me.CloneButton.Name = "CloneButton"
        Me.CloneButton.Size = New System.Drawing.Size(75, 23)
        Me.CloneButton.TabIndex = 2
        Me.CloneButton.Text = "Clone"
        Me.CloneButton.UseVisualStyleBackColor = True
        '
        'EditButton
        '
        Me.EditButton.Location = New System.Drawing.Point(10, 37)
        Me.EditButton.Name = "EditButton"
        Me.EditButton.Size = New System.Drawing.Size(75, 23)
        Me.EditButton.TabIndex = 1
        Me.EditButton.Text = "Edit"
        Me.EditButton.UseVisualStyleBackColor = True
        '
        'DeleteButton
        '
        Me.DeleteButton.Location = New System.Drawing.Point(10, 55)
        Me.DeleteButton.Name = "DeleteButton"
        Me.DeleteButton.Size = New System.Drawing.Size(75, 23)
        Me.DeleteButton.TabIndex = 0
        Me.DeleteButton.Text = "Delete"
        Me.DeleteButton.UseVisualStyleBackColor = True
        '
        'CustomerTableAdapter
        '
        Me.CustomerTableAdapter.ClearBeforeFill = True
        '
        'TitleTableAdapter
        '
        Me.TitleTableAdapter.ClearBeforeFill = True
        '
        'AccountsTableAdapter
        '
        Me.AccountsTableAdapter.ClearBeforeFill = True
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
        Me.SplitContainer1.Size = New System.Drawing.Size(742, 416)
        Me.SplitContainer1.SplitterDistance = 640
        Me.SplitContainer1.TabIndex = 22
        '
        'CustomerList
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(742, 416)
        Me.Controls.Add(Me.SplitContainer1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "CustomerList"
        Me.Text = " Customer List"
        Me.Panel2.ResumeLayout(False)
        CType(Me.CustomerDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TitleBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AccountsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CustomerBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.SplitContainer2.Panel1.ResumeLayout(False)
        Me.SplitContainer2.Panel2.ResumeLayout(False)
        Me.SplitContainer2.ResumeLayout(False)
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel2.ResumeLayout(False)
        Me.SplitContainer1.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents CloneButton As System.Windows.Forms.Button
    Friend WithEvents DeleteButton As System.Windows.Forms.Button
    Friend WithEvents AddButton As System.Windows.Forms.Button
    Friend WithEvents EditButton As System.Windows.Forms.Button
    Friend WithEvents MyDataSet As MainDataSet
    Friend WithEvents CustomerBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents CustomerTableAdapter As MainDataSetTableAdapters.CustomerTableAdapter
    Friend WithEvents CustomerDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents TitleBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents TitleTableAdapter As MainDataSetTableAdapters.TitleTableAdapter
    Friend WithEvents AccountsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents AccountsTableAdapter As MainDataSetTableAdapters.AccountsTableAdapter
    Friend WithEvents SplitContainer2 As System.Windows.Forms.SplitContainer
    Friend WithEvents SplitContainer1 As System.Windows.Forms.SplitContainer
    Friend WithEvents ManageButton As System.Windows.Forms.Button
    Friend WithEvents CustomerDataGridCustomerID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents CustomerDataGridTitleID As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents CustomerDataGridSurName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents CustomerDataGridFirstName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents CustomerDataGridMiddleName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents CustomerDataGridCompanyName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents CustomerDataGridLegalName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents CustomerDataGridPOBox As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents CustomerDataGridPostalCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents CustomerDataGridEstate As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents CustomerDataGridRoad As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents CustomerDataGridTown As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents CustomerDataGridTel As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents CustomerDataGridFax As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents CustomerDataGridEmail As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents CustomerDataGridWebsite As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents CustomerDataGridIDNo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents CustomerDataGridLeaseStart As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents CustomerDataGridLeaseEnd As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents CustomerDataGridRatesDue As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents CustomerDataGridAcRecievableID As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents CustomerDataGridActive As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents CustomerDataGridARID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents CustomerDataGridAROpeningBal As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents CustomerDataGridLastEdited As System.Windows.Forms.DataGridViewTextBoxColumn
End Class
