<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmAuditTrail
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmAuditTrail))
        Me.crViewer = New CrystalDecisions.Windows.Forms.CrystalReportViewer()
        Me.MyDataSet = New ChurchManagement.MainDataSet()
        Me.AuditTrailBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.AuditTrailTableAdapter = New ChurchManagement.MainDataSetTableAdapters.AuditTrailTableAdapter()
        Me.CompanyInfoBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.CompanyInfoTableAdapter = New ChurchManagement.MainDataSetTableAdapters.CompanyInfoTableAdapter()
        Me.JournalBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.JournalTableAdapter = New ChurchManagement.MainDataSetTableAdapters.JournalTableAdapter()
        Me.OperationBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.OperationTableAdapter = New ChurchManagement.MainDataSetTableAdapters.OperationTableAdapter()
        Me.OtherBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.OtherTableAdapter = New ChurchManagement.MainDataSetTableAdapters.OtherTableAdapter()
        Me.TransTypeBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.TransTypeTableAdapter = New ChurchManagement.MainDataSetTableAdapters.TransTypeTableAdapter()
        Me.DrCrBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DrCrTableAdapter = New ChurchManagement.MainDataSetTableAdapters.DrCrTableAdapter()
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AuditTrailBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CompanyInfoBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.JournalBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.OperationBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.OtherBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TransTypeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.crViewer.Size = New System.Drawing.Size(640, 462)
        Me.crViewer.TabIndex = 0
        Me.crViewer.ToolPanelView = CrystalDecisions.Windows.Forms.ToolPanelViewType.None
        Me.crViewer.ViewTimeSelectionFormula = ""
        '
        'MyDataSet
        '
        Me.MyDataSet.DataSetName = "MainDataSet"
        Me.MyDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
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
        'CompanyInfoBindingSource
        '
        Me.CompanyInfoBindingSource.DataMember = "CompanyInfo"
        Me.CompanyInfoBindingSource.DataSource = Me.MyDataSet
        '
        'CompanyInfoTableAdapter
        '
        Me.CompanyInfoTableAdapter.ClearBeforeFill = True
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
        'OperationBindingSource
        '
        Me.OperationBindingSource.DataMember = "Operation"
        Me.OperationBindingSource.DataSource = Me.MyDataSet
        '
        'OperationTableAdapter
        '
        Me.OperationTableAdapter.ClearBeforeFill = True
        '
        'OtherBindingSource
        '
        Me.OtherBindingSource.DataMember = "Other"
        Me.OtherBindingSource.DataSource = Me.MyDataSet
        '
        'OtherTableAdapter
        '
        Me.OtherTableAdapter.ClearBeforeFill = True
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
        'DrCrBindingSource
        '
        Me.DrCrBindingSource.DataMember = "DrCr"
        Me.DrCrBindingSource.DataSource = Me.MyDataSet
        '
        'DrCrTableAdapter
        '
        Me.DrCrTableAdapter.ClearBeforeFill = True
        '
        'frmAuditTrail
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(640, 462)
        Me.Controls.Add(Me.crViewer)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "frmAuditTrail"
        Me.Text = " Audit Trail"
        CType(Me.MyDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AuditTrailBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CompanyInfoBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.JournalBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.OperationBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.OtherBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TransTypeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DrCrBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents crViewer As CrystalDecisions.Windows.Forms.CrystalReportViewer
    Friend WithEvents MyDataSet As MainDataSet
    Friend WithEvents AuditTrailBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents AuditTrailTableAdapter As MainDataSetTableAdapters.AuditTrailTableAdapter
    Friend WithEvents CompanyInfoBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents CompanyInfoTableAdapter As MainDataSetTableAdapters.CompanyInfoTableAdapter
    Friend WithEvents JournalBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents JournalTableAdapter As MainDataSetTableAdapters.JournalTableAdapter
    Friend WithEvents OperationBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents OperationTableAdapter As MainDataSetTableAdapters.OperationTableAdapter
    Friend WithEvents OtherBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents OtherTableAdapter As MainDataSetTableAdapters.OtherTableAdapter
    Friend WithEvents TransTypeBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents TransTypeTableAdapter As MainDataSetTableAdapters.TransTypeTableAdapter
    Friend WithEvents DrCrBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents DrCrTableAdapter As MainDataSetTableAdapters.DrCrTableAdapter
End Class
