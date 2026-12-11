
Imports System
Imports System.Data.SqlClient
Imports System.Text.RegularExpressions

Partial Public Class RegistroPage
    Inherits System.Web.UI.Page

    Protected Sub btnRegistrar_Click(sender As Object, e As EventArgs)

        Dim cedula As String = txtCedula.Text.Trim()
        Dim nombres As String = txtNombres.Text.Trim()
        Dim apellidos As String = txtApellidos.Text.Trim()
        Dim nombreUsuario As String = txtNombreUsuario.Text.Trim()
        Dim correo As String = txtCorreo.Text.Trim().ToLower()
        Dim clave As String = txtClave.Text
        Dim confirmar As String = txtConfirmarClave.Text

        ' Validaciones
        If cedula = "" OrElse nombres = "" OrElse apellidos = "" OrElse
           nombreUsuario = "" OrElse correo = "" OrElse clave = "" OrElse confirmar = "" Then

            Mostrar("Todos los campos son obligatorios.")
            Return
        End If

        If Not Validar.Cedula(cedula) Then
            Mostrar("La cédula no es válida.")
            Return
        End If

        If Not Validar.Nombre(nombres) OrElse Not Validar.Nombre(apellidos) Then
            Mostrar("Nombres y apellidos deben contener nombres válidos.")
            Return
        End If

        If Not Regex.IsMatch(nombreUsuario, "^[a-zA-Z0-9._-]{3,40}$") Then
            Mostrar("El nombre de usuario debe tener entre 3 y 40 caracteres. Usa letras, números, punto, guion o guion bajo.")
            Return
        End If

        If Not Validar.Correo(correo) Then
            Mostrar("El correo no tiene un formato válido.")
            Return
        End If

        If Not Validar.Clave(clave) Then
            Mostrar("La contraseña debe tener mínimo 8 caracteres, con letras y números.")
            Return
        End If

        If clave <> confirmar Then
            Mostrar("Las contraseñas no coinciden.")
            Return
        End If

        ' Comprobar que no existan datos repetidos
        Dim repetidos As Integer = Convert.ToInt32(
            Db.Escalar(
                "SELECT COUNT(*) FROM Usuarios WHERE Cedula = @cedula OR NombreUsuario = @usuario OR Correo = @correo",
                Db.P("@cedula", cedula),
                Db.P("@usuario", nombreUsuario),
                Db.P("@correo", correo)
            )
        )

        If repetidos > 0 Then
            Mostrar("Ya existe una cuenta con esa cédula, nombre de usuario o correo.")
            Return
        End If

        ' Generar hash y sal de contraseña
        Dim sal As Byte() = Nothing
        Dim hash As Byte() = Nothing

        Seguridad.Hashear(clave, sal, hash)

        Try
            ' El registro público siempre crea usuarios con rol Vendedor (RoleId = 3)
            Db.Ejecutar(
                "EXEC dbo.sp_InsertarUsuario " &
                "@RoleId = @rol, @Nombres = @nombres, @Apellidos = @apellidos, " &
                "@Cedula = @cedula, @NombreUsuario = @usuario, @Correo = @correo, " &
                "@PasswordHash = @hash, @PasswordSalt = @sal",
                Db.P("@rol", 3),
                Db.P("@nombres", nombres),
                Db.P("@apellidos", apellidos),
                Db.P("@cedula", cedula),
                Db.P("@usuario", nombreUsuario),
                Db.P("@correo", correo),
                Db.P("@hash", hash),
                Db.P("@sal", sal)
            )

            Response.Redirect("~/Login.aspx?registro=ok", False)
            Context.ApplicationInstance.CompleteRequest()

        Catch ex As SqlException
            Mostrar("No se pudo crear la cuenta. Verifica que la cédula, el usuario y el correo no estén registrados.")
        End Try

    End Sub

    Private Sub Mostrar(mensaje As String)
        lblMensaje.Text = Server.HtmlEncode(mensaje)
        lblMensaje.ForeColor = Drawing.Color.DarkRed
    End Sub

End Class
