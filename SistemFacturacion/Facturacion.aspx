<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Facturacion.aspx.cs" Inherits="SistemFacturacion.Facturacion" %>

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
                <li><a href="Inicio.aspx">Inicio</a></li>
                <li><a href="Clientes.aspx">Cliente</a></li>
                <li><a  class="active" href="Facturacion.aspx">Facturacion</a></li>
                <li><a href="#about">About</a></li>
               </ul>
         </div>
        <div>
            <h2>Modulo de facturas</h2>
            </div>
        <div>
            <asp:GridView ID="GridView1" runat="server"></asp:GridView>
        </div>
    </form>
</body>
</html>
