
Imports System.Data
Imports System.Data.SqlClient
Imports System.Globalization
Imports System.Linq
Imports System.Web.UI.WebControls

Partial Public Class Admin_Productos
    Inherits PaginaAdmin

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            CargarCategorias()
            CargarProductos()
        End If
    End Sub

    Private Sub CargarCategorias(Optional categoriaActual As Integer = 0)
        Dim dt As DataTable = Db.TablaSP("dbo.sp_ObtenerCategoriasProductos")

        Dim filas = dt.AsEnumerable().Where(Function(f) Convert.ToBoolean(f("Estado")) OrElse Convert.ToInt32(f("CategoriaId")) = categoriaActual)

        ddlCategoria.DataSource = If(filas.Any(), filas.CopyToDataTable(), dt.Clone())
        ddlCategoria.DataTextField = "Nombre"
        ddlCategoria.DataValueField = "CategoriaId"
        ddlCategoria.DataBind()
        ddlCategoria.Items.Insert(0, New ListItem("-- Seleccione categoría --", "0"))
    End Sub

    Private Sub CargarProductos()
        Try
            Dim dt As DataTable = Db.TablaSP("dbo.sp_ObtenerProductos")
            Dim buscar As String = txtBuscar.Text.Trim()

            If buscar <> "" Then
                Dim filas = dt.AsEnumerable().Where(Function(f) f("Nombre").ToString().IndexOf(buscar, StringComparison.OrdinalIgnoreCase) >= 0 OrElse f("Categoria").ToString().IndexOf(buscar, StringComparison.OrdinalIgnoreCase) >= 0)
                dt = If(filas.Any(), filas.CopyToDataTable(), dt.Clone())
            End If

            gvProductos.DataSource = dt
            gvProductos.DataBind()

        Catch ex As Exception
            System.Diagnostics.Trace.TraceError(ex.ToString())
            MostrarError("No se pudo cargar el listado de productos.")
        End Try
    End Sub

    Private Sub LimpiarFormulario()
        hfProductoId.Value = ""
        txtNombre.Text = ""
        txtDescripcion.Text = ""
        txtPrecio.Text = ""
        ddlEstado.SelectedValue = "1"
        lblTituloModal.Text = "Nuevo producto"
        CargarCategorias()
    End Sub

    Private Sub AbrirModalProducto()
        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "abrirProducto", "abrirModalProducto();", True)
    End Sub

    Private Sub AbrirModalEliminar()
        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "abrirEliminarProducto", "abrirModalEliminarProducto();", True)
    End Sub

    Protected Sub btnNuevo_Click(sender As Object, e As EventArgs)
        Try
            LimpiarFormulario()
            AbrirModalProducto()
        Catch ex As Exception
            MostrarError("No se pudo abrir el formulario.")
        End Try
    End Sub

    Protected Sub btnBuscar_Click(sender As Object, e As EventArgs)
        CargarProductos()
    End Sub

    Protected Sub btnLimpiar_Click(sender As Object, e As EventArgs)
        txtBuscar.Text = ""
        CargarProductos()
    End Sub

    Protected Sub gvProductos_RowCommand(sender As Object, e As GridViewCommandEventArgs)
        If e.CommandName <> "EditarProducto" AndAlso e.CommandName <> "EliminarProducto" Then Return

        Dim id As Integer
        If Not Integer.TryParse(Convert.ToString(e.CommandArgument), id) Then Return

        Try
            Dim dt As DataTable = Db.TablaSP("dbo.sp_ObtenerProductoPorId", Db.P("@ProductoId", id))

            If dt.Rows.Count = 0 Then
                MostrarError("El producto no existe.")
                Return
            End If

            Dim f As DataRow = dt.Rows(0)

            If e.CommandName = "EditarProducto" Then
                hfProductoId.Value = id.ToString()
                CargarCategorias(Convert.ToInt32(f("CategoriaId")))
                ddlCategoria.SelectedValue = f("CategoriaId").ToString()
                txtNombre.Text = f("Nombre").ToString()
                txtDescripcion.Text = If(IsDBNull(f("Descripcion")), "", f("Descripcion").ToString())
                txtPrecio.Text = Convert.ToDecimal(f("Precio")).ToString("0.00", CultureInfo.InvariantCulture)
                ddlEstado.SelectedValue = If(Convert.ToBoolean(f("Estado")), "1", "0")
                lblTituloModal.Text = "Editar producto"
                AbrirModalProducto()

            Else
                hfEliminarId.Value = id.ToString()
                lblProductoEliminar.Text = f("Nombre").ToString()
                AbrirModalEliminar()
            End If

        Catch ex As Exception
            System.Diagnostics.Trace.TraceError(ex.ToString())
            MostrarError("No se pudo consultar el producto.")
        End Try
    End Sub

    Protected Sub btnGuardar_Click(sender As Object, e As EventArgs)
        Try
            Dim id As Integer = 0
            Dim categoriaId As Integer = 0
            Dim precio As Decimal = 0D
            Dim errores As New List(Of String)()

            Integer.TryParse(hfProductoId.Value, id)
            Integer.TryParse(ddlCategoria.SelectedValue, categoriaId)

            Dim nombre As String = txtNombre.Text.Trim()
            Dim descripcion As String = txtDescripcion.Text.Trim()

            If categoriaId <= 0 Then errores.Add("Seleccione una categoría.")
            If Not Validar.Longitud(nombre, 2, 100) Then errores.Add("El nombre debe tener entre 2 y 100 caracteres.")
            If descripcion.Length > 250 Then errores.Add("La descripción no puede superar 250 caracteres.")

            If Not Decimal.TryParse(txtPrecio.Text.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, precio) OrElse precio < 0 Then
                errores.Add("Ingrese un precio válido. Utilice punto para los decimales.")
            End If

            If errores.Count > 0 Then
                MostrarErrores(errores)
                AbrirModalProducto()
                Return
            End If

            If id = 0 Then
                Db.EjecutarSP("dbo.sp_InsertarProducto", Db.P("@CategoriaId", categoriaId), Db.P("@Nombre", nombre), Db.P("@Descripcion", descripcion), Db.P("@Precio", precio))
            Else
                Db.EjecutarSP("dbo.sp_ActualizarProducto", Db.P("@ProductoId", id), Db.P("@CategoriaId", categoriaId), Db.P("@Nombre", nombre), Db.P("@Descripcion", descripcion), Db.P("@Precio", precio), Db.P("@Estado", ddlEstado.SelectedValue = "1"))
            End If

            MostrarOk("Producto guardado correctamente.")
            LimpiarFormulario()
            CargarProductos()

        Catch ex As SqlException When ex.Number >= 50201 AndAlso ex.Number <= 50206
            MostrarError(ex.Message)
            AbrirModalProducto()
        Catch ex As SqlException When ex.Number = 50000
            MostrarError(ex.Message)
            AbrirModalProducto()
        Catch ex As Exception
            System.Diagnostics.Trace.TraceError(ex.ToString())
            MostrarError("No se pudo guardar el producto.")
            AbrirModalProducto()
        End Try
    End Sub

    Protected Sub btnConfirmarEliminar_Click(sender As Object, e As EventArgs)
        Dim id As Integer

        If Not Integer.TryParse(hfEliminarId.Value, id) OrElse id <= 0 Then
            MostrarError("Seleccione un producto válido.")
            Return
        End If

        Try
            Db.EjecutarSP("dbo.sp_EliminarProducto", Db.P("@ProductoId", id))
            hfEliminarId.Value = ""
            MostrarOk("Producto eliminado correctamente.")
            CargarProductos()

        Catch ex As SqlException When ex.Number = 50205 OrElse ex.Number = 50206 OrElse ex.Number = 547
            MostrarError("No se puede eliminar el producto porque tiene registros relacionados.")
        Catch ex As SqlException When ex.Number = 50201
            MostrarError(ex.Message)
        Catch ex As Exception
            System.Diagnostics.Trace.TraceError(ex.ToString())
            MostrarError("No se pudo eliminar el producto.")
        End Try
    End Sub


    ' Identificadores
    Protected WithEvents hfProductoId As Global.System.Web.UI.WebControls.HiddenField
    Protected WithEvents hfEliminarId As Global.System.Web.UI.WebControls.HiddenField

    ' Buscador y listado
    Protected WithEvents txtBuscar As Global.System.Web.UI.WebControls.TextBox
    Protected WithEvents gvProductos As Global.System.Web.UI.WebControls.GridView

    ' Botones principales
    Protected WithEvents btnNuevo As Global.System.Web.UI.WebControls.Button
    Protected WithEvents btnBuscar As Global.System.Web.UI.WebControls.Button
    Protected WithEvents btnLimpiar As Global.System.Web.UI.WebControls.Button

    ' Controles del modal Nuevo / Editar
    Protected WithEvents lblTituloModal As Global.System.Web.UI.WebControls.Label
    Protected WithEvents ddlCategoria As Global.System.Web.UI.WebControls.DropDownList
    Protected WithEvents txtNombre As Global.System.Web.UI.WebControls.TextBox
    Protected WithEvents txtDescripcion As Global.System.Web.UI.WebControls.TextBox
    Protected WithEvents txtPrecio As Global.System.Web.UI.WebControls.TextBox
    Protected WithEvents ddlEstado As Global.System.Web.UI.WebControls.DropDownList
    Protected WithEvents btnGuardar As Global.System.Web.UI.WebControls.Button

    ' Controles del modal Eliminar
    Protected WithEvents lblProductoEliminar As Global.System.Web.UI.WebControls.Label
    Protected WithEvents btnConfirmarEliminar As Global.System.Web.UI.WebControls.Button


End Class
