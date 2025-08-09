Public Class Registro
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub

    Protected Sub btnRegistrar_Click(sender As Object, e As EventArgs)
        If String.IsNullOrWhiteSpace(txtEmail.Text) OrElse String.IsNullOrWhiteSpace(txtPass.Text) Then
            lblError.Text = "Email y contraseña son obligatorios."
            Return
        End If

        Dim usuario As New Usuario() With {
            .Email = txtEmail.Text.Trim(),
            .Password = txtPass.Text.Trim()
        }

        Dim repo As New UsuarioRepository()
        Dim exito As Boolean = repo.RegistrarUsuario(usuario)

        If exito Then
            Response.Redirect("Login.aspx") ' O muestra mensaje de éxito
        Else
            lblError.Text = "Error al registrar usuario."
        End If
    End Sub
End Class