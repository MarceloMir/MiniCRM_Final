
<%@ Page Language="VB" AutoEventWireup="false" CodeBehind="Registro.aspx.vb" Inherits="MiniCRM_Final.RegistroPage" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Crear cuenta - MiniCRM</title>
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <style>
        body {
            font-family: Arial, sans-serif;
            background: #f3f4f6;
            margin: 0;
            padding: 30px 15px;
        }
        .contenedor {
            max-width: 520px;
            margin: auto;
            background: white;
            padding: 30px;
            border-radius: 12px;
            box-shadow: 0 4px 15px #00000012;
        }
        h2 { margin-top: 0; color: #222; }
        .campo { margin-bottom: 14px; }
        .campo label {
            display: block;
            margin-bottom: 6px;
            font-weight: bold;
        }
        .campo input {
            box-sizing: border-box;
            width: 100%;
            padding: 11px;
            border: 1px solid #ccc;
            border-radius: 6px;
        }
        .boton {
            width: 100%;
            padding: 12px;
            background: #252525;
            color: white;
            border: 0;
            border-radius: 6px;
            cursor: pointer;
            font-weight: bold;
        }
        .mensaje { display: block; margin: 12px 0; }
        .enlace { display: block; margin-top: 18px; text-align: center; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="contenedor">
            <h2>Crear cuenta</h2>
            <p>Completa tus datos para registrarte en MiniCRM.</p>

            <div class="campo">
                <label>Cédula</label>
                <asp:TextBox ID="txtCedula" runat="server" MaxLength="10" />
            </div>

            <div class="campo">
                <label>Nombres</label>
                <asp:TextBox ID="txtNombres" runat="server" MaxLength="80" />
            </div>

            <div class="campo">
                <label>Apellidos</label>
                <asp:TextBox ID="txtApellidos" runat="server" MaxLength="80" />
            </div>

            <div class="campo">
                <label>Nombre de usuario</label>
                <asp:TextBox ID="txtNombreUsuario" runat="server" MaxLength="40" />
            </div>

            <div class="campo">
                <label>Correo electrónico</label>
                <asp:TextBox ID="txtCorreo" runat="server" TextMode="Email" MaxLength="100" />
            </div>

            <div class="campo">
                <label>Contraseña</label>
                <asp:TextBox ID="txtClave" runat="server" TextMode="Password" />
            </div>

            <div class="campo">
                <label>Confirmar contraseña</label>
                <asp:TextBox ID="txtConfirmarClave" runat="server" TextMode="Password" />
            </div>

            <asp:Label ID="lblMensaje" runat="server" CssClass="mensaje" />

            <asp:Button ID="btnRegistrar" runat="server"
                Text="Crear cuenta" CssClass="boton"
                OnClick="btnRegistrar_Click" />

            <asp:HyperLink ID="lnkLogin" runat="server"
                NavigateUrl="~/Login.aspx" CssClass="enlace">
                Ya tengo una cuenta. Iniciar sesión
            </asp:HyperLink>
        </div>
    </form>
</body>
</html>
