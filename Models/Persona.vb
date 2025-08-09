Public Class Persona
    Private _nombre As String
    Private _apellidos As String
    Private _cedula As String

    Public Sub New()
        _nombre = String.Empty
        _apellidos = String.Empty
        _cedula = String.Empty
    End Sub

    Public Property Nombre As String
        Get
            Return _nombre
        End Get
        Set(value As String)
            _nombre = value
        End Set
    End Property

    Public Property Apellidos As String
        Get
            Return _apellidos
        End Get
        Set(value As String)
            _apellidos = value
        End Set
    End Property

    Public Property Cedula As String
        Get
            Return _cedula
        End Get
        Set(value As String)
            _cedula = value
        End Set
    End Property
End Class
