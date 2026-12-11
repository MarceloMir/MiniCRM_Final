<%@ Page Title="Aplicaciones de prácticas" Language="VB" MasterPageFile="~/Site.master" AutoEventWireup="false" CodeBehind="AplicacionesPracticas.aspx.vb" Inherits="MiniCRM_Final.Admin_AplicacionesPracticas" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cph" runat="server">
    <style>
        .page-title {
            font-weight: 700;
            color: #243247;
        }

        .crm-card {
            background: white;
            border: 1px solid #e9edf3;
            border-radius: 14px;
        }

        .crm-table th {
            background: #f3f7fc;
            color: #42526b;
            font-size: 13px;
            white-space: nowrap;
        }

        .crm-table td {
            font-size: 13px;
            vertical-align: middle;
        }

        .form-label {
            font-size: 13px;
            font-weight: 600;
            color: #42526b;
        }
    </style>

    <div class="d-flex justify-content-between align-items-center flex-wrap gap-2 mb-3">
        <div>
            <h3 class="page-title mb-1">Aplicaciones de mejores prácticas</h3>
            <div class="text-muted small">Seguimiento de prácticas utilizadas en oportunidades comerciales</div>
        </div>
        <asp:LinkButton ID="btnNuevo" runat="server" CssClass="btn btn-primary" OnClick="btnNuevo_Click" CausesValidation="false">+ Nueva aplicación</asp:LinkButton>
    </div>

    <div class="crm-card p-3 mb-3">
        <div class="row g-2 align-items-end">
            <div class="col-md-9">
                <label class="form-label">Buscar aplicación</label>
                <asp:TextBox ID="txtBuscar" runat="server" CssClass="form-control" placeholder="Práctica, oportunidad, usuario o resultado" />
            </div>
            <div class="col-md-3 d-flex gap-2">
                <asp:Button ID="btnBuscar" runat="server" Text="Buscar" CssClass="btn btn-primary flex-fill" OnClick="btnBuscar_Click" CausesValidation="false" />
                <asp:Button ID="btnLimpiar" runat="server" Text="Limpiar" CssClass="btn btn-outline-secondary flex-fill" OnClick="btnLimpiar_Click" CausesValidation="false" />
            </div>
        </div>
    </div>

    <div class="crm-card p-3">
        <div class="table-responsive">
            <asp:GridView ID="gvAplicaciones" runat="server" AutoGenerateColumns="false" DataKeyNames="AplicacionId" CssClass="table table-bordered table-hover crm-table mb-0" GridLines="None" EmptyDataText="No se encontraron aplicaciones." OnRowCommand="gvAplicaciones_RowCommand">
                <Columns>
                    <asp:BoundField DataField="AplicacionId" HeaderText="N.º" />
                    <asp:BoundField DataField="Practica" HeaderText="Mejor práctica" />
                    <asp:BoundField DataField="Oportunidad" HeaderText="Oportunidad" />
                    <asp:BoundField DataField="Usuario" HeaderText="Usuario" />
                    <asp:BoundField DataField="Resultado" HeaderText="Resultado obtenido" />
                    <asp:BoundField DataField="FechaAplicacion" HeaderText="Fecha" DataFormatString="{0:dd/MM/yyyy HH:mm}" />
                    <asp:TemplateField HeaderText="Opciones">
                        <ItemTemplate>
                            <div class="d-flex gap-1">
                                <asp:LinkButton ID="btnEditarFila" runat="server" CssClass="btn btn-sm btn-outline-primary" CommandName="EditarAplicacion" CommandArgument='<%# Eval("AplicacionId") %>' CausesValidation="false">Editar</asp:LinkButton>
                                <asp:LinkButton ID="btnEliminarFila" runat="server" CssClass="btn btn-sm btn-outline-danger" CommandName="EliminarAplicacion" CommandArgument='<%# Eval("AplicacionId") %>' CausesValidation="false">Eliminar</asp:LinkButton>
                            </div>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </div>

    <asp:HiddenField ID="hfAplicacionId" runat="server" />
    <asp:HiddenField ID="hfEliminarId" runat="server" />

    <!-- MODAL REGISTRO / EDICIÓN -->
    <div class="modal fade" id="modalAplicacion" tabindex="-1" aria-hidden="true" data-bs-backdrop="static">
        <div class="modal-dialog modal-lg modal-dialog-centered">
            <div class="modal-content border-0 shadow">
                <div class="modal-header bg-primary-subtle">
                    <h5 class="modal-title">
                        <asp:Label ID="lblTituloModal" runat="server" Text="Nueva aplicación" /></h5>
                    <button type="button" class="btn-close" data-bs-dismiss="modal"></button>
                </div>
                <div class="modal-body">
                    <div class="row g-3">
                        <div class="col-md-12">
                            <label class="form-label">Mejor práctica validada *</label>
                            <asp:DropDownList ID="ddlPractica" runat="server" CssClass="form-select" />
                        </div>
                        <div class="col-md-12">
                            <label class="form-label">Oportunidad comercial *</label>
                            <asp:DropDownList ID="ddlOportunidad" runat="server" CssClass="form-select" />
                        </div>
                        <div class="col-md-12">
                            <label class="form-label">Usuario que aplicó la práctica *</label>
                            <asp:DropDownList ID="ddlUsuario" runat="server" CssClass="form-select" />
                        </div>
                        <div class="col-md-12">
                            <label class="form-label">Resultado obtenido</label>
                            <asp:TextBox ID="txtResultado" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="4" MaxLength="500" />
                        </div>
                    </div>
                    <asp:Label ID="lblErrorModal" runat="server" CssClass="text-danger small d-block mt-3" />
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-outline-secondary" data-bs-dismiss="modal">Cancelar</button>
                    <asp:Button ID="btnGuardar" runat="server" Text="Guardar aplicación" CssClass="btn btn-primary" OnClick="btnGuardar_Click" CausesValidation="false" />
                </div>
            </div>
        </div>
    </div>

    <!-- MODAL ELIMINAR -->
    <div class="modal fade" id="modalEliminarAplicacion" tabindex="-1" aria-hidden="true" data-bs-backdrop="static">
        <div class="modal-dialog modal-dialog-centered">
            <div class="modal-content border-0 shadow">
                <div class="modal-header bg-danger-subtle">
                    <h5 class="modal-title">Eliminar aplicación</h5>
                    <button type="button" class="btn-close" data-bs-dismiss="modal"></button>
                </div>
                <div class="modal-body">¿Estás seguro de que deseas eliminar esta aplicación de práctica comercial?</div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-outline-secondary" data-bs-dismiss="modal">Cancelar</button>
                    <asp:Button ID="btnConfirmarEliminar" runat="server" Text="Sí, eliminar" CssClass="btn btn-danger" OnClick="btnConfirmarEliminar_Click" CausesValidation="false" />
                </div>
            </div>
        </div>
    </div>

    <script>
        function abrirModalAplicacion() { bootstrap.Modal.getOrCreateInstance(document.getElementById('modalAplicacion')).show(); }
        function abrirModalEliminarAplicacion() { bootstrap.Modal.getOrCreateInstance(document.getElementById('modalEliminarAplicacion')).show(); }
    </script>
</asp:Content>
