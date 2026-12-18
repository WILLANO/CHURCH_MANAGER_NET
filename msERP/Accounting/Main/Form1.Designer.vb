<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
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
        Me.components = New System.ComponentModel.Container
        Me.ComboBox1 = New System.Windows.Forms.ComboBox
        Me.AccountsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.MainDataSet = New Global.ChurchManagement.MainDataSet
        Me.AccountsTableAdapter = New Global.ChurchManagement.MainDataSetTableAdapters.AccountsTableAdapter
        Me.PaidRichTextBox = New System.Windows.Forms.RichTextBox
        CType(Me.AccountsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MainDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'ComboBox1
        '
        Me.ComboBox1.DataBindings.Add(New System.Windows.Forms.Binding("SelectedValue", Me.AccountsBindingSource, "AccountID", True))
        Me.ComboBox1.DataSource = Me.AccountsBindingSource
        Me.ComboBox1.DisplayMember = "Account"
        Me.ComboBox1.FormattingEnabled = True
        Me.ComboBox1.Location = New System.Drawing.Point(27, 12)
        Me.ComboBox1.Name = "ComboBox1"
        Me.ComboBox1.Size = New System.Drawing.Size(121, 21)
        Me.ComboBox1.TabIndex = 0
        Me.ComboBox1.ValueMember = "AccountID"
        '
        'AccountsBindingSource
        '
        Me.AccountsBindingSource.DataMember = "Accounts"
        Me.AccountsBindingSource.DataSource = Me.MainDataSet
        '
        'MainDataSet
        '
        Me.MainDataSet.DataSetName = "MainDataSet"
        Me.MainDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'AccountsTableAdapter
        '
        Me.AccountsTableAdapter.ClearBeforeFill = True
        '
        'PaidRichTextBox
        '
        Me.PaidRichTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.PaidRichTextBox.Font = New System.Drawing.Font("Times New Roman", 8.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PaidRichTextBox.ForeColor = System.Drawing.Color.Red
        Me.PaidRichTextBox.Location = New System.Drawing.Point(126, 80)
        Me.PaidRichTextBox.Multiline = False
        Me.PaidRichTextBox.Name = "PaidRichTextBox"
        Me.PaidRichTextBox.ReadOnly = True
        Me.PaidRichTextBox.Size = New System.Drawing.Size(101, 61)
        Me.PaidRichTextBox.TabIndex = 1
        Me.PaidRichTextBox.Text = "Paid!"
        Me.PaidRichTextBox.Visible = False
        Me.PaidRichTextBox.ZoomFactor = 4.0!
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(442, 208)
        Me.Controls.Add(Me.PaidRichTextBox)
        Me.Controls.Add(Me.ComboBox1)
        Me.Name = "Form1"
        Me.Text = "Form1"
        CType(Me.AccountsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MainDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents ComboBox1 As System.Windows.Forms.ComboBox
    Friend WithEvents MainDataSet As Global.ChurchManagement.MainDataSet
    Friend WithEvents AccountsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents AccountsTableAdapter As Global.ChurchManagement.MainDataSetTableAdapters.AccountsTableAdapter
    Friend WithEvents PaidRichTextBox As System.Windows.Forms.RichTextBox
End Class
