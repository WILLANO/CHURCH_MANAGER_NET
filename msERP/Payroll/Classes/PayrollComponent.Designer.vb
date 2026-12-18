Partial Class PayrollComponent
    Inherits System.ComponentModel.Component

    <System.Diagnostics.DebuggerNonUserCode()> _
    Public Sub New(ByVal Container As System.ComponentModel.IContainer)
        MyClass.New()

        'Required for Windows.Forms Class Composition Designer support
        Container.Add(Me)

    End Sub

    <System.Diagnostics.DebuggerNonUserCode()> _
    Public Sub New()
        MyBase.New()

        'This call is required by the Component Designer.
        InitializeComponent()

    End Sub

    'Component overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then
            components.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

    'Required by the Component Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Component Designer
    'It can be modified using the Component Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(PayrollComponent))
        Me.dbcon = New System.Data.OleDb.OleDbConnection()
        Me.cmdGetHELB = New System.Data.OleDb.OleDbCommand()
        Me.conLicense = New System.Data.OleDb.OleDbConnection()
        Me.cmdGetSNo = New System.Data.OleDb.OleDbCommand()
        Me.cmdColumns = New System.Data.OleDb.OleDbCommand()
        Me.cmdTables = New System.Data.OleDb.OleDbCommand()
        '
        'dbcon
        '
        Me.dbcon.ConnectionString = resources.GetString("dbcon.ConnectionString")
        '
        'cmdGetHELB
        '
        Me.cmdGetHELB.Connection = Me.dbcon
        '
        'conLicense
        '
        Me.conLicense.ConnectionString = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=|DataDirectory|\AppData\Payroll.mdb;" & _
            "Persist Security Info=True"
        '
        'cmdGetSNo
        '
        Me.cmdGetSNo.CommandText = "SELECT     OwnerDetailID" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "FROM         OwnerDetail" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "WHERE     (SNomber = ?)"
        Me.cmdGetSNo.Connection = Me.conLicense
        Me.cmdGetSNo.Parameters.AddRange(New System.Data.OleDb.OleDbParameter() {New System.Data.OleDb.OleDbParameter("Param1", System.Data.OleDb.OleDbType.[Variant], 1024)})
        '
        'cmdColumns
        '
        Me.cmdColumns.CommandText = "SELECT     COLUMN_NAME, ORDINAL_POSITION, DATA_TYPE" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "FROM         INFORMATION_SCH" & _
            "EMA.COLUMNS" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "WHERE     (TABLE_NAME = ?)" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "ORDER BY ORDINAL_POSITION"
        Me.cmdColumns.Connection = Me.dbcon
        Me.cmdColumns.Parameters.AddRange(New System.Data.OleDb.OleDbParameter() {New System.Data.OleDb.OleDbParameter("Param1", System.Data.OleDb.OleDbType.[Variant], 1024)})
        '
        'cmdTables
        '
        Me.cmdTables.CommandText = "SELECT     TABLE_NAME" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "FROM         INFORMATION_SCHEMA.TABLES" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "ORDER BY TABLE_NAM" & _
            "E"
        Me.cmdTables.Connection = Me.dbcon

    End Sub
    Friend WithEvents dbcon As System.Data.OleDb.OleDbConnection
    Friend WithEvents cmdGetHELB As System.Data.OleDb.OleDbCommand
    Friend WithEvents conLicense As System.Data.OleDb.OleDbConnection
    Friend WithEvents cmdGetSNo As System.Data.OleDb.OleDbCommand
    Friend WithEvents cmdColumns As System.Data.OleDb.OleDbCommand
    Friend WithEvents cmdTables As System.Data.OleDb.OleDbCommand

End Class
