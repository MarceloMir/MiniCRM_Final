Partial Class SiteMaster
    Inherits System.Web.UI.MasterPage

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load

        If Session("IdUsuario") Is Nothing OrElse
           Session("NombreUsuario") Is Nothing OrElse
           Session("Rol") Is Nothing Then

            Response.Redirect("~/Login.aspx", True)
            Return

        End If

        Dim rol As String = Convert.ToString(Session("Rol")).Trim()

        If Not Permisos.RolValido(rol) Then
            Response.Redirect("~/Login.aspx", True)
            Return
        End If

        lblUsuario.Text = Server.HtmlEncode(
            Convert.ToString(Session("NombreUsuario")) & " | " & rol
        )

        ConfigurarMenu(rol)

    End Sub

    Private Sub ConfigurarMenu(rol As String)

        lnkDashboard.Visible = Permisos.PuedeAcceder(rol, "Default.aspx")

        ' ADMINISTRACIÓN
        lnkUsuarios.Visible = Permisos.PuedeAcceder(rol, "Usuarios.aspx")
        lnkSegmentos.Visible = Permisos.PuedeAcceder(rol, "Segmentos.aspx")
        lnkClientes.Visible = Permisos.PuedeAcceder(rol, "Clientes.aspx")

        liAdministracion.Visible = lnkUsuarios.Visible OrElse
                                   lnkSegmentos.Visible OrElse
                                   lnkClientes.Visible

        ' CATÁLOGOS
        lnkProductos.Visible = Permisos.PuedeAcceder(rol, "Productos.aspx")
        lnkCampanas.Visible = Permisos.PuedeAcceder(rol, "Campanas.aspx")
        lnkCampanaProductos.Visible = Permisos.PuedeAcceder(rol, "CampanaProductos.aspx")
        lnkSituaciones.Visible = Permisos.PuedeAcceder(rol, "Situaciones.aspx")
        lnkAcciones.Visible = Permisos.PuedeAcceder(rol, "Acciones.aspx")

        liCatalogos.Visible = lnkProductos.Visible OrElse
                              lnkCampanas.Visible OrElse
                              lnkCampanaProductos.Visible OrElse
                              lnkSituaciones.Visible OrElse
                              lnkAcciones.Visible

        ' GESTIÓN COMERCIAL
        lnkOportunidades.Visible = Permisos.PuedeAcceder(rol, "Oportunidades.aspx")
        lnkInteracciones.Visible = Permisos.PuedeAcceder(rol, "Interacciones.aspx")
        lnkMejoresPracticas.Visible = Permisos.PuedeAcceder(rol, "MejoresPracticas.aspx")
        lnkAplicacionesPracticas.Visible = Permisos.PuedeAcceder(rol, "AplicacionesPracticas.aspx")
        lnkAnalisisComercial.Visible = Permisos.PuedeAcceder(rol, "AnalisisComercial.aspx")

        liGestion.Visible = lnkOportunidades.Visible OrElse
                            lnkInteracciones.Visible OrElse
                            lnkMejoresPracticas.Visible OrElse
                            lnkAplicacionesPracticas.Visible OrElse
                            lnkAnalisisComercial.Visible

    End Sub

    Protected Sub lnkSalir_Click(sender As Object, e As EventArgs)

        Session.Clear()
        Session.Abandon()

        If Request.Cookies("ASP.NET_SessionId") IsNot Nothing Then

            Dim cookie As New HttpCookie("ASP.NET_SessionId", "")

            cookie.Expires = DateTime.Now.AddDays(-1)
            cookie.HttpOnly = True
            cookie.Path = "/"

            Response.Cookies.Add(cookie)

        End If

        Response.Redirect("~/Login.aspx", False)
        Context.ApplicationInstance.CompleteRequest()

    End Sub

End Class