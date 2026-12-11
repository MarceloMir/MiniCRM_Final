
Imports System.Data
Imports System.Data.SqlClient
Imports System.Linq
Imports System.Web.UI.WebControls

Partial Public Class Admin_Segmentos
    Inherits PaginaAdmin

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Not IsPostBack Then CargarGrid()
    End Sub

    Private Sub CargarGrid()
        Try
            Dim dt As DataTable = Db.TablaSP("dbo.sp_ObtenerSegmentos")
            Dim buscar As String = txtBuscar.Text.Trim()
            If buscar <> "" Then
                Dim filas = dt.AsEnumerable().Where(Function(f) f("Nombre").ToString().IndexOf(buscar, StringComparison.OrdinalIgnoreCase) >= 0 OrElse f("Descripcion").ToString().IndexOf(buscar, StringComparison.OrdinalIgnoreCase) >= 0)
                dt = If(filas.Any(), filas.CopyToDataTable(), dt.Clone())
            End If
            gv.DataSource = dt
            gv.DataBind()
        Catch ex As Exception
            System.Diagnostics.Trace.TraceError("Error al cargar segmentos: " & ex.ToString())
            MostrarError("No se pudo cargar el listado de segmentos.")
        End Try
    End Sub

    Private Sub Limpiar()
        hfId.Value = ""
        txtNombre.Text = ""
        txtDescripcion.Text = ""
        chkActivo.Checked = True
        lblTitulo.Text = "Nuevo segmento"
    End Sub

    Private Sub AbrirModalSegmento()
        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "abrirSegmento", "abrirModalSegmento();", True)
    End Sub

    Private Sub AbrirModalEliminar()
        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "abrirEliminarSegmento", "abrirModalEliminarSegmento();", True)
    End Sub

    Protected Sub btnNuevo_Click(sender As Object, e As EventArgs)
        Limpiar()
        AbrirModalSegmento()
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
        Dim nombre As String = txtNombre.Text.Trim()
        Dim descripcion As String = txtDescripcion.Text.Trim()
        Dim errores As New List(Of String)()

        Try
            If Not Validar.Longitud(nombre, 3, 50) Then errores.Add("El nombre es obligatorio (3 a 50 caracteres).")
            If Not Validar.LongitudOpcional(descripcion, 200) Then errores.Add("La descripción no puede superar 200 caracteres.")

            If errores.Count = 0 Then
                Dim repetidos As Integer = Convert.ToInt32(Db.EscalarSP("dbo.sp_ExisteSegmento", Db.P("@Nombre", nombre), Db.P("@SegmentoId", id)))
                If repetidos > 0 Then errores.Add("Ya existe un segmento con ese nombre.")
            End If

            If errores.Count > 0 Then
                MostrarErrores(errores)
                AbrirModalSegmento()
                Return
            End If

            If id = 0 Then
                Db.EjecutarSP("dbo.sp_InsertarSegmento", Db.P("@Nombre", nombre), Db.P("@Descripcion", Db.Nulo(descripcion)), Db.P("@Estado", chkActivo.Checked))
            Else
                Db.EjecutarSP("dbo.sp_ActualizarSegmento", Db.P("@SegmentoId", id), Db.P("@Nombre", nombre), Db.P("@Descripcion", Db.Nulo(descripcion)), Db.P("@Estado", chkActivo.Checked))
            End If

            MostrarOk("Segmento guardado correctamente.")
            Limpiar()
            CargarGrid()

        Catch ex As SqlException When ex.Number = 2627 OrElse ex.Number = 2601
            MostrarError("Ya existe un segmento con ese nombre.")
            AbrirModalSegmento()
        Catch ex As Exception
            System.Diagnostics.Trace.TraceError("Error al guardar segmento: " & ex.ToString())
            MostrarError("No se pudo guardar el segmento.")
            AbrirModalSegmento()
        End Try
    End Sub

    Protected Sub gv_RowCommand(sender As Object, e As GridViewCommandEventArgs)
        If e.CommandName <> "Editar" AndAlso e.CommandName <> "ConfirmarEliminar" Then Return

        Dim id As Integer
        If Not Integer.TryParse(Convert.ToString(e.CommandArgument), id) Then
            MostrarError("Identificador de segmento inválido.")
            Return
        End If

        Try
            Dim dt As DataTable = Db.TablaSP("dbo.sp_ObtenerSegmentoPorId", Db.P("@SegmentoId", id))
            If dt.Rows.Count = 0 Then
                MostrarError("El segmento no existe.")
                Return
            End If

            Dim f As DataRow = dt.Rows(0)

            If e.CommandName = "Editar" Then
                hfId.Value = id.ToString()
                txtNombre.Text = f("Nombre").ToString()
                txtDescripcion.Text = f("Descripcion").ToString()
                chkActivo.Checked = Convert.ToBoolean(f("Estado"))
                lblTitulo.Text = "Editar segmento"
                AbrirModalSegmento()
            ElseIf e.CommandName = "ConfirmarEliminar" Then
                hfEliminarId.Value = id.ToString()
                lblSegmentoEliminar.Text = Server.HtmlEncode(f("Nombre").ToString())
                AbrirModalEliminar()
            End If

        Catch ex As Exception
            System.Diagnostics.Trace.TraceError("Error al consultar segmento: " & ex.ToString())
            MostrarError("No se pudo consultar el segmento.")
        End Try
    End Sub

    Protected Sub btnConfirmarEliminar_Click(sender As Object, e As EventArgs)
        Dim id As Integer
        If Not Integer.TryParse(hfEliminarId.Value, id) OrElse id <= 0 Then
            MostrarError("Seleccione un segmento válido.")
            Return
        End If

        Try
            Db.EjecutarSP("dbo.sp_EliminarSegmento", Db.P("@SegmentoId", id))
            hfEliminarId.Value = ""
            MostrarOk("Segmento eliminado correctamente.")
            Limpiar()
            CargarGrid()

        Catch ex As SqlException When ex.Number = 50012
            MostrarError("El segmento no existe.")
        Catch ex As SqlException When ex.Number = 50013 OrElse ex.Number = 547
            MostrarError("No se puede eliminar este segmento porque tiene clientes relacionados. Puede desactivarlo desde Editar.")
        Catch ex As Exception
            System.Diagnostics.Trace.TraceError("Error al eliminar segmento: " & ex.ToString())
            MostrarError("No se pudo eliminar el segmento.")
        End Try
    End Sub

    Protected WithEvents hfId As Global.System.Web.UI.WebControls.HiddenField
    Protected WithEvents hfEliminarId As Global.System.Web.UI.WebControls.HiddenField
    Protected WithEvents lblTitulo As Global.System.Web.UI.WebControls.Label
    Protected WithEvents lblSegmentoEliminar As Global.System.Web.UI.WebControls.Label
    Protected WithEvents txtNombre As Global.System.Web.UI.WebControls.TextBox
    Protected WithEvents txtDescripcion As Global.System.Web.UI.WebControls.TextBox
    Protected WithEvents txtBuscar As Global.System.Web.UI.WebControls.TextBox
    Protected WithEvents chkActivo As Global.System.Web.UI.WebControls.CheckBox
    Protected WithEvents btnNuevo As Global.System.Web.UI.WebControls.Button
    Protected WithEvents btnBuscar As Global.System.Web.UI.WebControls.Button
    Protected WithEvents btnLimpiarBusqueda As Global.System.Web.UI.WebControls.Button
    Protected WithEvents btnGuardar As Global.System.Web.UI.WebControls.Button
    Protected WithEvents btnConfirmarEliminar As Global.System.Web.UI.WebControls.Button
    Protected WithEvents gv As Global.System.Web.UI.WebControls.GridView

End Class
