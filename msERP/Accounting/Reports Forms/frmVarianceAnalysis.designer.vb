<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmVarianceAnalysis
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmVarianceAnalysis))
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
        Me.BudgetBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.BudgetTableAdapter = New ChurchManagement.MainDataSetTableAdapters.BudgetTableAdapter()
        Me.CompanyInfoBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.CompanyInfoTableAdapter = New ChurchManagement.MainDataSetTableAdapters.CompanyInfoTableAdapter()
        Me.DrCrBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DrCrTableAdapter = New ChurchManagement.MainDataSetTableAdapters.DrCrTableAdapter()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AcBSTypeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AccountsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AccountTypeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AcHeadingBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ActPostingBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.BudgetBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CompanyInfoBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DrCrBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.crViewer.Size = New System.Drawing.Size(513, 387)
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
        'BudgetBindingSource
        '
        Me.BudgetBindingSource.DataMember = "Budget"
        Me.BudgetBindingSource.DataSource = Me.MyDataSet
        '
        'BudgetTableAdapter
        '
        Me.BudgetTableAdapter.ClearBeforeFill = True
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
        'frmVarianceAnalysis
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(513, 387)
        Me.Controls.Add(Me.crViewer)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "frmVarianceAnalysis"
        Me.Text = " Variance Analysis"
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AcBSTypeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AccountsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AccountTypeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AcHeadingBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ActPostingBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.BudgetBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CompanyInfoBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DrCrBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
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
    Friend WithEvents BudgetBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents BudgetTableAdapter As MainDataSetTableAdapters.BudgetTableAdapter
    Friend WithEvents CompanyInfoBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents CompanyInfoTableAdapter As MainDataSetTableAdapters.CompanyInfoTableAdapter
    Friend WithEvents DrCrBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents DrCrTableAdapter As MainDataSetTableAdapters.DrCrTableAdapter
End Class
