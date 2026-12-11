<%@ Page Title="Usuarios" Language="VB" MasterPageFile="~/Site.master" AutoEventWireup="false" CodeBehind="Usuarios.aspx.vb" Inherits="MiniCRM_Final.Admin_Usuarios" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cph" runat="server">

    <style>
        .usuarios-header {
            display: flex;
            justify-content: space-between;
            align-items: center;
            gap: 15px;
            flex-wrap: wrap;
            margin-bottom: 22px;
        }

        .usuarios-title {
            font-size: 24px;
            font-weight: 700;
            color: #1e293b;
            margin: 0;
        }

        .usuarios-subtitle {
            color: #64748b;
            margin: 5px 0 0;
            font-size: 14px;
        }

        .usuarios-card {
            background: #fff;
            border: 1px solid #e5eaf0;
            border-radius: 14px;
            overflow: hidden;
        }

        .usuarios-toolbar {
            padding: 18px 20px;
            border-bottom: 1px solid #e5eaf0;
        }

        .usuarios-table {
            margin-bottom: 0;
            vertical-align: middle;
        }

            .usuarios-table thead th {
                background: #f8fafc;
                color: #475569;
                font-size: 13px;
                font-weight: 600;
                padding: 14px;
                white-space: nowrap;
            }

            .usuarios-table tbody td {
                padding: 13px 14px;
                color: #334155;
                font-size: 14px;
            }

            .usuarios-table tbody tr:hover {
                background: #f8fbff;
            }

        .estado-usuario {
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

        .usuario-modal .modal-content {
            border: 0;
            border-radius: 16px;
            overflow: hidden;
        }

        .usuario-modal .modal-header {
            background: #f8fafc;
            border-bottom: 1px solid #e5eaf0;
            padding: 20px 24px;
        }

        .usuario-modal .modal-body {
            padding: 24px;
        }

        .usuario-modal .modal-footer {
            padding: 15px 24px;
        }

        .usuario-modal .form-label {
            font-size: 13px;
            font-weight: 600;
            color: #475569;
        }

        .usuario-modal .form-control,
        .usuario-modal .form-select {
            border-radius: 8px;
        }

        .btn-accion {
            min-width: 72px;
        }
    </style>

    <asp:HiddenField ID="hfId" runat="server" />
    <asp:HiddenField ID="hfEliminarId" runat="server" />

    <!-- ENCABEZADO -->
    <div class="usuarios-header">
        <div>
            <h4 class="usuarios-title">Administración de usuarios</h4>
            <p class="usuarios-subtitle">Gestiona los usuarios, roles y accesos al sistema.</p>
        </div>
        <asp:Button ID="btnNuevo" runat="server" Text="+ Nuevo usuario" CssClass="btn btn-primary px-4" OnClick="btnNuevo_Click" />
    </div>

    <!-- BUSCADOR Y LISTADO -->
    <div class="usuarios-card shadow-sm">
        <div class="usuarios-toolbar">
            <div class="row g-2 align-items-center">
                <div class="col-md-6">
                    <asp:TextBox ID="txtBuscar" runat="server" CssClass="form-control" placeholder="Buscar por usuario, cédula, nombre o correo..." />
                </div>
                <div class="col-auto">
                    <asp:Button ID="btnBuscar" runat="server" Text="Buscar" CssClass="btn btn-outline-primary" OnClick="btnBuscar_Click" /></div>
                <div class="col-auto">
                    <asp:Button ID="btnLimpiarBusqueda" runat="server" Text="Limpiar" CssClass="btn btn-outline-secondary" OnClick="btnLimpiarBusqueda_Click" /></div>
            </div>
        </div>

        <div class="table-responsive">
            <asp:GridView ID="gv" runat="server" AutoGenerateColumns="False" CssClass="table usuarios-table" GridLines="None" EmptyDataText="No se encontraron usuarios." OnRowCommand="gv_RowCommand">
                <Columns>
                    <asp:BoundField DataField="UsuarioId" HeaderText="ID" />
                    <asp:BoundField DataField="NombreUsuario" HeaderText="Usuario" />
                    <asp:BoundField DataField="Cedula" HeaderText="Cédula" />
                    <asp:BoundField DataField="Nombres" HeaderText="Nombres" />
                    <asp:BoundField DataField="Apellidos" HeaderText="Apellidos" />
                    <asp:BoundField DataField="Correo" HeaderText="Correo" />
                    <asp:BoundField DataField="Rol" HeaderText="Rol" />

                    <asp:TemplateField HeaderText="Estado">
                        <ItemTemplate>
                            <span class='<%# If(Convert.ToBoolean(Eval("Estado")), "estado-usuario estado-activo", "estado-usuario estado-inactivo") %>'>
                                <%# If(Convert.ToBoolean(Eval("Estado")), "Activo", "Inactivo") %>
                            </span>
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Acciones">
                        <ItemTemplate>
                            <div class="d-flex gap-2">
                                <asp:LinkButton runat="server" CommandName="Editar" CommandArgument='<%# Eval("UsuarioId") %>' Text="Editar" CssClass="btn btn-sm btn-outline-primary btn-accion" />
                                <asp:LinkButton runat="server" CommandName="ConfirmarEliminar" CommandArgument='<%# Eval("UsuarioId") %>' Text="Eliminar" CssClass="btn btn-sm btn-outline-danger btn-accion" />
                            </div>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </div>

    <!-- MODAL NUEVO / EDITAR -->
    <div class="modal fade usuario-modal" id="modalUsuario" tabindex="-1" aria-hidden="true" data-bs-backdrop="static">
        <div class="modal-dialog modal-xl modal-dialog-centered">
            <div class="modal-content shadow">
                <div class="modal-header">
                    <div>
                        <h5 class="modal-title">
                            <asp:Label ID="lblTitulo" runat="server" Text="Nuevo usuario" /></h5>
                        <small class="text-muted">Complete los datos del usuario.</small>
                    </div>
                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Cerrar"></button>
                </div>

                <div class="modal-body">
                    <div class="row g-3">
                        <div class="col-md-4">
                            <label class="form-label">Rol *</label>
                            <asp:DropDownList ID="ddlRol" runat="server" CssClass="form-select" />
                        </div>
                        <div class="col-md-4">
                            <label class="form-label">Cédula *</label>
                            <asp:TextBox ID="txtCedula" runat="server" CssClass="form-control" MaxLength="10" />
                        </div>
                        <div class="col-md-4">
                            <label class="form-label">Nombre de usuario *</label>
                            <asp:TextBox ID="txtNombreUsuario" runat="server" CssClass="form-control" MaxLength="40" />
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
                            <label class="form-label">Correo electrónico *</label>
                            <asp:TextBox ID="txtCorreo" runat="server" TextMode="Email" CssClass="form-control" MaxLength="100" />
                        </div>
                        <div class="col-md-6">
                            <label class="form-label">Contraseña</label>
                            <asp:TextBox ID="txtClave" runat="server" TextMode="Password" CssClass="form-control" MaxLength="60" />
                            <small class="text-muted">Al editar, dejar vacío para conservar la contraseña.</small>
                        </div>
                        <div class="col-12">
                            <asp:CheckBox ID="chkActivo" runat="server" Text=" Usuario activo" Checked="true" />
                        </div>
                    </div>
                </div>

                <div class="modal-footer">
                    <button type="button" class="btn btn-light border" data-bs-dismiss="modal">Cancelar</button>
                    <asp:Button ID="btnGuardar" runat="server" Text="Guardar usuario" CssClass="btn btn-primary px-4" OnClick="btnGuardar_Click" />
                </div>
            </div>
        </div>
    </div>

    <!-- MODAL CONFIRMAR ELIMINACION -->
    <div class="modal fade usuario-modal" id="modalEliminarUsuario" tabindex="-1" aria-hidden="true">
        <div class="modal-dialog modal-dialog-centered">
            <div class="modal-content shadow">
                <div class="modal-header">
                    <h5 class="modal-title text-danger">Confirmar eliminación</h5>
                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Cerrar"></button>
                </div>
                <div class="modal-body text-center py-4">
                    <div class="fs-1 text-danger mb-3">&#9888;</div>
                    <h5>¿Eliminar este usuario?</h5>
                    <p class="text-muted mb-2">Está a punto de eliminar definitivamente a:</p>
                    <strong>
                        <asp:Label ID="lblUsuarioEliminar" runat="server" /></strong>
                    <p class="text-muted small mt-3 mb-0">Esta acción no se puede deshacer. Si tiene registros relacionados, no podrá eliminarse.</p>
                </div>
                <div class="modal-footer justify-content-center">
                    <button type="button" class="btn btn-light border" data-bs-dismiss="modal">Cancelar</button>
                    <asp:Button ID="btnConfirmarEliminar" runat="server" Text="Eliminar definitivamente" CssClass="btn btn-danger" OnClick="btnConfirmarEliminar_Click" />
                </div>
            </div>
        </div>
    </div>

    <script type="text/javascript">
        function abrirModalUsuario() {
            var modal = document.getElementById('modalUsuario');
            if (!modal) { console.error("No existe modalUsuario"); return; }
            if (typeof bootstrap === 'undefined') { console.error("Bootstrap JS no está cargado"); return; }
            bootstrap.Modal.getOrCreateInstance(modal).show();
        }

        function abrirModalEliminar() {
            var modal = document.getElementById('modalEliminarUsuario');
            if (!modal) { console.error("No existe modalEliminarUsuario"); return; }
            if (typeof bootstrap === 'undefined') { console.error("Bootstrap JS no está cargado"); return; }
            bootstrap.Modal.getOrCreateInstance(modal).show();
        }
</script>

</asp:Content>

   

