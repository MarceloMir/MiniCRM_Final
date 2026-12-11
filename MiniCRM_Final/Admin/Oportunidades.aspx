<%@ Page Title="Oportunidades" Language="VB" MasterPageFile="~/Site.master" AutoEventWireup="false" CodeBehind="Oportunidades.aspx.vb" Inherits="MiniCRM_Final.Admin_Oportunidades" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cph" runat="server">

    <style>
        .oportunidades-header {
            display: flex;
            justify-content: space-between;
            align-items: center;
            gap: 15px;
            flex-wrap: wrap;
            margin-bottom: 22px;
        }

        .oportunidades-title {
            font-size: 24px;
            font-weight: 700;
            color: #1e293b;
            margin: 0;
        }

        .oportunidades-subtitle {
            color: #64748b;
            margin: 5px 0 0;
            font-size: 14px;
        }

        .oportunidades-card {
            background: #fff;
            border: 1px solid #e5eaf0;
            border-radius: 14px;
            overflow: hidden;
        }

        .oportunidades-toolbar {
            padding: 18px 20px;
            border-bottom: 1px solid #e5eaf0;
        }

        .oportunidades-table {
            margin-bottom: 0;
            vertical-align: middle;
        }

            .oportunidades-table thead th {
                background: #f8fafc;
                color: #475569;
                font-size: 13px;
                font-weight: 600;
                padding: 14px;
                white-space: nowrap;
            }

            .oportunidades-table tbody td {
                padding: 13px 14px;
                color: #334155;
                font-size: 14px;
            }

            .oportunidades-table tbody tr:hover {
                background: #f8fbff;
            }

        .estado-oportunidad {
            display: inline-block;
            border-radius: 20px;
            padding: 5px 11px;
            font-size: 12px;
            font-weight: 600;
            white-space: nowrap;
        }

        .estado-nueva {
            color: #2563eb;
            background: #dbeafe;
        }

        .estado-seguimiento {
            color: #7c3aed;
            background: #ede9fe;
        }

        .estado-negociacion {
            color: #b45309;
            background: #fef3c7;
        }

        .estado-ganada {
            color: #15803d;
            background: #dcfce7;
        }

        .estado-perdida {
            color: #b91c1c;
            background: #fee2e2;
        }

        .oportunidad-modal .modal-content {
            border: 0;
            border-radius: 16px;
            overflow: hidden;
        }

        .oportunidad-modal .modal-header {
            background: #f8fafc;
            border-bottom: 1px solid #e5eaf0;
            padding: 20px 24px;
        }

        .oportunidad-modal .modal-body {
            padding: 24px;
        }

        .oportunidad-modal .modal-footer {
            padding: 15px 24px;
        }

        .oportunidad-modal .form-label {
            font-size: 13px;
            font-weight: 600;
            color: #475569;
        }

        .oportunidad-modal .form-control, .oportunidad-modal .form-select {
            border-radius: 8px;
        }

        .btn-accion {
            min-width: 72px;
        }
    </style>

    <asp:HiddenField ID="hfId" runat="server" />
    <asp:HiddenField ID="hfEliminarId" runat="server" />

    <!-- ENCABEZADO -->
    <div class="oportunidades-header">
        <div>
            <h4 class="oportunidades-title">
                <asp:Label ID="lblTituloPagina" runat="server" Text="Oportunidades comerciales" />
            </h4>
            <p class="oportunidades-subtitle">Registra y realiza seguimiento a las oportunidades comerciales.</p>
        </div>
        <asp:Button ID="btnNuevo" runat="server" Text="+ Nueva oportunidad" CssClass="btn btn-primary px-4" OnClick="btnNuevo_Click" />
    </div>

    <!-- BUSCADOR -->
    <div class="oportunidades-card shadow-sm">
        <div class="oportunidades-toolbar">
            <div class="row g-2 align-items-center">
                <div class="col-md-6">
                    <asp:TextBox ID="txtBuscar" runat="server" CssClass="form-control" placeholder="Buscar por oportunidad, cliente, producto o vendedor..." />
                </div>
                <div class="col-auto">
                    <asp:Button ID="btnBuscar" runat="server" Text="Buscar" CssClass="btn btn-outline-primary" OnClick="btnBuscar_Click" />
                </div>
                <div class="col-auto">
                    <asp:Button ID="btnLimpiarBusqueda" runat="server" Text="Limpiar" CssClass="btn btn-outline-secondary" OnClick="btnLimpiarBusqueda_Click" />
                </div>
            </div>
        </div>

        <!-- LISTADO -->
        <div class="table-responsive">
            <asp:GridView ID="gv" runat="server" AutoGenerateColumns="False" CssClass="table oportunidades-table" GridLines="None" EmptyDataText="No se encontraron oportunidades." OnRowCommand="gv_RowCommand">
                <Columns>
                    <asp:BoundField DataField="OportunidadId" HeaderText="ID" />
                    <asp:BoundField DataField="Nombre" HeaderText="Oportunidad" />

                    <asp:BoundField DataField="Cliente" HeaderText="Cliente" />
                    <asp:BoundField DataField="Producto" HeaderText="Producto" />
                    <asp:BoundField DataField="Vendedor" HeaderText="Vendedor" />
                    <asp:BoundField DataField="Campana" HeaderText="Campaña" />
                    <asp:BoundField DataField="Monto" HeaderText="Monto" DataFormatString="{0:N2}" HtmlEncode="False" />
                    <asp:TemplateField HeaderText="Estado">
                        <ItemTemplate>
                            <asp:Label ID="lblEstadoGrid" runat="server" Text='<%# Eval("Estado") %>' CssClass='<%# ClaseEstado(Convert.ToString(Eval("Estado"))) %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="FechaCreacion" HeaderText="Creación" DataFormatString="{0:dd/MM/yyyy}" HtmlEncode="False" />
                    <asp:BoundField DataField="FechaCierre" HeaderText="Cierre" DataFormatString="{0:dd/MM/yyyy}" HtmlEncode="False" />
                    <asp:TemplateField HeaderText="Acciones">
                        <ItemTemplate>
                            <div class="d-flex gap-2">
                                <asp:LinkButton runat="server" CommandName="Editar" CommandArgument='<%# Eval("OportunidadId") %>' Text="Editar" CssClass="btn btn-sm btn-outline-primary btn-accion" />
                                <asp:LinkButton runat="server" CommandName="ConfirmarEliminar" CommandArgument='<%# Eval("OportunidadId") %>' Text="Eliminar" CssClass="btn btn-sm btn-outline-danger btn-accion" />
                            </div>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </div>

    <!-- MODAL NUEVO / EDITAR -->
    <div class="modal fade oportunidad-modal" id="modalOportunidad" tabindex="-1" aria-hidden="true" data-bs-backdrop="static">
        <div class="modal-dialog modal-xl modal-dialog-centered">
            <div class="modal-content shadow">
                <div class="modal-header">
                    <div>
                        <h5 class="modal-title">
                            <asp:Label ID="lblTitulo" runat="server" Text="Nueva oportunidad" /></h5>
                        <small class="text-muted">Complete la información comercial.</small>
                    </div>
                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Cerrar"></button>
                </div>

                <div class="modal-body">
                    <div class="row g-3">
                        <div class="col-md-6">
                            <label class="form-label">Cliente *</label>
                            <asp:DropDownList ID="ddlCliente" runat="server" CssClass="form-select" />
                        </div>
                        <div class="col-md-6">
                            <label class="form-label">Producto *</label>
                            <asp:DropDownList ID="ddlProducto" runat="server" CssClass="form-select" />
                        </div>
                        <div class="col-md-6">
                            <label class="form-label">Vendedor *</label>
                            <asp:DropDownList ID="ddlVendedor" runat="server" CssClass="form-select" />
                        </div>
                        <div class="col-md-6">
                            <label class="form-label">Campaña</label>
                            <asp:DropDownList ID="ddlCampana" runat="server" CssClass="form-select" />
                        </div>
                        <div class="col-md-8">
                            <label class="form-label">Nombre de la oportunidad *</label>
                            <asp:TextBox ID="txtNombre" runat="server" CssClass="form-control" MaxLength="120" />
                        </div>
                        <div class="col-md-4">
                            <label class="form-label">Monto *</label>
                            <asp:TextBox ID="txtMonto" runat="server" CssClass="form-control" placeholder="0.00" />
                        </div>
                        <div class="col-md-6">
                            <label class="form-label">Estado *</label>
                            <asp:DropDownList ID="ddlEstado" runat="server" CssClass="form-select" />
                        </div>
                        <div class="col-md-6">
                            <label class="form-label">Fecha de cierre</label>
                            <asp:TextBox ID="txtFechaCierre" runat="server" TextMode="Date" CssClass="form-control bg-light" ReadOnly="true" />
                            <small class="text-muted">Se asigna automáticamente al cerrar la oportunidad. </small>
                        </div>
                    </div>
                </div>

                <div class="modal-footer">
                    <button type="button" class="btn btn-light border" data-bs-dismiss="modal">Cancelar</button>
                    <asp:Button ID="btnGuardar" runat="server" Text="Guardar oportunidad" CssClass="btn btn-primary px-4" OnClick="btnGuardar_Click" />
                </div>
            </div>
        </div>
    </div>

    <!-- MODAL ELIMINAR -->
    <div class="modal fade oportunidad-modal" id="modalEliminarOportunidad" tabindex="-1" aria-hidden="true">
        <div class="modal-dialog modal-dialog-centered">
            <div class="modal-content shadow">
                <div class="modal-header">
                    <h5 class="modal-title text-danger">Confirmar eliminación</h5>
                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Cerrar"></button>
                </div>
                <div class="modal-body text-center py-4">
                    <div class="fs-1 text-danger mb-3">&#9888;</div>
                    <h5>¿Eliminar esta oportunidad?</h5>
                    <p class="text-muted mb-2">Está a punto de eliminar definitivamente:</p>
                    <strong>
                        <asp:Label ID="lblOportunidadEliminar" runat="server" /></strong>
                    <p class="text-muted small mt-3 mb-0">No podrá eliminarse si tiene interacciones o aplicaciones prácticas relacionadas.</p>
                </div>
                <div class="modal-footer justify-content-center">
                    <button type="button" class="btn btn-light border" data-bs-dismiss="modal">Cancelar</button>
                    <asp:Button ID="btnConfirmarEliminar" runat="server" Text="Eliminar definitivamente" CssClass="btn btn-danger" OnClick="btnConfirmarEliminar_Click" />
                </div>
            </div>
        </div>
    </div>

    <script type="text/javascript">
        function abrirModalOportunidad() {
            var modal = document.getElementById('modalOportunidad');
            if (!modal || typeof bootstrap === 'undefined') return;
            bootstrap.Modal.getOrCreateInstance(modal).show();
        }

        function abrirModalEliminarOportunidad() {
            var modal = document.getElementById('modalEliminarOportunidad');
            if (!modal || typeof bootstrap === 'undefined') return;
            bootstrap.Modal.getOrCreateInstance(modal).show();
        }
    </script>

</asp:Content>
