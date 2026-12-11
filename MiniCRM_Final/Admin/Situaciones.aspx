
<%@ Page Title="Situaciones comerciales" Language="VB" MasterPageFile="~/Site.master" AutoEventWireup="false" CodeBehind="Situaciones.aspx.vb" Inherits="MiniCRM_Final.Admin_Situaciones" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cph" runat="server">

    <style>
        .situaciones-header {
            display: flex;
            justify-content: space-between;
            align-items: center;
            flex-wrap: wrap;
            gap: 15px;
            margin-bottom: 22px;
        }

        .situaciones-title {
            font-size: 24px;
            font-weight: 700;
            color: #1e293b;
            margin: 0;
        }

        .situaciones-subtitle {
            color: #64748b;
            font-size: 14px;
            margin-top: 5px;
        }

        .situaciones-card {
            background: #fff;
            border: 1px solid #e5eaf0;
            border-radius: 14px;
            overflow: hidden;
        }

        .situaciones-toolbar {
            padding: 18px 20px;
            border-bottom: 1px solid #e5eaf0;
        }

        .situaciones-table {
            margin-bottom: 0;
            vertical-align: middle;
        }

        .situaciones-table thead th {
            background: #f8fafc;
            color: #475569;
            font-size: 13px;
            font-weight: 600;
            padding: 14px;
        }

        .situaciones-table tbody td {
            padding: 13px 14px;
            font-size: 14px;
        }

        .situaciones-estado {
            display: inline-block;
            border-radius: 20px;
            padding: 5px 12px;
            font-size: 12px;
            font-weight: 600;
        }

        .situaciones-activa {
            background: #dcfce7;
            color: #15803d;
        }

        .situaciones-inactiva {
            background: #fee2e2;
            color: #b91c1c;
        }

        .situaciones-modal .modal-content {
            border: 0;
            border-radius: 15px;
            overflow: hidden;
        }

        .situaciones-modal .modal-header {
            background: #f8fafc;
            padding: 20px 24px;
        }

        .situaciones-modal .modal-body {
            padding: 24px;
        }

        .situaciones-modal .form-label {
            font-size: 13px;
            font-weight: 600;
            color: #475569;
        }
    </style>

    <asp:HiddenField ID="hfSituacionId" runat="server" />
    <asp:HiddenField ID="hfEliminarId" runat="server" />

    <div class="situaciones-header">
        <div>
            <h4 class="situaciones-title">Situaciones comerciales</h4>
            <div class="situaciones-subtitle">Administra las situaciones que pueden presentarse durante una venta.</div>
        </div>

        <asp:Button ID="btnNuevo" runat="server" Text="+ Nueva situación" CssClass="btn btn-primary px-4" OnClick="btnNuevo_Click" />
    </div>

    <div class="situaciones-card shadow-sm">
        <div class="situaciones-toolbar">
            <div class="row g-2">
                <div class="col-md-6">
                    <asp:TextBox ID="txtBuscar" runat="server" CssClass="form-control" placeholder="Buscar situación..." />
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
            <asp:GridView ID="gvSituaciones" runat="server" AutoGenerateColumns="False" GridLines="None" CssClass="table situaciones-table" EmptyDataText="No se encontraron situaciones." OnRowCommand="gvSituaciones_RowCommand">
                <Columns>
                    <asp:BoundField DataField="SituacionId" HeaderText="ID" />
                    <asp:BoundField DataField="Nombre" HeaderText="Situación" />
                    <asp:BoundField DataField="Descripcion" HeaderText="Descripción" />

                    <asp:TemplateField HeaderText="Estado">
                        <ItemTemplate>
                            <asp:Label runat="server"
                                Text='<%# If(Convert.ToBoolean(Eval("Estado")), "Activa", "Inactiva") %>'
                                CssClass='<%# If(Convert.ToBoolean(Eval("Estado")), "situaciones-estado situaciones-activa", "situaciones-estado situaciones-inactiva") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Acciones">
                        <ItemTemplate>
                            <div class="d-flex gap-2">
                                <asp:LinkButton runat="server" Text="Editar" CommandName="EditarSituacion" CommandArgument='<%# Eval("SituacionId") %>' CssClass="btn btn-sm btn-outline-primary" />
                                <asp:LinkButton runat="server" Text="Eliminar" CommandName="EliminarSituacion" CommandArgument='<%# Eval("SituacionId") %>' CssClass="btn btn-sm btn-outline-danger" />
                            </div>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </div>

    <!-- MODAL NUEVA / EDITAR -->
    <div class="modal fade situaciones-modal" id="modalSituacion" tabindex="-1" aria-hidden="true" data-bs-backdrop="static">
        <div class="modal-dialog modal-dialog-centered">
            <div class="modal-content shadow">

                <div class="modal-header">
                    <h5 class="modal-title">
                        <asp:Label ID="lblTituloModal" runat="server" Text="Nueva situación" />
                    </h5>
                    <button type="button" class="btn-close" data-bs-dismiss="modal"></button>
                </div>

                <div class="modal-body">
                    <div class="row g-3">

                        <div class="col-md-12">
                            <label class="form-label">Nombre *</label>
                            <asp:TextBox ID="txtNombre" runat="server" CssClass="form-control" MaxLength="100" />
                        </div>

                        <div class="col-md-12">
                            <label class="form-label">Descripción</label>
                            <asp:TextBox ID="txtDescripcion" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" MaxLength="250" />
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
                    <asp:Button ID="btnGuardar" runat="server" Text="Guardar situación" CssClass="btn btn-primary" OnClick="btnGuardar_Click" />
                </div>
            </div>
        </div>
    </div>

    <!-- MODAL ELIMINAR -->
    <div class="modal fade situaciones-modal" id="modalEliminarSituacion" tabindex="-1" aria-hidden="true">
        <div class="modal-dialog modal-dialog-centered">
            <div class="modal-content shadow">

                <div class="modal-header">
                    <h5 class="modal-title text-danger">Eliminar situación</h5>
                    <button type="button" class="btn-close" data-bs-dismiss="modal"></button>
                </div>

                <div class="modal-body text-center py-4">
                    <h5>¿Deseas eliminar esta situación?</h5>
                    <p class="text-muted">Esta acción no se puede deshacer.</p>
                    <strong><asp:Label ID="lblSituacionEliminar" runat="server" /></strong>
                </div>

                <div class="modal-footer justify-content-center">
                    <button type="button" class="btn btn-light border" data-bs-dismiss="modal">Cancelar</button>
                    <asp:Button ID="btnConfirmarEliminar" runat="server" Text="Eliminar definitivamente" CssClass="btn btn-danger" OnClick="btnConfirmarEliminar_Click" />
                </div>

            </div>
        </div>
    </div>

    <script>
        function abrirModalSituacion() {
            bootstrap.Modal.getOrCreateInstance(
                document.getElementById('modalSituacion')
            ).show();
        }

        function abrirModalEliminarSituacion() {
            bootstrap.Modal.getOrCreateInstance(
                document.getElementById('modalEliminarSituacion')
            ).show();
        }
    </script>

</asp:Content>
