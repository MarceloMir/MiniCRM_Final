Imports System
Imports System.Data
Imports System.Linq
Imports System.Web.UI
Imports System.Web.UI.WebControls

Partial Public Class Admin_AplicacionesPracticas
    Inherits PaginaAdmin

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load

        ConfigurarPermisos()

        If Not IsPostBack Then
            CargarAplicaciones()

            If PuedeGestionarPagina Then
                CargarCombos()
            End If
        End If

    End Sub

    Private Sub ConfigurarPermisos()

        btnNuevo.Visible = PuedeGestionarPagina
        btnGuardar.Visible = PuedeGestionarPagina
        btnConfirmarEliminar.Visible = PuedeGestionarPagina

        If Not EsAdministrador Then
            ddlUsuario.Enabled = False
        End If

        For Each columna As DataControlField In gvAplicaciones.Columns
            If columna.HeaderText = "Opciones" Then
                columna.Visible = PuedeGestionarPagina
            End If
        Next

    End Sub

    Private Function ValidarPermisoGestion() As Boolean

        If Not PuedeGestionarPagina Then
            MostrarError("No tiene permisos para gestionar aplicaciones de mejores prácticas.")
            Return False
        End If

        Return True

    End Function

    Private Sub CargarAplicaciones()
        Try
            Dim dt As DataTable = Db.TablaSP("dbo.sp_ObtenerAplicacionesPracticas", Db.P("@UsuarioActualId", UsuarioActualId))
            Dim filtro As String = txtBuscar.Text.Trim()

            If filtro <> "" Then
                Dim filas = dt.AsEnumerable().Where(Function(r) String.Join(" ", New String() {
                    Convert.ToString(r("Practica")), Convert.ToString(r("Oportunidad")),
                    Convert.ToString(r("Usuario")), Convert.ToString(r("Resultado"))
                }).IndexOf(filtro, StringComparison.OrdinalIgnoreCase) >= 0)

                dt = If(filas.Any(), filas.CopyToDataTable(), dt.Clone())
            End If

            gvAplicaciones.DataSource = dt
            gvAplicaciones.DataBind()

        Catch ex As Exception

            gvAplicaciones.DataSource = Nothing
            gvAplicaciones.DataBind()

            MostrarError("Error al cargar las aplicaciones: " & ex.Message)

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

        CargarCombo(ddlPractica, "dbo.sp_AplicacionesComboPracticas", "Titulo", "PracticaId")

        Dim dt As DataTable = Db.TablaSP("dbo.sp_AplicacionesComboOportunidades", Db.P("@UsuarioActualId", UsuarioActualId))

        ddlOportunidad.DataSource = dt
        ddlOportunidad.DataTextField = "Nombre"
        ddlOportunidad.DataValueField = "OportunidadId"
        ddlOportunidad.DataBind()

        ddlOportunidad.Items.Insert(0, New ListItem("-- Seleccione --", ""))

        If EsAdministrador Then

            CargarCombo(ddlUsuario, "dbo.sp_AplicacionesComboUsuarios", "Nombre", "UsuarioId")

        ElseIf EsVendedor Then

            ddlUsuario.Items.Clear()
            ddlUsuario.Items.Add(New ListItem(Convert.ToString(Session("NombreUsuario")), UsuarioActualId.ToString()))
            ddlUsuario.SelectedValue = UsuarioActualId.ToString()
            ddlUsuario.Enabled = False

        End If

    End Sub

    Private Sub LimpiarFormulario()

        hfAplicacionId.Value = ""
        hfEliminarId.Value = ""
        txtResultado.Text = ""
        lblErrorModal.Text = ""

        ddlPractica.ClearSelection()
        ddlOportunidad.ClearSelection()
        ddlUsuario.ClearSelection()

        ddlUsuario.Enabled = EsAdministrador

        If EsVendedor Then
            SeleccionarValor(ddlUsuario, UsuarioActualId)
        End If

    End Sub

    Private Sub AbrirModal(nombre As String)
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "modal" & Guid.NewGuid().ToString("N"), nombre & "();", True)
    End Sub

    Private Sub SeleccionarValor(ddl As DropDownList, valor As Object)

        Dim item As ListItem = ddl.Items.FindByValue(Convert.ToString(valor))

        If item Is Nothing Then
            ddl.Items.Add(New ListItem("Registro actual", Convert.ToString(valor)))
            item = ddl.Items.FindByValue(Convert.ToString(valor))
        End If

        ddl.ClearSelection()
        item.Selected = True

    End Sub

    Protected Sub btnNuevo_Click(sender As Object, e As EventArgs)

        If Not ValidarPermisoGestion() Then Return

        Try

            CargarCombos()
            LimpiarFormulario()

            lblTituloModal.Text = "Nueva aplicación de práctica"

            AbrirModal("abrirModalAplicacion")

        Catch ex As Exception

            MostrarError("Error al cargar los catálogos: " & ex.Message)

        End Try

    End Sub

    Protected Sub btnBuscar_Click(sender As Object, e As EventArgs)
        CargarAplicaciones()
    End Sub

    Protected Sub btnLimpiar_Click(sender As Object, e As EventArgs)
        txtBuscar.Text = ""
        CargarAplicaciones()
    End Sub

    Protected Sub gvAplicaciones_RowCommand(sender As Object, e As GridViewCommandEventArgs)

        If e.CommandName <> "EditarAplicacion" AndAlso e.CommandName <> "EliminarAplicacion" Then Return

        If Not ValidarPermisoGestion() Then Return

        Try

            Dim id As Integer

            If Not Integer.TryParse(Convert.ToString(e.CommandArgument), id) OrElse id <= 0 Then Return

            Dim dt As DataTable = Db.TablaSP("dbo.sp_ObtenerAplicacionPracticaPorId", Db.P("@AplicacionId", id), Db.P("@UsuarioActualId", UsuarioActualId))

            If dt.Rows.Count = 0 Then
                MostrarError("No se encontró la aplicación o no tiene permisos para consultarla.")
                Return
            End If

            If e.CommandName = "EditarAplicacion" Then

                CargarCombos()
                LimpiarFormulario()

                Dim r As DataRow = dt.Rows(0)

                hfAplicacionId.Value = id.ToString()

                SeleccionarValor(ddlPractica, r("PracticaId"))
                SeleccionarValor(ddlOportunidad, r("OportunidadId"))
                SeleccionarValor(ddlUsuario, r("UsuarioId"))

                ddlUsuario.Enabled = False

                txtResultado.Text = Convert.ToString(r("Resultado"))

                lblTituloModal.Text = "Editar aplicación de práctica"

                AbrirModal("abrirModalAplicacion")

            ElseIf e.CommandName = "EliminarAplicacion" Then

                hfEliminarId.Value = id.ToString()

                AbrirModal("abrirModalEliminarAplicacion")

            End If

        Catch ex As Exception

            MostrarError("Error al consultar la aplicación: " & ex.Message)

        End Try

    End Sub

    Protected Sub btnGuardar_Click(sender As Object, e As EventArgs)

        If Not ValidarPermisoGestion() Then Return

        Try

            lblErrorModal.Text = ""

            Dim practicaId As Integer, oportunidadId As Integer

            If Not Integer.TryParse(ddlPractica.SelectedValue, practicaId) OrElse practicaId <= 0 OrElse
               Not Integer.TryParse(ddlOportunidad.SelectedValue, oportunidadId) OrElse oportunidadId <= 0 Then

                lblErrorModal.Text = "Seleccione una práctica validada y una oportunidad."
                AbrirModal("abrirModalAplicacion")
                Return

            End If

            If txtResultado.Text.Trim().Length > 500 Then
                lblErrorModal.Text = "El resultado no puede superar los 500 caracteres."
                AbrirModal("abrirModalAplicacion")
                Return
            End If

            Dim id As Integer

            If hfAplicacionId.Value.Trim() <> "" Then

                If Not Integer.TryParse(hfAplicacionId.Value, id) OrElse id <= 0 Then
                    lblErrorModal.Text = "Identificador de aplicación no válido."
                    AbrirModal("abrirModalAplicacion")
                    Return
                End If

                Db.EjecutarSP("dbo.sp_ActualizarAplicacionPractica",
                    Db.P("@AplicacionId", id),
                    Db.P("@PracticaId", practicaId),
                    Db.P("@OportunidadId", oportunidadId),
                    Db.P("@Resultado", txtResultado.Text.Trim()),
                    Db.P("@UsuarioActualId", UsuarioActualId))

                MostrarOk("Aplicación actualizada correctamente.")

            Else

                Dim usuarioId As Integer

                If EsVendedor Then

                    usuarioId = UsuarioActualId

                Else

                    If Not Integer.TryParse(ddlUsuario.SelectedValue, usuarioId) OrElse usuarioId <= 0 Then
                        lblErrorModal.Text = "Seleccione el usuario que aplicó la práctica."
                        AbrirModal("abrirModalAplicacion")
                        Return
                    End If

                End If

                Db.EjecutarSP("dbo.sp_InsertarAplicacionPractica",
                    Db.P("@PracticaId", practicaId),
                    Db.P("@OportunidadId", oportunidadId),
                    Db.P("@UsuarioId", usuarioId),
                    Db.P("@Resultado", txtResultado.Text.Trim()),
                    Db.P("@UsuarioActualId", UsuarioActualId))

                MostrarOk("Aplicación registrada correctamente.")

            End If

            hfAplicacionId.Value = ""

            CargarAplicaciones()

        Catch ex As Exception

            lblErrorModal.Text = Server.HtmlEncode(ex.Message)

            AbrirModal("abrirModalAplicacion")

        End Try

    End Sub

    Protected Sub btnConfirmarEliminar_Click(sender As Object, e As EventArgs)

        If Not ValidarPermisoGestion() Then Return

        Try

            Dim id As Integer

            If Not Integer.TryParse(hfEliminarId.Value, id) OrElse id <= 0 Then
                MostrarError("Identificador de aplicación no válido.")
                Return
            End If

            Db.EjecutarSP("dbo.sp_EliminarAplicacionPractica",
                Db.P("@AplicacionId", id),
                Db.P("@UsuarioActualId", UsuarioActualId))

            hfEliminarId.Value = ""

            CargarAplicaciones()

            MostrarOk("Aplicación eliminada correctamente.")

        Catch ex As Exception

            MostrarError("No se pudo eliminar la aplicación: " & ex.Message)

        End Try

    End Sub

End Class