
Imports System
Imports System.Data
Imports System.Linq
Imports System.Web.UI
Imports System.Web.UI.WebControls

Partial Public Class Admin_MejoresPracticas
    Inherits PaginaAdmin

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        ConfigurarPermisos()

        If Not IsPostBack Then
            CargarPracticas()
            If PuedeGestionarPagina Then CargarCombos()
        End If
    End Sub

    Private Sub ConfigurarPermisos()
        btnNuevo.Visible = PuedeGestionarPagina
        btnGuardar.Visible = PuedeGestionarPagina
        btnConfirmarEliminar.Visible = PuedeGestionarPagina
        ddlSupervisor.Enabled = EsAdministrador

        For Each columna As DataControlField In gvPracticas.Columns
            If columna.HeaderText = "Opciones" OrElse columna.HeaderText = "Validación" Then
                columna.Visible = PuedeGestionarPagina
            End If
        Next
    End Sub

    Private Function ValidarPermisoGestion() As Boolean
        If Not PuedeGestionarPagina Then
            MostrarError("No tiene permisos para realizar esta operación.")
            Return False
        End If
        Return True
    End Function

    Private Sub CargarPracticas()
        Try
            Dim dt As DataTable = Db.TablaSP("dbo.sp_ObtenerMejoresPracticas", Db.P("@UsuarioActualId", UsuarioActualId))
            Dim filtro As String = txtBuscar.Text.Trim()

            If filtro <> "" Then
                Dim filas = dt.AsEnumerable().Where(Function(r) String.Join(" ", New String() {
                Convert.ToString(r("Titulo")),
                Convert.ToString(r("Situacion")),
                Convert.ToString(r("Supervisor")),
                Convert.ToString(r("Estado")),
                Convert.ToString(r("Descripcion")),
                Convert.ToString(r("AccionesRecomendadas")),
                Convert.ToString(r("Segmento")),
                Convert.ToString(r("Producto"))
            }).IndexOf(filtro, StringComparison.OrdinalIgnoreCase) >= 0)

                dt = If(filas.Any(), filas.CopyToDataTable(), dt.Clone())
            End If

            gvPracticas.DataSource = dt
            gvPracticas.DataBind()

        Catch ex As Exception
            MostrarError("Error al cargar las mejores prácticas: " & ex.Message)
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
            CargarCombo(ddlSituacion, "dbo.sp_MejoresPracticasComboSituaciones", "Nombre", "SituacionId")
            If EsSupervisor Then
                ddlSupervisor.Items.Clear()
                ddlSupervisor.Items.Add(New ListItem(Convert.ToString(Session("NombreUsuario")), UsuarioActualId.ToString()))
                ddlSupervisor.Enabled = False
            Else
                CargarCombo(ddlSupervisor, "dbo.sp_MejoresPracticasComboSupervisores", "Nombre", "UsuarioId")
            End If
            CargarCombo(ddlSegmento, "dbo.sp_MejoresPracticasComboSegmentos", "Nombre", "SegmentoId")
            CargarCombo(ddlProducto, "dbo.sp_MejoresPracticasComboProductos", "Nombre", "ProductoId")

            ddlSegmento.Items(0).Text = "Todos los segmentos"
            ddlProducto.Items(0).Text = "Todos los productos"

        Catch ex As Exception
            MostrarError("Error al cargar los combos: " & ex.Message)
        End Try
    End Sub

    Private Sub LimpiarFormulario()
        hfPracticaId.Value = ""
        txtTitulo.Text = ""
        txtDescripcion.Text = ""
        txtAcciones.Text = ""
        lblErrorModal.Text = ""

        ddlSituacion.ClearSelection()
        If EsSupervisor Then
            ddlSupervisor.SelectedValue = UsuarioActualId.ToString()
        Else
            ddlSupervisor.ClearSelection()
        End If
        ddlSegmento.SelectedIndex = 0
        ddlProducto.SelectedIndex = 0

        ddlEstado.SelectedValue = "Pendiente"
    End Sub

    Private Sub AbrirModal(nombre As String)
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "modal" & Guid.NewGuid().ToString("N"), nombre & "();", True)
    End Sub

    Private Sub SeleccionarValor(ddl As DropDownList, valor As Object)
        Dim item As ListItem = ddl.Items.FindByValue(Convert.ToString(valor))
        If item Is Nothing Then
            ddl.Items.Add(New ListItem("Registro actual (inactivo)", Convert.ToString(valor)))
            item = ddl.Items.FindByValue(Convert.ToString(valor))
        End If
        ddl.ClearSelection()
        item.Selected = True
    End Sub

    Protected Function ObtenerClaseEstado(estado As String) As String
        Select Case estado.Trim().ToUpperInvariant()
            Case "VALIDADA"
                Return "badge bg-success"
            Case "RECHAZADA"
                Return "badge bg-danger"
            Case Else
                Return "badge bg-warning text-dark"
        End Select
    End Function

    Protected Sub btnNuevo_Click(sender As Object, e As EventArgs)
        If Not ValidarPermisoGestion() Then Return

        CargarCombos()
        LimpiarFormulario()
        lblTituloModal.Text = "Nueva práctica comercial"
        AbrirModal("abrirModalPractica")
    End Sub

    Protected Sub btnBuscar_Click(sender As Object, e As EventArgs)
        CargarPracticas()
    End Sub

    Protected Sub btnLimpiar_Click(sender As Object, e As EventArgs)
        txtBuscar.Text = ""
        CargarPracticas()
    End Sub

    Protected Sub gvPracticas_RowCommand(sender As Object, e As GridViewCommandEventArgs)
        If Not ValidarPermisoGestion() Then Return

        Try
            Dim id As Integer
            If Not Integer.TryParse(Convert.ToString(e.CommandArgument), id) Then Return

            If e.CommandName = "ValidarPractica" OrElse e.CommandName = "RechazarPractica" Then
                Try
                    If Not PuedeValidarPracticas() Then
                        MostrarError("No tiene permisos para validar o rechazar mejores prácticas.")
                        Exit Sub
                    End If

                    Dim practicaId As Integer
                    If Not Integer.TryParse(Convert.ToString(e.CommandArgument), practicaId) OrElse practicaId <= 0 Then
                        MostrarError("La práctica seleccionada no es válida.")
                        Exit Sub
                    End If

                    Dim usuarioId As Integer = Convert.ToInt32(Session("UsuarioId"))
                    Dim estado As String = If(e.CommandName = "ValidarPractica", "Validada", "Rechazada")

                    Db.EjecutarSP("dbo.sp_ValidarMejorPractica", Db.P("@PracticaId", practicaId), Db.P("@SupervisorId", usuarioId), Db.P("@Estado", estado))
                    MostrarOk("La práctica fue " & If(estado = "Validada", "validada", "rechazada") & " correctamente.")
                    CargarPracticas()
                Catch ex As Exception
                    MostrarError("Error al cambiar el estado de la práctica: " & ex.Message)
                End Try
                Exit Sub
            End If

            If e.CommandName = "EditarPractica" Then
                Dim dt As DataTable = Db.TablaSP("dbo.sp_ObtenerMejorPracticaPorId", Db.P("@PracticaId", id), Db.P("@UsuarioActualId", UsuarioActualId))
                If dt.Rows.Count = 0 Then
                    MostrarError("No se encontró la práctica comercial.")
                    Return
                End If
                CargarCombos()
                LimpiarFormulario()
                Dim r As DataRow = dt.Rows(0)
                hfPracticaId.Value = id.ToString()
                txtTitulo.Text = Convert.ToString(r("Titulo"))
                txtDescripcion.Text = Convert.ToString(r("Descripcion"))
                txtAcciones.Text = Convert.ToString(r("AccionesRecomendadas"))
                SeleccionarValor(ddlSituacion, r("SituacionId"))
                SeleccionarValor(ddlSupervisor, r("SupervisorId"))
                ddlSupervisor.Enabled = EsAdministrador
                SeleccionarValor(ddlSegmento, If(IsDBNull(r("SegmentoId")), "", r("SegmentoId")))
                SeleccionarValor(ddlProducto, If(IsDBNull(r("ProductoId")), "", r("ProductoId")))
                ddlEstado.SelectedValue = Convert.ToString(r("Estado")).Trim()
                lblTituloModal.Text = "Editar práctica comercial"
                AbrirModal("abrirModalPractica")

            ElseIf e.CommandName = "EliminarPractica" Then
                Dim dt As DataTable = Db.TablaSP("dbo.sp_ObtenerMejorPracticaPorId", Db.P("@PracticaId", id), Db.P("@UsuarioActualId", UsuarioActualId))
                If dt.Rows.Count = 0 Then
                    MostrarError("No se encontró la práctica comercial.")
                    Return
                End If
                hfEliminarId.Value = id.ToString()
                lblPracticaEliminar.Text = Server.HtmlEncode(Convert.ToString(dt.Rows(0)("Titulo")))
                AbrirModal("abrirModalEliminarPractica")
            End If
        Catch ex As Exception
            MostrarError("Error al consultar la práctica: " & ex.Message)
        End Try
    End Sub

    Protected Sub btnGuardar_Click(sender As Object, e As EventArgs)
        If Not ValidarPermisoGestion() Then Return

        Try
            lblErrorModal.Text = ""

            Dim situacionId As Integer, supervisorId As Integer
            Dim segmentoId As Integer, productoId As Integer

            If txtTitulo.Text.Trim() = "" OrElse txtDescripcion.Text.Trim() = "" OrElse txtAcciones.Text.Trim() = "" Then
                lblErrorModal.Text = "Complete título, descripción y acciones recomendadas."
                AbrirModal("abrirModalPractica")
                Return
            End If

            If Not Integer.TryParse(ddlSituacion.SelectedValue, situacionId) OrElse situacionId <= 0 OrElse
           Not Integer.TryParse(ddlSupervisor.SelectedValue, supervisorId) OrElse supervisorId <= 0 Then

                lblErrorModal.Text = "Seleccione una situación y un supervisor."
                AbrirModal("abrirModalPractica")
                Return
            End If

            If txtTitulo.Text.Trim().Length > 120 OrElse txtDescripcion.Text.Trim().Length > 500 OrElse txtAcciones.Text.Trim().Length > 500 Then
                lblErrorModal.Text = "Verifique las longitudes: título 120, descripción 500 y acciones 500 caracteres."
                AbrirModal("abrirModalPractica")
                Return
            End If

            Dim valorSegmento As Object = DBNull.Value
            Dim valorProducto As Object = DBNull.Value

            If ddlSegmento.SelectedValue <> "" Then
                If Not Integer.TryParse(ddlSegmento.SelectedValue, segmentoId) OrElse segmentoId <= 0 Then
                    lblErrorModal.Text = "Seleccione un segmento válido."
                    AbrirModal("abrirModalPractica")
                    Return
                End If
                valorSegmento = segmentoId
            End If

            If ddlProducto.SelectedValue <> "" Then
                If Not Integer.TryParse(ddlProducto.SelectedValue, productoId) OrElse productoId <= 0 Then
                    lblErrorModal.Text = "Seleccione un producto válido."
                    AbrirModal("abrirModalPractica")
                    Return
                End If
                valorProducto = productoId
            End If

            If EsSupervisor AndAlso hfPracticaId.Value.Trim() = "" Then supervisorId = UsuarioActualId

            Dim estado As String = ddlEstado.SelectedValue
            Dim id As Integer

            If Integer.TryParse(hfPracticaId.Value, id) AndAlso id > 0 Then

                Db.EjecutarSP("dbo.sp_ActualizarMejorPractica",
                Db.P("@PracticaId", id),
                Db.P("@SituacionId", situacionId),
                Db.P("@SupervisorId", supervisorId),
                Db.P("@Titulo", txtTitulo.Text.Trim()),
                Db.P("@Descripcion", txtDescripcion.Text.Trim()),
                Db.P("@AccionesRecomendadas", txtAcciones.Text.Trim()),
                Db.P("@Estado", estado),
                Db.P("@SegmentoId", valorSegmento),
                Db.P("@ProductoId", valorProducto),
                 Db.P("@UsuarioActualId", UsuarioActualId))

                MostrarOk("Práctica comercial actualizada correctamente.")

            Else

                Db.EjecutarSP("dbo.sp_InsertarMejorPractica",
                Db.P("@SituacionId", situacionId),
                Db.P("@SupervisorId", supervisorId),
                Db.P("@Titulo", txtTitulo.Text.Trim()),
                Db.P("@Descripcion", txtDescripcion.Text.Trim()),
                Db.P("@AccionesRecomendadas", txtAcciones.Text.Trim()),
                Db.P("@Estado", "Pendiente"),
                Db.P("@SegmentoId", valorSegmento),
                Db.P("@ProductoId", valorProducto),
                 Db.P("@UsuarioActualId", UsuarioActualId))

                MostrarOk("Práctica comercial registrada correctamente.")

            End If

            hfPracticaId.Value = ""
            CargarPracticas()

        Catch ex As Exception
            lblErrorModal.Text = Server.HtmlEncode(ex.Message)
            AbrirModal("abrirModalPractica")
        End Try
    End Sub

    Protected Sub btnConfirmarEliminar_Click(sender As Object, e As EventArgs)
        If Not ValidarPermisoGestion() Then Return

        Try
            Dim id As Integer
            If Not Integer.TryParse(hfEliminarId.Value, id) OrElse id <= 0 Then
                MostrarError("Identificador de práctica no válido.")
                Return
            End If
            Db.EjecutarSP("dbo.sp_EliminarMejorPractica", Db.P("@PracticaId", id), Db.P("@UsuarioActualId", UsuarioActualId))
            hfEliminarId.Value = ""
            CargarPracticas()
            MostrarOk("Práctica comercial eliminada correctamente.")
        Catch ex As Exception
            MostrarError("No se pudo eliminar la práctica: " & ex.Message)
        End Try
    End Sub

    Private Function PuedeValidarPracticas() As Boolean
        Try
            If Not PuedeGestionarPagina OrElse Session("UsuarioId") Is Nothing Then Return False

            Dim usuarioId As Integer
            If Not Integer.TryParse(Convert.ToString(Session("UsuarioId")), usuarioId) OrElse usuarioId <= 0 Then Return False

            Dim dt As DataTable = Db.TablaSP("dbo.sp_ConsultarPermisoValidacion", Db.P("@UsuarioId", usuarioId))

            If dt.Rows.Count = 0 OrElse IsDBNull(dt.Rows(0)("PuedeValidar")) Then Return False

            Return Convert.ToBoolean(dt.Rows(0)("PuedeValidar"))

        Catch ex As Exception
            System.Diagnostics.Trace.TraceError("Error al consultar permisos de mejores prácticas: " & ex.ToString())
            Return False
        End Try
    End Function

    Protected Sub gvPracticas_RowDataBound(sender As Object, e As GridViewRowEventArgs)
        If e.Row.RowType <> DataControlRowType.DataRow Then Exit Sub

        Dim permitir As Boolean = PuedeValidarPracticas()
        Dim estado As String = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "Estado")).Trim()

        Dim btnValidar As LinkButton = TryCast(e.Row.FindControl("btnValidar"), LinkButton)
        Dim btnRechazar As LinkButton = TryCast(e.Row.FindControl("btnRechazar"), LinkButton)

        Dim mostrar As Boolean = permitir AndAlso estado.Equals("Pendiente", StringComparison.OrdinalIgnoreCase)

        If btnValidar IsNot Nothing Then btnValidar.Visible = mostrar
        If btnRechazar IsNot Nothing Then btnRechazar.Visible = mostrar
    End Sub
End Class
