<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class AccountsList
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(AccountsList))
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.SplitContainer2 = New System.Windows.Forms.SplitContainer()
        Me.AddButton = New System.Windows.Forms.Button()
        Me.CloneButton = New System.Windows.Forms.Button()
        Me.EditButton = New System.Windows.Forms.Button()
        Me.DeleteButton = New System.Windows.Forms.Button()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.AccountsDataGridView = New System.Windows.Forms.DataGridView()
        Me.AccountsDataGridAccountID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.AccountsDataGridAccountNo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.AccountsDataGridAccount = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.AccountsDataGridDescription = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.AccountsDataGridAccountTypeID = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.AccountTypeBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.MyDataSet = New ChurchManagement.MainDataSet()
        Me.AccountsDataGridSubAccount = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.AccountsDataGridMainAccount = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.AccountsDataGridActive = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.AccountsDataGridBankAcNo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.AccountsDataGridBank = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.AccountsDataGridOpeningBal = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.AccountsDataGridBalDate = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.AccountsDataGridNotes = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.AccountsDataGridTaxID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.AccountsDataGridLastUpdated = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DgridReservedAc = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.AccountsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.AccountsTableAdapter = New ChurchManagement.MainDataSetTableAdapters.AccountsTableAdapter()
        Me.AccountTypeTableAdapter = New ChurchManagement.MainDataSetTableAdapters.AccountTypeTableAdapter()
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
        Me.AcHeadingBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.AcHeadingTableAdapter = New ChurchManagement.MainDataSetTableAdapters.AcHeadingTableAdapter()
        Me.AcBSTypeBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.AcBSTypeTableAdapter = New ChurchManagement.MainDataSetTableAdapters.AcBSTypeTableAdapter()
        Me.dgvContextMenu = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.EditToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.TransactionsToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ReportToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.Panel1.SuspendLayout()
        Me.SplitContainer2.Panel1.SuspendLayout()
        Me.SplitContainer2.Panel2.SuspendLayout()
        Me.SplitContainer2.SuspendLayout()
        Me.Panel2.SuspendLayout()
        CType(Me.AccountsDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AccountTypeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AccountsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.Panel2.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        CType(Me.AcHeadingBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AcBSTypeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.dgvContextMenu.SuspendLayout()
        Me.SuspendLayout()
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
        Me.SplitContainer2.Panel1.AutoScroll = True
        Me.SplitContainer2.Panel1.Controls.Add(Me.AddButton)
        Me.SplitContainer2.Panel1.Controls.Add(Me.CloneButton)
        Me.SplitContainer2.Panel1.Controls.Add(Me.EditButton)
        '
        'SplitContainer2.Panel2
        '
        Me.SplitContainer2.Panel2.Controls.Add(Me.DeleteButton)
        Me.SplitContainer2.Size = New System.Drawing.Size(94, 412)
        Me.SplitContainer2.SplitterDistance = 342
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
        'Panel2
        '
        Me.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Panel2.Controls.Add(Me.AccountsDataGridView)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel2.Location = New System.Drawing.Point(0, 0)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(640, 416)
        Me.Panel2.TabIndex = 0
        '
        'AccountsDataGridView
        '
        Me.AccountsDataGridView.AllowUserToAddRows = False
        Me.AccountsDataGridView.AllowUserToDeleteRows = False
        Me.AccountsDataGridView.AllowUserToOrderColumns = True
        Me.AccountsDataGridView.AutoGenerateColumns = False
        Me.AccountsDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.AccountsDataGridAccountID, Me.AccountsDataGridAccountNo, Me.AccountsDataGridAccount, Me.AccountsDataGridDescription, Me.AccountsDataGridAccountTypeID, Me.AccountsDataGridSubAccount, Me.AccountsDataGridMainAccount, Me.AccountsDataGridActive, Me.AccountsDataGridBankAcNo, Me.AccountsDataGridBank, Me.AccountsDataGridOpeningBal, Me.AccountsDataGridBalDate, Me.AccountsDataGridNotes, Me.AccountsDataGridTaxID, Me.AccountsDataGridLastUpdated, Me.DgridReservedAc})
        Me.AccountsDataGridView.DataSource = Me.AccountsBindingSource
        Me.AccountsDataGridView.Dock = System.Windows.Forms.DockStyle.Fill
        Me.AccountsDataGridView.Location = New System.Drawing.Point(0, 0)
        Me.AccountsDataGridView.Name = "AccountsDataGridView"
        Me.AccountsDataGridView.ReadOnly = True
        Me.AccountsDataGridView.RowHeadersVisible = False
        Me.AccountsDataGridView.Size = New System.Drawing.Size(636, 412)
        Me.AccountsDataGridView.TabIndex = 0
        '
        'AccountsDataGridAccountID
        '
        Me.AccountsDataGridAccountID.DataPropertyName = "AccountID"
        Me.AccountsDataGridAccountID.HeaderText = "AccountID"
        Me.AccountsDataGridAccountID.Name = "AccountsDataGridAccountID"
        Me.AccountsDataGridAccountID.ReadOnly = True
        Me.AccountsDataGridAccountID.Visible = False
        '
        'AccountsDataGridAccountNo
        '
        Me.AccountsDataGridAccountNo.DataPropertyName = "AccountNo"
        Me.AccountsDataGridAccountNo.HeaderText = "Account No"
        Me.AccountsDataGridAccountNo.Name = "AccountsDataGridAccountNo"
        Me.AccountsDataGridAccountNo.ReadOnly = True
        Me.AccountsDataGridAccountNo.Width = 130
        '
        'AccountsDataGridAccount
        '
        Me.AccountsDataGridAccount.DataPropertyName = "Account"
        Me.AccountsDataGridAccount.HeaderText = "Account"
        Me.AccountsDataGridAccount.Name = "AccountsDataGridAccount"
        Me.AccountsDataGridAccount.ReadOnly = True
        Me.AccountsDataGridAccount.Width = 150
        '
        'AccountsDataGridDescription
        '
        Me.AccountsDataGridDescription.DataPropertyName = "Description"
        Me.AccountsDataGridDescription.HeaderText = "Description"
        Me.AccountsDataGridDescription.Name = "AccountsDataGridDescription"
        Me.AccountsDataGridDescription.ReadOnly = True
        Me.AccountsDataGridDescription.Width = 200
        '
        'AccountsDataGridAccountTypeID
        '
        Me.AccountsDataGridAccountTypeID.DataPropertyName = "AccountTypeID"
        Me.AccountsDataGridAccountTypeID.DataSource = Me.AccountTypeBindingSource
        Me.AccountsDataGridAccountTypeID.DisplayMember = "AccountType"
        Me.AccountsDataGridAccountTypeID.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.[Nothing]
        Me.AccountsDataGridAccountTypeID.HeaderText = "Account Type"
        Me.AccountsDataGridAccountTypeID.Name = "AccountsDataGridAccountTypeID"
        Me.AccountsDataGridAccountTypeID.ReadOnly = True
        Me.AccountsDataGridAccountTypeID.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.AccountsDataGridAccountTypeID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.AccountsDataGridAccountTypeID.ValueMember = "AccountTypeID"
        Me.AccountsDataGridAccountTypeID.Width = 130
        '
        'AccountTypeBindingSource
        '
        Me.AccountTypeBindingSource.DataMember = "AccountType"
        Me.AccountTypeBindingSource.DataSource = Me.MyDataSet
        '
        'MyDataSet
        '
        Me.MyDataSet.DataSetName = "MainDataSet"
        Me.MyDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'AccountsDataGridSubAccount
        '
        Me.AccountsDataGridSubAccount.DataPropertyName = "SubAccount"
        Me.AccountsDataGridSubAccount.HeaderText = "Sub-Account"
        Me.AccountsDataGridSubAccount.Name = "AccountsDataGridSubAccount"
        Me.AccountsDataGridSubAccount.ReadOnly = True
        Me.AccountsDataGridSubAccount.Width = 80
        '
        'AccountsDataGridMainAccount
        '
        Me.AccountsDataGridMainAccount.DataPropertyName = "MainAccount"
        DataGridViewCellStyle1.NullValue = "0"
        Me.AccountsDataGridMainAccount.DefaultCellStyle = DataGridViewCellStyle1
        Me.AccountsDataGridMainAccount.HeaderText = "MainAccount"
        Me.AccountsDataGridMainAccount.Name = "AccountsDataGridMainAccount"
        Me.AccountsDataGridMainAccount.ReadOnly = True
        Me.AccountsDataGridMainAccount.Visible = False
        '
        'AccountsDataGridActive
        '
        Me.AccountsDataGridActive.DataPropertyName = "Active"
        Me.AccountsDataGridActive.HeaderText = "Active"
        Me.AccountsDataGridActive.Name = "AccountsDataGridActive"
        Me.AccountsDataGridActive.ReadOnly = True
        Me.AccountsDataGridActive.Visible = False
        '
        'AccountsDataGridBankAcNo
        '
        Me.AccountsDataGridBankAcNo.DataPropertyName = "BankAcNo"
        Me.AccountsDataGridBankAcNo.HeaderText = "Bank Ac No"
        Me.AccountsDataGridBankAcNo.Name = "AccountsDataGridBankAcNo"
        Me.AccountsDataGridBankAcNo.ReadOnly = True
        Me.AccountsDataGridBankAcNo.Width = 130
        '
        'AccountsDataGridBank
        '
        Me.AccountsDataGridBank.DataPropertyName = "Bank"
        Me.AccountsDataGridBank.HeaderText = "Bank"
        Me.AccountsDataGridBank.Name = "AccountsDataGridBank"
        Me.AccountsDataGridBank.ReadOnly = True
        Me.AccountsDataGridBank.Width = 150
        '
        'AccountsDataGridOpeningBal
        '
        Me.AccountsDataGridOpeningBal.DataPropertyName = "OpeningBal"
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle2.Format = "N2"
        DataGridViewCellStyle2.NullValue = "0.00"
        Me.AccountsDataGridOpeningBal.DefaultCellStyle = DataGridViewCellStyle2
        Me.AccountsDataGridOpeningBal.HeaderText = "Opening Bal"
        Me.AccountsDataGridOpeningBal.Name = "AccountsDataGridOpeningBal"
        Me.AccountsDataGridOpeningBal.ReadOnly = True
        '
        'AccountsDataGridBalDate
        '
        Me.AccountsDataGridBalDate.DataPropertyName = "BalDate"
        DataGridViewCellStyle3.Format = "d"
        Me.AccountsDataGridBalDate.DefaultCellStyle = DataGridViewCellStyle3
        Me.AccountsDataGridBalDate.HeaderText = "Balance Date"
        Me.AccountsDataGridBalDate.Name = "AccountsDataGridBalDate"
        Me.AccountsDataGridBalDate.ReadOnly = True
        '
        'AccountsDataGridNotes
        '
        Me.AccountsDataGridNotes.DataPropertyName = "Notes"
        Me.AccountsDataGridNotes.HeaderText = "Notes"
        Me.AccountsDataGridNotes.Name = "AccountsDataGridNotes"
        Me.AccountsDataGridNotes.ReadOnly = True
        Me.AccountsDataGridNotes.Visible = False
        '
        'AccountsDataGridTaxID
        '
        Me.AccountsDataGridTaxID.DataPropertyName = "TaxID"
        DataGridViewCellStyle4.NullValue = "0"
        Me.AccountsDataGridTaxID.DefaultCellStyle = DataGridViewCellStyle4
        Me.AccountsDataGridTaxID.HeaderText = "TaxID"
        Me.AccountsDataGridTaxID.Name = "AccountsDataGridTaxID"
        Me.AccountsDataGridTaxID.ReadOnly = True
        Me.AccountsDataGridTaxID.Visible = False
        '
        'AccountsDataGridLastUpdated
        '
        Me.AccountsDataGridLastUpdated.DataPropertyName = "LastEdited"
        Me.AccountsDataGridLastUpdated.HeaderText = "LastEdited"
        Me.AccountsDataGridLastUpdated.Name = "AccountsDataGridLastUpdated"
        Me.AccountsDataGridLastUpdated.ReadOnly = True
        Me.AccountsDataGridLastUpdated.Visible = False
        '
        'DgridReservedAc
        '
        Me.DgridReservedAc.DataPropertyName = "ReservedAc"
        Me.DgridReservedAc.HeaderText = "ReservedAc"
        Me.DgridReservedAc.Name = "DgridReservedAc"
        Me.DgridReservedAc.ReadOnly = True
        Me.DgridReservedAc.Visible = False
        '
        'AccountsBindingSource
        '
        Me.AccountsBindingSource.DataMember = "Accounts"
        Me.AccountsBindingSource.DataSource = Me.MyDataSet
        '
        'AccountsTableAdapter
        '
        Me.AccountsTableAdapter.ClearBeforeFill = True
        '
        'AccountTypeTableAdapter
        '
        Me.AccountTypeTableAdapter.ClearBeforeFill = True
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
        Me.SplitContainer1.TabIndex = 18
        '
        'AcHeadingBindingSource
        '
        Me.AcHeadingBindingSource.DataMember = "AcHeading"
        Me.AcHeadingBindingSource.DataSource = Me.MyDataSet
        '
        'AcHeadingTableAdapter
        '
        Me.AcHeadingTableAdapter.ClearBeforeFill = True
        '
        'AcBSTypeBindingSource
        '
        Me.AcBSTypeBindingSource.DataMember = "AcBSType"
        Me.AcBSTypeBindingSource.DataSource = Me.MyDataSet
        '
        'AcBSTypeTableAdapter
        '
        Me.AcBSTypeTableAdapter.ClearBeforeFill = True
        '
        'dgvContextMenu
        '
        Me.dgvContextMenu.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.EditToolStripMenuItem, Me.TransactionsToolStripMenuItem, Me.ReportToolStripMenuItem})
        Me.dgvContextMenu.Name = "dgvContextMenu"
        Me.dgvContextMenu.Size = New System.Drawing.Size(147, 70)
        '
        'EditToolStripMenuItem
        '
        Me.EditToolStripMenuItem.Name = "EditToolStripMenuItem"
        Me.EditToolStripMenuItem.Size = New System.Drawing.Size(146, 22)
        Me.EditToolStripMenuItem.Text = "Edit"
        '
        'TransactionsToolStripMenuItem
        '
        Me.TransactionsToolStripMenuItem.Name = "TransactionsToolStripMenuItem"
        Me.TransactionsToolStripMenuItem.Size = New System.Drawing.Size(146, 22)
        Me.TransactionsToolStripMenuItem.Text = "Transactions"
        '
        'ReportToolStripMenuItem
        '
        Me.ReportToolStripMenuItem.Name = "ReportToolStripMenuItem"
        Me.ReportToolStripMenuItem.Size = New System.Drawing.Size(146, 22)
        Me.ReportToolStripMenuItem.Text = "Report"
        Me.ReportToolStripMenuItem.Visible = False
        '
        'AccountsList
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(742, 416)
        Me.Controls.Add(Me.SplitContainer1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MinimumSize = New System.Drawing.Size(500, 400)
        Me.Name = "AccountsList"
        Me.Text = " Accounts List"
        Me.Panel1.ResumeLayout(False)
        Me.SplitContainer2.Panel1.ResumeLayout(False)
        Me.SplitContainer2.Panel2.ResumeLayout(False)
        Me.SplitContainer2.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        CType(Me.AccountsDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AccountTypeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AccountsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel2.ResumeLayout(False)
        Me.SplitContainer1.ResumeLayout(False)
        CType(Me.AcHeadingBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AcBSTypeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.dgvContextMenu.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents CloneButton As System.Windows.Forms.Button
    Friend WithEvents DeleteButton As System.Windows.Forms.Button
    Friend WithEvents AddButton As System.Windows.Forms.Button
    Friend WithEvents EditButton As System.Windows.Forms.Button
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents MyDataSet As MainDataSet
    Friend WithEvents AccountsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents AccountsTableAdapter As MainDataSetTableAdapters.AccountsTableAdapter
    Friend WithEvents AccountsDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents AccountTypeBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents AccountTypeTableAdapter As MainDataSetTableAdapters.AccountTypeTableAdapter
    Friend WithEvents SplitContainer2 As System.Windows.Forms.SplitContainer
    Friend WithEvents SplitContainer1 As System.Windows.Forms.SplitContainer
    Friend WithEvents AcHeadingBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents AcHeadingTableAdapter As MainDataSetTableAdapters.AcHeadingTableAdapter
    Friend WithEvents AcBSTypeBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents AcBSTypeTableAdapter As MainDataSetTableAdapters.AcBSTypeTableAdapter
    Friend WithEvents dgvContextMenu As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents EditToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents TransactionsToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents ReportToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents AccountsDataGridAccountID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents AccountsDataGridAccountNo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents AccountsDataGridAccount As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents AccountsDataGridDescription As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents AccountsDataGridAccountTypeID As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents AccountsDataGridSubAccount As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents AccountsDataGridMainAccount As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents AccountsDataGridActive As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents AccountsDataGridBankAcNo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents AccountsDataGridBank As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents AccountsDataGridOpeningBal As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents AccountsDataGridBalDate As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents AccountsDataGridNotes As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents AccountsDataGridTaxID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents AccountsDataGridLastUpdated As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DgridReservedAc As System.Windows.Forms.DataGridViewCheckBoxColumn
End Class
