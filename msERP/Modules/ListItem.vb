

''' <summary>
''' This class is used to associate "random" text values
''' that are displayed in a list/combo box with an index value
''' </summary>
''' <remarks></remarks>
Public Class ListItem

    Private m_Text As String    Private m_Value As Integer    Private m_Table As String
    Public Sub New(ByVal text As String, ByVal value As Integer, Optional ByVal tbl As String = "")
        m_Text = text        m_Value = value        m_Table = tbl
    End Sub

    Public ReadOnly Property Text() As String
        Get
            Return m_Text
        End Get
    End Property

    Public ReadOnly Property Value() As Integer
        Get
            Return m_Value
        End Get
    End Property

    Public Overrides Function ToString() As String
        Return Text
    End Function

    ''' <summary>    ''' Name of the table to be retrieve values from    ''' </summary>    ''' <value></value>    ''' <returns></returns>    ''' <remarks></remarks>    Public ReadOnly Property Tbl() As String        Get            Return m_Table        End Get    End Property
End Class
