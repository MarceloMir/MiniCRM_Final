
Imports System
Imports System.Collections.Generic
Imports System.Data
Imports System.Data.SqlClient
Imports System.Linq
Imports System.Web.UI
Imports System.Web.UI.WebControls

Partial Public Class Admin_Acciones
    Inherits PaginaAdmin

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Not IsPostBack Then CargarAcciones()
    End Sub

    '==========================================
    ' CARGAR ACCIONES
    '==========================================
    Private Sub CargarAcciones()
        Try
            Dim dt As DataTable = Db.TablaSP("dbo.sp_ObtenerAcciones")
            Dim buscar As String = txtBuscar.Text.Trim()

            If buscar <> "" Then
                Dim filas = dt.AsEnumerable().Where(Function(f) f("Nombre").ToString().IndexOf(buscar, StringComparison.OrdinalIgnoreCase) >= 0 OrElse f("Descripcion").ToString().IndexOf(buscar, StringComparison.OrdinalIgnoreCase) >= 0)
                dt = If(filas.Any(), filas.CopyToDataTable(), dt.Clone())
            End If

            gvAcciones.DataSource = dt
            gvAcciones.DataBind()
        Catch ex As Exception
            System.Diagnostics.Trace.TraceError(ex.ToString())
            MostrarError("No se pudo cargar el listado de acciones.")
        End Try
    End Sub

    '==========================================
    ' LIMPIAR FORMULARIO
    '==========================================
    Private Sub LimpiarFormulario()
        hfAccionId.Value = ""
        txtNombre.Text = ""
        txtDescripcion.Text = ""
        ddlEstado.SelectedValue = "1"
        lblTituloModal.Text = "Nueva acción"
    End Sub

    Private Sub AbrirModalAccion()
        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "abrirAccion", "abrirModalAccion();", True)
    End Sub

    Private Sub AbrirModalEliminar()
        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "abrirEliminarAccion", "abrirModalEliminarAccion();", True)
    End Sub

    '==========================================
    ' NUEVO / BUSCAR / LIMPIAR
    '==========================================
    Protected Sub btnNuevo_Click(sender As Object, e As EventArgs)
        LimpiarFormulario()
        AbrirModalAccion()
    End Sub

    Protected Sub btnBuscar_Click(sender As Object, e As EventArgs)
        CargarAcciones()
    End Sub

    Protected Sub btnLimpiar_Click(sender As Object, e As EventArgs)
        txtBuscar.Text = ""
        CargarAcciones()
    End Sub

    '==========================================
    ' EDITAR / ELIMINAR
    '==========================================
    Protected Sub gvAcciones_RowCommand(sender As Object, e As GridViewCommandEventArgs)
        If e.CommandName <> "EditarAccion" AndAlso e.CommandName <> "EliminarAccion" Then Return

        Dim id As Integer
        If Not Integer.TryParse(Convert.ToString(e.CommandArgument), id) Then Return

        Try
            Dim dt As DataTable = Db.TablaSP("dbo.sp_ObtenerAccionPorId", Db.P("@AccionId", id))
            If dt.Rows.Count = 0 Then
                MostrarError("La acción no existe.")
                Return
            End If

            Dim f As DataRow = dt.Rows(0)
            If e.CommandName = "EditarAccion" Then
                hfAccionId.Value = id.ToString()
                txtNombre.Text = f("Nombre").ToString()
                txtDescripcion.Text = If(IsDBNull(f("Descripcion")), "", f("Descripcion").ToString())
                ddlEstado.SelectedValue = If(Convert.ToBoolean(f("Estado")), "1", "0")
                lblTituloModal.Text = "Editar acción"
                AbrirModalAccion()
            Else
                hfEliminarId.Value = id.ToString()
                lblAccionEliminar.Text = f("Nombre").ToString()
                AbrirModalEliminar()
            End If
        Catch ex As Exception
            System.Diagnostics.Trace.TraceError(ex.ToString())
            MostrarError("No se pudo consultar la acción.")
        End Try
    End Sub

    '==========================================
    ' GUARDAR
    '==========================================
    Protected Sub btnGuardar_Click(sender As Object, e As EventArgs)
        Try
            Dim id As Integer = 0
            Integer.TryParse(hfAccionId.Value, id)

            Dim nombre As String = txtNombre.Text.Trim()
            Dim descripcion As String = txtDescripcion.Text.Trim()
            Dim errores As New List(Of String)()

            If nombre.Length < 2 OrElse nombre.Length > 100 Then errores.Add("El nombre debe tener entre 2 y 100 caracteres.")
            If descripcion.Length > 250 Then errores.Add("La descripción no puede superar 250 caracteres.")

            If errores.Count > 0 Then
                MostrarErrores(errores)
                AbrirModalAccion()
                Return
            End If

            If id = 0 Then
                Db.EjecutarSP("dbo.sp_InsertarAccion", Db.P("@Nombre", nombre), Db.P("@Descripcion", descripcion))
            Else
                Db.EjecutarSP("dbo.sp_ActualizarAccion", Db.P("@AccionId", id), Db.P("@Nombre", nombre), Db.P("@Descripcion", descripcion), Db.P("@Estado", ddlEstado.SelectedValue = "1"))
            End If

            hfAccionId.Value = ""
            MostrarOk("Acción guardada correctamente.")
            CargarAcciones()
        Catch ex As SqlException When ex.Number = 50000
            MostrarError(ex.Message)
            AbrirModalAccion()
        Catch ex As Exception
            System.Diagnostics.Trace.TraceError(ex.ToString())
            MostrarError("No se pudo guardar la acción.")
            AbrirModalAccion()
        End Try
    End Sub

    '==========================================
    ' ELIMINAR
    '==========================================
    Protected Sub btnConfirmarEliminar_Click(sender As Object, e As EventArgs)
        Dim id As Integer
        If Not Integer.TryParse(hfEliminarId.Value, id) OrElse id <= 0 Then
            MostrarError("Seleccione una acción válida.")
            Return
        End If

        Try
            Db.EjecutarSP("dbo.sp_EliminarAccion", Db.P("@AccionId", id))
            hfEliminarId.Value = ""
            MostrarOk("Acción eliminada correctamente.")
            CargarAcciones()
        Catch ex As SqlException When ex.Number = 50000 OrElse ex.Number = 547
            MostrarError("No se puede eliminar la acción porque tiene interacciones relacionadas.")
        Catch ex As Exception
            System.Diagnostics.Trace.TraceError(ex.ToString())
            MostrarError("No se pudo eliminar la acción.")
        End Try
    End Sub

End Class
