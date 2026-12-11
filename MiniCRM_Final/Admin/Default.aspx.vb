Imports System.Data

Partial Public Class Admin_Inicio
    Inherits PaginaAdmin

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load

        ConfigurarDashboard()

        If Not IsPostBack Then
            CargarDashboard()
        End If

    End Sub

    Private Sub ConfigurarDashboard()

        cardUsuarios.Visible = EsAdministrador
        cardClientes.Visible = EsAdministrador
        cardSegmentos.Visible = EsAdministrador
        cardProductos.Visible = EsAdministrador
        cardCampanas.Visible = EsAdministrador
        cardSituaciones.Visible = EsAdministrador
        cardAcciones.Visible = EsAdministrador

        If EsAdministrador Then

            lblTituloDashboard.Text = "Panel del Administrador"
            lblDescripcionDashboard.Text = "Administración general del sistema MiniCRM"
            lblMensajeDashboard.Text = "Desde este panel puedes administrar los catálogos, oportunidades e interacciones comerciales del sistema."

        ElseIf EsSupervisor Then

            lblTituloDashboard.Text = "Panel del Supervisor"
            lblDescripcionDashboard.Text = "Seguimiento y análisis del desempeño comercial"
            lblMensajeDashboard.Text = "Consulta los resultados comerciales, analiza el desempeño de los vendedores y gestiona las mejores prácticas."

        ElseIf EsVendedor Then

            lblTituloDashboard.Text = "Panel del Vendedor"
            lblDescripcionDashboard.Text = "Gestión y seguimiento de tus oportunidades comerciales"
            lblMensajeDashboard.Text = "Administra tus oportunidades, registra interacciones y consulta las mejores prácticas para mejorar tus resultados."

        End If

    End Sub

    Private Sub CargarDashboard()

        pnlErrorDashboard.Visible = False

        Try

            Dim dt As DataTable = Db.TablaSP("dbo.sp_DashboardPorRol", Db.P("@UsuarioId", UsuarioActualId))

            If dt.Rows.Count = 0 Then Return

            Dim r As DataRow = dt.Rows(0)

            If EsAdministrador Then

                lblUsuarios.Text = FormatearTotal(r("Usuarios"))
                lblClientes.Text = FormatearTotal(r("Clientes"))
                lblSegmentos.Text = FormatearTotal(r("Segmentos"))
                lblProductos.Text = FormatearTotal(r("Productos"))
                lblCampanas.Text = FormatearTotal(r("Campanas"))
                lblSituaciones.Text = FormatearTotal(r("Situaciones"))
                lblTotalAcciones.Text = FormatearTotal(r("Acciones"))

            End If

            lblTotalOportunidades.Text = FormatearTotal(r("Oportunidades"))
            lblTotalInteracciones.Text = FormatearTotal(r("Interacciones"))
            lblTotalPracticas.Text = FormatearTotal(r("Practicas"))
            lblTotalAplicaciones.Text = FormatearTotal(r("Aplicaciones"))

        Catch ex As Exception

            System.Diagnostics.Trace.TraceError("Error Dashboard MiniCRM: " & ex.ToString())
            lblErrorDashboard.Text = "No se pudo cargar la información del Dashboard."
            pnlErrorDashboard.Visible = True

        End Try

    End Sub

    Private Function FormatearTotal(valor As Object) As String

        If valor Is Nothing OrElse Convert.IsDBNull(valor) Then Return "0"

        Return Convert.ToInt32(valor).ToString("N0")

    End Function

End Class