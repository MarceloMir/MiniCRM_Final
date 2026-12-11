
<%@ Page Title="Acciones comerciales" Language="VB" MasterPageFile="~/Site.master" AutoEventWireup="false" CodeBehind="Acciones.aspx.vb" Inherits="MiniCRM_Final.Admin_Acciones" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cph" runat="server">
    <style>
        .acciones-header { display:flex; justify-content:space-between; align-items:center; flex-wrap:wrap; gap:15px; margin-bottom:22px; }
        .acciones-title { font-size:24px; font-weight:700; color:#1e293b; margin:0; }
        .acciones-subtitle { color:#64748b; font-size:14px; margin-top:5px; }
        .acciones-card { background:#fff; border:1px solid #e5eaf0; border-radius:14px; overflow:hidden; }
        .acciones-toolbar { padding:18px 20px; border-bottom:1px solid #e5eaf0; }
        .acciones-table { margin-bottom:0; vertical-align:middle; }
        .acciones-table thead th { background:#f8fafc; color:#475569; font-size:13px; font-weight:600; padding:14px; }
        .acciones-table tbody td { padding:13px 14px; font-size:14px; }
        .acciones-estado { display:inline-block; border-radius:20px; padding:5px 12px; font-size:12px; font-weight:600; }
        .acciones-activa { background:#dcfce7; color:#15803d; }
        .acciones-inactiva { background:#fee2e2; color:#b91c1c; }
        .acciones-modal .modal-content { border:0; border-radius:15px; overflow:hidden; }
        .acciones-modal .modal-header { background:#f8fafc; padding:20px 24px; }
        .acciones-modal .modal-body { padding:24px; }
        .acciones-modal .form-label { font-size:13px; font-weight:600; color:#475569; }
    </style>

    <asp:HiddenField ID="hfAccionId" runat="server" />
    <asp:HiddenField ID="hfEliminarId" runat="server" />

    <div class="acciones-header">
        <div>
            <h4 class="acciones-title">Acciones comerciales</h4>
            <div class="acciones-subtitle">Administra las acciones utilizadas por los vendedores.</div>
        </div>
        <asp:Button ID="btnNuevo" runat="server" Text="+ Nueva acción" CssClass="btn btn-primary px-4" OnClick="btnNuevo_Click" />
    </div>

    <div class="acciones-card shadow-sm">
        <div class="acciones-toolbar">
            <div class="row g-2">
                <div class="col-md-6">
                    <asp:TextBox ID="txtBuscar" runat="server" CssClass="form-control" placeholder="Buscar acción comercial..." />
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
            <asp:GridView ID="gvAcciones" runat="server" AutoGenerateColumns="False" GridLines="None" CssClass="table acciones-table" EmptyDataText="No se encontraron acciones comerciales." OnRowCommand="gvAcciones_RowCommand">
                <Columns>
                    <asp:BoundField DataField="AccionId" HeaderText="ID" />
                    <asp:BoundField DataField="Nombre" HeaderText="Acción comercial" />
                    <asp:BoundField DataField="Descripcion" HeaderText="Descripción" />
                    <asp:TemplateField HeaderText="Estado">
                        <ItemTemplate>
                            <asp:Label runat="server" Text='<%# If(Convert.ToBoolean(Eval("Estado")), "Activa", "Inactiva") %>' CssClass='<%# If(Convert.ToBoolean(Eval("Estado")), "acciones-estado acciones-activa", "acciones-estado acciones-inactiva") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Acciones">
                        <ItemTemplate>
                            <div class="d-flex gap-2">
                                <asp:LinkButton runat="server" Text="Editar" CommandName="EditarAccion" CommandArgument='<%# Eval("AccionId") %>' CssClass="btn btn-sm btn-outline-primary" CausesValidation="false" />
                                <asp:LinkButton runat="server" Text="Eliminar" CommandName="EliminarAccion" CommandArgument='<%# Eval("AccionId") %>' CssClass="btn btn-sm btn-outline-danger" CausesValidation="false" />
                            </div>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </div>

    <!-- MODAL NUEVA / EDITAR -->
    <div class="modal fade acciones-modal" id="modalAccion" tabindex="-1" aria-hidden="true" data-bs-backdrop="static">
        <div class="modal-dialog modal-dialog-centered">
            <div class="modal-content shadow">
                <div class="modal-header">
                    <h5 class="modal-title"><asp:Label ID="lblTituloModal" runat="server" Text="Nueva acción" /></h5>
                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Cerrar"></button>
                </div>
                <div class="modal-body">
                    <div class="row g-3">
                        <div class="col-12">
                            <label class="form-label">Nombre *</label>
                            <asp:TextBox ID="txtNombre" runat="server" CssClass="form-control" MaxLength="100" />
                        </div>
                        <div class="col-12">
                            <label class="form-label">Descripción</label>
                            <asp:TextBox ID="txtDescripcion" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" />
                        </div>
                        <div class="col-md-6">
                            <label class="form-label">Estado</label>
                            <asp:DropDownList ID="ddlEstado" runat="server" CssClass="form-select">
                                <asp:ListItem Text="Activa" Value="1" />
                                <asp:ListItem Text="Inactiva" Value="0" />
                            </asp:DropDownList>
                        </div>
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-light border" data-bs-dismiss="modal">Cancelar</button>
                    <asp:Button ID="btnGuardar" runat="server" Text="Guardar acción" CssClass="btn btn-primary" OnClick="btnGuardar_Click" />
                </div>
            </div>
        </div>
    </div>

    <!-- MODAL ELIMINAR -->
    <div class="modal fade acciones-modal" id="modalEliminarAccion" tabindex="-1" aria-hidden="true">
        <div class="modal-dialog modal-dialog-centered">
            <div class="modal-content shadow">
                <div class="modal-header">
                    <h5 class="modal-title text-danger">Eliminar acción</h5>
                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Cerrar"></button>
                </div>
                <div class="modal-body text-center py-4">
                    <h5>¿Deseas eliminar esta acción?</h5>
                    <p class="text-muted">Esta acción no se puede deshacer.</p>
                    <strong><asp:Label ID="lblAccionEliminar" runat="server" /></strong>
                </div>
                <div class="modal-footer justify-content-center">
                    <button type="button" class="btn btn-light border" data-bs-dismiss="modal">Cancelar</button>
                    <asp:Button ID="btnConfirmarEliminar" runat="server" Text="Eliminar definitivamente" CssClass="btn btn-danger" OnClick="btnConfirmarEliminar_Click" />
                </div>
            </div>
        </div>
    </div>

    <script>
        function abrirModalAccion() {
            bootstrap.Modal.getOrCreateInstance(document.getElementById('modalAccion')).show();
        }
        function abrirModalEliminarAccion() {
            bootstrap.Modal.getOrCreateInstance(document.getElementById('modalEliminarAccion')).show();
        }
    </script>
</asp:Content>
