Imports System.Data.OleDb
Imports System.Data.SqlClient

Public Class FillClass

    Dim dr As OleDbDataReader = Nothing
    Dim cmd As OleDbCommand = Nothing
    Dim sql As String = String.Empty
    'Dim con As OleDbConnection
    Dim dataSet As New DataSet("dataSet")
    Dim count As Integer = 0
    Dim mySQL As String = String.Empty

    ''' <summary>
    ''' Fills ComboBox with records from required table
    ''' </summary>
    ''' <param name="myCombo">Name of ComboBox to be filled</param>
    ''' <param name="myTable">Name of table to fill data from</param>
    ''' <param name="PKF">Name of the Primary Key Field of the table</param>
    ''' <param name="myID">Initial value of the record when supplied</param>
    ''' <param name="myFs">The fields to be listed as DispayValues; separate with commas if multiple, eg: FirstName, Surname</param>
    ''' <param name="filters">Filter parameters; separate with commas if multiple, eg: EmployeeID = 1, FirstName LIKE 'Mambo'</param>
    ''' <param name="Add">Add new record options: True = Add; False = Do not Add; Default = Add</param>
    ''' <remarks></remarks>
    Public Sub FillCombo(ByVal myCombo As Windows.Forms.ComboBox, _
                         ByVal myTable As String, _
                         ByVal PKF As String, _
                         ByVal myID As Integer, _
                         ByVal myFs As String, _
                         Optional ByVal filters As String = "", _
                         Optional ByVal Add As Boolean = True, _
                         Optional ByVal Multiple As Boolean = False, _
                         Optional ByVal ShowTableName As Boolean = True, _
                         Optional ByVal myTableName As String = ""
                         )

        Dim myF() As String = Nothing
        Dim Fields As String = String.Empty
        If myFs.Contains(",") Then
            myF = myFs.Split(",")
            myFs = String.Empty
            For Each st As String In myF
                If Fields = "" Then Fields &= "[" & st.Trim & "]" Else Fields &= ", [" & st.Trim & "]"
            Next
        Else
            Fields = "[" & myFs & "]"
        End If

        Dim Ft() As String = Nothing
        If filters.Trim.Length > 0 Then
            If filters.Contains(",") Then
                Ft = filters.Split(",")
                filters = String.Empty
                For Each st As String In Ft
                    If filters = "" Then filters = "(" & st & ")" Else filters &= " AND (" & st & ")"
                Next
            Else
                filters = "(" & filters & ")"
            End If
        End If

        If filters.Trim.Length > 0 Then
            sql = "SELECT [" & PKF & "], " & Fields & " FROM [" & myTable & "]" & " WHERE " & filters
        Else
            sql = "SELECT [" & PKF & "], " & Fields & " FROM [" & myTable & "]"
        End If

        ' con = New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=|DataDirectory|\AppData\Mchaguzi.accdb;Persist Security Info=True")

        Dim item As ListItem2 'this is a class file
        If Not Multiple Then count = 0
        Dim selIndex As Integer = -1

        Try

            'Connect to the database
            If con.State = ConnectionState.Closed Then con.Open()

            Using cmd As New OleDbCommand(sql, con)

                dr = cmd.ExecuteReader

                If Not Multiple Then myCombo.Items.Clear()
                myCombo.BeginUpdate()

                Do While dr.Read

                    Dim ID As Integer = 0
                    Dim F As String = String.Empty
                    'If Not IsDBNull(dr(PKF)) Then ID = dr(PKF)
                    ID = dr(PKF)

                    If Not myF Is Nothing Then
                        For Each st As String In myF
                            If Not IsDBNull(dr(st.Trim)) Then
                                If F = "" Then F = dr(st.Trim) Else F &= " " & dr(st.Trim)
                            End If
                        Next
                    Else
                        F = dr(myFs.Trim)
                    End If

                    ' Add item to combobox
                    item = New ListItem2(F, ID, myTable)

                    If Multiple Then
                        If ShowTableName Then
                            If myTableName.Trim.Length > 0 Then
                                item = New ListItem2(F, ID, myTableName)
                            Else
                                item = New ListItem2(F, ID, myTable)
                            End If
                        Else
                            item = New ListItem2(F, ID)
                        End If
                    Else
                        item = New ListItem2(F, ID)
                    End If

                    myCombo.Items.Add(item)

                    If myID > 0 Then If myID = ID Then selIndex = count

                    count += 1

                Loop

                If Add Then myCombo.Items.Add("- Add New Member -")

                myCombo.EndUpdate()

                If myCombo.SelectedIndex = -1 Then
                    If selIndex > -1 Then myCombo.SelectedIndex = selIndex Else myCombo.Text = "- Select Record -"
                End If

            End Using

        Catch ex As Exception

            If con.State = ConnectionState.Open Then con.Close()
            Media.SystemSounds.Asterisk.Play()
            'MainMDI.StatusLabel.Text = myCombo.Name & " : " & ex.Message
            MsgBox(ex.Message, MsgBoxStyle.Critical, myCombo.Name & " Fill Error")

        Finally

            If Not dr Is Nothing Then dr.Close()
            'MainMDI.ReminderListBox.Items.Add(selIndex & " " & myCombo.Name)

        End Try

    End Sub
    Public Sub FillDGVComboNews(ByVal combo As DataGridViewComboBoxColumn, ByVal myTable As String, _
                          ByVal PKF As String, ByVal myID As Integer, ByVal myFs As String, _
                          Optional ByVal filters As String = "", Optional ByVal SelectItem As Boolean = False, _
                          Optional ByVal AddNew As Boolean = False, Optional ByVal OrderBy As String = "",
                          Optional ByVal Distinct As Boolean = False)

        Dim fDataSet As New DataSet("DataSet")
        Dim tTable As New DataTable(myTable)
        Dim tRow As DataRow = Nothing
        'tTable = New DataTable("Table")
        Dim tPKF As New DataColumn(PKF, Type.GetType("System.Int32"))
        Dim tField As New DataColumn("Field", Type.GetType("System.String"))
        tTable.Columns.Add(tPKF)
        tTable.Columns.Add(tField)
        If Not fDataSet.Tables.Contains(myTable) Then
            fDataSet.Tables.Add(tTable)

            tPKF.AutoIncrement = True

            ' Set primary key column so we will be able to reduce tables list once they are used for rename
            Dim keyColumn(0) As DataColumn 'one key/index column
            keyColumn(0) = tPKF
            tTable.PrimaryKey = keyColumn

            If SelectItem Then
                'add rows since associating dataset to combo automatically picks first row
                tRow = tTable.NewRow()
                tRow(PKF) = 0
                tRow(tField) = "-Select Table-"
                tTable.Rows.Add(tRow)
            End If
        End If

        'cn = New OleDbConnection(GetConString)

        Dim myF() As String = Nothing
        Dim Fields As String = String.Empty
        If myFs.Contains(",") Then
            myF = myFs.Split(",")
            myFs = String.Empty
            For Each st As String In myF
                If Fields = "" Then Fields &= "[" & st.Trim & "]" Else Fields &= ", [" & st.Trim & "]"
            Next
        Else
            Fields = "[" & myFs & "]"
        End If

        'mySQL = "SELECT [" & PKF & "], " & Fields & " FROM [" & myTable & "]"
        Dim Ft() As String = Nothing
        If filters.Trim.Length > 0 Then
            'If filters.Contains("IN") Then
            '    Ft = filters.Split(")")
            '    For Each s As String In Ft
            '        If s <> "" Then s = filters.Substring(0, filters.IndexOf(")")) & ")"
            '    Next
            '    'filters = filters.Replace(st, "")

            'Else

            'End If
            If filters.Contains(",") Then
                Ft = filters.Split(",")
                filters = String.Empty
                For Each st As String In Ft
                    If filters = "" Then filters = "(" & st & ")" Else filters &= " AND (" & st & ")"
                Next
            Else
                filters = "(" & filters & ")"
            End If
        End If

        If Distinct Then mySQL = "SELECT DISTINCT " Else mySQL = "SELECT "

        If filters.Trim.Length > 0 Then
            mySQL &= "[" & PKF & "], " & Fields & " FROM [" & myTable & "] WHERE " & filters
        Else
            mySQL &= "[" & PKF & "], " & Fields & " FROM [" & myTable & "]"
        End If

        If OrderBy <> "" Then
            Dim orderedby As String = String.Empty
            If OrderBy.Contains(",") Then
                For Each order As String In OrderBy.Split(",")
                    If order.Trim.Contains(" ") Then
                        Dim orders() As String = order.Split(" ")
                        For o As Integer = 0 To orders.Length - 1
                            If Not orders(0).Trim.Contains("[") Then orders(0) = "[" & orders(0).Trim & "] " & orders(1).Trim
                            If orderedby = "" Then orderedby = orders(0) Else orderedby &= orders(0)
                            Continue For
                        Next
                    Else
                        If order.Trim.Contains("[") Then order = "[" & order.Trim & "]"
                        If orderedby = "" Then orderedby = order Else orderedby &= order
                    End If
                Next
            Else
                If orderedby = "" Then orderedby = "[" & OrderBy.Trim & "]" Else orderedby &= "[" & OrderBy.Trim & "]"
            End If
            mySQL &= " ORDER BY " & orderedby
        End If

        Dim cmd As Object = Nothing
        Dim dr As Object = Nothing
        Dim odr As Object = Nothing
        'Dim NewCon As New SqlConnection(GetConString)
        'If NewCon.State = ConnectionState.Closed Then NewCon.Open()
        Try

            'select the database type here...
            If ACCDB Then
                con = New OleDbConnection(GetConString)
                cmd = New OleDbCommand(mySQL, con)
                If con.State = ConnectionState.Closed Then con.Open()
                dr = CType(odr, OleDbDataReader) 'type conversion, however it is still not invoking intellisense...
            ElseIf SQLDB Then
                SQLCon = New SqlConnection(GetConString)
                cmd = New SqlCommand(mySQL, SQLCon)
                If SQLCon.State = ConnectionState.Closed Then SQLCon.Open()
                dr = CType(odr, SqlDataReader)
            End If

            Dim r As Integer = 0
            'Me.dgvDrCrID.Items.Add(New ListItem("Select", 0))
            dr = cmd.executereader()
            Do While dr.Read()
                Dim mF As String = String.Empty
                If myF IsNot Nothing Then
                    For i As Integer = 1 To myF.Length
                        If Not IsDBNull(dr(i)) Then If mF = "" Then mF = dr(i) Else mF &= " " & dr(i)
                    Next
                Else
                    If Not IsDBNull(dr(myFs)) Then mF = dr(myFs) Else mF = ""
                End If
                tRow = tTable.NewRow()
                tRow(tPKF) = dr(PKF)
                tRow(tField) = mF
                tTable.Rows.Add(tRow)
                'If Not IsDBNull(dr(myField)) Then Me.dgvDrCrID.Items.Add(New ListItem(dr(myField), dr(myPF)))
            Loop
            'If myID > 0 Then Me.JournalDGV(Me.dgvDrCrID.DisplayIndex, r).Value = myID

            If AddNew Then

                tRow = tTable.NewRow()
                tRow(tPKF) = -1
                tRow(tField) = "Add New..."
                tTable.Rows.Add(tRow)

            End If

            ' Accept changes.
            fDataSet.AcceptChanges()

            combo.DataSource = fDataSet.Tables(myTable)
            'DisplayMember comes before value member
            combo.DisplayMember = "Field"
            combo.ValueMember = PKF

            'close depending on the database type
            If ACCDB Then
                If con.State = ConnectionState.Open Then con.Close()
            ElseIf SQLDB Then
                If SQLCon.State = ConnectionState.Open Then SQLCon.Close()
            End If

        Catch ex As Exception

            'close depending on the database type
            If ACCDB Then
                If con.State = ConnectionState.Open Then con.Close()
            ElseIf SQLDB Then
                If SQLCon.State = ConnectionState.Open Then SQLCon.Close()
            End If

            Call ShowErrorForm(Nothing, "Fill Combo: " & myTable & " " & vbCr & ex.Message)

        Finally

            If ACCDB Then
                If con.State = ConnectionState.Open Then con.Close()
            ElseIf SQLDB Then
                If SQLCon.State = ConnectionState.Open Then SQLCon.Close()
            End If

        End Try
        '' Change two row values.
        'table.Rows(0)("Item") = 50
        'table.Rows(1)("Item") = 111

        '' Add one row.
        'row = table.NewRow()
        'row("Item") = 74
        'table.Rows.Add(row)

    End Sub
    Public Function SelectedID(ByVal myCombo As Windows.Forms.ComboBox) As Integer

        If myCombo.SelectedIndex = -1 Then
            Return -1 ' no item exist!
        Else
            Return CType(CType(myCombo.SelectedItem, ListItem2).Value, Integer)
        End If

    End Function

    Public Function SelectedTable(ByVal myCombo As Windows.Forms.ComboBox) As String

        Return myCombo.Text.Substring(myCombo.Text.IndexOf("(") + 1, myCombo.Text.IndexOf(")") - 1 - myCombo.Text.IndexOf("("))

    End Function

    'Public Sub FillGridView(ByVal myGrid As DataGridView, _
    '                     ByVal myTable As String, _
    '                     ByVal myFs As String)

    '    Dim myF() As String = Nothing
    '    Dim Fields As String = String.Empty
    '    If myFs.Contains(",") Then
    '        myF = myFs.Split(",")
    '        For Each st As String In myF
    '            If Fields = "" Then Fields &= "[" & st.Trim & "]" Else Fields &= ", [" & st.Trim & "]"
    '        Next
    '    Else
    '        Fields = "[" & myFs & "]"
    '    End If

    '    'Connect to the database
    '    sql = "SELECT " & Fields & " FROM [" & myTable & "]"

    '    ' cn = New OleDbConnection(GetConString)

    '    Try

    '        If con.State = ConnectionState.Closed Then con.Open()

    '        Using cmd As New OleDbCommand(sql, con)

    '            dr = cmd.ExecuteReader
    '            Dim cols As Integer = dr.FieldCount  'add one for serial number
    '            Dim d As Integer = 1

    '            myGrid.Rows.Clear()

    '            Dim r As Integer = 0
    '            Do While dr.Read

    '                myGrid.Rows.Add()

    '                For c As Integer = 0 To cols - 1 'subtract for LastUpdated, add 1 for SNo
    '                    Dim F As String = String.Empty
    '                    If Not myF Is Nothing Then
    '                        F = myF(c).Trim()
    '                    Else
    '                        F = myFs
    '                    End If
    '                    If r = 0 Then

    '                        Dim typ As String = dr.GetFieldType(c).Name

    '                        'Add Serial No Column
    '                        If c = 0 Then
    '                            Dim dgvSNo As New DataGridViewTextBoxColumn
    '                            dgvSNo.HeaderText = "SNo"
    '                            dgvSNo.Width = 30
    '                            myGrid.Columns.Insert(1, dgvSNo)
    '                        End If

    '                        'Add Calendar Column if date edit is true
    '                        If typ = "DateTime" And F <> "LastUpdated" Then

    '                            'add column dynamically, taking the properties of the date calendar class
    '                            Dim dgvDate As New GridCalendarClass.CalendarColumn()
    '                            dgvDate.Name = F 'add name so it can be used to get the tag for identification of column index
    '                            dgvDate.Tag = c + 1
    '                            dgvDate.HeaderText = F
    '                            dgvDate.Width = 85
    '                            myGrid.Columns.Insert(c + 1, dgvDate)

    '                            'd += 1

    '                        End If

    '                    End If

    '                    myGrid(1, r).Value = r + 1
    '                    If c > 0 Then
    '                        If Not IsDBNull(dr(F)) Then myGrid(c + d, r).Value = dr(F) Else myGrid(c + d, r).Value = ""
    '                    Else
    '                        If Not IsDBNull(dr(F)) Then myGrid(c, r).Value = dr(F) Else myGrid(c, r).Value = ""
    '                    End If

    '                Next

    '                r += 1
    '            Loop

    '        End Using

    '    Catch ex As Exception

    '        If con.State = ConnectionState.Open Then con.Close()
    '        Media.SystemSounds.Asterisk.Play()
    '        MainMDI.StatusLabel.Text = myGrid.Name & " NOT filled : " & ex.Message

    '    Finally

    '        If Not dr Is Nothing Then dr.Close()

    '    End Try

    'End Sub


    ''' <summary>
    ''' Populates the DataGridViewComboBoxColumn dynamically
    ''' </summary>
    ''' <param name="combo">Name of the DataGridViewComboBoxColumn</param>
    ''' <param name="myTable">Name of Table to get data from</param>
    ''' <param name="myFs">Name of DisplayName field(s); separate with commas if several fields</param>
    ''' <param name="PKF">Name of DataMember field</param>
    ''' <remarks></remarks>
    Public Sub FillDGVCombo(ByVal combo As DataGridViewComboBoxColumn, ByVal myTable As String, _
                              ByVal PKF As String, ByVal myID As Integer, ByVal myFs As String)

        Dim table As New DataTable(myTable)
        Dim PF As New DataColumn(PKF, Type.GetType("System.Int32"))
        'idColumn.AutoIncrement = True
        Dim Field As New DataColumn("Values", Type.GetType("System.String"))

        ' Add columns to table, and table to DataSet.   
        table.Columns.Add(PF)
        table.Columns.Add(Field)
        dataSet.Tables.Add(table)

        'cn = New OleDbConnection(GetConString)

        Dim myF() As String = Nothing
        Dim Fields As String = String.Empty
        If myFs.Contains(",") Then
            myF = myFs.Split(",")
            myFs = String.Empty
            For Each st As String In myF
                If Fields = "" Then Fields &= "[" & st.Trim & "]" Else Fields &= ", [" & st.Trim & "]"
            Next
        Else
            Fields = "[" & myFs & "]"
        End If

        sql = "SELECT [" & PKF & "], " & Fields & " FROM [" & myTable & "]"

        Dim dr As OleDbDataReader = Nothing
        Dim cmd As New OleDbCommand

        Try

            If con.State = ConnectionState.Closed Then con.Open()
            cmd.CommandText = sql
            cmd.Connection = con
            dr = cmd.ExecuteReader()

            Dim r As Integer = 0

            ' Add  rows.
            Dim row As DataRow = Nothing
            row = table.NewRow()
            row(PF) = 0
            'row(Field) = "-Select-"
            table.Rows.Add(row)

            'Me.dgvDrCrID.Items.Add(New ListItem("Select", 0))
            Do While dr.Read()
                Dim mF As String = String.Empty
                For i As Integer = 1 To myF.Length
                    If Not IsDBNull(dr(i)) Then If mF = "" Then mF = dr(i) Else mF &= " " & dr(i)
                Next
                row = table.NewRow()
                row(PF) = dr(PKF)
                row(Field) = mF
                table.Rows.Add(row)
                'If Not IsDBNull(dr(myField)) Then Me.dgvDrCrID.Items.Add(New ListItem(dr(myField), dr(myPF)))
            Loop
            'If myID > 0 Then Me.JournalDGV(Me.dgvDrCrID.DisplayIndex, r).Value = myID

            row = table.NewRow()
            row(PF) = -1
            row(Field) = "Add New..."
            table.Rows.Add(row)

            ' Accept changes.
            dataSet.AcceptChanges()

            combo.DataSource = dataSet.Tables(myTable)
            'DisplayMember comes before value member
            combo.DisplayMember = "Values"
            combo.ValueMember = PKF

        Catch ex As Exception

            If con.State = ConnectionState.Open Then con.Close()
            MessageBox.Show("Error : " & ex.Message, "Error reading DataSource", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)

        Finally

            cmd = Nothing
            dr.Dispose()

        End Try

        '' Change two row values.
        'table.Rows(0)("Item") = 50
        'table.Rows(1)("Item") = 111

        '' Add one row.
        'row = table.NewRow()
        'row("Item") = 74
        'table.Rows.Add(row)

    End Sub

    Public Sub FillGridView(ByVal TableName As String, _
                            ByVal GridName As DataGridView, _
                            ByVal Fields As Array, _
                            Optional ByVal Filter1 As String = "", _
                            Optional ByVal Filter2 As String = "", _
                            Optional ByVal Filter3 As String = "", _
                            Optional ByVal Title As Boolean = False
                            )

        Dim sql As String = String.Empty
        For Each s As String In Fields
            If sql = "" Then sql = s Else sql &= ", " & s
        Next
        sql = "SELECT " & sql & " FROM " & TableName
        If Filter1.Trim.Length > 0 Then
            sql &= " WHERE (" & Filter1 & ")"
            If Filter2.Trim.Length > 0 Then
                sql &= " AND (" & Filter2 & ")"
                If Filter3.Trim.Length > 0 Then sql &= " AND (" & Filter3 & ")"
            End If
        End If

        Dim dr As OleDbDataReader = Nothing
        Dim con As New OleDbConnection(GetConString)
        Dim cmd As New OleDbCommand(sql, con)
        Try

            If con.State = ConnectionState.Closed Then con.Open()
            dr = cmd.ExecuteReader

            GridName.Rows.Clear()
            Dim r As Integer = 0
            Do While dr.Read
                GridName.Rows.Add()

                GridName(0, r).Value = r + 1
                For c As Integer = 0 To Fields.Length - 1
                    If Title Then
                        If r = 0 Then If c > 0 Then GridName.Columns(c + 1).HeaderText = FormatLabel(Fields(c))
                    End If
                    If Not IsDBNull(dr(Fields(c))) Then GridName(c + 1, r).Value = dr(Fields(c))
                Next
                r += 1

            Loop

        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            'If con.State = ConnectionState.Open Then con.Close()
        End Try

    End Sub



End Class
