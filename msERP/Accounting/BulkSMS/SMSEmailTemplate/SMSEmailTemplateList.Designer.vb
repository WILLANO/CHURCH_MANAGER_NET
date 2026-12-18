<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class SMSEmailTemplateList
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(SMSEmailTemplateList))
        '
        Dim SNoDataGridViewCellStyle As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.dgvSNoSMSEmailTemplate = New System.Windows.Forms.DataGridViewTextBoxColumn()
        '
        Me.dgvSMSTemplateIDSMSEmailTemplateTextBox = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvmyGuidSMSEmailTemplateTextBox = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvisSMSSMSEmailTemplateCheckBox = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.dgvCategoryIDSMSEmailTemplateTextBox = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvTemplateSMSEmailTemplateTextBox = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvMessageSMSEmailTemplateTextBox = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvSignatureSMSEmailTemplateTextBox = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dgvLastUpdatedSMSEmailTemplateTextBox = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SMSEmailTemplateBindingNavigator = New System.Windows.Forms.BindingNavigator(Me.components)
        Me.SMSEmailTemplateBindingNavigatorCountItem = New System.Windows.Forms.ToolStripLabel
        Me.BindingNavigatorMoveFirstItem = New System.Windows.Forms.ToolStripButton
        Me.BindingNavigatorMovePreviousItem = New System.Windows.Forms.ToolStripButton
        Me.BindingNavigatorSeparator = New System.Windows.Forms.ToolStripSeparator
        Me.BindingNavigatorPositionItem = New System.Windows.Forms.ToolStripTextBox
        Me.BindingNavigatorSeparator1 = New System.Windows.Forms.ToolStripSeparator
        Me.BindingNavigatorMoveNextItem = New System.Windows.Forms.ToolStripButton
        Me.BindingNavigatorMoveLastItem = New System.Windows.Forms.ToolStripButton
        Me.BindingNavigatorSeparator2 = New System.Windows.Forms.ToolStripSeparator
        Me.SMSEmailTemplateFilterByComboBox = New System.Windows.Forms.ToolStripComboBox()
        Me.SMSEmailTemplateFilterByTextBox = New System.Windows.Forms.ToolStripTextBox
        Me.ClearNavButton = New System.Windows.Forms.ToolStripButton
        Me.PreviewNavButton = New System.Windows.Forms.ToolStripButton
        Me.ExcelNavButton = New System.Windows.Forms.ToolStripButton
        Me.pdfNavButton = New System.Windows.Forms.ToolStripButton
        Me.EmailNavButton = New System.Windows.Forms.ToolStripButton
        Me.PrintNavButton = New System.Windows.Forms.ToolStripButton
        Me.navSeparator1 = New System.Windows.Forms.ToolStripSeparator
        Me.navSeparator2 = New System.Windows.Forms.ToolStripSeparator
        Me.VideoNavButton = New System.Windows.Forms.ToolStripButton
        Me.HelpNavButton = New System.Windows.Forms.ToolStripButton
        Me.FilterNavButton = New System.Windows.Forms.ToolStripLabel
        Me.SMSEmailTemplateDataGridView = New System.Windows.Forms.DataGridView
        '
        Me.TextContextMenu = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.CutTextButton = New System.Windows.Forms.ToolStripMenuItem
        Me.CopyTextButton = New System.Windows.Forms.ToolStripMenuItem
        Me.PasteTextButton = New System.Windows.Forms.ToolStripMenuItem
        Me.ToolStripSeparator1 = New System.Windows.Forms.ToolStripSeparator
        Me.SelectAllTextButton = New System.Windows.Forms.ToolStripMenuItem
        Me.ClearTextButton = New System.Windows.Forms.ToolStripMenuItem
        '
        Me.dgvContextMenu = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.RefreshDGVButton = New System.Windows.Forms.ToolStripMenuItem
        Me.SelectAllDGVButton = New System.Windows.Forms.ToolStripMenuItem
        Me.dgvSeparator1 = New System.Windows.Forms.ToolStripSeparator
        Me.AddDGVButton = New System.Windows.Forms.ToolStripMenuItem
        Me.EditDGVButton = New System.Windows.Forms.ToolStripMenuItem
        Me.CloneDGVButton = New System.Windows.Forms.ToolStripMenuItem
        Me.DeleteDGVButton = New System.Windows.Forms.ToolStripMenuItem
        Me.dgvSeparator2 = New System.Windows.Forms.ToolStripSeparator
        Me.PreviewDGVButton = New System.Windows.Forms.ToolStripMenuItem
        Me.EmailDGVButton = New System.Windows.Forms.ToolStripMenuItem
        Me.PdfDGVButton = New System.Windows.Forms.ToolStripMenuItem
        Me.PrintDGVButton = New System.Windows.Forms.ToolStripMenuItem
        '
        Me.dgvSeparator3 = New System.Windows.Forms.ToolStripSeparator
        Me.ActivateDGVButton = New System.Windows.Forms.ToolStripMenuItem
        '
        Me.colContextMenu = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.SortDGVColButton = New System.Windows.Forms.ToolStripMenuItem
        Me.HideDGVColButton = New System.Windows.Forms.ToolStripMenuItem
        Me.ShowDGVColButton = New System.Windows.Forms.ToolStripMenuItem
        Me.LockDGVColButton = New System.Windows.Forms.ToolStripMenuItem
        Me.dgvColSeparator1 = New System.Windows.Forms.ToolStripSeparator
        Me.GroupDGVColButton = New System.Windows.Forms.ToolStripMenuItem
        Me.RestoreDGVColButton = New System.Windows.Forms.ToolStripMenuItem
        '
        Me.AddButton = New System.Windows.Forms.Button()
        Me.EditButton = New System.Windows.Forms.Button()
        Me.CloneButton = New System.Windows.Forms.Button()
        Me.InlineEditButton = New System.Windows.Forms.Button()
        Me.RefreshButton = New System.Windows.Forms.Button()
        Me.DelButton = New System.Windows.Forms.Button()
        Me.PreviewItemButton = New System.Windows.Forms.Button
        '
        Me.ActiveCheckBox = New System.Windows.Forms.CheckBox
        Me.ActivateButton = New System.Windows.Forms.Button
        '
        Me.ErrorProvider = New System.Windows.Forms.ErrorProvider(Me.components)
        Me.HelpProvider = New System.Windows.Forms.HelpProvider
        '
        Me.mainSplitContainer = New System.Windows.Forms.SplitContainer()
        Me.ButtonsSplitContainer = New System.Windows.Forms.SplitContainer()
        '
        CType(Me.ErrorProvider, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.colContextMenu.SuspendLayout()
        Me.TextContextMenu.SuspendLayout()
        Me.dgvContextMenu.SuspendLayout()

        CType(Me.SMSEmailTemplateBindingNavigator, System.ComponentModel.ISupportInitialize).BeginInit()

        Me.SMSEmailTemplateBindingNavigator.SuspendLayout()
        '
        Me.mainSplitContainer.Panel1.SuspendLayout()
        Me.mainSplitContainer.Panel2.SuspendLayout()
        Me.mainSplitContainer.SuspendLayout()
        Me.ButtonsSplitContainer.Panel1.SuspendLayout()
        Me.ButtonsSplitContainer.Panel2.SuspendLayout()
        Me.ButtonsSplitContainer.SuspendLayout()
        Me.SuspendLayout()
        '
        'dgvSMSTemplateIDSMSEmailTemplateTextBox
        '
        Me.dgvSMSTemplateIDSMSEmailTemplateTextBox.HeaderText = "SMS Template"
        Me.dgvSMSTemplateIDSMSEmailTemplateTextBox.Name = "dgvSMSTemplateIDSMSEmailTemplateTextBox"

        Me.dgvSMSTemplateIDSMSEmailTemplateTextBox.Visible = False
        '
        'dgvmyGuidSMSEmailTemplateTextBox
        '
        Me.dgvmyGuidSMSEmailTemplateTextBox.HeaderText = "my Guid"
        Me.dgvmyGuidSMSEmailTemplateTextBox.Name = "dgvmyGuidSMSEmailTemplateTextBox"

        Me.dgvmyGuidSMSEmailTemplateTextBox.Visible = False
        '
        'dgvisSMSSMSEmailTemplateCheckBox
        '
        Me.dgvisSMSSMSEmailTemplateCheckBox.HeaderText = "is SMS"
        Me.dgvisSMSSMSEmailTemplateCheckBox.Name = "dgvisSMSSMSEmailTemplateCheckBox"

        '
        'dgvCategoryIDSMSEmailTemplateTextBox
        '
        Me.dgvCategoryIDSMSEmailTemplateTextBox.HeaderText = "Category"
        Me.dgvCategoryIDSMSEmailTemplateTextBox.Name = "dgvCategoryIDSMSEmailTemplateTextBox"

        Me.dgvCategoryIDSMSEmailTemplateTextBox.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvCategoryIDSMSEmailTemplateTextBox.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        '
        'dgvTemplateSMSEmailTemplateTextBox
        '
        Me.dgvTemplateSMSEmailTemplateTextBox.HeaderText = "Template"
        Me.dgvTemplateSMSEmailTemplateTextBox.Name = "dgvTemplateSMSEmailTemplateTextBox"

        '
        'dgvMessageSMSEmailTemplateTextBox
        '
        Me.dgvMessageSMSEmailTemplateTextBox.HeaderText = "Message"
        Me.dgvMessageSMSEmailTemplateTextBox.Name = "dgvMessageSMSEmailTemplateTextBox"

        '
        'dgvSignatureSMSEmailTemplateTextBox
        '
        Me.dgvSignatureSMSEmailTemplateTextBox.HeaderText = "Signature"
        Me.dgvSignatureSMSEmailTemplateTextBox.Name = "dgvSignatureSMSEmailTemplateTextBox"

        '
        'dgvLastUpdatedSMSEmailTemplateTextBox
        '
        Me.dgvLastUpdatedSMSEmailTemplateTextBox.HeaderText = "Last Updated"
        Me.dgvLastUpdatedSMSEmailTemplateTextBox.Name = "dgvLastUpdatedSMSEmailTemplateTextBox"

        Me.dgvLastUpdatedSMSEmailTemplateTextBox.Visible = False
        '
        'dgvSNoSMSEmailTemplate
        '
        SNoDataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.dgvSNoSMSEmailTemplate.DefaultCellStyle = SNoDataGridViewCellStyle
        Me.dgvSNoSMSEmailTemplate.HeaderText = "SNo"
        Me.dgvSNoSMSEmailTemplate.Name = "dgvSNoSMSEmailTemplate"
        Me.dgvSNoSMSEmailTemplate.ReadOnly = True
        Me.dgvSNoSMSEmailTemplate.Width = 30
        '
        'SMSEmailTemplateDataGridView
        '
        Me.SMSEmailTemplateDataGridView.AllowUserToAddRows = False
        Me.SMSEmailTemplateDataGridView.AllowUserToDeleteRows = False
        Me.SMSEmailTemplateDataGridView.AllowUserToOrderColumns = True
        Me.SMSEmailTemplateDataGridView.AutoGenerateColumns = False
        Me.SMSEmailTemplateDataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.dgvSNoSMSEmailTemplate, Me.dgvSMSTemplateIDSMSEmailTemplateTextBox, Me.dgvmyGuidSMSEmailTemplateTextBox, Me.dgvisSMSSMSEmailTemplateCheckBox, Me.dgvCategoryIDSMSEmailTemplateTextBox, Me.dgvTemplateSMSEmailTemplateTextBox, Me.dgvMessageSMSEmailTemplateTextBox, Me.dgvSignatureSMSEmailTemplateTextBox, Me.dgvLastUpdatedSMSEmailTemplateTextBox})
        Me.SMSEmailTemplateDataGridView.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SMSEmailTemplateDataGridView.Location = New System.Drawing.Point(0, 0)
        Me.SMSEmailTemplateDataGridView.Name = "SMSEmailTemplateDataGridView"
        Me.SMSEmailTemplateDataGridView.ReadOnly = True
        Me.SMSEmailTemplateDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        Me.SMSEmailTemplateDataGridView.RowHeadersVisible = False
        Me.SMSEmailTemplateDataGridView.Size = New System.Drawing.Size(656, 438)
        Me.SMSEmailTemplateDataGridView.TabIndex = 0
        'dgvContextMenu
        '
        Me.dgvContextMenu.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.RefreshDGVButton, Me.SelectAllDGVButton, Me.dgvSeparator1, Me.AddDGVButton, Me.EditDGVButton, Me.CloneDGVButton, Me.DeleteDGVButton, Me.dgvSeparator2, Me.PreviewDGVButton, Me.PdfDGVButton, Me.EmailDGVButton, Me.PrintDGVButton, Me.dgvSeparator3, Me.ActivateDGVButton})
        Me.dgvContextMenu.Name = "dgvContextMenuStrip"
        Me.dgvContextMenu.Size = New System.Drawing.Size(175, 220)
        '
        'RefreshDGVButton
        '
        '  Me.RefreshDGVButton.Image = Global.Bankopa.My.Resources.Resources.refresh
        Me.RefreshDGVButton.Name = "RefreshDGVButton"
        Me.RefreshDGVButton.ShortcutKeys = System.Windows.Forms.Keys.F5
        Me.RefreshDGVButton.Size = New System.Drawing.Size(214, 22)
        Me.RefreshDGVButton.Text = "&Refresh List"
        '
        'SelectAllDGVButton
        '
        '  Me.SelectAllDGVButton.Image = Global.Bankopa.My.Resources.Resources.selectAll
        Me.SelectAllDGVButton.Name = "SelectAllDGVButton"
        Me.SelectAllDGVButton.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.A), System.Windows.Forms.Keys)
        Me.SelectAllDGVButton.Size = New System.Drawing.Size(214, 22)
        Me.SelectAllDGVButton.Text = "Select &All"
        '
        'dgvSeparator1
        '
        Me.dgvSeparator1.Name = "dgvSeparator1"
        Me.dgvSeparator1.Size = New System.Drawing.Size(211, 6)
        '
        'AddDGVButton
        '
        ' Me.AddDGVButton.Image = Global.Bankopa.My.Resources.Resources.add
        Me.AddDGVButton.Name = "AddDGVButton"
        Me.AddDGVButton.ShortcutKeys = System.Windows.Forms.Keys.F3
        Me.AddDGVButton.Size = New System.Drawing.Size(214, 22)
        Me.AddDGVButton.Text = "Add &New Item"
        '
        'EditDGVButton
        '
        '  Me.EditDGVButton.Image = Global.Bankopa.My.Resources.Resources.edit
        Me.EditDGVButton.Name = "EditDGVButton"
        Me.EditDGVButton.ShortcutKeys = System.Windows.Forms.Keys.F2
        Me.EditDGVButton.Size = New System.Drawing.Size(214, 22)
        Me.EditDGVButton.Text = "&Edit Selected"
        '
        'CloneDGVButton
        '
        '  Me.CloneDGVButton.Image = Global.Bankopa.My.Resources.Resources.clone
        Me.CloneDGVButton.Name = "CloneDGVButton"
        Me.CloneDGVButton.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.F2), System.Windows.Forms.Keys)
        Me.CloneDGVButton.Size = New System.Drawing.Size(214, 22)
        Me.CloneDGVButton.Text = "C&lone Selected"
        '
        'DeleteDGVButton
        '
        '  Me.DeleteDGVButton.Image = Global.Bankopa.My.Resources.Resources.delete
        Me.DeleteDGVButton.Name = "DeleteDGVButton"
        Me.DeleteDGVButton.ShortcutKeys = System.Windows.Forms.Keys.Delete
        Me.DeleteDGVButton.Size = New System.Drawing.Size(214, 22)
        Me.DeleteDGVButton.Text = "&Delete Selected"
        '
        'dgvSeparator2
        '
        Me.dgvSeparator2.Name = "dgvSeparator2"
        Me.dgvSeparator2.Size = New System.Drawing.Size(211, 6)
        '
        'PreviewDGVButton
        '
        '   Me.PreviewDGVButton.Image = Global.Bankopa.My.Resources.Resources.Preview
        Me.PreviewDGVButton.Name = "PreviewDGVButton"
        Me.PreviewDGVButton.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.R), System.Windows.Forms.Keys)
        Me.PreviewDGVButton.Size = New System.Drawing.Size(214, 22)
        Me.PreviewDGVButton.Text = "P&review Selected"
        '
        'PdfDGVButton
        '
        '    Me.PdfDGVButton.Image = Global.Bankopa.My.Resources.Resources.pdf
        Me.PdfDGVButton.Name = "PdfDGVButton"
        Me.PdfDGVButton.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.F), System.Windows.Forms.Keys)
        Me.PdfDGVButton.Size = New System.Drawing.Size(214, 22)
        Me.PdfDGVButton.Text = "pd&f Selected"
        '
        'EmailDGVButton
        '
        '    Me.EmailDGVButton.Image = Global.Bankopa.My.Resources.Resources.email
        Me.EmailDGVButton.Name = "EmailDGVButton"
        Me.EmailDGVButton.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.M), System.Windows.Forms.Keys)
        Me.EmailDGVButton.Size = New System.Drawing.Size(214, 22)
        Me.EmailDGVButton.Text = "E&mail Selected"
        '
        'PrintDGVButton
        '
        '   Me.PrintDGVButton.Image = Global.Bankopa.My.Resources.Resources.Print
        Me.PrintDGVButton.Name = "PrintDGVButton"
        Me.PrintDGVButton.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.P), System.Windows.Forms.Keys)
        Me.PrintDGVButton.Size = New System.Drawing.Size(214, 22)
        Me.PrintDGVButton.Text = "&Print Selected"
        '
        'dgvSeparator3
        '
        Me.dgvSeparator3.Name = "dgvSeparator3"
        Me.dgvSeparator3.Size = New System.Drawing.Size(211, 6)
        '
        'ActivateDGVButton
        '
        '     Me.ActivateDGVButton.Image = Global.Bankopa.My.Resources.Resources.Activate
        Me.ActivateDGVButton.Name = "ActivateDGVButton"
        Me.ActivateDGVButton.ShortcutKeys = CType((System.Windows.Forms.Keys.Alt Or System.Windows.Forms.Keys.F1), System.Windows.Forms.Keys)
        Me.ActivateDGVButton.Size = New System.Drawing.Size(214, 22)
        Me.ActivateDGVButton.Text = "Ac&tivate Record"
        Me.ActivateDGVButton.Visible = False
        '
        '
        'AddButton
        '
        Me.HelpProvider.SetHelpKeyword(Me.AddButton, "Add SMSEmailTemplate")
        Me.HelpProvider.SetHelpString(Me.AddButton, "Click to add a new record to the current list")
        '   Me.AddButton.Image = Global.Bankopa.My.Resources.Resources.add
        Me.AddButton.ImageAlign = ContentAlignment.MiddleLeft
        Me.AddButton.Location = New System.Drawing.Point(10, 13)
        Me.AddButton.Name = "AddButton"
        Me.HelpProvider.SetShowHelp(Me.AddButton, True)
        Me.AddButton.Size = New System.Drawing.Size(100, 23)
        Me.AddButton.TabIndex = 0
        Me.AddButton.Text = "&Add"
        Me.AddButton.UseVisualStyleBackColor = True
        '
        'EditButton
        '
        Me.HelpProvider.SetHelpKeyword(Me.EditButton, "Edit SMSEmailTemplate")
        Me.HelpProvider.SetHelpString(Me.EditButton, "Click to edit the currently selected record")
        '   Me.EditButton.Image = Global.Bankopa.My.Resources.Resources.edit
        Me.EditButton.ImageAlign = ContentAlignment.MiddleLeft
        Me.EditButton.Location = New System.Drawing.Point(10, 42)
        Me.EditButton.Name = "EditButton"
        Me.HelpProvider.SetShowHelp(Me.EditButton, True)
        Me.EditButton.Size = New System.Drawing.Size(100, 23)
        Me.EditButton.TabIndex = 1
        Me.EditButton.Text = "&Edit"
        Me.EditButton.UseVisualStyleBackColor = True
        '
        'CloneButton
        '
        Me.HelpProvider.SetHelpKeyword(Me.CloneButton, "Clone SMSEmailTemplate")
        Me.HelpProvider.SetHelpString(Me.CloneButton, "Click to clone a copy of the currently selected record")
        '   Me.CloneButton.Image = Global.Bankopa.My.Resources.Resources.clone
        Me.CloneButton.ImageAlign = ContentAlignment.MiddleLeft
        Me.CloneButton.Location = New System.Drawing.Point(10, 71)
        Me.CloneButton.Name = "CloneButton"
        Me.HelpProvider.SetShowHelp(Me.CloneButton, True)
        Me.CloneButton.Size = New System.Drawing.Size(100, 23)
        Me.CloneButton.TabIndex = 2
        Me.CloneButton.Text = "&Clone"
        Me.CloneButton.UseVisualStyleBackColor = True
        '
        'InlineEditButton
        '
        Me.HelpProvider.SetHelpKeyword(Me.InlineEditButton, "InLine SMSEmailTemplateAssessment")
        Me.HelpProvider.SetHelpString(Me.InlineEditButton, "Click to edit the editable fields in the grid")
        '  Me.InlineEditButton.Image = Global.Bankopa.My.Resources.Resources.pencil
        Me.InlineEditButton.ImageAlign = ContentAlignment.MiddleLeft
        Me.InlineEditButton.Location = New System.Drawing.Point(10, 100)
        Me.InlineEditButton.Name = "InlineEditButton"
        Me.HelpProvider.SetShowHelp(Me.InlineEditButton, True)
        Me.InlineEditButton.Size = New System.Drawing.Size(100, 23)
        Me.InlineEditButton.TabIndex = 8
        Me.InlineEditButton.Text = "&Inline Edit"
        Me.InlineEditButton.UseVisualStyleBackColor = True
        '
        'PreviewItemButton
        '
        Me.HelpProvider.SetHelpKeyword(Me.PreviewItemButton, "Preview SMSEmailTemplate")
        Me.HelpProvider.SetHelpString(Me.PreviewItemButton, "Click for a print preview of the currently selected record")
        '  Me.PreviewItemButton.Image = Global.Bankopa.My.Resources.Resources.Preview
        Me.PreviewItemButton.ImageAlign = ContentAlignment.MiddleLeft
        Me.PreviewItemButton.Location = New System.Drawing.Point(10, 202)
        Me.PreviewItemButton.Name = "PreviewItemButton"
        Me.HelpProvider.SetShowHelp(Me.PreviewItemButton, True)
        Me.PreviewItemButton.Size = New System.Drawing.Size(100, 23)
        Me.PreviewItemButton.TabIndex = 3
        Me.PreviewItemButton.Text = "  P&review"
        Me.PreviewItemButton.UseVisualStyleBackColor = True
        '
        'RefreshButton
        '
        Me.HelpProvider.SetHelpKeyword(Me.RefreshButton, "Preview SMSEmailTemplate")
        Me.HelpProvider.SetHelpString(Me.RefreshButton, "Click for a print preview of the currently selected record")
        '   Me.RefreshButton.Image = Global.Bankopa.My.Resources.Resources.refresh
        Me.RefreshButton.ImageAlign = ContentAlignment.MiddleLeft
        Me.RefreshButton.Location = New System.Drawing.Point(10, 173)
        Me.RefreshButton.Name = "RefreshButton"
        Me.HelpProvider.SetShowHelp(Me.RefreshButton, True)
        Me.RefreshButton.Size = New System.Drawing.Size(100, 23)
        Me.RefreshButton.TabIndex = 4
        Me.RefreshButton.Text = "  &Refresh"
        Me.RefreshButton.UseVisualStyleBackColor = True
        '
        'ActiveCheckBox
        '
        Me.ActiveCheckBox.AutoSize = True
        Me.ActiveCheckBox.Checked = True
        Me.ActiveCheckBox.CheckState = System.Windows.Forms.CheckState.Checked
        Me.HelpProvider.SetHelpKeyword(Me.ActiveCheckBox, "Show Inactive SMSEmailTemplate")
        Me.HelpProvider.SetHelpString(Me.ActiveCheckBox, "Check to show inactive records of the current list")
        Me.ActiveCheckBox.Location = New System.Drawing.Point(10, 13)
        Me.ActiveCheckBox.Name = "ActiveCheckBox"
        Me.HelpProvider.SetShowHelp(Me.ActiveCheckBox, True)
        Me.ActiveCheckBox.Size = New System.Drawing.Size(94, 17)
        Me.ActiveCheckBox.TabIndex = 6
        Me.ActiveCheckBox.Text = "Show Inactive"
        Me.ActiveCheckBox.UseVisualStyleBackColor = True
        Me.ActiveCheckBox.Visible = False
        '
        'ActivateButton
        '
        Me.HelpProvider.SetHelpKeyword(Me.ActivateButton, "Activate SMSEmailTemplate")
        Me.HelpProvider.SetHelpString(Me.ActivateButton, "Click to activate the currently selected record")
        '   Me.ActivateButton.Image = Global.Bankopa.My.Resources.Resources.Activate
        Me.ActivateButton.ImageAlign = ContentAlignment.MiddleLeft
        Me.ActivateButton.Location = New System.Drawing.Point(10, 36)
        Me.ActivateButton.Name = "ActivateButton"
        Me.HelpProvider.SetShowHelp(Me.ActivateButton, True)
        Me.ActivateButton.Size = New System.Drawing.Size(100, 23)
        Me.ActivateButton.TabIndex = 7
        Me.ActivateButton.Text = "   Acti&vate"
        Me.ActivateButton.UseVisualStyleBackColor = True
        Me.ActivateButton.Visible = False
        '
        'DelButton
        '
        Me.HelpProvider.SetHelpKeyword(Me.DelButton, "Delete SMSEmailTemplate")
        Me.HelpProvider.SetHelpString(Me.DelButton, "Click to delete currently selected record")
        '  Me.DelButton.Image = Global.Bankopa.My.Resources.Resources.delete
        Me.DelButton.ImageAlign = ContentAlignment.MiddleLeft
        Me.DelButton.Location = New System.Drawing.Point(10, 65)
        Me.DelButton.Name = "DelButton"
        Me.HelpProvider.SetShowHelp(Me.DelButton, True)
        Me.DelButton.Size = New System.Drawing.Size(100, 23)
        Me.DelButton.TabIndex = 5
        Me.DelButton.Text = " &Delete"
        Me.DelButton.UseVisualStyleBackColor = True
        'SMSEmailTemplateBindingNavigator
        '
        Me.SMSEmailTemplateBindingNavigator.AddNewItem = Nothing
        Me.SMSEmailTemplateBindingNavigator.CountItem = Me.SMSEmailTemplateBindingNavigatorCountItem
        Me.SMSEmailTemplateBindingNavigator.DeleteItem = Nothing
        Me.SMSEmailTemplateBindingNavigator.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BindingNavigatorMoveFirstItem, Me.BindingNavigatorMovePreviousItem, Me.BindingNavigatorSeparator, Me.BindingNavigatorPositionItem, Me.SMSEmailTemplateBindingNavigatorCountItem, Me.BindingNavigatorSeparator1, Me.BindingNavigatorMoveNextItem, Me.BindingNavigatorMoveLastItem, Me.BindingNavigatorSeparator2, Me.FilterNavButton, Me.SMSEmailTemplateFilterByComboBox, Me.SMSEmailTemplateFilterByTextBox, Me.ClearNavButton, Me.navSeparator1, Me.PreviewNavButton, Me.ExcelNavButton, Me.pdfNavButton, Me.EmailNavButton, Me.PrintNavButton, Me.navSeparator2, Me.VideoNavButton, Me.HelpNavButton})
        Me.SMSEmailTemplateBindingNavigator.Location = New System.Drawing.Point(0, 0)
        Me.SMSEmailTemplateBindingNavigator.MoveFirstItem = Me.BindingNavigatorMoveFirstItem
        Me.SMSEmailTemplateBindingNavigator.MoveLastItem = Me.BindingNavigatorMoveLastItem
        Me.SMSEmailTemplateBindingNavigator.MoveNextItem = Me.BindingNavigatorMoveNextItem
        Me.SMSEmailTemplateBindingNavigator.MovePreviousItem = Me.BindingNavigatorMovePreviousItem
        Me.SMSEmailTemplateBindingNavigator.Name = "SMSEmailTemplateBindingNavigator"
        Me.SMSEmailTemplateBindingNavigator.PositionItem = Me.BindingNavigatorPositionItem
        Me.SMSEmailTemplateBindingNavigator.Size = New System.Drawing.Size(794, 25)
        Me.SMSEmailTemplateBindingNavigator.TabIndex = 1
        Me.SMSEmailTemplateBindingNavigator.Text = "BindingNavigator"
        '
        'SMSEmailTemplateBindingNavigatorCountItem
        '
        Me.SMSEmailTemplateBindingNavigatorCountItem.Name = "SMSEmailTemplateBindingNavigatorCountItem"
        Me.SMSEmailTemplateBindingNavigatorCountItem.Size = New System.Drawing.Size(36, 22)
        Me.SMSEmailTemplateBindingNavigatorCountItem.Text = " of 0 record(s)"
        Me.SMSEmailTemplateBindingNavigatorCountItem.ToolTipText = "Total number of items"
        '
        'BindingNavigatorMoveFirstItem
        '
        Me.BindingNavigatorMoveFirstItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        '  Me.BindingNavigatorMoveFirstItem.Image = Global.Bankopa.My.Resources.Resources.movefirst
        Me.BindingNavigatorMoveFirstItem.Name = "BindingNavigatorMoveFirstItem"
        Me.BindingNavigatorMoveFirstItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMoveFirstItem.Size = New System.Drawing.Size(23, 22)
        Me.BindingNavigatorMoveFirstItem.Text = "Move first"
        '
        'BindingNavigatorMovePreviousItem
        '
        Me.BindingNavigatorMovePreviousItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        '  Me.BindingNavigatorMovePreviousItem.Image = Global.Bankopa.My.Resources.Resources.moveprevious
        Me.BindingNavigatorMovePreviousItem.Name = "BindingNavigatorMovePreviousItem"
        Me.BindingNavigatorMovePreviousItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMovePreviousItem.Size = New System.Drawing.Size(23, 22)
        Me.BindingNavigatorMovePreviousItem.Text = "Move previous"
        '
        'BindingNavigatorSeparator
        '
        Me.BindingNavigatorSeparator.Name = "BindingNavigatorSeparator"
        Me.BindingNavigatorSeparator.Size = New System.Drawing.Size(6, 25)
        '
        'BindingNavigatorPositionItem
        '
        Me.BindingNavigatorPositionItem.AccessibleName = "Position"
        Me.BindingNavigatorPositionItem.AutoSize = False
        Me.BindingNavigatorPositionItem.Name = "BindingNavigatorPositionItem"
        Me.BindingNavigatorPositionItem.Size = New System.Drawing.Size(50, 21)
        Me.BindingNavigatorPositionItem.Text = "0"
        Me.BindingNavigatorPositionItem.ToolTipText = "Current position"
        '
        'BindingNavigatorSeparator1
        '
        Me.BindingNavigatorSeparator1.Name = "BindingNavigatorSeparator1"
        Me.BindingNavigatorSeparator1.Size = New System.Drawing.Size(6, 25)
        '
        'BindingNavigatorMoveNextItem
        '
        Me.BindingNavigatorMoveNextItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        '   Me.BindingNavigatorMoveNextItem.Image = Global.Bankopa.My.Resources.Resources.movenext
        Me.BindingNavigatorMoveNextItem.Name = "BindingNavigatorMoveNextItem"
        Me.BindingNavigatorMoveNextItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMoveNextItem.Size = New System.Drawing.Size(23, 22)
        Me.BindingNavigatorMoveNextItem.Text = "Move next"
        '
        'BindingNavigatorMoveLastItem
        '
        Me.BindingNavigatorMoveLastItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        '  Me.BindingNavigatorMoveLastItem.Image = Global.Bankopa.My.Resources.Resources.movelast
        Me.BindingNavigatorMoveLastItem.Name = "BindingNavigatorMoveLastItem"
        Me.BindingNavigatorMoveLastItem.RightToLeftAutoMirrorImage = True
        Me.BindingNavigatorMoveLastItem.Size = New System.Drawing.Size(23, 22)
        Me.BindingNavigatorMoveLastItem.Text = "Move last"
        '
        'BindingNavigatorSeparator2
        '
        Me.BindingNavigatorSeparator2.Name = "BindingNavigatorSeparator2"
        Me.BindingNavigatorSeparator2.Size = New System.Drawing.Size(6, 25)
        '
        'SMSEmailTemplateFilterByComboBox
        '
        Me.SMSEmailTemplateFilterByComboBox.Name = "SMSEmailTemplateFilterByComboBox"
        Me.SMSEmailTemplateFilterByComboBox.Size = New System.Drawing.Size(121, 25)
        Me.SMSEmailTemplateFilterByComboBox.Text = "- Select Filter -"
        '
        'SMSEmailTemplateFilterByTextBox
        '
        Me.SMSEmailTemplateFilterByTextBox.Enabled = True
        Me.SMSEmailTemplateFilterByTextBox.Name = "SMSEmailTemplateFilterByTextBox"
        Me.SMSEmailTemplateFilterByTextBox.Enabled = False
        Me.SMSEmailTemplateFilterByTextBox.Size = New System.Drawing.Size(100, 25)
        '
        'ClearNavButton
        '
        Me.ClearNavButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.ClearNavButton.Enabled = True
        '  Me.ClearNavButton.Image = Global.Bankopa.My.Resources.Resources.Clear
        Me.ClearNavButton.ImageTransparentColor = Color.Black
        Me.ClearNavButton.Name = "ClearNavButton"
        Me.ClearNavButton.Size = New System.Drawing.Size(23, 22)
        Me.ClearNavButton.Text = "C&lear Filter"
        Me.ClearNavButton.ToolTipText = "Clear Filter"
        '
        'PreviewNavButton
        '
        Me.PreviewNavButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.PreviewNavButton.Enabled = True
        '  Me.PreviewNavButton.Image = Global.Bankopa.My.Resources.Resources.Preview
        Me.PreviewNavButton.ImageTransparentColor = Color.Black
        Me.PreviewNavButton.Name = "PreviewNavButton"
        Me.PreviewNavButton.Size = New System.Drawing.Size(23, 22)
        Me.PreviewNavButton.Text = "P&rint Preview"
        Me.PreviewNavButton.ToolTipText = "List Print Preview"
        '
        'ExcelNavButton
        '
        Me.ExcelNavButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.ExcelNavButton.Enabled = True
        '  Me.ExcelNavButton.Image = Global.Bankopa.My.Resources.Resources.page_excel
        Me.ExcelNavButton.ImageTransparentColor = Color.Black
        Me.ExcelNavButton.Name = "ExcelNavButton"
        Me.ExcelNavButton.Size = New System.Drawing.Size(23, 22)
        Me.ExcelNavButton.Text = "E&xport to Excel"
        Me.ExcelNavButton.ToolTipText = "Export to Excel"
        '
        'pdfNavButton
        '
        Me.pdfNavButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        '  Me.pdfNavButton.Image = Global.Bankopa.My.Resources.Resources.pdf
        Me.pdfNavButton.ImageTransparentColor = Color.Magenta
        Me.pdfNavButton.Name = "pdfNavButton"
        Me.pdfNavButton.Size = New System.Drawing.Size(23, 22)
        Me.pdfNavButton.Text = "Send to pdf"
        '
        'EmailNavButton
        '
        Me.EmailNavButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.EmailNavButton.Enabled = True
        '  Me.EmailNavButton.Image = Global.Bankopa.My.Resources.Resources.email
        Me.EmailNavButton.ImageTransparentColor = Color.Magenta
        Me.EmailNavButton.Name = "EmailNavButton"
        Me.EmailNavButton.Size = New System.Drawing.Size(23, 22)
        Me.EmailNavButton.Text = "&Email List"
        '
        'PrintNavButton
        '
        Me.PrintNavButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.PrintNavButton.Enabled = True
        '   Me.PrintNavButton.Image = Global.Bankopa.My.Resources.Resources.Print
        Me.PrintNavButton.ImageTransparentColor = Color.Magenta
        Me.PrintNavButton.Name = "PrintNavButton"
        Me.PrintNavButton.Size = New System.Drawing.Size(23, 22)
        Me.PrintNavButton.Text = "&Print List"
        '
        'navSeparator1
        '
        Me.navSeparator1.Name = "navSeparator1"
        Me.navSeparator1.Size = New System.Drawing.Size(6, 25)
        '
        'navSeparator2
        '
        Me.navSeparator2.Name = "navSeparator2"
        Me.navSeparator2.Size = New System.Drawing.Size(6, 25)
        '
        'VideoNavButton
        '
        Me.VideoNavButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        '    Me.VideoNavButton.Image = Global.Bankopa.My.Resources.Resources.Video
        Me.VideoNavButton.ImageTransparentColor = Color.Magenta
        Me.VideoNavButton.Name = "VideoNavButton"
        Me.VideoNavButton.Size = New System.Drawing.Size(23, 22)
        Me.VideoNavButton.Text = "Stage Video"
        '
        'HelpNavButton
        '
        Me.HelpNavButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        '   Me.HelpNavButton.Image = Global.Bankopa.My.Resources.Resources.help
        Me.HelpNavButton.ImageTransparentColor = Color.Magenta
        Me.HelpNavButton.Name = "HelpNavButton"
        Me.HelpNavButton.Size = New System.Drawing.Size(23, 22)
        Me.HelpNavButton.Text = "Hel&p"
        '
        'FilterNavButton
        '
        Me.FilterNavButton.Name = "FilterNavButton"
        Me.FilterNavButton.Size = New System.Drawing.Size(50, 22)
        Me.FilterNavButton.Text = "Filter by:"
        '
        'ErrorProvider
        '
        Me.ErrorProvider.ContainerControl = Me
        '
        'HelpProvider
        '
        Me.HelpProvider.HelpNamespace = "BankopaHelp.chm"
        '
        'colContextMenu
        '
        Me.colContextMenu.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.SortDGVColButton, Me.GroupDGVColButton, Me.HideDGVColButton, Me.ShowDGVColButton, Me.LockDGVColButton, Me.dgvColSeparator1, Me.RestoreDGVColButton})
        Me.colContextMenu.Name = "ContextMenuStrip1"
        Me.colContextMenu.Size = New System.Drawing.Size(190, 164)
        '
        'SortDGVColButton
        '
        '  Me.SortDGVColButton.Image = Global.Bankopa.My.Resources.Resources.SortByThisColumn
        Me.SortDGVColButton.Name = "SortDGVColButton"
        Me.SortDGVColButton.Size = New System.Drawing.Size(189, 22)
        Me.SortDGVColButton.Text = "&Sort by this Column"
        '
        'GroupDGVColButton
        '
        '    Me.GroupDGVColButton.Image = Global.Bankopa.My.Resources.Resources.GroupByThisColumn
        Me.GroupDGVColButton.Name = "GroupDGVColButton"
        Me.GroupDGVColButton.Size = New System.Drawing.Size(189, 22)
        Me.GroupDGVColButton.Text = "&Group by this Column"
        '
        'HideDGVColButton
        '
        '   Me.HideDGVColButton.Image = Global.Bankopa.My.Resources.Resources.hideThisColumn
        Me.HideDGVColButton.Name = "HideDGVColButton"
        Me.HideDGVColButton.Size = New System.Drawing.Size(189, 22)
        Me.HideDGVColButton.Text = "&Hide this Column"
        '
        'ShowDGVColButton
        '
        '  Me.ShowDGVColButton.Image = Global.Bankopa.My.Resources.Resources.showHiddenColumns
        Me.ShowDGVColButton.Name = "ShowDGVColButton"
        Me.ShowDGVColButton.Size = New System.Drawing.Size(189, 22)
        Me.ShowDGVColButton.Text = "Sh&ow hidden Columns"
        '
        'LockDGVColButton
        '
        '   Me.LockDGVColButton.Image = Global.Bankopa.My.Resources.Resources.pin
        Me.LockDGVColButton.Name = "LockDGVColButton"
        Me.LockDGVColButton.Size = New System.Drawing.Size(189, 22)
        Me.LockDGVColButton.Text = "Sc&roll lock Column"
        '
        'dgvColSeparator1
        '
        Me.dgvColSeparator1.Name = "dgvColSeparator1"
        Me.dgvColSeparator1.Size = New System.Drawing.Size(186, 6)
        '
        'RestoreDGVColButton
        '
        '  Me.RestoreDGVColButton.Image = Global.Bankopa.My.Resources.Resources.restoreColumns
        Me.RestoreDGVColButton.Name = "RestoreDGVColButton"
        Me.RestoreDGVColButton.Size = New System.Drawing.Size(189, 22)
        Me.RestoreDGVColButton.Text = "Restore &Defaults"
        '
        'TextContextMenu
        '
        Me.TextContextMenu.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.CutTextButton, Me.CopyTextButton, Me.PasteTextButton, Me.ToolStripSeparator1, Me.SelectAllTextButton, Me.ClearTextButton})
        Me.TextContextMenu.Name = "ContextMenuStrip1"
        Me.TextContextMenu.Size = New System.Drawing.Size(168, 120)
        '
        'CutTextButton
        '
        '   Me.CutTextButton.Image = Global.Bankopa.My.Resources.Resources.cut
        Me.CutTextButton.Name = "CutTextButton"
        Me.CutTextButton.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.X), System.Windows.Forms.Keys)
        Me.CutTextButton.Size = New System.Drawing.Size(167, 22)
        Me.CutTextButton.Text = "C&ut"
        '
        'CopyTextButton
        '
        '   Me.CopyTextButton.Image = Global.Bankopa.My.Resources.Resources.copy
        Me.CopyTextButton.Name = "CopyTextButton"
        Me.CopyTextButton.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.C), System.Windows.Forms.Keys)
        Me.CopyTextButton.Size = New System.Drawing.Size(167, 22)
        Me.CopyTextButton.Text = "&Copy"
        '
        'PasteTextButton
        '
        '    Me.PasteTextButton.Image = Global.Bankopa.My.Resources.Resources.paste
        Me.PasteTextButton.Name = "PasteTextButton"
        Me.PasteTextButton.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.V), System.Windows.Forms.Keys)
        Me.PasteTextButton.Size = New System.Drawing.Size(167, 22)
        Me.PasteTextButton.Text = "&Paste"
        '
        'ToolStripSeparator1
        '
        Me.ToolStripSeparator1.Name = "ToolStripSeparator1"
        Me.ToolStripSeparator1.Size = New System.Drawing.Size(164, 6)
        '
        'SelectAllTextButton
        '
        '    Me.SelectAllTextButton.Image = Global.Bankopa.My.Resources.Resources.selectAll
        Me.SelectAllTextButton.Name = "SelectAllTextButton"
        Me.SelectAllTextButton.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.A), System.Windows.Forms.Keys)
        Me.SelectAllTextButton.Size = New System.Drawing.Size(167, 22)
        Me.SelectAllTextButton.Text = "Select &All"
        '
        'ClearTextButton
        '
        '   Me.ClearTextButton.Image = Global.Bankopa.My.Resources.Resources.Clear
        Me.ClearTextButton.Name = "ClearTextButton"
        Me.ClearTextButton.Size = New System.Drawing.Size(167, 22)
        Me.ClearTextButton.Text = "C&lear"
        '
        'mainSplitContainer
        '
        Me.mainSplitContainer.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.mainSplitContainer.FixedPanel = System.Windows.Forms.FixedPanel.Panel2
        Me.mainSplitContainer.IsSplitterFixed = True
        Me.mainSplitContainer.SplitterDistance = 1000
        Me.mainSplitContainer.Dock = System.Windows.Forms.DockStyle.Fill
        Me.mainSplitContainer.Location = New System.Drawing.Point(0, 25)
        Me.mainSplitContainer.Name = "mainSplitContainer"
        Me.mainSplitContainer.TabIndex = 3
        '
        'mainSplitContainer.Panel1
        '
        Me.mainSplitContainer.Panel1.Controls.Add(Me.SMSEmailTemplateDataGridView)
        '
        'mainSplitContainer.Panel2
        '
        Me.mainSplitContainer.Panel2.Controls.Add(Me.ButtonsSplitContainer)
        '
        'ButtonsSplitContainer
        '
        Me.ButtonsSplitContainer.Dock = System.Windows.Forms.DockStyle.Fill
        Me.ButtonsSplitContainer.FixedPanel = System.Windows.Forms.FixedPanel.Panel2
        Me.ButtonsSplitContainer.IsSplitterFixed = True
        Me.ButtonsSplitContainer.Location = New System.Drawing.Point(0, 0)
        Me.ButtonsSplitContainer.Name = "ButtonsSplitContainer"
        Me.ButtonsSplitContainer.Orientation = System.Windows.Forms.Orientation.Horizontal
        '
        'ButtonsSplitContainer.Panel1
        '
        Me.ButtonsSplitContainer.Panel1.Controls.Add(Me.AddButton)
        Me.ButtonsSplitContainer.Panel1.Controls.Add(Me.CloneButton)
        Me.ButtonsSplitContainer.Panel1.Controls.Add(Me.EditButton)
        Me.ButtonsSplitContainer.Panel1.Controls.Add(Me.PreviewItemButton)
        Me.ButtonsSplitContainer.Panel1.Controls.Add(Me.RefreshButton)
        Me.ButtonsSplitContainer.Panel1.Controls.Add(Me.InlineEditButton)
        '
        'ButtonsSplitContainer.Panel2
        '
        Me.ButtonsSplitContainer.Panel2.Controls.Add(Me.ActiveCheckBox)
        Me.ButtonsSplitContainer.Panel2.Controls.Add(Me.ActivateButton)
        Me.ButtonsSplitContainer.Panel2.Controls.Add(Me.DelButton)
        Me.ButtonsSplitContainer.Size = New System.Drawing.Size(121, 447)
        Me.ButtonsSplitContainer.SplitterDistance = 342
        Me.ButtonsSplitContainer.TabIndex = 4
        '
        'SMSEmailTemplateList
        '
        Me.AutoScaleDimensions = New SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(794, 476)
        Me.Controls.Add(Me.mainSplitContainer)
        Me.Controls.Add(Me.SMSEmailTemplateBindingNavigator)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
        Me.Name = "SMSEmailTemplateList"
        Me.KeyPreview = True
        Me.HelpProvider.SetHelpKeyword(Me, "SMS Email Template List")
        Me.HelpProvider.SetHelpString(Me, "List of SMSEmailTemplate")
        Me.HelpProvider.SetShowHelp(Me, True)
        Me.ShowInTaskbar = False
Me.Tag = "0|0"
        Me.Text = "   SMS Email Template List"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.dgvContextMenu.ResumeLayout(False)
        Me.colContextMenu.ResumeLayout(False)
        CType(Me.SMSEmailTemplateDataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SMSEmailTemplateBindingNavigator, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ErrorProvider, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SMSEmailTemplateBindingNavigator.ResumeLayout(False)
        Me.SMSEmailTemplateBindingNavigator.PerformLayout()
        Me.TextContextMenu.ResumeLayout(False)
        '
        Me.mainSplitContainer.Panel1.ResumeLayout(False)
        Me.mainSplitContainer.Panel2.ResumeLayout(False)
        Me.mainSplitContainer.Panel2.PerformLayout()
        Me.ButtonsSplitContainer.Panel1.ResumeLayout(False)
        Me.ButtonsSplitContainer.Panel2.ResumeLayout(False)
        Me.ButtonsSplitContainer.Panel2.PerformLayout()
        Me.ButtonsSplitContainer.ResumeLayout(False)
        Me.mainSplitContainer.ResumeLayout(False)
        '
        Me.ResumeLayout(False)
        Me.PerformLayout()
        '
    End Sub
    '
    Friend WithEvents AddButton As System.Windows.Forms.Button
    Friend WithEvents EditButton As System.Windows.Forms.Button
    Friend WithEvents CloneButton As System.Windows.Forms.Button
    Friend WithEvents InlineEditButton As System.Windows.Forms.Button
    Friend WithEvents PreviewItemButton As System.Windows.Forms.Button
    Friend WithEvents RefreshButton As System.Windows.Forms.Button
    Friend WithEvents ActiveCheckBox As System.Windows.Forms.CheckBox
    Friend WithEvents DelButton As System.Windows.Forms.Button
    '
    Friend WithEvents mainSplitContainer As System.Windows.Forms.SplitContainer
    Friend WithEvents ButtonsSplitContainer As System.Windows.Forms.SplitContainer
    '
    Friend WithEvents SMSEmailTemplateBindingNavigator As System.Windows.Forms.BindingNavigator
    Friend WithEvents SMSEmailTemplateBindingNavigatorCountItem As System.Windows.Forms.ToolStripLabel
    Friend WithEvents BindingNavigatorMoveFirstItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorMovePreviousItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorSeparator As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents BindingNavigatorPositionItem As System.Windows.Forms.ToolStripTextBox
    Friend WithEvents BindingNavigatorSeparator1 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents BindingNavigatorMoveNextItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorMoveLastItem As System.Windows.Forms.ToolStripButton
    Friend WithEvents BindingNavigatorSeparator2 As System.Windows.Forms.ToolStripSeparator
    '
    Friend WithEvents SMSEmailTemplateFilterByComboBox As System.Windows.Forms.ToolStripComboBox
    Friend WithEvents SMSEmailTemplateFilterByTextBox As System.Windows.Forms.ToolStripTextBox
    Friend WithEvents ClearNavButton As System.Windows.Forms.ToolStripButton
    Friend WithEvents PreviewNavButton As System.Windows.Forms.ToolStripButton
    Friend WithEvents ExcelNavButton As System.Windows.Forms.ToolStripButton
    Friend WithEvents pdfNavButton As System.Windows.Forms.ToolStripButton
    Friend WithEvents EmailNavButton As System.Windows.Forms.ToolStripButton
    Friend WithEvents PrintNavButton As System.Windows.Forms.ToolStripButton
    Friend WithEvents navSeparator1 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents VideoNavButton As System.Windows.Forms.ToolStripButton
    Friend WithEvents HelpNavButton As System.Windows.Forms.ToolStripButton
    Friend WithEvents navSeparator2 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents FilterNavButton As System.Windows.Forms.ToolStripLabel
    Friend WithEvents SMSEmailTemplateDataGridView As System.Windows.Forms.DataGridView
    '
    Friend WithEvents colContextMenu As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents SortDGVColButton As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents GroupDGVColButton As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents RefreshDGVButton As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents SelectAllDGVButton As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents ShowDGVColButton As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents HideDGVColButton As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents LockDGVColButton As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents dgvColSeparator1 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents RestoreDGVColButton As System.Windows.Forms.ToolStripMenuItem

    Friend WithEvents TextContextMenu As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents CutTextButton As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents CopyTextButton As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents PasteTextButton As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents SelectAllTextButton As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents ClearTextButton As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents ToolStripSeparator1 As System.Windows.Forms.ToolStripSeparator

    '
    Friend WithEvents dgvContextMenu As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents dgvSeparator1 As System.Windows.Forms.ToolStripSeparator
    '
    Friend WithEvents AddDGVButton As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents EditDGVButton As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents CloneDGVButton As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents DeleteDGVButton As System.Windows.Forms.ToolStripMenuItem
    '
    Friend WithEvents dgvSeparator2 As System.Windows.Forms.ToolStripSeparator
    '
    Friend WithEvents PreviewDGVButton As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents PdfDGVButton As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents EmailDGVButton As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents PrintDGVButton As System.Windows.Forms.ToolStripMenuItem
    '
    Friend WithEvents dgvSeparator3 As System.Windows.Forms.ToolStripSeparator
    '
    Friend WithEvents ActivateDGVButton As System.Windows.Forms.ToolStripMenuItem
    '
    Friend WithEvents ActivateButton As System.Windows.Forms.Button
    Friend WithEvents ErrorProvider As System.Windows.Forms.ErrorProvider
    Friend WithEvents HelpProvider As System.Windows.Forms.HelpProvider
    Friend WithEvents dgvSMSTemplateIDSMSEmailTemplateTextBox As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvmyGuidSMSEmailTemplateTextBox As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvisSMSSMSEmailTemplateCheckBox As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents dgvCategoryIDSMSEmailTemplateTextBox As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvTemplateSMSEmailTemplateTextBox As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvMessageSMSEmailTemplateTextBox As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvSignatureSMSEmailTemplateTextBox As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents dgvLastUpdatedSMSEmailTemplateTextBox As System.Windows.Forms.DataGridViewTextBoxColumn

    Friend WithEvents dgvSNoSMSEmailTemplate As System.Windows.Forms.DataGridViewTextBoxColumn

End Class
