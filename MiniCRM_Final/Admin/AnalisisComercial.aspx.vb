Imports System
Imports System.Data
Imports System.Globalization
Imports System.Web.UI.WebControls

Partial Public Class Admin_AnalisisComercial
    Inherits PaginaAdmin

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load

        ConfigurarPermisos()

        If Not IsPostBack Then
            CargarCombos()
            ConsultarAnalisis()
        End If

    End Sub

    Private Sub ConfigurarPermisos()

        ddlVendedor.Enabled = Not EsVendedor

        If EsVendedor Then
            lblTituloComparativo.Text = "Mi desempeño comercial"
        Else
            lblTituloComparativo.Text = "Comparativo de vendedores"
        End If

    End Sub

    Private Sub CargarCombo(ddl As DropDownList, sp As String, texto As String, valor As String)

        ddl.DataSource = Db.TablaSP(sp, Db.P("@UsuarioActualId", UsuarioActualId))
        ddl.DataTextField = texto
        ddl.DataValueField = valor
        ddl.DataBind()
        ddl.Items.Insert(0, New ListItem("Todos", ""))

    End Sub

    Private Sub CargarCombos()
        Try

            If EsVendedor Then

                ddlVendedor.Items.Clear()
                ddlVendedor.Items.Add(New ListItem(Convert.ToString(Session("NombreUsuario")), UsuarioActualId.ToString()))
                ddlVendedor.SelectedValue = UsuarioActualId.ToString()
                ddlVendedor.Enabled = False

            Else

                CargarCombo(ddlVendedor, "dbo.sp_AnalisisComboVendedores", "Nombre", "UsuarioId")

            End If

            CargarCombo(ddlProducto, "dbo.sp_AnalisisComboProductos", "Nombre", "ProductoId")
            CargarCombo(ddlCampana, "dbo.sp_AnalisisComboCampanas", "Nombre", "CampanaId")
            CargarCombo(ddlSegmento, "dbo.sp_AnalisisComboSegmentos", "Nombre", "SegmentoId")
            CargarCombo(ddlSituacion, "dbo.sp_AnalisisComboSituaciones", "Nombre", "SituacionId")

        Catch ex As Exception

            MostrarError("Error al cargar filtros: " & ex.Message)

        End Try
    End Sub

    Private Function FechaFiltro(valor As String) As Object

        If String.IsNullOrWhiteSpace(valor) Then Return DBNull.Value

        Dim fecha As DateTime

        If Not DateTime.TryParseExact(valor, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, fecha) Then
            Throw New Exception("La fecha ingresada no es válida.")
        End If

        Return fecha.Date

    End Function

    Private Function IdFiltro(valor As String) As Object

        If String.IsNullOrWhiteSpace(valor) Then Return DBNull.Value

        Dim id As Integer

        If Not Integer.TryParse(valor, id) OrElse id <= 0 Then
            Throw New Exception("El filtro seleccionado no es válido.")
        End If

        Return id

    End Function

    Private Sub LimpiarResultados()

        lblOportunidades.Text = "0"
        lblGanadas.Text = "0"
        lblPerdidas.Text = "0"
        lblConversion.Text = "0.00%"
        lblMonto.Text = "0.00"
        lblDiasCierre.Text = "—"

        gvVendedores.DataSource = Nothing
        gvVendedores.DataBind()

        gvEfectividad.DataSource = Nothing
        gvEfectividad.DataBind()

    End Sub

    Private Sub ConsultarAnalisis()
        Try

            LimpiarResultados()

            Dim desde As Object = FechaFiltro(txtDesde.Text)
            Dim hasta As Object = FechaFiltro(txtHasta.Text)

            If Not IsDBNull(desde) AndAlso Not IsDBNull(hasta) AndAlso CDate(desde) > CDate(hasta) Then
                MostrarError("La fecha desde no puede ser mayor que la fecha hasta.")
                Return
            End If

            Dim vendedor As Object

            If EsVendedor Then
                vendedor = UsuarioActualId
            Else
                vendedor = IdFiltro(ddlVendedor.SelectedValue)
            End If

            Dim producto As Object = IdFiltro(ddlProducto.SelectedValue)
            Dim campana As Object = IdFiltro(ddlCampana.SelectedValue)
            Dim segmento As Object = IdFiltro(ddlSegmento.SelectedValue)
            Dim situacion As Object = IdFiltro(ddlSituacion.SelectedValue)

            Dim resumen As DataTable = Db.TablaSP("dbo.sp_AnalisisComercialResumen",
                Db.P("@FechaDesde", desde), Db.P("@FechaHasta", hasta),
                Db.P("@VendedorId", vendedor), Db.P("@ProductoId", producto),
                Db.P("@CampanaId", campana), Db.P("@SegmentoId", segmento),
                Db.P("@SituacionId", situacion),
                Db.P("@UsuarioActualId", UsuarioActualId))

            Dim vendedores As DataTable = Db.TablaSP("dbo.sp_AnalisisComercialVendedores",
                Db.P("@FechaDesde", desde), Db.P("@FechaHasta", hasta),
                Db.P("@VendedorId", vendedor), Db.P("@ProductoId", producto),
                Db.P("@CampanaId", campana), Db.P("@SegmentoId", segmento),
                Db.P("@SituacionId", situacion),
                Db.P("@UsuarioActualId", UsuarioActualId))

            Dim efectividad As DataTable = Db.TablaSP("dbo.sp_AnalisisEfectividadPracticas",
                Db.P("@FechaDesde", desde), Db.P("@FechaHasta", hasta),
                Db.P("@VendedorId", vendedor), Db.P("@ProductoId", producto),
                Db.P("@CampanaId", campana), Db.P("@SegmentoId", segmento),
                Db.P("@SituacionId", situacion),
                Db.P("@UsuarioActualId", UsuarioActualId))

            If resumen.Rows.Count > 0 Then

                Dim r As DataRow = resumen.Rows(0)

                lblOportunidades.Text = If(IsDBNull(r("TotalOportunidades")), "0", Convert.ToInt32(r("TotalOportunidades")).ToString("N0"))
                lblGanadas.Text = If(IsDBNull(r("Ganadas")), "0", Convert.ToInt32(r("Ganadas")).ToString("N0"))
                lblPerdidas.Text = If(IsDBNull(r("Perdidas")), "0", Convert.ToInt32(r("Perdidas")).ToString("N0"))
                lblConversion.Text = If(IsDBNull(r("Conversion")), "0.00", Convert.ToDecimal(r("Conversion")).ToString("N2")) & "%"
                lblMonto.Text = If(IsDBNull(r("MontoGanado")), "0.00", Convert.ToDecimal(r("MontoGanado")).ToString("N2"))
                lblDiasCierre.Text = If(IsDBNull(r("DiasCierre")), "—", Convert.ToDecimal(r("DiasCierre")).ToString("N2"))

            End If

            gvVendedores.DataSource = vendedores
            gvVendedores.DataBind()

            gvEfectividad.DataSource = efectividad
            gvEfectividad.DataBind()

        Catch ex As Exception

            LimpiarResultados()

            MostrarError("Error al consultar el análisis comercial: " & ex.Message)

        End Try
    End Sub

    Protected Sub btnConsultar_Click(sender As Object, e As EventArgs)

        ConsultarAnalisis()

    End Sub

    Protected Sub btnLimpiar_Click(sender As Object, e As EventArgs)

        txtDesde.Text = ""
        txtHasta.Text = ""

        If EsVendedor Then

            ddlVendedor.Items.Clear()
            ddlVendedor.Items.Add(New ListItem(Convert.ToString(Session("NombreUsuario")), UsuarioActualId.ToString()))
            ddlVendedor.SelectedValue = UsuarioActualId.ToString()
            ddlVendedor.Enabled = False

        Else

            If ddlVendedor.Items.Count > 0 Then ddlVendedor.SelectedIndex = 0

        End If

        If ddlProducto.Items.Count > 0 Then ddlProducto.SelectedIndex = 0
        If ddlCampana.Items.Count > 0 Then ddlCampana.SelectedIndex = 0
        If ddlSegmento.Items.Count > 0 Then ddlSegmento.SelectedIndex = 0
        If ddlSituacion.Items.Count > 0 Then ddlSituacion.SelectedIndex = 0

        ConsultarAnalisis()

    End Sub

End Class