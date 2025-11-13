using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ProyectoWeb_SeminarioSW
{
    public partial class Sucursales : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                CargarSucursales();
        }
        private void CargarSucursales()
        {
            string cs = System.Configuration.ConfigurationManager
                            .ConnectionStrings["PgCnx"].ConnectionString;

            using (var con = new NpgsqlConnection(cs))
            using (var cmd = new NpgsqlCommand("SELECT \"ID\", \"Descripcion\" FROM public.\"Sucursales\" ORDER BY \"ID\"", con))
            using (var da = new NpgsqlDataAdapter(cmd))
            {
                var dt = new DataTable();
                con.Open();
                da.Fill(dt);
                GV_Sucursales.DataSource = dt;
                GV_Sucursales.DataBind();
            }
        }
        protected void btnAgregar_Click(object sender, EventArgs e)
        {
            Response.Redirect("Agregar_Sucursales.aspx");
        }

        protected void GV_Sucursales_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void GV_Sucursales_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Modificar")
            {
                // Obtener el índice de la fila donde se presionó el botón
                int index = Convert.ToInt32(e.CommandArgument);

                // Obtener el ID de la fila (por ejemplo, la primera celda)
                GridViewRow fila = GV_Sucursales.Rows[index];
                string id = fila.Cells[2].Text;

                // Redirigir a otra página, por ejemplo:
                Response.Redirect("Modificar_Sucursal.aspx?ID=" + id);
            }

            if (e.CommandName == "Eliminar")
            {
                // Obtener el índice de la fila donde se presionó el botón
                int index = Convert.ToInt32(e.CommandArgument);

                // Obtener el ID de la fila (por ejemplo, la primera celda)
                GridViewRow fila = GV_Sucursales.Rows[index];
                string id = fila.Cells[2].Text;


                string cs = System.Configuration.ConfigurationManager
                    .ConnectionStrings["PgCnx"].ConnectionString;

                // Consulta SQL parametrizada
                string sql = " DELETE FROM public.\"Sucursales\" where \"ID\" = @id ";

                using (var con = new NpgsqlConnection(cs))
                using (var cmd = new NpgsqlCommand(sql, con))
                {
                    // Agregar parámetros seguros
                    cmd.Parameters.AddWithValue("@id", int.Parse(id));

                    try
                    {
                        con.Open();
                        int filas = cmd.ExecuteNonQuery();

                    }
                    catch (Exception ex)
                    {
                    }
                }

                // Redirigir a otra página, por ejemplo:
                Response.Redirect("Sucursales.aspx");
            }
        }
    }
}