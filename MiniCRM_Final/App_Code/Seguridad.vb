
Imports System.Security.Cryptography

Public Class Seguridad

    Private Const Iteraciones As Integer = 10000

    Public Shared Sub Hashear(clave As String, ByRef sal As Byte(), ByRef hash As Byte())
        sal = New Byte(15) {}

        Using rng As New RNGCryptoServiceProvider()
            rng.GetBytes(sal)
        End Using

        hash = Calcular(clave, sal, Iteraciones)
    End Sub

    Public Shared Function Verificar(clave As String, sal As Byte(), hashGuardado As Byte()) As Boolean
        If sal Is Nothing OrElse hashGuardado Is Nothing Then Return False

        Dim calculado As Byte() = Calcular(clave, sal, Iteraciones)

        If hashGuardado.Length <> calculado.Length Then Return False

        Dim diferencia As Integer = 0

        For i As Integer = 0 To hashGuardado.Length - 1
            diferencia = diferencia Or (hashGuardado(i) Xor calculado(i))
        Next

        Return diferencia = 0
    End Function

    Private Shared Function Calcular(clave As String, sal As Byte(), iter As Integer) As Byte()
        Using kdf As New Rfc2898DeriveBytes(clave, sal, iter, HashAlgorithmName.SHA256)
            Return kdf.GetBytes(32)
        End Using
    End Function

End Class
