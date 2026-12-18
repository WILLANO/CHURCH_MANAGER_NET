<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmEmpAssignmentsList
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
        Me.AssignmentsControlBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.AssignmentsControlTableAdapter = New MainDataSetTableAdapters.AssignmentsControlTableAdapter()
        Me.AssignmentTypesBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.AssignmentTypesTableAdapter = New MainDataSetTableAdapters.AssignmentTypesTableAdapter()
        Me.AssignmentsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.AssignmentsTableAdapter = New MainDataSetTableAdapters.AssignmentsTableAdapter()
        Me.CompanyInfoBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.CompanyInfoTableAdapter = New MainDataSetTableAdapters.CompanyInfoTableAdapter()
        Me.EmployeeBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.EmployeeTableAdapter = New MainDataSetTableAdapters.EmployeeTableAdapter()
        Me.TitleBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.TitleTableAdapter = New MainDataSetTableAdapters.TitleTableAdapter()
        CType(Me.MyDataset, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AssignmentsControlBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AssignmentTypesBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AssignmentsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CompanyInfoBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmployeeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.CrViewer.Size = New System.Drawing.Size(646, 409)
        Me.CrViewer.TabIndex = 0
        Me.CrViewer.ToolPanelView = CrystalDecisions.Windows.Forms.ToolPanelViewType.None
        Me.CrViewer.ViewTimeSelectionFormula = ""
        '
        'MyDataset
        '
        Me.MyDataset.DataSetName = "MainDataset"
        Me.MyDataset.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'AssignmentsControlBindingSource
        '
        Me.AssignmentsControlBindingSource.DataMember = "AssignmentsControl"
        Me.AssignmentsControlBindingSource.DataSource = Me.MyDataset
        '
        'AssignmentsControlTableAdapter
        '
        Me.AssignmentsControlTableAdapter.ClearBeforeFill = True
        '
        'AssignmentTypesBindingSource
        '
        Me.AssignmentTypesBindingSource.DataMember = "AssignmentTypes"
        Me.AssignmentTypesBindingSource.DataSource = Me.MyDataset
        '
        'AssignmentTypesTableAdapter
        '
        Me.AssignmentTypesTableAdapter.ClearBeforeFill = True
        '
        'AssignmentsBindingSource
        '
        Me.AssignmentsBindingSource.DataMember = "Assignments"
        Me.AssignmentsBindingSource.DataSource = Me.MyDataset
        '
        'AssignmentsTableAdapter
        '
        Me.AssignmentsTableAdapter.ClearBeforeFill = True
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
        'EmployeeBindingSource
        '
        Me.EmployeeBindingSource.DataMember = "Employee"
        Me.EmployeeBindingSource.DataSource = Me.MyDataset
        '
        'EmployeeTableAdapter
        '
        Me.EmployeeTableAdapter.ClearBeforeFill = True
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
        'frmEmpAssignmentsList
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(646, 409)
        Me.Controls.Add(Me.CrViewer)
        Me.Name = "frmEmpAssignmentsList"
        Me.Text = "Employee Assignments List"
        CType(Me.MyDataset, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AssignmentsControlBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AssignmentTypesBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AssignmentsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CompanyInfoBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmployeeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TitleBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents CrViewer As CrystalDecisions.Windows.Forms.CrystalReportViewer
    Friend WithEvents MyDataset As MainDataSet
    Friend WithEvents AssignmentsControlBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents AssignmentsControlTableAdapter As MainDataSetTableAdapters.AssignmentsControlTableAdapter
    Friend WithEvents AssignmentTypesBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents AssignmentTypesTableAdapter As MainDataSetTableAdapters.AssignmentTypesTableAdapter
    Friend WithEvents AssignmentsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents AssignmentsTableAdapter As MainDataSetTableAdapters.AssignmentsTableAdapter
    Friend WithEvents CompanyInfoBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents CompanyInfoTableAdapter As MainDataSetTableAdapters.CompanyInfoTableAdapter
    Friend WithEvents EmployeeBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EmployeeTableAdapter As MainDataSetTableAdapters.EmployeeTableAdapter
    Friend WithEvents TitleBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents TitleTableAdapter As MainDataSetTableAdapters.TitleTableAdapter
End Class
