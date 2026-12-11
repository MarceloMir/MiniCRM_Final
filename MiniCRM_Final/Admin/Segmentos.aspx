<%@ Page Title="Segmentos de cliente" Language="VB" MasterPageFile="~/Site.master" AutoEventWireup="false" CodeBehind="Segmentos.aspx.vb" Inherits="MiniCRM_Final.Admin_Segmentos" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cph" runat="server">

    <style>
        .segmentos-header {
            display: flex;
            justify-content: space-between;
            align-items: center;
            gap: 15px;
            flex-wrap: wrap;
            margin-bottom: 22px;
        }

        .segmentos-title {
            font-size: 24px;
            font-weight: 700;
            color: #1e293b;
            margin: 0;
        }

        .segmentos-subtitle {
            color: #64748b;
            margin: 5px 0 0;
            font-size: 14px;
        }

        .segmentos-card {
            background: #fff;
            border: 1px solid #e5eaf0;
            border-radius: 14px;
            overflow: hidden;
        }

        .segmentos-toolbar {
            padding: 18px 20px;
            border-bottom: 1px solid #e5eaf0;
        }

        .segmentos-table {
            margin-bottom: 0;
            vertical-align: middle;
        }

            .segmentos-table thead th {
                background: #f8fafc;
                color: #475569;
                font-size: 13px;
                font-weight: 600;
                padding: 14px;
                white-space: nowrap;
            }

            .segmentos-table tbody td {
                padding: 13px 14px;
                color: #334155;
                font-size: 14px;
            }

            .segmentos-table tbody tr:hover {
                background: #f8fbff;
            }

        .estado-segmento {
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

        .segmento-modal .modal-content {
            border: 0;
            border-radius: 16px;
            overflow: hidden;
        }

        .segmento-modal .modal-header {
            background: #f8fafc;
            border-bottom: 1px solid #e5eaf0;
            padding: 20px 24px;
        }

        .segmento-modal .modal-body {
            padding: 24px;
        }

        .segmento-modal .modal-footer {
            padding: 15px 24px;
        }

        .segmento-modal .form-label {
            font-size: 13px;
            font-weight: 600;
            color: #475569;
        }

        .segmento-modal .form-control {
            border-radius: 8px;
        }

        .btn-accion {
            min-width: 72px;
        }
    </style>

    <asp:HiddenField ID="hfId" runat="server" />
    <asp:HiddenField ID="hfEliminarId" runat="server" />

    <!-- ENCABEZADO -->
    <div class="segmentos-header">
        <div>
            <h4 class="segmentos-title">Segmentos de cliente</h4>
            <p class="segmentos-subtitle">Administra las categorías y segmentos de tus clientes.</p>
        </div>
        <asp:Button ID="btnNuevo" runat="server" Text="+ Nuevo segmento" CssClass="btn btn-primary px-4" OnClick="btnNuevo_Click" />
    </div>

    <!-- BUSCADOR Y LISTADO -->
    <div class="segmentos-card shadow-sm">
        <div class="segmentos-toolbar">
            <div class="row g-2 align-items-center">
                <div class="col-md-6">
                    <asp:TextBox ID="txtBuscar" runat="server" CssClass="form-control" placeholder="Buscar por nombre o descripción..." />
                </div>
                <div class="col-auto">
                    <asp:Button ID="btnBuscar" runat="server" Text="Buscar" CssClass="btn btn-outline-primary" OnClick="btnBuscar_Click" /></div>
                <div class="col-auto">
                    <asp:Button ID="btnLimpiarBusqueda" runat="server" Text="Limpiar" CssClass="btn btn-outline-secondary" OnClick="btnLimpiarBusqueda_Click" /></div>
            </div>
        </div>

        <div class="table-responsive">
            <asp:GridView ID="gv" runat="server" AutoGenerateColumns="False" CssClass="table segmentos-table" GridLines="None" EmptyDataText="No se encontraron segmentos." OnRowCommand="gv_RowCommand">
                <Columns>
                    <asp:BoundField DataField="SegmentoId" HeaderText="ID" />
                    <asp:BoundField DataField="Nombre" HeaderText="Nombre" />
                    <asp:BoundField DataField="Descripcion" HeaderText="Descripción" />

                    <asp:TemplateField HeaderText="Estado">
                        <ItemTemplate>
                            <span class='<%# If(Convert.ToBoolean(Eval("Estado")), "estado-segmento estado-activo", "estado-segmento estado-inactivo") %>'>
                                <%# If(Convert.ToBoolean(Eval("Estado")), "Activo", "Inactivo") %>
                            </span>
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Acciones">
                        <ItemTemplate>
                            <div class="d-flex gap-2">
                                <asp:LinkButton runat="server" CommandName="Editar" CommandArgument='<%# Eval("SegmentoId") %>' Text="Editar" CssClass="btn btn-sm btn-outline-primary btn-accion" />
                                <asp:LinkButton runat="server" CommandName="ConfirmarEliminar" CommandArgument='<%# Eval("SegmentoId") %>' Text="Eliminar" CssClass="btn btn-sm btn-outline-danger btn-accion" />
                            </div>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </div>

    <!-- MODAL NUEVO / EDITAR -->
    <div class="modal fade segmento-modal" id="modalSegmento" tabindex="-1" aria-hidden="true" data-bs-backdrop="static">
        <div class="modal-dialog modal-lg modal-dialog-centered">
            <div class="modal-content shadow">
                <div class="modal-header">
                    <div>
                        <h5 class="modal-title">
                            <asp:Label ID="lblTitulo" runat="server" Text="Nuevo segmento" /></h5>
                        <small class="text-muted">Complete la información del segmento.</small>
                    </div>
                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Cerrar"></button>
                </div>

                <div class="modal-body">
                    <div class="row g-3">
                        <div class="col-md-12">
                            <label class="form-label">Nombre del segmento *</label>
                            <asp:TextBox ID="txtNombre" runat="server" CssClass="form-control" MaxLength="50" placeholder="Ejemplo: Clientes corporativos" />
                        </div>
                        <div class="col-md-12">
                            <label class="form-label">Descripción</label>
                            <asp:TextBox ID="txtDescripcion" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" MaxLength="200" placeholder="Descripción del segmento..." />
                            <small class="text-muted">Máximo 200 caracteres.</small>
                        </div>
                        <div class="col-md-12">
                            <asp:CheckBox ID="chkActivo" runat="server" Text=" Segmento activo" Checked="true" />
                        </div>
                    </div>
                </div>

                <div class="modal-footer">
                    <button type="button" class="btn btn-light border" data-bs-dismiss="modal">Cancelar</button>
                    <asp:Button ID="btnGuardar" runat="server" Text="Guardar segmento" CssClass="btn btn-primary px-4" OnClick="btnGuardar_Click" />
                </div>
            </div>
        </div>
    </div>

    <!-- MODAL ELIMINAR -->
    <div class="modal fade segmento-modal" id="modalEliminarSegmento" tabindex="-1" aria-hidden="true">
        <div class="modal-dialog modal-dialog-centered">
            <div class="modal-content shadow">
                <div class="modal-header">
                    <h5 class="modal-title text-danger">Confirmar eliminación</h5>
                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Cerrar"></button>
                </div>
                <div class="modal-body text-center py-4">
                    <div class="fs-1 text-danger mb-3">&#9888;</div>
                    <h5>¿Eliminar este segmento?</h5>
                    <p class="text-muted mb-2">Está a punto de eliminar definitivamente:</p>
                    <strong>
                        <asp:Label ID="lblSegmentoEliminar" runat="server" /></strong>
                    <p class="text-muted small mt-3 mb-0">Esta acción no se puede deshacer. Si tiene clientes relacionados, no podrá eliminarse.</p>
                </div>
                <div class="modal-footer justify-content-center">
                    <button type="button" class="btn btn-light border" data-bs-dismiss="modal">Cancelar</button>
                    <asp:Button ID="btnConfirmarEliminar" runat="server" Text="Eliminar definitivamente" CssClass="btn btn-danger" OnClick="btnConfirmarEliminar_Click" />
                </div>
            </div>
        </div>
    </div>

    <!-- FUNCIONES MODALES -->
    <script type="text/javascript">
        function abrirModalSegmento() {
            var modal = document.getElementById('modalSegmento');
            if (!modal || typeof bootstrap === 'undefined') return;
            bootstrap.Modal.getOrCreateInstance(modal).show();
        }

        function abrirModalEliminarSegmento() {
            var modal = document.getElementById('modalEliminarSegmento');
            if (!modal || typeof bootstrap === 'undefined') return;
            bootstrap.Modal.getOrCreateInstance(modal).show();
        }
    </script>

</asp:Content>
