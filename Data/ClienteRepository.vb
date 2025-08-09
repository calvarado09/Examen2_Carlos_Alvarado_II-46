Imports System.Data.SqlClient

Public Class ClienteRepository

    Public Function Insertar(cliente As Cliente) As Boolean
        Dim helper As New DatabaseHelper()
        Dim query As String = "INSERT INTO Clientes (Nombre, Apellidos, Cedula, Email, Telefono) 
                               VALUES (@Nombre, @Apellidos, @Cedula, @Email, @Telefono)"
        Dim parameters As New List(Of SqlParameter) From {
            New SqlParameter("@Nombre", cliente.Nombre),
            New SqlParameter("@Apellidos", cliente.Apellidos),
            New SqlParameter("@Cedula", cliente.Cedula),
            New SqlParameter("@Email", cliente.Email),
            New SqlParameter("@Telefono", cliente.Telefono)
        }
        Return helper.ExecuteNonQuery(query, parameters)
    End Function


    Public Function Actualizar(cliente As Cliente) As Boolean
        Dim helper As New DatabaseHelper()
        Dim query As String = "UPDATE Clientes SET Nombre = @Nombre, Apellidos = @Apellidos, 
                               Cedula = @Cedula, Email = @Email, Telefono = @Telefono 
                               WHERE ClienteId = @ClienteId"
        Dim parameters As New List(Of SqlParameter) From {
            New SqlParameter("@Nombre", cliente.Nombre),
            New SqlParameter("@Apellidos", cliente.Apellidos),
            New SqlParameter("@Cedula", cliente.Cedula),
            New SqlParameter("@Email", cliente.Email),
            New SqlParameter("@Telefono", cliente.Telefono),
            New SqlParameter("@ClienteId", cliente.ClienteId1)
        }
        Return helper.ExecuteNonQuery(query, parameters)
    End Function


    Public Function Eliminar(clienteId As Integer) As Boolean
        Dim helper As New DatabaseHelper()
        Dim query As String = "DELETE FROM Clientes WHERE ClienteId = @ClienteId"
        Dim parameters As New List(Of SqlParameter) From {
            New SqlParameter("@ClienteId", clienteId)
        }
        Return helper.ExecuteNonQuery(query, parameters)
    End Function


    Public Function ReadCliente(clienteId As Integer) As DataTable
        Dim db As New DatabaseHelper()
        Try
            Dim query As String = "SELECT * FROM Clientes WHERE ClienteId = @clienteId"

            Dim dt As DataTable = db.ExecuteQuery(
            query,
            New List(Of SqlParameter) From {
                New SqlParameter("@clienteId", clienteId)
            }
        )

            dt.TableName = "Cliente"
            Return dt
        Catch ex As Exception
            Return Nothing
        End Try
    End Function



End Class
