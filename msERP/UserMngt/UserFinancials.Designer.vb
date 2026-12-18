<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UserFinancials
    Inherits System.Windows.Forms.UserControl

    'UserControl overrides dispose to clean up the component list.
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
        Me.RoleIDLabel = New System.Windows.Forms.Label()
        Me.ItemsLabel = New System.Windows.Forms.Label()
        Me.SupplierLabel = New System.Windows.Forms.Label()
        Me.TenantLabel = New System.Windows.Forms.Label()
        Me.UnitLabel = New System.Windows.Forms.Label()
        Me.PropertyLabel = New System.Windows.Forms.Label()
        Me.LandlordLabel = New System.Windows.Forms.Label()
        Me.BankingLabel = New System.Windows.Forms.Label()
        Me.CompanyInfoLabel = New System.Windows.Forms.Label()
        Me.Bill_Adm = New System.Windows.Forms.CheckBox()
        Me.ReceivePymt_Adm = New System.Windows.Forms.CheckBox()
        Me.CreditNote_Adm = New System.Windows.Forms.CheckBox()
        Me.Invoice_Adm = New System.Windows.Forms.CheckBox()
        Me.ModulesGroupBox = New System.Windows.Forms.GroupBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.TableLayoutPanel = New System.Windows.Forms.TableLayoutPanel()
        Me.PayCash_User = New System.Windows.Forms.CheckBox()
        Me.PayCash_Adm = New System.Windows.Forms.CheckBox()
        Me.PayCash_Sup = New System.Windows.Forms.CheckBox()
        Me.PayCash_Anon = New System.Windows.Forms.CheckBox()
        Me.ReceiveCash_Anon = New System.Windows.Forms.CheckBox()
        Me.ReceiveCash_Sup = New System.Windows.Forms.CheckBox()
        Me.ReceiveCash_Adm = New System.Windows.Forms.CheckBox()
        Me.ReceiveCash_User = New System.Windows.Forms.CheckBox()
        Me.PayBill_Anon = New System.Windows.Forms.CheckBox()
        Me.PayBill_Sup = New System.Windows.Forms.CheckBox()
        Me.PayBill_Adm = New System.Windows.Forms.CheckBox()
        Me.PayBill_User = New System.Windows.Forms.CheckBox()
        Me.Quote_Anon = New System.Windows.Forms.CheckBox()
        Me.Quote_User = New System.Windows.Forms.CheckBox()
        Me.Quote_Sup = New System.Windows.Forms.CheckBox()
        Me.Quote_Adm = New System.Windows.Forms.CheckBox()
        Me.Bill_Anon = New System.Windows.Forms.CheckBox()
        Me.Bill_User = New System.Windows.Forms.CheckBox()
        Me.Bill_Sup = New System.Windows.Forms.CheckBox()
        Me.ReceivePymt_Anon = New System.Windows.Forms.CheckBox()
        Me.ReceivePymt_User = New System.Windows.Forms.CheckBox()
        Me.ReceivePymt_Sup = New System.Windows.Forms.CheckBox()
        Me.CreditNote_Anon = New System.Windows.Forms.CheckBox()
        Me.CreditNote_User = New System.Windows.Forms.CheckBox()
        Me.CreditNote_Sup = New System.Windows.Forms.CheckBox()
        Me.Invoice_Sup = New System.Windows.Forms.CheckBox()
        Me.Invoice_Anon = New System.Windows.Forms.CheckBox()
        Me.Invoice_User = New System.Windows.Forms.CheckBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.DefaultsButton = New System.Windows.Forms.Button()
        Me.ResetButton = New System.Windows.Forms.Button()
        Me.TextBox1 = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.myDataSet = New ChurchManagement.MainDataSet()
        Me.TableAdapterManager = New ChurchManagement.MainDataSetTableAdapters.TableAdapterManager()
        Me.UserFinancialsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.UserFinancialsTableAdapter = New ChurchManagement.MainDataSetTableAdapters.UserFinancialsTableAdapter()
        Me.ModulesGroupBox.SuspendLayout()
        Me.TableLayoutPanel.SuspendLayout()
        CType(Me.myDataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UserFinancialsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'RoleIDLabel
        '
        Me.RoleIDLabel.AutoSize = True
        Me.RoleIDLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Underline), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RoleIDLabel.Location = New System.Drawing.Point(35, 68)
        Me.RoleIDLabel.Name = "RoleIDLabel"
        Me.RoleIDLabel.Size = New System.Drawing.Size(68, 13)
        Me.RoleIDLabel.TabIndex = 3
        Me.RoleIDLabel.Text = "Operations"
        '
        'ItemsLabel
        '
        Me.ItemsLabel.AutoSize = True
        Me.ItemsLabel.Location = New System.Drawing.Point(35, 284)
        Me.ItemsLabel.Name = "ItemsLabel"
        Me.ItemsLabel.Size = New System.Drawing.Size(36, 13)
        Me.ItemsLabel.TabIndex = 67
        Me.ItemsLabel.Text = "Tithes"
        '
        'SupplierLabel
        '
        Me.SupplierLabel.AutoSize = True
        Me.SupplierLabel.Location = New System.Drawing.Point(35, 257)
        Me.SupplierLabel.Name = "SupplierLabel"
        Me.SupplierLabel.Size = New System.Drawing.Size(77, 13)
        Me.SupplierLabel.TabIndex = 66
        Me.SupplierLabel.Text = "Receive Cash:"
        '
        'TenantLabel
        '
        Me.TenantLabel.AutoSize = True
        Me.TenantLabel.Location = New System.Drawing.Point(35, 230)
        Me.TenantLabel.Name = "TenantLabel"
        Me.TenantLabel.Size = New System.Drawing.Size(100, 13)
        Me.TenantLabel.TabIndex = 65
        Me.TenantLabel.Text = "Pay Bill/Debit Note:"
        '
        'UnitLabel
        '
        Me.UnitLabel.AutoSize = True
        Me.UnitLabel.Location = New System.Drawing.Point(35, 203)
        Me.UnitLabel.Name = "UnitLabel"
        Me.UnitLabel.Size = New System.Drawing.Size(118, 13)
        Me.UnitLabel.TabIndex = 64
        Me.UnitLabel.Text = "Record Bill/Item Recpt:"
        '
        'PropertyLabel
        '
        Me.PropertyLabel.AutoSize = True
        Me.PropertyLabel.Location = New System.Drawing.Point(35, 176)
        Me.PropertyLabel.Name = "PropertyLabel"
        Me.PropertyLabel.Size = New System.Drawing.Size(54, 13)
        Me.PropertyLabel.TabIndex = 63
        Me.PropertyLabel.Text = "Reversals"
        '
        'LandlordLabel
        '
        Me.LandlordLabel.AutoSize = True
        Me.LandlordLabel.Location = New System.Drawing.Point(35, 149)
        Me.LandlordLabel.Name = "LandlordLabel"
        Me.LandlordLabel.Size = New System.Drawing.Size(94, 13)
        Me.LandlordLabel.TabIndex = 62
        Me.LandlordLabel.Text = "Receive Payment:"
        '
        'BankingLabel
        '
        Me.BankingLabel.AutoSize = True
        Me.BankingLabel.Location = New System.Drawing.Point(35, 122)
        Me.BankingLabel.Name = "BankingLabel"
        Me.BankingLabel.Size = New System.Drawing.Size(48, 13)
        Me.BankingLabel.TabIndex = 61
        Me.BankingLabel.Text = "Pledges:"
        '
        'CompanyInfoLabel
        '
        Me.CompanyInfoLabel.AutoSize = True
        Me.CompanyInfoLabel.Location = New System.Drawing.Point(35, 95)
        Me.CompanyInfoLabel.Name = "CompanyInfoLabel"
        Me.CompanyInfoLabel.Size = New System.Drawing.Size(99, 13)
        Me.CompanyInfoLabel.TabIndex = 60
        Me.CompanyInfoLabel.Text = "Quote/Sales Order:"
        '
        'Bill_Adm
        '
        Me.Bill_Adm.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Bill_Adm.Location = New System.Drawing.Point(31, 113)
        Me.Bill_Adm.Name = "Bill_Adm"
        Me.Bill_Adm.Size = New System.Drawing.Size(17, 19)
        Me.Bill_Adm.TabIndex = 54
        '
        'ReceivePymt_Adm
        '
        Me.ReceivePymt_Adm.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.ReceivePymt_Adm.Location = New System.Drawing.Point(31, 86)
        Me.ReceivePymt_Adm.Name = "ReceivePymt_Adm"
        Me.ReceivePymt_Adm.Size = New System.Drawing.Size(17, 19)
        Me.ReceivePymt_Adm.TabIndex = 53
        '
        'CreditNote_Adm
        '
        Me.CreditNote_Adm.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.CreditNote_Adm.Location = New System.Drawing.Point(31, 59)
        Me.CreditNote_Adm.Name = "CreditNote_Adm"
        Me.CreditNote_Adm.Size = New System.Drawing.Size(17, 19)
        Me.CreditNote_Adm.TabIndex = 52
        '
        'Invoice_Adm
        '
        Me.Invoice_Adm.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Invoice_Adm.Location = New System.Drawing.Point(31, 32)
        Me.Invoice_Adm.Name = "Invoice_Adm"
        Me.Invoice_Adm.Size = New System.Drawing.Size(17, 19)
        Me.Invoice_Adm.TabIndex = 51
        '
        'ModulesGroupBox
        '
        Me.ModulesGroupBox.BackColor = System.Drawing.SystemColors.Info
        Me.ModulesGroupBox.Controls.Add(Me.ItemsLabel)
        Me.ModulesGroupBox.Controls.Add(Me.SupplierLabel)
        Me.ModulesGroupBox.Controls.Add(Me.TenantLabel)
        Me.ModulesGroupBox.Controls.Add(Me.UnitLabel)
        Me.ModulesGroupBox.Controls.Add(Me.PropertyLabel)
        Me.ModulesGroupBox.Controls.Add(Me.LandlordLabel)
        Me.ModulesGroupBox.Controls.Add(Me.BankingLabel)
        Me.ModulesGroupBox.Controls.Add(Me.CompanyInfoLabel)
        Me.ModulesGroupBox.Controls.Add(Me.Label9)
        Me.ModulesGroupBox.Controls.Add(Me.Label8)
        Me.ModulesGroupBox.Controls.Add(Me.TableLayoutPanel)
        Me.ModulesGroupBox.Controls.Add(Me.Label7)
        Me.ModulesGroupBox.Controls.Add(Me.DefaultsButton)
        Me.ModulesGroupBox.Controls.Add(Me.ResetButton)
        Me.ModulesGroupBox.Controls.Add(Me.TextBox1)
        Me.ModulesGroupBox.Controls.Add(Me.Label5)
        Me.ModulesGroupBox.Controls.Add(Me.Label6)
        Me.ModulesGroupBox.Controls.Add(Me.RoleIDLabel)
        Me.ModulesGroupBox.Location = New System.Drawing.Point(20, 10)
        Me.ModulesGroupBox.Name = "ModulesGroupBox"
        Me.ModulesGroupBox.Size = New System.Drawing.Size(500, 410)
        Me.ModulesGroupBox.TabIndex = 48
        Me.ModulesGroupBox.TabStop = False
        Me.ModulesGroupBox.Text = "Financial Operations"
        '
        'Label9
        '
        Me.Label9.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.Location = New System.Drawing.Point(394, 68)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(62, 13)
        Me.Label9.TabIndex = 52
        Me.Label9.Text = "Anonymous"
        '
        'Label8
        '
        Me.Label8.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.Location = New System.Drawing.Point(332, 68)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(29, 13)
        Me.Label8.TabIndex = 51
        Me.Label8.Text = "User"
        '
        'TableLayoutPanel
        '
        Me.TableLayoutPanel.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.Inset
        Me.TableLayoutPanel.ColumnCount = 4
        Me.TableLayoutPanel.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 75.0!))
        Me.TableLayoutPanel.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 75.0!))
        Me.TableLayoutPanel.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 75.0!))
        Me.TableLayoutPanel.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 89.0!))
        Me.TableLayoutPanel.Controls.Add(Me.PayCash_User, 0, 7)
        Me.TableLayoutPanel.Controls.Add(Me.PayCash_Adm, 0, 7)
        Me.TableLayoutPanel.Controls.Add(Me.PayCash_Sup, 0, 7)
        Me.TableLayoutPanel.Controls.Add(Me.PayCash_Anon, 0, 7)
        Me.TableLayoutPanel.Controls.Add(Me.ReceiveCash_Anon, 0, 6)
        Me.TableLayoutPanel.Controls.Add(Me.ReceiveCash_Sup, 0, 6)
        Me.TableLayoutPanel.Controls.Add(Me.ReceiveCash_Adm, 0, 6)
        Me.TableLayoutPanel.Controls.Add(Me.ReceiveCash_User, 0, 6)
        Me.TableLayoutPanel.Controls.Add(Me.PayBill_Anon, 0, 5)
        Me.TableLayoutPanel.Controls.Add(Me.PayBill_Sup, 0, 5)
        Me.TableLayoutPanel.Controls.Add(Me.PayBill_Adm, 0, 5)
        Me.TableLayoutPanel.Controls.Add(Me.PayBill_User, 0, 5)
        Me.TableLayoutPanel.Controls.Add(Me.Quote_Anon, 3, 0)
        Me.TableLayoutPanel.Controls.Add(Me.Quote_User, 2, 0)
        Me.TableLayoutPanel.Controls.Add(Me.Quote_Sup, 1, 0)
        Me.TableLayoutPanel.Controls.Add(Me.Quote_Adm, 0, 0)
        Me.TableLayoutPanel.Controls.Add(Me.Bill_Adm, 0, 4)
        Me.TableLayoutPanel.Controls.Add(Me.Bill_Anon, 3, 4)
        Me.TableLayoutPanel.Controls.Add(Me.Bill_User, 2, 4)
        Me.TableLayoutPanel.Controls.Add(Me.Bill_Sup, 1, 4)
        Me.TableLayoutPanel.Controls.Add(Me.ReceivePymt_Adm, 0, 3)
        Me.TableLayoutPanel.Controls.Add(Me.ReceivePymt_Anon, 3, 3)
        Me.TableLayoutPanel.Controls.Add(Me.ReceivePymt_User, 2, 3)
        Me.TableLayoutPanel.Controls.Add(Me.ReceivePymt_Sup, 1, 3)
        Me.TableLayoutPanel.Controls.Add(Me.CreditNote_Adm, 0, 2)
        Me.TableLayoutPanel.Controls.Add(Me.CreditNote_Anon, 3, 2)
        Me.TableLayoutPanel.Controls.Add(Me.CreditNote_User, 2, 2)
        Me.TableLayoutPanel.Controls.Add(Me.CreditNote_Sup, 1, 2)
        Me.TableLayoutPanel.Controls.Add(Me.Invoice_Adm, 0, 1)
        Me.TableLayoutPanel.Controls.Add(Me.Invoice_Sup, 1, 1)
        Me.TableLayoutPanel.Controls.Add(Me.Invoice_Anon, 3, 1)
        Me.TableLayoutPanel.Controls.Add(Me.Invoice_User, 2, 1)
        Me.TableLayoutPanel.Location = New System.Drawing.Point(154, 88)
        Me.TableLayoutPanel.Name = "TableLayoutPanel"
        Me.TableLayoutPanel.RowCount = 8
        Me.TableLayoutPanel.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25.0!))
        Me.TableLayoutPanel.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25.0!))
        Me.TableLayoutPanel.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25.0!))
        Me.TableLayoutPanel.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25.0!))
        Me.TableLayoutPanel.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25.0!))
        Me.TableLayoutPanel.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25.0!))
        Me.TableLayoutPanel.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25.0!))
        Me.TableLayoutPanel.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25.0!))
        Me.TableLayoutPanel.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.TableLayoutPanel.Size = New System.Drawing.Size(312, 219)
        Me.TableLayoutPanel.TabIndex = 59
        '
        'PayCash_User
        '
        Me.PayCash_User.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.PayCash_User.Location = New System.Drawing.Point(31, 194)
        Me.PayCash_User.Name = "PayCash_User"
        Me.PayCash_User.Size = New System.Drawing.Size(17, 19)
        Me.PayCash_User.TabIndex = 66
        '
        'PayCash_Adm
        '
        Me.PayCash_Adm.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.PayCash_Adm.Location = New System.Drawing.Point(108, 194)
        Me.PayCash_Adm.Name = "PayCash_Adm"
        Me.PayCash_Adm.Size = New System.Drawing.Size(17, 19)
        Me.PayCash_Adm.TabIndex = 65
        '
        'PayCash_Sup
        '
        Me.PayCash_Sup.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.PayCash_Sup.Location = New System.Drawing.Point(269, 194)
        Me.PayCash_Sup.Name = "PayCash_Sup"
        Me.PayCash_Sup.Size = New System.Drawing.Size(17, 19)
        Me.PayCash_Sup.TabIndex = 63
        '
        'PayCash_Anon
        '
        Me.PayCash_Anon.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.PayCash_Anon.Location = New System.Drawing.Point(185, 194)
        Me.PayCash_Anon.Name = "PayCash_Anon"
        Me.PayCash_Anon.Size = New System.Drawing.Size(17, 19)
        Me.PayCash_Anon.TabIndex = 64
        '
        'ReceiveCash_Anon
        '
        Me.ReceiveCash_Anon.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.ReceiveCash_Anon.Location = New System.Drawing.Point(185, 167)
        Me.ReceiveCash_Anon.Name = "ReceiveCash_Anon"
        Me.ReceiveCash_Anon.Size = New System.Drawing.Size(17, 19)
        Me.ReceiveCash_Anon.TabIndex = 62
        '
        'ReceiveCash_Sup
        '
        Me.ReceiveCash_Sup.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.ReceiveCash_Sup.Location = New System.Drawing.Point(31, 167)
        Me.ReceiveCash_Sup.Name = "ReceiveCash_Sup"
        Me.ReceiveCash_Sup.Size = New System.Drawing.Size(17, 19)
        Me.ReceiveCash_Sup.TabIndex = 61
        '
        'ReceiveCash_Adm
        '
        Me.ReceiveCash_Adm.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.ReceiveCash_Adm.Location = New System.Drawing.Point(108, 167)
        Me.ReceiveCash_Adm.Name = "ReceiveCash_Adm"
        Me.ReceiveCash_Adm.Size = New System.Drawing.Size(17, 19)
        Me.ReceiveCash_Adm.TabIndex = 59
        '
        'ReceiveCash_User
        '
        Me.ReceiveCash_User.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.ReceiveCash_User.Location = New System.Drawing.Point(269, 167)
        Me.ReceiveCash_User.Name = "ReceiveCash_User"
        Me.ReceiveCash_User.Size = New System.Drawing.Size(17, 19)
        Me.ReceiveCash_User.TabIndex = 60
        '
        'PayBill_Anon
        '
        Me.PayBill_Anon.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.PayBill_Anon.Location = New System.Drawing.Point(185, 140)
        Me.PayBill_Anon.Name = "PayBill_Anon"
        Me.PayBill_Anon.Size = New System.Drawing.Size(17, 19)
        Me.PayBill_Anon.TabIndex = 58
        '
        'PayBill_Sup
        '
        Me.PayBill_Sup.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.PayBill_Sup.Location = New System.Drawing.Point(269, 140)
        Me.PayBill_Sup.Name = "PayBill_Sup"
        Me.PayBill_Sup.Size = New System.Drawing.Size(17, 19)
        Me.PayBill_Sup.TabIndex = 57
        '
        'PayBill_Adm
        '
        Me.PayBill_Adm.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.PayBill_Adm.Location = New System.Drawing.Point(31, 140)
        Me.PayBill_Adm.Name = "PayBill_Adm"
        Me.PayBill_Adm.Size = New System.Drawing.Size(17, 19)
        Me.PayBill_Adm.TabIndex = 55
        '
        'PayBill_User
        '
        Me.PayBill_User.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.PayBill_User.Location = New System.Drawing.Point(108, 140)
        Me.PayBill_User.Name = "PayBill_User"
        Me.PayBill_User.Size = New System.Drawing.Size(17, 19)
        Me.PayBill_User.TabIndex = 56
        '
        'Quote_Anon
        '
        Me.Quote_Anon.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Quote_Anon.Location = New System.Drawing.Point(269, 7)
        Me.Quote_Anon.Name = "Quote_Anon"
        Me.Quote_Anon.Size = New System.Drawing.Size(17, 15)
        Me.Quote_Anon.TabIndex = 6
        '
        'Quote_User
        '
        Me.Quote_User.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Quote_User.Location = New System.Drawing.Point(185, 7)
        Me.Quote_User.Name = "Quote_User"
        Me.Quote_User.Size = New System.Drawing.Size(17, 15)
        Me.Quote_User.TabIndex = 6
        '
        'Quote_Sup
        '
        Me.Quote_Sup.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Quote_Sup.Location = New System.Drawing.Point(109, 7)
        Me.Quote_Sup.Name = "Quote_Sup"
        Me.Quote_Sup.Size = New System.Drawing.Size(15, 15)
        Me.Quote_Sup.TabIndex = 6
        Me.Quote_Sup.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Quote_Adm
        '
        Me.Quote_Adm.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Quote_Adm.Location = New System.Drawing.Point(32, 7)
        Me.Quote_Adm.Name = "Quote_Adm"
        Me.Quote_Adm.Size = New System.Drawing.Size(14, 15)
        Me.Quote_Adm.TabIndex = 50
        '
        'Bill_Anon
        '
        Me.Bill_Anon.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Bill_Anon.Location = New System.Drawing.Point(269, 113)
        Me.Bill_Anon.Name = "Bill_Anon"
        Me.Bill_Anon.Size = New System.Drawing.Size(17, 19)
        Me.Bill_Anon.TabIndex = 14
        '
        'Bill_User
        '
        Me.Bill_User.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Bill_User.Location = New System.Drawing.Point(185, 113)
        Me.Bill_User.Name = "Bill_User"
        Me.Bill_User.Size = New System.Drawing.Size(17, 19)
        Me.Bill_User.TabIndex = 14
        '
        'Bill_Sup
        '
        Me.Bill_Sup.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Bill_Sup.Location = New System.Drawing.Point(108, 113)
        Me.Bill_Sup.Name = "Bill_Sup"
        Me.Bill_Sup.Size = New System.Drawing.Size(17, 19)
        Me.Bill_Sup.TabIndex = 14
        '
        'ReceivePymt_Anon
        '
        Me.ReceivePymt_Anon.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.ReceivePymt_Anon.Location = New System.Drawing.Point(269, 86)
        Me.ReceivePymt_Anon.Name = "ReceivePymt_Anon"
        Me.ReceivePymt_Anon.Size = New System.Drawing.Size(17, 19)
        Me.ReceivePymt_Anon.TabIndex = 12
        '
        'ReceivePymt_User
        '
        Me.ReceivePymt_User.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.ReceivePymt_User.Location = New System.Drawing.Point(185, 86)
        Me.ReceivePymt_User.Name = "ReceivePymt_User"
        Me.ReceivePymt_User.Size = New System.Drawing.Size(17, 19)
        Me.ReceivePymt_User.TabIndex = 12
        '
        'ReceivePymt_Sup
        '
        Me.ReceivePymt_Sup.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.ReceivePymt_Sup.Location = New System.Drawing.Point(108, 86)
        Me.ReceivePymt_Sup.Name = "ReceivePymt_Sup"
        Me.ReceivePymt_Sup.Size = New System.Drawing.Size(17, 19)
        Me.ReceivePymt_Sup.TabIndex = 12
        '
        'CreditNote_Anon
        '
        Me.CreditNote_Anon.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.CreditNote_Anon.Location = New System.Drawing.Point(269, 59)
        Me.CreditNote_Anon.Name = "CreditNote_Anon"
        Me.CreditNote_Anon.Size = New System.Drawing.Size(17, 19)
        Me.CreditNote_Anon.TabIndex = 10
        '
        'CreditNote_User
        '
        Me.CreditNote_User.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.CreditNote_User.Location = New System.Drawing.Point(185, 59)
        Me.CreditNote_User.Name = "CreditNote_User"
        Me.CreditNote_User.Size = New System.Drawing.Size(17, 19)
        Me.CreditNote_User.TabIndex = 10
        '
        'CreditNote_Sup
        '
        Me.CreditNote_Sup.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.CreditNote_Sup.Location = New System.Drawing.Point(108, 59)
        Me.CreditNote_Sup.Name = "CreditNote_Sup"
        Me.CreditNote_Sup.Size = New System.Drawing.Size(17, 19)
        Me.CreditNote_Sup.TabIndex = 10
        '
        'Invoice_Sup
        '
        Me.Invoice_Sup.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Invoice_Sup.Location = New System.Drawing.Point(108, 32)
        Me.Invoice_Sup.Name = "Invoice_Sup"
        Me.Invoice_Sup.Size = New System.Drawing.Size(17, 19)
        Me.Invoice_Sup.TabIndex = 8
        '
        'Invoice_Anon
        '
        Me.Invoice_Anon.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Invoice_Anon.Location = New System.Drawing.Point(269, 32)
        Me.Invoice_Anon.Name = "Invoice_Anon"
        Me.Invoice_Anon.Size = New System.Drawing.Size(17, 19)
        Me.Invoice_Anon.TabIndex = 8
        '
        'Invoice_User
        '
        Me.Invoice_User.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Invoice_User.Location = New System.Drawing.Point(185, 32)
        Me.Invoice_User.Name = "Invoice_User"
        Me.Invoice_User.Size = New System.Drawing.Size(17, 19)
        Me.Invoice_User.TabIndex = 8
        '
        'Label7
        '
        Me.Label7.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(240, 68)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(60, 13)
        Me.Label7.TabIndex = 50
        Me.Label7.Text = "Super User"
        '
        'DefaultsButton
        '
        Me.DefaultsButton.Location = New System.Drawing.Point(321, 339)
        Me.DefaultsButton.Name = "DefaultsButton"
        Me.DefaultsButton.Size = New System.Drawing.Size(69, 23)
        Me.DefaultsButton.TabIndex = 53
        Me.DefaultsButton.Text = "&Defaults"
        Me.DefaultsButton.UseVisualStyleBackColor = True
        '
        'ResetButton
        '
        Me.ResetButton.Location = New System.Drawing.Point(397, 339)
        Me.ResetButton.Name = "ResetButton"
        Me.ResetButton.Size = New System.Drawing.Size(69, 23)
        Me.ResetButton.TabIndex = 52
        Me.ResetButton.Text = "&Reset"
        Me.ResetButton.UseVisualStyleBackColor = True
        '
        'TextBox1
        '
        Me.TextBox1.Location = New System.Drawing.Point(154, 17)
        Me.TextBox1.Multiline = True
        Me.TextBox1.Name = "TextBox1"
        Me.TextBox1.Size = New System.Drawing.Size(312, 37)
        Me.TextBox1.TabIndex = 51
        Me.TextBox1.Text = "Tick if the user group can access this module. Note that the functions after acce" & _
            "ss are set separately"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(-3, 167)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(0, 13)
        Me.Label5.TabIndex = 50
        '
        'Label6
        '
        Me.Label6.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(160, 68)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(67, 13)
        Me.Label6.TabIndex = 58
        Me.Label6.Text = "Administrator"
        '
        'myDataSet
        '
        Me.myDataSet.DataSetName = "mainDataSet"
        Me.myDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'TableAdapterManager
        '
        Me.TableAdapterManager.AcBSTypeTableAdapter = Nothing
        Me.TableAdapterManager.AccountsTableAdapter = Nothing
        Me.TableAdapterManager.AccountTableAdapter = Nothing
        Me.TableAdapterManager.AccountTypeTableAdapter = Nothing
        Me.TableAdapterManager.AcHeadingTableAdapter = Nothing
        Me.TableAdapterManager.ActivityDisbursementTableAdapter = Nothing
        Me.TableAdapterManager.ActivitySponsorsTableAdapter = Nothing
        Me.TableAdapterManager.ActivityTableAdapter = Nothing
        Me.TableAdapterManager.ActPostingTableAdapter = Nothing
        Me.TableAdapterManager.AdvancesTableAdapter = Nothing
        Me.TableAdapterManager.AnnDetailsTableAdapter = Nothing
        Me.TableAdapterManager.AnniversaryTableAdapter = Nothing
        Me.TableAdapterManager.AssignmentsControlTableAdapter = Nothing
        Me.TableAdapterManager.AssignmentsTableAdapter = Nothing
        Me.TableAdapterManager.AssignmentTypesTableAdapter = Nothing
        Me.TableAdapterManager.AuditTrailTableAdapter = Nothing
        Me.TableAdapterManager.BackupDataSetBeforeUpdate = False
        Me.TableAdapterManager.BankListTableAdapter = Nothing
        Me.TableAdapterManager.BaptismStatusTableAdapter = Nothing
        Me.TableAdapterManager.BasisTableAdapter = Nothing
        Me.TableAdapterManager.BranchesTableAdapter = Nothing
        Me.TableAdapterManager.BudgetTableAdapter = Nothing
        Me.TableAdapterManager.CalendarDayTableAdapter = Nothing
        Me.TableAdapterManager.CalendarMonthTableAdapter = Nothing
        Me.TableAdapterManager.CalendarYearTableAdapter = Nothing
        Me.TableAdapterManager.ChargePerTableAdapter = Nothing
        Me.TableAdapterManager.ClassOfTransTableAdapter = Nothing
        Me.TableAdapterManager.ClientCategoryTableAdapter = Nothing
        Me.TableAdapterManager.CommissionsStatusTableAdapter = Nothing
        Me.TableAdapterManager.CommissionsTableAdapter = Nothing
        Me.TableAdapterManager.CompanyInfoTableAdapter = Nothing
        Me.TableAdapterManager.Connection = Nothing
        Me.TableAdapterManager.ConstantTableAdapter = Nothing
        Me.TableAdapterManager.ConversionStatusTableAdapter = Nothing
        Me.TableAdapterManager.CountryTableAdapter = Nothing
        Me.TableAdapterManager.CurrencyTableAdapter = Nothing
        Me.TableAdapterManager.CustomerNoteTableAdapter = Nothing
        Me.TableAdapterManager.CustomerOverPaymentTableAdapter = Nothing
        Me.TableAdapterManager.CustomerTableAdapter = Nothing
        Me.TableAdapterManager.DeliveryModeTableAdapter = Nothing
        Me.TableAdapterManager.DepartmentTableAdapter = Nothing
        Me.TableAdapterManager.DepreciationMethodTableAdapter = Nothing
        Me.TableAdapterManager.DesignationsTableAdapter = Nothing
        Me.TableAdapterManager.DrCrTableAdapter = Nothing
        Me.TableAdapterManager.EmailCredentialsTableAdapter = Nothing
        Me.TableAdapterManager.EmailTableAdapter = Nothing
        Me.TableAdapterManager.EmpAllowancesTableAdapter = Nothing
        Me.TableAdapterManager.EmpAllowTypeTableAdapter = Nothing
        Me.TableAdapterManager.EmpCarTableAdapter = Nothing
        Me.TableAdapterManager.EmpCategoryTableAdapter = Nothing
        Me.TableAdapterManager.EmpDeductionsTableAdapter = Nothing
        Me.TableAdapterManager.EmpDependantTableAdapter = Nothing
        Me.TableAdapterManager.EmpEducInsureTableAdapter = Nothing
        Me.TableAdapterManager.EmpFeesTableAdapter = Nothing
        Me.TableAdapterManager.EmpFurnitureTableAdapter = Nothing
        Me.TableAdapterManager.EmpHELBTableAdapter = Nothing
        Me.TableAdapterManager.EmpHOSPTableAdapter = Nothing
        Me.TableAdapterManager.EmpHousingTableAdapter = Nothing
        Me.TableAdapterManager.EmpIntRateTableAdapter = Nothing
        Me.TableAdapterManager.EmpLeaveDaysTableAdapter = Nothing
        Me.TableAdapterManager.EmpLeaveTableAdapter = Nothing
        Me.TableAdapterManager.EmpLifeInsureTableAdapter = Nothing
        Me.TableAdapterManager.EmpLoanTableAdapter = Nothing
        Me.TableAdapterManager.EmployeeBankTableAdapter = Nothing
        Me.TableAdapterManager.EmployeeProjectTableAdapter = Nothing
        Me.TableAdapterManager.EmployeeTableAdapter = Nothing
        Me.TableAdapterManager.EmploymentStatusTableAdapter = Nothing
        Me.TableAdapterManager.EmpLumpsumDetailTableAdapter = Nothing
        Me.TableAdapterManager.EmpLumpsumTableAdapter = Nothing
        Me.TableAdapterManager.EmpMedicalTableAdapter = Nothing
        Me.TableAdapterManager.EmpOwnerOccupiedTableAdapter = Nothing
        Me.TableAdapterManager.EmpPayeeTableAdapter = Nothing
        Me.TableAdapterManager.EmpPensionTableAdapter = Nothing
        Me.TableAdapterManager.EmpRegisterTableAdapter = Nothing
        Me.TableAdapterManager.EmpSACCOTableAdapter = Nothing
        Me.TableAdapterManager.EmpSalaryTableAdapter = Nothing
        Me.TableAdapterManager.EmpScaleTableAdapter = Nothing
        Me.TableAdapterManager.EmpTerminateTableAdapter = Nothing
        Me.TableAdapterManager.EmpTimeSheetTableAdapter = Nothing
        Me.TableAdapterManager.EquipmentsControlTableAdapter = Nothing
        Me.TableAdapterManager.EquipmentsTableAdapter = Nothing
        Me.TableAdapterManager.EventsTableAdapter = Nothing
        Me.TableAdapterManager.FrequencyTableAdapter = Nothing
        Me.TableAdapterManager.FYEndTableAdapter = Nothing
        Me.TableAdapterManager.GroupTableAdapter = Nothing
        Me.TableAdapterManager.h_AssignmentStatusTableAdapter = Nothing
        Me.TableAdapterManager.h_AssignmentTableAdapter = Nothing
        Me.TableAdapterManager.h_AssignmentTypeTableAdapter = Nothing
        Me.TableAdapterManager.h_DisciplineStageTableAdapter = Nothing
        Me.TableAdapterManager.h_DisciplineTableAdapter = Nothing
        Me.TableAdapterManager.h_EmpAssignmentTableAdapter = Nothing
        Me.TableAdapterManager.h_EmployeeItemTableAdapter = Nothing
        Me.TableAdapterManager.h_InterviewTableAdapter = Nothing
        Me.TableAdapterManager.h_LeaveApplicationTableAdapter = Nothing
        Me.TableAdapterManager.h_LeaveStatusTableAdapter = Nothing
        Me.TableAdapterManager.h_LeaveTypesTableAdapter = Nothing
        Me.TableAdapterManager.h_TerminateTableAdapter = Nothing
        Me.TableAdapterManager.h_TerminationTableAdapter = Nothing
        Me.TableAdapterManager.h_VacancyAppStatusTableAdapter = Nothing
        Me.TableAdapterManager.h_VacancyTableAdapter = Nothing
        Me.TableAdapterManager.IntervalsTableAdapter = Nothing
        Me.TableAdapterManager.ItemGroupTableAdapter = Nothing
        Me.TableAdapterManager.ItemsTableAdapter = Nothing
        Me.TableAdapterManager.ItemTypesTableAdapter = Nothing
        Me.TableAdapterManager.JournalBSPettyCashTableAdapter = Nothing
        Me.TableAdapterManager.JournalBSTableAdapter = Nothing
        Me.TableAdapterManager.JournalPLPettyCashTableAdapter = Nothing
        Me.TableAdapterManager.JournalPLTableAdapter = Nothing
        Me.TableAdapterManager.JournalTableAdapter = Nothing
        Me.TableAdapterManager.JTableNameTableAdapter = Nothing
        Me.TableAdapterManager.LeaseAgreementTableAdapter = Nothing
        Me.TableAdapterManager.LeaveAppStatusTableAdapter = Nothing
        Me.TableAdapterManager.LeaveAppTableAdapter = Nothing
        Me.TableAdapterManager.LeaveTableAdapter = Nothing
        Me.TableAdapterManager.LeaveTypesTableAdapter = Nothing
        Me.TableAdapterManager.LetterTableAdapter = Nothing
        Me.TableAdapterManager.LoginsTableAdapter = Nothing
        Me.TableAdapterManager.MaritalStatusTableAdapter = Nothing
        Me.TableAdapterManager.MemberProgressTableAdapter = Nothing
        Me.TableAdapterManager.MemberTypeTableAdapter = Nothing
        Me.TableAdapterManager.MinistryTableAdapter = Nothing
        Me.TableAdapterManager.NextOfKinTableAdapter = Nothing
        Me.TableAdapterManager.NHIFCatTableAdapter = Nothing
        Me.TableAdapterManager.NHIFNewCatTableAdapter = Nothing
        Me.TableAdapterManager.OperationTableAdapter = Nothing
        Me.TableAdapterManager.OtherFamilyMembersTableAdapter = Nothing
        Me.TableAdapterManager.OtherTableAdapter = Nothing
        Me.TableAdapterManager.PasswordQuizTableAdapter = Nothing
        Me.TableAdapterManager.PastoralTableAdapter = Nothing
        Me.TableAdapterManager.PayGradesTableAdapter = Nothing
        Me.TableAdapterManager.PaymentDetailsTableAdapter = Nothing
        Me.TableAdapterManager.PaymentsTableAdapter = Nothing
        Me.TableAdapterManager.PaymentTableAdapter = Nothing
        Me.TableAdapterManager.PayrollItemsTableAdapter = Nothing
        Me.TableAdapterManager.PayrollItemTypeIDTableAdapter = Nothing
        Me.TableAdapterManager.PayrollMonthTableAdapter = Nothing
        Me.TableAdapterManager.PayrollReturnsTableAdapter = Nothing
        Me.TableAdapterManager.PayrollYearTableAdapter = Nothing
        Me.TableAdapterManager.PayslipItemsTableAdapter = Nothing
        Me.TableAdapterManager.PaySlipTableAdapter = Nothing
        Me.TableAdapterManager.POItemsRequestTableAdapter = Nothing
        Me.TableAdapterManager.ProductCommissionTableAdapter = Nothing
        Me.TableAdapterManager.ProductTableAdapter = Nothing
        Me.TableAdapterManager.ProjectsTableAdapter = Nothing
        Me.TableAdapterManager.ProjectTableAdapter = Nothing
        Me.TableAdapterManager.PromotionsTableAdapter = Nothing
        Me.TableAdapterManager.ProviderTableAdapter = Nothing
        Me.TableAdapterManager.PymtMethodTableAdapter = Nothing
        Me.TableAdapterManager.QualificationTableAdapter = Nothing
        Me.TableAdapterManager.ReconciliationDetailTableAdapter = Nothing
        Me.TableAdapterManager.ReconciliationTableAdapter = Nothing
        Me.TableAdapterManager.ReconciliationTypeTableAdapter = Nothing
        Me.TableAdapterManager.RegistrationTableAdapter = Nothing
        Me.TableAdapterManager.ReminderActionsTableAdapter = Nothing
        Me.TableAdapterManager.RemindersTableAdapter = Nothing
        Me.TableAdapterManager.RemindRetireTableAdapter = Nothing
        Me.TableAdapterManager.ReviewerTableAdapter = Nothing
        Me.TableAdapterManager.RoleTableAdapter = Nothing
        Me.TableAdapterManager.SalesDetailsTableAdapter = Nothing
        Me.TableAdapterManager.SalesPersonTableAdapter = Nothing
        Me.TableAdapterManager.SalesRegionsTableAdapter = Nothing
        Me.TableAdapterManager.SalesStatusTableAdapter = Nothing
        Me.TableAdapterManager.SalesTableAdapter = Nothing
        Me.TableAdapterManager.SchedulerTableAdapter = Nothing
        Me.TableAdapterManager.smsTableAdapter = Nothing
        Me.TableAdapterManager.SoftwareListTableAdapter = Nothing
        Me.TableAdapterManager.StockTableAdapter = Nothing
        Me.TableAdapterManager.SupplierOverPaymentTableAdapter = Nothing
        Me.TableAdapterManager.TaxCodeTableAdapter = Nothing
        Me.TableAdapterManager.TerminationTableAdapter = Nothing
        Me.TableAdapterManager.testTableAdapter = Nothing
        Me.TableAdapterManager.TitleTableAdapter = Nothing
        Me.TableAdapterManager.TransOwnerTableAdapter = Nothing
        Me.TableAdapterManager.TransTypeTableAdapter = Nothing
        Me.TableAdapterManager.UpdateOrder = ChurchManagement.MainDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete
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
        Me.TableAdapterManager.VacancyAppStatusTableAdapter = Nothing
        Me.TableAdapterManager.VacancyTableAdapter = Nothing
        Me.TableAdapterManager.ValuationMethodTableAdapter = Nothing
        '
        'UserFinancialsBindingSource
        '
        Me.UserFinancialsBindingSource.DataMember = "UserFinancials"
        Me.UserFinancialsBindingSource.DataSource = Me.myDataSet
        '
        'UserFinancialsTableAdapter
        '
        Me.UserFinancialsTableAdapter.ClearBeforeFill = True
        '
        'UserFinancials
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.ModulesGroupBox)
        Me.Name = "UserFinancials"
        Me.Size = New System.Drawing.Size(540, 430)
        Me.ModulesGroupBox.ResumeLayout(False)
        Me.ModulesGroupBox.PerformLayout()
        Me.TableLayoutPanel.ResumeLayout(False)
        CType(Me.myDataSet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UserFinancialsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents myDataSet As MainDataSet
    Friend WithEvents ModulesGroupBox As System.Windows.Forms.GroupBox
    Friend WithEvents Bill_Anon As System.Windows.Forms.CheckBox
    Friend WithEvents ReceivePymt_Anon As System.Windows.Forms.CheckBox
    Friend WithEvents CreditNote_Anon As System.Windows.Forms.CheckBox
    Friend WithEvents Invoice_Anon As System.Windows.Forms.CheckBox
    Friend WithEvents Bill_User As System.Windows.Forms.CheckBox
    Friend WithEvents ReceivePymt_User As System.Windows.Forms.CheckBox
    Friend WithEvents CreditNote_User As System.Windows.Forms.CheckBox
    Friend WithEvents Invoice_User As System.Windows.Forms.CheckBox
    Friend WithEvents Bill_Sup As System.Windows.Forms.CheckBox
    Friend WithEvents ReceivePymt_Sup As System.Windows.Forms.CheckBox
    Friend WithEvents CreditNote_Sup As System.Windows.Forms.CheckBox
    Friend WithEvents Invoice_Sup As System.Windows.Forms.CheckBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents TextBox1 As System.Windows.Forms.TextBox
    Friend WithEvents DefaultsButton As System.Windows.Forms.Button
    Friend WithEvents ResetButton As System.Windows.Forms.Button
    Friend WithEvents Bill_Adm As System.Windows.Forms.CheckBox
    Friend WithEvents ReceivePymt_Adm As System.Windows.Forms.CheckBox
    Friend WithEvents CreditNote_Adm As System.Windows.Forms.CheckBox
    Friend WithEvents Invoice_Adm As System.Windows.Forms.CheckBox
    Friend WithEvents Quote_Adm As System.Windows.Forms.CheckBox
    Friend WithEvents Quote_Sup As System.Windows.Forms.CheckBox
    Friend WithEvents Quote_Anon As System.Windows.Forms.CheckBox
    Friend WithEvents Quote_User As System.Windows.Forms.CheckBox
    Friend WithEvents TableLayoutPanel As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents PayBill_Anon As System.Windows.Forms.CheckBox
    Friend WithEvents PayBill_Sup As System.Windows.Forms.CheckBox
    Friend WithEvents PayBill_Adm As System.Windows.Forms.CheckBox
    Friend WithEvents PayBill_User As System.Windows.Forms.CheckBox
    Friend WithEvents PayCash_User As System.Windows.Forms.CheckBox
    Friend WithEvents PayCash_Adm As System.Windows.Forms.CheckBox
    Friend WithEvents PayCash_Sup As System.Windows.Forms.CheckBox
    Friend WithEvents PayCash_Anon As System.Windows.Forms.CheckBox
    Friend WithEvents ReceiveCash_Anon As System.Windows.Forms.CheckBox
    Friend WithEvents ReceiveCash_Sup As System.Windows.Forms.CheckBox
    Friend WithEvents ReceiveCash_Adm As System.Windows.Forms.CheckBox
    Friend WithEvents ReceiveCash_User As System.Windows.Forms.CheckBox
    Friend WithEvents TableAdapterManager As MainDataSetTableAdapters.TableAdapterManager
    Friend WithEvents UserFinancialsBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents UserFinancialsTableAdapter As MainDataSetTableAdapters.UserFinancialsTableAdapter
    Friend WithEvents RoleIDLabel As System.Windows.Forms.Label
    Friend WithEvents ItemsLabel As System.Windows.Forms.Label
    Friend WithEvents SupplierLabel As System.Windows.Forms.Label
    Friend WithEvents TenantLabel As System.Windows.Forms.Label
    Friend WithEvents UnitLabel As System.Windows.Forms.Label
    Friend WithEvents PropertyLabel As System.Windows.Forms.Label
    Friend WithEvents LandlordLabel As System.Windows.Forms.Label
    Friend WithEvents BankingLabel As System.Windows.Forms.Label
    Friend WithEvents CompanyInfoLabel As System.Windows.Forms.Label

End Class
