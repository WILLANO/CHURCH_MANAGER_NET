Imports System.Data.OleDb
Imports System.IO
Imports iTextSharp.text
Imports iTextSharp.text.pdf

Public Class ItemsList

    Public isAsset As Integer = 0

    Dim dItemID As Integer = 0
    Dim dPurchTax As Integer = 0
    Dim dCOGSAc As Integer = 0
    Dim dSeller As Integer = 0
    Dim dIncomeAc As Integer = 0
    Dim dSalesTax As Integer = 0
    Dim dPymtMtd As Integer = 0
    Dim dAssetAc As Integer = 0
    Dim dBankAc As Integer = 0

    Private Sub ItemsList_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed

        Call ListForms()
        MainMDI.StatusLabel.Text = "Ready"

    End Sub

    Private Sub ItemsList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        dItemID = Me.ItemsDataGridItemID.DisplayIndex
        dPurchTax = Me.ItemsDataGridPurchaseTaxID.DisplayIndex
        dCOGSAc = Me.ItemsDataGridCOGSAcID.DisplayIndex
        dSeller = Me.ItemsDataGridPrefSellerID.DisplayIndex
        dIncomeAc = Me.ItemsDataGridIncAcID.DisplayIndex
        dSalesTax = Me.ItemsDataGridSaleTaxID.DisplayIndex
        dPymtMtd = Me.ItemsDataGridPymtMethodID.DisplayIndex
        dAssetAc = Me.ItemsDataGridAssetAcID.DisplayIndex
        dBankAc = Me.ItemsDataGridBankAcID.DisplayIndex

        If isAsset = 0 Then

            Me.ItemsBindingSource.Filter = "ItemTypeID =  1 And CompanyID =" & MyCompanyID

        ElseIf isAsset = 1 Then
            Me.ItemsBindingSource.Filter = "ItemTypeID =  2 And CompanyID =" & MyCompanyID

        Else
            Me.ItemsBindingSource.Filter = "ItemTypeID =  3 And CompanyID =" & MyCompanyID

        End If

        Me.ItemGroupTableAdapter.Fill(Me.MyDataSet.ItemGroup)
        Me.AccountsTableAdapter.Fill(Me.MyDataSet.Accounts)
        Me.ItemTypesTableAdapter.Fill(Me.MyDataSet.ItemTypes)
        Me.ItemsTableAdapter.Fill(Me.MyDataSet.Items)

        Me.ItemsBindingSource.Sort = "ItemName ASC, ItemCode ASC, ItemTypeID"
        If Not LoginGroupID = 99 Then
            Me.DeleteButton.Enabled = False
            MainMDI.StatusLabel.Text = "Contact System Admin to make any changes...."
        End If

        If LoginGroupID = 99 Then Me.CloneButton.Enabled = True Else Me.CloneButton.Enabled = False

    End Sub

    Private Sub AddButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddButton.Click

        Call AddItem()
        Call RefreshItemList()

    End Sub

    Private Sub EditButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditButton.Click

        If Me.ItemsDataGridView.RowCount = 0 Then
            NoRecordMessage()
        Else

            Dim MyID As Integer = Me.ItemsDataGridView.CurrentRow.Cells(dItemID).Value
            Dim MyPurchTax As Integer = Me.ItemsDataGridView.CurrentRow.Cells(dPurchTax).Value
            Dim MyCOGSAc As Integer = Me.ItemsDataGridView.CurrentRow.Cells(dCOGSAc).Value
            Dim MySeller As Integer = Me.ItemsDataGridView.CurrentRow.Cells(dSeller).Value
            Dim MyIncomeAc As Integer = Me.ItemsDataGridView.CurrentRow.Cells(dIncomeAc).Value
            Dim MySalesTax As Integer = Me.ItemsDataGridView.CurrentRow.Cells(dSalesTax).Value
            Dim MyPymtMtd As Integer = Me.ItemsDataGridView.CurrentRow.Cells(dPymtMtd).Value
            Dim MyAssetAc As Integer = Me.ItemsDataGridView.CurrentRow.Cells(dAssetAc).Value
            Dim MyBankAc As Integer = Me.ItemsDataGridView.CurrentRow.Cells(dBankAc).Value

            Call EditItem(MyID, MyPurchTax, MyCOGSAc, MySeller, MyIncomeAc, MySalesTax, MyPymtMtd, MyAssetAc, MyBankAc)
            Call RefreshItemList()

        End If

    End Sub

    Private Sub CloneButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloneButton.Click

        If Me.ItemsDataGridView.RowCount = 0 Then
            NoRecordMessage()
        Else

            Dim MyID As Integer = Me.ItemsDataGridView.CurrentRow.Cells(dItemID).Value
            Dim MyPurchTax As Integer = Me.ItemsDataGridView.CurrentRow.Cells(dPurchTax).Value
            Dim MyCOGSAc As Integer = Me.ItemsDataGridView.CurrentRow.Cells(dCOGSAc).Value
            Dim MySeller As Integer = Me.ItemsDataGridView.CurrentRow.Cells(dSeller).Value
            Dim MyIncomeAc As Integer = Me.ItemsDataGridView.CurrentRow.Cells(dIncomeAc).Value
            Dim MySalesTax As Integer = Me.ItemsDataGridView.CurrentRow.Cells(dSalesTax).Value
            Dim MyPymtMtd As Integer = Me.ItemsDataGridView.CurrentRow.Cells(dPymtMtd).Value
            Dim MyAssetAc As Integer = Me.ItemsDataGridView.CurrentRow.Cells(dAssetAc).Value
            Dim MyBankAc As Integer = Me.ItemsDataGridView.CurrentRow.Cells(dBankAc).Value

            Call CloneItem(MyID, MyPurchTax, MyCOGSAc, MySeller, MyIncomeAc, MySalesTax, MyPymtMtd, MyAssetAc, MyBankAc)
            Call RefreshItemList()

        End If

    End Sub

    Private Sub DeleteButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DeleteButton.Click

        If Me.ItemsDataGridView.RowCount = 0 Then
            NoRecordMessage()
        Else

            Dim MyID As Integer = Me.ItemsDataGridView.CurrentRow.Cells(0).Value

            Call DeleteItem(MyID)
            Call RefreshItemList()

        End If

    End Sub

    Private Sub ItemsDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles ItemsDataGridView.CellContentClick

    End Sub

    Private Sub ItemsDataGridView_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles ItemsDataGridView.CellDoubleClick

        If Me.ItemsDataGridView.RowCount = 0 Then
            NoRecordMessage()
        Else

            Dim MyID As Integer = Me.ItemsDataGridView.CurrentRow.Cells(dItemID).Value
            Dim MyPurchTax As Integer = Me.ItemsDataGridView.CurrentRow.Cells(dPurchTax).Value
            Dim MyCOGSAc As Integer = Me.ItemsDataGridView.CurrentRow.Cells(dCOGSAc).Value
            Dim MySeller As Integer = Me.ItemsDataGridView.CurrentRow.Cells(dSeller).Value
            Dim MyIncomeAc As Integer = Me.ItemsDataGridView.CurrentRow.Cells(dIncomeAc).Value
            Dim MySalesTax As Integer = Me.ItemsDataGridView.CurrentRow.Cells(dSalesTax).Value
            Dim MyPymtMtd As Integer = Me.ItemsDataGridView.CurrentRow.Cells(dPymtMtd).Value
            Dim MyAssetAc As Integer = Me.ItemsDataGridView.CurrentRow.Cells(dAssetAc).Value
            Dim MyBankAc As Integer = Me.ItemsDataGridView.CurrentRow.Cells(dBankAc).Value

            Call EditItem(MyID, MyPurchTax, MyCOGSAc, MySeller, MyIncomeAc, MySalesTax, MyPymtMtd, MyAssetAc, MyBankAc)
            Call RefreshItemList()

        End If

    End Sub

    Private Sub ItemsDataGridView_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles ItemsDataGridView.DataError
        MainMDI.StatusLabel.Text = "Data is missing in the list!"
    End Sub

    Private Sub AssetDetailsButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AssetDetailsButton.Click
        If Me.ItemsDataGridView.RowCount = 0 Then
            NoRecordMessage()
        Else

            Dim MyID As Integer = Me.ItemsDataGridView.CurrentRow.Cells(dItemID).Value
            Dim ItemTypeID As Integer = Me.ItemsDataGridView.CurrentRow.Cells(Me.ItemsDataGridItemTypeID.DisplayIndex).Value
            Dim ItemName As String = Me.ItemsDataGridView.CurrentRow.Cells(Me.ItemsDataGridItemName.DisplayIndex).Value

            If ItemTypeID = 3 Then
                Dim frm As New AssetDetails
                frm.ItemID = MyID
                frm.txtItemName.Text = ItemName
                frm.ShowDialog()

            End If
        End If
    End Sub

    Private Sub AssetRegisterBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AssetRegisterBtn.Click
        If Me.ItemsDataGridView.RowCount = 0 Then
            Call NoRecordMessage()
        Else
            Dim MyID As Integer = Me.ItemsDataGridView.CurrentRow.Cells(Me.ItemsDataGridItemTypeID.DisplayIndex).Value
            If MyID = 3 Then
                Dim generator As New AssetsRegisterPDFGenerator()
                generator.GenerateAssetsRegisterPDF()
            End If

        End If


    End Sub


#Region ""
    'Public Class AssetsRegisterPDFGeneratorOLF
    '    Private connectionString As String = GetConString()

    '    Private Class PdfAssetsEvents
    '        Inherits PdfPageEventHelper

    '        Public Property ChurchName As String
    '        Public Property Logo As Image
    '        Public Property PreparedBy As String
    '        Public Property CheckedBy As String
    '        Public Property ApprovedBy As String
    '        Public Property ReportDate As String

    '        Public Overrides Sub OnEndPage(ByVal writer As PdfWriter, ByVal document As Document)

    '            Dim content As PdfContentByte = writer.DirectContent
    '            Dim pageSize As Rectangle = document.PageSize

    '            ' === HEADER ===
    '            Dim headerTable As New PdfPTable(2)
    '            headerTable.TotalWidth = pageSize.Width - document.LeftMargin - document.RightMargin
    '            headerTable.DefaultCell.Border = Rectangle.NO_BORDER
    '            headerTable.SpacingAfter = 20 ' Add space below the header

    '            ' Left side - Church info
    '            Dim leftCell As New PdfPCell()
    '            leftCell.Border = Rectangle.NO_BORDER
    '            leftCell.AddElement(New Phrase(ChurchName, FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12)))
    '            leftCell.AddElement(New Phrase("ASSETS REGISTER",
    '                                       FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 14, iTextSharp.text.Font.UNDERLINE)))

    '            ' Department fixed as "TREASURY"
    '            leftCell.AddElement(New Phrase("Department: TREASURY",
    '                                       FontFactory.GetFont(FontFactory.HELVETICA, 10)))

    '            headerTable.AddCell(leftCell)

    '            ' Right side - Logo
    '            If Logo IsNot Nothing Then
    '                Dim rightCell As New PdfPCell(Logo)
    '                rightCell.Border = Rectangle.NO_BORDER
    '                rightCell.HorizontalAlignment = Element.ALIGN_RIGHT
    '                headerTable.AddCell(rightCell)
    '            Else
    '                headerTable.AddCell("")
    '            End If

    '            headerTable.WriteSelectedRows(0, -1, document.LeftMargin, pageSize.Height - 30, content)
    '            ' Add this line to create space after the header
    '            document.Add(New Paragraph(" ") With {.SpacingAfter = 20})


    '            ' === FOOTER (Simplified) ===
    '            Dim footerY As Single = document.Bottom + 100
    '            Dim footerFont = FontFactory.GetFont(FontFactory.HELVETICA, 9)
    '            Dim lineY As Single = footerY

    '            ' Prepared By line
    '            content.BeginText()
    '            content.SetFontAndSize(footerFont.BaseFont, 9)
    '            content.SetTextMatrix(document.LeftMargin, lineY)
    '            content.ShowText("Prepared By: " & PreparedBy)
    '            content.SetTextMatrix(document.LeftMargin + 200, lineY)
    '            content.ShowText("Date: " & ReportDate)
    '            content.SetTextMatrix(document.LeftMargin + 350, lineY)
    '            content.ShowText("Sign:__________")
    '            content.EndText()

    '            ' Checked By line
    '            lineY -= 20
    '            content.BeginText()
    '            content.SetTextMatrix(document.LeftMargin, lineY)
    '            content.ShowText("Checked By: " & CheckedBy)
    '            content.SetTextMatrix(document.LeftMargin + 200, lineY)
    '            content.ShowText("Date: " & ReportDate)
    '            content.SetTextMatrix(document.LeftMargin + 350, lineY)
    '            content.ShowText("Sign:__________")
    '            content.EndText()

    '            ' Approved By line
    '            lineY -= 20
    '            content.BeginText()
    '            content.SetTextMatrix(document.LeftMargin, lineY)
    '            content.ShowText("Approved By: " & ApprovedBy)
    '            content.SetTextMatrix(document.LeftMargin + 200, lineY)
    '            content.ShowText("Date: " & ReportDate)
    '            content.SetTextMatrix(document.LeftMargin + 350, lineY)
    '            content.ShowText("Sign:__________")
    '            content.EndText()

    '            ' === BARCODE AND SYSTEM TEXT ===
    '            Dim barcode As New Barcode128()
    '            barcode.Code = Guid.NewGuid().ToString().Substring(0, 15)
    '            barcode.BarHeight = 15
    '            Dim barcodeImg As iTextSharp.text.Image = barcode.CreateImageWithBarcode(content, Nothing, Nothing)
    '            barcodeImg.SetAbsolutePosition((pageSize.Width - barcodeImg.ScaledWidth) / 2, document.Bottom + 20)
    '            content.AddImage(barcodeImg)

    '            Dim systemText As New Phrase("This report is system generated and therefore valid without a stamp",
    '                                       FontFactory.GetFont(FontFactory.HELVETICA_OBLIQUE, 8))
    '            ColumnText.ShowTextAligned(content, Element.ALIGN_CENTER, systemText,
    '                                     (pageSize.Width) / 2, document.Bottom + 5, 0)
    '        End Sub
    '    End Class


    '    Public Sub GenerateAssetsRegisterPDF()
    '        ' Get assets data
    '        Dim dtAssets As DataTable = GetAssetsData()
    '        If dtAssets Is Nothing OrElse dtAssets.Rows.Count = 0 Then
    '            MessageBox.Show("No assets data found")
    '            Return
    '        End If

    '        ' Sort by Category alphabetically
    '        Dim dv As DataView = dtAssets.DefaultView
    '        dv.Sort = "Category ASC"
    '        dtAssets = dv.ToTable()

    '        ' Configure SaveFileDialog
    '        Dim saveFileDialog As New SaveFileDialog()
    '        saveFileDialog.Filter = "PDF files (*.pdf)|*.pdf"
    '        saveFileDialog.FileName = "AssetsRegister_" & DateTime.Now.ToString("yyyyMMdd") & ".pdf"
    '        saveFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop)

    '        If saveFileDialog.ShowDialog() <> DialogResult.OK Then Return

    '        ' Create PDF document - using landscape orientation
    '        Dim document As New Document(PageSize.A4.Rotate(), 20, 20, 20, 120)
    '        Try
    '            Dim writer As PdfWriter = PdfWriter.GetInstance(document, New FileStream(saveFileDialog.FileName, FileMode.Create))
    '            Dim pageEvent As New PdfAssetsEvents()
    '            pageEvent.ChurchName = "SEVENTH-DAY ADVENTIST CHURCH - EMBAKASI CENTRAL"
    '            pageEvent.Logo = GetChurchLogo()
    '            pageEvent.PreparedBy = Environment.UserName
    '            pageEvent.CheckedBy = "Treasury Department"
    '            pageEvent.ApprovedBy = "Church Board"
    '            pageEvent.ReportDate = DateTime.Now.ToString("dd/MM/yyyy")

    '            writer.PageEvent = pageEvent
    '            document.Open()

    '            ' Create assets table with all requested columns (12 columns total)
    '            Dim pdfTable As New PdfPTable(12)
    '            pdfTable.WidthPercentage = 100 ' Use full width
    '            pdfTable.SpacingBefore = 20 ' Reduced spacing after header
    '            pdfTable.DefaultCell.Padding = 2 ' Reduce cell padding




    '            ' Set column widths - adjust these percentages as needed
    '            Dim columnWidths(11) As Single ' Array for 12 columns (0-11)
    '            columnWidths(0) = 3.0F   ' S/No (3%)
    '            columnWidths(1) = 12.0F  ' Asset Name (12%)
    '            columnWidths(2) = 10.0F  ' Serial No (10%)
    '            columnWidths(3) = 10.0F  ' Category (10%)
    '            columnWidths(4) = 8.0F   ' Location (8%)
    '            columnWidths(5) = 8.0F   ' Department (8%)
    '            columnWidths(6) = 8.0F   ' Purchase Date (8%)
    '            columnWidths(7) = 8.0F   ' Purchase Cost (8%)
    '            columnWidths(8) = 8.0F   ' Current Value (8%)
    '            columnWidths(9) = 10.0F  ' Assigned To (10%)
    '            columnWidths(10) = 8.0F  ' Condition (8%)
    '            columnWidths(11) = 7.0F  ' Notes (7%)

    '            pdfTable.SetWidths(columnWidths)

    '            ' Add headers with smaller font
    '            Dim headerFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 6) ' Reduced to 6pt
    '            Dim columnHeaders As String() = {
    '                "S/No", "Asset Name", "Serial No", "Category", "Location",
    '                "Department", "Purchase Date", "Purchase Cost", "Current Value",
    '                "Assigned To", "Condition", "Notes"
    '            }

    '            For Each headerText As String In columnHeaders
    '                Dim headerCell As New PdfPCell(New Phrase(headerText, headerFont))
    '                headerCell.HorizontalAlignment = Element.ALIGN_CENTER
    '                headerCell.BackgroundColor = BaseColor.LIGHT_GRAY
    '                pdfTable.AddCell(headerCell)
    '            Next

    '            ' Add assets data with smaller font
    '            Dim itemFont = FontFactory.GetFont(FontFactory.HELVETICA, 6) ' Reduced to 6pt
    '            For i As Integer = 0 To dtAssets.Rows.Count - 1
    '                Dim asset As DataRow = dtAssets.Rows(i)

    '                ' S/No
    '                AddCell(pdfTable, (i + 1).ToString(), itemFont, Element.ALIGN_CENTER)

    '                ' Asset Name (ItemName)
    '                AddCell(pdfTable, SafeString(asset("ItemName")), itemFont, Element.ALIGN_LEFT)

    '                ' Serial No
    '                AddCell(pdfTable, SafeString(asset("SerialNo")), itemFont, Element.ALIGN_LEFT)

    '                ' Category
    '                AddCell(pdfTable, SafeString(asset("Category")), itemFont, Element.ALIGN_LEFT)

    '                ' Location
    '                AddCell(pdfTable, SafeString(asset("Location")), itemFont, Element.ALIGN_LEFT)

    '                ' Department
    '                AddCell(pdfTable, SafeString(asset("Department")), itemFont, Element.ALIGN_LEFT)

    '                ' Purchase Date
    '                AddCell(pdfTable, SafeDate(asset("DateOfPurchase")), itemFont, Element.ALIGN_CENTER)

    '                ' Purchase Cost
    '                AddCell(pdfTable, SafeDecimal(asset("Cost")).ToString("#,##0.00"), itemFont, Element.ALIGN_RIGHT)

    '                ' Current Value
    '                AddCell(pdfTable, SafeDecimal(asset("TotalAmount")).ToString("#,##0.00"), itemFont, Element.ALIGN_RIGHT)

    '                ' Assigned To
    '                AddCell(pdfTable, SafeString(asset("AssignedTo")), itemFont, Element.ALIGN_LEFT)

    '                ' Condition
    '                AddCell(pdfTable, SafeString(asset("Conditions")), itemFont, Element.ALIGN_LEFT)

    '                ' Notes
    '                AddCell(pdfTable, SafeString(asset("Remarks")), itemFont, Element.ALIGN_LEFT)
    '            Next

    '            document.Add(pdfTable)
    '            MessageBox.Show("Assets Register PDF generated successfully: " & saveFileDialog.FileName)

    '        Catch ex As Exception
    '            MessageBox.Show("Error generating PDF: " & ex.Message)
    '        Finally
    '            If document.IsOpen Then document.Close()
    '        End Try
    '    End Sub

    '    Private Sub AddCell(ByVal table As PdfPTable, ByVal text As String, ByVal font As Font, ByVal alignment As Integer)
    '        Dim cell As New PdfPCell(New Phrase(text, font))
    '        cell.HorizontalAlignment = alignment
    '        cell.Padding = 2
    '        table.AddCell(cell)
    '    End Sub

    '    Private Function GetAssetsData() As DataTable
    '        Dim query As String = "SELECT ItemName, SerialNo, [Category], Location, Department, " &
    '                            "DateOfPurchase, Cost, TotalAmount, AssignedTo, Conditions, Remarks " &
    '                            "FROM AssetDetailsQ ORDER BY Category"
    '        Dim dt As New DataTable()

    '        Using conn As New OleDbConnection(connectionString),
    '              cmd As New OleDbCommand(query, conn)

    '            conn.Open()
    '            dt.Load(cmd.ExecuteReader())
    '        End Using

    '        Return dt
    '    End Function

    '    Private Function GetChurchLogo() As Image
    '        Dim query As String = "SELECT CompanyLogo FROM CompanyInfo WHERE CompanyID = 1"
    '        Dim logo As Image = Nothing

    '        Using conn As New OleDbConnection(connectionString),
    '              cmd As New OleDbCommand(query, conn)

    '            conn.Open()
    '            Dim result As Object = cmd.ExecuteScalar()

    '            If result IsNot Nothing AndAlso Not IsDBNull(result) Then
    '                Dim bytes As Byte() = DirectCast(result, Byte())
    '                Using ms As New MemoryStream(bytes)
    '                    logo = Image.GetInstance(ms)
    '                    logo.ScaleToFit(100, 100) ' Adjust size as needed
    '                End Using
    '            End If
    '        End Using

    '        Return logo
    '    End Function

    '    ' Helper methods for safe data access
    '    Private Function SafeString(ByVal obj As Object) As String
    '        Return If(obj Is Nothing OrElse IsDBNull(obj), String.Empty, obj.ToString())
    '    End Function

    '    Private Function SafeDate(ByVal obj As Object) As String
    '        If obj Is Nothing OrElse IsDBNull(obj) Then Return String.Empty
    '        Dim dt As DateTime
    '        If DateTime.TryParse(obj.ToString(), dt) Then Return dt.ToString("dd/MM/yyyy")
    '        Return String.Empty
    '    End Function

    '    Private Function SafeDecimal(ByVal obj As Object) As Decimal
    '        If obj Is Nothing OrElse IsDBNull(obj) Then Return 0D
    '        Dim dec As Decimal
    '        If Decimal.TryParse(obj.ToString(), dec) Then Return dec
    '        Return 0D
    '    End Function
    'End Class

    Public Class AssetsRegisterPDFGenerator
        Private connectionString As String = GetConString()

        Private Class PdfAssetsEvents
            Inherits PdfPageEventHelper

            Public Property ChurchName As String
            Public Property Logo As Image
            Public Property PreparedBy As String
            Public Property CheckedBy As String
            Public Property ApprovedBy As String
            Public Property ReportDate As String

            Public Overrides Sub OnStartPage(ByVal writer As PdfWriter, ByVal document As Document)

                  Dim content As PdfContentByte = writer.DirectContent
                Dim pageSize As Rectangle = document.PageSize

                ' ===== ABSOLUTE POSITION HEADER =====
                content.BeginText()
                Dim headerFont = BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.WINANSI, False)

                ' Church Name (Bold)
                content.SetFontAndSize(headerFont, 12)
                content.ShowTextAligned(Element.ALIGN_LEFT, "SEVENTH-DAY ADVENTIST CHURCH",
                                      document.LeftMargin, pageSize.Height - 40, 0)

                ' Location (Bold)
                content.SetFontAndSize(headerFont, 10)
                content.ShowTextAligned(Element.ALIGN_LEFT, "EMBAKASI CENTRAL",
                                      document.LeftMargin, pageSize.Height - 55, 0)

                ' Title (Bold + Underlined)
                content.SetFontAndSize(headerFont, 14)
                content.ShowTextAligned(Element.ALIGN_LEFT, "ASSET REGISTER",
                                      document.LeftMargin, pageSize.Height - 75, 0)

                ' Department (Bold)
                content.SetFontAndSize(headerFont, 10)
                content.ShowTextAligned(Element.ALIGN_LEFT, "Department: TREASURY",
                                      document.LeftMargin, pageSize.Height - 90, 0)
                content.EndText()

                ' Logo (Right-aligned)
                If Logo IsNot Nothing Then
                    Logo.ScaleToFit(80, 80)
                    Logo.SetAbsolutePosition(pageSize.Width - document.RightMargin - 80, pageSize.Height - 80)
                    content.AddImage(Logo)
                End If
            End Sub

            Public Overrides Sub OnEndPage(ByVal writer As PdfWriter, ByVal document As Document)
                'Dim content As PdfContentByte = writer.DirectContent
                'Dim pageSize As Rectangle = document.PageSize
                'Dim baseFont = baseFont.CreateFont(baseFont.HELVETICA, baseFont.WINANSI, False) ' Fixed line

                Dim content As PdfContentByte = writer.DirectContent
                Dim pageSize As Rectangle = document.PageSize

                Dim baseFont As iTextSharp.text.pdf.BaseFont = _
    iTextSharp.text.pdf.BaseFont.CreateFont( _
    iTextSharp.text.pdf.BaseFont.HELVETICA, _
    iTextSharp.text.pdf.BaseFont.WINANSI, False)

                ' Dim baseFont = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.WINANSI, False) ' Fixed line

                ' ===== FOOTER WITH PROPER SPACING =====
                Dim currentY As Single = document.Bottom + 80 ' Start higher up

                ' 1. Signature Lines First
                content.BeginText()
                content.SetFontAndSize(baseFont, 9)

                ' Prepared By
                content.ShowTextAligned(Element.ALIGN_LEFT, "Prepared By: ______________________",
                                      document.LeftMargin, currentY, 0)
                content.ShowTextAligned(Element.ALIGN_LEFT, "Date: ___________",
                                      document.LeftMargin + 300, currentY, 0)

                ' Checked By
                currentY -= 20
                content.ShowTextAligned(Element.ALIGN_LEFT, "Checked By: ______________________",
                                      document.LeftMargin, currentY, 0)
                content.ShowTextAligned(Element.ALIGN_LEFT, "Date: ___________",
                                      document.LeftMargin + 300, currentY, 0)

                ' Approved By
                currentY -= 20
                content.ShowTextAligned(Element.ALIGN_LEFT, "Approved By: ______________________",
                                      document.LeftMargin, currentY, 0)
                content.ShowTextAligned(Element.ALIGN_LEFT, "Date: ___________",
                                      document.LeftMargin + 300, currentY, 0)
                content.EndText()

                ' 2. Barcode (Positioned after signatures)
                currentY -= 30 ' Space before barcode
                Dim barcode As New Barcode128()
                barcode.Code = Guid.NewGuid().ToString()
                barcode.BarHeight = 15
                Dim barcodeImg = barcode.CreateImageWithBarcode(content, Nothing, Nothing)
                barcodeImg.SetAbsolutePosition((pageSize.Width - barcodeImg.ScaledWidth) / 2, currentY)
                content.AddImage(barcodeImg)

                ' 3. System Text (Below barcode)
                currentY -= 20
                content.BeginText()
                content.SetFontAndSize(baseFont, 8)
                content.ShowTextAligned(Element.ALIGN_CENTER, "This report is system generated and therefore valid without a stamp",
                                      pageSize.Width / 2, currentY, 0)
                content.EndText()
            End Sub
        End Class

        Public Sub GenerateAssetsRegisterPDF()
            '' Get assets data
            'Dim dtAssets As DataTable = GetAssetsData()
            'If dtAssets Is Nothing OrElse dtAssets.Rows.Count = 0 Then
            '    MessageBox.Show("No assets data found")
            '    Return
            'End If

            '' Sort by Category alphabetically
            'Dim dv As DataView = dtAssets.DefaultView
            'dv.Sort = "Category ASC"
            'dtAssets = dv.ToTable()

            '' Configure SaveFileDialog
            'Dim saveFileDialog As New SaveFileDialog()
            'saveFileDialog.Filter = "PDF files (*.pdf)|*.pdf"
            'saveFileDialog.FileName = "AssetsRegister_" & DateTime.Now.ToString("yyyyMMdd") & ".pdf"
            'saveFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop)

            'If saveFileDialog.ShowDialog() <> DialogResult.OK Then Return

            '' Create PDF document (Landscape)
            'Dim document As New Document(PageSize.A4.Rotate(), 40, 40, 40, 80) ' Standard margins

            'Try
            '    Dim writer As PdfWriter = PdfWriter.GetInstance(document, New FileStream(saveFileDialog.FileName, FileMode.Create))
            '    Dim pageEvent As New PdfAssetsEvents()
            '    pageEvent.ChurchName = "SEVENTH-DAY ADVENTIST CHURCH - EMBAKASI CENTRAL"
            '    pageEvent.Logo = GetChurchLogo()
            '    pageEvent.PreparedBy = Environment.UserName
            '    pageEvent.CheckedBy = "Treasury Department"
            '    pageEvent.ApprovedBy = "Church Board"
            '    pageEvent.ReportDate = DateTime.Now.ToString("dd/MM/yyyy")

            '    writer.PageEvent = pageEvent
            '    document.Open()

            '    ' Create assets table (12 columns)
            '    Dim pdfTable As New PdfPTable(12)
            '    pdfTable.WidthPercentage = 100
            '    pdfTable.SpacingBefore = 10 ' Space after header
            '    pdfTable.DefaultCell.Padding = 3

            '    'Set column widths - adjust these percentages as needed
            '    Dim columnWidths(11) As Single ' Array for 12 columns (0-11)
            '    columnWidths(0) = 3.0F   ' S/No (3%)
            '    columnWidths(1) = 12.0F  ' Asset Name (12%)
            '    columnWidths(2) = 10.0F  ' Serial No (10%)
            '    columnWidths(3) = 10.0F  ' Category (10%)
            '    columnWidths(4) = 8.0F   ' Location (8%)
            '    columnWidths(5) = 8.0F   ' Department (8%)
            '    columnWidths(6) = 8.0F   ' Purchase Date (8%)
            '    columnWidths(7) = 8.0F   ' Purchase Cost (8%)
            '    columnWidths(8) = 8.0F   ' Current Value (8%)
            '    columnWidths(9) = 10.0F  ' Assigned To (10%)
            '    columnWidths(10) = 8.0F  ' Condition (8%)
            '    columnWidths(11) = 7.0F  ' Notes (7%)

            '    pdfTable.SetWidths(columnWidths)

            '    ' Add headers
            '    Dim headerFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 7)
            '    Dim columnHeaders As String() = {
            '        "S/No", "Asset Name", "Serial No", "Category", "Location",
            '        "Department", "Purchase Date", "Purchase Cost", "Current Value",
            '        "Assigned To", "Condition", "Notes"
            '    }

            '    For Each headerText As String In columnHeaders
            '        Dim headerCell As New PdfPCell(New Phrase(headerText, headerFont))
            '        headerCell.HorizontalAlignment = Element.ALIGN_CENTER
            '        headerCell.BackgroundColor = BaseColor.LIGHT_GRAY
            '        pdfTable.AddCell(headerCell)
            '    Next

            '    ' Add assets data
            '    Dim itemFont = FontFactory.GetFont(FontFactory.HELVETICA, 7)
            '    For i As Integer = 0 To dtAssets.Rows.Count - 1
            '        Dim asset As DataRow = dtAssets.Rows(i)

            '        ' S/No
            '        AddCell(pdfTable, (i + 1).ToString(), itemFont, Element.ALIGN_CENTER)

            '        ' Asset Name
            '        AddCell(pdfTable, SafeString(asset("ItemName")), itemFont, Element.ALIGN_LEFT)

            '        ' Serial No
            '        AddCell(pdfTable, SafeString(asset("SerialNo")), itemFont, Element.ALIGN_LEFT)

            '        ' Category
            '        AddCell(pdfTable, SafeString(asset("Category")), itemFont, Element.ALIGN_LEFT)

            '        ' Location
            '        AddCell(pdfTable, SafeString(asset("Location")), itemFont, Element.ALIGN_LEFT)

            '        ' Department
            '        AddCell(pdfTable, SafeString(asset("Department")), itemFont, Element.ALIGN_LEFT)

            '        ' Purchase Date
            '        AddCell(pdfTable, SafeDate(asset("DateOfPurchase")), itemFont, Element.ALIGN_CENTER)

            '        ' Purchase Cost
            '        AddCell(pdfTable, SafeDecimal(asset("Cost")).ToString("#,##0.00"), itemFont, Element.ALIGN_RIGHT)

            '        ' Current Value
            '        AddCell(pdfTable, SafeDecimal(asset("TotalAmount")).ToString("#,##0.00"), itemFont, Element.ALIGN_RIGHT)

            '        ' Assigned To
            '        AddCell(pdfTable, SafeString(asset("AssignedTo")), itemFont, Element.ALIGN_LEFT)

            '        ' Condition
            '        AddCell(pdfTable, SafeString(asset("Conditions")), itemFont, Element.ALIGN_LEFT)

            '        ' Notes
            '        AddCell(pdfTable, SafeString(asset("Remarks")), itemFont, Element.ALIGN_LEFT)
            '    Next

            '    document.Add(pdfTable)
            '    MessageBox.Show("Assets Register PDF generated successfully: " & saveFileDialog.FileName)

            'Catch ex As Exception
            '    MessageBox.Show("Error generating PDF: " & ex.Message)
            'Finally
            '    If document.IsOpen Then document.Close()
            'End Try

            ' Get assets data
            Dim dtAssets As DataTable = GetAssetsData()
            If dtAssets Is Nothing OrElse dtAssets.Rows.Count = 0 Then
                MessageBox.Show("No assets data found")
                Return
            End If

            ' Sort by Category
            Dim dv As DataView = dtAssets.DefaultView
            dv.Sort = "Category ASC"
            dtAssets = dv.ToTable()

            ' Configure SaveFileDialog
            Dim saveFileDialog As New SaveFileDialog()
            saveFileDialog.Filter = "PDF files (*.pdf)|*.pdf"
            saveFileDialog.FileName = "AssetsRegister_" & DateTime.Now.ToString("yyyyMMdd") & ".pdf"
            saveFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop)

            If saveFileDialog.ShowDialog() <> DialogResult.OK Then Return

            ' Create document with guaranteed spacing
            Dim document As New Document(PageSize.A4.Rotate(), 40, 40, 100, 120) ' Top=100, Bottom=120

            Try
                Dim writer As PdfWriter = PdfWriter.GetInstance(document, New FileStream(saveFileDialog.FileName, FileMode.Create))
                Dim pageEvent As New PdfAssetsEvents()
                pageEvent.Logo = GetChurchLogo()

                writer.PageEvent = pageEvent
                document.Open()

                ' Create table with NO spacing before
                Dim pdfTable As New PdfPTable(12)
                pdfTable.WidthPercentage = 100
                pdfTable.SpacingBefore = 0 ' Critical for proper placement
                pdfTable.DefaultCell.Padding = 3

                ' Set column widths
                Dim columnWidths As Single() = New Single() {
                    3.0F, 12.0F, 8.0F, 8.0F, 8.0F, 8.0F, 8.0F, 8.0F, 8.0F, 10.0F, 8.0F, 11.0F
                }
                pdfTable.SetWidths(columnWidths)

                ' Add headers
                Dim headerFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 7)
                Dim headers As String() = {"S/No", "Asset Name", "Serial No", "Category", "Location",
                                         "Department", "Purchase Date", "Purchase Cost", "Current Value",
                                         "Assigned To", "Condition", "Notes"}

                For Each header As String In headers
                    Dim cell As New PdfPCell(New Phrase(header, headerFont))
                    cell.HorizontalAlignment = Element.ALIGN_CENTER
                    cell.BackgroundColor = BaseColor.LIGHT_GRAY
                    pdfTable.AddCell(cell)
                Next

                ' Add data rows
                Dim cellFont = FontFactory.GetFont(FontFactory.HELVETICA, 7)
                For i As Integer = 0 To dtAssets.Rows.Count - 1
                    Dim asset As DataRow = dtAssets.Rows(i)

                    pdfTable.AddCell(New Phrase((i + 1).ToString(), cellFont))
                    pdfTable.AddCell(New Phrase(SafeString(asset("ItemName")), cellFont))
                    pdfTable.AddCell(New Phrase(SafeString(asset("SerialNo")), cellFont))
                    pdfTable.AddCell(New Phrase(SafeString(asset("Category")), cellFont))
                    pdfTable.AddCell(New Phrase(SafeString(asset("Location")), cellFont))
                    pdfTable.AddCell(New Phrase(SafeString(asset("Department")), cellFont))
                    pdfTable.AddCell(New Phrase(SafeDate(asset("DateOfPurchase")), cellFont))
                    pdfTable.AddCell(New Phrase(FormatNumber(SafeDecimal(asset("Cost")), 2), cellFont))
                    pdfTable.AddCell(New Phrase(FormatNumber(SafeDecimal(asset("TotalAmount")), 2), cellFont))
                    pdfTable.AddCell(New Phrase(SafeString(asset("AssignedTo")), cellFont))
                    pdfTable.AddCell(New Phrase(SafeString(asset("Conditions")), cellFont))
                    pdfTable.AddCell(New Phrase(SafeString(asset("Remarks")), cellFont))
                Next

                document.Add(pdfTable)
                MessageBox.Show("PDF generated successfully: " & saveFileDialog.FileName)

            Catch ex As Exception
                MessageBox.Show("Error: " & ex.Message)
            Finally
                If document.IsOpen Then document.Close()
            End Try

        End Sub

        Private Sub AddCell(ByVal table As PdfPTable, ByVal text As String, ByVal font As Font, ByVal alignment As Integer)
            Dim cell As New PdfPCell(New Phrase(text, font))
            cell.HorizontalAlignment = alignment
            cell.Padding = 3
            table.AddCell(cell)
        End Sub

        Private Function GetAssetsData() As DataTable
            Dim query As String = "SELECT ItemName, SerialNo, [Category], Location, Department, " &
                                "DateOfPurchase, Cost, TotalAmount, AssignedTo, Conditions, Remarks " &
                                "FROM AssetDetailsQ ORDER BY Category"
            Dim dt As New DataTable()

            Using conn As New OleDbConnection(connectionString),
                  cmd As New OleDbCommand(query, conn)

                conn.Open()
                dt.Load(cmd.ExecuteReader())
            End Using

            Return dt
        End Function

        Private Function GetChurchLogo() As Image
            Dim query As String = "SELECT CompanyLogo FROM CompanyInfo WHERE CompanyID = 1"
            Dim logo As Image = Nothing

            Using conn As New OleDbConnection(connectionString),
                  cmd As New OleDbCommand(query, conn)

                conn.Open()
                Dim result As Object = cmd.ExecuteScalar()

                If result IsNot Nothing AndAlso Not IsDBNull(result) Then
                    Dim bytes As Byte() = DirectCast(result, Byte())
                    Using ms As New MemoryStream(bytes)
                        logo = Image.GetInstance(ms)
                        logo.ScaleToFit(100, 100)
                    End Using
                End If
            End Using

            Return logo
        End Function

        ' Helper methods for safe data access
        Private Function SafeString(ByVal obj As Object) As String
            Return If(obj Is Nothing OrElse IsDBNull(obj), String.Empty, obj.ToString())
        End Function

        Private Function SafeDate(ByVal obj As Object) As String
            If obj Is Nothing OrElse IsDBNull(obj) Then Return String.Empty
            Dim dt As DateTime
            If DateTime.TryParse(obj.ToString(), dt) Then Return dt.ToString("dd/MM/yyyy")
            Return String.Empty
        End Function

        Private Function SafeDecimal(ByVal obj As Object) As Decimal
            If obj Is Nothing OrElse IsDBNull(obj) Then Return 0D
            Dim dec As Decimal
            If Decimal.TryParse(obj.ToString(), dec) Then Return dec
            Return 0D
        End Function
    End Class
#End Region
End Class