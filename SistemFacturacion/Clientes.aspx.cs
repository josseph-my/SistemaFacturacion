using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace SistemFacturacion
{
    public partial class Clientes : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LlenarGrid();
            }
        }
        protected void LlenarGrid()
        {
            string constr = ConfigurationManager.ConnectionStrings["conex"].ConnectionString;
            using (SqlConnection con = new SqlConnection(constr))
            {
                using (SqlCommand cmd = new SqlCommand("SELECT *  FROM Cliente"))
                {
                    using (SqlDataAdapter sda = new SqlDataAdapter())
                    {
                        cmd.Connection = con;
                        sda.SelectCommand = cmd;
                        using (DataTable dt = new DataTable())
                        {
                            sda.Fill(dt);
                            GridView1.DataSource = dt;
                            GridView1.DataBind();
                        }
                    }
                }
            }
        }
        protected void Button1_Click(object sender, EventArgs e)
        {
            // boton de Ingresar Clientes
            if (Lerror.Visible == true)
            {
                Lerror.Visible = false;
            }
            try
            {
                String s = System.Configuration.ConfigurationManager.ConnectionStrings["conex"].ConnectionString;
                SqlConnection conexion = new SqlConnection(s);
                conexion.Open();
                SqlCommand comando = new SqlCommand(" INSERT INTO Cliente (nombre, telefono, direccion) VALUES('" + txtNom.Text + "', '" + txtTel.Text + "'," +
                    " '" + txtDir.Text + "')", conexion);
                comando.ExecuteNonQuery();
                conexion.Close();
                LlenarGrid();
                txtCod.Text = string.Empty;
                txtNom.Text = string.Empty;
                txtTel.Text = string.Empty;
                txtDir.Text = string.Empty;
            }
            catch (Exception)
            {
                Lerror.Visible = true;
                Lerror.Text = "Error al insertar el cliente, verifique los datos e intente de nuevo.";
            }
           
        }
        protected void Button3_Click(object sender, EventArgs e)
        {
            // boton de Eliminar Clientes
            if (Lerror.Visible) {
                Lerror.Visible = false;
            }
            try
            {
                String s = System.Configuration.ConfigurationManager.ConnectionStrings["conex"].ConnectionString;
                SqlConnection conexion = new SqlConnection(s);
                conexion.Open();
                SqlCommand comando = new SqlCommand(" DELETE Cliente WHERE id ='" + txtCod.Text + "'", conexion);
                comando.ExecuteNonQuery();
                conexion.Close();
                LlenarGrid();
                txtCod.Text = string.Empty;
                txtNom.Text = string.Empty;
                txtTel.Text = string.Empty;
                txtDir.Text = string.Empty;
            }
            catch (Exception)
            {
                Lerror.Visible = true;
                Lerror.Text = "Error al eliminar el cliente, verifique el ID e intente de nuevo.";
            }
           
        }
        protected void Button2_Click(object sender, EventArgs e)
        {
            // boton de Modificar Clientes
            if (Lerror.Visible)
                { Lerror.Visible = false; }
            try
            {
                String s = System.Configuration.ConfigurationManager.ConnectionStrings["conex"].ConnectionString;
                SqlConnection conexion = new SqlConnection(s);
                conexion.Open();
                SqlCommand comando = new SqlCommand(" UPDATE Cliente set nombre = '" + txtNom.Text + "', telefono = '" + txtTel.Text + "', direccion = '" + txtDir.Text + "'" +
                    "   WHERE id ='" + txtCod.Text + "'", conexion);
                comando.ExecuteNonQuery();
                conexion.Close();
                LlenarGrid();
                txtCod.Text = string.Empty;
                txtNom.Text = string.Empty;
                txtTel.Text = string.Empty;
                txtDir.Text = string.Empty;
            }
            catch
            {
                Lerror.Visible = true;
                Lerror.Text = "Error al Modificar el cliente, verifique los datos e intente de nuevo.";
            }
        }

        

       
    }
}