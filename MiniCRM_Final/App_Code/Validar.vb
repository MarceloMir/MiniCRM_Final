Imports System.Globalization
Imports System.Text.RegularExpressions

' Validaciones de BACK-END. Se ejecutan en el servidor aunque el navegador sea manipulado.
Public Class Validar

    ' Cédula ecuatoriana: 10 dígitos, provincia 01-24 o 30, tercer dígito < 6 y dígito verificador (módulo 10).
    Public Shared Function Cedula(ced As String) As Boolean
        If ced Is Nothing OrElse Not Regex.IsMatch(ced, "^[0-9]{10}$") Then Return False
        Dim provincia As Integer = Integer.Parse(ced.Substring(0, 2))
        If (provincia < 1 OrElse provincia > 24) AndAlso provincia <> 30 Then Return False
        If Integer.Parse(ced.Substring(2, 1)) > 5 Then Return False
        Dim suma As Integer = 0
        For i As Integer = 0 To 8
            Dim d As Integer = Integer.Parse(ced.Substring(i, 1))
            If i Mod 2 = 0 Then          ' posiciones 1,3,5,7,9 se multiplican por 2
                d = d * 2
                If d > 9 Then d = d - 9
            End If
            suma = suma + d
        Next
        Dim digito As Integer = (10 - (suma Mod 10)) Mod 10
        Return digito = Integer.Parse(ced.Substring(9, 1))
    End Function

    Public Shared Function Nombre(s As String) As Boolean
        Return Not String.IsNullOrWhiteSpace(s) AndAlso Regex.IsMatch(s, "^[\p{L}][\p{L} '\-]{1,79}$")
    End Function

    Public Shared Function Correo(s As String) As Boolean
        Return Not String.IsNullOrWhiteSpace(s) AndAlso s.Length <= 120 AndAlso Regex.IsMatch(s, "^[^@\s]+@[^@\s]+\.[A-Za-z]{2,}$")
    End Function

    ' Teléfono Ecuador: móvil 09xxxxxxxx (10 dígitos) o convencional 0[2-7]xxxxxxx (9 dígitos).
    Public Shared Function Telefono(s As String) As Boolean
        Return Not String.IsNullOrWhiteSpace(s) AndAlso Regex.IsMatch(s, "^(09[0-9]{8}|0[2-7][0-9]{7})$")
    End Function

    ' Contraseña: mínimo 8 caracteres, al menos una letra y un número.
    Public Shared Function Clave(s As String) As Boolean
        Return Not String.IsNullOrEmpty(s) AndAlso s.Length >= 8 AndAlso s.Length <= 60 AndAlso Regex.IsMatch(s, "[A-Za-z]") AndAlso Regex.IsMatch(s, "[0-9]")
    End Function

    Public Shared Function Longitud(s As String, minimo As Integer, maximo As Integer) As Boolean
        If s Is Nothing Then Return False
        Return s.Trim().Length >= minimo AndAlso s.Trim().Length <= maximo
    End Function

    Public Shared Function LongitudOpcional(s As String, maximo As Integer) As Boolean
        If String.IsNullOrWhiteSpace(s) Then Return True
        Return s.Trim().Length <= maximo
    End Function

    ' Monto > 0, máximo 2 decimales y no mayor que "maximo". Acepta punto o coma decimal.
    Public Shared Function Monto(texto As String, ByRef valor As Decimal, maximo As Decimal) As Boolean
        valor = 0
        If String.IsNullOrWhiteSpace(texto) Then Return False
        Dim t As String = texto.Trim().Replace(",", ".")
        If Not Decimal.TryParse(t, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, valor) Then Return False
        If valor <= 0 OrElse valor > maximo Then Return False
        Return Math.Round(valor, 2) = valor
    End Function

End Class
