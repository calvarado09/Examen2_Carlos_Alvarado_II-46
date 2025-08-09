Imports System.Data.SqlClient

Public Class Clientes
    Inherits System.Web.UI.Page

    Private Sub cargarGridView()
        Dim repo As New ClienteRepository()
        Dim dt As DataTable = repo.ReadCliente()
        Gv_Clientes.DataSource = dt
        Gv_Clientes.DataBind()
    End Sub


    Private Sub LimpiarCampos()
        TxtNombre.Text = String.Empty
        TxtApellido.Text = String.Empty
        TxtCedula.Text = String.Empty
        txtEmail.Text = String.Empty
        txtTelefono.Text = String.Empty
    End Sub


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        cargarGridView()
    End Sub

    Protected Sub Gv_Clientes_SelectedIndexChanged(sender As Object, e As EventArgs)
        Dim index As Integer = Gv_Clientes.SelectedIndex ' Obtiene el índice de la fila seleccionada
        Dim idDelCliente As Integer = Convert.ToInt32(Gv_Clientes.SelectedDataKey.Value) ' Obtiene el ID del cliente seleccionado

        If index >= 0 Then
            Dim row = Gv_Clientes.Rows(index) ' Obtiene la fila seleccionada

            ' Crear objeto cliente con datos de las celdas (ajusta índices si tienes columnas ocultas o diferentes)
            Dim cliente As New Cliente() With {
                .Nombre = row.Cells(2).Text,
                .Apellidos = row.Cells(3).Text,
                .Cedula = row.Cells(4).Text,
                .Email = row.Cells(5).Text,
                .Telefono = row.Cells(6).Text
            }

            ' Guardar el Id en el HiddenField (o en otro control oculto)
            IdCliente.Value = idDelCliente.ToString()

            ' Cargar los datos en los TextBox para edición
            TxtNombre.Text = cliente.Nombre
            TxtApellido.Text = cliente.Apellidos
            TxtCedula.Text = cliente.Cedula
            txtEmail.Text = cliente.Email
            txtTelefono.Text = cliente.Telefono
        End If
    End Sub

    Protected Sub Gv_Clientes_RowDeleting(sender As Object, e As GridViewDeleteEventArgs)
        Dim repo As New ClienteRepository()
        Dim id As Integer = Convert.ToInt32(Gv_Clientes.DataKeys(e.RowIndex).Value)

        Dim resultado As Boolean = repo.Eliminar(id)
        If resultado Then
            lblMensaje.Text = "Cliente eliminado exitosamente."
            cargarGridView()
        Else
            lblMensaje.Text = "Error al eliminar el cliente."
        End If


    End Sub

    Protected Sub btnAgregar_Click(sender As Object, e As EventArgs)
        ' Validaciones
        If String.IsNullOrWhiteSpace(TxtNombre.Text) OrElse
           String.IsNullOrWhiteSpace(TxtApellido.Text) OrElse
           String.IsNullOrWhiteSpace(TxtCedula.Text) OrElse
           String.IsNullOrWhiteSpace(txtEmail.Text) OrElse
           String.IsNullOrWhiteSpace(txtTelefono.Text) Then

            lblMensaje.Text = "Por favor, complete todos los campos antes de guardar."
            Exit Sub
        End If

        If Not IsNumeric(txtTelefono.Text) Then
            lblMensaje.Text = "Ingrese solo números en el teléfono."
            Exit Sub
        End If


        Dim repo As New ClienteRepository()

        Dim cliente As New Cliente() With {
        .Nombre = TxtNombre.Text.Trim(),
        .Apellidos = TxtApellido.Text.Trim(),
        .Cedula = TxtCedula.Text.Trim(),
        .Email = txtEmail.Text.Trim(),
        .Telefono = txtTelefono.Text.Trim()
        }

        ' Verificar si IdCliente tiene valor para decidir insertar o actualizar
        If String.IsNullOrWhiteSpace(IdCliente.Value) Then
            ' Inserción
            Dim resultado As Boolean = repo.Insertar(cliente)
            If resultado Then
                lblMensaje.Text = "Cliente agregado exitosamente."
                LimpiarCampos()
                cargarGridView()
            Else
                lblMensaje.Text = "Error al agregar el cliente."
            End If
        Else
            ' Actualización
            cliente.ClienteId1 = Convert.ToInt32(IdCliente.Value)
            Dim resultado As Boolean = repo.Actualizar(cliente)
            If resultado Then
                lblMensaje.Text = "Cliente actualizado correctamente."
                LimpiarCampos()
                cargarGridView()
                IdCliente.Value = String.Empty ' Limpiar el hiddenfield para nueva inserción
            Else
                lblMensaje.Text = "Error al actualizar el cliente."
            End If
        End If
    End Sub


    Protected Sub btnCancelar_Click(sender As Object, e As EventArgs)
        LimpiarCampos()
    End Sub
End Class