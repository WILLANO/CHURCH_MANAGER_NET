Public Class PayrollComponent

    Public TablesArray(99, 59, 59) As String
    Public t As Integer = 0
    Dim f As Integer = 0
    Dim typ As Integer = 0

    'Common Properties
    Private _oID As Integer = 0
    Private _sNo As String = ""

    Public Property oID() As Integer
        Get
            Return _oID
        End Get
        Set(ByVal value As Integer)
            _oID = value
        End Set
    End Property

    Public Property SNo() As Integer
        Get
            Return _sNo
        End Get
        Set(ByVal value As Integer)
            _sNo = value
        End Set
    End Property

    Public Sub GetSNo()


        If con.State = ConnectionState.Closed Then
            con.Open() 'Open connection
        End If
        'set the parameters
        cmdGetSNo.Connection = con

        With cmdGetSNo

            .Parameters("@SNo").Value = _sNo

        End With

        'insert the record and pick the number of rows affected
        Dim rowsAffected As Integer
        'open the connection

        rowsAffected = cmdGetSNo.ExecuteNonQuery

    End Sub

    Public Sub GetTableNames()

        'set the parameters
        'insert the record and pick the number of rows affected
        Dim dr As OleDb.OleDbDataReader


        If con.State = ConnectionState.Closed Then
            con.Open() 'Open connection
        End If
        'set the parameters
        cmdTables.Connection = con

        dr = cmdTables.ExecuteReader()
        Do While dr.Read()
            TablesArray(t, f, typ) = dr("TableName")
            Dim r As String = dr("TableName")
            t += 1
        Loop

        dr.Close()

    End Sub

    Public Sub GetColumns(ByVal tName As String, ByVal tNo As Integer)

        If con.State = ConnectionState.Closed Then
            con.Open() 'Open connection
        End If
        'set the parameters
        cmdColumns.Connection = con

        'set the parameters
        cmdColumns.Parameters("@TableName").Value = tName

        'insert the record and pick the number of rows affected
        'open the connection
        Dim dr As OleDb.OleDbDataReader
        dr = cmdColumns.ExecuteReader()
        f = 1
        typ = 1
        t = tNo
        Do While dr.Read()
            Dim r As String = tName
            Dim c As String = dr("ColumnName")
            Dim ty As String = dr("DataType")
            TablesArray(t, f, typ) = dr("ColumnName")
            TablesArray(t, f, typ - 1) = dr("DataType")
            f += 1
            typ += 1
        Loop
        dr.Close()

    End Sub

End Class
