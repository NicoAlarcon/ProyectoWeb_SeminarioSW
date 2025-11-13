<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Modificar_Sucursal.aspx.cs" Inherits="ProyectoWeb_SeminarioSW.Modificar_Sucursal" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

            <main aria-labelledby="title">
        <%--<h2 id="title"><%: Title %>.</h2>--%>
        <h3>Modificar Sucursales</h3>
        <br />
        <br />
        <div>
            <label>ID:</label>
            <asp:Label ID="lbl_IDSucursal" runat ="server" ></asp:Label>          
        </div>
        <br />
        <div>
            <label>Descripción</label>:
            <asp:TextBox ID="txtDescripcion" runat="server" MaxLength="200" Width="400" />
        </div>
        <div>
        <br />
            <asp:Button ID="btn_Modificar" runat="server" Text="Modificar" OnClick="btn_Modificar_Click" /><asp:Button ID="btn_Volver" runat ="server" Text="Volver" OnClick="btn_Volver_Click" />
        </div>
        <br />
        <asp:Label runat ="server" ID="lbl_MensajeGuardado"></asp:Label>
        <br />
    </main>

</asp:Content>
