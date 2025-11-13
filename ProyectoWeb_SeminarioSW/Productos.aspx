<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Productos.aspx.cs" Inherits="ProyectoWeb_SeminarioSW.Productos" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div>
    <table id="tblprincipal" style="width:100%;text-align :center">
        <tr>
            <td style="text-align:center">
                <asp:GridView ID="GV_Productos" runat="server" AutoGenerateColumns="False" OnSelectedIndexChanged="GV_Productos_SelectedIndexChanged" OnRowCommand ="GV_Productos_RowCommand">
                    <Columns>
                        <asp:ButtonField Text="Modificar" CommandName="Modificar" ButtonType="Button"  />
                        <asp:ButtonField Text="Eliminar" CommandName="Eliminar" ButtonType="Button"  />
                        <asp:BoundField HeaderText="ID" DataField="ID" />
                        <asp:BoundField HeaderText="Producto" DataField="Descripcion" />
                    </Columns>

                </asp:GridView>
            </td>
        </tr>
        <tr>
            <td>
                <asp:Button runat="server" ID="btnAgregar" OnClick="btnAgregar_Click" Text ="Nuevo Producto"/>
            </td>
        </tr>
    </table>
    </div>



</asp:Content>
