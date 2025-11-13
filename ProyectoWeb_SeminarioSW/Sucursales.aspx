<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Sucursales.aspx.cs" Inherits="ProyectoWeb_SeminarioSW.Sucursales" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div>
    <table id="tblprincipal" style="width:100%;text-align :center">
        <tr>
            <td style="text-align:center">
                <asp:GridView ID="GV_Sucursales" runat="server" AutoGenerateColumns="False" OnSelectedIndexChanged="GV_Sucursales_SelectedIndexChanged" OnRowCommand="GV_Sucursales_RowCommand">
                    <Columns>
                        <asp:ButtonField Text="Modificar" CommandName="Modificar" ButtonType="Button"  />
                        <asp:ButtonField Text="Eliminar" CommandName="Eliminar" ButtonType="Button"  />
                        <asp:BoundField HeaderText="ID" DataField="ID" />
                        <asp:BoundField HeaderText="Sucursal" DataField="Descripcion" />
                    </Columns>

                </asp:GridView>
            </td>
        </tr>
        <tr>
            <td>
                <asp:Button runat="server" ID="btnAgregar" OnClick="btnAgregar_Click" Text ="Nueva Sucursal"/>
            </td>
        </tr>
    </table>
    </div>

</asp:Content>
