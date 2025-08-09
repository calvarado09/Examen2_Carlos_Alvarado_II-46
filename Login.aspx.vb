Imports System.Data.SqlClient

Public Class Login
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub

    Protected Sub btnLogin_Click(sender As Object, e As EventArgs)
        ' Obtener los valores de los campos de entrada
        Dim usuario As New Usuario() With {
            .Email = txtEmail.Text,
            .Password = txtPass.Text
        }
        Dim repo As New UsuarioRepository()
        Dim userValido As Usuario = repo.VerificarUsuario(usuario)

        If userValido IsNot Nothing Then
            Session("UsuarioId") = userValido.Id
            Session("UsuarioEmail") = userValido.Email
            Response.Redirect("Clientes.aspx")
        Else
            lblError.Text = "Correo electrónico o contraseña inválidos."
            lblError.Visible = True
        End If
    End Sub



End Class