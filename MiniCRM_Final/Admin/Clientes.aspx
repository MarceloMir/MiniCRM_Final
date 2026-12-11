
<%@ Page Title="Administración de clientes" Language="VB" MasterPageFile="~/Site.master" AutoEventWireup="false" CodeBehind="Clientes.aspx.vb" Inherits="MiniCRM_Final.Admin_Clientes" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cph" runat="server">

    <style>
        .clientes-header {
            display: flex;
            justify-content: space-between;
            align-items: center;
            gap: 15px;
            flex-wrap: wrap;
            margin-bottom: 22px;
        }

        .clientes-title {
            font-size: 24px;
            font-weight: 700;
            color: #1e293b;
            margin: 0;
        }

        .clientes-subtitle {
            color: #64748b;
            margin: 5px 0 0;
            font-size: 14px;
        }

        .clientes-card {
            background: #fff;
            border: 1px solid #e5eaf0;
            border-radius: 14px;
            overflow: hidden;
        }

        .clientes-toolbar {
            padding: 18px 20px;
            border-bottom: 1px solid #e5eaf0;
        }

        .clientes-table {
            margin-bottom: 0;
            vertical-align: middle;
        }

        .clientes-table thead th {
            background: #f8fafc;
            color: #475569;
            font-size: 13px;
            font-weight: 600;
            padding: 14px;
            white-space: nowrap;
        }

        .clientes-table tbody td {
            padding: 13px 14px;
            color: #334155;
            font-size: 14px;
        }

        .clientes-table tbody tr:hover {
            background: #f8fbff;
        }

        .estado-cliente {
            display: inline-block;
            border-radius: 20px;
            padding: 5px 11px;
            font-size: 12px;
            font-weight: 600;
        }

        .estado-activo {
            color: #15803d;
            background: #dcfce7;
        }

        .estado-inactivo {
            color: #64748b;
            background: #e2e8f0;
        }

        .cliente-modal .modal-content {
            border: 0;
            border-radius: 16px;
            overflow: hidden;
        }

        .cliente-modal .modal-header {
            background: #f8fafc;
            border-bottom: 1px solid #e5eaf0;
            padding: 20px 24px;
        }

        .cliente-modal .modal-body {
            padding: 24px;
        }

        .cliente-modal .modal-footer {
            padding: 15px 24px;
        }

        .cliente-modal .form-label {
            font-size: 13px;
            font-weight: 600;
            color: #475569;
        }

        .cliente-modal .form-control, .cliente-modal .form-select {
            border-radius: 8px;
        }

        .btn-accion {
            min-width: 72px;
        }
    </style>

    <asp:HiddenField ID="hfId" runat="server" />
    <asp:HiddenField ID="hfEliminarId" runat="server" />

    <!-- ENCABEZADO -->
    <div class="clientes-header">
        <div>
            <h4 class="clientes-title">Administración de clientes</h4>
            <p class="clientes-subtitle">Gestiona los clientes y sus segmentos.</p>
        </div>
        <asp:Button ID="btnNuevo" runat="server" Text="+ Nuevo cliente" CssClass="btn btn-primary px-4" OnClick="btnNuevo_Click" />
    </div>

    <!-- BUSCADOR Y LISTADO -->
    <div class="clientes-card shadow-sm">
        <div class="clientes-toolbar">
            <div class="row g-2 align-items-center">
                <div class="col-md-6">
                    <asp:TextBox ID="txtBuscar" runat="server" CssClass="form-control" placeholder="Buscar por nombre, cédula, correo o teléfono..." />
                </div>
                <div class="col-auto"><asp:Button ID="btnBuscar" runat="server" Text="Buscar" CssClass="btn btn-outline-primary" OnClick="btnBuscar_Click" /></div>
                <div class="col-auto"><asp:Button ID="btnLimpiarBusqueda" runat="server" Text="Limpiar" CssClass="btn btn-outline-secondary" OnClick="btnLimpiarBusqueda_Click" /></div>
            </div>
        </div>

        <div class="table-responsive">
            <asp:GridView ID="gv" runat="server" AutoGenerateColumns="False" CssClass="table clientes-table" GridLines="None" EmptyDataText="No se encontraron clientes." OnRowCommand="gv_RowCommand">
                <Columns>
                    <asp:BoundField DataField="ClienteId" HeaderText="ID" />
                    <asp:BoundField DataField="Nombres" HeaderText="Nombres" />
                    <asp:BoundField DataField="Apellidos" HeaderText="Apellidos" />
                    <asp:BoundField DataField="Cedula" HeaderText="Cédula" />
                    <asp:BoundField DataField="Correo" HeaderText="Correo" />
                    <asp:BoundField DataField="Telefono" HeaderText="Teléfono" />
                    <asp:BoundField DataField="Segmento" HeaderText="Segmento" />

                    <asp:TemplateField HeaderText="Estado">
                        <ItemTemplate>
                            <span class='<%# If(Convert.ToBoolean(Eval("Estado")), "estado-cliente estado-activo", "estado-cliente estado-inactivo") %>'>
                                <%# If(Convert.ToBoolean(Eval("Estado")), "Activo", "Inactivo") %>
                            </span>
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:BoundField DataField="FechaRegistro" HeaderText="Registro" DataFormatString="{0:dd/MM/yyyy}" HtmlEncode="False" />

                    <asp:TemplateField HeaderText="Acciones">
                        <ItemTemplate>
                            <div class="d-flex gap-2">
                                <asp:LinkButton runat="server" CommandName="Editar" CommandArgument='<%# Eval("ClienteId") %>' Text="Editar" CssClass="btn btn-sm btn-outline-primary btn-accion" />
                                <asp:LinkButton runat="server" CommandName="ConfirmarEliminar" CommandArgument='<%# Eval("ClienteId") %>' Text="Eliminar" CssClass="btn btn-sm btn-outline-danger btn-accion" />
                            </div>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </div>

    <!-- MODAL NUEVO / EDITAR -->
    <div class="modal fade cliente-modal" id="modalCliente" tabindex="-1" aria-hidden="true" data-bs-backdrop="static">
        <div class="modal-dialog modal-xl modal-dialog-centered">
            <div class="modal-content shadow">
                <div class="modal-header">
                    <div>
                        <h5 class="modal-title"><asp:Label ID="lblTitulo" runat="server" Text="Nuevo cliente" /></h5>
                        <small class="text-muted">Complete los datos del cliente.</small>
                    </div>
                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Cerrar"></button>
                </div>

                <div class="modal-body">
                    <div class="row g-3">
                        <div class="col-md-6">
                            <label class="form-label">Segmento *</label>
                            <asp:DropDownList ID="ddlSegmento" runat="server" CssClass="form-select" />
                        </div>
                        <div class="col-md-6">
                            <label class="form-label">Cédula</label>
                            <asp:TextBox ID="txtCedula" runat="server" CssClass="form-control" MaxLength="10" />
                        </div>
                        <div class="col-md-6">
                            <label class="form-label">Nombres *</label>
                            <asp:TextBox ID="txtNombres" runat="server" CssClass="form-control" MaxLength="80" />
                        </div>
                        <div class="col-md-6">
                            <label class="form-label">Apellidos *</label>
                            <asp:TextBox ID="txtApellidos" runat="server" CssClass="form-control" MaxLength="80" />
                        </div>
                        <div class="col-md-6">
                            <label class="form-label">Correo electrónico</label>
                            <asp:TextBox ID="txtCorreo" runat="server" TextMode="Email" CssClass="form-control" MaxLength="100" />
                        </div>
                        <div class="col-md-6">
                            <label class="form-label">Teléfono</label>
                            <asp:TextBox ID="txtTelefono" runat="server" CssClass="form-control" MaxLength="20" />
                        </div>
                        <div class="col-12">
                            <asp:CheckBox ID="chkActivo" runat="server" Text=" Cliente activo" Checked="true" />
                        </div>
                    </div>
                </div>

                <div class="modal-footer">
                    <button type="button" class="btn btn-light border" data-bs-dismiss="modal">Cancelar</button>
                    <asp:Button ID="btnGuardar" runat="server" Text="Guardar cliente" CssClass="btn btn-primary px-4" OnClick="btnGuardar_Click" />
                </div>
            </div>
        </div>
    </div>

    <!-- MODAL ELIMINAR -->
    <div class="modal fade cliente-modal" id="modalEliminarCliente" tabindex="-1" aria-hidden="true">
        <div class="modal-dialog modal-dialog-centered">
            <div class="modal-content shadow">
                <div class="modal-header">
                    <h5 class="modal-title text-danger">Confirmar eliminación</h5>
                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Cerrar"></button>
                </div>
                <div class="modal-body text-center py-4">
                    <div class="fs-1 text-danger mb-3">&#9888;</div>
                    <h5>¿Eliminar este cliente?</h5>
                    <p class="text-muted mb-2">Está a punto de eliminar definitivamente a:</p>
                    <strong><asp:Label ID="lblClienteEliminar" runat="server" /></strong>
                    <p class="text-muted small mt-3 mb-0">Si tiene oportunidades relacionadas, no podrá eliminarse.</p>
                </div>
                <div class="modal-footer justify-content-center">
                    <button type="button" class="btn btn-light border" data-bs-dismiss="modal">Cancelar</button>
                    <asp:Button ID="btnConfirmarEliminar" runat="server" Text="Eliminar definitivamente" CssClass="btn btn-danger" OnClick="btnConfirmarEliminar_Click" />
                </div>
            </div>
        </div>
    </div>

    <script type="text/javascript">
        function abrirModalCliente() {
            var modal = document.getElementById('modalCliente');
            if (!modal || typeof bootstrap === 'undefined') return;
            bootstrap.Modal.getOrCreateInstance(modal).show();
        }

        function abrirModalEliminarCliente() {
            var modal = document.getElementById('modalEliminarCliente');
            if (!modal || typeof bootstrap === 'undefined') return;
            bootstrap.Modal.getOrCreateInstance(modal).show();
        }
    </script>

</asp:Content>
