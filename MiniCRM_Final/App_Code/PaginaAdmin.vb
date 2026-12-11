Imports System.Collections.Generic
Imports System.Web.UI.WebControls

Public Class PaginaAdmin
    Inherits System.Web.UI.Page

    Protected ReadOnly Property UsuarioActualId As Integer
        Get
            Dim id As Integer
            Integer.TryParse(Convert.ToString(Session("UsuarioId")), id)
            Return id
        End Get
    End Property

    Protected ReadOnly Property RolActual As String
        Get
            Return Convert.ToString(Session("Rol")).Trim()
        End Get
    End Property

    Protected ReadOnly Property EsAdministrador As Boolean
        Get
            Return RolActual.Equals("Administrador", StringComparison.OrdinalIgnoreCase)
        End Get
    End Property

    Protected ReadOnly Property EsSupervisor As Boolean
        Get
            Return RolActual.Equals("Supervisor", StringComparison.OrdinalIgnoreCase)
        End Get
    End Property

    Protected ReadOnly Property EsVendedor As Boolean
        Get
            Return RolActual.Equals("Vendedor", StringComparison.OrdinalIgnoreCase)
        End Get
    End Property

    Protected ReadOnly Property PuedeGestionarPagina As Boolean
        Get
            Return Permisos.PuedeGestionar(RolActual, Request.AppRelativeCurrentExecutionFilePath)
        End Get
    End Property

    Protected Overrides Sub OnInit(e As EventArgs)

        If UsuarioActualId <= 0 OrElse Not Permisos.RolValido(RolActual) Then
            Response.Redirect("~/Login.aspx", True)
            Return
        End If

        If Not Permisos.PuedeAcceder(RolActual, Request.AppRelativeCurrentExecutionFilePath) Then
            Throw New System.Web.HttpException(403, "No tiene permisos para acceder a esta página.")
        End If

        MyBase.OnInit(e)

    End Sub

    Protected Sub MostrarOk(texto As String)
        Poner(Server.HtmlEncode(texto), "alert alert-success")
    End Sub

    Protected Sub MostrarError(texto As String)
        Poner(Server.HtmlEncode(texto), "alert alert-danger")
    End Sub

    Protected Sub MostrarErrores(errores As List(Of String))

        Dim sb As New System.Text.StringBuilder("<strong>Corrija lo siguiente:</strong><ul class='mb-0'>")

        For Each er As String In errores
            sb.Append("<li>").Append(Server.HtmlEncode(er)).Append("</li>")
        Next

        sb.Append("</ul>")

        Poner(sb.ToString(), "alert alert-danger")

    End Sub

    Private Sub Poner(html As String, css As String)

        Dim pnl As Panel = CType(Master.FindControl("pnlMensaje"), Panel)
        Dim lbl As Label = CType(Master.FindControl("lblMensaje"), Label)

        lbl.Text = html
        pnl.CssClass = css
        pnl.Visible = True

    End Sub

End Class