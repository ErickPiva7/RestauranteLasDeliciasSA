using CapaDatos;
using CapaLogica;
using ComponentFactory.Krypton.Toolkit;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CapaPrecentacion
{
    public partial class FrmGestionPedidos : KryptonForm
    {
        CL_GestionPedidos cL_GestionPedidos = new CL_GestionPedidos();
        CD_GestionPedidos cd_GestionPedidos = new CD_GestionPedidos();

        public FrmGestionPedidos()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
        private void MtdConsultarPedidos()
        {
            DataTable DtProveedores = cd_GestionPedidos.MtdConsultar();
            dgvGestionPagos.DataSource = DtProveedores;
        }


        private void FrmGestionPedidos_Load(object sender, EventArgs e)
        {
            MtdConsultarPedidos();
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void MtdLimpiar()
        {
            txtCodigoPedido.Text = "";
            dtpFecha.Value = DateTime.Now;
            cboxMenuProducto.Text = "";
            txtCantidad.Text = "";
            txtPrecio.Text = "";
            txtPrecioTotal.Text = "";
            txtPropina.Text = "";
            txtTotalpedido.Text = "";
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            MtdLimpiar();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(dtpFecha.Text) || string.IsNullOrEmpty(cboxMenuProducto.Text) || string.IsNullOrEmpty(txtCantidad.Text) || string.IsNullOrEmpty(txtPrecio.Text) || string.IsNullOrEmpty(txtPrecioTotal.Text) || string.IsNullOrEmpty(txtPropina.Text) || string.IsNullOrEmpty(txtTotalpedido.Text))
            {
                MessageBox.Show("Favor completar formulario", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                DateTime Fecha = DateTime.Now;
                string MenuProducto = cboxMenuProducto.Text;
                int Cantidad = Convert.ToInt32(txtCantidad.Text);

                double Precio = cL_GestionPedidos.MtdPrecio(MenuProducto);
                double PrecioTotal = cL_GestionPedidos.MtdPrecioTotal(Precio, Cantidad);
                double Propina = cL_GestionPedidos.MtdPropina(MenuProducto, PrecioTotal); //MANDAR A LLAMAR LAS COSAS
                double TotalPedido = cL_GestionPedidos.MtdPrecioFinal(PrecioTotal, Propina);


                try
                {
                    cd_GestionPedidos.MtdAgregarPedidos(Fecha, MenuProducto, Cantidad, Precio, PrecioTotal, Propina, TotalPedido);
                    MessageBox.Show("Datos agregados correctamente", "Correcto", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    MtdConsultarPedidos();
                    MtdLimpiar();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dgvGestionPagos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            var FilaSeleccionada = dgvGestionPagos.SelectedRows[0];

            if (FilaSeleccionada.Index == dgvGestionPagos.Rows.Count - 1)
            {
                MessageBox.Show("Seleccione una fila con datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                txtCodigoPedido.Text = dgvGestionPagos.SelectedCells[0].Value.ToString();
                dtpFecha.Text = dgvGestionPagos.SelectedCells[1].Value.ToString();
                txtCantidad.Text = dgvGestionPagos.SelectedCells[2].Value.ToString();
                cboxMenuProducto.Text = dgvGestionPagos.SelectedCells[3].Value.ToString();
                txtPrecio.Text = dgvGestionPagos.SelectedCells[4].Value.ToString();
                txtPrecioTotal.Text = dgvGestionPagos.SelectedCells[5].Value.ToString();
                txtPropina.Text = dgvGestionPagos.SelectedCells[6].Value.ToString();
                txtTotalpedido.Text = dgvGestionPagos.SelectedCells[7].Value.ToString();
            }

        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtCodigoPedido.Text) || string.IsNullOrEmpty(dtpFecha.Text) || string.IsNullOrEmpty(cboxMenuProducto.Text) || string.IsNullOrEmpty(txtCantidad.Text) || string.IsNullOrEmpty(txtPrecio.Text)
                || string.IsNullOrEmpty(txtPrecio.Text) || string.IsNullOrEmpty(txtTotalpedido.Text))
            {
                MessageBox.Show("Favor completar formulario", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                int CodigoDePedido = int.Parse(txtCodigoPedido.Text);
                DateTime Fecha = DateTime.Now;
                string MenuProducto = cboxMenuProducto.Text;
                int Cantidad = int.Parse(txtCantidad.Text);
                
                
                double Precio = double.Parse(txtPrecio.Text);
                double PrecioTotal = double.Parse(txtPrecioTotal.Text);
                double Propina = double.Parse(txtPropina.Text);
                double TotalPedido = double.Parse(txtTotalpedido.Text);

                try
                {
                    cd_GestionPedidos.MtdEditarPedidos(CodigoDePedido, Fecha, MenuProducto, Cantidad, Precio, PrecioTotal, Propina, TotalPedido);
                    MessageBox.Show("Datos actualizados correctamente", "Correcto", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    MtdConsultarPedidos();
                    MtdLimpiar();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtCodigoPedido.Text))
            {
                MessageBox.Show("Favor seleccionar fila a eliminar", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                int CodigoDePedido = int.Parse(txtCodigoPedido.Text);

                try
                {
                    cd_GestionPedidos.MtdEliminarPedidos(CodigoDePedido);
                    MessageBox.Show("Dato eliminado correctamente", "Correcto", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    MtdConsultarPedidos();
                    MtdLimpiar();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

        }

        public void cboxMenuProducto_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtCantidad.Text))
            {
                MessageBox.Show("POR FAVOR SELECCIONA LA CANTIDAD", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                try
                {
                int Cantidad = int.Parse(txtCantidad.Text);
                string MenuProducto = cboxMenuProducto.Text;
                
                double Precio = cL_GestionPedidos.MtdPrecio(MenuProducto);
                double PrecioTotal = cL_GestionPedidos.MtdPrecioTotal(Precio, Cantidad);
                double Propina = cL_GestionPedidos.MtdPropina(MenuProducto, PrecioTotal); //MANDAR A LLAMAR LAS COSAS
                double TotalPedido = cL_GestionPedidos.MtdPrecioFinal(PrecioTotal, Propina);

                txtPrecio.Text = Precio.ToString("c");
                txtPrecioTotal.Text = PrecioTotal.ToString("c");
                txtPropina.Text = Propina.ToString("c");
                txtTotalpedido.Text = TotalPedido.ToString("c");

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
                

            
        }

        public void txtCantidad_TextChanged(object sender, EventArgs e)
        {
           

            
            
        }

        public void txtPrecioTotal_TextChanged(object sender, EventArgs e) 
        {
           
        }

        public void buttonSpecAny1_Click(object sender, EventArgs e)
        {
            
        }

        private void txtTotalpedido_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtPropina_TextChanged(object sender, EventArgs e)
        {
         
        }

        private void txtPrecio_TextChanged(object sender, EventArgs e)
        {

        }

        private void dgvGestionPagos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
