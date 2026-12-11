Partial Public Class _Default
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Session("IdUsuario") Is Nothing Then

            Response.Redirect("~/Login.aspx", False)
            Context.ApplicationInstance.CompleteRequest()
            Return
        End If

        Dim rol As String = Convert.ToString(Session("Rol")).Trim()

        If rol.Equals("Administrador",
                      StringComparison.OrdinalIgnoreCase) Then

            Response.Redirect("~/Admin/Default.aspx", False)

        Else

            Response.Redirect("~/Login.aspx", False)

        End If

        Context.ApplicationInstance.CompleteRequest()
        Return

    End Sub

End Class