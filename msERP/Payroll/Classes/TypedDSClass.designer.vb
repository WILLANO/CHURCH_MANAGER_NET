Partial Class TypedDSClass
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(TypedDSClass))
        Me.cmdCheckHELB = New System.Data.OleDb.OleDbCommand()
        Me.MyCon = New System.Data.OleDb.OleDbConnection()
        Me.cmdDelAllCarsEmpID = New System.Data.OleDb.OleDbCommand()
        Me.cmdSelectAnnDetByEmpID = New System.Data.OleDb.OleDbCommand()
        Me.cmdDismissAllAnnDet = New System.Data.OleDb.OleDbCommand()
        Me.cmdSelectAnnDetByEmpYrMoID = New System.Data.OleDb.OleDbCommand()
        Me.cmdDelAllUsersEmpID = New System.Data.OleDb.OleDbCommand()
        Me.cmdLogin = New System.Data.OleDb.OleDbCommand()
        Me.cmdInsertAnnDet = New System.Data.OleDb.OleDbCommand()
        Me.cmdDelAnnDetSByEmpID = New System.Data.OleDb.OleDbCommand()
        Me.cmdDismissAnnDetByEmpID = New System.Data.OleDb.OleDbCommand()
        Me.cmdSelectAnnDetByID = New System.Data.OleDb.OleDbCommand()
        Me.cmdSelectSlipByYrIDMonID = New System.Data.OleDb.OleDbCommand()
        Me.cmdTesting = New System.Data.OleDb.OleDbCommand()
        Me.cmdUpdateAdvance = New System.Data.OleDb.OleDbCommand()
        Me.cmdCreateLoan = New System.Data.OleDb.OleDbCommand()
        Me.cmdAvd = New System.Data.OleDb.OleDbCommand()
        Me.OleDbCommand1 = New System.Data.OleDb.OleDbCommand()
        Me.OleDbCommand2 = New System.Data.OleDb.OleDbCommand()
        '
        'cmdCheckHELB
        '
        Me.cmdCheckHELB.CommandText = "SELECT     Surname, EmployeeID" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "FROM         Employee" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "WHERE     (EmployeeID = ?)" & _
            " AND (HELBBeneficiary = - 1)"
        Me.cmdCheckHELB.Connection = Me.MyCon
        Me.cmdCheckHELB.Parameters.AddRange(New System.Data.OleDb.OleDbParameter() {New System.Data.OleDb.OleDbParameter("EmployeeID", System.Data.OleDb.OleDbType.[Integer], 0, "EmployeeID")})
        '
        'MyCon
        '
        Me.MyCon.ConnectionString = resources.GetString("MyCon.ConnectionString")
        '
        'cmdDelAllCarsEmpID
        '
        Me.cmdDelAllCarsEmpID.CommandText = "DELETE FROM EmpCar" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "WHERE     (EmployeeID = ?)"
        Me.cmdDelAllCarsEmpID.Connection = Me.MyCon
        Me.cmdDelAllCarsEmpID.Parameters.AddRange(New System.Data.OleDb.OleDbParameter() {New System.Data.OleDb.OleDbParameter("EmployeeID", System.Data.OleDb.OleDbType.[Integer], 0, System.Data.ParameterDirection.Input, False, CType(0, Byte), CType(0, Byte), "EmployeeID", System.Data.DataRowVersion.Original, Nothing)})
        '
        'cmdSelectAnnDetByEmpID
        '
        Me.cmdSelectAnnDetByEmpID.CommandText = "SELECT     AnnDetailID, AnnID, EmployeeID, Description, AnnDate, Applied, YearID," & _
            " MonthID, LastUpdated" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "FROM         AnnDetails" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "WHERE     (EmployeeID = ?) AND (" & _
            "Applied = ?)"
        Me.cmdSelectAnnDetByEmpID.Connection = Me.MyCon
        Me.cmdSelectAnnDetByEmpID.Parameters.AddRange(New System.Data.OleDb.OleDbParameter() {New System.Data.OleDb.OleDbParameter("EmployeeID", System.Data.OleDb.OleDbType.[Integer], 0, "EmployeeID"), New System.Data.OleDb.OleDbParameter("Applied", System.Data.OleDb.OleDbType.SmallInt, 0, "Applied")})
        '
        'cmdDismissAllAnnDet
        '
        Me.cmdDismissAllAnnDet.CommandText = "UPDATE    AnnDetails" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "SET              AnnID = ?, EmployeeID = ?, Description = ?" & _
            ", AnnDate = ?, Applied = ?, YearID = ?, MonthID = ?, LastUpdated = ?" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "WHERE     " & _
            "(EmployeeID = ?)"
        Me.cmdDismissAllAnnDet.Connection = Me.MyCon
        Me.cmdDismissAllAnnDet.Parameters.AddRange(New System.Data.OleDb.OleDbParameter() {New System.Data.OleDb.OleDbParameter("AnnID", System.Data.OleDb.OleDbType.[Integer], 0, "AnnID"), New System.Data.OleDb.OleDbParameter("EmployeeID", System.Data.OleDb.OleDbType.[Integer], 0, "EmployeeID"), New System.Data.OleDb.OleDbParameter("Description", System.Data.OleDb.OleDbType.WChar, 1024, "Description"), New System.Data.OleDb.OleDbParameter("AnnDate", System.Data.OleDb.OleDbType.[Date], 0, "AnnDate"), New System.Data.OleDb.OleDbParameter("Applied", System.Data.OleDb.OleDbType.SmallInt, 0, "Applied"), New System.Data.OleDb.OleDbParameter("YearID", System.Data.OleDb.OleDbType.[Integer], 0, "YearID"), New System.Data.OleDb.OleDbParameter("MonthID", System.Data.OleDb.OleDbType.[Integer], 0, "MonthID"), New System.Data.OleDb.OleDbParameter("LastUpdated", System.Data.OleDb.OleDbType.[Date], 0, "LastUpdated"), New System.Data.OleDb.OleDbParameter("Original_EmployeeID", System.Data.OleDb.OleDbType.[Integer], 0, System.Data.ParameterDirection.Input, False, CType(0, Byte), CType(0, Byte), "EmployeeID", System.Data.DataRowVersion.Original, Nothing)})
        '
        'cmdSelectAnnDetByEmpYrMoID
        '
        Me.cmdSelectAnnDetByEmpYrMoID.CommandText = "SELECT     SlipID, EmployeeID, YearID, MonthID, LastUpdated" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "FROM         Payslip" & _
            "Items" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "WHERE     (EmployeeID = ?) AND (YearID = ?) AND (MonthID = ?)"
        Me.cmdSelectAnnDetByEmpYrMoID.Connection = Me.MyCon
        Me.cmdSelectAnnDetByEmpYrMoID.Parameters.AddRange(New System.Data.OleDb.OleDbParameter() {New System.Data.OleDb.OleDbParameter("EmployeeID", System.Data.OleDb.OleDbType.[Integer], 0, "EmployeeID"), New System.Data.OleDb.OleDbParameter("YearID", System.Data.OleDb.OleDbType.[Integer], 0, "YearID"), New System.Data.OleDb.OleDbParameter("MonthID", System.Data.OleDb.OleDbType.[Integer], 0, "MonthID")})
        '
        'cmdDelAllUsersEmpID
        '
        Me.cmdDelAllUsersEmpID.CommandText = "DELETE FROM Users" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "WHERE     (EmployeeID = ?)"
        Me.cmdDelAllUsersEmpID.Connection = Me.MyCon
        Me.cmdDelAllUsersEmpID.Parameters.AddRange(New System.Data.OleDb.OleDbParameter() {New System.Data.OleDb.OleDbParameter("EmployeeID", System.Data.OleDb.OleDbType.[Integer], 0, System.Data.ParameterDirection.Input, False, CType(0, Byte), CType(0, Byte), "EmployeeID", System.Data.DataRowVersion.Original, Nothing)})
        '
        'cmdLogin
        '
        Me.cmdLogin.CommandText = resources.GetString("cmdLogin.CommandText")
        Me.cmdLogin.Connection = Me.MyCon
        Me.cmdLogin.Parameters.AddRange(New System.Data.OleDb.OleDbParameter() {New System.Data.OleDb.OleDbParameter("UserName", System.Data.OleDb.OleDbType.[Variant], 1024, "UserName"), New System.Data.OleDb.OleDbParameter("Password", System.Data.OleDb.OleDbType.WChar, 1024, "Password")})
        '
        'cmdInsertAnnDet
        '
        Me.cmdInsertAnnDet.CommandText = "INSERT INTO AnnDetails" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "                      (AnnID, EmployeeID, Description, An" & _
            "nDate, Applied, YearID, MonthID, LastUpdated)" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "VALUES     (?, ?, ?, ?, ?, ?, ?, " & _
            "?)"
        Me.cmdInsertAnnDet.Connection = Me.MyCon
        Me.cmdInsertAnnDet.Parameters.AddRange(New System.Data.OleDb.OleDbParameter() {New System.Data.OleDb.OleDbParameter("AnnID", System.Data.OleDb.OleDbType.[Integer], 0, "AnnID"), New System.Data.OleDb.OleDbParameter("EmployeeID", System.Data.OleDb.OleDbType.[Integer], 0, "EmployeeID"), New System.Data.OleDb.OleDbParameter("Description", System.Data.OleDb.OleDbType.WChar, 1024, "Description"), New System.Data.OleDb.OleDbParameter("AnnDate", System.Data.OleDb.OleDbType.[Date], 0, "AnnDate"), New System.Data.OleDb.OleDbParameter("Applied", System.Data.OleDb.OleDbType.SmallInt, 0, "Applied"), New System.Data.OleDb.OleDbParameter("YearID", System.Data.OleDb.OleDbType.[Integer], 0, "YearID"), New System.Data.OleDb.OleDbParameter("MonthID", System.Data.OleDb.OleDbType.[Integer], 0, "MonthID"), New System.Data.OleDb.OleDbParameter("LastUpdated", System.Data.OleDb.OleDbType.[Date], 0, "LastUpdated")})
        '
        'cmdDelAnnDetSByEmpID
        '
        Me.cmdDelAnnDetSByEmpID.CommandText = "DELETE FROM AnnDetails" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "WHERE     (EmployeeID = ?)"
        Me.cmdDelAnnDetSByEmpID.Connection = Me.MyCon
        Me.cmdDelAnnDetSByEmpID.Parameters.AddRange(New System.Data.OleDb.OleDbParameter() {New System.Data.OleDb.OleDbParameter("EmployeeID", System.Data.OleDb.OleDbType.[Integer], 0, System.Data.ParameterDirection.Input, False, CType(0, Byte), CType(0, Byte), "EmployeeID", System.Data.DataRowVersion.Original, Nothing)})
        '
        'cmdDismissAnnDetByEmpID
        '
        Me.cmdDismissAnnDetByEmpID.CommandText = "UPDATE    AnnDetails" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "SET              AnnID = ?, EmployeeID = ?, Description = ?" & _
            ", AnnDate = ?, Applied = ?, YearID = ?, MonthID = ?, LastUpdated = ?" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "WHERE     " & _
            "(AnnDetailID = ?)"
        Me.cmdDismissAnnDetByEmpID.Connection = Me.MyCon
        Me.cmdDismissAnnDetByEmpID.Parameters.AddRange(New System.Data.OleDb.OleDbParameter() {New System.Data.OleDb.OleDbParameter("AnnID", System.Data.OleDb.OleDbType.[Integer], 0, "AnnID"), New System.Data.OleDb.OleDbParameter("EmployeeID", System.Data.OleDb.OleDbType.[Integer], 0, "EmployeeID"), New System.Data.OleDb.OleDbParameter("Description", System.Data.OleDb.OleDbType.WChar, 1024, "Description"), New System.Data.OleDb.OleDbParameter("AnnDate", System.Data.OleDb.OleDbType.[Date], 0, "AnnDate"), New System.Data.OleDb.OleDbParameter("Applied", System.Data.OleDb.OleDbType.SmallInt, 0, "Applied"), New System.Data.OleDb.OleDbParameter("YearID", System.Data.OleDb.OleDbType.[Integer], 0, "YearID"), New System.Data.OleDb.OleDbParameter("MonthID", System.Data.OleDb.OleDbType.[Integer], 0, "MonthID"), New System.Data.OleDb.OleDbParameter("LastUpdated", System.Data.OleDb.OleDbType.[Date], 0, "LastUpdated"), New System.Data.OleDb.OleDbParameter("Original_AnnDetailID", System.Data.OleDb.OleDbType.[Integer], 0, System.Data.ParameterDirection.Input, False, CType(0, Byte), CType(0, Byte), "AnnDetailID", System.Data.DataRowVersion.Original, Nothing)})
        '
        'cmdSelectAnnDetByID
        '
        Me.cmdSelectAnnDetByID.CommandText = "SELECT     AnnDetailID, AnnID, EmployeeID, Description, AnnDate, Applied, YearID," & _
            " MonthID, LastUpdated" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "FROM         AnnDetails" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "WHERE     (AnnDetailID = ?)"
        Me.cmdSelectAnnDetByID.Connection = Me.MyCon
        Me.cmdSelectAnnDetByID.Parameters.AddRange(New System.Data.OleDb.OleDbParameter() {New System.Data.OleDb.OleDbParameter("AnnDetailID", System.Data.OleDb.OleDbType.[Integer], 0, "AnnDetailID")})
        '
        'cmdSelectSlipByYrIDMonID
        '
        Me.cmdSelectSlipByYrIDMonID.CommandText = "SELECT     EmployeeID, YearID, MonthID, SlipID" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "FROM         PayslipItems" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "WHERE " & _
            "    (EmployeeID = ?) AND (YearID = ?) AND (MonthID = ?)"
        Me.cmdSelectSlipByYrIDMonID.Connection = Me.MyCon
        Me.cmdSelectSlipByYrIDMonID.Parameters.AddRange(New System.Data.OleDb.OleDbParameter() {New System.Data.OleDb.OleDbParameter("EmployeeID", System.Data.OleDb.OleDbType.[Integer], 0, "EmployeeID"), New System.Data.OleDb.OleDbParameter("YearID", System.Data.OleDb.OleDbType.[Integer], 0, "YearID"), New System.Data.OleDb.OleDbParameter("MonthID", System.Data.OleDb.OleDbType.[Integer], 0, "MonthID")})
        '
        'cmdTesting
        '
        Me.cmdTesting.CommandText = "SELECT     AdvID, EmployeeID, Amount, Description, DateTaken, AmtRecovered, DateR" & _
            "ecovered, Balance, Cleared, DateCleared, LastUpdated" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "FROM         Advances"
        Me.cmdTesting.Connection = Me.MyCon
        '
        'cmdUpdateAdvance
        '
        Me.cmdUpdateAdvance.CommandText = "UPDATE    Advances" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "SET              AmtRecovered = ?, DateRecovered = ?, Balance" & _
            " = ?, Cleared = ?, DateCleared = ?, LastUpdated = ?" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "WHERE     (AdvID = ?)"
        Me.cmdUpdateAdvance.Connection = Me.MyCon
        Me.cmdUpdateAdvance.Parameters.AddRange(New System.Data.OleDb.OleDbParameter() {New System.Data.OleDb.OleDbParameter("AmtRecovered", System.Data.OleDb.OleDbType.Numeric, 0, System.Data.ParameterDirection.Input, False, CType(18, Byte), CType(2, Byte), "AmtRecovered", System.Data.DataRowVersion.Current, Nothing), New System.Data.OleDb.OleDbParameter("DateRecovered", System.Data.OleDb.OleDbType.[Date], 0, "DateRecovered"), New System.Data.OleDb.OleDbParameter("Balance", System.Data.OleDb.OleDbType.Numeric, 0, System.Data.ParameterDirection.Input, False, CType(18, Byte), CType(2, Byte), "Balance", System.Data.DataRowVersion.Current, Nothing), New System.Data.OleDb.OleDbParameter("Cleared", System.Data.OleDb.OleDbType.[Boolean], 2, "Cleared"), New System.Data.OleDb.OleDbParameter("DateCleared", System.Data.OleDb.OleDbType.[Date], 0, "DateCleared"), New System.Data.OleDb.OleDbParameter("LastUpdated", System.Data.OleDb.OleDbType.[Date], 0, "LastUpdated"), New System.Data.OleDb.OleDbParameter("Original_AdvID", System.Data.OleDb.OleDbType.[Integer], 0, System.Data.ParameterDirection.Input, False, CType(0, Byte), CType(0, Byte), "AdvID", System.Data.DataRowVersion.Original, Nothing)})
        '
        'cmdCreateLoan
        '
        Me.cmdCreateLoan.CommandText = "INSERT INTO EmpLoan" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "                      (EmployeeID, Employer, ChequeName, Bal" & _
            ", Repaypm, IntRate, StartDate, EndDate, LastUpdated)" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "VALUES     (?, ?, ?, ?, ?," & _
            " ?, ?, ?, ?)"
        Me.cmdCreateLoan.Connection = Me.MyCon
        Me.cmdCreateLoan.Parameters.AddRange(New System.Data.OleDb.OleDbParameter() {New System.Data.OleDb.OleDbParameter("EmployeeID", System.Data.OleDb.OleDbType.[Integer], 0, "EmployeeID"), New System.Data.OleDb.OleDbParameter("Employer", System.Data.OleDb.OleDbType.[Boolean], 2, "Employer"), New System.Data.OleDb.OleDbParameter("ChequeName", System.Data.OleDb.OleDbType.WChar, 1024, "ChequeName"), New System.Data.OleDb.OleDbParameter("Bal", System.Data.OleDb.OleDbType.Numeric, 0, System.Data.ParameterDirection.Input, False, CType(18, Byte), CType(2, Byte), "Bal", System.Data.DataRowVersion.Current, Nothing), New System.Data.OleDb.OleDbParameter("Repaypm", System.Data.OleDb.OleDbType.Numeric, 0, System.Data.ParameterDirection.Input, False, CType(18, Byte), CType(2, Byte), "Repaypm", System.Data.DataRowVersion.Current, Nothing), New System.Data.OleDb.OleDbParameter("IntRate", System.Data.OleDb.OleDbType.Numeric, 0, System.Data.ParameterDirection.Input, False, CType(18, Byte), CType(2, Byte), "IntRate", System.Data.DataRowVersion.Current, Nothing), New System.Data.OleDb.OleDbParameter("StartDate", System.Data.OleDb.OleDbType.[Date], 0, "StartDate"), New System.Data.OleDb.OleDbParameter("EndDate", System.Data.OleDb.OleDbType.[Date], 0, "EndDate"), New System.Data.OleDb.OleDbParameter("LastUpdated", System.Data.OleDb.OleDbType.[Date], 0, "LastUpdated")})
        '
        'cmdAvd
        '
        Me.cmdAvd.CommandText = resources.GetString("cmdAvd.CommandText")
        Me.cmdAvd.Connection = Me.MyCon
        Me.cmdAvd.Parameters.AddRange(New System.Data.OleDb.OleDbParameter() {New System.Data.OleDb.OleDbParameter("EmployeeID", System.Data.OleDb.OleDbType.[Integer], 0, "EmployeeID"), New System.Data.OleDb.OleDbParameter("Amount", System.Data.OleDb.OleDbType.Numeric, 0, System.Data.ParameterDirection.Input, False, CType(18, Byte), CType(2, Byte), "Amount", System.Data.DataRowVersion.Current, Nothing), New System.Data.OleDb.OleDbParameter("Description", System.Data.OleDb.OleDbType.WChar, 1024, "Description"), New System.Data.OleDb.OleDbParameter("DateTaken", System.Data.OleDb.OleDbType.[Date], 0, "DateTaken"), New System.Data.OleDb.OleDbParameter("AmtRecovered", System.Data.OleDb.OleDbType.Numeric, 0, System.Data.ParameterDirection.Input, False, CType(18, Byte), CType(2, Byte), "AmtRecovered", System.Data.DataRowVersion.Current, Nothing), New System.Data.OleDb.OleDbParameter("DateRecovered", System.Data.OleDb.OleDbType.[Date], 0, "DateRecovered"), New System.Data.OleDb.OleDbParameter("Balance", System.Data.OleDb.OleDbType.Numeric, 0, System.Data.ParameterDirection.Input, False, CType(18, Byte), CType(2, Byte), "Balance", System.Data.DataRowVersion.Current, Nothing), New System.Data.OleDb.OleDbParameter("Cleared", System.Data.OleDb.OleDbType.[Boolean], 2, "Cleared"), New System.Data.OleDb.OleDbParameter("DateCleared", System.Data.OleDb.OleDbType.[Date], 0, "DateCleared"), New System.Data.OleDb.OleDbParameter("LastUpdated", System.Data.OleDb.OleDbType.[Date], 0, "LastUpdated"), New System.Data.OleDb.OleDbParameter("Original_AdvID", System.Data.OleDb.OleDbType.[Integer], 0, System.Data.ParameterDirection.Input, False, CType(0, Byte), CType(0, Byte), "AdvID", System.Data.DataRowVersion.Original, Nothing)})
        '
        'OleDbCommand2
        '
        Me.OleDbCommand2.Connection = Me.MyCon

    End Sub
    Friend WithEvents cmdCheckHELB As System.Data.OleDb.OleDbCommand
    Friend WithEvents cmdDelAllCarsEmpID As System.Data.OleDb.OleDbCommand
    Friend WithEvents cmdSelectAnnDetByEmpID As System.Data.OleDb.OleDbCommand
    Friend WithEvents cmdDismissAllAnnDet As System.Data.OleDb.OleDbCommand
    Friend WithEvents cmdSelectAnnDetByEmpYrMoID As System.Data.OleDb.OleDbCommand
    Friend WithEvents cmdDelAllUsersEmpID As System.Data.OleDb.OleDbCommand
    Friend WithEvents cmdLogin As System.Data.OleDb.OleDbCommand
    Friend WithEvents cmdInsertAnnDet As System.Data.OleDb.OleDbCommand
    Friend WithEvents cmdDelAnnDetSByEmpID As System.Data.OleDb.OleDbCommand
    Friend WithEvents cmdDismissAnnDetByEmpID As System.Data.OleDb.OleDbCommand
    Friend WithEvents cmdSelectAnnDetByID As System.Data.OleDb.OleDbCommand
    Friend WithEvents cmdSelectSlipByYrIDMonID As System.Data.OleDb.OleDbCommand
    Friend WithEvents cmdTesting As System.Data.OleDb.OleDbCommand
    Friend WithEvents cmdUpdateAdvance As System.Data.OleDb.OleDbCommand
    Friend WithEvents cmdCreateLoan As System.Data.OleDb.OleDbCommand
    Friend WithEvents cmdAvd As System.Data.OleDb.OleDbCommand
    Friend WithEvents OleDbCommand1 As System.Data.OleDb.OleDbCommand
    Friend WithEvents MyCon As System.Data.OleDb.OleDbConnection
    Friend WithEvents OleDbCommand2 As System.Data.OleDb.OleDbCommand

End Class
