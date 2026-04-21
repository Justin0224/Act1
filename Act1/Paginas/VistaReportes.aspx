<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="VistaReportes.aspx.cs" Inherits="Act1.Paginas.VistaReportes" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <title>Vista de Reportes</title>
</head>
<body>
    <form id="form1" runat="server">
        <div class="contenedor">
            <h2>Reporte de Personas</h2>

            <asp:GridView
                ID="gvData"
                runat="server"
                AutoGenerateColumns="False"
                Width="100%"
                CellPadding="8"
                GridLines="Both">
                <Columns>
                    <asp:BoundField DataField="Id" HeaderText="ID" />
                    <asp:BoundField DataField="Name" HeaderText="Nombre" />
                    <asp:BoundField DataField="Age" HeaderText="Edad" />
                </Columns>
            </asp:GridView>

            <div class="botones">
                <asp:Button
                    ID="btnGenerarPDF"
                    runat="server"
                    Text="Generar PDF"
                    OnClick="btnGenerarPDF_Click" />
            </div>
        </div>
    </form>
</body>
</html>