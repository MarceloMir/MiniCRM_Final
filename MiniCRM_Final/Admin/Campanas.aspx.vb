
Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports System.Globalization
Imports System.Linq
Imports System.Web.UI
Imports System.Web.UI.WebControls

Partial Public Class Admin_Campanas
    Inherits PaginaAdmin

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            CargarCampanas()
        End If
    End Sub

    '==========================================
    ' CARGAR PRODUCTOS
    '==========================================
    Private Sub CargarProductos(Optional productoActual As Integer = 0)

        Dim dt As DataTable = Db.TablaSP("dbo.sp_ObtenerProductos")

        Dim filas = dt.AsEnumerable().Where(
            Function(f) Convert.ToBoolean(f("Estado")) OrElse
                        Convert.ToInt32(f("ProductoId")) = productoActual
        )

        ddlProducto.DataSource = If(filas.Any(), filas.CopyToDataTable(), dt.Clone())
        ddlProducto.DataTextField = "Nombre"
        ddlProducto.DataValueField = "ProductoId"
        ddlProducto.DataBind()

        ddlProducto.Items.Insert(0, New ListItem("-- Campaña general --", "0"))

    End Sub

    '==========================================
    ' CARGAR CAMPAÑAS
    '==========================================
    Private Sub CargarCampanas()

        Try
            Dim dt As DataTable = Db.TablaSP("dbo.sp_ObtenerCampanas")
            Dim buscar As String = txtBuscar.Text.Trim()

            If buscar <> "" Then

                Dim filas = dt.AsEnumerable().Where(
                    Function(f) f("Nombre").ToString().IndexOf(buscar, StringComparison.OrdinalIgnoreCase) >= 0 OrElse
                                f("Producto").ToString().IndexOf(buscar, StringComparison.OrdinalIgnoreCase) >= 0
                )

                dt = If(filas.Any(), filas.CopyToDataTable(), dt.Clone())

            End If

            gvCampanas.DataSource = dt
            gvCampanas.DataBind()

        Catch ex As Exception
            System.Diagnostics.Trace.TraceError(ex.ToString())
            MostrarError("No se pudo cargar el listado de campañas.")
        End Try

    End Sub

    '==========================================
    ' LIMPIAR FORMULARIO
    '==========================================
    Private Sub LimpiarFormulario()

        hfCampanaId.Value = ""
        txtNombre.Text = ""
        txtDescripcion.Text = ""
        txtFechaInicio.Text = Date.Today.ToString("yyyy-MM-dd")
        txtFechaFin.Text = Date.Today.ToString("yyyy-MM-dd")
        ddlEstado.SelectedValue = "1"
        lblTituloModal.Text = "Nueva campaña"

        CargarProductos()

    End Sub

    Private Sub AbrirModalCampana()
        ScriptManager.RegisterStartupScript(
            Page, Page.GetType(),
            "abrirCampana",
            "abrirModalCampana();", True
        )
    End Sub

    Private Sub AbrirModalEliminar()
        ScriptManager.RegisterStartupScript(
            Page, Page.GetType(),
            "abrirEliminarCampana",
            "abrirModalEliminarCampana();", True
        )
    End Sub

    '==========================================
    ' NUEVA CAMPAÑA
    '==========================================
    Protected Sub btnNuevo_Click(sender As Object, e As EventArgs)

        Try
            LimpiarFormulario()
            AbrirModalCampana()

        Catch ex As Exception
            System.Diagnostics.Trace.TraceError(ex.ToString())
            MostrarError("No se pudo abrir el formulario.")
        End Try

    End Sub

    '==========================================
    ' BUSCAR
    '==========================================
    Protected Sub btnBuscar_Click(sender As Object, e As EventArgs)
        CargarCampanas()
    End Sub

    Protected Sub btnLimpiar_Click(sender As Object, e As EventArgs)
        txtBuscar.Text = ""
        CargarCampanas()
    End Sub

    '==========================================
    ' EDITAR / ELIMINAR
    '==========================================
    Protected Sub gvCampanas_RowCommand(sender As Object, e As GridViewCommandEventArgs)

        If e.CommandName <> "EditarCampana" AndAlso
           e.CommandName <> "EliminarCampana" Then Return

        Dim id As Integer

        If Not Integer.TryParse(Convert.ToString(e.CommandArgument), id) Then Return

        Try
            Dim dt As DataTable = Db.TablaSP(
                "dbo.sp_ObtenerCampanaPorId",
                Db.P("@CampanaId", id)
            )

            If dt.Rows.Count = 0 Then
                MostrarError("La campaña no existe.")
                Return
            End If

            Dim f As DataRow = dt.Rows(0)

            If e.CommandName = "EditarCampana" Then

                hfCampanaId.Value = id.ToString()

                Dim productoId As Integer = 0

                If Not IsDBNull(f("ProductoId")) Then
                    productoId = Convert.ToInt32(f("ProductoId"))
                End If

                CargarProductos(productoId)

                ddlProducto.SelectedValue = productoId.ToString()
                txtNombre.Text = f("Nombre").ToString()
                txtDescripcion.Text = If(IsDBNull(f("Descripcion")), "", f("Descripcion").ToString())
                txtFechaInicio.Text = Convert.ToDateTime(f("FechaInicio")).ToString("yyyy-MM-dd")
                txtFechaFin.Text = Convert.ToDateTime(f("FechaFin")).ToString("yyyy-MM-dd")
                ddlEstado.SelectedValue = If(Convert.ToBoolean(f("Estado")), "1", "0")
                lblTituloModal.Text = "Editar campaña"

                AbrirModalCampana()

            Else

                hfEliminarId.Value = id.ToString()
                lblCampanaEliminar.Text = f("Nombre").ToString()

                AbrirModalEliminar()

            End If

        Catch ex As Exception
            System.Diagnostics.Trace.TraceError(ex.ToString())
            MostrarError("No se pudo consultar la campaña.")
        End Try

    End Sub

    '==========================================
    ' GUARDAR
    '==========================================
    Protected Sub btnGuardar_Click(sender As Object, e As EventArgs)

        Try
            Dim id As Integer = 0
            Dim productoId As Integer = 0
            Dim fechaInicio As DateTime
            Dim fechaFin As DateTime

            Dim errores As New List(Of String)()

            Integer.TryParse(hfCampanaId.Value, id)
            Integer.TryParse(ddlProducto.SelectedValue, productoId)

            Dim nombre As String = txtNombre.Text.Trim()
            Dim descripcion As String = txtDescripcion.Text.Trim()

            If nombre.Length < 2 OrElse nombre.Length > 100 Then
                errores.Add("El nombre debe tener entre 2 y 100 caracteres.")
            End If

            If descripcion.Length > 250 Then
                errores.Add("La descripción no puede superar 250 caracteres.")
            End If

            Dim fechaInicioValida As Boolean = DateTime.TryParseExact(
                txtFechaInicio.Text,
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                fechaInicio
            )

            Dim fechaFinValida As Boolean = DateTime.TryParseExact(
                txtFechaFin.Text,
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                fechaFin
            )

            If Not fechaInicioValida Then
                errores.Add("Ingrese una fecha inicial válida.")
            End If

            If Not fechaFinValida Then
                errores.Add("Ingrese una fecha final válida.")
            End If

            If fechaInicioValida AndAlso fechaFinValida AndAlso fechaFin < fechaInicio Then
                errores.Add("La fecha final no puede ser anterior a la inicial.")
            End If

            If errores.Count > 0 Then
                MostrarErrores(errores)
                AbrirModalCampana()
                Return
            End If

            Dim producto As Object = If(
                productoId = 0,
                CType(DBNull.Value, Object),
                CType(productoId, Object)
            )

            If id = 0 Then

                Db.EjecutarSP(
                    "dbo.sp_InsertarCampana",
                    Db.P("@ProductoId", producto),
                    Db.P("@Nombre", nombre),
                    Db.P("@Descripcion", descripcion),
                    Db.P("@FechaInicio", fechaInicio),
                    Db.P("@FechaFin", fechaFin)
                )

            Else

                Db.EjecutarSP(
                    "dbo.sp_ActualizarCampana",
                    Db.P("@CampanaId", id),
                    Db.P("@ProductoId", producto),
                    Db.P("@Nombre", nombre),
                    Db.P("@Descripcion", descripcion),
                    Db.P("@FechaInicio", fechaInicio),
                    Db.P("@FechaFin", fechaFin),
                    Db.P("@Estado", ddlEstado.SelectedValue = "1")
                )

            End If

            MostrarOk("Campaña guardada correctamente.")
            hfCampanaId.Value = ""
            CargarCampanas()

        Catch ex As SqlException When ex.Number = 50000
            MostrarError(ex.Message)
            AbrirModalCampana()

        Catch ex As Exception
            System.Diagnostics.Trace.TraceError(ex.ToString())
            MostrarError("No se pudo guardar la campaña.")
            AbrirModalCampana()
        End Try

    End Sub

    '==========================================
    ' ELIMINAR
    '==========================================
    Protected Sub btnConfirmarEliminar_Click(sender As Object, e As EventArgs)

        Dim id As Integer

        If Not Integer.TryParse(hfEliminarId.Value, id) OrElse id <= 0 Then
            MostrarError("Seleccione una campaña válida.")
            Return
        End If

        Try
            Db.EjecutarSP(
                "dbo.sp_EliminarCampana",
                Db.P("@CampanaId", id)
            )

            hfEliminarId.Value = ""

            MostrarOk("Campaña eliminada correctamente.")
            CargarCampanas()

        Catch ex As SqlException When ex.Number = 50000 OrElse ex.Number = 547
            MostrarError("No se puede eliminar la campaña porque tiene oportunidades relacionadas.")

        Catch ex As Exception
            System.Diagnostics.Trace.TraceError(ex.ToString())
            MostrarError("No se pudo eliminar la campaña.")
        End Try

    End Sub

    '==========================================
    ' DECLARACIÓN MANUAL DE CONTROLES
    '==========================================
    Protected WithEvents hfCampanaId As Global.System.Web.UI.WebControls.HiddenField
    Protected WithEvents hfEliminarId As Global.System.Web.UI.WebControls.HiddenField

    Protected WithEvents txtBuscar As Global.System.Web.UI.WebControls.TextBox
    Protected WithEvents gvCampanas As Global.System.Web.UI.WebControls.GridView

    Protected WithEvents btnNuevo As Global.System.Web.UI.WebControls.Button
    Protected WithEvents btnBuscar As Global.System.Web.UI.WebControls.Button
    Protected WithEvents btnLimpiar As Global.System.Web.UI.WebControls.Button

    Protected WithEvents lblTituloModal As Global.System.Web.UI.WebControls.Label
    Protected WithEvents ddlProducto As Global.System.Web.UI.WebControls.DropDownList
    Protected WithEvents txtNombre As Global.System.Web.UI.WebControls.TextBox
    Protected WithEvents txtDescripcion As Global.System.Web.UI.WebControls.TextBox
    Protected WithEvents txtFechaInicio As Global.System.Web.UI.WebControls.TextBox
    Protected WithEvents txtFechaFin As Global.System.Web.UI.WebControls.TextBox
    Protected WithEvents ddlEstado As Global.System.Web.UI.WebControls.DropDownList
    Protected WithEvents btnGuardar As Global.System.Web.UI.WebControls.Button

    Protected WithEvents lblCampanaEliminar As Global.System.Web.UI.WebControls.Label
    Protected WithEvents btnConfirmarEliminar As Global.System.Web.UI.WebControls.Button

End Class
