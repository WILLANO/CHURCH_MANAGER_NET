<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmEmpLeaveAppList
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
        Me.LeaveAppBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.LeaveAppTableAdapter = New MainDataSetTableAdapters.LeaveAppTableAdapter()
        Me.LeaveAppStatusBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.LeaveAppStatusTableAdapter = New MainDataSetTableAdapters.LeaveAppStatusTableAdapter()
        Me.LeaveTypesBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.LeaveTypesTableAdapter = New MainDataSetTableAdapters.LeaveTypesTableAdapter()
        Me.EmployeeBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmployeeTableAdapter = New MainDataSetTableAdapters.EmployeeTableAdapter()
        Me.CompanyInfoBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.CompanyInfoTableAdapter = New MainDataSetTableAdapters.CompanyInfoTableAdapter()
        Me.TitleBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.TitleTableAdapter = New MainDataSetTableAdapters.TitleTableAdapter()
        CType(Me.MyDataset, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LeaveAppBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LeaveAppStatusBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LeaveTypesBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmployeeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CompanyInfoBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.CrViewer.Size = New System.Drawing.Size(518, 361)
        Me.CrViewer.TabIndex = 0
        Me.CrViewer.ToolPanelView = CrystalDecisions.Windows.Forms.ToolPanelViewType.None
        Me.CrViewer.ViewTimeSelectionFormula = ""
        '
        'MyDataset
        '
        Me.MyDataset.DataSetName = "MainDataset"
        Me.MyDataset.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'LeaveAppBindingSource
        '
        Me.LeaveAppBindingSource.DataMember = "LeaveApp"
        Me.LeaveAppBindingSource.DataSource = Me.MyDataset
        '
        'LeaveAppTableAdapter
        '
        Me.LeaveAppTableAdapter.ClearBeforeFill = True
        '
        'LeaveAppStatusBindingSource
        '
        Me.LeaveAppStatusBindingSource.DataMember = "LeaveAppStatus"
        Me.LeaveAppStatusBindingSource.DataSource = Me.MyDataset
        '
        'LeaveAppStatusTableAdapter
        '
        Me.LeaveAppStatusTableAdapter.ClearBeforeFill = True
        '
        'LeaveTypesBindingSource
        '
        Me.LeaveTypesBindingSource.DataMember = "LeaveTypes"
        Me.LeaveTypesBindingSource.DataSource = Me.MyDataset
        '
        'LeaveTypesTableAdapter
        '
        Me.LeaveTypesTableAdapter.ClearBeforeFill = True
        '
        'EmployeeBindingSource
        '
        Me.EmployeeBindingSource.DataMember = "Employee"
        Me.EmployeeBindingSource.DataSource = Me.MyDataset
        '
        'EmployeeTableAdapter
        '
        Me.EmployeeTableAdapter.ClearBeforeFill = True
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
        'TitleBindingSource
        '
        Me.TitleBindingSource.DataMember = "Title"
        Me.TitleBindingSource.DataSource = Me.MyDataset
        '
        'TitleTableAdapter
        '
        Me.TitleTableAdapter.ClearBeforeFill = True
        '
        'frmEmpLeaveAppList
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(518, 361)
        Me.Controls.Add(Me.CrViewer)
        Me.Name = "frmEmpLeaveAppList"
        Me.Text = "Leave Applications List"
        CType(Me.MyDataset, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LeaveAppBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LeaveAppStatusBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LeaveTypesBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmployeeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CompanyInfoBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TitleBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents CrViewer As CrystalDecisions.Windows.Forms.CrystalReportViewer
    Friend WithEvents MyDataset As MainDataSet
    Friend WithEvents LeaveAppBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents LeaveAppTableAdapter As MainDataSetTableAdapters.LeaveAppTableAdapter
    Friend WithEvents LeaveAppStatusBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents LeaveAppStatusTableAdapter As MainDataSetTableAdapters.LeaveAppStatusTableAdapter
    Friend WithEvents LeaveTypesBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents LeaveTypesTableAdapter As MainDataSetTableAdapters.LeaveTypesTableAdapter
    Friend WithEvents EmployeeBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmployeeTableAdapter As MainDataSetTableAdapters.EmployeeTableAdapter
    Friend WithEvents CompanyInfoBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents CompanyInfoTableAdapter As MainDataSetTableAdapters.CompanyInfoTableAdapter
    Friend WithEvents TitleBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents TitleTableAdapter As MainDataSetTableAdapters.TitleTableAdapter
End Class
