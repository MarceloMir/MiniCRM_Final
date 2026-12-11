<%@ Page Language="VB" AutoEventWireup="false" CodeBehind="Login.aspx.vb" Inherits="MiniCRM_Final.LoginPage" %>

<!DOCTYPE html>
<html lang="es">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Mini-CRM · Ingreso</title>
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/bootstrap/5.3.3/css/bootstrap.min.css" />
</head>
<body class="bg-light">
    <form id="form1" runat="server">
        <div class="container" style="max-width: 420px; margin-top: 12vh;">
            <div class="card shadow-sm">
                <div class="card-body p-4">
                    <h4 class="text-center mb-1">Mini-CRM</h4>
                    <p class="text-center text-muted">Ingreso al sistema</p>
                    <asp:Panel ID="pnlError" runat="server" Visible="false" CssClass="alert alert-danger">
                        <asp:Label ID="lblError" runat="server" />
                    </asp:Panel>
                    <div class="mb-3">
                        <label class="form-label">Correo</label>
                        <asp:TextBox ID="txtCorreo" runat="server" CssClass="form-control" MaxLength="120" />
                    </div>
                    <div class="mb-3">
                        <label class="form-label">Contraseña</label>
                        <asp:TextBox ID="txtClave" runat="server" TextMode="Password" CssClass="form-control" MaxLength="60" />
                    </div>
                    <asp:Button ID="btnIngresar" runat="server" Text="Ingresar" CssClass="btn btn-primary w-100" OnClick="btnIngresar_Click" />

                    <asp:Button ID="btnIrRegistro" runat="server" Text="Crear una cuenta" CssClass="btn btn-outline-dark w-100 mt-2" PostBackUrl="~/Registro.aspx"
                        CausesValidation="false" />

                </div>
            </div>
        </div>
    </form>
</body>
</html>
