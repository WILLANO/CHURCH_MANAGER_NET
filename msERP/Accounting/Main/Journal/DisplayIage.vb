Imports System.Data.OleDb
Imports System.IO

Public Class DisplayIage
    Private _ApprovalID As Integer
    Public Property ApprovalID() As Integer
        Get
            Return _ApprovalID
        End Get
        Set(ByVal value As Integer)
            _ApprovalID = value
        End Set
    End Property
    Private Sub FilePictureBox_Click(sender As Object, e As EventArgs)

    End Sub
    Dim JournalTable As DataTable = Nothing

    Dim fileTypes As New Dictionary(Of String, String)()
    Private fileBuffer As New Dictionary(Of String, Byte())

    ' Load Files Method
    Private Sub LoadFilesFromDatabase()


        Try
            ' Clear the FileListBox and PictureBox
            FileListBox.Items.Clear()
            FilePictureBox.Image = Nothing

            ' SQL query to fetch all details of the files
            Dim query As String = "SELECT DocumentID, FileName, FileType, FileContent FROM Documents WHERE JournalID = " & _ApprovalID

            Using conn As New OleDbConnection(GetConString)
                conn.Open()
                Using cmd As New OleDbCommand(query, conn)
                    Using reader As OleDbDataReader = cmd.ExecuteReader()
                        ' Check if there are any files in the database
                        If reader.HasRows Then
                            While reader.Read()
                                ' Retrieve file details
                                Dim documentId As Integer = reader("DocumentID")
                                Dim fileName As String = reader("FileName").ToString()
                                Dim fileType As String = reader("FileType").ToString()
                                Dim fileData As Byte() = CType(reader("FileContent"), Byte())

                                ' Add file name to the FileListBox
                                FileListBox.Items.Add(fileName)

                                ' Store file data and type in the fileBuffer dictionary
                                fileBuffer(fileName) = fileData
                                fileTypes(fileName) = fileType ' Store file type for later use
                            End While
                        Else
                            MessageBox.Show("No files attachments found in the system.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error loading files from the database: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub

    Private Sub DisplayIage_Load(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Load

        '   Call DisplayImageFromDatabase()

        If _ApprovalID > 0 Then

            'Try

            '    JournalTable = GetDataTable("[Journal]", "*", {"[JournalID] = " & _ApprovalID})
            '    If JournalTable IsNot Nothing Then
            '        For Each dr As DataRow In JournalTable.Rows
            '            If Not IsDBNull(dr("Attachment")) Then
            '                If Not ACCDB Then
            '                    Dim f As String = dr("Attachment")
            '                    If File.Exists(f) Then FilePictureBox.ImageLocation = f
            '                    '   If File.Exists(f) Then Filelis.ImageLocation = f

            '                End If
            '            Else
            '                Me.FilePictureBox.Image = Nothing
            '            End If

            '        Next

            '    End If

            'Catch ex As Exception

            Call LoadFilesFromDatabase()
            'End Try
        End If




    End Sub


    Sub DisplayImageFromDatabase()
        '  Dim connectionString As String = "YourConnectionStringHere" ' Replace with your database connection string
        'Dim SQLCon As OleDbConnection = New OleDbConnection(GetConString())
        ''   cmd = New OleDbCommand(mySQL, SQLCon)
        'If SQLCon.State = ConnectionState.Closed Then SQLCon.Open()
        '  connectionString = SQLCon

        Dim query As String = "SELECT Attachment FROM Journal WHERE JournalID = @Id" ' Replace `Id` with your primary key

        ' Get the Base64 string from the database
        Using connection As New OleDbConnection(GetConString())
            connection.Open()
            Using command As New OleDbCommand(query, connection)
                command.Parameters.AddWithValue("@Id", _ApprovalID) ' Replace with the actual record ID
                Dim base64String As String = command.ExecuteScalar().ToString()

                ' Convert Base64 string back to an image
                Dim imageBytes As Byte() = Convert.FromBase64String(base64String)
                Using ms As New MemoryStream(imageBytes)
                    Dim image As Image = Image.FromStream(ms)

                    ' Display the image (e.g., in a PictureBox)
                    FilePictureBox.Image = image
                End Using
            End Using

            connection.Close()

        End Using

    End Sub

    Private Sub CloseBtn_Click(ByVal sender As Object, ByVal e As EventArgs) Handles CloseBtn.Click
        Me.Dispose()
        Me.Close()

    End Sub
    Dim CompanyLogoLeft, CompanyLogoTop As Integer

    Private Sub EnlargeFileButton_Click(ByVal sender As Object, ByVal e As EventArgs) Handles EnlargeFileButton.Click

        'If Me.FileListBox.SelectedIndex = -1 Then
        '    mainMDI.StatusLabel.Text = "No file selected!"
        'Else

        Call EnlargeFileProc(Me.EnlargeFileButton.Tag)

        '    End If


    End Sub

    Dim FrmShown As Boolean = False

    Private Sub FileListBox_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles FileListBox.SelectedIndexChanged

        If frmshown Then

            Try
                If FileListBox.SelectedItem IsNot Nothing Then
                    Dim selectedFileName As String = FileListBox.SelectedItem.ToString()
                    Dim selectedFileData As Byte() = fileBuffer(selectedFileName)
                    Dim selectedFileType As String = fileTypes(selectedFileName)

                    ' Handle image preview
                    If selectedFileType.ToLower() = ".jpg" OrElse selectedFileType.ToLower() = ".png" OrElse selectedFileType.ToLower() = ".bmp" Then
                        Using ms As New MemoryStream(selectedFileData)
                            FilePictureBox.Image = Image.FromStream(ms)
                        End Using
                    Else
                        ' Open non-image files with their default application
                        Dim tempPath As String = Path.Combine(Path.GetTempPath(), selectedFileName)
                        File.WriteAllBytes(tempPath, selectedFileData)
                        Process.Start(tempPath)
                    End If
                End If
            Catch ex As Exception
                MessageBox.Show("Error displaying the selected file: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    Private Sub EnlargeFileProc(ByVal siz As String)

        If siz = "Enlarge" Then
            Me.EnlargeFileButton.Tag = "Reduce"
            CompanyLogoLeft = Me.FileSplitContainer.Left
            CompanyLogoTop = Me.FileSplitContainer.Top
            Me.FileSplitContainer.Size = New System.Drawing.Size(641, 413)
            Me.FileSplitContainer.Location = New System.Drawing.Point(3, 3)
            Me.EnlargeFileButton.Image = Global.ChurchManagement.My.Resources.Resources.refresh
        Else
            Me.FileSplitContainer.Size = New System.Drawing.Size(167, 153)
            Me.FileSplitContainer.Location = New System.Drawing.Point(CompanyLogoLeft, CompanyLogoTop)
            Me.EnlargeFileButton.Tag = "Enlarge"
            Me.EnlargeFileButton.Image = Global.ChurchManagement.My.Resources.Resources.enlarge
        End If

    End Sub
    Private filePaths As New List(Of String) ' To store file paths

    Private Sub SaveToOB(ByVal isMyJournalsID As Integer)

       
  
   Try
            ' Ensure there are files to save
            If fileBuffer.Count = 0 Then
                MessageBox.Show("No files to save!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            ' Establish a connection to the MS Access database
            Using conn As New OleDbConnection(GetConString())
                conn.Open()

                ' Loop through each key-value pair in the fileBuffer dictionary
                For Each kvp As KeyValuePair(Of String, Byte()) In fileBuffer
                    Dim fileName As String = kvp.Key ' File name stored in the dictionary
                    Dim fileData As Byte() = kvp.Value ' Binary content of the file
                    Dim fileType As String = Path.GetExtension(fileName) ' Get file extension

                    ' Define SQL query to insert the file details
                    Dim query As String = "INSERT INTO Documents (JournalID, FileContent, FileName, FileType) " &
                                          "VALUES (@JournalID, @FileContent, @FileName, @FileType)"

                    Using cmd As New OleDbCommand(query, conn)
                        ' Add parameters
                        cmd.Parameters.AddWithValue("@JournalID", isMyJournalsID) ' Replace with actual JournalID
                        cmd.Parameters.AddWithValue("@FileContent", fileData)
                        cmd.Parameters.AddWithValue("@FileName", fileName)
                        cmd.Parameters.AddWithValue("@FileType", fileType)

                        ' Execute the query
                        cmd.ExecuteNonQuery()
                    End Using
                Next

                MessageBox.Show("Files saved successfully to the database.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End Using
        Catch ex As Exception
            MessageBox.Show("Error saving files to the database: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub
    Private Sub PreviewFile(ByVal filePath As String)
        If IsImageFile(filePath) Then
            ' If the file is an image, display it in the PictureBox
            FilePictureBox.Image = Image.FromFile(filePath)
        ElseIf IsPdfFile(filePath) Then
            ' If the file is a PDF, open it with the default viewer
            Process.Start(filePath)
            MessageBox.Show("PDF opened in default viewer.", "Preview", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Else
            ' For other file types, open them with the default associated application
            Process.Start(filePath)
            MessageBox.Show("File opened in default viewer.", "Preview", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub ViewFileBtn_Click(ByVal sender As Object, ByVal e As EventArgs) Handles ViewFileBtn.Click
         Using openFileDialog As New OpenFileDialog()
            openFileDialog.Title = "Select Files to Upload"
            openFileDialog.Filter = "All Files|*.*"
            openFileDialog.Multiselect = True ' Allow multiple file selection

            If openFileDialog.ShowDialog() = DialogResult.OK Then
                ' Add selected files to the FileListBox and fileBuffer
                For Each filePath As String In openFileDialog.FileNames
                    ' Read file data into a byte array
                    Dim fileData As Byte() = File.ReadAllBytes(filePath)

                    ' Get the file name (without path)
                    Dim fileName As String = Path.GetFileName(filePath)

                    ' Add the file name and data to the fileBuffer dictionary
                    If Not fileBuffer.ContainsKey(fileName) Then
                        fileBuffer(fileName) = fileData
                        FileListBox.Items.Add(fileName) ' Add the file name to the ListBox
                    Else
                        MessageBox.Show("File '{fileName}' is already attached.", "Duplicate File", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    End If
                Next

                MessageBox.Show("Files added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                MessageBox.Show("No files selected.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        End Using
        MainMDI.StatusStrip.Text = "Ready"
    End Sub

    Private Sub EditAttachButton_Click(ByVal sender As Object, ByVal e As EventArgs) Handles EditAttachButton.Click
        If FrmShown Then

            Call RemoveOrDeleteFile()

            'If FileListBox.SelectedItem Is Nothing Then
            '    MessageBox.Show("Select a file to delete.")
            '    Return
            'End If

            'Dim fileName As String = FileListBox.SelectedItem.ToString()

            '' Check if file is not yet saved to DB
            'If fileBuffer.ContainsKey(fileName) Then
            '    fileBuffer.Remove(fileName)
            '    FileListBox.Items.Remove(fileName)
            '    MessageBox.Show("File removed from buffer.")
            '    Return
            'End If

            '' Delete from database
            'Using conn As OleDbConnection = New OleDbConnection(GetConString)
            '    conn.Open()
            '    Dim cmd As New OleDbCommand("DELETE FROM Documents WHERE DocumentID = @DocumentID", conn)
            '    Dim documentID As Integer = Integer.Parse(fileName.Replace("Document_", ""))
            '    cmd.Parameters.AddWithValue("@DocumentID", documentID)
            '    cmd.ExecuteNonQuery()
            'End Using

            'FileListBox.Items.Remove(fileName)
            'MessageBox.Show("File deleted from database.")
        End If
    End Sub

    Private Sub RemoveOrDeleteFile()
        ' Check if the form is shown and a file is selected
        If FrmShown Then
            If FileListBox.SelectedItem Is Nothing Then
                MessageBox.Show("Select a file to delete.", "No File Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            ' Get the selected file name
            Dim fileName As String = FileListBox.SelectedItem.ToString()

            ' Case 1: File is in the buffer (not yet saved to the database)
            If fileBuffer.ContainsKey(fileName) Then
                fileBuffer.Remove(fileName) ' Remove from buffer
                FileListBox.Items.Remove(fileName) ' Remove from ListBox
                MessageBox.Show("File removed from buffer.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                '  Return
            End If

            ' Case 2: File is in the database (already saved)
            Try
                Using conn As New OleDbConnection(GetConString())
                    conn.Open()

                    ' Find the DocumentID for the selected file
                    Dim query As String = "SELECT DocumentID FROM Documents WHERE FileName = @FileName"
                    Using cmd As New OleDbCommand(query, conn)
                        cmd.Parameters.AddWithValue("@FileName", fileName)
                        Dim documentID As Object = cmd.ExecuteScalar()

                        If documentID IsNot Nothing AndAlso Not IsDBNull(documentID) Then
                            ' Delete the file from the database
                            Dim deleteQuery As String = "DELETE FROM Documents WHERE DocumentID = @DocumentID"
                            Using deleteCmd As New OleDbCommand(deleteQuery, conn)
                                deleteCmd.Parameters.AddWithValue("@DocumentID", documentID)
                                deleteCmd.ExecuteNonQuery()
                            End Using

                            ' Remove the file from the ListBox
                            FileListBox.Items.Remove(fileName)
                            MessageBox.Show("File deleted from database.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        Else
                            MessageBox.Show("File not found in the database.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        End If
                    End Using
                End Using
            Catch ex As Exception
                MessageBox.Show("Error deleting file from database: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub
    Private Sub SaveBtnButton_Click(ByVal sender As Object, ByVal e As EventArgs) Handles SaveBtnButton.Click
        If _ApprovalID > 0 Then

            'Check if this exist
            'If Exists thenhe n Delete the Files then save
            Dim NewCon As New OleDbConnection(GetConString)
            If NewCon.State = ConnectionState.Closed Then NewCon.Open()
            Dim rows As New OleDbCommand
            Dim mystr As String = "DELETE FROM Documents WHERE JournalID = " & _ApprovalID
            rows.CommandText = mystr
            rows.Connection = NewCon
            Dim d As Integer = rows.ExecuteNonQuery()
            If d > 0 Then
            Else
            End If
            If NewCon.State = ConnectionState.Open Then NewCon.Close()
            Call SaveToOB(_ApprovalID)
        End If

    End Sub

    Private Sub DisplayIage_Shown(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Shown
        FrmShown = True

    End Sub
End Class