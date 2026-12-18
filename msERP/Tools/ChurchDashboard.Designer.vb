<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ChurchDashboard
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(ChurchDashboard))
        Me.TableLayoutPanel3 = New System.Windows.Forms.TableLayoutPanel()
        Me.btnNewBill = New System.Windows.Forms.Button()
        Me.btnSave = New System.Windows.Forms.Button()
        Me.btnPrint = New System.Windows.Forms.Button()
        Me.btnItemDiscount = New System.Windows.Forms.Button()
        Me.btnLock = New System.Windows.Forms.Button()
        Me.btnHoldRecord = New System.Windows.Forms.Button()
        Me.btnCloseTally = New System.Windows.Forms.Button()
        Me.btnScanItems = New System.Windows.Forms.Button()
        Me.btnDeleteRow = New System.Windows.Forms.Button()
        Me.btnBillDiscount = New System.Windows.Forms.Button()
        Me.btnChangeQty = New System.Windows.Forms.Button()
        Me.btnFindItem = New System.Windows.Forms.Button()
        Me.btnChangeRate = New System.Windows.Forms.Button()
        Me.btnHold = New System.Windows.Forms.Button()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.TableLayoutPanel3.SuspendLayout()
        Me.SuspendLayout()
        '
        'TableLayoutPanel3
        '
        Me.TableLayoutPanel3.ColumnCount = 8
        Me.TableLayoutPanel3.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 12.49953!))
        Me.TableLayoutPanel3.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 12.49953!))
        Me.TableLayoutPanel3.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 12.49953!))
        Me.TableLayoutPanel3.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 12.49953!))
        Me.TableLayoutPanel3.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 12.49953!))
        Me.TableLayoutPanel3.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 12.49953!))
        Me.TableLayoutPanel3.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 12.49953!))
        Me.TableLayoutPanel3.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 12.50328!))
        Me.TableLayoutPanel3.Controls.Add(Me.btnNewBill, 0, 0)
        Me.TableLayoutPanel3.Controls.Add(Me.btnSave, 1, 0)
        Me.TableLayoutPanel3.Controls.Add(Me.btnPrint, 6, 1)
        Me.TableLayoutPanel3.Controls.Add(Me.btnItemDiscount, 2, 0)
        Me.TableLayoutPanel3.Controls.Add(Me.btnLock, 3, 0)
        Me.TableLayoutPanel3.Controls.Add(Me.btnHoldRecord, 5, 1)
        Me.TableLayoutPanel3.Controls.Add(Me.btnCloseTally, 4, 0)
        Me.TableLayoutPanel3.Controls.Add(Me.btnScanItems, 5, 0)
        Me.TableLayoutPanel3.Controls.Add(Me.btnDeleteRow, 6, 0)
        Me.TableLayoutPanel3.Controls.Add(Me.btnBillDiscount, 0, 1)
        Me.TableLayoutPanel3.Controls.Add(Me.btnChangeQty, 1, 1)
        Me.TableLayoutPanel3.Controls.Add(Me.btnFindItem, 2, 1)
        Me.TableLayoutPanel3.Controls.Add(Me.btnChangeRate, 3, 1)
        Me.TableLayoutPanel3.Controls.Add(Me.btnHold, 4, 1)
        Me.TableLayoutPanel3.Controls.Add(Me.Button2, 7, 1)
        Me.TableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TableLayoutPanel3.Location = New System.Drawing.Point(0, 0)
        Me.TableLayoutPanel3.Name = "TableLayoutPanel3"
        Me.TableLayoutPanel3.RowCount = 2
        Me.TableLayoutPanel3.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel3.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel3.Size = New System.Drawing.Size(850, 147)
        Me.TableLayoutPanel3.TabIndex = 454
        '
        'btnNewBill
        '
        Me.btnNewBill.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnNewBill.AutoSize = True
        Me.btnNewBill.BackColor = System.Drawing.Color.DarkViolet
        Me.btnNewBill.FlatAppearance.BorderSize = 0
        Me.btnNewBill.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnNewBill.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnNewBill.ForeColor = System.Drawing.Color.White
        Me.btnNewBill.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnNewBill.Location = New System.Drawing.Point(3, 3)
        Me.btnNewBill.Name = "btnNewBill"
        Me.btnNewBill.Size = New System.Drawing.Size(100, 67)
        Me.btnNewBill.TabIndex = 417
        Me.btnNewBill.Text = "New Trans" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "[F1]"
        Me.btnNewBill.UseVisualStyleBackColor = False
        '
        'btnSave
        '
        Me.btnSave.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnSave.AutoSize = True
        Me.btnSave.BackColor = System.Drawing.Color.MidnightBlue
        Me.btnSave.FlatAppearance.BorderSize = 0
        Me.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSave.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSave.ForeColor = System.Drawing.Color.White
        Me.btnSave.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnSave.Location = New System.Drawing.Point(109, 3)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(100, 67)
        Me.btnSave.TabIndex = 418
        Me.btnSave.Text = "Save + Print" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "[F2]"
        Me.btnSave.UseVisualStyleBackColor = False
        '
        'btnPrint
        '
        Me.btnPrint.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnPrint.AutoSize = True
        Me.btnPrint.BackColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnPrint.FlatAppearance.BorderSize = 0
        Me.btnPrint.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnPrint.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnPrint.ForeColor = System.Drawing.Color.White
        Me.btnPrint.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnPrint.Location = New System.Drawing.Point(639, 76)
        Me.btnPrint.Name = "btnPrint"
        Me.btnPrint.Size = New System.Drawing.Size(100, 68)
        Me.btnPrint.TabIndex = 439
        Me.btnPrint.Text = "Bill Reprint" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "[Ctrl+F2]" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10)
        Me.btnPrint.UseVisualStyleBackColor = False
        '
        'btnItemDiscount
        '
        Me.btnItemDiscount.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnItemDiscount.AutoSize = True
        Me.btnItemDiscount.BackColor = System.Drawing.Color.DarkGoldenrod
        Me.btnItemDiscount.FlatAppearance.BorderSize = 0
        Me.btnItemDiscount.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnItemDiscount.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnItemDiscount.ForeColor = System.Drawing.Color.White
        Me.btnItemDiscount.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnItemDiscount.Location = New System.Drawing.Point(215, 3)
        Me.btnItemDiscount.Name = "btnItemDiscount"
        Me.btnItemDiscount.Size = New System.Drawing.Size(100, 67)
        Me.btnItemDiscount.TabIndex = 424
        Me.btnItemDiscount.Text = "Item Discount" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "[F3]"
        Me.btnItemDiscount.UseVisualStyleBackColor = False
        '
        'btnLock
        '
        Me.btnLock.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnLock.AutoSize = True
        Me.btnLock.BackColor = System.Drawing.Color.OliveDrab
        Me.btnLock.FlatAppearance.BorderSize = 0
        Me.btnLock.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnLock.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnLock.ForeColor = System.Drawing.Color.White
        Me.btnLock.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnLock.Location = New System.Drawing.Point(321, 3)
        Me.btnLock.Name = "btnLock"
        Me.btnLock.Size = New System.Drawing.Size(100, 67)
        Me.btnLock.TabIndex = 430
        Me.btnLock.Text = "Lock Trans" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "[F4]"
        Me.btnLock.UseVisualStyleBackColor = False
        '
        'btnHoldRecord
        '
        Me.btnHoldRecord.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnHoldRecord.AutoSize = True
        Me.btnHoldRecord.BackColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.btnHoldRecord.FlatAppearance.BorderSize = 0
        Me.btnHoldRecord.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnHoldRecord.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnHoldRecord.ForeColor = System.Drawing.Color.White
        Me.btnHoldRecord.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnHoldRecord.Location = New System.Drawing.Point(533, 76)
        Me.btnHoldRecord.Name = "btnHoldRecord"
        Me.btnHoldRecord.Size = New System.Drawing.Size(100, 68)
        Me.btnHoldRecord.TabIndex = 435
        Me.btnHoldRecord.Text = "Load Trans" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "[Ctrl+F1]" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10)
        Me.btnHoldRecord.UseVisualStyleBackColor = False
        '
        'btnCloseTally
        '
        Me.btnCloseTally.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnCloseTally.AutoSize = True
        Me.btnCloseTally.BackColor = System.Drawing.Color.DarkOrange
        Me.btnCloseTally.FlatAppearance.BorderSize = 0
        Me.btnCloseTally.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnCloseTally.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCloseTally.ForeColor = System.Drawing.Color.White
        Me.btnCloseTally.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnCloseTally.Location = New System.Drawing.Point(427, 3)
        Me.btnCloseTally.Name = "btnCloseTally"
        Me.btnCloseTally.Size = New System.Drawing.Size(100, 67)
        Me.btnCloseTally.TabIndex = 425
        Me.btnCloseTally.Text = "Close Tally " & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "[F5]"
        Me.btnCloseTally.UseVisualStyleBackColor = False
        '
        'btnScanItems
        '
        Me.btnScanItems.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnScanItems.AutoSize = True
        Me.btnScanItems.BackColor = System.Drawing.Color.DarkMagenta
        Me.btnScanItems.FlatAppearance.BorderSize = 0
        Me.btnScanItems.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnScanItems.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnScanItems.ForeColor = System.Drawing.Color.White
        Me.btnScanItems.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnScanItems.Location = New System.Drawing.Point(533, 3)
        Me.btnScanItems.Name = "btnScanItems"
        Me.btnScanItems.Size = New System.Drawing.Size(100, 67)
        Me.btnScanItems.TabIndex = 427
        Me.btnScanItems.Text = "Scan Items" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "[F6]"
        Me.btnScanItems.UseVisualStyleBackColor = False
        '
        'btnDeleteRow
        '
        Me.btnDeleteRow.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnDeleteRow.AutoSize = True
        Me.btnDeleteRow.BackColor = System.Drawing.Color.Firebrick
        Me.btnDeleteRow.Enabled = False
        Me.btnDeleteRow.FlatAppearance.BorderSize = 0
        Me.btnDeleteRow.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnDeleteRow.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDeleteRow.ForeColor = System.Drawing.Color.White
        Me.btnDeleteRow.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnDeleteRow.Location = New System.Drawing.Point(639, 3)
        Me.btnDeleteRow.Name = "btnDeleteRow"
        Me.btnDeleteRow.Size = New System.Drawing.Size(100, 67)
        Me.btnDeleteRow.TabIndex = 426
        Me.btnDeleteRow.Text = "Delete Row " & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "[F7]"
        Me.btnDeleteRow.UseVisualStyleBackColor = False
        '
        'btnBillDiscount
        '
        Me.btnBillDiscount.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnBillDiscount.AutoSize = True
        Me.btnBillDiscount.BackColor = System.Drawing.Color.ForestGreen
        Me.btnBillDiscount.FlatAppearance.BorderSize = 0
        Me.btnBillDiscount.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBillDiscount.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnBillDiscount.ForeColor = System.Drawing.Color.White
        Me.btnBillDiscount.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnBillDiscount.Location = New System.Drawing.Point(3, 76)
        Me.btnBillDiscount.Name = "btnBillDiscount"
        Me.btnBillDiscount.Size = New System.Drawing.Size(100, 68)
        Me.btnBillDiscount.TabIndex = 431
        Me.btnBillDiscount.Text = "Bill Discount   " & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "[F8]"
        Me.btnBillDiscount.UseVisualStyleBackColor = False
        '
        'btnChangeQty
        '
        Me.btnChangeQty.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnChangeQty.AutoSize = True
        Me.btnChangeQty.BackColor = System.Drawing.Color.Crimson
        Me.btnChangeQty.FlatAppearance.BorderSize = 0
        Me.btnChangeQty.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnChangeQty.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnChangeQty.ForeColor = System.Drawing.Color.White
        Me.btnChangeQty.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnChangeQty.Location = New System.Drawing.Point(109, 76)
        Me.btnChangeQty.Name = "btnChangeQty"
        Me.btnChangeQty.Size = New System.Drawing.Size(100, 68)
        Me.btnChangeQty.TabIndex = 421
        Me.btnChangeQty.Text = "Change Qty." & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "[F9]"
        Me.btnChangeQty.UseVisualStyleBackColor = False
        '
        'btnFindItem
        '
        Me.btnFindItem.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnFindItem.AutoSize = True
        Me.btnFindItem.BackColor = System.Drawing.Color.DarkSlateGray
        Me.btnFindItem.FlatAppearance.BorderSize = 0
        Me.btnFindItem.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnFindItem.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnFindItem.ForeColor = System.Drawing.Color.White
        Me.btnFindItem.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnFindItem.Location = New System.Drawing.Point(215, 76)
        Me.btnFindItem.Name = "btnFindItem"
        Me.btnFindItem.Size = New System.Drawing.Size(100, 68)
        Me.btnFindItem.TabIndex = 419
        Me.btnFindItem.Text = "Find Item" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "[F10]"
        Me.btnFindItem.UseVisualStyleBackColor = False
        '
        'btnChangeRate
        '
        Me.btnChangeRate.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnChangeRate.AutoSize = True
        Me.btnChangeRate.BackColor = System.Drawing.Color.Maroon
        Me.btnChangeRate.FlatAppearance.BorderSize = 0
        Me.btnChangeRate.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnChangeRate.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnChangeRate.ForeColor = System.Drawing.Color.White
        Me.btnChangeRate.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnChangeRate.Location = New System.Drawing.Point(321, 76)
        Me.btnChangeRate.Name = "btnChangeRate"
        Me.btnChangeRate.Size = New System.Drawing.Size(100, 68)
        Me.btnChangeRate.TabIndex = 433
        Me.btnChangeRate.Text = "Change Rate " & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "[F11]" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10)
        Me.btnChangeRate.UseVisualStyleBackColor = False
        '
        'btnHold
        '
        Me.btnHold.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnHold.AutoSize = True
        Me.btnHold.BackColor = System.Drawing.Color.Firebrick
        Me.btnHold.FlatAppearance.BorderSize = 0
        Me.btnHold.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnHold.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnHold.ForeColor = System.Drawing.Color.White
        Me.btnHold.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnHold.Location = New System.Drawing.Point(427, 76)
        Me.btnHold.Name = "btnHold"
        Me.btnHold.Size = New System.Drawing.Size(100, 68)
        Me.btnHold.TabIndex = 434
        Me.btnHold.Text = "Hold Trans" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "[F12]" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10)
        Me.btnHold.UseVisualStyleBackColor = False
        '
        'Button2
        '
        Me.Button2.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Button2.AutoSize = True
        Me.Button2.BackColor = System.Drawing.Color.Red
        Me.Button2.BackgroundImage = CType(resources.GetObject("Button2.BackgroundImage"), System.Drawing.Image)
        Me.Button2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.Button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button2.Font = New System.Drawing.Font("Segoe UI Semibold", 13.75!, System.Drawing.FontStyle.Bold)
        Me.Button2.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.Button2.Location = New System.Drawing.Point(745, 76)
        Me.Button2.Name = "Button2"
        Me.Button2.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Button2.Size = New System.Drawing.Size(102, 68)
        Me.Button2.TabIndex = 440
        Me.Button2.Text = "&Close"
        Me.Button2.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Button2.UseVisualStyleBackColor = False
        '
        'ChurchDashboard
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(850, 147)
        Me.Controls.Add(Me.TableLayoutPanel3)
        Me.Name = "ChurchDashboard"
        Me.Text = "ChurchDashboard"
        Me.TableLayoutPanel3.ResumeLayout(False)
        Me.TableLayoutPanel3.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents TableLayoutPanel3 As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents btnNewBill As System.Windows.Forms.Button
    Friend WithEvents btnSave As System.Windows.Forms.Button
    Friend WithEvents btnPrint As System.Windows.Forms.Button
    Friend WithEvents btnItemDiscount As System.Windows.Forms.Button
    Friend WithEvents btnLock As System.Windows.Forms.Button
    Friend WithEvents btnHoldRecord As System.Windows.Forms.Button
    Friend WithEvents btnCloseTally As System.Windows.Forms.Button
    Friend WithEvents btnScanItems As System.Windows.Forms.Button
    Friend WithEvents btnDeleteRow As System.Windows.Forms.Button
    Friend WithEvents btnBillDiscount As System.Windows.Forms.Button
    Friend WithEvents btnChangeQty As System.Windows.Forms.Button
    Friend WithEvents btnFindItem As System.Windows.Forms.Button
    Friend WithEvents btnChangeRate As System.Windows.Forms.Button
    Friend WithEvents btnHold As System.Windows.Forms.Button
    Friend WithEvents Button2 As System.Windows.Forms.Button
End Class
