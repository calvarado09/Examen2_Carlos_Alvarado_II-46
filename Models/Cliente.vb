Public Class Cliente
    Inherits Persona

    Private ClienteId As Integer
    Private _email As String
    Private _telefono As String

    Public Property Email As String
        Get
            Return _email
        End Get
        Set(value As String)
            _email = value
        End Set
    End Property

    Public Property Telefono As String
        Get
            Return _telefono
        End Get
        Set(value As String)
            _telefono = value
        End Set
    End Property

    Public Property ClienteId1 As Integer
        Get
            Return ClienteId
        End Get
        Set(value As Integer)
            ClienteId = value
        End Set
    End Property

    Public Sub New()
        MyBase.New()
        _email = String.Empty
        _telefono = String.Empty
        ClienteId = 0
    End Sub

End Class
