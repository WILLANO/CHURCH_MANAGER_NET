Imports System.Data.OleDb
Imports System.IO
Imports System.Net.Mail
Imports System.Net
Imports System.Text

Public Class CompanyInfosign

    Private Sub LogoButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LogoButton.Click
        'Dim result As System.Windows.Forms.DialogResult
        '' set filter to just show .jpg and .bmp image files:
        'Me.OpenImageFileDialog.Filter = "Pictures (*.JPG;*.BMP)|*.JPG;*.BMP"
        '' clear filename from last time:
        'Me.OpenImageFileDialog.FileName = ""
        '' now show standard file open dialog and request a file name:
        'result = Me.OpenImageFileDialog.ShowDialog()
        '' did user cancel?
        'If result = Windows.Forms.DialogResult.Cancel Then
        '    Return
        'End If
        '' ok, display image in picture box:
        'Me.CompanyLogoPictureBox.Image = System.Drawing.Image.FromFile(Me.OpenImageFileDialog.FileName)

        Try
            Using openFileDialog As New OpenFileDialog()
                openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif"
                openFileDialog.Title = "Select Company Logo"

                If openFileDialog.ShowDialog() = DialogResult.OK Then
                    CompanyLogoPictureBox.Image = Image.FromFile(openFileDialog.FileName)
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("Error loading image: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub
    Private connectionString As String = GetConString()

    Private isEditing As Boolean = False
    Private Sub CompanyInfosign_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        ' Clean up resources
        If CompanyLogoPictureBox.Image IsNot Nothing Then
            CompanyLogoPictureBox.Image.Dispose()
        End If
    End Sub

    Private Sub CompanyInfosign_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            connectionString = GetConString()
            LoadGridData()
            ResetForm()
        Catch ex As Exception
            MessageBox.Show("Error loading form: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub DataGridView1_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DataGridView1.CellClick
         If e.RowIndex >= 0 Then
            Try
                Dim selectedRow As DataGridViewRow = DataGridView1.Rows(e.RowIndex)

                ' Load details from selected row
                IDTextBox.Text = selectedRow.Cells("dgvID").Value.ToString()
                NameOfSignatoryTextbox.Text = selectedRow.Cells("dgvName").Value.ToString()
                DesignationTextbox.Text = selectedRow.Cells("dgvDesignation").Value.ToString()
                CoInitialsTextBox.Text = selectedRow.Cells("dgvCoInitials").Value.ToString()

                ' Load image if exists
                'If selectedRow.Cells("dgvSign").Value IsNot Nothing Then
                '    CompanyLogoPictureBox.Image = DirectCast(selectedRow.Cells("dgvSign").Value, Image)
                'Else
                '    CompanyLogoPictureBox.Image = Nothing
                'End If
                ' Load image if exists - FORCE WHITE BACKGROUND for scanned signatures
                If selectedRow.Cells("dgvSign").Value IsNot Nothing Then
                    Dim originalImage As Image = DirectCast(selectedRow.Cells("dgvSign").Value, Image)
                    CompanyLogoPictureBox.Image = CreateWhiteBackgroundSignature(originalImage)
                Else
                    CompanyLogoPictureBox.Image = Nothing
                End If

                isEditing = True
            Catch ex As Exception
                MessageBox.Show("Error loading details: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    Private Sub DataGridView1_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick

    End Sub

    Private Sub DataGridView1_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles DataGridView1.DataError

    End Sub

    Private Sub OKButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OKButton.Click
        Try
            ' Validate inputs
            If String.IsNullOrWhiteSpace(NameOfSignatoryTextbox.Text) Then
                MessageBox.Show("Please enter name of signatory", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                NameOfSignatoryTextbox.Focus()
                Return
            End If

            If String.IsNullOrWhiteSpace(DesignationTextbox.Text) Then
                MessageBox.Show("Please enter designation", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                DesignationTextbox.Focus()
                Return
            End If

            ' Confirm action
            Dim actionMessage As String = If(isEditing, "update", "add a new")
            Dim result As DialogResult = MessageBox.Show("Are you sure you want to " & actionMessage & " record?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

            If result = DialogResult.No Then
                Return
            End If

            ' Save data
            If SaveRecord() Then
                Dim successMessage As String = If(isEditing, "Record updated successfully!", "New record saved successfully!")
                MessageBox.Show(successMessage, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

                ' Refresh grid and reset form
                LoadGridData()
                ResetForm()
            End If

        Catch ex As Exception
            MessageBox.Show("Error saving record: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub CloseBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CloseBtn.Click
        Me.Close()

    End Sub

    Private Sub IdentityGroupBox_Enter(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles IdentityGroupBox.Enter

    End Sub

    Private Function SaveRecord() As Boolean

        Try
            Using connection As New OleDbConnection(GetConString())
                connection.Open()

                Dim imageData As Object = DBNull.Value
                If CompanyLogoPictureBox.Image IsNot Nothing Then
                    Using ms As New MemoryStream()
                        CompanyLogoPictureBox.Image.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg)
                        imageData = ms.ToArray()
                    End Using
                End If

                Dim query As String
                Dim command As OleDbCommand

                If isEditing AndAlso Integer.Parse(IDTextBox.Text) > 0 Then
                    ' Update existing record
                    query = "UPDATE companyInfosign SET NameOfSignatory = @Name, Designation = @Designation, " &
                            "CompanyLogo = @Logo, CoInitials = @Initials WHERE ID = @ID"

                    command = New OleDbCommand(query, connection)
                    command.Parameters.AddWithValue("@Name", NameOfSignatoryTextbox.Text.Trim())
                    command.Parameters.AddWithValue("@Designation", DesignationTextbox.Text.Trim())
                    command.Parameters.AddWithValue("@Logo", imageData)
                    command.Parameters.AddWithValue("@Initials", CoInitialsTextBox.Text.Trim())
                    command.Parameters.AddWithValue("@ID", Integer.Parse(IDTextBox.Text))
                Else
                    ' Insert new record
                    query = "INSERT INTO companyInfosign (NameOfSignatory, Designation, CompanyLogo, CoInitials) " &
                            "VALUES (@Name, @Designation, @Logo, @Initials)"

                    command = New OleDbCommand(query, connection)
                    command.Parameters.AddWithValue("@Name", NameOfSignatoryTextbox.Text.Trim())
                    command.Parameters.AddWithValue("@Designation", DesignationTextbox.Text.Trim())
                    command.Parameters.AddWithValue("@Logo", imageData)
                    command.Parameters.AddWithValue("@Initials", CoInitialsTextBox.Text.Trim())
                End If

                Dim rowsAffected As Integer = command.ExecuteNonQuery()
                Return rowsAffected > 0

            End Using
        Catch ex As Exception
            MessageBox.Show("Database error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End Try
    End Function
    Private Sub ResetForm()
        IDTextBox.Text = "0"
        NameOfSignatoryTextbox.Clear()
        DesignationTextbox.Clear()
        CoInitialsTextBox.Clear()
        CompanyLogoPictureBox.Image = Nothing
        isEditing = False
    End Sub

    Private Sub LoadGridData()
        Try
            ' Clear existing rows first
            DataGridView1.Rows.Clear()

            Using connection As New OleDbConnection(GetConString())
                connection.Open()
                Dim query As String = "SELECT ID, NameOfSignatory, Designation, CompanyLogo, CoInitials FROM companyInfosign ORDER BY ID"

                Using command As New OleDbCommand(query, connection)
                    Using reader As OleDbDataReader = command.ExecuteReader()
                        Dim serialNo As Integer = 1

                        While reader.Read()
                            ' Add new row with serial number
                            Dim rowIndex As Integer = DataGridView1.Rows.Add()

                            ' Set values for each column
                            DataGridView1.Rows(rowIndex).Cells("dgvSerialNo").Value = serialNo
                            DataGridView1.Rows(rowIndex).Cells("dgvID").Value = reader("ID")
                            DataGridView1.Rows(rowIndex).Cells("dgvName").Value = reader("NameOfSignatory")
                            DataGridView1.Rows(rowIndex).Cells("dgvDesignation").Value = reader("Designation")
                            DataGridView1.Rows(rowIndex).Cells("dgvCoInitials").Value = reader("CoInitials")

                            ' Handle image if exists
                            ' Handle image if exists - WITH WHITE BACKGROUND for signatures
                            If Not reader.IsDBNull(reader.GetOrdinal("CompanyLogo")) Then
                                Dim imageData As Byte() = DirectCast(reader("CompanyLogo"), Byte())
                                Using ms As New MemoryStream(imageData)
                                    Dim originalImage As Image = Image.FromStream(ms)
                                    DataGridView1.Rows(rowIndex).Cells("dgvSign").Value = CreateWhiteBackgroundSignature(originalImage)
                                End Using
                            Else
                                DataGridView1.Rows(rowIndex).Cells("dgvSign").Value = Nothing
                            End If

                            serialNo += 1
                        End While
                    End Using
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Error loading data: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Function CreateWhiteBackgroundSignature(ByVal originalImage As Image) As Image
        Try
            ' Create a new bitmap with the same size as original image
            Dim whiteBackgroundImage As New Bitmap(originalImage.Width, originalImage.Height)

            Using g As Graphics = Graphics.FromImage(whiteBackgroundImage)
                ' Set high quality rendering for clean signature
                g.SmoothingMode = Drawing2D.SmoothingMode.HighQuality
                g.CompositingQuality = Drawing2D.CompositingQuality.HighQuality
                g.InterpolationMode = Drawing2D.InterpolationMode.HighQualityBicubic

                ' Fill entire background with pure white
                g.Clear(Color.White)

                ' Draw the original signature image on top of white background
                g.DrawImage(originalImage, 0, 0, originalImage.Width, originalImage.Height)
            End Using

            ' Dispose the original image to free memory
            originalImage.Dispose()

            Return whiteBackgroundImage

        Catch ex As Exception
            MessageBox.Show("Error processing signature image: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return originalImage ' Return original if error occurs
        End Try
    End Function
    Private Sub ResetButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ResetButton.Click
        ResetForm()
    End Sub
End Class