<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmBalanceSheet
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmBalanceSheet))
        Me.crViewer = New CrystalDecisions.Windows.Forms.CrystalReportViewer()
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
        Me.btnExportExcel = New System.Windows.Forms.Button()
        Me.AnalysisBtn = New System.Windows.Forms.Button()
        Me.CloseBtn = New System.Windows.Forms.Button()
        Me.LoadReportButton = New System.Windows.Forms.Button()
        Me.EndDateDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.EndDateLabel = New System.Windows.Forms.Label()
        Me.GrantLabel = New System.Windows.Forms.Label()
        Me.GrantComboBox = New System.Windows.Forms.ComboBox()
        Me.MyTabTabControl = New System.Windows.Forms.TabControl()
        Me.StatementTabPage = New System.Windows.Forms.TabPage()
        Me.AnalysisTabPage = New System.Windows.Forms.TabPage()
        Me.PeriodicAnalysisTabPage = New System.Windows.Forms.TabPage()
        Me.FlowLayoutPanel1 = New System.Windows.Forms.FlowLayoutPanel()
        Me.MyDataSet = New ChurchManagement.MainDataSet()
        Me.AcBSTypeBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.AcBSTypeTableAdapter = New ChurchManagement.MainDataSetTableAdapters.AcBSTypeTableAdapter()
        Me.AccountsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.AccountsTableAdapter = New ChurchManagement.MainDataSetTableAdapters.AccountsTableAdapter()
        Me.AccountTypeBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.AccountTypeTableAdapter = New ChurchManagement.MainDataSetTableAdapters.AccountTypeTableAdapter()
        Me.AcHeadingBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.AcHeadingTableAdapter = New ChurchManagement.MainDataSetTableAdapters.AcHeadingTableAdapter()
        Me.ActPostingBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.ActPostingTableAdapter = New ChurchManagement.MainDataSetTableAdapters.ActPostingTableAdapter()
        Me.AuditTrailBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.AuditTrailTableAdapter = New ChurchManagement.MainDataSetTableAdapters.AuditTrailTableAdapter()
        Me.ClassOfTransBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.ClassOfTransTableAdapter = New ChurchManagement.MainDataSetTableAdapters.ClassOfTransTableAdapter()
        Me.CompanyInfoBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.CompanyInfoTableAdapter = New ChurchManagement.MainDataSetTableAdapters.CompanyInfoTableAdapter()
        Me.CurrencyBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.CurrencyTableAdapter = New ChurchManagement.MainDataSetTableAdapters.CurrencyTableAdapter()
        Me.CustomerBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.CustomerTableAdapter = New ChurchManagement.MainDataSetTableAdapters.CustomerTableAdapter()
        Me.DrCrBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DrCrTableAdapter = New ChurchManagement.MainDataSetTableAdapters.DrCrTableAdapter()
        Me.JournalBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.JournalTableAdapter = New ChurchManagement.MainDataSetTableAdapters.JournalTableAdapter()
        Me.ProviderBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.ProviderTableAdapter = New ChurchManagement.MainDataSetTableAdapters.ProviderTableAdapter()
        Me.TaxCodeBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.TaxCodeTableAdapter = New ChurchManagement.MainDataSetTableAdapters.TaxCodeTableAdapter()
        Me.TransTypeBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.TransTypeTableAdapter = New ChurchManagement.MainDataSetTableAdapters.TransTypeTableAdapter()
        CType(Me.SplitContainer1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.Panel2.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        Me.MyTabTabControl.SuspendLayout()
        Me.StatementTabPage.SuspendLayout()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AcBSTypeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AccountsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AccountTypeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AcHeadingBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ActPostingBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AuditTrailBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ClassOfTransBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CompanyInfoBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CurrencyBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CustomerBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DrCrBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.JournalBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ProviderBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TaxCodeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TransTypeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'crViewer
        '
        Me.crViewer.ActiveViewIndex = -1
        Me.crViewer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.crViewer.Cursor = System.Windows.Forms.Cursors.Default
        Me.crViewer.Dock = System.Windows.Forms.DockStyle.Fill
        Me.crViewer.Location = New System.Drawing.Point(3, 3)
        Me.crViewer.Name = "crViewer"
        Me.crViewer.SelectionFormula = ""
        Me.crViewer.ShowGroupTreeButton = False
        Me.crViewer.Size = New System.Drawing.Size(744, 324)
        Me.crViewer.TabIndex = 0
        Me.crViewer.ToolPanelView = CrystalDecisions.Windows.Forms.ToolPanelViewType.None
        Me.crViewer.ViewTimeSelectionFormula = ""
        '
        'SplitContainer1
        '
        Me.SplitContainer1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.SplitContainer1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SplitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel1
        Me.SplitContainer1.IsSplitterFixed = True
        Me.SplitContainer1.Location = New System.Drawing.Point(0, 0)
        Me.SplitContainer1.Name = "SplitContainer1"
        Me.SplitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal
        '
        'SplitContainer1.Panel1
        '
        Me.SplitContainer1.Panel1.Controls.Add(Me.FlowLayoutPanel1)
        Me.SplitContainer1.Panel1.Controls.Add(Me.btnExportExcel)
        Me.SplitContainer1.Panel1.Controls.Add(Me.AnalysisBtn)
        Me.SplitContainer1.Panel1.Controls.Add(Me.CloseBtn)
        Me.SplitContainer1.Panel1.Controls.Add(Me.LoadReportButton)
        Me.SplitContainer1.Panel1.Controls.Add(Me.EndDateDateTimePicker)
        Me.SplitContainer1.Panel1.Controls.Add(Me.EndDateLabel)
        Me.SplitContainer1.Panel1.Controls.Add(Me.GrantLabel)
        Me.SplitContainer1.Panel1.Controls.Add(Me.GrantComboBox)
        '
        'SplitContainer1.Panel2
        '
        Me.SplitContainer1.Panel2.Controls.Add(Me.MyTabTabControl)
        Me.SplitContainer1.Size = New System.Drawing.Size(760, 475)
        Me.SplitContainer1.SplitterDistance = 113
        Me.SplitContainer1.TabIndex = 1
        '
        'btnExportExcel
        '
        Me.btnExportExcel.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnExportExcel.BackColor = System.Drawing.Color.CadetBlue
        Me.btnExportExcel.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnExportExcel.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.btnExportExcel.Location = New System.Drawing.Point(403, 74)
        Me.btnExportExcel.Name = "btnExportExcel"
        Me.btnExportExcel.Size = New System.Drawing.Size(113, 23)
        Me.btnExportExcel.TabIndex = 259
        Me.btnExportExcel.Text = "ExportExcel"
        Me.btnExportExcel.UseVisualStyleBackColor = False
        '
        'AnalysisBtn
        '
        Me.AnalysisBtn.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.AnalysisBtn.BackColor = System.Drawing.Color.DeepSkyBlue
        Me.AnalysisBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.AnalysisBtn.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.AnalysisBtn.Location = New System.Drawing.Point(168, 74)
        Me.AnalysisBtn.Name = "AnalysisBtn"
        Me.AnalysisBtn.Size = New System.Drawing.Size(113, 23)
        Me.AnalysisBtn.TabIndex = 258
        Me.AnalysisBtn.Text = "DataAnalysis"
        Me.AnalysisBtn.UseVisualStyleBackColor = False
        '
        'CloseBtn
        '
        Me.CloseBtn.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.CloseBtn.BackColor = System.Drawing.Color.Crimson
        Me.CloseBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.CloseBtn.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.CloseBtn.Location = New System.Drawing.Point(287, 74)
        Me.CloseBtn.Name = "CloseBtn"
        Me.CloseBtn.Size = New System.Drawing.Size(110, 23)
        Me.CloseBtn.TabIndex = 175
        Me.CloseBtn.Text = "Close"
        Me.CloseBtn.UseVisualStyleBackColor = False
        '
        'LoadReportButton
        '
        Me.LoadReportButton.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.LoadReportButton.BackColor = System.Drawing.Color.MediumSeaGreen
        Me.LoadReportButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.LoadReportButton.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.LoadReportButton.Location = New System.Drawing.Point(15, 74)
        Me.LoadReportButton.Name = "LoadReportButton"
        Me.LoadReportButton.Size = New System.Drawing.Size(113, 23)
        Me.LoadReportButton.TabIndex = 174
        Me.LoadReportButton.Text = "Load"
        Me.LoadReportButton.UseVisualStyleBackColor = False
        '
        'EndDateDateTimePicker
        '
        Me.EndDateDateTimePicker.CustomFormat = "dd-MMM-yyyy"
        Me.EndDateDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.EndDateDateTimePicker.Location = New System.Drawing.Point(108, 34)
        Me.EndDateDateTimePicker.Name = "EndDateDateTimePicker"
        Me.EndDateDateTimePicker.Size = New System.Drawing.Size(173, 20)
        Me.EndDateDateTimePicker.TabIndex = 172
        '
        'EndDateLabel
        '
        Me.EndDateLabel.AutoSize = True
        Me.EndDateLabel.Location = New System.Drawing.Point(12, 40)
        Me.EndDateLabel.Name = "EndDateLabel"
        Me.EndDateLabel.Size = New System.Drawing.Size(60, 13)
        Me.EndDateLabel.TabIndex = 173
        Me.EndDateLabel.Text = "As at Date:"
        '
        'GrantLabel
        '
        Me.GrantLabel.AutoSize = True
        Me.GrantLabel.Location = New System.Drawing.Point(12, 9)
        Me.GrantLabel.Name = "GrantLabel"
        Me.GrantLabel.Size = New System.Drawing.Size(90, 13)
        Me.GrantLabel.TabIndex = 171
        Me.GrantLabel.Text = "Analytical/Ageing"
        '
        'GrantComboBox
        '
        Me.GrantComboBox.FormattingEnabled = True
        Me.GrantComboBox.Items.AddRange(New Object() {"Normal", "Grouped by Years", "Grouped by Months"})
        Me.GrantComboBox.Location = New System.Drawing.Point(108, 6)
        Me.GrantComboBox.Name = "GrantComboBox"
        Me.GrantComboBox.Size = New System.Drawing.Size(173, 21)
        Me.GrantComboBox.TabIndex = 170
        Me.GrantComboBox.Text = "Normal"
        '
        'MyTabTabControl
        '
        Me.MyTabTabControl.Controls.Add(Me.StatementTabPage)
        Me.MyTabTabControl.Controls.Add(Me.AnalysisTabPage)
        Me.MyTabTabControl.Controls.Add(Me.PeriodicAnalysisTabPage)
        Me.MyTabTabControl.Dock = System.Windows.Forms.DockStyle.Fill
        Me.MyTabTabControl.Location = New System.Drawing.Point(0, 0)
        Me.MyTabTabControl.Name = "MyTabTabControl"
        Me.MyTabTabControl.SelectedIndex = 0
        Me.MyTabTabControl.Size = New System.Drawing.Size(758, 356)
        Me.MyTabTabControl.TabIndex = 0
        '
        'StatementTabPage
        '
        Me.StatementTabPage.Controls.Add(Me.crViewer)
        Me.StatementTabPage.Location = New System.Drawing.Point(4, 22)
        Me.StatementTabPage.Name = "StatementTabPage"
        Me.StatementTabPage.Padding = New System.Windows.Forms.Padding(3)
        Me.StatementTabPage.Size = New System.Drawing.Size(750, 330)
        Me.StatementTabPage.TabIndex = 0
        Me.StatementTabPage.Text = "Statement"
        Me.StatementTabPage.UseVisualStyleBackColor = True
        '
        'AnalysisTabPage
        '
        Me.AnalysisTabPage.Location = New System.Drawing.Point(4, 22)
        Me.AnalysisTabPage.Name = "AnalysisTabPage"
        Me.AnalysisTabPage.Padding = New System.Windows.Forms.Padding(3)
        Me.AnalysisTabPage.Size = New System.Drawing.Size(750, 330)
        Me.AnalysisTabPage.TabIndex = 1
        Me.AnalysisTabPage.Text = "Analysis Statement"
        Me.AnalysisTabPage.UseVisualStyleBackColor = True
        '
        'PeriodicAnalysisTabPage
        '
        Me.PeriodicAnalysisTabPage.Location = New System.Drawing.Point(4, 22)
        Me.PeriodicAnalysisTabPage.Name = "PeriodicAnalysisTabPage"
        Me.PeriodicAnalysisTabPage.Size = New System.Drawing.Size(750, 330)
        Me.PeriodicAnalysisTabPage.TabIndex = 2
        Me.PeriodicAnalysisTabPage.Text = "Periodic Analysis"
        Me.PeriodicAnalysisTabPage.UseVisualStyleBackColor = True
        '
        'FlowLayoutPanel1
        '
        Me.FlowLayoutPanel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.FlowLayoutPanel1.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!)
        Me.FlowLayoutPanel1.Location = New System.Drawing.Point(287, 6)
        Me.FlowLayoutPanel1.Name = "FlowLayoutPanel1"
        Me.FlowLayoutPanel1.Size = New System.Drawing.Size(335, 62)
        Me.FlowLayoutPanel1.TabIndex = 260
        '
        'MyDataSet
        '
        Me.MyDataSet.DataSetName = "MainDataSet"
        Me.MyDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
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
        'AccountsBindingSource
        '
        Me.AccountsBindingSource.DataMember = "Accounts"
        Me.AccountsBindingSource.DataSource = Me.MyDataSet
        '
        'AccountsTableAdapter
        '
        Me.AccountsTableAdapter.ClearBeforeFill = True
        '
        'AccountTypeBindingSource
        '
        Me.AccountTypeBindingSource.DataMember = "AccountType"
        Me.AccountTypeBindingSource.DataSource = Me.MyDataSet
        '
        'AccountTypeTableAdapter
        '
        Me.AccountTypeTableAdapter.ClearBeforeFill = True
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
        'ActPostingBindingSource
        '
        Me.ActPostingBindingSource.DataMember = "ActPosting"
        Me.ActPostingBindingSource.DataSource = Me.MyDataSet
        '
        'ActPostingTableAdapter
        '
        Me.ActPostingTableAdapter.ClearBeforeFill = True
        '
        'AuditTrailBindingSource
        '
        Me.AuditTrailBindingSource.DataMember = "AuditTrail"
        Me.AuditTrailBindingSource.DataSource = Me.MyDataSet
        '
        'AuditTrailTableAdapter
        '
        Me.AuditTrailTableAdapter.ClearBeforeFill = True
        '
        'ClassOfTransBindingSource
        '
        Me.ClassOfTransBindingSource.DataMember = "ClassOfTrans"
        Me.ClassOfTransBindingSource.DataSource = Me.MyDataSet
        '
        'ClassOfTransTableAdapter
        '
        Me.ClassOfTransTableAdapter.ClearBeforeFill = True
        '
        'CompanyInfoBindingSource
        '
        Me.CompanyInfoBindingSource.DataMember = "CompanyInfo"
        Me.CompanyInfoBindingSource.DataSource = Me.MyDataSet
        '
        'CompanyInfoTableAdapter
        '
        Me.CompanyInfoTableAdapter.ClearBeforeFill = True
        '
        'CurrencyBindingSource
        '
        Me.CurrencyBindingSource.DataMember = "Currency"
        Me.CurrencyBindingSource.DataSource = Me.MyDataSet
        '
        'CurrencyTableAdapter
        '
        Me.CurrencyTableAdapter.ClearBeforeFill = True
        '
        'CustomerBindingSource
        '
        Me.CustomerBindingSource.DataMember = "Customer"
        Me.CustomerBindingSource.DataSource = Me.MyDataSet
        '
        'CustomerTableAdapter
        '
        Me.CustomerTableAdapter.ClearBeforeFill = True
        '
        'DrCrBindingSource
        '
        Me.DrCrBindingSource.DataMember = "DrCr"
        Me.DrCrBindingSource.DataSource = Me.MyDataSet
        '
        'DrCrTableAdapter
        '
        Me.DrCrTableAdapter.ClearBeforeFill = True
        '
        'JournalBindingSource
        '
        Me.JournalBindingSource.DataMember = "Journal"
        Me.JournalBindingSource.DataSource = Me.MyDataSet
        '
        'JournalTableAdapter
        '
        Me.JournalTableAdapter.ClearBeforeFill = True
        '
        'ProviderBindingSource
        '
        Me.ProviderBindingSource.DataMember = "Provider"
        Me.ProviderBindingSource.DataSource = Me.MyDataSet
        '
        'ProviderTableAdapter
        '
        Me.ProviderTableAdapter.ClearBeforeFill = True
        '
        'TaxCodeBindingSource
        '
        Me.TaxCodeBindingSource.DataMember = "TaxCode"
        Me.TaxCodeBindingSource.DataSource = Me.MyDataSet
        '
        'TaxCodeTableAdapter
        '
        Me.TaxCodeTableAdapter.ClearBeforeFill = True
        '
        'TransTypeBindingSource
        '
        Me.TransTypeBindingSource.DataMember = "TransType"
        Me.TransTypeBindingSource.DataSource = Me.MyDataSet
        '
        'TransTypeTableAdapter
        '
        Me.TransTypeTableAdapter.ClearBeforeFill = True
        '
        'frmBalanceSheet
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(760, 475)
        Me.Controls.Add(Me.SplitContainer1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "frmBalanceSheet"
        Me.Text = "Stement Of financial Position"
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel1.PerformLayout()
        Me.SplitContainer1.Panel2.ResumeLayout(False)
        CType(Me.SplitContainer1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer1.ResumeLayout(False)
        Me.MyTabTabControl.ResumeLayout(False)
        Me.StatementTabPage.ResumeLayout(False)
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AcBSTypeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AccountsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AccountTypeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AcHeadingBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ActPostingBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AuditTrailBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ClassOfTransBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CompanyInfoBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CurrencyBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CustomerBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DrCrBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.JournalBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ProviderBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TaxCodeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TransTypeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents crViewer As CrystalDecisions.Windows.Forms.CrystalReportViewer
    Friend WithEvents MyDataSet As MainDataSet
    Friend WithEvents AcBSTypeBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents AcBSTypeTableAdapter As MainDataSetTableAdapters.AcBSTypeTableAdapter
    Friend WithEvents AccountsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents AccountsTableAdapter As MainDataSetTableAdapters.AccountsTableAdapter
    Friend WithEvents AccountTypeBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents AccountTypeTableAdapter As MainDataSetTableAdapters.AccountTypeTableAdapter
    Friend WithEvents AcHeadingBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents AcHeadingTableAdapter As MainDataSetTableAdapters.AcHeadingTableAdapter
    Friend WithEvents ActPostingBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ActPostingTableAdapter As MainDataSetTableAdapters.ActPostingTableAdapter
    Friend WithEvents AuditTrailBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents AuditTrailTableAdapter As MainDataSetTableAdapters.AuditTrailTableAdapter
    Friend WithEvents ClassOfTransBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ClassOfTransTableAdapter As MainDataSetTableAdapters.ClassOfTransTableAdapter
    Friend WithEvents CompanyInfoBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents CompanyInfoTableAdapter As MainDataSetTableAdapters.CompanyInfoTableAdapter
    Friend WithEvents CurrencyBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents CurrencyTableAdapter As MainDataSetTableAdapters.CurrencyTableAdapter
    Friend WithEvents CustomerBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents CustomerTableAdapter As MainDataSetTableAdapters.CustomerTableAdapter
    Friend WithEvents DrCrBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents DrCrTableAdapter As MainDataSetTableAdapters.DrCrTableAdapter
    Friend WithEvents JournalBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents JournalTableAdapter As MainDataSetTableAdapters.JournalTableAdapter
    Friend WithEvents ProviderBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ProviderTableAdapter As MainDataSetTableAdapters.ProviderTableAdapter
    Friend WithEvents TaxCodeBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents TaxCodeTableAdapter As MainDataSetTableAdapters.TaxCodeTableAdapter
    Friend WithEvents TransTypeBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents TransTypeTableAdapter As MainDataSetTableAdapters.TransTypeTableAdapter
    Friend WithEvents SplitContainer1 As System.Windows.Forms.SplitContainer
    Friend WithEvents CloseBtn As System.Windows.Forms.Button
    Friend WithEvents LoadReportButton As System.Windows.Forms.Button
    Friend WithEvents EndDateDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents EndDateLabel As System.Windows.Forms.Label
    Friend WithEvents GrantLabel As System.Windows.Forms.Label
    Friend WithEvents GrantComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents MyTabTabControl As System.Windows.Forms.TabControl
    Friend WithEvents StatementTabPage As System.Windows.Forms.TabPage
    Friend WithEvents AnalysisTabPage As System.Windows.Forms.TabPage
    Friend WithEvents PeriodicAnalysisTabPage As System.Windows.Forms.TabPage
    Friend WithEvents AnalysisBtn As System.Windows.Forms.Button
    Friend WithEvents btnExportExcel As System.Windows.Forms.Button
    Friend WithEvents FlowLayoutPanel1 As System.Windows.Forms.FlowLayoutPanel
End Class
