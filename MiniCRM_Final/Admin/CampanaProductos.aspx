<%@ Page Language="VB" AutoEventWireup="false" CodeBehind="CampanaProductos.aspx.vb" Inherits="Admin_CampanaProductos" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cph" runat="server">
  <h4 class="mb-3">Productos por campaña</h4>
  <div class="card card-body mb-4">
    <div class="row g-3 align-items-end">
      <div class="col-md-5"><label class="form-label">1. Campaña *</label>
        <asp:DropDownList ID="ddlCampana" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddlCampana_SelectedIndexChanged" /></div>
      <div class="col-md-5"><label class="form-label">2. Producto disponible *</label>
        <asp:DropDownList ID="ddlProducto" runat="server" CssClass="form-select" /></div>
      <div class="col-md-2">
        <asp:Button ID="btnAsociar" runat="server" Text="Asociar" CssClass="btn btn-primary w-100" OnClick="btnAsociar_Click" /></div>
    </div>
    <small class="text-muted mt-2">El segundo desplegable depende del primero: solo muestra productos activos que todavía no están en la campaña elegida.</small>
  </div>
  <asp:GridView ID="gv" runat="server" AutoGenerateColumns="False" CssClass="table table-striped bg-white" GridLines="None" OnRowCommand="gv_RowCommand" EmptyDataText="La campaña no tiene productos asociados.">
    <Columns>
      <asp:BoundField DataField="Nombre" HeaderText="Producto" />
      <asp:BoundField DataField="Precio" HeaderText="Precio (USD)" DataFormatString="{0:N2}" />
      <asp:TemplateField>
        <ItemTemplate>
          <asp:LinkButton runat="server" CommandName="Quitar" CommandArgument='<%# Eval("IdCampanaProducto") %>' Text="Quitar" CssClass="btn btn-sm btn-outline-danger" OnClientClick="return confirm('¿Quitar el producto de la campaña?');" />
        </ItemTemplate>
      </asp:TemplateField>
    </Columns>
  </asp:GridView>
</asp:Content>
