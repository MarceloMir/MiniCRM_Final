<%@ Page Title="Mejores prácticas" Language="VB" MasterPageFile="~/Site.master" AutoEventWireup="false" CodeBehind="MejoresPracticas.aspx.vb" Inherits="MiniCRM_Final.Admin_MejoresPracticas" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cph" runat="server">
    <style>
        .page-title {
            font-weight: 700;
            color: #243247;
        }

        .crm-card {
            background: #fff;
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

        .crm-description {
            max-width: 250px;
            white-space: normal;
        }
    </style>

    <div class="d-flex justify-content-between align-items-center flex-wrap gap-2 mb-3">
        <div>
            <h3 class="page-title mb-1">Mejores prácticas comerciales</h3>
            <div class="text-muted small">Registro, evaluación y validación de estrategias comerciales</div>
        </div>
        <asp:LinkButton ID="btnNuevo" runat="server" CssClass="btn btn-primary" OnClick="btnNuevo_Click" CausesValidation="false">+ Nueva práctica</asp:LinkButton>
    </div>

    <div class="crm-card p-3 mb-3">
        <div class="row g-2 align-items-end">
            <div class="col-md-9">
                <label class="form-label">Buscar práctica comercial</label>
                <asp:TextBox ID="txtBuscar" runat="server" CssClass="form-control" placeholder="Título, situación, supervisor, segmento, producto o estado" />
            </div>
            <div class="col-md-3 d-flex gap-2">
                <asp:Button ID="btnBuscar" runat="server" Text="Buscar" CssClass="btn btn-primary flex-fill" OnClick="btnBuscar_Click" CausesValidation="false" />
                <asp:Button ID="btnLimpiar" runat="server" Text="Limpiar" CssClass="btn btn-outline-secondary flex-fill" OnClick="btnLimpiar_Click" CausesValidation="false" />
            </div>
        </div>
    </div>

    <div class="crm-card p-3">
        <div class="table-responsive">
            <asp:GridView ID="gvPracticas" runat="server" AutoGenerateColumns="false" DataKeyNames="PracticaId" CssClass="table table-bordered table-hover crm-table mb-0" GridLines="None" EmptyDataText="No se encontraron mejores prácticas." OnRowCommand="gvPracticas_RowCommand" OnRowDataBound="gvPracticas_RowDataBound">
                <Columns>
                    <asp:BoundField DataField="PracticaId" HeaderText="N.º" />
                    <asp:BoundField DataField="Titulo" HeaderText="Título" />
                    <asp:BoundField DataField="Situacion" HeaderText="Situación" />
                    <asp:BoundField DataField="Segmento" HeaderText="Segmento" />
                    <asp:BoundField DataField="Producto" HeaderText="Producto" />
                    <asp:BoundField DataField="Supervisor" HeaderText="Supervisor" />
                    <asp:TemplateField HeaderText="Acciones recomendadas">
                        <ItemTemplate>
                            <div class="crm-description"><%#: Eval("AccionesRecomendadas") %></div>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Estado">
                        <ItemTemplate>
                            <span class='<%# ObtenerClaseEstado(Convert.ToString(Eval("Estado"))) %>'><%#: Eval("Estado") %></span>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="FechaRegistro" HeaderText="Fecha" DataFormatString="{0:dd/MM/yyyy}" />

                    <asp:TemplateField HeaderText="Opciones">
                        <ItemTemplate>
                            <div class="d-flex gap-1">
                                <asp:LinkButton ID="btnEditarFila" runat="server" CssClass="btn btn-sm btn-outline-primary" CommandName="EditarPractica" CommandArgument='<%# Eval("PracticaId") %>' CausesValidation="false">Editar</asp:LinkButton>
                                <asp:LinkButton ID="btnEliminarFila" runat="server" CssClass="btn btn-sm btn-outline-danger" CommandName="EliminarPractica" CommandArgument='<%# Eval("PracticaId") %>' CausesValidation="false">Eliminar</asp:LinkButton>
                            </div>
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Validación">
                        <ItemTemplate>
                            <div class="d-flex gap-1">
                                <asp:LinkButton ID="btnValidar" runat="server" CssClass="btn btn-sm btn-outline-success" Text="Validar" CommandName="ValidarPractica" CommandArgument='<%# Eval("PracticaId") %>' CausesValidation="false" OnClientClick="return confirm('¿Desea validar esta práctica?');" />
                                <asp:LinkButton ID="btnRechazar" runat="server" CssClass="btn btn-sm btn-outline-danger" Text="Rechazar" CommandName="RechazarPractica" CommandArgument='<%# Eval("PracticaId") %>' CausesValidation="false" OnClientClick="return confirm('¿Desea rechazar esta práctica?');" />
                            </div>
                        </ItemTemplate>
                    </asp:TemplateField>


                </Columns>
            </asp:GridView>
        </div>
    </div>

    <asp:HiddenField ID="hfPracticaId" runat="server" />
    <asp:HiddenField ID="hfEliminarId" runat="server" />

    <!-- MODAL REGISTRO / EDICIÓN -->
    <div class="modal fade" id="modalPractica" tabindex="-1" aria-hidden="true" data-bs-backdrop="static">
        <div class="modal-dialog modal-lg modal-dialog-centered modal-dialog-scrollable">
            <div class="modal-content border-0 shadow">
                <div class="modal-header bg-primary-subtle">
                    <h5 class="modal-title">
                        <asp:Label ID="lblTituloModal" runat="server" Text="Nueva práctica comercial" /></h5>
                    <button type="button" class="btn-close" data-bs-dismiss="modal"></button>
                </div>
                <div class="modal-body">
                    <div class="row g-3">
                        <div class="col-md-12">
                            <label class="form-label">Título de la práctica *</label>
                            <asp:TextBox ID="txtTitulo" runat="server" CssClass="form-control" MaxLength="120" placeholder="Ej. Seguimiento personalizado al cliente" />
                        </div>
                        <div class="col-md-6">
                            <label class="form-label">Situación comercial *</label>
                            <asp:DropDownList ID="ddlSituacion" runat="server" CssClass="form-select" />
                        </div>
                        <div class="col-md-6">
                            <label class="form-label">Supervisor responsable *</label>
                            <asp:DropDownList ID="ddlSupervisor" runat="server" CssClass="form-select" />
                        </div>
                        <div class="col-md-6">
                            <label class="form-label">Segmento de cliente</label>
                            <asp:DropDownList ID="ddlSegmento" runat="server" CssClass="form-select" />
                        </div>

                        <div class="col-md-6">
                            <label class="form-label">Producto</label>
                            <asp:DropDownList ID="ddlProducto" runat="server" CssClass="form-select" />
                        </div>
                        <div class="col-md-12">
                            <label class="form-label">Descripción *</label>
                            <asp:TextBox ID="txtDescripcion" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" MaxLength="500" />
                        </div>
                        <div class="col-md-12">
                            <label class="form-label">Acciones recomendadas *</label>
                            <asp:TextBox ID="txtAcciones" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" MaxLength="500" />
                        </div>
                        <div class="col-md-6">
                            <label class="form-label">Estado *</label>
                            <asp:DropDownList ID="ddlEstado" runat="server" CssClass="form-select" Enabled="false">
                                <asp:ListItem Text="Pendiente" Value="Pendiente" />
                                <asp:ListItem Text="Validada" Value="Validada" />
                                <asp:ListItem Text="Rechazada" Value="Rechazada" />
                            </asp:DropDownList>
                        </div>
                    </div>
                    <asp:Label ID="lblErrorModal" runat="server" CssClass="text-danger small d-block mt-3" />
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-outline-secondary" data-bs-dismiss="modal">Cancelar</button>
                    <asp:Button ID="btnGuardar" runat="server" Text="Guardar práctica" CssClass="btn btn-primary" OnClick="btnGuardar_Click" CausesValidation="false" />
                </div>
            </div>
        </div>
    </div>

    <!-- MODAL ELIMINAR -->
    <div class="modal fade" id="modalEliminarPractica" tabindex="-1" aria-hidden="true" data-bs-backdrop="static">
        <div class="modal-dialog modal-dialog-centered">
            <div class="modal-content border-0 shadow">
                <div class="modal-header bg-danger-subtle">
                    <h5 class="modal-title">Eliminar práctica comercial</h5>
                    <button type="button" class="btn-close" data-bs-dismiss="modal"></button>
                </div>
                <div class="modal-body">
                    ¿Estás seguro de que deseas eliminar esta práctica?
                   
                    <div class="fw-semibold mt-2">
                        <asp:Label ID="lblPracticaEliminar" runat="server" /></div>
                    <div class="small text-muted mt-2">No se podrán eliminar prácticas que ya tengan aplicaciones registradas.</div>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-outline-secondary" data-bs-dismiss="modal">Cancelar</button>
                    <asp:Button ID="btnConfirmarEliminar" runat="server" Text="Sí, eliminar" CssClass="btn btn-danger" OnClick="btnConfirmarEliminar_Click" CausesValidation="false" />
                </div>
            </div>
        </div>
    </div>

    <script>
        function abrirModalPractica() { bootstrap.Modal.getOrCreateInstance(document.getElementById('modalPractica')).show(); }
        function abrirModalEliminarPractica() { bootstrap.Modal.getOrCreateInstance(document.getElementById('modalEliminarPractica')).show(); }
    </script>
</asp:Content>
