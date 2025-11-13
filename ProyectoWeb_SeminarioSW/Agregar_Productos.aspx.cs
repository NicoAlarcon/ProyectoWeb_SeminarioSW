using Microsoft.Ajax.Utilities;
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
    public partial class Contact : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack) {
                lbl_MensajeGuardado.Text = "";
                CargarID();
            }
            
        }
        private void CargarID()
        {
            string cs = System.Configuration.ConfigurationManager
                            .ConnectionStrings["PgCnx"].ConnectionString;

            using (var con = new NpgsqlConnection(cs))
            using (var cmd = new NpgsqlCommand("SELECT max(\"ID\") + 1 AS NUEVO_ID FROM public.\"Productos\" ", con))
            using (var da = new NpgsqlDataAdapter(cmd))
            {
                var dt = new DataTable();
                con.Open();
                da.Fill(dt);

                if (dt.Rows.Count > 0)
                {
                    lbl_IDProudcto.Text = dt.Rows[0]["NUEVO_ID"].ToString().Trim();
                }
            }
        }

        protected void btn_Volver_Click(object sender, EventArgs e)
        {
            Response.Redirect("Productos.aspx");
        }

        protected void btn_Agregar_Click(object sender, EventArgs e)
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
            string sql = "INSERT INTO public.\"Productos\" VALUES (@id,@descripcion)";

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
                    lbl_MensajeGuardado.Text = $"{filas} registro(s) insertado(s) correctamente.";

                    txtDescripcion.Text = "";

                    CargarID();

                }
                catch (Exception ex)
                {
                    lbl_MensajeGuardado.Text = "Error: " + ex.Message;
                }
            }
        }
    }
}