
Imports System.Data
Imports System.Linq
Imports System.Web.UI
Imports System.Web.UI.WebControls

Partial Public Class Admin_Interacciones
    Inherits PaginaAdmin

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        ConfigurarPermisos()

        If Not IsPostBack Then
            CargarInteracciones()
            If PuedeGestionarPagina Then CargarCombos()
        End If
    End Sub

    Private Sub ConfigurarPermisos()

        btnNuevo.Visible = PuedeGestionarPagina
        btnGuardar.Visible = PuedeGestionarPagina
        btnConfirmarEliminar.Visible = PuedeGestionarPagina
        ddlUsuario.Enabled = EsAdministrador AndAlso hfInteraccionId.Value = ""

        For Each columna As DataControlField In gvInteracciones.Columns
            If columna.HeaderText = "Opciones" Then columna.Visible = PuedeGestionarPagina
        Next

    End Sub

    Private Function ValidarPermisoGestion() As Boolean

        If Not PuedeGestionarPagina Then
            MostrarError("No tiene permisos para realizar esta operación.")
            Return False
        End If

        Return True

    End Function

    Private Sub CargarInteracciones()
        Try
            Dim dt As DataTable = Db.TablaSP("dbo.sp_ObtenerInteracciones", Db.P("@UsuarioActualId", UsuarioActualId))
            Dim filtro As String = txtBuscar.Text.Trim()
            If filtro <> "" Then
                Dim filas = dt.AsEnumerable().Where(Function(r) String.Join(" ", New String() {
                    Convert.ToString(r("Oportunidad")), Convert.ToString(r("Vendedor")),
                    Convert.ToString(r("Situacion")), Convert.ToString(r("Accion")),
                    Convert.ToString(r("Resultado"))}).IndexOf(filtro, StringComparison.OrdinalIgnoreCase) >= 0)
                dt = If(filas.Any(), filas.CopyToDataTable(), dt.Clone())
            End If
            gvInteracciones.DataSource = dt
            gvInteracciones.DataBind()
        Catch ex As Exception
            gvInteracciones.DataSource = Nothing
            gvInteracciones.DataBind()
            MostrarError("Error al cargar las interacciones: " & ex.Message)
        End Try
    End Sub

    Private Sub CargarCombo(ddl As DropDownList, procedimiento As String, texto As String, valor As String)
        Dim dt As DataTable = Db.TablaSP(procedimiento)
        ddl.DataSource = dt
        ddl.DataTextField = texto
        ddl.DataValueField = valor
        ddl.DataBind()
        ddl.Items.Insert(0, New ListItem("-- Seleccione --", ""))
    End Sub

    Private Sub CargarCombos()
        Try
            Dim oportunidades As DataTable = Db.TablaSP("dbo.sp_InteraccionesComboOportunidades", Db.P("@UsuarioActualId", UsuarioActualId))
            ddlOportunidad.DataSource = oportunidades
            ddlOportunidad.DataTextField = "Nombre"
            ddlOportunidad.DataValueField = "OportunidadId"
            ddlOportunidad.DataBind()
            ddlOportunidad.Items.Insert(0, New ListItem("-- Seleccione --", ""))

            If EsVendedor Then
                ddlUsuario.Items.Clear()
                ddlUsuario.Items.Add(New ListItem(Convert.ToString(Session("NombreUsuario")), UsuarioActualId.ToString()))
                ddlUsuario.Enabled = False
            Else
                CargarCombo(ddlUsuario, "dbo.sp_InteraccionesComboUsuarios", "Nombre", "UsuarioId")
            End If

            CargarCombo(ddlSituacion, "dbo.sp_InteraccionesComboSituaciones", "Nombre", "SituacionId")
            CargarCombo(ddlAccion, "dbo.sp_InteraccionesComboAcciones", "Nombre", "AccionId")
        Catch ex As Exception
            MostrarError("Error al cargar los catálogos: " & ex.Message)
        End Try
    End Sub

    Private Sub LimpiarFormulario()

        hfInteraccionId.Value = ""
        txtObservacion.Text = ""
        txtResultado.Text = ""
        lblErrorModal.Text = ""

        ddlOportunidad.ClearSelection()
        ddlUsuario.ClearSelection()
        ddlSituacion.ClearSelection()
        ddlAccion.ClearSelection()

        ddlUsuario.Enabled = EsAdministrador
        If EsVendedor Then ddlUsuario.SelectedValue = UsuarioActualId.ToString()

        pnlRecomendaciones.Visible = False
        lblRecomendaciones.Text = ""

        rptRecomendaciones.DataSource = Nothing
        rptRecomendaciones.DataBind()

    End Sub

    Private Sub AbrirModal(nombre As String)
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "modal" & Guid.NewGuid().ToString("N"), nombre & "();", True)
    End Sub

    Protected Sub btnNuevo_Click(sender As Object, e As EventArgs)

        If Not ValidarPermisoGestion() Then Return

        CargarCombos()
        LimpiarFormulario()

        lblTituloModal.Text = "Nueva interacción"

        AbrirModal("abrirModalInteraccion")

    End Sub

    Protected Sub btnBuscar_Click(sender As Object, e As EventArgs)
        CargarInteracciones()
    End Sub

    Protected Sub btnLimpiar_Click(sender As Object, e As EventArgs)
        txtBuscar.Text = ""
        CargarInteracciones()
    End Sub

    Protected Sub gvInteracciones_RowCommand(sender As Object, e As GridViewCommandEventArgs)

        If Not ValidarPermisoGestion() Then Return

        Try

            Dim id As Integer

            If Not Integer.TryParse(Convert.ToString(e.CommandArgument), id) Then Return

            If e.CommandName = "EditarInteraccion" Then

                CargarCombos()

                Dim dt As DataTable = Db.TablaSP("dbo.sp_ObtenerInteraccionPorId", Db.P("@InteraccionId", id), Db.P("@UsuarioActualId", UsuarioActualId))

                If dt.Rows.Count = 0 Then
                    MostrarError("No se encontró la interacción.")
                    Return
                End If

                Dim r As DataRow = dt.Rows(0)

                LimpiarFormulario()

                hfInteraccionId.Value = id.ToString()

                SeleccionarValor(ddlOportunidad, r("OportunidadId"))
                SeleccionarValor(ddlUsuario, r("UsuarioId"))
                SeleccionarValor(ddlSituacion, r("SituacionId"))
                SeleccionarValor(ddlAccion, r("AccionId"))

                txtObservacion.Text = Convert.ToString(r("Observacion"))
                txtResultado.Text = Convert.ToString(r("Resultado"))

                ddlUsuario.Enabled = False

                lblTituloModal.Text = "Editar interacción"

                CargarRecomendaciones()

                AbrirModal("abrirModalInteraccion")

            ElseIf e.CommandName = "EliminarInteraccion" Then

                hfEliminarId.Value = id.ToString()

                AbrirModal("abrirModalEliminarInteraccion")

            End If

        Catch ex As Exception

            MostrarError("Error al consultar la interacción: " & ex.Message)

        End Try

    End Sub

    Private Sub SeleccionarValor(ddl As DropDownList, valor As Object)
        Dim item As ListItem = ddl.Items.FindByValue(Convert.ToString(valor))
        If item IsNot Nothing Then
            ddl.ClearSelection()
            item.Selected = True
        End If
    End Sub

    Protected Sub btnGuardar_Click(sender As Object, e As EventArgs)

        If Not ValidarPermisoGestion() Then Return
        Try
            Dim oportunidadId As Integer, situacionId As Integer, accionId As Integer
            If Not Integer.TryParse(ddlOportunidad.SelectedValue, oportunidadId) OrElse
               Not Integer.TryParse(ddlSituacion.SelectedValue, situacionId) OrElse
               Not Integer.TryParse(ddlAccion.SelectedValue, accionId) Then
                lblErrorModal.Text = "Seleccione oportunidad, situación y acción."
                AbrirModal("abrirModalInteraccion")
                Return
            End If

            If txtObservacion.Text.Trim().Length > 500 OrElse txtResultado.Text.Trim().Length > 250 Then
                lblErrorModal.Text = "La observación admite 500 caracteres y el resultado 250."
                AbrirModal("abrirModalInteraccion")
                Return
            End If

            Dim id As Integer
            If hfInteraccionId.Value.Trim() <> "" AndAlso (Not Integer.TryParse(hfInteraccionId.Value, id) OrElse id <= 0) Then
                lblErrorModal.Text = "Identificador de interacción no válido."
                AbrirModal("abrirModalInteraccion")
                Return
            End If

            If id > 0 Then
                Db.EjecutarSP("dbo.sp_ActualizarInteraccion", Db.P("@InteraccionId", id),
                    Db.P("@OportunidadId", oportunidadId), Db.P("@SituacionId", situacionId),
                    Db.P("@AccionId", accionId), Db.P("@Observacion", txtObservacion.Text.Trim()),
                    Db.P("@Resultado", txtResultado.Text.Trim()), Db.P("@UsuarioActualId", UsuarioActualId))
                MostrarOk("Interacción actualizada correctamente.")
            Else
                Dim usuarioId As Integer
                If EsVendedor Then
                    usuarioId = UsuarioActualId
                ElseIf Not Integer.TryParse(ddlUsuario.SelectedValue, usuarioId) Then
                    lblErrorModal.Text = "Seleccione un vendedor."
                    AbrirModal("abrirModalInteraccion")
                    Return
                End If
                Db.EjecutarSP("dbo.sp_InsertarInteraccion", Db.P("@OportunidadId", oportunidadId),
                    Db.P("@UsuarioId", usuarioId), Db.P("@SituacionId", situacionId),
                    Db.P("@AccionId", accionId), Db.P("@Observacion", txtObservacion.Text.Trim()),
                    Db.P("@Resultado", txtResultado.Text.Trim()), Db.P("@UsuarioActualId", UsuarioActualId))
                MostrarOk("Interacción registrada correctamente.")
            End If

            hfInteraccionId.Value = ""
            CargarInteracciones()
        Catch ex As Exception
            lblErrorModal.Text = Server.HtmlEncode(ex.Message)
            AbrirModal("abrirModalInteraccion")
        End Try
    End Sub

    Protected Sub btnConfirmarEliminar_Click(sender As Object, e As EventArgs)

        If Not ValidarPermisoGestion() Then Return
        Try
            Dim id As Integer
            If Not Integer.TryParse(hfEliminarId.Value, id) Then
                MostrarError("Identificador de interacción no válido.")
                Return
            End If
            Db.EjecutarSP("dbo.sp_EliminarInteraccion", Db.P("@InteraccionId", id), Db.P("@UsuarioActualId", UsuarioActualId))
            hfEliminarId.Value = ""
            CargarInteracciones()
            MostrarOk("Interacción eliminada correctamente.")
        Catch ex As Exception
            MostrarError("No se pudo eliminar la interacción: " & ex.Message)
        End Try
    End Sub

    Private Sub CargarRecomendaciones()

        pnlRecomendaciones.Visible = False
        lblRecomendaciones.Text = ""
        rptRecomendaciones.DataSource = Nothing
        rptRecomendaciones.DataBind()

        Dim oportunidadId As Integer
        Dim situacionId As Integer

        If Not Integer.TryParse(ddlOportunidad.SelectedValue, oportunidadId) OrElse oportunidadId <= 0 Then Return
        If Not Integer.TryParse(ddlSituacion.SelectedValue, situacionId) OrElse situacionId <= 0 Then Return

        Try

            Dim dt As DataTable = Db.TablaSP("dbo.sp_RecomendarMejoresPracticas",
                Db.P("@OportunidadId", oportunidadId),
                Db.P("@SituacionId", situacionId), Db.P("@UsuarioActualId", UsuarioActualId))

            pnlRecomendaciones.Visible = True

            If dt.Rows.Count = 0 Then

                lblRecomendaciones.Text = "No existen mejores prácticas validadas para esta situación comercial."

            Else

                lblRecomendaciones.Text = "Prácticas recomendadas: " & dt.Rows.Count.ToString()

                rptRecomendaciones.DataSource = dt
                rptRecomendaciones.DataBind()

            End If

        Catch ex As Exception

            pnlRecomendaciones.Visible = True
            lblRecomendaciones.Text = "No fue posible consultar las mejores prácticas."
            System.Diagnostics.Trace.TraceError(ex.ToString())

        End Try

    End Sub

    Protected Sub CambiarRecomendaciones(sender As Object, e As EventArgs)

        If Not ValidarPermisoGestion() Then Return

        CargarRecomendaciones()
        AbrirModal("abrirModalInteraccion")

    End Sub

End Class
