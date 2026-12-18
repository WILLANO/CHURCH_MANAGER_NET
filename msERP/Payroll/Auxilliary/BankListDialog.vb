Public Class BankListDialog

    Private _bankID As Integer

#Region "PropertySettings"

    Public Property DataSource() As MainDataSet
        Get
            Return MyDataSet
        End Get
        Set(ByVal value As MainDataSet)
            MyDataSet = value
        End Set
    End Property

    Public Property BankID() As Integer
        Get
            Return _bankID
        End Get
        Set(ByVal value As Integer)
            _bankID = value
        End Set

    End Property

#End Region

    Dim _fromAnotherForm As String = ""

    Public Property FromAnotherForm() As String
        Get
            Return _fromAnotherForm
        End Get

        Set(ByVal value As String)
            _fromAnotherForm = value
        End Set
    End Property

    Private Sub BankListDialog_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.CountryTableAdapter.Fill(Me.MyDataSet.Country)
        Me.BankListTableAdapter.Fill(Me.MyDataSet.BankList)

    End Sub
End Class