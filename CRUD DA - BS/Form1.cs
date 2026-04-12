using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CRUD_DA___BS
{

    public partial class Form1 : Form
    {
        List<Productos> Carrito = new List<Productos>();

        public Form1()
        {
            InitializeComponent();
            CargarCombos();
        }

        public void soloNumeros(KeyPressEventArgs e)
        {
            // char.IsDigit verifica si es un número
            // char.IsControl verifica si es una tecla de control (como borrar)
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                MessageBox.Show("Caracter invalido, ingrese solo números");
                e.Handled = true; // "Ataja" el evento y no deja pasar el carácter
            }
        }

        public void soloLetras(KeyPressEventArgs e)
        {
            // char.IsLetter verifica si es una letra
            // char.IsControl verifica si es una tecla de control (como borrar)
            if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                MessageBox.Show("Caracter invalido, ingrese solo letras");
                e.Handled = true; // "Ataja" el evento y no deja pasar el carácter
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre1.Text) ||
                string.IsNullOrWhiteSpace(txtprecio1.Text) ||
                string.IsNullOrWhiteSpace(txtcantidad1.Text))
            {
                MessageBox.Show("Campos vacíos, por favor completar", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!float.TryParse(txtprecio1.Text, out float precio) ||
                !int.TryParse(txtcantidad1.Text, out int cantidad))
            {
                MessageBox.Show("Datos inválidos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (precio == 0 || cantidad == 0)
            {
                MessageBox.Show("Precio o cantidad no pueden ser 0", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int id = int.Parse(cmbIdAgregar.SelectedItem.ToString());

            Productos productos = new Productos()
            {
                Id = id,
                Nombre = txtNombre1.Text,
                Precio = precio,
                Cantidad = cantidad
            };

            Carrito.Add(productos);

            MessageBox.Show("Producto agregado con éxito", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

            dataGridView1.DataSource = null;
            dataGridView1.DataSource = Carrito;

            CargarCombos();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {

            if (cmbIdEditar.SelectedItem == null)
            {
                MessageBox.Show("Seleccione un ID");
                return;
            }

            int id = int.Parse(cmbIdEditar.SelectedItem.ToString());

            for (int i = 0; i < Carrito.Count; i++)
            {
                if (Carrito[i].Id == id)
                {
                    Carrito.RemoveAt(i);
                    break;
                }
            }

            dataGridView1.DataSource = null;
            dataGridView1.DataSource = Carrito;
            CargarCombos();
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (cmbIdEditar.SelectedItem == null)
            {
                MessageBox.Show("Seleccione un ID");
                return;
            }

            int id = int.Parse(cmbIdEditar.SelectedItem.ToString());

            if (!float.TryParse(txtprecio2.Text, out float precio) ||
                !int.TryParse(txtcantidad2.Text, out int cantidad))
            {
                MessageBox.Show("Datos inválidos");
                return;
            }

            foreach (var item in Carrito)
            {
                if (item.Id == id)
                {
                    item.Nombre = txtnombre2.Text;
                    item.Precio = precio;
                    item.Cantidad = cantidad;
                }
            }

            dataGridView1.DataSource = null;
            dataGridView1.DataSource = Carrito;

        }

        private void btnMostrar_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = Carrito;
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dataGridView1.Rows[e.RowIndex];

                cmbIdEditar.SelectedItem = fila.Cells[0].Value.ToString();

                txtnombre2.Text = fila.Cells[1].Value.ToString();
                txtprecio2.Text = fila.Cells[2].Value.ToString();
                txtcantidad2.Text = fila.Cells[3].Value.ToString();
            }
        }


        private void txtId1_KeyPress(object sender, KeyPressEventArgs e)
        {
            soloNumeros(e);
        }

        private void txtprecio1_KeyPress(object sender, KeyPressEventArgs e)
        {
            soloNumeros(e);
        }

        private void txtcantidad1_KeyPress(object sender, KeyPressEventArgs e)
        {
            soloNumeros(e);
        }

        private void txtID2_KeyPress(object sender, KeyPressEventArgs e)
        {
            soloNumeros(e);
        }

        private void txtprecio2_KeyPress(object sender, KeyPressEventArgs e)
        {
            soloNumeros(e);
        }

        private void txtcantidad2_KeyPress(object sender, KeyPressEventArgs e)
        {
            soloNumeros(e);
        }

        private void btnLimpiar1_Click(object sender, EventArgs e)
        {
            cmbIdAgregar.SelectedItem = null;
            txtNombre1.Text = "";
            txtprecio1.Text = "";
            txtcantidad1.Text = "";
            
        }

        private void btnLimpiar2_Click(object sender, EventArgs e)
        {
            cmbIdEditar.SelectedItem = null;
            txtnombre2.Text = "";
            txtprecio2.Text = "";
            txtcantidad2.Text = "";
        }

        private void txtNombre1_KeyPress(object sender, KeyPressEventArgs e)
        {
            soloLetras(e);
        }

       

        private void CargarCombos()
        {
            // =========================
            // COMBO AGREGAR (IDs nuevos)
            // =========================
            cmbIdAgregar.Items.Clear();

            int siguienteId = Carrito.Count > 0 ? Carrito.Max(p => p.Id) + 1 : 1;

            for (int i = siguienteId; i < siguienteId + 10; i++)
            {
                cmbIdAgregar.Items.Add(i);
            }

            if (cmbIdAgregar.Items.Count > 0)
                cmbIdAgregar.SelectedIndex = 0;


            // =========================
            // COMBO EDITAR / ELIMINAR (IDs existentes)
            // =========================
            cmbIdEditar.Items.Clear();

            foreach (var item in Carrito)
            {
                cmbIdEditar.Items.Add(item.Id);
            }

            if (cmbIdEditar.Items.Count > 0)
                cmbIdEditar.SelectedIndex = 0;
        }
    }

}
