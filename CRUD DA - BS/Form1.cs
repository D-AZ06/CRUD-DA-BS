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

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            Productos productos = new Productos();

            productos.Id = int.Parse(txtId1.Text);
            productos.Nombre = txtNombre1.Text;
            productos.Precio = float.Parse(txtprecio1.Text);
            productos.Cantidad = int.Parse(txtcantidad1.Text);

            if ((productos.Precio == 0) || (productos.Cantidad == 0) || (txtNombre1.Text == "") || (txtId1.Text == ""))
            {
                MessageBox.Show("Los datos ingresados son nulos o están vacios, por favor corregir");
            }
            else
            {
                Carrito.Add(productos);

                MessageBox.Show("Producto agregado al carrito con exito");
                dataGridView1.DataSource = null;
                dataGridView1.DataSource = Carrito;
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            int id = int.Parse(txtID2.Text);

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
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            int id = int.Parse(txtID2.Text);

            foreach (var item in Carrito)
            {
                if (item.Id == id)
                {
                    item.Nombre = txtnombre2.Text;
                    item.Precio = float.Parse(txtprecio2.Text);
                    item.Cantidad = int.Parse(txtcantidad2.Text);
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

                txtID2.Text = fila.Cells["Id"].Value.ToString();
                txtnombre2.Text = fila.Cells["Nombre"].Value.ToString();
                txtprecio2.Text = fila.Cells["Precio"].Value.ToString();
                txtcantidad2.Text = fila.Cells["Cantidad"].Value.ToString();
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
            txtId1.Text = "";
            txtNombre1.Text = "";
            txtprecio1.Text = "";
            txtcantidad1.Text = "";
            
        }

        private void btnLimpiar2_Click(object sender, EventArgs e)
        {
            txtID2.Text = "";
            txtnombre2.Text = "";
            txtprecio2.Text = "";
            txtcantidad2.Text = "";
        }

       
    }
}
