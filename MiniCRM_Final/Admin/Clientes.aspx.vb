
Imports System.Data
Imports System.Data.SqlClient
Imports System.Linq
Imports System.Web.UI.WebControls

Partial Public Class Admin_Clientes
    Inherits PaginaAdmin

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            CargarSegmentos()
            CargarGrid()
        End If
    End Sub

    Private Sub CargarSegmentos(Optional segmentoActual As Integer = 0)
        Dim dt As DataTable = Db.TablaSP("dbo.sp_ObtenerSegmentos")
        Dim filas = dt.AsEnumerable().Where(Function(f) Convert.ToBoolean(f("Estado")) OrElse Convert.ToInt32(f("SegmentoId")) = segmentoActual)
        Dim datos As DataTable = If(filas.Any(), filas.CopyToDataTable(), dt.Clone())

        ddlSegmento.DataSource = datos
        ddlSegmento.DataTextField = "Nombre"
        ddlSegmento.DataValueField = "SegmentoId"
        ddlSegmento.DataBind()
        ddlSegmento.Items.Insert(0, New ListItem("-- Seleccione --", "0"))
    End Sub

    Private Sub CargarGrid()
        Try
            Dim dt As DataTable = Db.TablaSP("dbo.sp_ObtenerClientes")
            Dim buscar As String = txtBuscar.Text.Trim()

            If buscar <> "" Then
                Dim filas = dt.AsEnumerable().Where(Function(f) f("Nombres").ToString().IndexOf(buscar, StringComparison.OrdinalIgnoreCase) >= 0 OrElse f("Apellidos").ToString().IndexOf(buscar, StringComparison.OrdinalIgnoreCase) >= 0 OrElse f("Cedula").ToString().IndexOf(buscar, StringComparison.OrdinalIgnoreCase) >= 0 OrElse f("Correo").ToString().IndexOf(buscar, StringComparison.OrdinalIgnoreCase) >= 0 OrElse f("Telefono").ToString().IndexOf(buscar, StringComparison.OrdinalIgnoreCase) >= 0)
                dt = If(filas.Any(), filas.CopyToDataTable(), dt.Clone())
            End If

            gv.DataSource = dt
            gv.DataBind()

        Catch ex As Exception
            System.Diagnostics.Trace.TraceError("Error al cargar clientes: " & ex.ToString())
            MostrarError("No se pudo cargar el listado de clientes.")
        End Try
    End Sub

    Private Sub Limpiar()
        hfId.Value = ""
        txtNombres.Text = ""
        txtApellidos.Text = ""
        txtCedula.Text = ""
        txtCorreo.Text = ""
        txtTelefono.Text = ""
        chkActivo.Checked = True
        lblTitulo.Text = "Nuevo cliente"
        CargarSegmentos()
    End Sub

    Private Sub AbrirModalCliente()
        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "abrirCliente", "abrirModalCliente();", True)
    End Sub

    Private Sub AbrirModalEliminar()
        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "abrirEliminarCliente", "abrirModalEliminarCliente();", True)
    End Sub

    Protected Sub btnNuevo_Click(sender As Object, e As EventArgs)
        Limpiar()
        AbrirModalCliente()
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
        Dim segmentoId As Integer = 0
        Integer.TryParse(hfId.Value, id)
        Integer.TryParse(ddlSegmento.SelectedValue, segmentoId)

        Dim nombres As String = txtNombres.Text.Trim()
        Dim apellidos As String = txtApellidos.Text.Trim()
        Dim cedula As String = txtCedula.Text.Trim()
        Dim correo As String = txtCorreo.Text.Trim().ToLowerInvariant()
        Dim telefono As String = txtTelefono.Text.Trim()
        Dim errores As New List(Of String)()

        Try
            If segmentoId <= 0 Then errores.Add("Seleccione un segmento.")
            If Not Validar.Nombre(nombres) Then errores.Add("Ingrese nombres válidos, de 2 a 80 caracteres.")
            If Not Validar.Nombre(apellidos) Then errores.Add("Ingrese apellidos válidos, de 2 a 80 caracteres.")
            If cedula <> "" AndAlso Not Validar.Cedula(cedula) Then errores.Add("La cédula no es válida.")
            If correo <> "" AndAlso Not Validar.Correo(correo) Then errores.Add("El correo no tiene un formato válido.")
            If telefono.Length > 20 Then errores.Add("El teléfono no puede superar 20 caracteres.")

            If errores.Count = 0 Then
                If cedula <> "" AndAlso Convert.ToInt32(Db.EscalarSP("dbo.sp_ExisteCliente", Db.P("@Campo", "Cedula"), Db.P("@Valor", cedula), Db.P("@ClienteId", id))) > 0 Then errores.Add("Ya existe un cliente con esa cédula.")
                If correo <> "" AndAlso Convert.ToInt32(Db.EscalarSP("dbo.sp_ExisteCliente", Db.P("@Campo", "Correo"), Db.P("@Valor", correo), Db.P("@ClienteId", id))) > 0 Then errores.Add("Ya existe un cliente con ese correo.")
            End If

            If errores.Count > 0 Then
                MostrarErrores(errores)
                AbrirModalCliente()
                Return
            End If

            If id = 0 Then
                Db.EjecutarSP("dbo.sp_InsertarCliente", Db.P("@SegmentoId", segmentoId), Db.P("@Nombres", nombres), Db.P("@Apellidos", apellidos), Db.P("@Cedula", Db.Nulo(cedula)), Db.P("@Correo", Db.Nulo(correo)), Db.P("@Telefono", Db.Nulo(telefono)), Db.P("@Estado", chkActivo.Checked))
            Else
                Db.EjecutarSP("dbo.sp_ActualizarCliente", Db.P("@ClienteId", id), Db.P("@SegmentoId", segmentoId), Db.P("@Nombres", nombres), Db.P("@Apellidos", apellidos), Db.P("@Cedula", Db.Nulo(cedula)), Db.P("@Correo", Db.Nulo(correo)), Db.P("@Telefono", Db.Nulo(telefono)), Db.P("@Estado", chkActivo.Checked))
            End If

            MostrarOk("Cliente guardado correctamente.")
            Limpiar()
            CargarGrid()

        Catch ex As SqlException When ex.Number = 50021
            MostrarError("El segmento seleccionado no existe o está inactivo.")
            AbrirModalCliente()
        Catch ex As SqlException When ex.Number = 50025 OrElse ex.Number = 2627 OrElse ex.Number = 2601
            MostrarError("La cédula o el correo ya se encuentra registrado.")
            AbrirModalCliente()
        Catch ex As Exception
            System.Diagnostics.Trace.TraceError("Error al guardar cliente: " & ex.ToString())
            MostrarError("No se pudo guardar el cliente.")
            AbrirModalCliente()
        End Try
    End Sub

    Protected Sub gv_RowCommand(sender As Object, e As GridViewCommandEventArgs)
        If e.CommandName <> "Editar" AndAlso e.CommandName <> "ConfirmarEliminar" Then Return

        Dim id As Integer
        If Not Integer.TryParse(Convert.ToString(e.CommandArgument), id) Then
            MostrarError("Identificador de cliente inválido.")
            Return
        End If

        Try
            Dim dt As DataTable = Db.TablaSP("dbo.sp_ObtenerClientePorId", Db.P("@ClienteId", id))
            If dt.Rows.Count = 0 Then
                MostrarError("El cliente no existe.")
                Return
            End If

            Dim f As DataRow = dt.Rows(0)

            If e.CommandName = "Editar" Then
                hfId.Value = id.ToString()
                CargarSegmentos(Convert.ToInt32(f("SegmentoId")))
                ddlSegmento.SelectedValue = f("SegmentoId").ToString()
                txtNombres.Text = f("Nombres").ToString()
                txtApellidos.Text = f("Apellidos").ToString()
                txtCedula.Text = f("Cedula").ToString()
                txtCorreo.Text = f("Correo").ToString()
                txtTelefono.Text = f("Telefono").ToString()
                chkActivo.Checked = Convert.ToBoolean(f("Estado"))
                lblTitulo.Text = "Editar cliente"
                AbrirModalCliente()

            ElseIf e.CommandName = "ConfirmarEliminar" Then
                hfEliminarId.Value = id.ToString()
                lblClienteEliminar.Text = f("Nombres").ToString() & " " & f("Apellidos").ToString()
                AbrirModalEliminar()
            End If

        Catch ex As Exception
            System.Diagnostics.Trace.TraceError("Error al consultar cliente: " & ex.ToString())
            MostrarError("No se pudo consultar el cliente.")
        End Try
    End Sub

    Protected Sub btnConfirmarEliminar_Click(sender As Object, e As EventArgs)
        Dim id As Integer
        If Not Integer.TryParse(hfEliminarId.Value, id) OrElse id <= 0 Then
            MostrarError("Seleccione un cliente válido.")
            Return
        End If

        Try
            Db.EjecutarSP("dbo.sp_EliminarCliente", Db.P("@ClienteId", id))
            hfEliminarId.Value = ""
            MostrarOk("Cliente eliminado correctamente.")
            Limpiar()
            CargarGrid()

        Catch ex As SqlException When ex.Number = 50023
            MostrarError("El cliente no existe.")
        Catch ex As SqlException When ex.Number = 50024 OrElse ex.Number = 547
            MostrarError("No se puede eliminar este cliente porque tiene oportunidades relacionadas. Puede desactivarlo desde Editar.")
        Catch ex As Exception
            System.Diagnostics.Trace.TraceError("Error al eliminar cliente: " & ex.ToString())
            MostrarError("No se pudo eliminar el cliente.")
        End Try
    End Sub

    Protected WithEvents hfId As Global.System.Web.UI.WebControls.HiddenField
    Protected WithEvents hfEliminarId As Global.System.Web.UI.WebControls.HiddenField
    Protected WithEvents lblTitulo As Global.System.Web.UI.WebControls.Label
    Protected WithEvents lblClienteEliminar As Global.System.Web.UI.WebControls.Label
    Protected WithEvents ddlSegmento As Global.System.Web.UI.WebControls.DropDownList
    Protected WithEvents txtNombres As Global.System.Web.UI.WebControls.TextBox
    Protected WithEvents txtApellidos As Global.System.Web.UI.WebControls.TextBox
    Protected WithEvents txtCedula As Global.System.Web.UI.WebControls.TextBox
    Protected WithEvents txtCorreo As Global.System.Web.UI.WebControls.TextBox
    Protected WithEvents txtTelefono As Global.System.Web.UI.WebControls.TextBox
    Protected WithEvents txtBuscar As Global.System.Web.UI.WebControls.TextBox
    Protected WithEvents chkActivo As Global.System.Web.UI.WebControls.CheckBox
    Protected WithEvents btnNuevo As Global.System.Web.UI.WebControls.Button
    Protected WithEvents btnBuscar As Global.System.Web.UI.WebControls.Button
    Protected WithEvents btnLimpiarBusqueda As Global.System.Web.UI.WebControls.Button
    Protected WithEvents btnGuardar As Global.System.Web.UI.WebControls.Button
    Protected WithEvents btnConfirmarEliminar As Global.System.Web.UI.WebControls.Button
    Protected WithEvents gv As Global.System.Web.UI.WebControls.GridView

End Class
