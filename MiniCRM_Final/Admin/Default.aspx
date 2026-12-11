<%@ Page Title="Inicio" Language="VB" MasterPageFile="~/Site.master" AutoEventWireup="false" CodeBehind="Default.aspx.vb" Inherits="MiniCRM_Final.Admin_Inicio" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cph" runat="server">
    <style>
        .dashboard-title {
            font-weight: 700;
            color: #243247;
        }

        .dashboard-card {
            border: 1px solid #e9edf3;
            border-radius: 14px;
            transition: all .2s ease;
            height: 100%;
            background: white;
        }

            .dashboard-card:hover {
                transform: translateY(-4px);
                box-shadow: 0 8px 24px rgba(0,0,0,.09);
                border-color: #b9d5f5;
            }

        .dashboard-icon {
            width: 48px;
            height: 48px;
            border-radius: 12px;
            display: flex;
            align-items: center;
            justify-content: center;
            font-size: 23px;
            background: #eaf3ff;
            color: #0d6efd;
        }

        .dashboard-number {
            font-size: 32px;
            font-weight: 700;
            color: #243247;
        }

        .dashboard-link {
            color: #0d6efd;
            font-size: 13px;
            font-weight: 600;
        }
    </style>

    <div class="mb-4">
        <h3 class="dashboard-title mb-1">
            <asp:Label ID="lblTituloDashboard" runat="server" />
        </h3>
        <div class="text-muted">
            <asp:Label ID="lblDescripcionDashboard" runat="server" />
        </div>
    </div>

    <asp:Panel ID="pnlErrorDashboard" runat="server" Visible="false" CssClass="alert alert-danger">
        <asp:Label ID="lblErrorDashboard" runat="server" />
    </asp:Panel>

    <div class="row g-3">

        <!-- USUARIOS -->
        <div id="cardUsuarios" runat="server" class="col-md-6 col-xl-4">
            <a href="Usuarios.aspx" class="text-decoration-none">
                <div class="dashboard-card p-4">
                    <div class="dashboard-icon mb-3">👥</div>
                    <div class="text-muted">Usuarios activos</div>
                    <div class="dashboard-number">
                        <asp:Label ID="lblUsuarios" runat="server" Text="0" />
                    </div>
                    <div class="dashboard-link">Administrar usuarios →</div>
                </div>
            </a>
        </div>

        <!-- CLIENTES -->
        <div id="cardClientes" runat="server" class="col-md-6 col-xl-4">
            <a href="Clientes.aspx" class="text-decoration-none">
                <div class="dashboard-card p-4">
                    <div class="dashboard-icon mb-3">👤</div>
                    <div class="text-muted">Clientes</div>
                    <div class="dashboard-number">
                        <asp:Label ID="lblClientes" runat="server" Text="0" />
                    </div>
                    <div class="dashboard-link">Administrar clientes →</div>
                </div>
            </a>
        </div>

        <!-- SEGMENTOS -->
        <div id="cardSegmentos" runat="server" class="col-md-6 col-xl-4">
            <a href="Segmentos.aspx" class="text-decoration-none">
                <div class="dashboard-card p-4">
                    <div class="dashboard-icon mb-3">📊</div>
                    <div class="text-muted">Segmentos de clientes</div>
                    <div class="dashboard-number">
                        <asp:Label ID="lblSegmentos" runat="server" Text="0" />
                    </div>
                    <div class="dashboard-link">Administrar segmentos →</div>
                </div>
            </a>
        </div>

        <!-- PRODUCTOS -->
        <div id="cardProductos" runat="server" class="col-md-6 col-xl-4">
            <a href="Productos.aspx" class="text-decoration-none">
                <div class="dashboard-card p-4">
                    <div class="dashboard-icon mb-3">📦</div>
                    <div class="text-muted">Productos activos</div>
                    <div class="dashboard-number">
                        <asp:Label ID="lblProductos" runat="server" Text="0" />
                    </div>
                    <div class="dashboard-link">Administrar productos →</div>
                </div>
            </a>
        </div>

        <!-- CAMPAÑAS -->
        <div id="cardCampanas" runat="server" class="col-md-6 col-xl-4">
            <a href="Campanas.aspx" class="text-decoration-none">
                <div class="dashboard-card p-4">
                    <div class="dashboard-icon mb-3">📢</div>
                    <div class="text-muted">Campañas comerciales</div>
                    <div class="dashboard-number">
                        <asp:Label ID="lblCampanas" runat="server" Text="0" />
                    </div>
                    <div class="dashboard-link">Administrar campañas →</div>
                </div>
            </a>
        </div>

        <!-- SITUACIONES -->
        <div id="cardSituaciones" runat="server" class="col-md-6 col-xl-4">
            <a href="Situaciones.aspx" class="text-decoration-none">
                <div class="dashboard-card p-4">
                    <div class="dashboard-icon mb-3">📋</div>
                    <div class="text-muted">Situaciones comerciales</div>
                    <div class="dashboard-number">
                        <asp:Label ID="lblSituaciones" runat="server" Text="0" />
                    </div>
                    <div class="dashboard-link">Administrar situaciones →</div>
                </div>
            </a>
        </div>

        <!-- ACCIONES -->
        <div id="cardAcciones" runat="server" class="col-md-6 col-xl-4">
            <a href="Acciones.aspx" class="text-decoration-none">
                <div class="dashboard-card p-4">
                    <div class="dashboard-icon mb-3">🎯</div>
                    <div class="text-muted">Acciones comerciales</div>
                    <div class="dashboard-number">
                        <asp:Label ID="lblTotalAcciones" runat="server" Text="0" />
                    </div>
                    <div class="dashboard-link">Administrar acciones →</div>
                </div>
            </a>
        </div>

        <!-- OPORTUNIDADES -->
        <div class="col-md-6 col-xl-4">
            <a href="Oportunidades.aspx" class="text-decoration-none">
                <div class="dashboard-card p-4">
                    <div class="dashboard-icon mb-3">📈</div>
                    <div class="text-muted">Oportunidades comerciales</div>
                    <div class="dashboard-number">
                        <asp:Label ID="lblTotalOportunidades" runat="server" Text="0" />
                    </div>
                    <div class="dashboard-link">Ver oportunidades →</div>
                </div>
            </a>
        </div>

        <!-- INTERACCIONES -->
        <div class="col-md-6 col-xl-4">
            <a href="Interacciones.aspx" class="text-decoration-none">
                <div class="dashboard-card p-4">
                    <div class="dashboard-icon mb-3">💬</div>
                    <div class="text-muted">Interacciones comerciales</div>
                    <div class="dashboard-number">
                        <asp:Label ID="lblTotalInteracciones" runat="server" Text="0" />
                    </div>
                    <div class="dashboard-link">Ver interacciones →</div>
                </div>
            </a>
        </div>

        <!-- MEJORES PRÁCTICAS -->
        <div class="col-md-6 col-xl-4">
            <a href="MejoresPracticas.aspx" class="text-decoration-none">
                <div class="dashboard-card p-4">
                    <div class="dashboard-icon mb-3">🏆</div>
                    <div class="text-muted">Mejores prácticas comerciales</div>
                    <div class="dashboard-number">
                        <asp:Label ID="lblTotalPracticas" runat="server" Text="0" />
                    </div>
                    <div class="dashboard-link">Ver mejores prácticas →</div>
                </div>
            </a>
        </div>

        <!-- APLICACIONES DE PRÁCTICAS -->
        <div class="col-md-6 col-xl-4">
            <a href="AplicacionesPracticas.aspx" class="text-decoration-none">
                <div class="dashboard-card p-4">
                    <div class="dashboard-icon mb-3">✅</div>
                    <div class="text-muted">Aplicaciones de prácticas</div>
                    <div class="dashboard-number">
                        <asp:Label ID="lblTotalAplicaciones" runat="server" Text="0" />
                    </div>
                    <div class="dashboard-link">Ver aplicaciones →</div>
                </div>
            </a>
        </div>

        <!-- ANÁLISIS COMERCIAL -->
        <div class="col-md-6 col-xl-4">
            <a href="AnalisisComercial.aspx" class="text-decoration-none">
                <div class="dashboard-card p-4">
                    <div class="dashboard-icon mb-3">📊</div>
                    <div class="text-muted">Análisis comercial</div>
                    <div class="dashboard-number" style="font-size: 22px;">Reportes</div>
                    <div class="dashboard-link">Consultar indicadores →</div>
                </div>
            </a>
        </div>

    </div>

    <div class="alert alert-primary mt-4">
        <strong>MiniCRM</strong>
        <div class="small">
            <asp:Label ID="lblMensajeDashboard" runat="server" />
        </div>
    </div>
</asp:Content>
