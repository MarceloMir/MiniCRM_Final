
Imports System.Data
Imports System.Data.SqlClient

Partial Public Class LoginPage
    Inherits System.Web.UI.Page

    Protected Sub btnIngresar_Click(sender As Object, e As EventArgs)

        pnlError.Visible = False

        Dim correo As String = txtCorreo.Text.Trim().ToLowerInvariant()
        Dim clave As String = txtClave.Text

        If correo = "" OrElse clave = "" Then
            Mostrar("Ingrese su correo y contraseña.")
            Return
        End If

        If Not Validar.Correo(correo) Then
            Mostrar("El correo no tiene un formato válido.")
            Return
        End If

        Try
            Dim dt As DataTable = Db.Tabla(
                "SELECT u.UsuarioId, u.Nombres, u.Apellidos, " &
                "u.PasswordHash, u.PasswordSalt, r.Nombre AS Rol " &
                "FROM Usuarios u " &
                "INNER JOIN Roles r ON r.RoleId = u.RoleId " &
                "WHERE u.Correo = @c AND u.Estado = 1",
                Db.P("@c", correo)
            )

            If dt.Rows.Count = 0 Then
                Mostrar("Correo o contraseña incorrectos.")
                Return
            End If

            Dim fila As DataRow = dt.Rows(0)

            If IsDBNull(fila("PasswordSalt")) OrElse
               IsDBNull(fila("PasswordHash")) Then

                Mostrar("El usuario no tiene una contraseña configurada.")
                Return
            End If

            Dim sal As Byte() = DirectCast(fila("PasswordSalt"), Byte())
            Dim hash As Byte() = DirectCast(fila("PasswordHash"), Byte())

            If Not Seguridad.Verificar(clave, sal, hash) Then
                Mostrar("Correo o contraseña incorrectos.")
                Return
            End If

            Dim rol As String = fila("Rol").ToString().Trim()

            If Not Permisos.RolValido(rol) Then
                Mostrar("El usuario no tiene un rol autorizado.")
                Return
            End If

            'GUARDAR DATOS DE LA SESION
            'GUARDAR DATOS DE LA SESION
            Session.Clear()

            Session("UsuarioId") = Convert.ToInt32(fila("UsuarioId"))
            Session("IdUsuario") = Convert.ToInt32(fila("UsuarioId"))
            Session("NombreUsuario") = fila("Nombres").ToString().Trim() & " " & fila("Apellidos").ToString().Trim()
            Session("Rol") = rol

            Response.Redirect("~/Admin/Default.aspx", False)
            Context.ApplicationInstance.CompleteRequest()
            Return

        Catch ex As Exception
            'REGISTRAR EL ERROR EN EL SERVIDOR
            System.Diagnostics.Trace.TraceError(
                "Error al iniciar sesión: " & ex.ToString()
            )

            Mostrar("No se pudo iniciar sesión. Intente nuevamente.")
        End Try

    End Sub

    Private Sub Mostrar(texto As String)
        lblError.Text = Server.HtmlEncode(texto)
        pnlError.Visible = True
    End Sub

    'CONTROLES DEL FORMULARIO LOGIN
    Protected WithEvents txtCorreo As System.Web.UI.WebControls.TextBox
    Protected WithEvents txtClave As System.Web.UI.WebControls.TextBox
    Protected WithEvents lblError As System.Web.UI.WebControls.Label
    Protected WithEvents pnlError As System.Web.UI.WebControls.Panel
    Protected WithEvents btnIngresar As System.Web.UI.WebControls.Button
End Class
