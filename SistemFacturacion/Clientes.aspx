<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Clientes.aspx.cs" Inherits="SistemFacturacion.Clientes" %>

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
                   <li><a  class="active" href="Clientes.aspx">Cliente</a></li>
                   <li><a href="Facturacion.aspx">Facturacion</a></li>
                   <li><a href="#about">About</a></li>
             </ul>
        </div>
        <div>
            <h2>Catalogo de clientes</h2>
        </div>
        
        <div>

    <asp:TextBox ID="txtCod" runat="server" Placeholder="ID" Type="number"> </asp:TextBox>

    <asp:TextBox ID="txtNom" runat="server" Placeholder="Nombre" MaxLength="50" Type="text" > </asp:TextBox>

    <asp:TextBox ID="txtTel" runat="server" Placeholder="Telefono" MaxLength="10" Type="number"  > </asp:TextBox>

    <asp:TextBox ID="txtDir" runat="server" Placeholder="Direccion" MaxLength="100" Type="text" > </asp:TextBox>

            <br />

            <asp:Label Text="" ID="Lerror" runat="server" Visible="false"></asp:Label>

        </div>
        <div>

            <asp:Button ID="Button1" runat="server" Text="Agregar" OnClick="Button1_Click" />
            <asp:Button ID="Button2" runat="server" Text="Modificar" OnClick="Button2_Click" />
            <asp:Button ID="Button3" runat="server" Text="Eliminar" OnClick="Button3_Click" />

        </div>
         <div>

     <asp:GridView ID="GridView1" runat="server"></asp:GridView>

 </div>
    </form>
</body>
</html>
