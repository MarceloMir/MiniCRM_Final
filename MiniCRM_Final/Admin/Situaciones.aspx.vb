
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports System.Linq
Imports System.Web.UI
Imports System.Web.UI.WebControls

Partial Public Class Admin_Situaciones
    Inherits PaginaAdmin

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            CargarSituaciones()
        End If
    End Sub

    '==========================================
    ' CARGAR SITUACIONES
    '==========================================
    Private Sub CargarSituaciones()

        Try
            Dim dt As DataTable = Db.TablaSP("dbo.sp_ObtenerSituaciones")
            Dim buscar As String = txtBuscar.Text.Trim()

            If buscar <> "" Then
                Dim filas = dt.AsEnumerable().Where(
                    Function(f) f("Nombre").ToString().IndexOf(buscar, StringComparison.OrdinalIgnoreCase) >= 0 OrElse
                                f("Descripcion").ToString().IndexOf(buscar, StringComparison.OrdinalIgnoreCase) >= 0
                )

                dt = If(filas.Any(), filas.CopyToDataTable(), dt.Clone())
            End If

            gvSituaciones.DataSource = dt
            gvSituaciones.DataBind()

        Catch ex As Exception
            System.Diagnostics.Trace.TraceError(ex.ToString())
            MostrarError("No se pudo cargar el listado de situaciones.")
        End Try

    End Sub

    '==========================================
    ' LIMPIAR FORMULARIO
    '==========================================
    Private Sub LimpiarFormulario()

        hfSituacionId.Value = ""
        txtNombre.Text = ""
        txtDescripcion.Text = ""
        ddlEstado.SelectedValue = "1"
        lblTituloModal.Text = "Nueva situación"

    End Sub

    Private Sub AbrirModalSituacion()
        ScriptManager.RegisterStartupScript(
            Page, Page.GetType(),
            "abrirSituacion",
            "abrirModalSituacion();", True
        )
    End Sub

    Private Sub AbrirModalEliminar()
        ScriptManager.RegisterStartupScript(
            Page, Page.GetType(),
            "abrirEliminarSituacion",
            "abrirModalEliminarSituacion();", True
        )
    End Sub

    '==========================================
    ' NUEVA SITUACIÓN
    '==========================================
    Protected Sub btnNuevo_Click(sender As Object, e As EventArgs)

        LimpiarFormulario()
        AbrirModalSituacion()

    End Sub

    '==========================================
    ' BUSCAR
    '==========================================
    Protected Sub btnBuscar_Click(sender As Object, e As EventArgs)
        CargarSituaciones()
    End Sub

    Protected Sub btnLimpiar_Click(sender As Object, e As EventArgs)
        txtBuscar.Text = ""
        CargarSituaciones()
    End Sub

    '==========================================
    ' EDITAR / ELIMINAR
    '==========================================
    Protected Sub gvSituaciones_RowCommand(sender As Object, e As GridViewCommandEventArgs)

        If e.CommandName <> "EditarSituacion" AndAlso
           e.CommandName <> "EliminarSituacion" Then Return

        Dim id As Integer

        If Not Integer.TryParse(Convert.ToString(e.CommandArgument), id) Then Return

        Try
            Dim dt As DataTable = Db.TablaSP(
                "dbo.sp_ObtenerSituacionPorId",
                Db.P("@SituacionId", id)
            )

            If dt.Rows.Count = 0 Then
                MostrarError("La situación no existe.")
                Return
            End If

            Dim f As DataRow = dt.Rows(0)

            If e.CommandName = "EditarSituacion" Then

                hfSituacionId.Value = id.ToString()
                txtNombre.Text = f("Nombre").ToString()
                txtDescripcion.Text = If(IsDBNull(f("Descripcion")), "", f("Descripcion").ToString())
                ddlEstado.SelectedValue = If(Convert.ToBoolean(f("Estado")), "1", "0")
                lblTituloModal.Text = "Editar situación"

                AbrirModalSituacion()

            Else

                hfEliminarId.Value = id.ToString()
                lblSituacionEliminar.Text = f("Nombre").ToString()

                AbrirModalEliminar()

            End If

        Catch ex As Exception
            System.Diagnostics.Trace.TraceError(ex.ToString())
            MostrarError("No se pudo consultar la situación.")
        End Try

    End Sub

    '==========================================
    ' GUARDAR
    '==========================================
    Protected Sub btnGuardar_Click(sender As Object, e As EventArgs)

        Try
            Dim id As Integer = 0
            Dim errores As New List(Of String)()

            Integer.TryParse(hfSituacionId.Value, id)

            Dim nombre As String = txtNombre.Text.Trim()
            Dim descripcion As String = txtDescripcion.Text.Trim()

            If nombre.Length < 2 OrElse nombre.Length > 100 Then
                errores.Add("El nombre debe tener entre 2 y 100 caracteres.")
            End If

            If descripcion.Length > 250 Then
                errores.Add("La descripción no puede superar 250 caracteres.")
            End If

            If errores.Count > 0 Then
                MostrarErrores(errores)
                AbrirModalSituacion()
                Return
            End If

            If id = 0 Then

                Db.EjecutarSP(
                    "dbo.sp_InsertarSituacion",
                    Db.P("@Nombre", nombre),
                    Db.P("@Descripcion", descripcion)
                )

            Else

                Db.EjecutarSP(
                    "dbo.sp_ActualizarSituacion",
                    Db.P("@SituacionId", id),
                    Db.P("@Nombre", nombre),
                    Db.P("@Descripcion", descripcion),
                    Db.P("@Estado", ddlEstado.SelectedValue = "1")
                )

            End If

            MostrarOk("Situación guardada correctamente.")
            hfSituacionId.Value = ""
            CargarSituaciones()

        Catch ex As SqlException When ex.Number = 50000
            MostrarError(ex.Message)
            AbrirModalSituacion()

        Catch ex As Exception
            System.Diagnostics.Trace.TraceError(ex.ToString())
            MostrarError("No se pudo guardar la situación.")
            AbrirModalSituacion()
        End Try

    End Sub

    '==========================================
    ' ELIMINAR
    '==========================================
    Protected Sub btnConfirmarEliminar_Click(sender As Object, e As EventArgs)

        Dim id As Integer

        If Not Integer.TryParse(hfEliminarId.Value, id) OrElse id <= 0 Then
            MostrarError("Seleccione una situación válida.")
            Return
        End If

        Try
            Db.EjecutarSP(
                "dbo.sp_EliminarSituacion",
                Db.P("@SituacionId", id)
            )

            hfEliminarId.Value = ""

            MostrarOk("Situación eliminada correctamente.")
            CargarSituaciones()

        Catch ex As SqlException When ex.Number = 50000 OrElse ex.Number = 547
            MostrarError("No se puede eliminar la situación porque tiene registros relacionados.")

        Catch ex As Exception
            System.Diagnostics.Trace.TraceError(ex.ToString())
            MostrarError("No se pudo eliminar la situación.")
        End Try

    End Sub

    '==========================================
    ' DECLARACIÓN MANUAL DE CONTROLES
    '==========================================
    Protected WithEvents hfSituacionId As Global.System.Web.UI.WebControls.HiddenField
    Protected WithEvents hfEliminarId As Global.System.Web.UI.WebControls.HiddenField

    Protected WithEvents txtBuscar As Global.System.Web.UI.WebControls.TextBox
    Protected WithEvents gvSituaciones As Global.System.Web.UI.WebControls.GridView

    Protected WithEvents btnNuevo As Global.System.Web.UI.WebControls.Button
    Protected WithEvents btnBuscar As Global.System.Web.UI.WebControls.Button
    Protected WithEvents btnLimpiar As Global.System.Web.UI.WebControls.Button

    Protected WithEvents lblTituloModal As Global.System.Web.UI.WebControls.Label
    Protected WithEvents txtNombre As Global.System.Web.UI.WebControls.TextBox
    Protected WithEvents txtDescripcion As Global.System.Web.UI.WebControls.TextBox
    Protected WithEvents ddlEstado As Global.System.Web.UI.WebControls.DropDownList
    Protected WithEvents btnGuardar As Global.System.Web.UI.WebControls.Button

    Protected WithEvents lblSituacionEliminar As Global.System.Web.UI.WebControls.Label
    Protected WithEvents btnConfirmarEliminar As Global.System.Web.UI.WebControls.Button

End Class
