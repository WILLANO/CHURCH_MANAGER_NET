Imports ChurchManagement
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ReconciliationType
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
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
        Me.ReconDataGridView = New System.Windows.Forms.DataGridView()
        Me.dgridActPostID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgridType = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.ReconciliationTypeBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.MyDataSet = New MainDataSet()
        Me.dgridDescription = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgridAmount = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgridDrCr = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.dgridTransTypeID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgridReconciled = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.dgridAccountID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ActPostingBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.BalanceDiffTextBox = New System.Windows.Forms.TextBox()
        Me.OKButton = New System.Windows.Forms.Button()
        Me.CloseButton = New System.Windows.Forms.Button()
        Me.ReconciliationTypeTableAdapter = New MainDataSetTableAdapters.ReconciliationTypeTableAdapter()
        Me.JournalTableAdapter = New MainDataSetTableAdapters.JournalTableAdapter()
        Me.ReconciliationDetailBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.ReconciliationDetailTableAdapter = New MainDataSetTableAdapters.ReconciliationDetailTableAdapter()
        Me.TableAdapterManager = New MainDataSetTableAdapters.TableAdapterManager()
        Me.ActPostingTableAdapter = New MainDataSetTableAdapters.ActPostingTableAdapter()
        CType(Me.ReconDataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ReconciliationTypeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ActPostingBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.Panel2.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        CType(Me.ReconciliationDetailBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'ReconDataGridView
        '
        Me.ReconDataGridView.AutoGenerateColumns = False
        Me.ReconDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.ReconDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.dgridActPostID, Me.dgridType, Me.dgridDescription, Me.dgridAmount, Me.dgridDrCr, Me.dgridTransTypeID, Me.dgridReconciled, Me.dgridAccountID})
        Me.ReconDataGridView.DataSource = Me.ActPostingBindingSource
        Me.ReconDataGridView.Dock = System.Windows.Forms.DockStyle.Fill
        Me.ReconDataGridView.Location = New System.Drawing.Point(0, 0)
        Me.ReconDataGridView.Name = "ReconDataGridView"
        Me.ReconDataGridView.RowHeadersVisible = False
        Me.ReconDataGridView.Size = New System.Drawing.Size(586, 257)
        Me.ReconDataGridView.TabIndex = 0
        '
        'dgridActPostID
        '
        Me.dgridActPostID.DataPropertyName = "ActPostID"
        Me.dgridActPostID.HeaderText = "ActPostID"
        Me.dgridActPostID.Name = "dgridActPostID"
        Me.dgridActPostID.Visible = False
        '
        'dgridType
        '
        Me.dgridType.DataSource = Me.ReconciliationTypeBindingSource
        Me.dgridType.DisplayMember = "ReconciliationType"
        Me.dgridType.HeaderText = "Type"
        Me.dgridType.Name = "dgridType"
        Me.dgridType.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgridType.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.dgridType.ValueMember = "ReconciliationTypeID"
        Me.dgridType.Width = 150
        '
        'ReconciliationTypeBindingSource
        '
        Me.ReconciliationTypeBindingSource.DataMember = "ReconciliationType"
        Me.ReconciliationTypeBindingSource.DataSource = Me.MyDataSet
        '
        'MyDataSet
        '
        Me.MyDataSet.DataSetName = "MainDataSet"
        Me.MyDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'dgridDescription
        '
        Me.dgridDescription.DataPropertyName = "Description"
        Me.dgridDescription.HeaderText = "Description"
        Me.dgridDescription.Name = "dgridDescription"
        Me.dgridDescription.Width = 200
        '
        'dgridAmount
        '
        Me.dgridAmount.DataPropertyName = "Amount"
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle1.Format = "N2"
        DataGridViewCellStyle1.NullValue = "0.00"
        Me.dgridAmount.DefaultCellStyle = DataGridViewCellStyle1
        Me.dgridAmount.HeaderText = "Amount"
        Me.dgridAmount.Name = "dgridAmount"
        '
        'dgridDrCr
        '
        Me.dgridDrCr.HeaderText = "Dr/Cr Bank"
        Me.dgridDrCr.Items.AddRange(New Object() {"Non Posting", "Debit (Dr)", "Credit (Cr)"})
        Me.dgridDrCr.Name = "dgridDrCr"
        Me.dgridDrCr.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgridDrCr.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.dgridDrCr.Width = 130
        '
        'dgridTransTypeID
        '
        Me.dgridTransTypeID.DataPropertyName = "TransTypeID"
        Me.dgridTransTypeID.HeaderText = "TransTypeID"
        Me.dgridTransTypeID.Name = "dgridTransTypeID"
        Me.dgridTransTypeID.ReadOnly = True
        Me.dgridTransTypeID.Visible = False
        '
        'dgridReconciled
        '
        Me.dgridReconciled.DataPropertyName = "Reconciled"
        Me.dgridReconciled.HeaderText = "Reconciled"
        Me.dgridReconciled.Name = "dgridReconciled"
        Me.dgridReconciled.ReadOnly = True
        Me.dgridReconciled.Visible = False
        '
        'dgridAccountID
        '
        Me.dgridAccountID.DataPropertyName = "AccountID"
        Me.dgridAccountID.HeaderText = "AccountID"
        Me.dgridAccountID.Name = "dgridAccountID"
        Me.dgridAccountID.ReadOnly = True
        Me.dgridAccountID.Visible = False
        '
        'ActPostingBindingSource
        '
        Me.ActPostingBindingSource.DataMember = "ActPosting"
        Me.ActPostingBindingSource.DataSource = Me.MyDataSet
        '
        'SplitContainer1
        '
        Me.SplitContainer1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SplitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel2
        Me.SplitContainer1.IsSplitterFixed = True
        Me.SplitContainer1.Location = New System.Drawing.Point(0, 0)
        Me.SplitContainer1.Name = "SplitContainer1"
        Me.SplitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal
        '
        'SplitContainer1.Panel1
        '
        Me.SplitContainer1.Panel1.Controls.Add(Me.ReconDataGridView)
        '
        'SplitContainer1.Panel2
        '
        Me.SplitContainer1.Panel2.AutoScroll = True
        Me.SplitContainer1.Panel2.Controls.Add(Me.Label1)
        Me.SplitContainer1.Panel2.Controls.Add(Me.BalanceDiffTextBox)
        Me.SplitContainer1.Panel2.Controls.Add(Me.OKButton)
        Me.SplitContainer1.Panel2.Controls.Add(Me.CloseButton)
        Me.SplitContainer1.Size = New System.Drawing.Size(586, 324)
        Me.SplitContainer1.SplitterDistance = 257
        Me.SplitContainer1.TabIndex = 1
        '
        'Label1
        '
        Me.Label1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(333, 9)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(101, 13)
        Me.Label1.TabIndex = 3
        Me.Label1.Text = "Balance Difference:"
        '
        'BalanceDiffTextBox
        '
        Me.BalanceDiffTextBox.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BalanceDiffTextBox.BackColor = System.Drawing.SystemColors.Window
        Me.BalanceDiffTextBox.Location = New System.Drawing.Point(439, 6)
        Me.BalanceDiffTextBox.Name = "BalanceDiffTextBox"
        Me.BalanceDiffTextBox.ReadOnly = True
        Me.BalanceDiffTextBox.Size = New System.Drawing.Size(132, 20)
        Me.BalanceDiffTextBox.TabIndex = 2
        Me.BalanceDiffTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'OKButton
        '
        Me.OKButton.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.OKButton.Location = New System.Drawing.Point(497, 34)
        Me.OKButton.Name = "OKButton"
        Me.OKButton.Size = New System.Drawing.Size(75, 23)
        Me.OKButton.TabIndex = 1
        Me.OKButton.Text = "&OK"
        Me.OKButton.UseVisualStyleBackColor = True
        '
        'CloseButton
        '
        Me.CloseButton.Location = New System.Drawing.Point(12, 34)
        Me.CloseButton.Name = "CloseButton"
        Me.CloseButton.Size = New System.Drawing.Size(75, 23)
        Me.CloseButton.TabIndex = 0
        Me.CloseButton.Text = "&Cancel"
        Me.CloseButton.UseVisualStyleBackColor = True
        '
        'ReconciliationTypeTableAdapter
        '
        Me.ReconciliationTypeTableAdapter.ClearBeforeFill = True
        '
        'JournalTableAdapter
        '
        Me.JournalTableAdapter.ClearBeforeFill = True
        '
        'ReconciliationDetailBindingSource
        '
        Me.ReconciliationDetailBindingSource.DataMember = "ReconciliationDetail"
        Me.ReconciliationDetailBindingSource.DataSource = Me.MyDataSet
        '
        'ReconciliationDetailTableAdapter
        '
        Me.ReconciliationDetailTableAdapter.ClearBeforeFill = True
        '
        'TableAdapterManager
        '
        Me.TableAdapterManager.AcBSTypeTableAdapter = Nothing
        Me.TableAdapterManager.AccountsTableAdapter = Nothing
        Me.TableAdapterManager.AccountTypeTableAdapter = Nothing
        Me.TableAdapterManager.AcHeadingTableAdapter = Nothing
        Me.TableAdapterManager.ActPostingTableAdapter = Nothing
        Me.TableAdapterManager.AuditTrailTableAdapter = Nothing
        Me.TableAdapterManager.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager.BudgetTableAdapter = Nothing
        Me.TableAdapterManager.ClassOfTransTableAdapter = Nothing
        Me.TableAdapterManager.ClientCategoryTableAdapter = Nothing
        Me.TableAdapterManager.CompanyInfoTableAdapter = Nothing
        Me.TableAdapterManager.CurrencyTableAdapter = Nothing
        Me.TableAdapterManager.CustomerNoteTableAdapter = Nothing
        Me.TableAdapterManager.CustomerOverPaymentTableAdapter = Nothing
        Me.TableAdapterManager.CustomerTableAdapter = Nothing
        Me.TableAdapterManager.DepartmentTableAdapter = Nothing
        Me.TableAdapterManager.DrCrTableAdapter = Nothing
        Me.TableAdapterManager.EmailTableAdapter = Nothing
        Me.TableAdapterManager.FrequencyTableAdapter = Nothing
        Me.TableAdapterManager.FYEndTableAdapter = Nothing
        Me.TableAdapterManager.IntervalsTableAdapter = Nothing
        Me.TableAdapterManager.ItemGroupTableAdapter = Nothing
        Me.TableAdapterManager.ItemsTableAdapter = Nothing
        Me.TableAdapterManager.ItemTypesTableAdapter = Nothing
        Me.TableAdapterManager.JournalBSTableAdapter = Nothing
        Me.TableAdapterManager.JournalPLTableAdapter = Nothing
        Me.TableAdapterManager.JournalTableAdapter = Me.JournalTableAdapter
        Me.TableAdapterManager.JTableNameTableAdapter = Nothing
        Me.TableAdapterManager.LeaseAgreementTableAdapter = Nothing
        Me.TableAdapterManager.LetterTableAdapter = Nothing
        Me.TableAdapterManager.LoginsTableAdapter = Nothing
        Me.TableAdapterManager.NextOfKinTableAdapter = Nothing
        Me.TableAdapterManager.OperationTableAdapter = Nothing
        Me.TableAdapterManager.OtherTableAdapter = Nothing
        Me.TableAdapterManager.PasswordQuizTableAdapter = Nothing
        Me.TableAdapterManager.PaymentDetailsTableAdapter = Nothing
        Me.TableAdapterManager.PaymentTableAdapter = Nothing
        Me.TableAdapterManager.PayrollYearTableAdapter = Nothing
        Me.TableAdapterManager.ProjectTableAdapter = Nothing
        Me.TableAdapterManager.ProviderTableAdapter = Nothing
        Me.TableAdapterManager.PymtMethodTableAdapter = Nothing
        Me.TableAdapterManager.QualificationTableAdapter = Nothing
        Me.TableAdapterManager.ReconciliationDetailTableAdapter = Me.ReconciliationDetailTableAdapter
        Me.TableAdapterManager.ReconciliationTableAdapter = Nothing
        Me.TableAdapterManager.ReconciliationTypeTableAdapter = Me.ReconciliationTypeTableAdapter
        Me.TableAdapterManager.RegistrationTableAdapter = Nothing
        Me.TableAdapterManager.ReminderActionsTableAdapter = Nothing
        Me.TableAdapterManager.RemindersTableAdapter = Nothing
        Me.TableAdapterManager.ReviewerTableAdapter = Nothing
        Me.TableAdapterManager.RoleTableAdapter = Nothing
        Me.TableAdapterManager.SchedulerTableAdapter = Nothing
        Me.TableAdapterManager.SoftwareListTableAdapter = Nothing
        Me.TableAdapterManager.StockTableAdapter = Nothing
        Me.TableAdapterManager.SupplierOverPaymentTableAdapter = Nothing
        Me.TableAdapterManager.TaxCodeTableAdapter = Nothing
        Me.TableAdapterManager.testTableAdapter = Nothing
        Me.TableAdapterManager.TitleTableAdapter = Nothing
        Me.TableAdapterManager.TransTypeTableAdapter = Nothing
        Me.TableAdapterManager.UpdateOrder = MainDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
        Me.TableAdapterManager.UserAppFunctionsTableAdapter = Nothing
        Me.TableAdapterManager.UserBankingTableAdapter = Nothing
        Me.TableAdapterManager.UserCoInfoTableAdapter = Nothing
        Me.TableAdapterManager.UserFinancialsTableAdapter = Nothing
        Me.TableAdapterManager.UserModulesTableAdapter = Nothing
        Me.TableAdapterManager.UserPaymentTableAdapter = Nothing
        Me.TableAdapterManager.UserRecordsTableAdapter = Nothing
        Me.TableAdapterManager.UserRegistrationTableAdapter = Nothing
        Me.TableAdapterManager.UserRoleTableAdapter = Nothing
        Me.TableAdapterManager.UserSellerTableAdapter = Nothing
        Me.TableAdapterManager.UsersTableAdapter = Nothing
        Me.TableAdapterManager.ValuationMethodTableAdapter = Nothing
        '
        'ActPostingTableAdapter
        '
        Me.ActPostingTableAdapter.ClearBeforeFill = True
        '
        'ReconciliationType
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(586, 324)
        Me.Controls.Add(Me.SplitContainer1)
        Me.Name = "ReconciliationType"
        Me.Text = " Reconciliation"
        CType(Me.ReconDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ReconciliationTypeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ActPostingBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel2.ResumeLayout(False)
        Me.SplitContainer1.Panel2.PerformLayout()
        Me.SplitContainer1.ResumeLayout(False)
        CType(Me.ReconciliationDetailBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents ReconDataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents SplitContainer1 As System.Windows.Forms.SplitContainer
    Friend WithEvents MyDataSet As MainDataSet
    Friend WithEvents ReconciliationTypeBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ReconciliationTypeTableAdapter As MainDataSetTableAdapters.ReconciliationTypeTableAdapter
    Friend WithEvents ActPostingBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents JournalTableAdapter As MainDataSetTableAdapters.JournalTableAdapter
    Friend WithEvents OKButton As System.Windows.Forms.Button
    Friend WithEvents CloseButton As System.Windows.Forms.Button
    Friend WithEvents ReconciliationDetailBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ReconciliationDetailTableAdapter As MainDataSetTableAdapters.ReconciliationDetailTableAdapter
    Friend WithEvents TableAdapterManager As MainDataSetTableAdapters.TableAdapterManager
    Friend WithEvents ActPostingTableAdapter As MainDataSetTableAdapters.ActPostingTableAdapter
    Friend WithEvents dgridActPostID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgridType As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents dgridDescription As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgridAmount As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgridDrCr As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents dgridTransTypeID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgridReconciled As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents dgridAccountID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents BalanceDiffTextBox As System.Windows.Forms.TextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
End Class
