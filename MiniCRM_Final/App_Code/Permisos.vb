Imports System
Imports System.IO
Imports System.Collections.Generic

Public NotInheritable Class Permisos

    Private Sub New()
    End Sub

    Private Shared ReadOnly PaginasAdministrador As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase) From {
    "Default.aspx",
    "Usuarios.aspx",
    "Segmentos.aspx",
    "Clientes.aspx",
    "Productos.aspx",
    "Campanas.aspx",
    "CampanaProductos.aspx",
    "Situaciones.aspx",
    "Acciones.aspx",
    "Oportunidades.aspx",
    "Interacciones.aspx",
    "MejoresPracticas.aspx",
    "AplicacionesPracticas.aspx",
    "AnalisisComercial.aspx"
}

    Private Shared ReadOnly PaginasSupervisor As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase) From {
        "Default.aspx",
        "Oportunidades.aspx",
        "Interacciones.aspx",
        "MejoresPracticas.aspx",
        "AplicacionesPracticas.aspx",
        "AnalisisComercial.aspx"
    }

    Private Shared ReadOnly PaginasVendedor As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase) From {
        "Default.aspx",
        "Oportunidades.aspx",
        "Interacciones.aspx",
        "MejoresPracticas.aspx",
        "AplicacionesPracticas.aspx",
        "AnalisisComercial.aspx"
    }

    Public Shared Function RolValido(rol As String) As Boolean
        Select Case Convert.ToString(rol).Trim().ToUpperInvariant()
            Case "ADMINISTRADOR", "SUPERVISOR", "VENDEDOR"
                Return True
            Case Else
                Return False
        End Select
    End Function

    Public Shared Function PuedeAcceder(rol As String, pagina As String) As Boolean

        pagina = NormalizarPagina(pagina)

        Select Case Convert.ToString(rol).Trim().ToUpperInvariant()

            Case "ADMINISTRADOR"
                Return PaginasAdministrador.Contains(pagina)

            Case "SUPERVISOR"
                Return PaginasSupervisor.Contains(pagina)

            Case "VENDEDOR"
                Return PaginasVendedor.Contains(pagina)

            Case Else
                Return False

        End Select

    End Function

    Public Shared Function PuedeGestionar(rol As String, pagina As String) As Boolean

        pagina = NormalizarPagina(pagina)

        Select Case Convert.ToString(rol).Trim().ToUpperInvariant()

            Case "ADMINISTRADOR"
                Return PuedeAcceder(rol, pagina)

            Case "SUPERVISOR"
                Return pagina.Equals("MejoresPracticas.aspx", StringComparison.OrdinalIgnoreCase)

            Case "VENDEDOR"
                Select Case pagina.ToUpperInvariant()
                    Case "OPORTUNIDADES.ASPX", "INTERACCIONES.ASPX", "APLICACIONESPRACTICAS.ASPX"
                        Return True
                    Case Else
                        Return False
                End Select

            Case Else
                Return False

        End Select

    End Function

    Private Shared Function NormalizarPagina(pagina As String) As String

        pagina = Path.GetFileName(Convert.ToString(pagina).Trim())

        If pagina <> "" AndAlso Not Path.HasExtension(pagina) Then
            pagina &= ".aspx"
        End If

        Return pagina

    End Function

End Class