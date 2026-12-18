Imports System.Windows.Forms
Imports System.Data.OleDb
Imports System.Text.RegularExpressions
Imports System.Windows.Forms.TextBox
Imports System.Windows.Forms.ComboBox
Imports System.Data
Imports System.Data.SqlClient.SqlCommand
Imports System.IO
Imports System.Web.Services.Description


Public Class AssetDetails

    Dim _itemID As Integer
    Dim currentAssetID As Integer = 0

    Public Property ItemID As Integer
        Get
            Return _itemID
        End Get
        Set(ByVal value As Integer)
            _itemID = value
        End Set
    End Property

    Dim CategoryID As Integer = 1

    Dim f As New FillClass

    Private Sub VehiclesOfUSeGroupBox_Enter(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub AssetDetails_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        '  currentAssetID = _itemID
        Me.txtItemID.Text = _itemID
        Call FormatMe(txtTotalValue)
        Call FillAssetDetailsControls(_itemID)
        f.FillCombo(Me.cmbCategoryID, "Category", "ID", CategoryID, "Category", "ID > 0", False, True, False)

    End Sub

    Private Sub AddFileButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddFileButton.Click

    End Sub


    Private connectionString As String = GetConString()


    Public Sub SaveAssetDetail(ByVal itemID As Integer, ByVal dateOfPurchase As DateTime,
                              ByVal categoryID As Integer, ByVal itemPhoto As Byte(),
                              ByVal location As String, ByVal remarks As String,
                              ByVal donorCode As String, ByVal assignedTo As String,
                              ByVal conditions As String, ByVal supplier As String,
                              ByVal serialNo As String, ByVal TotalAmount As Decimal, ByVal Department As String)

        ' Check if record exists
        Dim existingID As Integer = GetExistingAssetID(itemID)

        If existingID > 0 Then
            ' Update existing record
            UpdateAssetDetail(existingID, itemID, dateOfPurchase, categoryID, itemPhoto,
                             location, remarks, donorCode, assignedTo, conditions,
                             supplier, serialNo, TotalAmount, Department)
        Else
            ' Insert new record
            InsertAssetDetail(itemID, dateOfPurchase, categoryID, itemPhoto,
                              location, remarks, donorCode, assignedTo, conditions,
                              supplier, serialNo, TotalAmount, Department)
        End If
    End Sub

    Private Function GetExistingAssetID(ByVal itemID As Integer) As Integer
        Dim existingID As Integer = 0

        Using connection As New OleDbConnection(connectionString)
            Dim query As String = "SELECT ID FROM AssetDetails WHERE ItemID = @ItemID"

            Using command As New OleDbCommand(query, connection)
                command.Parameters.AddWithValue("@ItemID", itemID)

                Try
                    connection.Open()
                    Dim result = command.ExecuteScalar()

                    If result IsNot Nothing AndAlso Not IsDBNull(result) Then
                        existingID = CInt(result)
                    End If

                Catch ex As Exception
                    ' Handle error (log or show message)
                    MessageBox.Show("Error checking existing record: " & ex.Message)
                End Try
            End Using
        End Using

        Return existingID
    End Function

    Private Sub InsertAssetDetail(ByVal itemID As Integer, ByVal dateOfPurchase As DateTime,
                                ByVal categoryID As Integer, ByVal itemPhoto As Byte(),
                                ByVal location As String, ByVal remarks As String,
                                ByVal donorCode As String, ByVal assignedTo As String,
                                ByVal conditions As String, ByVal supplier As String,
                                ByVal serialNo As String, ByVal TotalAmount As Decimal, ByVal Department As String)

        Using connection As New OleDbConnection(connectionString)
            Dim query As String = "INSERT INTO AssetDetails (ItemID, DateOfPurchase, CategoryID, " &
                                 "ItemPhoto, Location, Remarks, DonorCode, AssignedTo, Conditions, " &
                                 "Supplier, SerialNo, TotalAmount, Department) VALUES (@ItemID, @DateOfPurchase, @CategoryID, " &
                                 "@ItemPhoto, @Location, @Remarks, @DonorCode, @AssignedTo, @Conditions, " &
                                 "@Supplier, @SerialNo, @TotalAmount, @Department)"

            Using command As New OleDbCommand(query, connection)
                AddParameters(command, itemID, dateOfPurchase, categoryID, itemPhoto,
                             location, remarks, donorCode, assignedTo, conditions,
                             supplier, serialNo, TotalAmount, Department)

                Try
                    connection.Open()
                    Dim Ks As Integer = command.ExecuteNonQuery()

                    MessageBox.Show("New asset record added successfully.")

                Catch ex As Exception
                    ' Handle error
                    MessageBox.Show("Error inserting new record: " & ex.Message)
                End Try
            End Using
        End Using
    End Sub

    Private Sub UpdateAssetDetail(ByVal id As Integer, ByVal itemID As Integer,
                            ByVal dateOfPurchase As DateTime, ByVal categoryID As Integer,
                            ByVal itemPhoto As Byte(), ByVal location As String,
                            ByVal remarks As String, ByVal donorCode As String,
                            ByVal assignedTo As String, ByVal conditions As String,
                            ByVal supplier As String, ByVal serialNo As String,
                            ByVal TotalAmount As Decimal, ByVal Department As String)

        ' First verify the record exists
        'If Not GetExistingAssetID(itemID) Then
        '    MessageBox.Show("Record with ID " & itemID & " does not exist.")
        '    Return
        'End If


        Using connection As New OleDbConnection(connectionString)
            connection.Open()
            Using transaction As OleDbTransaction = connection.BeginTransaction()
                Try
                    Dim query As String = "UPDATE AssetDetails SET " &
                                        "ItemID = @ItemID, " &
                                        "DateOfPurchase = @DateOfPurchase, " &
                                        "CategoryID = @CategoryID, " &
                                        "ItemPhoto = @ItemPhoto, " &
                                        "Location = @Location, " &
                                        "Remarks = @Remarks, " &
                                        "DonorCode = @DonorCode, " &
                                        "AssignedTo = @AssignedTo, " &
                                        "Conditions = @Conditions, " &
                                        "Supplier = @Supplier, " &
                                        "SerialNo = @SerialNo, " &
                                        "TotalAmount = @TotalAmount, " &
                                        "Department = @Department " &
                                        "WHERE ID = @ID"

                    Using command As New OleDbCommand(query, connection, transaction)
                        ' Add parameters in the exact same order as in the SQL
                        command.Parameters.AddWithValue("@ItemID", itemID)

                        ' Special handling for date
                        Dim dateParam As New OleDbParameter("@DateOfPurchase", OleDbType.DBDate)
                        dateParam.Value = dateOfPurchase
                        command.Parameters.Add(dateParam)

                        command.Parameters.AddWithValue("@CategoryID", categoryID)

                        ' Handle the photo (OLE Object)
                        If itemPhoto IsNot Nothing AndAlso itemPhoto.Length > 0 Then
                            command.Parameters.AddWithValue("@ItemPhoto", itemPhoto)
                        Else
                            command.Parameters.AddWithValue("@ItemPhoto", DBNull.Value)
                        End If

                        ' Add all other parameters
                        command.Parameters.AddWithValue("@Location", If(String.IsNullOrEmpty(location), DBNull.Value, location))
                        command.Parameters.AddWithValue("@Remarks", If(String.IsNullOrEmpty(remarks), DBNull.Value, remarks))
                        command.Parameters.AddWithValue("@DonorCode", If(String.IsNullOrEmpty(donorCode), DBNull.Value, donorCode))
                        command.Parameters.AddWithValue("@AssignedTo", If(String.IsNullOrEmpty(assignedTo), DBNull.Value, assignedTo))
                        command.Parameters.AddWithValue("@Conditions", If(String.IsNullOrEmpty(conditions), DBNull.Value, conditions))
                        command.Parameters.AddWithValue("@Supplier", If(String.IsNullOrEmpty(supplier), DBNull.Value, supplier))
                        command.Parameters.AddWithValue("@SerialNo", If(String.IsNullOrEmpty(serialNo), DBNull.Value, serialNo))
                        command.Parameters.AddWithValue("@TotalAmount", TotalAmount)
                        command.Parameters.AddWithValue("@Department", If(String.IsNullOrEmpty(Department), DBNull.Value, Department))
                        command.Parameters.AddWithValue("@ID", id)

                        Dim rowsAffected As Integer = command.ExecuteNonQuery()
                        transaction.Commit()

                        If rowsAffected > 0 Then
                            MessageBox.Show("Successfully updated record ID {id}.")
                        Else
                            MessageBox.Show("No records were updated (but record exists).")
                        End If
                    End Using
                Catch ex As Exception
                    transaction.Rollback()
                    MessageBox.Show("Error updating record: " & ex.Message)
                End Try
            End Using
        End Using
    End Sub

    Private Sub AddParameters(ByRef command As OleDbCommand,
                         ByVal itemID As Integer,
                         ByVal dateOfPurchase As DateTime,
                         ByVal categoryID As Integer,
                         ByVal itemPhoto As Byte(),
                         ByVal location As String,
                         ByVal remarks As String,
                         ByVal donorCode As String,
                         ByVal assignedTo As String,
                         ByVal conditions As String,
                         ByVal supplier As String,
                         ByVal serialNo As String,
                         ByVal TotalAmount As Decimal,
                         ByVal Department As String)

        ' Standard parameters
        command.Parameters.AddWithValue("@ItemID", itemID)

        ' Special handling for date
        Dim dateParam As New OleDbParameter("@DateOfPurchase", OleDbType.DBDate)
        dateParam.Value = dateOfPurchase
        command.Parameters.Add(dateParam)

        ' Other parameters
        command.Parameters.AddWithValue("@CategoryID", categoryID)

        ' Handle the photo (OLE Object)
        If itemPhoto IsNot Nothing AndAlso itemPhoto.Length > 0 Then
            command.Parameters.AddWithValue("@ItemPhoto", itemPhoto)
        Else
            command.Parameters.AddWithValue("@ItemPhoto", DBNull.Value)
        End If

        ' Text fields with null handling
        command.Parameters.AddWithValue("@Location", If(String.IsNullOrEmpty(location), DBNull.Value, location))
        command.Parameters.AddWithValue("@Remarks", If(String.IsNullOrEmpty(remarks), DBNull.Value, remarks))
        command.Parameters.AddWithValue("@DonorCode", If(String.IsNullOrEmpty(donorCode), DBNull.Value, donorCode))
        command.Parameters.AddWithValue("@AssignedTo", If(String.IsNullOrEmpty(assignedTo), DBNull.Value, assignedTo))
        command.Parameters.AddWithValue("@Conditions", If(String.IsNullOrEmpty(conditions), DBNull.Value, conditions))
        command.Parameters.AddWithValue("@Supplier", If(String.IsNullOrEmpty(supplier), DBNull.Value, supplier))
        command.Parameters.AddWithValue("@SerialNo", If(String.IsNullOrEmpty(serialNo), DBNull.Value, serialNo))

        ' New fields you added
        command.Parameters.AddWithValue("@TotalAmount", TotalAmount)
        command.Parameters.AddWithValue("@Department", If(String.IsNullOrEmpty(Department), DBNull.Value, Department))
    End Sub

    Private Sub DialogItemsSaveButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DialogItemsSaveButton.Click

        Call SaveAssetFromControls()

    End Sub

    ' Class level variable to track current record

    Public Sub SaveAssetFromControls()
        ' Validate required fields first
        If String.IsNullOrWhiteSpace(txtItemID.Text) Then
            MessageBox.Show("ItemID is required!")
            Return
        End If

        ' Parse the ItemID (assuming it's a TextBox)
        Dim itemID As Integer
        If Not Integer.TryParse(txtItemID.Text, itemID) Then
            MessageBox.Show("Invalid ItemID format!")
            Return
        End If

        ' Get values from controls
        Dim dateOfPurchase As DateTime = dtpDateOfPurchase.Value
        Dim categoryID As Integer = f.SelectedID(cmbCategoryID)

        ' Handle the image (convert to byte array if exists)
        Dim itemPhoto As Byte() = Nothing
        If picItemPhoto.Image IsNot Nothing Then
            Using ms As New System.IO.MemoryStream()
                picItemPhoto.Image.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg)
                itemPhoto = ms.ToArray()
            End Using
        End If

        ' Get text values from controls
        Dim location As String = txtLocation.Text
        Dim remarks As String = txtRemarks.Text
        Dim donorCode As String = txtDonorCode.Text
        Dim assignedTo As String = txtAssignedTo.Text
        Dim conditions As String = txtConditions.Text
        Dim supplier As String = txtSupplier.Text
        Dim serialNo As String = txtSerialNo.Text
        Dim TotalAmount As Decimal = txtTotalValue.Text
        Dim Department As String = txtDepartment.Text

        ' Now call your save method with all these parameters
        Try
            SaveAssetDetail(itemID, dateOfPurchase, categoryID, itemPhoto,
                           location, remarks, donorCode, assignedTo,
                           conditions, supplier, serialNo, TotalAmount, Department)

            MessageBox.Show("Asset saved successfully!")

            Me.Dispose()
            Me.Close()

        Catch ex As Exception
            MessageBox.Show("Error saving asset: " & ex.Message)
        End Try
    End Sub
    Private Function ImageToByteArray(ByVal image As Image) As Byte()
        Using ms As New System.IO.MemoryStream()
            image.Save(ms, image.RawFormat)
            Return ms.ToArray()
        End Using
    End Function

    Public Sub FillAssetDetailsControlsOLD(ByVal itemID As Integer)
        ' Clear all controls first
        ClearAssetDetailsControls()

        ' Declare variables to hold data outside the reader scope
        Dim dateOfPurchase As DateTime?
        Dim categoryID As Integer?
        Dim imageData As Byte() = Nothing
        Dim location As String = ""
        Dim remarks As String = ""
        Dim donorCode As String = ""
        Dim assignedTo As String = ""
        Dim conditions As String = ""
        Dim supplier As String = ""
        Dim serialNo As String = ""
        Dim totalAmount As String = ""
        Dim department As String = ""
        Dim foundID As Integer = 0


        Using connection As New OleDbConnection(GetConString)
            Dim query As String = "SELECT * FROM AssetDetails WHERE ItemID = @ItemID"

            Using command As New OleDbCommand(query, connection)
                command.Parameters.AddWithValue("@ItemID", itemID)

                Try
                    If connection.State = ConnectionState.Closed Then connection.Open()

                    ' connection.Open()
                    Using reader As OleDbDataReader = command.ExecuteReader()
                        If reader.Read() Then
                            ' Read all data into local variables first
                            If Not IsDBNull(reader("DateOfPurchase")) Then
                                dateOfPurchase = CDate(reader("DateOfPurchase"))
                            End If

                            If Not IsDBNull(reader("CategoryID")) Then
                                categoryID = CInt(reader("CategoryID"))
                            End If

                            ' Handle OLE Object (ItemPhoto)
                            If Not IsDBNull(reader("ItemPhoto")) Then
                                imageData = DirectCast(reader("ItemPhoto"), Byte())
                            End If

                            ' Read text fields
                            location = If(IsDBNull(reader("Location")), "", reader("Location").ToString())
                            remarks = If(IsDBNull(reader("Remarks")), "", reader("Remarks").ToString())
                            donorCode = If(IsDBNull(reader("DonorCode")), "", reader("DonorCode").ToString())
                            assignedTo = If(IsDBNull(reader("AssignedTo")), "", reader("AssignedTo").ToString())
                            conditions = If(IsDBNull(reader("Conditions")), "", reader("Conditions").ToString())
                            supplier = If(IsDBNull(reader("Supplier")), "", reader("Supplier").ToString())
                            serialNo = If(IsDBNull(reader("SerialNo")), "", reader("SerialNo").ToString())
                            totalAmount = If(IsDBNull(reader("TotalAmount")), "", reader("TotalAmount").ToString())
                            department = If(IsDBNull(reader("Department")), "", reader("Department").ToString())

                            foundID = CInt(reader("ID"))
                        End If
                    End Using ' Reader is disposed here, but we've saved all data we need

                    ' Now populate controls with the saved data
                    If foundID > 0 Then
                        If dateOfPurchase.HasValue Then
                            dtpDateOfPurchase.Value = dateOfPurchase.Value
                        End If

                        If categoryID.HasValue Then
                            Me.CategoryID = categoryID.Value
                            ' f.FillCombo(Me.cmbCategoryID, "Category", "ID", categoryID, "Category", "ID > 0", False, True, False)
                        End If

                        ' Handle image
                        If imageData IsNot Nothing AndAlso imageData.Length > 0 Then
                            Using ms As New System.IO.MemoryStream(imageData)
                                picItemPhoto.Image = Image.FromStream(ms)
                            End Using
                        End If

                        ' Set text fields
                        txtLocation.Text = location
                        txtRemarks.Text = remarks
                        txtDonorCode.Text = donorCode
                        txtAssignedTo.Text = assignedTo
                        txtConditions.Text = conditions
                        txtSupplier.Text = supplier
                        txtSerialNo.Text = serialNo
                        txtTotalValue.Text = totalAmount
                        txtDepartment.Text = department

                        currentAssetID = foundID
                        Me.txtItemID.Text = itemID
                    End If

                    Call FormatMe(txtTotalValue)

                Catch ex As Exception
                    MessageBox.Show("Error loading asset details: " & ex.Message)
                Finally
                    If connection.State = ConnectionState.Open Then
                        connection.Close()
                    End If
                End Try
            End Using
        End Using
    End Sub


    Public Sub FillAssetDetailsControls(ByVal itemID As Integer)
        ' Clear all controls first
        ClearAssetDetailsControls()

        ' Declare variables to hold data outside the reader scope
        Dim dateOfPurchase As DateTime?
        Dim categoryID As Integer?
        Dim imageData As Byte() = Nothing
        Dim location As String = ""
        Dim remarks As String = ""
        Dim donorCode As String = ""
        Dim assignedTo As String = ""
        Dim conditions As String = ""
        Dim supplier As String = ""
        Dim serialNo As String = ""
        Dim totalAmount As String = ""
        Dim department As String = ""
        Dim foundID As Integer = 0

        ' First validate the connection string exists
        Dim connectionString As String = GetConString()
        If String.IsNullOrEmpty(connectionString) Then
            MessageBox.Show("Database connection configuration is missing", "Configuration Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        Using connection As New OleDbConnection(connectionString)
            Dim query As String = "SELECT * FROM AssetDetails WHERE ItemID = @ItemID"

            Using command As New OleDbCommand(query, connection)
                command.Parameters.AddWithValue("@ItemID", itemID)

                Try
                    ' Safely open connection with validation
                    If connection.State <> ConnectionState.Open Then
                        connection.Open()
                    End If

                    Using reader As OleDbDataReader = command.ExecuteReader(CommandBehavior.CloseConnection)
                        If reader.Read() Then
                            ' Read all data into local variables first
                            dateOfPurchase = If(IsDBNull(reader("DateOfPurchase")), Nothing, CDate(reader("DateOfPurchase")))
                            categoryID = If(IsDBNull(reader("CategoryID")), Nothing, CInt(reader("CategoryID")))

                            ' Handle OLE Object (ItemPhoto)
                            If Not IsDBNull(reader("ItemPhoto")) Then
                                imageData = DirectCast(reader("ItemPhoto"), Byte())
                            End If

                            ' Read text fields with null checks
                            location = SafeGetString(reader, "Location")
                            remarks = SafeGetString(reader, "Remarks")
                            donorCode = SafeGetString(reader, "DonorCode")
                            assignedTo = SafeGetString(reader, "AssignedTo")
                            conditions = SafeGetString(reader, "Conditions")
                            supplier = SafeGetString(reader, "Supplier")
                            serialNo = SafeGetString(reader, "SerialNo")
                            totalAmount = SafeGetString(reader, "TotalAmount")
                            department = SafeGetString(reader, "Department")
                            foundID = CInt(reader("ID"))
                        End If
                    End Using ' Reader is disposed here

                    ' Now populate controls with the saved data
                    If foundID > 0 Then
                        ' Handle date
                        dtpDateOfPurchase.Value = If(dateOfPurchase.HasValue, dateOfPurchase.Value, DateTime.Today)

                        ' Handle category
                        If categoryID.HasValue Then
                            Me.CategoryID = categoryID.Value
                            ' f.FillCombo(Me.cmbCategoryID, "Category", "ID", categoryID, "Category", "ID > 0", False, True, False)
                        End If

                        ' Handle image
                        If imageData IsNot Nothing AndAlso imageData.Length > 0 Then
                            Using ms As New System.IO.MemoryStream(imageData)
                                picItemPhoto.Image = Image.FromStream(ms)
                            End Using
                        Else
                            picItemPhoto.Image = Nothing
                        End If

                        ' Set text fields
                        txtLocation.Text = location
                        txtRemarks.Text = remarks
                        txtDonorCode.Text = donorCode
                        txtAssignedTo.Text = assignedTo
                        txtConditions.Text = conditions
                        txtSupplier.Text = supplier
                        txtSerialNo.Text = serialNo
                        txtTotalValue.Text = totalAmount
                        txtDepartment.Text = department

                        currentAssetID = foundID
                        Me.txtItemID.Text = itemID.ToString()
                    End If

                    Call FormatMe(txtTotalValue)

                Catch ex As OleDbException
                    MessageBox.Show("Database error: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Catch ex As InvalidCastException
                    MessageBox.Show("Data conversion error: {ex.Message}", "Data Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Catch ex As Exception
                    MessageBox.Show("Unexpected error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End Using
        End Using
    End Sub

    ' Helper method for safe string retrieval
    Private Function SafeGetString(ByVal reader As OleDbDataReader, ByVal colName As String) As String
        Try
            Dim colIndex = reader.GetOrdinal(colName)
            Return If(reader.IsDBNull(colIndex), String.Empty, reader.GetString(colIndex))
        Catch
            Return String.Empty
        End Try
    End Function

    Private Sub ClearAssetDetailsControls()
        ' Clear all controls
        dtpDateOfPurchase.Value = DateTime.Now
        cmbCategoryID.SelectedIndex = -1
        picItemPhoto.Image = Nothing
        txtLocation.Clear()
        txtRemarks.Clear()
        txtDonorCode.Clear()
        txtAssignedTo.Clear()
        txtConditions.Clear()
        txtSupplier.Clear()
        txtSerialNo.Clear()
        currentAssetID = 0
        Me.txtTotalValue.Text = 0
        txtDepartment.Clear()
        Call FormatMe(txtTotalValue)

    End Sub

    Private Sub CancelBtn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CancelBtn.Click
        Me.Close()

    End Sub
End Class