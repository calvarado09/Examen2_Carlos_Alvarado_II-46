Imports System.Data.SqlClient

Public Class UsuarioRepository

    Private helperLogin As DatabaseHelper

    Public Sub New()
        ' Inicializatr el helper con la conexión de Login
        helperLogin = New DatabaseHelper("Login")
    End Sub
    Public Function RegistrarUsuario(usuario As Usuario) As Boolean
        Dim sql As String = "INSERT INTO Usuarios (EMAIL, CONTRASEÑA) VALUES (@Email, @Password)"
        Dim parametros As New List(Of SqlParameter) From {
            New SqlParameter("@Email", usuario.Email),
            New SqlParameter("@Password", usuario.Password)
        }
        Return helperLogin.ExecuteNonQuery(sql, parametros)
    End Function

    Public Function VerificarUsuario(usuario As Usuario) As Usuario
        Dim sql As String = "SELECT * FROM Usuarios WHERE EMAIL = @Email AND CONTRASEÑA = @Password"
        Dim parametros As New List(Of SqlParameter) From {
            New SqlParameter("@Email", usuario.Email),
            New SqlParameter("@Password", usuario.Password)
        }
        Dim dt As DataTable = helperLogin.ExecuteQuery(sql, parametros)

        If dt.Rows.Count > 0 Then
            Return Usuario.dtToUsuario(dt)
        Else
            Return Nothing
        End If
    End Function

End Class
