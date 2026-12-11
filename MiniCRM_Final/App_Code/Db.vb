Imports System.Data
Imports System.Data.SqlClient
Imports System.Configuration

' Acceso a datos: todas las consultas usan PARÁMETROS (evita inyección SQL).
Public Class Db

    Private Shared Function Cadena() As String
        Return ConfigurationManager.ConnectionStrings("MiniCRM").ConnectionString
    End Function

    ' Crea un parámetro; si el valor es Nothing guarda NULL en la base.
    Public Shared Function P(nombre As String, valor As Object) As SqlParameter
        If valor Is Nothing Then valor = DBNull.Value
        Return New SqlParameter(nombre, valor)
    End Function

    ' Devuelve Nothing (NULL) si el texto está vacío.
    Public Shared Function Nulo(texto As String) As Object
        If String.IsNullOrWhiteSpace(texto) Then Return Nothing
        Return texto.Trim()
    End Function

    ' SELECT que devuelve una tabla.
    Public Shared Function Tabla(sql As String, ParamArray ps() As SqlParameter) As DataTable
        Using cn As New SqlConnection(Cadena())
            Using da As New SqlDataAdapter(sql, cn)
                If ps IsNot Nothing Then da.SelectCommand.Parameters.AddRange(ps)
                Dim dt As New DataTable()
                da.Fill(dt)
                Return dt
            End Using
        End Using
    End Function

    ' INSERT / UPDATE / DELETE. Devuelve las filas afectadas.
    Public Shared Function Ejecutar(sql As String, ParamArray ps() As SqlParameter) As Integer
        Using cn As New SqlConnection(Cadena())
            Using cmd As New SqlCommand(sql, cn)
                If ps IsNot Nothing Then cmd.Parameters.AddRange(ps)
                cn.Open()
                Return cmd.ExecuteNonQuery()
            End Using
        End Using
    End Function

    ' SELECT que devuelve un solo valor (por ejemplo COUNT(*)).
    Public Shared Function Escalar(sql As String, ParamArray ps() As SqlParameter) As Object
        Using cn As New SqlConnection(Cadena())
            Using cmd As New SqlCommand(sql, cn)
                If ps IsNot Nothing Then cmd.Parameters.AddRange(ps)
                cn.Open()
                Return cmd.ExecuteScalar()
            End Using
        End Using
    End Function



    '========================================
    ' CONSULTAR PROCEDIMIENTO ALMACENADO
    ' DEVUELVE UN DATATABLE
    '========================================
    Public Shared Function TablaSP(nombreSP As String, ParamArray ps() As SqlParameter) As DataTable

        Using cn As New SqlConnection(Cadena())

            Using cmd As New SqlCommand(nombreSP, cn)

                cmd.CommandType = CommandType.StoredProcedure
                cmd.CommandTimeout = 60

                If ps IsNot Nothing AndAlso ps.Length > 0 Then
                    cmd.Parameters.AddRange(ps)
                End If

                Using da As New SqlDataAdapter(cmd)

                    Dim dt As New DataTable()
                    da.Fill(dt)

                    Return dt

                End Using

            End Using

        End Using

    End Function


    '========================================
    ' EJECUTAR PROCEDIMIENTO ALMACENADO
    ' INSERT / UPDATE / CAMBIO DE ESTADO
    '========================================
    Public Shared Function EjecutarSP(nombreSP As String, ParamArray ps() As SqlParameter) As Integer

        Using cn As New SqlConnection(Cadena())

            Using cmd As New SqlCommand(nombreSP, cn)

                cmd.CommandType = CommandType.StoredProcedure
                cmd.CommandTimeout = 60

                If ps IsNot Nothing AndAlso ps.Length > 0 Then
                    cmd.Parameters.AddRange(ps)
                End If

                cn.Open()

                Return cmd.ExecuteNonQuery()

            End Using

        End Using

    End Function


    '========================================
    ' PROCEDIMIENTO QUE DEVUELVE UN VALOR
    '========================================
    Public Shared Function EscalarSP(nombreSP As String, ParamArray ps() As SqlParameter) As Object

        Using cn As New SqlConnection(Cadena())

            Using cmd As New SqlCommand(nombreSP, cn)

                cmd.CommandType = CommandType.StoredProcedure
                cmd.CommandTimeout = 60

                If ps IsNot Nothing AndAlso ps.Length > 0 Then
                    cmd.Parameters.AddRange(ps)
                End If

                cn.Open()

                Return cmd.ExecuteScalar()

            End Using

        End Using

    End Function


End Class
