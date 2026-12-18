<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmSalesRegionList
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
        Me.CrViewer = New CrystalDecisions.Windows.Forms.CrystalReportViewer()
        Me.MyDataset = New MainDataSet()
        Me.CompanyInfoBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.CompanyInfoTableAdapter = New MainDataSetTableAdapters.CompanyInfoTableAdapter()
        Me.ProductBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.ProductTableAdapter = New MainDataSetTableAdapters.ProductTableAdapter()
        Me.SalesBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.SalesTableAdapter = New MainDataSetTableAdapters.SalesTableAdapter()
        Me.SalesDetailsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.SalesDetailsTableAdapter = New MainDataSetTableAdapters.SalesDetailsTableAdapter()
        Me.SalesPersonBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.SalesPersonTableAdapter = New MainDataSetTableAdapters.SalesPersonTableAdapter()
        Me.SalesRegionsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.SalesRegionsTableAdapter = New MainDataSetTableAdapters.SalesRegionsTableAdapter()
        Me.TitleBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.TitleTableAdapter = New MainDataSetTableAdapters.TitleTableAdapter()
        CType(Me.MyDataset, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CompanyInfoBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ProductBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SalesBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SalesDetailsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SalesPersonBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SalesRegionsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TitleBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'CrViewer
        '
        Me.CrViewer.ActiveViewIndex = -1
        Me.CrViewer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.CrViewer.Cursor = System.Windows.Forms.Cursors.Default
        Me.CrViewer.Dock = System.Windows.Forms.DockStyle.Fill
        Me.CrViewer.Location = New System.Drawing.Point(0, 0)
        Me.CrViewer.Name = "CrViewer"
        Me.CrViewer.SelectionFormula = ""
        Me.CrViewer.Size = New System.Drawing.Size(705, 542)
        Me.CrViewer.TabIndex = 0
        Me.CrViewer.ToolPanelView = CrystalDecisions.Windows.Forms.ToolPanelViewType.None
        Me.CrViewer.ViewTimeSelectionFormula = ""
        '
        'MyDataset
        '
        Me.MyDataset.DataSetName = "MainDataset"
        Me.MyDataset.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'CompanyInfoBindingSource
        '
        Me.CompanyInfoBindingSource.DataMember = "CompanyInfo"
        Me.CompanyInfoBindingSource.DataSource = Me.MyDataset
        '
        'CompanyInfoTableAdapter
        '
        Me.CompanyInfoTableAdapter.ClearBeforeFill = True
        '
        'ProductBindingSource
        '
        Me.ProductBindingSource.DataMember = "Product"
        Me.ProductBindingSource.DataSource = Me.MyDataset
        '
        'ProductTableAdapter
        '
        Me.ProductTableAdapter.ClearBeforeFill = True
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
        'SalesDetailsBindingSource
        '
        Me.SalesDetailsBindingSource.DataMember = "SalesDetails"
        Me.SalesDetailsBindingSource.DataSource = Me.MyDataset
        '
        'SalesDetailsTableAdapter
        '
        Me.SalesDetailsTableAdapter.ClearBeforeFill = True
        '
        'SalesPersonBindingSource
        '
        Me.SalesPersonBindingSource.DataMember = "SalesPerson"
        Me.SalesPersonBindingSource.DataSource = Me.MyDataset
        '
        'SalesPersonTableAdapter
        '
        Me.SalesPersonTableAdapter.ClearBeforeFill = True
        '
        'SalesRegionsBindingSource
        '
        Me.SalesRegionsBindingSource.DataMember = "SalesRegions"
        Me.SalesRegionsBindingSource.DataSource = Me.MyDataset
        '
        'SalesRegionsTableAdapter
        '
        Me.SalesRegionsTableAdapter.ClearBeforeFill = True
        '
        'TitleBindingSource
        '
        Me.TitleBindingSource.DataMember = "Title"
        Me.TitleBindingSource.DataSource = Me.MyDataset
        '
        'TitleTableAdapter
        '
        Me.TitleTableAdapter.ClearBeforeFill = True
        '
        'frmSalesRegionList
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(705, 542)
        Me.Controls.Add(Me.CrViewer)
        Me.Name = "frmSalesRegionList"
        Me.Text = "Sales Region List"
        CType(Me.MyDataset, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CompanyInfoBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ProductBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SalesBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SalesDetailsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SalesPersonBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SalesRegionsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TitleBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents CrViewer As CrystalDecisions.Windows.Forms.CrystalReportViewer
    Friend WithEvents MyDataset As MainDataSet
    Friend WithEvents CompanyInfoBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents CompanyInfoTableAdapter As MainDataSetTableAdapters.CompanyInfoTableAdapter
    Friend WithEvents ProductBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents ProductTableAdapter As MainDataSetTableAdapters.ProductTableAdapter
    Friend WithEvents SalesBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents SalesTableAdapter As MainDataSetTableAdapters.SalesTableAdapter
    Friend WithEvents SalesDetailsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents SalesDetailsTableAdapter As MainDataSetTableAdapters.SalesDetailsTableAdapter
    Friend WithEvents SalesPersonBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents SalesPersonTableAdapter As MainDataSetTableAdapters.SalesPersonTableAdapter
    Friend WithEvents SalesRegionsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents SalesRegionsTableAdapter As MainDataSetTableAdapters.SalesRegionsTableAdapter
    Friend WithEvents TitleBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents TitleTableAdapter As MainDataSetTableAdapters.TitleTableAdapter
End Class
