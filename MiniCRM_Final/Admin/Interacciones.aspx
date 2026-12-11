<%@ Page Title="Interacciones comerciales" Language="VB" MasterPageFile="~/Site.master" AutoEventWireup="false" CodeBehind="Interacciones.aspx.vb" Inherits="MiniCRM_Final.Admin_Interacciones" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cph" runat="server">
    <style>
        .page-title {
            font-weight: 700;
            color: #243247;
        }

        .crm-card {
            border: 1px solid #e9edf3;
            border-radius: 14px;
            background: #fff;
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

            .crm-table td .btn {
                white-space: nowrap;
            }

        .form-label {
            font-size: 13px;
            font-weight: 600;
            color: #42526b;
        }
    </style>

    <div class="d-flex justify-content-between align-items-center flex-wrap gap-2 mb-3">
        <div>
            <h3 class="page-title mb-1">Interacciones comerciales</h3>
            <div class="text-muted small">Registro y seguimiento de gestiones realizadas sobre las oportunidades</div>
        </div>
        <asp:LinkButton ID="btnNuevo" runat="server" CssClass="btn btn-primary" OnClick="btnNuevo_Click" CausesValidation="false">+ Nueva interacción</asp:LinkButton>
    </div>

    <div class="crm-card p-3 mb-3">
        <div class="row g-2 align-items-end">
            <div class="col-md-9">
                <label class="form-label">Buscar interacción</label>
                <asp:TextBox ID="txtBuscar" runat="server" CssClass="form-control" placeholder="Oportunidad, vendedor, situación, acción o resultado" />
            </div>
            <div class="col-md-3 d-flex gap-2">
                <asp:Button ID="btnBuscar" runat="server" Text="Buscar" CssClass="btn btn-primary flex-fill" OnClick="btnBuscar_Click" CausesValidation="false" />
                <asp:Button ID="btnLimpiar" runat="server" Text="Limpiar" CssClass="btn btn-outline-secondary flex-fill" OnClick="btnLimpiar_Click" CausesValidation="false" />
            </div>
        </div>
    </div>

    <div class="crm-card p-3">
        <div class="table-responsive">
            <asp:GridView ID="gvInteracciones" runat="server" AutoGenerateColumns="false" DataKeyNames="InteraccionId" CssClass="table table-hover table-bordered crm-table mb-0" GridLines="None" EmptyDataText="No se encontraron interacciones." OnRowCommand="gvInteracciones_RowCommand">
                <Columns>
                    <asp:BoundField DataField="InteraccionId" HeaderText="N.º" />
                    <asp:BoundField DataField="Oportunidad" HeaderText="Oportunidad" />
                    <asp:BoundField DataField="Vendedor" HeaderText="Vendedor" />
                    <asp:BoundField DataField="Situacion" HeaderText="Situación" />
                    <asp:BoundField DataField="Accion" HeaderText="Acción" />
                    <asp:BoundField DataField="Resultado" HeaderText="Resultado" />
                    <asp:BoundField DataField="FechaRegistro" HeaderText="Fecha" DataFormatString="{0:dd/MM/yyyy HH:mm}" />
                    <asp:TemplateField HeaderText="Opciones">
                        <ItemTemplate>
                            <div class="d-flex gap-1">
                                <asp:LinkButton ID="btnEditarFila" runat="server" CssClass="btn btn-sm btn-outline-primary" CommandName="EditarInteraccion" CommandArgument='<%# Eval("InteraccionId") %>' CausesValidation="false">Editar</asp:LinkButton>
                                <asp:LinkButton ID="btnEliminarFila" runat="server" CssClass="btn btn-sm btn-outline-danger" CommandName="EliminarInteraccion" CommandArgument='<%# Eval("InteraccionId") %>' CausesValidation="false">Eliminar</asp:LinkButton>
                            </div>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </div>

    <asp:HiddenField ID="hfInteraccionId" runat="server" />
    <asp:HiddenField ID="hfEliminarId" runat="server" />

    <!-- MODAL NUEVA / EDITAR -->
    <div class="modal fade" id="modalInteraccion" tabindex="-1" aria-hidden="true" data-bs-backdrop="static">
       <div class="modal-dialog modal-lg modal-dialog-centered modal-dialog-scrollable">
            <div class="modal-content border-0 shadow">
                <div class="modal-header bg-primary-subtle">
                    <h5 class="modal-title">
                        <asp:Label ID="lblTituloModal" runat="server" Text="Nueva interacción" /></h5>
                    <button type="button" class="btn-close" data-bs-dismiss="modal"></button>
                </div>
                <div class="modal-body">
                    <div class="row g-3">
                        <div class="col-md-12">
                            <label class="form-label">Oportunidad comercial *</label>
                            <asp:DropDownList ID="ddlOportunidad" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="CambiarRecomendaciones" />
                        </div>
                        <div class="col-md-6">
                            <label class="form-label">Vendedor *</label>
                            <asp:DropDownList ID="ddlUsuario" runat="server" CssClass="form-select" />
                        </div>
                        <div class="col-md-6">
                            <label class="form-label">Situación comercial *</label>
                            <asp:DropDownList ID="ddlSituacion" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="CambiarRecomendaciones" />
                        </div>

                        <!-- MEJORES PRÁCTICAS RECOMENDADAS -->
                        <asp:Panel ID="pnlRecomendaciones" runat="server" CssClass="col-md-12" Visible="false">

                            <div class="card border-success mb-0">
                                <div class="card-header bg-success-subtle">
                                    <div class="fw-semibold text-success">
                                        Mejores prácticas recomendadas
           
                                    </div>
                                    <div class="small text-muted">
                                        Recomendaciones según la situación, segmento y producto.
           
                                    </div>
                                </div>

                                <div class="card-body">

                                    <asp:Label ID="lblRecomendaciones" runat="server" CssClass="small text-muted" />

                                    <asp:Repeater ID="rptRecomendaciones" runat="server">
                                        <ItemTemplate>

                                            <div class="border rounded p-3 mb-2">

                                                <div class="d-flex justify-content-between align-items-center flex-wrap gap-2 mb-2">
                                                    <span class="fw-bold text-primary">
                                                        <%#: Eval("Titulo") %>
                                                     </span>
                                                    <span class="badge bg-success">Validada</span>
                                                </div>

                                                <div class="d-flex flex-wrap gap-1 mb-2">
                                                    <span class="badge bg-primary-subtle text-primary">
                                                        <%#: Eval("Segmento") %>
                                                     </span>
                                                    <span class="badge bg-secondary-subtle text-secondary">
                                                        <%#: Eval("Producto") %>
                                                    </span>
                                                </div>

                                                <div class="small mb-2">
                                                    <%#: Eval("Descripcion") %>
                                                </div>

                                                <div class="small fw-semibold">
                                                    Acciones recomendadas:                       
                                                </div>

                                                <div class="small" style="white-space: pre-line;"><%#: Eval("AccionesRecomendadas") %></div>

                                            </div>

                                        </ItemTemplate>
                                    </asp:Repeater>

                                </div>
                            </div>

                        </asp:Panel>

                        <div class="col-md-12">
                            <label class="form-label">Acción realizada *</label>
                            <asp:DropDownList ID="ddlAccion" runat="server" CssClass="form-select" />
                        </div>
                        <div class="col-md-12">
                            <label class="form-label">Observación</label>
                            <asp:TextBox ID="txtObservacion" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" MaxLength="500" />
                        </div>
                        <div class="col-md-12">
                            <label class="form-label">Resultado obtenido</label>
                            <asp:TextBox ID="txtResultado" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" MaxLength="250" />
                        </div>
                    </div>
                    <asp:Label ID="lblErrorModal" runat="server" CssClass="text-danger small d-block mt-3" />
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-outline-secondary" data-bs-dismiss="modal">Cancelar</button>
                    <asp:Button ID="btnGuardar" runat="server" Text="Guardar interacción" CssClass="btn btn-primary" OnClick="btnGuardar_Click" CausesValidation="false" />
                </div>
            </div>
        </div>
    </div>

    <!-- MODAL ELIMINAR -->
    <div class="modal fade" id="modalEliminarInteraccion" tabindex="-1" aria-hidden="true" data-bs-backdrop="static">
        <div class="modal-dialog modal-dialog-centered">
            <div class="modal-content border-0 shadow">
                <div class="modal-header bg-danger-subtle">
                    <h5 class="modal-title">Eliminar interacción</h5>
                    <button type="button" class="btn-close" data-bs-dismiss="modal"></button>
                </div>
                <div class="modal-body">¿Estás seguro de que deseas eliminar la interacción seleccionada? Esta acción no se puede deshacer.</div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-outline-secondary" data-bs-dismiss="modal">Cancelar</button>
                    <asp:Button ID="btnConfirmarEliminar" runat="server" Text="Sí, eliminar" CssClass="btn btn-danger" OnClick="btnConfirmarEliminar_Click" CausesValidation="false" />
                </div>
            </div>
        </div>
    </div>

    <script>
        function abrirModalInteraccion() { bootstrap.Modal.getOrCreateInstance(document.getElementById('modalInteraccion')).show(); }
        function abrirModalEliminarInteraccion() { bootstrap.Modal.getOrCreateInstance(document.getElementById('modalEliminarInteraccion')).show(); }
    </script>
</asp:Content>
