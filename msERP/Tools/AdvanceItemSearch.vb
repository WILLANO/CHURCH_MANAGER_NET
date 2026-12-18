Imports System.Data.OleDb

Public Class AdvanceItemSearch

    Dim frmShown As Boolean = False
    Dim newFile As String = ""
    Dim docFolder As String = AppPath & "\ItemsDocs\"
    Dim SrchField As String = ""

    Private _CurrencyID As Integer
    Private _TransTypeID As Integer


    Public Property DataSource() As MainDataSet
        Get
            Return MyDataSet
        End Get
        Set(ByVal value As MainDataSet)
            MyDataSet = value
        End Set
    End Property

    Public Property CurrencyID() As Integer
        Get
            Return _CurrencyID
        End Get
        Set(ByVal value As Integer)
            _CurrencyID = value
        End Set
    End Property

    Public Property TransTypeID() As Integer
        Get
            Return _TransTypeID
        End Get
        Set(ByVal value As Integer)
            _TransTypeID = value
        End Set
    End Property


    Private Sub SearchItem_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

    End Sub

    Private Sub SearchItem_Shown(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Shown
        frmShown = True

    End Sub

    Private Sub SearchItem_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        SrchComplete = False
        frmShown = False

        If TransTypeID = 14 Or TransTypeID = 29 Then
            Me.ItemsBindingSource.Filter = "ItemID > 1 And CurrencyID = " & CurrencyID
        ElseIf TransTypeID = 8 Or TransTypeID = 1 Then
            Me.ItemsBindingSource.Filter = "ItemTypeID IN (1) And ItemID > 0 "

        ElseIf TransTypeID = 2 Or TransTypeID = 4 Or TransTypeID = 6 Then
            Me.ItemsBindingSource.Filter = "ItemTypeID IN (2, 3) And ItemID > 0"

        Else
            Me.ItemsBindingSource.Filter = "ItemTypeID <> 3 And ItemID > 0"

        End If
        Me.ItemsBindingSource.Sort = "ItemName ASC, ItemTypeID DESC"
        Me.ItemsTableAdapter.Fill(Me.MyDataSet.Items)
        Me.SearchCriteriaComboBox.SelectedIndex = 0

        ItemsDataGridView.EnableHeadersVisualStyles = False
        ItemsDataGridView.ColumnHeadersHeight = 40
        ' Set the header height

        ' Customize the header style
        With ItemsDataGridView.ColumnHeadersDefaultCellStyle
            .BackColor = Color.MediumSeaGreen
            .ForeColor = Color.White  ' Optional: To ensure text is readable
            .Font = New Font("Segoe UI", 10, FontStyle.Bold) ' Optional: Adjust font style
            .Alignment = DataGridViewContentAlignment.MiddleLeft ' Center-align header text
        End With
        ' Set the style for the grid contents
        With ItemsDataGridView.DefaultCellStyle
            .Font = New Font("NunitoSans", 9, FontStyle.Regular) ' Font size and style
            .ForeColor = Color.Black   ' Cell text color
            .BackColor = Color.White       ' Optional: Ensure background color is set if needed
        End With


        ItemsDataGridView.RowTemplate.Height = 30

    End Sub

    Private Sub ItemCodeTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ItemCodeTextBox.TextChanged


        If Me.SearchCriteriaComboBox.SelectedIndex > -1 Then

            Select Case Me.SearchCriteriaComboBox.SelectedIndex

                Case 1 'Item Code
                    SrchField = "ItemCode"
                Case 3 'Model No / Make
                    SrchField = "Make"
                Case 2 'OEM No
                    SrchField = "OEMNo"
                Case 0 'Item Name
                    SrchField = "ItemName"
                Case 4 'Brand/PartNo
                    SrchField = "Brand"
            End Select

        Else

        End If
        Dim SrchStr As String = ""
        If TransTypeID = 14 Or TransTypeID = 29 Then
            SrchStr = "CurrencyID = " & CurrencyID
        ElseIf TransTypeID = 8 Or _TransType = 1 Then
            SrchStr = "ItemTypeID IN (1) And ItemID > 0"
        ElseIf TransTypeID = 2 Or TransTypeID = 4 Or TransTypeID = 6 Then
            SrchStr = "ItemTypeID IN (2, 3) And ItemID > 1"
        Else
            SrchStr = "ItemTypeID <> 3 And ItemID > 0"

        End If



        If Me.ItemCodeTextBox.Text <> "" And SrchField <> "" Then
            Me.ItemsBindingSource.Filter = SrchStr & " And " & SrchField & " LIKE '%" & Me.ItemCodeTextBox.Text & "%'"
        Else
            Me.ItemsBindingSource.Filter = SrchStr
        End If

    End Sub

    Private Sub OKButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OKButton.Click

        'My.Computer.Clipboard.SetText(Me.ItemCodeTextBox.Text)
        If Me.ItemsDataGridView.RowCount > 0 Then
            If Me.SearchCriteriaComboBox.SelectedIndex > -1 And SrchItmID > 0 Then
                SrchComplete = True

                'Edit the Price here
                Dim UpCostBP As Double = Me.ItemsDataGridView.CurrentRow.Cells(Me.dgvCost.DisplayIndex).Value
                '' Dim ta As Integer = UpdateFieldVal("Items", "ItemID", SrchItmID, "Cost = " & UpCostBP & "" &
                '                                                          "|fxCost = " & UpCostBP)
                Me.Close()
            Else
                System.Console.Beep()
            End If
        Else
            System.Console.Beep()
        End If


    End Sub

    Private Sub CancelBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CancelBtn.Click

        SrchComplete = False
        SrchItmID = 0
        Me.Close()

    End Sub

    Private Sub ItemsDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles ItemsDataGridView.CellContentClick

        If frmShown = True Then
            If Me.ItemsDataGridView.RowCount > 0 Then

                Dim ItmID As Integer = Me.dgridItemID.DisplayIndex
                Dim ItmCode As Integer = Me.DgridItemCode.DisplayIndex
                Dim ModelNo As Integer = Me.DgridModelNo.DisplayIndex
                Dim OEMNo As Integer = Me.DgridOEMNo.DisplayIndex
                Dim ItmName As Integer = Me.dgridItemName.DisplayIndex
                Dim Brand As Integer = Me.DgridBrand.DisplayIndex

                If Me.ItemsDataGridView.CurrentRow.Cells(ItmCode).Value Is DBNull.Value Then Me.ItemsDataGridView.CurrentRow.Cells(ItmCode).Value = ""
                If Me.ItemsDataGridView.CurrentRow.Cells(ItmCode).Value Is Nothing Then Me.ItemsDataGridView.CurrentRow.Cells(ItmCode).Value = ""

                If Me.ItemsDataGridView.CurrentRow.Cells(ModelNo).Value Is DBNull.Value Then Me.ItemsDataGridView.CurrentRow.Cells(ModelNo).Value = ""
                If Me.ItemsDataGridView.CurrentRow.Cells(ModelNo).Value Is Nothing Then Me.ItemsDataGridView.CurrentRow.Cells(ModelNo).Value = ""

                If Me.ItemsDataGridView.CurrentRow.Cells(OEMNo).Value Is DBNull.Value Then Me.ItemsDataGridView.CurrentRow.Cells(OEMNo).Value = ""
                If Me.ItemsDataGridView.CurrentRow.Cells(OEMNo).Value Is Nothing Then Me.ItemsDataGridView.CurrentRow.Cells(OEMNo).Value = ""

                If Me.ItemsDataGridView.CurrentRow.Cells(ItmName).Value Is DBNull.Value Then Me.ItemsDataGridView.CurrentRow.Cells(ItmName).Value = ""
                If Me.ItemsDataGridView.CurrentRow.Cells(ItmName).Value Is Nothing Then Me.ItemsDataGridView.CurrentRow.Cells(ItmName).Value = ""

                If Me.ItemsDataGridView.CurrentRow.Cells(Brand).Value Is DBNull.Value Then Me.ItemsDataGridView.CurrentRow.Cells(Brand).Value = ""
                If Me.ItemsDataGridView.CurrentRow.Cells(Brand).Value Is Nothing Then Me.ItemsDataGridView.CurrentRow.Cells(Brand).Value = ""

                If Me.ItemsDataGridView.CurrentRow.Cells(ItmID).Value Is DBNull.Value Then _
                     Me.ItemsDataGridView.CurrentRow.Cells(ItmID).Value = 0

                If Me.SearchCriteriaComboBox.SelectedIndex > -1 Then

                    Select Case Me.SearchCriteriaComboBox.SelectedIndex
                        Case 1 'Item Code
                            Me.ItemCodeTextBox.Text = Me.ItemsDataGridView.CurrentRow.Cells(ItmCode).Value
                        Case 3 'Model No
                            Me.ItemCodeTextBox.Text = Me.ItemsDataGridView.CurrentRow.Cells(ModelNo).Value
                        Case 2 'OEM No
                            Me.ItemCodeTextBox.Text = Me.ItemsDataGridView.CurrentRow.Cells(OEMNo).Value
                        Case 0 'Item Name
                            Me.ItemCodeTextBox.Text = Me.ItemsDataGridView.CurrentRow.Cells(ItmName).Value
                        Case 4 'Brand
                            Me.ItemCodeTextBox.Text = Me.ItemsDataGridView.CurrentRow.Cells(Brand).Value
                    End Select

                    Me.ItemCodeTextBox.Tag = Me.ItemsDataGridView.CurrentRow.Cells(ItmID).Value
                    SrchItmID = Me.ItemsDataGridView.CurrentRow.Cells(ItmID).Value

                Else
                    Me.ItemCodeTextBox.Text = ""
                    Me.ItemCodeTextBox.Tag = 0
                    SrchItmID = 0
                End If
            End If
        End If

    End Sub

    Private Sub ItemsDataGridView_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles ItemsDataGridView.CellDoubleClick

        If Me.ItemsDataGridView.RowCount > 0 Then
            If Me.ItemsDataGridView.CurrentRow.Cells(Me.dgridItemID.DisplayIndex).Value Is DBNull.Value Then _
                 Me.ItemsDataGridView.CurrentRow.Cells(Me.dgridItemID.DisplayIndex).Value = 0

            If Me.SearchCriteriaComboBox.SelectedIndex > -1 Then

                Dim ItmCode As Integer = Me.DgridItemCode.DisplayIndex
                Dim ModelNo As Integer = Me.DgridModelNo.DisplayIndex
                Dim OEMNo As Integer = Me.DgridOEMNo.DisplayIndex
                Dim ItmName As Integer = Me.dgridItemName.DisplayIndex
                Dim Brand As Integer = Me.DgridBrand.DisplayIndex
                Dim ItmID As Integer = Me.dgridItemID.DisplayIndex

                If Me.ItemsDataGridView.CurrentRow.Cells(ItmCode).Value Is DBNull.Value Then Me.ItemsDataGridView.CurrentRow.Cells(ItmCode).Value = ""
                If Me.ItemsDataGridView.CurrentRow.Cells(ItmCode).Value Is Nothing Then Me.ItemsDataGridView.CurrentRow.Cells(ItmCode).Value = ""

                If Me.ItemsDataGridView.CurrentRow.Cells(ModelNo).Value Is DBNull.Value Then Me.ItemsDataGridView.CurrentRow.Cells(ModelNo).Value = ""
                If Me.ItemsDataGridView.CurrentRow.Cells(ModelNo).Value Is Nothing Then Me.ItemsDataGridView.CurrentRow.Cells(ModelNo).Value = ""

                If Me.ItemsDataGridView.CurrentRow.Cells(OEMNo).Value Is DBNull.Value Then Me.ItemsDataGridView.CurrentRow.Cells(OEMNo).Value = ""
                If Me.ItemsDataGridView.CurrentRow.Cells(OEMNo).Value Is Nothing Then Me.ItemsDataGridView.CurrentRow.Cells(OEMNo).Value = ""

                If Me.ItemsDataGridView.CurrentRow.Cells(ItmName).Value Is DBNull.Value Then Me.ItemsDataGridView.CurrentRow.Cells(ItmName).Value = ""
                If Me.ItemsDataGridView.CurrentRow.Cells(ItmName).Value Is Nothing Then Me.ItemsDataGridView.CurrentRow.Cells(ItmName).Value = ""

                If Me.ItemsDataGridView.CurrentRow.Cells(Brand).Value Is DBNull.Value Then Me.ItemsDataGridView.CurrentRow.Cells(Brand).Value = ""
                If Me.ItemsDataGridView.CurrentRow.Cells(Brand).Value Is Nothing Then Me.ItemsDataGridView.CurrentRow.Cells(Brand).Value = ""

                If Me.ItemCodeTextBox.Text <> "" Then

                    Select Case Me.SearchCriteriaComboBox.SelectedIndex

                        Case 1 'Item Code
                            Me.ItemCodeTextBox.Text = Me.ItemsDataGridView.CurrentRow.Cells(ItmCode).Value
                        Case 3 'Model No
                            Me.ItemCodeTextBox.Text = Me.ItemsDataGridView.CurrentRow.Cells(ModelNo).Value
                        Case 2 'OEM No
                            Me.ItemCodeTextBox.Text = Me.ItemsDataGridView.CurrentRow.Cells(OEMNo).Value
                        Case 0 'Item Name
                            Me.ItemCodeTextBox.Text = Me.ItemsDataGridView.CurrentRow.Cells(ItmName).Value
                        Case 4 'Brand
                            Me.ItemCodeTextBox.Text = Me.ItemsDataGridView.CurrentRow.Cells(Brand).Value
                    End Select


                End If


                '  If JournalDialog.ShowItemCodeCheckBox.Checked Then
                Me.ItemCodeTextBox.Tag = Me.ItemsDataGridView.CurrentRow.Cells(ItmID).Value
                ' End If

                SrchItmID = Me.ItemsDataGridView.CurrentRow.Cells(ItmID).Value
                Dim UpCostBP As Double = Me.ItemsDataGridView.CurrentRow.Cells(Me.dgvCost.DisplayIndex).Value
                'Edit the Price here
                'Dim ta As Integer = UpdateFieldVal("Items", "ItemID", SrchItmID, "Cost = " & UpCostBP & "" &
                '                                                          "|fxCost = " & UpCostBP)

                SrchComplete = True
                Me.Close()

            Else
                Me.ItemCodeTextBox.Text = ""
                Me.ItemCodeTextBox.Tag = 0
                SrchItmID = 0
            End If
        End If

    End Sub

    Private Function UpdateFieldVal(ByVal myTab As String, ByVal PKField As String, ByVal PKVal As Integer, ByVal SetFields As String)
        Dim result As Integer = 0
        Dim SFs() As String = Nothing
        Dim SetF As String = String.Empty
        If SetFields.Contains("|") Then
            SFs = SetFields.Split("|")
            For i As Integer = 0 To SFs.Length - 1
                If SetF = "" Then SetF = SFs(i) Else SetF &= ", " & SFs(i)
            Next
        Else
            SetF = SetFields
        End If

        Dim sql As String = "UPDATE " & myTab & " SET " & SetF & " WHERE " & PKField & " = " & PKVal
        'this procedure may be called within a table loop, therefore it needs its own connection object
        Dim acon As OleDbConnection = Nothing
        Dim cmd As Object = Nothing

        Try
            acon = New OleDbConnection(GetConString())
            If acon.State <> ConnectionState.Open Then acon.Open()
            cmd = New OleDbCommand(sql, acon)
            result = cmd.ExecuteNonQuery

        Catch ex As Exception
            Beep()
            MainMDI.StatusLabel.Text = ex.Message
            If acon.State <> ConnectionState.Closed Then acon.Close()
        Finally
            If acon.State <> ConnectionState.Closed Then acon.Close()
        End Try

        Return result

    End Function

    Private Sub ItemsDataGridView_CellEnter(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles ItemsDataGridView.CellEnter

        Me.FileListBox.Tag = ""
        Me.FileListBox.Items.Clear()
        Me.FilePictureBox.Image = Nothing

        Dim FileName As String = ""
        If Me.ItemsDataGridView.CurrentRow.Cells(Me.dgridItemPhoto.DisplayIndex).Value Is DBNull.Value Then Me.ItemsDataGridView.CurrentRow.Cells(Me.dgridItemPhoto.DisplayIndex).Value = ""
        If Me.ItemsDataGridView.CurrentRow.Cells(Me.dgridItemPhoto.DisplayIndex).Value Is Nothing Then Me.ItemsDataGridView.CurrentRow.Cells(Me.dgridItemPhoto.DisplayIndex).Value = ""
        FileName = Me.ItemsDataGridView.CurrentRow.Cells(Me.dgridItemPhoto.DisplayIndex).Value

        Me.FileListBox.Tag = FileName

        If Me.FileListBox.Tag Is DBNull.Value Then Me.FileListBox.Tag = ""
        If Me.FileListBox.Tag Is Nothing Then Me.FileListBox.Tag = ""

        If Me.FileListBox.Tag <> "" Then

            Dim pic() As String = Me.FileListBox.Tag.ToString.Split("|")
            For Each p As String In pic
                Me.FileListBox.Items.Add(p)
            Next

            If Me.FileListBox.Items.Count > 0 Then Me.FileListBox.SelectedIndex = 0

        End If

    End Sub

    Private Sub SearchCriteriaComboBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SearchCriteriaComboBox.SelectedIndexChanged

        If frmShown Then
            Me.ItemCodeTextBox.Text = ""
            Me.ItemCodeTextBox.Tag = 0
            Me.ItemsBindingSource.Filter = "ItemID = 0"
            SrchItmID = 0


            If TransTypeID = 8 Then
                If Me.ItemCodeTextBox.Text <> "" And SrchField <> "" Then
                    Me.ItemsBindingSource.Filter = SrchField & " LIKE '%" & Me.ItemCodeTextBox.Text & "%'"
                Else
                    Me.ItemsBindingSource.Filter = "ItemTypeID IN (1, 2) And ItemID > 1 And CurrencyID > " & 0

                End If

            ElseIf TransTypeID = 2 Or TransTypeID = 4 Or TransTypeID = 6 Then
                If Me.ItemCodeTextBox.Text <> "" And SrchField <> "" Then
                    Me.ItemsBindingSource.Filter = SrchField & " LIKE '%" & Me.ItemCodeTextBox.Text & "%'"
                Else
                    Me.ItemsBindingSource.Filter = "ItemTypeID IN (2, 3) And ItemID > 1 And CurrencyID = " & CurrencyID

                End If
            Else
                If Me.ItemCodeTextBox.Text <> "" And SrchField <> "" Then
                    Me.ItemsBindingSource.Filter = SrchField & " LIKE '%" & Me.ItemCodeTextBox.Text & "%'"
                Else
                    Me.ItemsBindingSource.Filter = "ItemTypeID <> 3 And ItemID > 1 And CurrencyID = " & CurrencyID

                End If
            End If

        End If


    End Sub

#Region "FileManagement"

    Private Sub FileListBox_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles FileListBox.DoubleClick

        If Me.FileListBox.SelectedItems.Count = 1 Then
            CheckPath(Me.FileListBox.SelectedItem, Me.FileListBox.SelectedIndex) 'make sure the path is valid before opening the file
            Dim myFile As String = docFolder & Me.FileListBox.SelectedItem.ToString()
            Dim p As Process = Process.Start(myFile)
        End If

    End Sub

    Private Sub FileListBox_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles FileListBox.SelectedIndexChanged


        If Me.FileListBox.SelectedItems.Count = 1 Then

            'Me.RenameFileButton.Enabled = True
            'Me.DelFileButton.Enabled = True
            Me.EnlargeButton.Enabled = True

            CheckPath(Me.FileListBox.SelectedItem, Me.FileListBox.SelectedIndex) 'make sure the path is valid before opening the file

            If Not Me.FileListBox.SelectedItem Is Nothing Then

                Dim file As String = Me.FileListBox.SelectedItem
                Dim len As Integer = file.Length
                Dim pos As Integer = file.LastIndexOf(".")
                Dim ext As String = file.Substring(pos, len - pos)

                If ext = ".jpg" Or ext = ".bmp" Or ext = ".jpeg" Or ext = ".png" Or ext = ".gif" Then
                    Me.FilePictureBox.Image = System.Drawing.Image.FromFile(docFolder & file)
                    ' Me.FileListBox.Dispose()
                Else
                    'Place icon of the file
                    Me.FilePictureBox.Image = System.Drawing.Image.FromFile(NoImage)
                End If

            End If

        ElseIf Me.FileListBox.SelectedItems.Count > 1 Then

            'Me.RenameFileButton.Enabled = False
            'Me.DelFileButton.Enabled = True
            Me.EnlargeButton.Enabled = False

            CheckPath(Me.FileListBox.SelectedItem, Me.FileListBox.SelectedIndex) 'make sure the path is valid before opening the file

        ElseIf Me.FileListBox.SelectedItems.Count = 0 Then

            'Me.RenameFileButton.Enabled = False
            'Me.DelFileButton.Enabled = False
            Me.EnlargeButton.Enabled = False
            Me.FilePictureBox.Image = System.Drawing.Image.FromFile(NoImage)

        End If

        If Me.FileListBox.SelectedIndex = 0 Then
            Me.MoveButton.Image = Global.ChurchManagement.My.Resources.Resources.movedown
            Me.MoveButton.Tag = "down"
        ElseIf Me.FileListBox.SelectedIndex = Me.FileListBox.Items.Count - 1 Then
            Me.MoveButton.Image = Global.ChurchManagement.My.Resources.Resources.moveup
            Me.MoveButton.Tag = "up"
        End If

    End Sub

    Private Sub CheckPath(ByVal fileName As String, ByVal pos As Integer)

        If Not Me.FileListBox.SelectedItem Is Nothing Then

            Dim myFile As String = docFolder & Me.FileListBox.SelectedItem.ToString()

            If System.IO.File.Exists(myFile) = False Then

                Dim msg As DialogResult = MessageBox.Show("The selected file " & Me.FileListBox.SelectedItem & " is either corrupted or does not exist" & _
                vbCr & vbCr & "Please remove it from the list", "Missing file", MessageBoxButtons.OK, _
                MessageBoxIcon.Information, MessageBoxDefaultButton.Button1)
                'If msg = Windows.Forms.DialogResult.Yes Then
                RemoveFile(Me.FileListBox.SelectedItem)

                If Me.FileListBox.Items.Count > 0 Then
                    Me.FileListBox.SelectedIndex = 0
                    Me.FileListBox.SelectedItem = pos
                    Call CheckPath(Me.FileListBox.SelectedItem, Me.FileListBox.SelectedIndex)
                End If

                'End If

            Else
                Return
            End If
        End If

    End Sub

    Private Sub RenameFile()

        'Recursively build the folder structure.
        Dim oldName As String = docFolder & Me.FileListBox.SelectedItem
        Dim myFolder As String = docFolder
        Dim index As Integer = Me.FileListBox.SelectedIndex

        Dim len As Integer = oldName.Length
        Dim pos As Integer = oldName.LastIndexOf(".")
        Dim ext As String = oldName.Substring(pos, len - pos)

        Dim newName As String = docFolder & newFile & ext

        'Copy the selected file to the selected folder
        System.IO.File.Copy(oldName, newName, True)

        RemoveFile(Me.FileListBox.SelectedItem)
        Me.FileListBox.Items.Insert(index, newFile & ext)
        Me.FileListBox.SelectedIndex = index

        MainMDI.StatusStrip.Text = "File successfully renamed..."

    End Sub

    Public Shared Function FindIndexInUnsortedArray(ByVal vArray As Object(), ByVal vToSearch As Object) As Boolean

        Dim retVal As Boolean = False
        Dim myArray As Array = DirectCast(vArray, Array)
        Dim found As Integer = Array.IndexOf(myArray, vToSearch)

        'If found <> -1 Then
        If found >= 0 Then
            retVal = True
        End If

        Return retVal

    End Function

    Public Sub CheckName(ByVal image As Boolean, ByVal rename As Boolean)

        Dim ErrorMsg As String = ""
        Dim nameUsed As Boolean = False

        newFile = InputBox("Type the name of the file to add...", "File Name")

        If newFile <> "" Then

            'Check if this name is already used
            If Me.FileListBox.Tag Is DBNull.Value Then Me.FileListBox.Tag = ""
            If Me.FileListBox.Tag Is Nothing Then Me.FileListBox.Tag = ""

            nameUsed = Me.FileListBox.Tag.ToString.Contains(newFile)

            If nameUsed Then
                ErrorMsg = "This name is already used. Please try another name"
            ElseIf newFile.Contains("|") Then
                ErrorMsg = "The character ""|"" cannot be used as part of the file name"
            End If

            If ErrorMsg <> "" Then
                Dim msg As DialogResult = MsgBox(ErrorMsg, MsgBoxStyle.Exclamation, "File name error")
                If msg = Windows.Forms.DialogResult.OK Then
                    Call CheckName(image, rename)
                ElseIf msg = Windows.Forms.DialogResult.Cancel Then
                    Exit Sub
                End If
            End If

            If rename Then Call RenameFile() Else Call AddFile(image) 'not image file

        Else
            MainMDI.StatusLabel.Text = "No Name supplied!"
        End If

    End Sub

    Private Sub AddFile(ByVal image As Boolean)

        'check whether there is another file with the same Name
        Dim dialog As New OpenFileDialog
        'if it is image file the filter the dialog listing
        If image Then dialog.Filter = "Pictures (*.JPG;*.JPEG;*.BMP;*.PNG;*.GIF;*.TIFF)|*.JPG;*.JPEG;*.BMP;*.PNG;*.GIF;*.TIFF"
        Dim result As DialogResult = dialog.ShowDialog
        'Check to make sure the user didn't click cancel.
        If result = Windows.Forms.DialogResult.OK Then
            'Recursively build the folder structure.
            Dim fileSource As String = dialog.FileName
            Dim len As Integer = fileSource.Length
            Dim pos As Integer = fileSource.LastIndexOf(".")
            Dim ext As String = fileSource.Substring(pos, len - pos)

            'Check whether the folder (Project) exist if not, create a new folder
            Dim MyFolder As String = docFolder
            If System.IO.Directory.Exists(MyFolder) = False Then
                System.IO.Directory.CreateDirectory(MyFolder)
            End If

            'Check whether the file exists
            Dim tempFile As String = MyFolder & newFile & ext

            If System.IO.File.Exists(tempFile) = True Then

                Dim msg As DialogResult = MessageBox.Show("Another file with the same name exists" & vbCr & _
                "Please try a different name", "File name error", MessageBoxButtons.OKCancel)
                If msg = Windows.Forms.DialogResult.OK Then
                    Call CheckName(image, False) 'not rename
                Else
                    Exit Sub
                End If

            Else 'no similar file exists

                'Copy the selected file to the selected folder
                System.IO.File.Copy(fileSource, tempFile)
                Dim cTime As DateTime = System.IO.File.GetCreationTime(tempFile)

                'Assign the ListBox tag for storage
                If Me.FileListBox.Tag.ToString() = "" Then
                    Me.FileListBox.Tag = newFile & ext
                    'ReDim files(0)
                    'files(0) = Me.FileListBox.Tag
                Else
                    Me.FileListBox.Tag &= "|" & newFile & ext
                    'ReDim files(UBound(files) + 1)
                    'files = Me.FileListBox.Tag.ToString.Split("|")
                End If

                MainMDI.StatusStrip.Text = newFile & " successfully added..."

                Me.FileListBox.Items.Add(newFile & ext)
                Me.FileListBox.SelectedItem = newFile & ext

            End If

        End If

    End Sub

    Private Sub RemoveFile(ByVal file As String)

        'Confirm whether the directory is valid
        Dim filePos As Integer = Me.FileListBox.SelectedIndex
        Dim splitter As String = ""
        If filePos > 0 Then splitter = "|"

        Dim oldName As String = docFolder & Me.FileListBox.SelectedItem
        Dim myDir As String = System.IO.Path.GetDirectoryName(oldName)

        'remove the file from the ListBox
        Me.FileListBox.Items.Remove(file)

        'Remove the file from the tags
        Me.FileListBox.Tag = ""
        Dim c As Integer = 0
        For Each item As String In Me.FileListBox.Items
            If Me.FileListBox.Tag = "" Then Me.FileListBox.Tag = item Else Me.FileListBox.Tag &= "|" & item
            c += 1
        Next

        'keep the old filename in the trash been to delete when system refreshes
        If System.IO.File.Exists(oldName) = True Then
            If trashCan = "" Then trashCan = oldName Else trashCan &= "|" & oldName
            'System.IO.File.Delete(oldName)'wont work; keep file in trash until refresh
        End If

        MainMDI.StatusStrip.Text = file & " successfully deleted"

        If Me.FileListBox.Items.Count > 0 Then
            If Me.FileListBox.Items.Count - 1 > filePos Then
                Me.FileListBox.SelectedIndex = filePos
            Else
                Me.FileListBox.SelectedIndex = filePos - 1
            End If
        End If

    End Sub

    'This variable will be the loop stopper
    Private stopped As Boolean = False
    Private direction As String = "Forward"

    ''' <summary>
    ''' Starts the slide show in the backward direction
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    ''' 
    Private Sub BackButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BackPlayButton.Click

        Me.StopButton.Enabled = True
        Me.BackPlayButton.Image = Global.ChurchManagement.My.Resources.Resources.backplayed
        ' Me.BackPlayButton.Enabled = False
        Me.StopButton.Image = Global.ChurchManagement.My.Resources.Resources.stopplay
        Me.PlayButton.Image = Global.ChurchManagement.My.Resources.Resources.play
        direction = "backward"
        Call SlideShow()

    End Sub

    ''' <summary>
    ''' Stops the slideshow
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub StopButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles StopButton.Click

        Me.StopButton.Image = Global.ChurchManagement.My.Resources.Resources.stopped
        ' Me.StopButton.Enabled = False
        Me.PlayButton.Image = Global.ChurchManagement.My.Resources.Resources.play
        Me.BackPlayButton.Image = Global.ChurchManagement.My.Resources.Resources.backplay
        stopped = True

    End Sub

    Private Sub PlayButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PlayButton.Click

        Me.StopButton.Enabled = True
        Me.PlayButton.Image = Global.ChurchManagement.My.Resources.Resources.played
        ' Me.PlayButton.Enabled = False
        Me.StopButton.Image = Global.ChurchManagement.My.Resources.Resources.stopplay
        Me.BackPlayButton.Image = Global.ChurchManagement.My.Resources.Resources.backplay
        direction = "Forward"
        Call SlideShow()

    End Sub

    ''' <summary>
    ''' Initialises the timer variable and calls the slide showing procedure
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub SlideShow()

        ' Run this procedure in an appropriate event.
        Call Showing()

        stopped = False
        Timer.Interval = 1500
        Timer.Enabled = True

    End Sub

    ''' <summary>
    ''' Checks system time and executes procedures in every second
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub Timer_Tick(ByVal sender As Object, ByVal e As System.EventArgs) Handles Timer.Tick

        If stopped = False Then Call Showing() Else Timer.Enabled = False

    End Sub


    ''' <summary>
    ''' Displays the slides either forward or backward depending on direction set
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub Showing()

        If direction = "Forward" Then

            Dim sel As Integer = Me.FileListBox.SelectedIndex
            If Me.FileListBox.Items.Count > sel + 1 Then
                Me.FileListBox.SelectedIndex = sel + 1
            Else 'No listed files
                Me.FileListBox.SelectedIndex = -1
            End If

        Else 'back

            Dim sel As Integer = Me.FileListBox.SelectedIndex
            If Me.FileListBox.SelectedIndex = 0 Then
                Me.FileListBox.SelectedIndex = Me.FileListBox.Items.Count - 1
            Else
                If sel > 0 Then
                    Me.FileListBox.SelectedIndex = sel - 1
                ElseIf sel = 0 Then
                    Me.FileListBox.SelectedIndex = sel 'First image
                Else

                End If

            End If

        End If

    End Sub

    ''' <summary>
    ''' Moves the visible slide either up or down depending on the position in teh list
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub MoveButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MoveButton.Click

        stopped = True

        'If Me.FileListBox.Items.Count > 0 Then
        Dim sel As Integer = Me.FileListBox.SelectedIndex
        Dim count As Integer = Me.FileListBox.Items.Count
        Dim dir As Integer = 1
        Dim rItem As String = Me.FileListBox.SelectedItem

        If sel = -1 Then Exit Sub
        If Me.FileListBox.Items.Count = 0 Then Exit Sub
        If sel = 0 Then

            Me.FileListBox.Items.Remove(rItem)
            If Me.FileListBox.Items.Count > 0 Then Me.FileListBox.SelectedIndex = sel

            If count = 2 Then
                Me.FileListBox.Items.Add(rItem)
                Me.FileListBox.SelectedIndex = sel - 1
                Me.MoveButton.Tag = "up"
                Me.MoveButton.Image = Global.ChurchManagement.My.Resources.Resources.moveup
            Else
                Me.FileListBox.Items.Insert(Me.FileListBox.SelectedIndex + 1, rItem)
                Me.FileListBox.SelectedIndex = Me.FileListBox.SelectedIndex + 1
                Me.MoveButton.Tag = "down"
                Me.MoveButton.Image = Global.ChurchManagement.My.Resources.Resources.movedown
            End If

        ElseIf sel = 1 Then

            If Me.MoveButton.Tag = "up" Then

                Me.FileListBox.Items.Remove(rItem)
                Me.FileListBox.SelectedIndex = sel - 1

                Me.FileListBox.Items.Insert(Me.FileListBox.SelectedIndex, rItem)
                Me.FileListBox.SelectedIndex = Me.FileListBox.SelectedIndex - 1
                Me.MoveButton.Tag = "down"
                Me.MoveButton.Image = Global.ChurchManagement.My.Resources.Resources.movedown

            Else

                Me.FileListBox.Items.Remove(rItem)
                Me.FileListBox.SelectedIndex = sel

                Me.FileListBox.Items.Insert(Me.FileListBox.SelectedIndex + 1, rItem)
                Me.FileListBox.SelectedIndex = Me.FileListBox.SelectedIndex + 1
                Me.MoveButton.Tag = "down"
                Me.MoveButton.Image = Global.ChurchManagement.My.Resources.Resources.movedown

            End If

        ElseIf sel = count - 1 Then

            Me.FileListBox.Items.Remove(rItem)
            Me.FileListBox.SelectedIndex = sel - 1

            Me.FileListBox.Items.Insert(Me.FileListBox.SelectedIndex, rItem)
            Me.FileListBox.SelectedIndex = sel - 1
            Me.MoveButton.Tag = "up"
            Me.MoveButton.Image = Global.ChurchManagement.My.Resources.Resources.moveup

        ElseIf sel = count - 2 Then

            If Me.MoveButton.Tag = "up" Then

                Me.FileListBox.Items.Remove(rItem)
                Me.FileListBox.SelectedIndex = sel

                Me.FileListBox.Items.Insert(sel - 1, rItem)
                Me.FileListBox.SelectedIndex = Me.FileListBox.SelectedIndex - 2
                Me.MoveButton.Tag = "up"
                Me.MoveButton.Image = Global.ChurchManagement.My.Resources.Resources.moveup

            Else

                Me.FileListBox.Items.Remove(rItem)
                Me.FileListBox.SelectedIndex = sel

                Me.FileListBox.Items.Add(rItem)
                Me.FileListBox.SelectedIndex = Me.FileListBox.SelectedIndex + 1
                Me.MoveButton.Tag = "up"
                Me.MoveButton.Image = Global.ChurchManagement.My.Resources.Resources.moveup

            End If

        ElseIf Me.MoveButton.Tag = "down" Then

            Me.FileListBox.Items.Remove(rItem)
            Me.FileListBox.SelectedIndex = sel

            If Me.FileListBox.SelectedIndex = Me.FileListBox.Items.Count - 1 Then
                Me.FileListBox.Items.Add(rItem)
                Me.FileListBox.SelectedIndex = Me.FileListBox.SelectedIndex + 1
                Me.MoveButton.Tag = "up"
                Me.MoveButton.Image = Global.ChurchManagement.My.Resources.Resources.moveup
            Else
                Me.FileListBox.Items.Insert(Me.FileListBox.SelectedIndex + 1, rItem)
                Me.FileListBox.SelectedIndex = Me.FileListBox.SelectedIndex + 1
                Me.MoveButton.Tag = "down"
                Me.MoveButton.Image = Global.ChurchManagement.My.Resources.Resources.movedown
            End If

        ElseIf Me.MoveButton.Tag = "up" Then

            Me.FileListBox.Items.Remove(rItem)
            Me.FileListBox.SelectedIndex = sel - 1

            If Me.FileListBox.SelectedIndex = Me.FileListBox.Items.Count - 1 Then
                Me.FileListBox.Items.Add(rItem)
                Me.MoveButton.Tag = "down"
                Me.MoveButton.Image = Global.ChurchManagement.My.Resources.Resources.movedown
            Else
                Me.FileListBox.Items.Insert(sel - 1, rItem)
                Me.FileListBox.SelectedIndex = Me.FileListBox.SelectedIndex - 1
                Me.MoveButton.Tag = "up"
                Me.MoveButton.Image = Global.ChurchManagement.My.Resources.Resources.moveup
            End If

        End If

    End Sub

    Private Sub EnlargeButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EnlargeButton.Click

        stopped = True

        If Me.FileListBox.SelectedIndex = -1 Then
            MainMDI.StatusLabel.Text = "No File selected!"
        Else
            Dim frm As New EnlargeForm
            frm.Image = docFolder & Me.FileListBox.SelectedItem
            frm.ShowDialog()
        End If

    End Sub

    Private Sub FileListBox_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles FileListBox.TextChanged

        If Me.FileListBox.Items.Count = 0 Then

            Me.PlayButton.Enabled = False
            Me.BackPlayButton.Enabled = False

        ElseIf Me.FileListBox.Items.Count = 1 Then

            Me.BackPlayButton.Enabled = False
            Me.PlayButton.Enabled = False

        ElseIf Me.FileListBox.Items.Count > 1 Then

            Me.BackPlayButton.Enabled = True
            Me.PlayButton.Enabled = True

        End If

    End Sub

#End Region

End Class