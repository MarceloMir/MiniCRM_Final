Imports System.Data
Imports System.Data.SqlClient

Partial Public Class Admin_CampanaProductos
    Inherits PaginaAdmin

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            CargarCampanas()
            ' Si llegamos desde Campañas (?id=3) la campaña ya viene seleccionada
            Dim q As Integer
            If Integer.TryParse(Request.QueryString("id"), q) AndAlso ddlCampana.Items.FindByValue(q.ToString()) IsNot Nothing Then
                ddlCampana.SelectedValue = q.ToString()
            End If
            CargarDependientes()
        End If
    End Sub

    Private Sub CargarCampanas()
        ddlCampana.DataSource = Db.Tabla("SELECT IdCampana, Nombre FROM Campanas ORDER BY Nombre")
        ddlCampana.DataTextField = "Nombre"
        ddlCampana.DataValueField = "IdCampana"
        ddlCampana.DataBind()
        ddlCampana.Items.Insert(0, New ListItem("-- Seleccione una campaña --", "0"))
    End Sub

    ' CASCADA: al cambiar la campaña (padre) se vuelve a llenar el producto (hijo) y la tabla.
    Protected Sub ddlCampana_SelectedIndexChanged(sender As Object, e As EventArgs)
        CargarDependientes()
    End Sub

    Private Sub CargarDependientes()
        Dim idCampana As Integer = Integer.Parse(ddlCampana.SelectedValue)

        ddlProducto.DataSource = Db.Tabla("SELECT IdProducto, Nombre FROM Productos " &
                                          "WHERE Activo = 1 AND IdProducto NOT IN (SELECT IdProducto FROM Campana_Producto WHERE IdCampana = @c) " &
                                          "ORDER BY Nombre", Db.P("@c", idCampana))
        ddlProducto.DataTextField = "Nombre"
        ddlProducto.DataValueField = "IdProducto"
        ddlProducto.DataBind()
        ddlProducto.Items.Insert(0, New ListItem("-- Seleccione un producto --", "0"))
        ddlProducto.Enabled = idCampana > 0
        btnAsociar.Enabled = idCampana > 0

        gv.DataSource = Db.Tabla("SELECT cp.IdCampanaProducto, p.Nombre, p.Precio FROM Campana_Producto cp " &
                                 "INNER JOIN Productos p ON p.IdProducto = cp.IdProducto WHERE cp.IdCampana = @c ORDER BY p.Nombre", Db.P("@c", idCampana))
        gv.DataBind()
    End Sub

    Protected Sub btnAsociar_Click(sender As Object, e As EventArgs)
        Dim idCampana As Integer = Integer.Parse(ddlCampana.SelectedValue)
        Dim idProducto As Integer = Integer.Parse(ddlProducto.SelectedValue)
        Dim errores As New List(Of String)()

        ' ---- Validaciones de back-end ----
        If idCampana = 0 Then errores.Add("Seleccione una campaña.")
        If idProducto = 0 Then errores.Add("Seleccione un producto.")
        If errores.Count = 0 Then
            If Convert.ToInt32(Db.Escalar("SELECT COUNT(*) FROM Campanas WHERE IdCampana = @c", Db.P("@c", idCampana))) = 0 Then errores.Add("La campaña no existe.")
            If Convert.ToInt32(Db.Escalar("SELECT COUNT(*) FROM Productos WHERE IdProducto = @p AND Activo = 1", Db.P("@p", idProducto))) = 0 Then errores.Add("El producto no existe o está inactivo.")
            If Convert.ToInt32(Db.Escalar("SELECT COUNT(*) FROM Campana_Producto WHERE IdCampana = @c AND IdProducto = @p", Db.P("@c", idCampana), Db.P("@p", idProducto))) > 0 Then errores.Add("Ese producto ya está asociado a la campaña.")
        End If
        If errores.Count > 0 Then
            MostrarErrores(errores)
            CargarDependientes()
            Return
        End If

        Db.Ejecutar("INSERT INTO Campana_Producto(IdCampana, IdProducto) VALUES(@c, @p)", Db.P("@c", idCampana), Db.P("@p", idProducto))
        MostrarOk("Producto asociado a la campaña.")
        CargarDependientes()
    End Sub

    Protected Sub gv_RowCommand(sender As Object, e As GridViewCommandEventArgs)
        If e.CommandName = "Quitar" Then
            Dim id As Integer = Integer.Parse(e.CommandArgument.ToString())
            Try
                Db.Ejecutar("DELETE FROM Campana_Producto WHERE IdCampanaProducto = @id", Db.P("@id", id))
                MostrarOk("Producto quitado de la campaña.")
            Catch ex As SqlException When ex.Number = 547
                MostrarError("No se puede quitar: hay oportunidades registradas con este producto en la campaña.")
            End Try
            CargarDependientes()
        End If
    End Sub

    Protected WithEvents ddlCampana As Global.System.Web.UI.WebControls.DropDownList

    Protected WithEvents ddlProducto As Global.System.Web.UI.WebControls.DropDownList

    Protected WithEvents btnAsociar As Global.System.Web.UI.WebControls.Button

    Protected WithEvents gv As Global.System.Web.UI.WebControls.GridView
End Class
