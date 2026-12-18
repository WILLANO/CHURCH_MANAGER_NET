<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmPnLsingle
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmPnLsingle))
        Me.crViewer = New CrystalDecisions.Windows.Forms.CrystalReportViewer()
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
        Me.CompanyInfoBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.CompanyInfoTableAdapter = New ChurchManagement.MainDataSetTableAdapters.CompanyInfoTableAdapter()
        Me.DrCrBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DrCrTableAdapter = New ChurchManagement.MainDataSetTableAdapters.DrCrTableAdapter()
        Me.TransTypeBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.TransTypeTableAdapter = New ChurchManagement.MainDataSetTableAdapters.TransTypeTableAdapter()
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
        Me.CloseBtn = New System.Windows.Forms.Button()
        Me.LoadReportButton = New System.Windows.Forms.Button()
        Me.GrantLabel = New System.Windows.Forms.Label()
        Me.GrantComboBox = New System.Windows.Forms.ComboBox()
        Me.EndDateDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.StartDateDateTimePicker = New System.Windows.Forms.DateTimePicker()
        Me.EndDateLabel = New System.Windows.Forms.Label()
        Me.StartDateLabel = New System.Windows.Forms.Label()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AcBSTypeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AccountsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AccountTypeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AcHeadingBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ActPostingBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CompanyInfoBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DrCrBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TransTypeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SplitContainer1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.Panel2.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        Me.SuspendLayout()
        '
        'crViewer
        '
        Me.crViewer.ActiveViewIndex = -1
        Me.crViewer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.crViewer.Cursor = System.Windows.Forms.Cursors.Default
        Me.crViewer.Dock = System.Windows.Forms.DockStyle.Fill
        Me.crViewer.Location = New System.Drawing.Point(0, 0)
        Me.crViewer.Name = "crViewer"
        Me.crViewer.SelectionFormula = ""
        Me.crViewer.ShowGroupTreeButton = False
        Me.crViewer.Size = New System.Drawing.Size(837, 293)
        Me.crViewer.TabIndex = 0
        Me.crViewer.ToolPanelView = CrystalDecisions.Windows.Forms.ToolPanelViewType.None
        Me.crViewer.ViewTimeSelectionFormula = ""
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
        'CompanyInfoBindingSource
        '
        Me.CompanyInfoBindingSource.DataMember = "CompanyInfo"
        Me.CompanyInfoBindingSource.DataSource = Me.MyDataSet
        '
        'CompanyInfoTableAdapter
        '
        Me.CompanyInfoTableAdapter.ClearBeforeFill = True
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
        'TransTypeBindingSource
        '
        Me.TransTypeBindingSource.DataMember = "TransType"
        Me.TransTypeBindingSource.DataSource = Me.MyDataSet
        '
        'TransTypeTableAdapter
        '
        Me.TransTypeTableAdapter.ClearBeforeFill = True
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
        Me.SplitContainer1.Panel1.Controls.Add(Me.CloseBtn)
        Me.SplitContainer1.Panel1.Controls.Add(Me.LoadReportButton)
        Me.SplitContainer1.Panel1.Controls.Add(Me.GrantLabel)
        Me.SplitContainer1.Panel1.Controls.Add(Me.GrantComboBox)
        Me.SplitContainer1.Panel1.Controls.Add(Me.EndDateDateTimePicker)
        Me.SplitContainer1.Panel1.Controls.Add(Me.StartDateDateTimePicker)
        Me.SplitContainer1.Panel1.Controls.Add(Me.EndDateLabel)
        Me.SplitContainer1.Panel1.Controls.Add(Me.StartDateLabel)
        '
        'SplitContainer1.Panel2
        '
        Me.SplitContainer1.Panel2.Controls.Add(Me.crViewer)
        Me.SplitContainer1.Size = New System.Drawing.Size(839, 400)
        Me.SplitContainer1.SplitterDistance = 101
        Me.SplitContainer1.TabIndex = 1
        '
        'CloseBtn
        '
        Me.CloseBtn.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.CloseBtn.BackColor = System.Drawing.Color.Crimson
        Me.CloseBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.CloseBtn.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.CloseBtn.Location = New System.Drawing.Point(379, 68)
        Me.CloseBtn.Name = "CloseBtn"
        Me.CloseBtn.Size = New System.Drawing.Size(110, 23)
        Me.CloseBtn.TabIndex = 181
        Me.CloseBtn.Text = "Close"
        Me.CloseBtn.UseVisualStyleBackColor = False
        '
        'LoadReportButton
        '
        Me.LoadReportButton.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.LoadReportButton.BackColor = System.Drawing.Color.MediumSeaGreen
        Me.LoadReportButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.LoadReportButton.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.LoadReportButton.Location = New System.Drawing.Point(251, 68)
        Me.LoadReportButton.Name = "LoadReportButton"
        Me.LoadReportButton.Size = New System.Drawing.Size(113, 23)
        Me.LoadReportButton.TabIndex = 180
        Me.LoadReportButton.Text = "Load"
        Me.LoadReportButton.UseVisualStyleBackColor = False
        '
        'GrantLabel
        '
        Me.GrantLabel.AutoSize = True
        Me.GrantLabel.Location = New System.Drawing.Point(8, 15)
        Me.GrantLabel.Name = "GrantLabel"
        Me.GrantLabel.Size = New System.Drawing.Size(40, 13)
        Me.GrantLabel.TabIndex = 179
        Me.GrantLabel.Text = "Period:"
        '
        'GrantComboBox
        '
        Me.GrantComboBox.FormattingEnabled = True
        Me.GrantComboBox.Items.AddRange(New Object() {"Normal", "Grouped by Years", "Grouped by Months"})
        Me.GrantComboBox.Location = New System.Drawing.Point(73, 12)
        Me.GrantComboBox.Name = "GrantComboBox"
        Me.GrantComboBox.Size = New System.Drawing.Size(163, 21)
        Me.GrantComboBox.TabIndex = 178
        Me.GrantComboBox.Text = "Normal"
        '
        'EndDateDateTimePicker
        '
        Me.EndDateDateTimePicker.CustomFormat = "dd-MMM-yyyy"
        Me.EndDateDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.EndDateDateTimePicker.Location = New System.Drawing.Point(73, 69)
        Me.EndDateDateTimePicker.Name = "EndDateDateTimePicker"
        Me.EndDateDateTimePicker.Size = New System.Drawing.Size(163, 20)
        Me.EndDateDateTimePicker.TabIndex = 175
        '
        'StartDateDateTimePicker
        '
        Me.StartDateDateTimePicker.CustomFormat = "dd-MMM-yyyy"
        Me.StartDateDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.StartDateDateTimePicker.Location = New System.Drawing.Point(73, 39)
        Me.StartDateDateTimePicker.Name = "StartDateDateTimePicker"
        Me.StartDateDateTimePicker.Size = New System.Drawing.Size(163, 20)
        Me.StartDateDateTimePicker.TabIndex = 174
        '
        'EndDateLabel
        '
        Me.EndDateLabel.AutoSize = True
        Me.EndDateLabel.Location = New System.Drawing.Point(8, 73)
        Me.EndDateLabel.Name = "EndDateLabel"
        Me.EndDateLabel.Size = New System.Drawing.Size(55, 13)
        Me.EndDateLabel.TabIndex = 177
        Me.EndDateLabel.Text = "End Date:"
        '
        'StartDateLabel
        '
        Me.StartDateLabel.AutoSize = True
        Me.StartDateLabel.Location = New System.Drawing.Point(8, 43)
        Me.StartDateLabel.Name = "StartDateLabel"
        Me.StartDateLabel.Size = New System.Drawing.Size(58, 13)
        Me.StartDateLabel.TabIndex = 176
        Me.StartDateLabel.Text = "Start Date:"
        '
        'frmPnLsingle
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(839, 400)
        Me.Controls.Add(Me.SplitContainer1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "frmPnLsingle"
        Me.Text = "Statement of Financial Activities"
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AcBSTypeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AccountsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AccountTypeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AcHeadingBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ActPostingBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CompanyInfoBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DrCrBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TransTypeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel1.PerformLayout()
        Me.SplitContainer1.Panel2.ResumeLayout(False)
        CType(Me.SplitContainer1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer1.ResumeLayout(False)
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
    Friend WithEvents CompanyInfoBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents CompanyInfoTableAdapter As MainDataSetTableAdapters.CompanyInfoTableAdapter
    Friend WithEvents DrCrBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents DrCrTableAdapter As MainDataSetTableAdapters.DrCrTableAdapter
    Friend WithEvents TransTypeBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents TransTypeTableAdapter As MainDataSetTableAdapters.TransTypeTableAdapter
    Friend WithEvents SplitContainer1 As System.Windows.Forms.SplitContainer
    Friend WithEvents GrantLabel As System.Windows.Forms.Label
    Friend WithEvents GrantComboBox As System.Windows.Forms.ComboBox
    Friend WithEvents EndDateDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents StartDateDateTimePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents EndDateLabel As System.Windows.Forms.Label
    Friend WithEvents StartDateLabel As System.Windows.Forms.Label
    Friend WithEvents CloseBtn As System.Windows.Forms.Button
    Friend WithEvents LoadReportButton As System.Windows.Forms.Button
End Class
