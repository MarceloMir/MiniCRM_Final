
Imports System.Data
Imports System.Data.SqlClient
Imports System.Globalization
Imports System.Linq
Imports System.Web.UI.WebControls

Partial Public Class Admin_Oportunidades
    Inherits PaginaAdmin

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load

        ConfigurarPermisos()

        If Not IsPostBack Then
            If PuedeGestionarPagina Then CargarCombos()
            CargarGrid()
        End If

    End Sub

    Private Sub ConfigurarPermisos()

        btnNuevo.Visible = PuedeGestionarPagina
        btnGuardar.Visible = PuedeGestionarPagina
        btnConfirmarEliminar.Visible = PuedeGestionarPagina

        ddlVendedor.Enabled = EsAdministrador

        For Each columna As DataControlField In gv.Columns
            If columna.HeaderText = "Acciones" Then
                columna.Visible = PuedeGestionarPagina
            End If
        Next

        If EsAdministrador Then
            lblTituloPagina.Text = "Administración de oportunidades"
        ElseIf EsSupervisor Then
            lblTituloPagina.Text = "Seguimiento de oportunidades comerciales"
        ElseIf EsVendedor Then
            lblTituloPagina.Text = "Mis oportunidades comerciales"
        End If

    End Sub

    Private Function ValidarPermisoGestion() As Boolean

        If Not PuedeGestionarPagina Then
            MostrarError("No tiene permisos para realizar esta operación.")
            Return False
        End If

        Return True

    End Function

    Private Sub CargarCombo(ddl As DropDownList, dt As DataTable, campoTexto As String, campoValor As String)
        ddl.DataSource = dt
        ddl.DataTextField = campoTexto
        ddl.DataValueField = campoValor
        ddl.DataBind()
        ddl.Items.Insert(0, New ListItem("-- Seleccione --", "0"))
    End Sub

    Private Sub CargarCombos(Optional oportunidad As DataRow = Nothing)
        Dim clientes As DataTable = Db.TablaSP("dbo.sp_ObtenerClientes")
        Dim productos As DataTable = Db.TablaSP("dbo.sp_ObtenerProductosActivos")
        Dim vendedores As DataTable = Nothing

        If EsAdministrador Then
            vendedores = Db.TablaSP("dbo.sp_ObtenerVendedoresActivos")
        End If
        Dim campanas As DataTable = Db.TablaSP("dbo.sp_ObtenerCampanasActivas")
        Dim estados As DataTable = Db.TablaSP("dbo.sp_ObtenerEstadosOportunidad")

        Dim clienteActual As Integer = If(oportunidad Is Nothing, 0, Convert.ToInt32(oportunidad("ClienteId")))
        Dim clientesFiltrados = clientes.AsEnumerable().Where(Function(f) Convert.ToBoolean(f("Estado")) OrElse Convert.ToInt32(f("ClienteId")) = clienteActual)
        CargarCombo(ddlCliente, If(clientesFiltrados.Any(), clientesFiltrados.CopyToDataTable(), clientes.Clone()), "NombreCompleto", "ClienteId")

        CargarCombo(ddlProducto, productos, "Nombre", "ProductoId")
        If EsVendedor Then

            ddlVendedor.Items.Clear()
            ddlVendedor.Items.Add(New ListItem(Convert.ToString(Session("NombreUsuario")), UsuarioActualId.ToString()))
            ddlVendedor.SelectedValue = UsuarioActualId.ToString()
            ddlVendedor.Enabled = False

        Else

            CargarCombo(ddlVendedor, vendedores, "Nombre", "UsuarioId")
            ddlVendedor.Enabled = EsAdministrador

        End If
        CargarCombo(ddlCampana, campanas, "Nombre", "CampanaId")

        Dim estadoActual As Integer = If(oportunidad Is Nothing, 0, Convert.ToInt32(oportunidad("EstadoId")))
        Dim estadosFiltrados = estados.AsEnumerable().Where(Function(f) Convert.ToBoolean(f("Estado")) OrElse Convert.ToInt32(f("EstadoId")) = estadoActual)
        CargarCombo(ddlEstado, If(estadosFiltrados.Any(), estadosFiltrados.CopyToDataTable(), estados.Clone()), "Nombre", "EstadoId")
    End Sub

    Private Sub CargarGrid()

        Try

            Dim dt As DataTable = Db.TablaSP("dbo.sp_ObtenerOportunidades", Db.P("@UsuarioActualId", UsuarioActualId))
            Dim buscar As String = txtBuscar.Text.Trim()

            If buscar <> "" Then

                Dim filas = dt.AsEnumerable().Where(Function(f) f("Nombre").ToString().IndexOf(buscar, StringComparison.OrdinalIgnoreCase) >= 0 OrElse f("Cliente").ToString().IndexOf(buscar, StringComparison.OrdinalIgnoreCase) >= 0 OrElse f("Producto").ToString().IndexOf(buscar, StringComparison.OrdinalIgnoreCase) >= 0 OrElse f("Vendedor").ToString().IndexOf(buscar, StringComparison.OrdinalIgnoreCase) >= 0)

                dt = If(filas.Any(), filas.CopyToDataTable(), dt.Clone())

            End If

            gv.DataSource = dt
            gv.DataBind()

        Catch ex As Exception

            gv.DataSource = Nothing
            gv.DataBind()

            System.Diagnostics.Trace.TraceError("Error al cargar oportunidades: " & ex.ToString())
            MostrarError("No se pudo cargar el listado de oportunidades.")

        End Try

    End Sub

    Private Sub Limpiar()
        hfId.Value = ""
        txtNombre.Text = ""
        txtMonto.Text = ""
        txtFechaCierre.Text = ""
        lblTitulo.Text = "Nueva oportunidad"
        CargarCombos()

        Dim estadoNueva = ddlEstado.Items.FindByText("Nueva")
        If estadoNueva IsNot Nothing Then ddlEstado.SelectedValue = estadoNueva.Value
    End Sub

    Private Sub AbrirModalOportunidad()
        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "abrirOportunidad", "abrirModalOportunidad();", True)
    End Sub

    Private Sub AbrirModalEliminar()
        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "abrirEliminarOportunidad", "abrirModalEliminarOportunidad();", True)
    End Sub

    Protected Sub btnNuevo_Click(sender As Object, e As EventArgs)
        If Not ValidarPermisoGestion() Then Return
        Try
            Limpiar()
            AbrirModalOportunidad()
        Catch ex As Exception
            System.Diagnostics.Trace.TraceError(ex.ToString())
            MostrarError("No se pudo abrir el formulario de oportunidades.")
        End Try
    End Sub

    Protected Sub btnBuscar_Click(sender As Object, e As EventArgs)
        CargarGrid()
    End Sub

    Protected Sub btnLimpiarBusqueda_Click(sender As Object, e As EventArgs)
        txtBuscar.Text = ""
        CargarGrid()
    End Sub

    Protected Sub btnGuardar_Click(sender As Object, e As EventArgs)

        If Not ValidarPermisoGestion() Then Return

        Dim id As Integer = 0
        Dim clienteId As Integer = 0
        Dim productoId As Integer = 0
        Dim vendedorId As Integer = 0
        Dim campanaId As Integer = 0
        Dim estadoId As Integer = 0

        If hfId.Value.Trim() <> "" Then
            If Not Integer.TryParse(hfId.Value, id) OrElse id <= 0 Then
                MostrarError("Identificador de oportunidad inválido.")
                Return
            End If
        End If

        Integer.TryParse(ddlCliente.SelectedValue, clienteId)
        Integer.TryParse(ddlProducto.SelectedValue, productoId)

        If EsVendedor Then
            vendedorId = UsuarioActualId
        Else
            Integer.TryParse(ddlVendedor.SelectedValue, vendedorId)
        End If

        Integer.TryParse(ddlCampana.SelectedValue, campanaId)
        Integer.TryParse(ddlEstado.SelectedValue, estadoId)

        Dim nombre As String = txtNombre.Text.Trim()
        Dim monto As Decimal = 0D
        Dim errores As New List(Of String)()

        Try

            If clienteId <= 0 Then errores.Add("Seleccione un cliente.")
            If productoId <= 0 Then errores.Add("Seleccione un producto.")
            If vendedorId <= 0 Then errores.Add("Seleccione un vendedor.")
            If estadoId <= 0 Then errores.Add("Seleccione un estado.")
            If Not Validar.Longitud(nombre, 3, 120) Then errores.Add("Ingrese un nombre de oportunidad de 3 a 120 caracteres.")

            If Not Decimal.TryParse(txtMonto.Text.Trim(), NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, monto) OrElse monto < 0 Then
                errores.Add("Ingrese un monto válido. Utilice punto para los decimales.")
            End If

            If errores.Count > 0 Then
                MostrarErrores(errores)
                AbrirModalOportunidad()
                Return
            End If

            Dim valorCampana As Object = If(campanaId = 0, CType(DBNull.Value, Object), campanaId)

            If id = 0 Then

                Db.EjecutarSP("dbo.sp_InsertarOportunidad", Db.P("@ClienteId", clienteId), Db.P("@ProductoId", productoId), Db.P("@VendedorId", vendedorId), Db.P("@CampanaId", valorCampana), Db.P("@Nombre", nombre), Db.P("@Monto", monto), Db.P("@EstadoId", estadoId), Db.P("@UsuarioActualId", UsuarioActualId))

            Else

                Db.EjecutarSP("dbo.sp_ActualizarOportunidad", Db.P("@OportunidadId", id), Db.P("@ClienteId", clienteId), Db.P("@ProductoId", productoId), Db.P("@VendedorId", vendedorId), Db.P("@CampanaId", valorCampana), Db.P("@Nombre", nombre), Db.P("@Monto", monto), Db.P("@EstadoId", estadoId), Db.P("@UsuarioActualId", UsuarioActualId))

            End If

            MostrarOk("Oportunidad guardada correctamente.")
            Limpiar()
            CargarGrid()

        Catch ex As SqlException When ex.Number >= 50101 AndAlso ex.Number <= 50112

            MostrarError(ex.Message)
            AbrirModalOportunidad()

        Catch ex As Exception

            System.Diagnostics.Trace.TraceError("Error al guardar oportunidad: " & ex.ToString())
            MostrarError("No se pudo guardar la oportunidad.")
            AbrirModalOportunidad()

        End Try

    End Sub

    Protected Sub gv_RowCommand(sender As Object, e As GridViewCommandEventArgs)

        If Not ValidarPermisoGestion() Then Return
        If e.CommandName <> "Editar" AndAlso e.CommandName <> "ConfirmarEliminar" Then Return

        Dim id As Integer
        If Not Integer.TryParse(Convert.ToString(e.CommandArgument), id) Then
            MostrarError("Identificador de oportunidad inválido.")
            Return
        End If

        Try
            Dim dt As DataTable = Db.TablaSP("dbo.sp_ObtenerOportunidadPorId", Db.P("@OportunidadId", id), Db.P("@UsuarioActualId", UsuarioActualId))
            If dt.Rows.Count = 0 Then
                MostrarError("La oportunidad no existe o no tiene permisos para consultarla.")
                Return
            End If

            Dim f As DataRow = dt.Rows(0)

            If e.CommandName = "Editar" Then
                hfId.Value = id.ToString()
                CargarCombos(f)

                ddlCliente.SelectedValue = f("ClienteId").ToString()
                ddlProducto.SelectedValue = f("ProductoId").ToString()
                ddlVendedor.SelectedValue = f("VendedorId").ToString()
                ddlEstado.SelectedValue = f("EstadoId").ToString()

                If Not IsDBNull(f("CampanaId")) Then ddlCampana.SelectedValue = f("CampanaId").ToString()

                txtNombre.Text = f("Nombre").ToString()
                txtMonto.Text = Convert.ToDecimal(f("Monto")).ToString("0.00", CultureInfo.InvariantCulture)
                txtFechaCierre.Text = If(IsDBNull(f("FechaCierre")), "", Convert.ToDateTime(f("FechaCierre")).ToString("yyyy-MM-dd"))
                lblTitulo.Text = "Editar oportunidad"
                AbrirModalOportunidad()

            ElseIf e.CommandName = "ConfirmarEliminar" Then
                hfEliminarId.Value = id.ToString()
                lblOportunidadEliminar.Text = Server.HtmlEncode(f("Nombre").ToString())
                AbrirModalEliminar()
            End If

        Catch ex As Exception
            System.Diagnostics.Trace.TraceError("Error al consultar oportunidad: " & ex.ToString())
            MostrarError("No se pudo consultar la oportunidad.")
        End Try
    End Sub

    Protected Sub btnConfirmarEliminar_Click(sender As Object, e As EventArgs)

        If Not ValidarPermisoGestion() Then Return

        Dim id As Integer

        If Not Integer.TryParse(hfEliminarId.Value, id) OrElse id <= 0 Then
            MostrarError("Seleccione una oportunidad válida.")
            Return
        End If

        Try

            Db.EjecutarSP("dbo.sp_EliminarOportunidad", Db.P("@OportunidadId", id), Db.P("@UsuarioActualId", UsuarioActualId))

            hfEliminarId.Value = ""

            MostrarOk("Oportunidad eliminada correctamente.")
            Limpiar()
            CargarGrid()

        Catch ex As SqlException When ex.Number = 50108 OrElse ex.Number = 50112

            MostrarError(ex.Message)

        Catch ex As SqlException When ex.Number = 50109 OrElse ex.Number = 50110 OrElse ex.Number = 547

            MostrarError("No se puede eliminar porque tiene interacciones o aplicaciones prácticas relacionadas.")

        Catch ex As Exception

            System.Diagnostics.Trace.TraceError("Error al eliminar oportunidad: " & ex.ToString())
            MostrarError("No se pudo eliminar la oportunidad.")

        End Try

    End Sub

    Protected Function ClaseEstado(ByVal estado As String) As String
        Select Case estado.Trim().ToUpperInvariant()
            Case "NUEVA"
                Return "estado-oportunidad estado-nueva"

            Case "EN SEGUIMIENTO"
                Return "estado-oportunidad estado-seguimiento"

            Case "EN NEGOCIACIÓN"
                Return "estado-oportunidad estado-negociacion"

            Case "GANADA"
                Return "estado-oportunidad estado-ganada"

            Case "PERDIDA"
                Return "estado-oportunidad estado-perdida"

            Case Else
                Return "estado-oportunidad"
        End Select
    End Function

End Class
