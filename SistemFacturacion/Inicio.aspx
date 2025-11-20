<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Inicio.aspx.cs" Inherits="SistemFacturacion.Inicio" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
    <link href="CSS/NavigationBar2.css" rel="stylesheet" />
    <link href="CSS/styleP.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
         <div>
             <ul>
                <li><a class="active" href="Inicio.aspx">Inicio</a></li>
                <li><a href="Clientes.aspx">Cliente</a></li>
                <li><a href="Facturacion.aspx">Facturacion</a></li>
                <li><a href="#about">About</a></li>
             </ul>
         </div>
        <div>
            <h2>Sistema de facturacion</h2>
        </div>
        <br />
        <div>
            <h2>Nueva Factura</h2>
            <asp:Label Text="Cajero:" ID="Label1" runat="server"></asp:Label>
            <asp:TextBox ID="txtCajero" runat="server" Placeholder="Nombre Cajero"></asp:TextBox>

            <asp:Label Text="ID Cliente:" ID="Label2" runat="server"></asp:Label>
            <asp:TextBox ID="txtIdCliente" runat="server" Placeholder="ID Cliente" TextMode="Number"></asp:TextBox>

            <asp:Button ID="btnNuevaFactura" runat="server" Text="Crear Factura" OnClick="btnNuevaFactura_Click" />
            
            <br /><br />
            <asp:Label Text="Factura Actual #:" ID="lblFacturaID" runat="server" Font-Bold="true"></asp:Label>
            <asp:TextBox ID="txtNumFactura" runat="server" ReadOnly="true" BackColor="#E0E0E0"></asp:TextBox>
             <asp:Label Text="" ID="LerrorHead" runat="server" Visible="false" ForeColor="Red"></asp:Label>
        </div>

        <hr />

        <div>
            <h3>Agregar Artículos</h3>
            <asp:TextBox ID="txtArticulo" runat="server" Placeholder="Articulo" MaxLength="100"></asp:TextBox>
            <asp:TextBox ID="txtPrecio" runat="server" Placeholder="Precio" TextMode="Number"></asp:TextBox>
            <asp:TextBox ID="txtCantidad" runat="server" Placeholder="Cantidad" TextMode="Number"></asp:TextBox>

            <asp:Button ID="btnAgregarItem" runat="server" Text="Agregar al Detalle" OnClick="btnAgregarItem_Click" />
            
            <br />
            <asp:Label Text="" ID="LerrorDetalle" runat="server" Visible="false" ForeColor="Red"></asp:Label>
        </div>

        <div>
            <br />
            <asp:GridView ID="GridView1" runat="server"></asp:GridView>
        </div>
    </form>
</body>
</html>
