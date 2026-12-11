
Imports System.Data
Imports System.Data.SqlClient
Imports System.Linq
Imports System.Web.UI.WebControls

Partial Public Class Admin_Usuarios
    Inherits PaginaAdmin

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            CargarRoles()
            CargarGrid()
        End If
    End Sub

    Private Sub CargarRoles()
        ddlRol.DataSource = Db.TablaSP("dbo.sp_ObtenerRoles")
        ddlRol.DataTextField = "Nombre"
        ddlRol.DataValueField = "RoleId"
        ddlRol.DataBind()
        ddlRol.Items.Insert(0, New ListItem("-- Seleccione --", "0"))
    End Sub

    Private Sub CargarGrid()
        Try
            Dim dt As DataTable = Db.TablaSP("dbo.sp_ObtenerUsuarios")
            Dim buscar As String = txtBuscar.Text.Trim()

            If buscar <> "" Then
                Dim filas = dt.AsEnumerable().Where(Function(f) f("NombreUsuario").ToString().IndexOf(buscar, StringComparison.OrdinalIgnoreCase) >= 0 OrElse f("Cedula").ToString().IndexOf(buscar, StringComparison.OrdinalIgnoreCase) >= 0 OrElse f("Nombres").ToString().IndexOf(buscar, StringComparison.OrdinalIgnoreCase) >= 0 OrElse f("Apellidos").ToString().IndexOf(buscar, StringComparison.OrdinalIgnoreCase) >= 0 OrElse f("Correo").ToString().IndexOf(buscar, StringComparison.OrdinalIgnoreCase) >= 0)
                dt = If(filas.Any(), filas.CopyToDataTable(), dt.Clone())
            End If

            gv.DataSource = dt
            gv.DataBind()
        Catch ex As Exception
            System.Diagnostics.Trace.TraceError("Error al cargar usuarios: " & ex.ToString())
            MostrarError("No se pudo cargar el listado de usuarios.")
        End Try
    End Sub

    Private Sub Limpiar()
        hfId.Value = ""
        ddlRol.SelectedIndex = 0
        txtCedula.Text = ""
        txtNombreUsuario.Text = ""
        txtNombres.Text = ""
        txtApellidos.Text = ""
        txtCorreo.Text = ""
        txtClave.Text = ""
        chkActivo.Checked = True
        lblTitulo.Text = "Nuevo usuario"
    End Sub

    Private Sub AbrirModalUsuario()
        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "abrirUsuario", "abrirModalUsuario();", True)
    End Sub

    Private Sub AbrirModalEliminar()
        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "abrirEliminar", "abrirModalEliminar();", True)
    End Sub

    Private Function Repetido(campo As String, valor As String, id As Integer) As Boolean
        Return Convert.ToInt32(Db.EscalarSP("dbo.sp_ExisteUsuario", Db.P("@Campo", campo), Db.P("@Valor", valor), Db.P("@UsuarioId", id))) > 0
    End Function

    Protected Sub btnNuevo_Click(sender As Object, e As EventArgs)
        Limpiar()
        AbrirModalUsuario()
    End Sub

    Protected Sub btnBuscar_Click(sender As Object, e As EventArgs)
        CargarGrid()
    End Sub

    Protected Sub btnLimpiarBusqueda_Click(sender As Object, e As EventArgs)
        txtBuscar.Text = ""
        CargarGrid()
    End Sub

    Protected Sub btnGuardar_Click(sender As Object, e As EventArgs)
        Dim id As Integer = 0
        Integer.TryParse(hfId.Value, id)

        Dim idRol As Integer = 0
        Integer.TryParse(ddlRol.SelectedValue, idRol)

        Dim cedula As String = txtCedula.Text.Trim()
        Dim nombreUsuario As String = txtNombreUsuario.Text.Trim()
        Dim nombres As String = txtNombres.Text.Trim()
        Dim apellidos As String = txtApellidos.Text.Trim()
        Dim correo As String = txtCorreo.Text.Trim().ToLowerInvariant()
        Dim clave As String = txtClave.Text
        Dim errores As New List(Of String)()

        Try
            If idRol = 0 Then
                errores.Add("Seleccione un rol.")
            ElseIf Convert.ToInt32(Db.EscalarSP("dbo.sp_ExisteRol", Db.P("@RoleId", idRol))) = 0 Then
                errores.Add("El rol seleccionado no existe.")
            End If

            If Not Validar.Cedula(cedula) Then errores.Add("La cédula no es válida.")
            If Not Validar.Nombre(nombres) Then errores.Add("Nombres: solo letras, de 2 a 80 caracteres.")
            If Not Validar.Nombre(apellidos) Then errores.Add("Apellidos: solo letras, de 2 a 80 caracteres.")
            If Not Validar.Correo(correo) Then errores.Add("El correo no tiene un formato válido.")
            If String.IsNullOrWhiteSpace(nombreUsuario) OrElse nombreUsuario.Length > 40 Then errores.Add("Ingrese un nombre de usuario válido, máximo 40 caracteres.")
            If id = 0 OrElse clave <> "" Then
                If Not Validar.Clave(clave) Then errores.Add("Contraseña: mínimo 8 caracteres, con letras y números.")
            End If

            If errores.Count = 0 Then
                If Repetido("Cedula", cedula, id) Then errores.Add("Ya existe un usuario con esa cédula.")
                If Repetido("Correo", correo, id) Then errores.Add("Ya existe un usuario con ese correo.")
                If Repetido("NombreUsuario", nombreUsuario, id) Then errores.Add("Ya existe un usuario con ese nombre de usuario.")
            End If

            If errores.Count = 0 AndAlso id > 0 AndAlso id = Convert.ToInt32(Session("IdUsuario")) Then
                If Not chkActivo.Checked OrElse ddlRol.SelectedItem.Text <> "Administrador" Then errores.Add("No puede desactivarse ni quitarse el rol de Administrador a sí mismo.")
            End If

            If errores.Count > 0 Then
                MostrarErrores(errores)
                AbrirModalUsuario()
                Return
            End If

            If id = 0 Then
                Dim sal As Byte() = Nothing
                Dim hash As Byte() = Nothing
                Seguridad.Hashear(clave, sal, hash)
                Db.EjecutarSP("dbo.sp_InsertarUsuario", Db.P("@RoleId", idRol), Db.P("@Nombres", nombres), Db.P("@Apellidos", apellidos), Db.P("@Cedula", cedula), Db.P("@NombreUsuario", nombreUsuario), Db.P("@Correo", correo), Db.P("@PasswordHash", hash), Db.P("@PasswordSalt", sal), Db.P("@Estado", chkActivo.Checked))
            Else
                Db.EjecutarSP("dbo.sp_ActualizarUsuario", Db.P("@UsuarioId", id), Db.P("@RoleId", idRol), Db.P("@Cedula", cedula), Db.P("@Nombres", nombres), Db.P("@Apellidos", apellidos), Db.P("@NombreUsuario", nombreUsuario), Db.P("@Correo", correo), Db.P("@Estado", chkActivo.Checked))

                If Not String.IsNullOrWhiteSpace(clave) Then
                    Dim sal As Byte() = Nothing
                    Dim hash As Byte() = Nothing
                    Seguridad.Hashear(clave, sal, hash)
                    Db.EjecutarSP("dbo.sp_ActualizarPassword", Db.P("@UsuarioId", id), Db.P("@PasswordHash", hash), Db.P("@PasswordSalt", sal))
                End If
            End If

            MostrarOk("Usuario guardado correctamente.")
            Limpiar()
            CargarGrid()

        Catch ex As SqlException When ex.Number = 2627 OrElse ex.Number = 2601
            MostrarError("Ya existe un usuario con esa cédula, correo o nombre de usuario.")
            AbrirModalUsuario()
        Catch ex As Exception
            System.Diagnostics.Trace.TraceError("Error al guardar usuario: " & ex.ToString())
            MostrarError("No se pudo guardar el usuario.")
            AbrirModalUsuario()
        End Try
    End Sub

    Protected Sub gv_RowCommand(sender As Object, e As GridViewCommandEventArgs)
        If e.CommandName <> "Editar" AndAlso e.CommandName <> "ConfirmarEliminar" Then Return

        Dim id As Integer
        If Not Integer.TryParse(Convert.ToString(e.CommandArgument), id) Then
            MostrarError("Identificador de usuario inválido.")
            Return
        End If

        Try
            Dim dt As DataTable = Db.TablaSP("dbo.sp_ObtenerUsuarioPorId", Db.P("@UsuarioId", id))
            If dt.Rows.Count = 0 Then
                MostrarError("El usuario no existe.")
                Return
            End If

            Dim f As DataRow = dt.Rows(0)

            If e.CommandName = "Editar" Then
                hfId.Value = id.ToString()
                ddlRol.SelectedValue = f("RoleId").ToString()
                txtCedula.Text = f("Cedula").ToString().Trim()
                txtNombreUsuario.Text = f("NombreUsuario").ToString()
                txtNombres.Text = f("Nombres").ToString()
                txtApellidos.Text = f("Apellidos").ToString()
                txtCorreo.Text = f("Correo").ToString()
                txtClave.Text = ""
                chkActivo.Checked = Convert.ToBoolean(f("Estado"))
                lblTitulo.Text = "Editar usuario"
                AbrirModalUsuario()
            ElseIf e.CommandName = "ConfirmarEliminar" Then
                hfEliminarId.Value = id.ToString()
                lblUsuarioEliminar.Text = Server.HtmlEncode(f("Nombres").ToString() & " " & f("Apellidos").ToString())
                AbrirModalEliminar()
            End If

        Catch ex As Exception
            System.Diagnostics.Trace.TraceError("Error al consultar usuario: " & ex.ToString())
            MostrarError("No se pudo consultar el usuario.")
        End Try
    End Sub

    Protected Sub btnConfirmarEliminar_Click(sender As Object, e As EventArgs)
        Dim id As Integer
        If Not Integer.TryParse(hfEliminarId.Value, id) OrElse id <= 0 Then
            MostrarError("Seleccione un usuario válido.")
            Return
        End If

        Try
            Dim usuarioActual As Integer = Convert.ToInt32(Session("IdUsuario"))
            Db.EjecutarSP("dbo.sp_EliminarUsuario", Db.P("@UsuarioId", id), Db.P("@UsuarioActualId", usuarioActual))
            hfEliminarId.Value = ""
            MostrarOk("Usuario eliminado correctamente.")
            Limpiar()
            CargarGrid()

        Catch ex As SqlException When ex.Number = 50001
            MostrarError("No puede eliminar su propio usuario.")
        Catch ex As SqlException When ex.Number = 50002
            MostrarError("El usuario no existe.")
        Catch ex As SqlException When ex.Number = 50003 OrElse ex.Number = 547
            MostrarError("Este usuario tiene registros relacionados. Puede desactivarlo desde Editar.")
        Catch ex As Exception
            System.Diagnostics.Trace.TraceError("Error al eliminar usuario: " & ex.ToString())
            MostrarError("No se pudo eliminar el usuario.")
        End Try
    End Sub

    Protected WithEvents hfId As Global.System.Web.UI.WebControls.HiddenField
    Protected WithEvents hfEliminarId As Global.System.Web.UI.WebControls.HiddenField
    Protected WithEvents lblTitulo As Global.System.Web.UI.WebControls.Label
    Protected WithEvents lblUsuarioEliminar As Global.System.Web.UI.WebControls.Label
    Protected WithEvents ddlRol As Global.System.Web.UI.WebControls.DropDownList
    Protected WithEvents txtCedula As Global.System.Web.UI.WebControls.TextBox
    Protected WithEvents txtNombreUsuario As Global.System.Web.UI.WebControls.TextBox
    Protected WithEvents txtCorreo As Global.System.Web.UI.WebControls.TextBox
    Protected WithEvents txtNombres As Global.System.Web.UI.WebControls.TextBox
    Protected WithEvents txtApellidos As Global.System.Web.UI.WebControls.TextBox
    Protected WithEvents txtClave As Global.System.Web.UI.WebControls.TextBox
    Protected WithEvents txtBuscar As Global.System.Web.UI.WebControls.TextBox
    Protected WithEvents chkActivo As Global.System.Web.UI.WebControls.CheckBox
    Protected WithEvents btnNuevo As Global.System.Web.UI.WebControls.Button
    Protected WithEvents btnBuscar As Global.System.Web.UI.WebControls.Button
    Protected WithEvents btnLimpiarBusqueda As Global.System.Web.UI.WebControls.Button
    Protected WithEvents btnGuardar As Global.System.Web.UI.WebControls.Button
    Protected WithEvents btnConfirmarEliminar As Global.System.Web.UI.WebControls.Button
    Protected WithEvents gv As Global.System.Web.UI.WebControls.GridView

End Class
