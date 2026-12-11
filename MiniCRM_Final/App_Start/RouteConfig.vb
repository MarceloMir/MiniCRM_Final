Imports System.Web
Imports System.Web.Routing
Imports Microsoft.AspNet.FriendlyUrls
Imports Microsoft.AspNet.FriendlyUrls.Resolvers

Public Module RouteConfig

    Public Sub RegisterRoutes(routes As RouteCollection)

        Dim settings As New FriendlyUrlSettings()
        settings.AutoRedirectMode = RedirectMode.Permanent

        routes.EnableFriendlyUrls(settings, New SinMasterMovilResolver())

    End Sub

End Module

Public Class SinMasterMovilResolver
    Inherits WebFormsFriendlyUrlResolver

    Protected Overrides Function TrySetMobileMasterPage(httpContext As HttpContextBase, page As System.Web.UI.Page, mobileSuffix As String) As Boolean

        Return False

    End Function

End Class