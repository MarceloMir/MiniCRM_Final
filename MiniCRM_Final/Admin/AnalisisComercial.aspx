<%@ Page Title="Análisis comercial" Language="VB" MasterPageFile="~/Site.master" AutoEventWireup="false" CodeBehind="AnalisisComercial.aspx.vb" Inherits="MiniCRM_Final.Admin_AnalisisComercial" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cph" runat="server">
    <style>
        .crm-card {
            background: #fff;
            border: 1px solid #e9edf3;
            border-radius: 14px;
        }

        .metric-number {
            font-size: 29px;
            font-weight: 700;
            color: #243247;
        }

        .metric-label {
            font-size: 13px;
            color: #68788e;
        }

        .crm-table th {
            background: #f3f7fc;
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
        }
    </style>

    <div class="mb-4">
        <h3 class="fw-bold mb-1">Análisis comercial</h3>
        <div class="text-muted">Indicadores de ventas y desempeño de vendedores</div>
    </div>

    <div class="crm-card p-3 mb-4">
        <div class="row g-3 align-items-end">

            <div class="col-md-3">
                <label class="form-label">Desde</label>
                <asp:TextBox ID="txtDesde" runat="server" TextMode="Date" CssClass="form-control" />
            </div>

            <div class="col-md-3">
                <label class="form-label">Hasta</label>
                <asp:TextBox ID="txtHasta" runat="server" TextMode="Date" CssClass="form-control" />
            </div>

            <div class="col-md-3">
                <label class="form-label">Vendedor</label>
                <asp:DropDownList ID="ddlVendedor" runat="server" CssClass="form-select" />
            </div>

            <div class="col-md-3">
                <label class="form-label">Producto</label>
                <asp:DropDownList ID="ddlProducto" runat="server" CssClass="form-select" />
            </div>

            <div class="col-md-4">
                <label class="form-label">Campaña</label>
                <asp:DropDownList ID="ddlCampana" runat="server" CssClass="form-select" />
            </div>

            <div class="col-md-4">
                <label class="form-label">Segmento del cliente</label>
                <asp:DropDownList ID="ddlSegmento" runat="server" CssClass="form-select" />
            </div>

            <div class="col-md-4">
                <label class="form-label">Situación comercial</label>
                <asp:DropDownList ID="ddlSituacion" runat="server" CssClass="form-select" />
            </div>

            <div class="col-12 d-flex gap-2">
                <asp:Button ID="btnConsultar" runat="server" Text="Consultar" CssClass="btn btn-primary" OnClick="btnConsultar_Click" CausesValidation="false" />
                <asp:Button ID="btnLimpiar" runat="server" Text="Limpiar filtros" CssClass="btn btn-outline-secondary" OnClick="btnLimpiar_Click" CausesValidation="false" />
            </div>

        </div>
    </div>

    <div class="row g-3 mb-4">
        <div class="col-md-4 col-xl-2">
            <div class="crm-card p-3 h-100">
                <div class="metric-label">Total oportunidades</div>
                <div class="metric-number">
                    <asp:Label ID="lblOportunidades" runat="server" Text="0" />
                </div>
            </div>
        </div>

        <div class="col-md-4 col-xl-2">
            <div class="crm-card p-3 h-100">
                <div class="metric-label">Ganadas</div>
                <div class="metric-number text-success">
                    <asp:Label ID="lblGanadas" runat="server" Text="0" />
                </div>
            </div>
        </div>

        <div class="col-md-4 col-xl-2">
            <div class="crm-card p-3 h-100">
                <div class="metric-label">Perdidas</div>
                <div class="metric-number text-danger">
                    <asp:Label ID="lblPerdidas" runat="server" Text="0" />
                </div>
            </div>
        </div>

        <div class="col-md-4 col-xl-2">
            <div class="crm-card p-3 h-100">
                <div class="metric-label">Tasa de conversión</div>
                <div class="metric-number">
                    <asp:Label ID="lblConversion" runat="server" Text="0%" />
                </div>
            </div>
        </div>

        <div class="col-md-4 col-xl-2">
            <div class="crm-card p-3 h-100">
                <div class="metric-label">Monto ganado</div>
                <div class="metric-number text-success">
                    <asp:Label ID="lblMonto" runat="server" Text="0.00" />
                </div>
            </div>
        </div>

        <div class="col-md-4 col-xl-2">
            <div class="crm-card p-3 h-100">
                <div class="metric-label">Promedio de cierre</div>
                <div class="metric-number">
                    <asp:Label ID="lblDiasCierre" runat="server" Text="—" />
                </div>
                <div class="small text-muted">Días</div>
            </div>
        </div>
    </div>

    <div class="crm-card p-3">
        <h5 class="fw-semibold mb-3">
            <asp:Label ID="lblTituloComparativo" runat="server" Text="Comparativo de vendedores" />
        </h5>
        <div class="table-responsive">
            <asp:GridView ID="gvVendedores" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered table-hover crm-table mb-0" GridLines="None" EmptyDataText="No existen oportunidades para los filtros seleccionados.">
                <Columns>
                    <asp:BoundField DataField="Vendedor" HeaderText="Vendedor" />
                    <asp:BoundField DataField="TotalOportunidades" HeaderText="Oportunidades" />
                    <asp:BoundField DataField="Ganadas" HeaderText="Ganadas" />
                    <asp:BoundField DataField="Perdidas" HeaderText="Perdidas" />
                    <asp:BoundField DataField="Conversion" HeaderText="Conversión %" DataFormatString="{0:N2}" />
                    <asp:BoundField DataField="MontoGanado" HeaderText="Monto ganado" DataFormatString="{0:N2}" />
                    <asp:BoundField DataField="DiasCierre" HeaderText="Prom. días cierre" DataFormatString="{0:N2}" NullDisplayText="—" />
                    <asp:BoundField DataField="TotalInteracciones" HeaderText="Interacciones" />
                    <asp:BoundField DataField="PracticasAplicadas" HeaderText="Prácticas aplicadas" />
                </Columns>
            </asp:GridView>
        </div>
    </div>


    <div class="crm-card p-3 mt-4">
        <h5 class="fw-semibold mb-2">Efectividad de mejores prácticas</h5>
        <p class="text-muted small mb-3">Comparación entre oportunidades con y sin aplicación de prácticas comerciales.</p>
        <div class="table-responsive">
            <asp:GridView ID="gvEfectividad" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered table-hover crm-table mb-0" GridLines="None" EmptyDataText="No existen datos para comparar.">
                <Columns>
                    <asp:BoundField DataField="Grupo" HeaderText="Grupo" />
                    <asp:BoundField DataField="TotalOportunidades" HeaderText="Oportunidades" />
                    <asp:BoundField DataField="Ganadas" HeaderText="Ganadas" />
                    <asp:BoundField DataField="Perdidas" HeaderText="Perdidas" />
                    <asp:BoundField DataField="Conversion" HeaderText="Conversión %" DataFormatString="{0:N2}" />
                    <asp:BoundField DataField="MontoGanado" HeaderText="Monto ganado" DataFormatString="{0:N2}" />
                </Columns>
            </asp:GridView>
        </div>
        <div class="small text-muted mt-3">
            Nota: esta comparación muestra una asociación entre el uso de prácticas y los resultados; no demuestra por sí sola que las prácticas causaron las ventas.
   
        </div>
    </div>

</asp:Content>
