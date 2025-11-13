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
    public partial class Modificar_Producto : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string id = Request.QueryString["ID"].ToString();
                CargarDescripcion(id);
            
            }
        }
        private void CargarDescripcion(string ID)
        {
            string cs = System.Configuration.ConfigurationManager
                            .ConnectionStrings["PgCnx"].ConnectionString;

            using (var con = new NpgsqlConnection(cs))
            using (var cmd = new NpgsqlCommand("SELECT \"Descripcion\" AS Descripcion FROM public.\"Productos\" where \"ID\" = " + ID.ToString().Trim(), con))
            using (var da = new NpgsqlDataAdapter(cmd))
            {
                var dt = new DataTable();
                con.Open();
                da.Fill(dt);

                lbl_IDProudcto.Text = ID.ToString().Trim();
                txtDescripcion.Text = dt.Rows[0]["Descripcion"].ToString().Trim();
            }
        }
        protected void btn_Modificar_Click(object sender, EventArgs e)
        {
            if (lbl_IDProudcto.Text.Trim() == "" || txtDescripcion.Text.Trim() == "")
            {
                return;
            }


            string idTexto = lbl_IDProudcto.Text.Trim();
            string descripcion = txtDescripcion.Text.Trim();

            string cs = System.Configuration.ConfigurationManager
                .ConnectionStrings["PgCnx"].ConnectionString;

            // Consulta SQL parametrizada
            string sql = " UPDATE public.\"Productos\" SET \"Descripcion\" = @descripcion where \"ID\" = @id ";

            using (var con = new NpgsqlConnection(cs))
            using (var cmd = new NpgsqlCommand(sql, con))
            {
                // Agregar parámetros seguros
                cmd.Parameters.AddWithValue("@id", int.Parse(idTexto));
                cmd.Parameters.AddWithValue("@descripcion", descripcion);

                try
                {
                    con.Open();
                    int filas = cmd.ExecuteNonQuery();
                    lbl_MensajeGuardado.Text = $"{filas} registro modificado correctamente.";

                }
                catch (Exception ex)
                {
                    lbl_MensajeGuardado.Text = "Error: " + ex.Message;
                }
            }
        }

        protected void btn_Volver_Click(object sender, EventArgs e)
        {
            Response.Redirect("Productos.aspx");
        }
    }
}