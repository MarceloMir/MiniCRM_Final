
<%@ Page Title="Productos" Language="VB" MasterPageFile="~/Site.master" AutoEventWireup="false" CodeBehind="Productos.aspx.vb" Inherits="MiniCRM_Final.Admin_Productos" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cph" runat="server">

    <style>
        .productos-header {
            display: flex;
            justify-content: space-between;
            align-items: center;
            flex-wrap: wrap;
            gap: 15px;
            margin-bottom: 22px;
        }

        .productos-title {
            font-size: 24px;
            font-weight: 700;
            color: #1e293b;
            margin: 0;
        }

        .productos-subtitle {
            color: #64748b;
            font-size: 14px;
            margin-top: 5px;
        }

        .productos-card {
            background: #fff;
            border: 1px solid #e5eaf0;
            border-radius: 14px;
            overflow: hidden;
        }

        .productos-toolbar {
            padding: 18px 20px;
            border-bottom: 1px solid #e5eaf0;
        }

        .productos-table {
            margin-bottom: 0;
            vertical-align: middle;
        }

        .productos-table thead th {
            background: #f8fafc;
            color: #475569;
            font-size: 13px;
            font-weight: 600;
            padding: 14px;
        }

        .productos-table tbody td {
            padding: 13px 14px;
            font-size: 14px;
        }

        .producto-estado {
            display: inline-block;
            border-radius: 20px;
            padding: 5px 12px;
            font-size: 12px;
            font-weight: 600;
        }

        .producto-activo {
            background: #dcfce7;
            color: #15803d;
        }

        .producto-inactivo {
            background: #fee2e2;
            color: #b91c1c;
        }

        .producto-modal .modal-content {
            border: 0;
            border-radius: 15px;
            overflow: hidden;
        }

        .producto-modal .modal-header {
            background: #f8fafc;
            padding: 20px 24px;
        }

        .producto-modal .modal-body {
            padding: 24px;
        }

        .producto-modal .form-label {
            font-size: 13px;
            font-weight: 600;
            color: #475569;
        }
    </style>

    <asp:HiddenField ID="hfProductoId" runat="server" />
    <asp:HiddenField ID="hfEliminarId" runat="server" />

    <div class="productos-header">
        <div>
            <h4 class="productos-title">Administración de productos</h4>
            <div class="productos-subtitle">Gestiona los productos, sus categorías y precios.</div>
        </div>
        <asp:Button ID="btnNuevo" runat="server" Text="+ Nuevo producto" CssClass="btn btn-primary px-4" OnClick="btnNuevo_Click" />
    </div>

    <div class="productos-card shadow-sm">
        <div class="productos-toolbar">
            <div class="row g-2">
                <div class="col-md-6">
                    <asp:TextBox ID="txtBuscar" runat="server" CssClass="form-control" placeholder="Buscar producto o categoría..." />
                </div>
                <div class="col-auto">
                    <asp:Button ID="btnBuscar" runat="server" Text="Buscar" CssClass="btn btn-outline-primary" OnClick="btnBuscar_Click" />
                </div>
                <div class="col-auto">
                    <asp:Button ID="btnLimpiar" runat="server" Text="Limpiar" CssClass="btn btn-outline-secondary" OnClick="btnLimpiar_Click" />
                </div>
            </div>
        </div>

        <div class="table-responsive">
            <asp:GridView ID="gvProductos" runat="server" AutoGenerateColumns="False" GridLines="None" CssClass="table productos-table" EmptyDataText="No se encontraron productos." OnRowCommand="gvProductos_RowCommand">
                <Columns>
                    <asp:BoundField DataField="ProductoId" HeaderText="ID" />
                    <asp:BoundField DataField="Nombre" HeaderText="Producto" />
                    <asp:BoundField DataField="Categoria" HeaderText="Categoría" />
                    <asp:BoundField DataField="Descripcion" HeaderText="Descripción" />
                    <asp:BoundField DataField="Precio" HeaderText="Precio" DataFormatString="{0:N2}" HtmlEncode="False" />

                    <asp:TemplateField HeaderText="Estado">
                        <ItemTemplate>
                            <asp:Label ID="lblEstadoProducto" runat="server" Text='<%# If(Convert.ToBoolean(Eval("Estado")), "Activo", "Inactivo") %>' CssClass='<%# If(Convert.ToBoolean(Eval("Estado")), "producto-estado producto-activo", "producto-estado producto-inactivo") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Acciones">
                        <ItemTemplate>
                            <div class="d-flex gap-2">
                                <asp:LinkButton runat="server" Text="Editar" CommandName="EditarProducto" CommandArgument='<%# Eval("ProductoId") %>' CssClass="btn btn-sm btn-outline-primary" />
                                <asp:LinkButton runat="server" Text="Eliminar" CommandName="EliminarProducto" CommandArgument='<%# Eval("ProductoId") %>' CssClass="btn btn-sm btn-outline-danger" />
                            </div>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </div>

    <!-- MODAL NUEVO / EDITAR -->
    <div class="modal fade producto-modal" id="modalProducto" tabindex="-1" aria-hidden="true" data-bs-backdrop="static">
        <div class="modal-dialog modal-lg modal-dialog-centered">
            <div class="modal-content shadow">
                <div class="modal-header">
                    <h5 class="modal-title">
                        <asp:Label ID="lblTituloModal" runat="server" Text="Nuevo producto" />
                    </h5>
                    <button type="button" class="btn-close" data-bs-dismiss="modal"></button>
                </div>

                <div class="modal-body">
                    <div class="row g-3">
                        <div class="col-md-6">
                            <label class="form-label">Categoría *</label>
                            <asp:DropDownList ID="ddlCategoria" runat="server" CssClass="form-select" />
                        </div>

                        <div class="col-md-6">
                            <label class="form-label">Nombre *</label>
                            <asp:TextBox ID="txtNombre" runat="server" CssClass="form-control" MaxLength="100" />
                        </div>

                        <div class="col-md-12">
                            <label class="form-label">Descripción</label>
                            <asp:TextBox ID="txtDescripcion" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" MaxLength="250" />
                        </div>

                        <div class="col-md-6">
                            <label class="form-label">Precio *</label>
                            <asp:TextBox ID="txtPrecio" runat="server" CssClass="form-control" placeholder="0.00" />
                        </div>

                        <div class="col-md-6">
                            <label class="form-label">Estado</label>
                            <asp:DropDownList ID="ddlEstado" runat="server" CssClass="form-select">
                                <asp:ListItem Text="Activo" Value="1" />
                                <asp:ListItem Text="Inactivo" Value="0" />
                            </asp:DropDownList>
                        </div>
                    </div>
                </div>

                <div class="modal-footer">
                    <button type="button" class="btn btn-light border" data-bs-dismiss="modal">Cancelar</button>
                    <asp:Button ID="btnGuardar" runat="server" Text="Guardar producto" CssClass="btn btn-primary" OnClick="btnGuardar_Click" />
                </div>
            </div>
        </div>
    </div>

    <!-- MODAL ELIMINAR -->
    <div class="modal fade producto-modal" id="modalEliminarProducto" tabindex="-1" aria-hidden="true">
        <div class="modal-dialog modal-dialog-centered">
            <div class="modal-content shadow">
                <div class="modal-header">
                    <h5 class="modal-title text-danger">Eliminar producto</h5>
                    <button type="button" class="btn-close" data-bs-dismiss="modal"></button>
                </div>

                <div class="modal-body text-center py-4">
                    <h5>¿Deseas eliminar este producto?</h5>
                    <p class="text-muted">Esta acción no se puede deshacer.</p>
                    <strong><asp:Label ID="lblProductoEliminar" runat="server" /></strong>
                </div>

                <div class="modal-footer justify-content-center">
                    <button type="button" class="btn btn-light border" data-bs-dismiss="modal">Cancelar</button>
                    <asp:Button ID="btnConfirmarEliminar" runat="server" Text="Eliminar definitivamente" CssClass="btn btn-danger" OnClick="btnConfirmarEliminar_Click" />
                </div>
            </div>
        </div>
    </div>

    <script>
        function abrirModalProducto() {
            bootstrap.Modal.getOrCreateInstance(document.getElementById('modalProducto')).show();
        }

        function abrirModalEliminarProducto() {
            bootstrap.Modal.getOrCreateInstance(document.getElementById('modalEliminarProducto')).show();
        }
    </script>

</asp:Content>
