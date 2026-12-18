''' <summary>
''' This class is used to associate "random" text values
''' that are displayed in a list/combo box with an index value
''' </summary>
''' <remarks></remarks>
Public Class ListItem2

    Private m_Table As String
    Private m_Text As String
    Private m_Value As Integer

    Public Sub New(ByVal text As String, ByVal value As Integer, Optional ByVal tbl As String = "")
        m_Table = tbl
        m_Text = text
        m_Value = value
    End Sub

    Public ReadOnly Property Tbl() As String
        Get
            Return m_Table
        End Get
    End Property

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
        Dim ComboText As String = String.Empty
        If Tbl = "" Then
            ComboText = Text
        Else
            ComboText = Text & " (" & Tbl & ")"
        End If
        Return ComboText
    End Function

End Class

