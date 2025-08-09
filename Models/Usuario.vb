Public Class Usuario
    Private _id As Integer
    Private _email As String
    Private _password As String

    Public Property Id As Integer
        Get
            Return _id
        End Get
        Set(value As Integer)
            _id = value
        End Set
    End Property

    Public Property Email As String
        Get
            Return _email
        End Get
        Set(value As String)
            _email = value
        End Set
    End Property

    Public Property Password As String
        Get
            Return _password
        End Get
        Set(value As String)
            _password = value
        End Set
    End Property

    Public Function dtToUsuario(dt As DataTable) As Usuario
        Dim user As New Usuario()
        If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
            Dim row = dt.Rows(0)
            user.Id = Convert.ToInt32(row("Id"))
            user.Email = row("Email").ToString()
            user.Password = row("Contraseña").ToString()
        End If
        Return user
    End Function
End Class
