<%@ Page Title="Agregar Productos" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Agregar_Productos.aspx.cs" Inherits="ProyectoWeb_SeminarioSW.Contact" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <main aria-labelledby="title">
        <%--<h2 id="title"><%: Title %>.</h2>--%>
        <h3>Agregar Productos</h3>
        <br />
        <br />
        <div>
            <label>ID:</label>
            <asp:Label ID="lbl_IDProudcto" runat ="server" ></asp:Label>          
        </div>
        <br />
        <div>
            <label>Descripción</label>:
            <asp:TextBox ID="txtDescripcion" runat="server" MaxLength="200" Width="400" />
        </div>
        <div>
        <br />
            <asp:Button ID="btn_Agregar" runat="server" Text="Agregar" OnClick="btn_Agregar_Click" /><asp:Button ID="btn_Volver" runat ="server" Text="Volver" OnClick="btn_Volver_Click" />
        </div>
        <br />
        <asp:Label runat ="server" ID="lbl_MensajeGuardado"></asp:Label>
        <br />
    </main>
</asp:Content>
