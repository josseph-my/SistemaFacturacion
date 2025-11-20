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
    public partial class Inicio : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void LlenarGridDetalle()
        {
            if (string.IsNullOrEmpty(txtNumFactura.Text)) return;

            string constr = ConfigurationManager.ConnectionStrings["conex"].ConnectionString;
            using (SqlConnection con = new SqlConnection(constr))
            {
                // cargamos un grid solo para la factura actual
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM DetalleFactura WHERE id = '" + txtNumFactura.Text + "'"))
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

        // creamos la factura en la que vamos a trabajar en la tabla Factura
        protected void btnNuevaFactura_Click(object sender, EventArgs e)
        {
            if (LerrorHead.Visible) LerrorHead.Visible = false;

            try
            {
                String s = System.Configuration.ConfigurationManager.ConnectionStrings["conex"].ConnectionString;
                using (SqlConnection conexion = new SqlConnection(s))
                {
                    conexion.Open();
                    // usamos el SELECT SCOPE_IDENTITY()' para obtener el ID que se crea del identity
                    string sql = "INSERT INTO Factura (cajero, idCliente) VALUES('" + txtCajero.Text + "', '" + txtIdCliente.Text + "'); SELECT SCOPE_IDENTITY();";

                    SqlCommand comando = new SqlCommand(sql, conexion);

                    // tomamos el ID generado con el ExecuteScalar
                    int idGenerado = Convert.ToInt32(comando.ExecuteScalar());

                    // ponemos ese ID en el cuadro de texto para indicar la factura actual
                    txtNumFactura.Text = idGenerado.ToString();
                }

                // limpiamos el grid si hace una nueva factura
                GridView1.DataSource = null;
                GridView1.DataBind();
            }
            catch (Exception)
            {
                LerrorHead.Visible = true;
                LerrorHead.Text = "Error al crear factura. Verifique que el ID Cliente exista.";
            }
        }

        // agregamos articulos en detalle factura
        protected void btnAgregarItem_Click(object sender, EventArgs e)
        {
            if (LerrorDetalle.Visible) LerrorDetalle.Visible = false;

            // vemos si ya se creo la factura
            if (string.IsNullOrEmpty(txtNumFactura.Text))
            {
                LerrorDetalle.Visible = true;
                LerrorDetalle.Text = "Primero debe crear la factura";
                return;
            }

            try
            {
                // calculamos el subtotal 
                decimal precio = Convert.ToDecimal(txtPrecio.Text);
                int cantidad = Convert.ToInt32(txtCantidad.Text);
                decimal subtotal = precio * cantidad;

                String s = System.Configuration.ConfigurationManager.ConnectionStrings["conex"].ConnectionString;
                SqlConnection conexion = new SqlConnection(s);
                conexion.Open();

                // Usamos el txtNumFactura.Text para el id FK
                string sql = "INSERT INTO DetalleFactura (id, articulo, precio, cantidad, subtotal) " +
                             "VALUES('" + txtNumFactura.Text + "', '" + txtArticulo.Text + "', '" + txtPrecio.Text + "', '" + txtCantidad.Text + "', '" + subtotal.ToString().Replace(",", ".") + "')";

                SqlCommand comando = new SqlCommand(sql, conexion);
                comando.ExecuteNonQuery();
                conexion.Close();

                // actualizamos el Grid y limpiamos los espacios
                LlenarGridDetalle();
                txtArticulo.Text = string.Empty;
                txtPrecio.Text = string.Empty;
                txtCantidad.Text = string.Empty;
            }
            catch (Exception ex)
            {
                LerrorDetalle.Visible = true;
                LerrorDetalle.Text = "Error al agregar artículo. Verifique los datos";
            }
        }
    }
}