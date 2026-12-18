Public Class SalesPersonDialog

    Dim MySalesPersonID As Integer
    Dim _SalesPersonImage As Byte()

#Region "Property Settings"

    Public Property SalesPersonID() As Integer
        Get
            Return MySalesPersonID

        End Get
        Set(ByVal value As Integer)

            MySalesPersonID = value

        End Set
    End Property

    Public Property DataSource() As MainDataset

        Get
            Return MyDataset

        End Get

        Set(ByVal value As MainDataset)

            MyDataset = value

        End Set

    End Property

#End Region

    Private Sub SalesPersonDialog_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed
        Call ListForms()
    End Sub


    ''' <summary>
    ''' Form Load procedure
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub SalesPersonDialog_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.TitleTableAdapter.Fill(Me.MyDataset.Title)

        If SalesPersonID > 0 Then

            Me.SalesPersonTableAdapter.Fill(Me.MyDataset.SalesPerson)

            With SalesPersonBindingSource
                .Filter = "SalesPersonID = " & MySalesPersonID
                .ResetBindings(True)

            End With
        Else

            Me.TitleIDComboBox.SelectedIndex = -1
            Me.TitleIDComboBox.Text = "-Select-"

        End If

    End Sub

    ''' <summary>
    ''' Save Procedure
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub SaveButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveButton.Click
        'Declaration
        Dim RowsAffected As Integer
        Dim SalesPersonRow As MainDataset.SalesPersonRow

        'Check if Clone
        If CloneCheckBox.Checked = True Then
            SalesPersonID = 0
        End If

        ' check if new
        If SalesPersonID = 0 Then

            SalesPersonRow = MyDataset.SalesPerson.NewSalesPersonRow

            With SalesPersonRow
                .TitleID = Me.TitleIDComboBox.SelectedValue
                .FirstName = Me.FirstNameTextBox.Text
                .MiddleName = Me.MiddleNameTextBox.Text
                .Surname = Me.SurnameTextBox.Text
                .POBox = Me.POBoxTextBox.Text
                .PostalCode = Me.PostalCodeTextBox.Text
                .Estate = Me.EstateTextBox.Text
                .Road = Me.RoadTextBox.Text
                .Town = Me.TownTextBox.Text
                .Tel = Me.TelTextBox.Text
                .Fax = Me.FaxTextBox.Text
                .Email = Me.EmailTextBox.Text
                .FacePhoto = Me.SalesPersonImage
                .DateOfEmployement = Me.DateOfEmployementDateTimePicker.Text
                .DateOfExit = Me.DateOfExitDateTimePicker.Text
                .IDNo = Me.IDNoTextBox.Text
                .LastUpdated = Date.Now
            End With

            Me.MyDataset.SalesPerson.AddSalesPersonRow(SalesPersonRow)
            RowsAffected = Me.SalesPersonTableAdapter.Update(Me.MyDataset.SalesPerson)

        Else ' Edit Begins here
            SalesPersonRow = MyDataset.SalesPerson.FindBySalesPersonID(MySalesPersonID)

            With SalesPersonRow
                .BeginEdit()
                .TitleID = Me.TitleIDComboBox.SelectedValue
                .FirstName = Me.FirstNameTextBox.Text
                .MiddleName = Me.MiddleNameTextBox.Text
                .Surname = Me.SurnameTextBox.Text
                .POBox = Me.POBoxTextBox.Text
                .PostalCode = Me.PostalCodeTextBox.Text
                .Estate = Me.EstateTextBox.Text
                .Road = Me.RoadTextBox.Text
                .Town = Me.TownTextBox.Text
                .Tel = Me.TelTextBox.Text
                .Fax = Me.FaxTextBox.Text
                .Email = Me.EmailTextBox.Text
                .FacePhoto = Me.SalesPersonImage
                .DateOfEmployement = Me.DateOfEmployementDateTimePicker.Text
                .DateOfExit = Me.DateOfExitDateTimePicker.Text
                .IDNo = Me.IDNoTextBox.Text
                .LastUpdated = Date.Now

                .EndEdit()

            End With

            RowsAffected = Me.SalesPersonTableAdapter.Update(Me.MyDataset.SalesPerson)

        End If

        If RowsAffected > 0 Then
            MainMDI.StatusLabel.Text = "Record Succesfully saved"
        Else
            MainMDI.StatusLabel.Text = "No record was saved"
        End If

        Call RefreshSalesPersonList()
        Me.Close()
    End Sub

    ''' <summary>
    ''' Closes the form
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub CancelBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CancelBtn.Click

        Dim Result As DialogResult
        Result = MessageBox.Show("Are you sure you want to close this form", "Confirm Close", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If Result = Windows.Forms.DialogResult.Yes Then
            Me.Close()
        Else

        End If

    End Sub

    Private Sub LoadPhotoBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LoadPhotoBtn.Click
        Dim result As System.Windows.Forms.DialogResult

        ' set filter to just show .jpg and .bmp image files:
        Me.OpenSalesPersonFileDialog.Filter = "Pictures (*.JPG;*.BMP)|*.JPG;*.BMP"

        ' clear filename from last time:
        Me.OpenSalesPersonFileDialog.FileName = ""

        ' now show standard file open dialog and request a file name:
        result = Me.OpenSalesPersonFileDialog.ShowDialog()

        ' did user cancel?
        If result = Windows.Forms.DialogResult.Cancel Then
            Return
        End If

        ' ok, display image in picture box:
        Me.FacePhotoPictureBox.Image = System.Drawing.Image.FromFile(Me.OpenSalesPersonFileDialog.FileName)
    End Sub

    Public ReadOnly Property SalesPersonImage() As Byte()

        Get
            If Me.FacePhotoPictureBox.Image Is Nothing Then    ' there is no image to return:
                Return Nothing
            ElseIf Me._SalesPersonImage IsNot Nothing Then ' there is an image, and we have bytes already:
                Return Me._SalesPersonImage
            Else ' we have an image, but this is the first call to get underlying bytes:
                Dim ms As System.IO.MemoryStream
                Dim image As System.Drawing.Image

                '
                ' for image, we need the raw bytes that make up the image:
                '
                ms = New System.IO.MemoryStream()
                image = Me.FacePhotoPictureBox.Image
                image.Save(ms, image.RawFormat)
                Me._SalesPersonImage = ms.GetBuffer()

                Return Me._SalesPersonImage
            End If

        End Get

    End Property

End Class