using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Contracts;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AgendaProgramacion2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbGenero.Items.Add("Masculino");
            cmbGenero.Items.Add("Femenino");

            cmbEstadoCivil.Items.Add("Soltero/a");
            cmbEstadoCivil.Items.Add("Casado/a");
            cmbEstadoCivil.Items.Add("Divorciado/a");
            cmbEstadoCivil.Items.Add("Viudo/a");


        }

        private void txtApellido_TextChanged(object sender, EventArgs e)
        {

        }

        private void btInsertar_Click(object sender, EventArgs e)
        {
            Contacto c = new Contacto()
            {
                Nombre = txtNombre.Text,
                Apellido = txtApellido.Text,
                FechaNacimiento = dtpFecha.Value,
                Direccion = txtDireccion.Text,
                Genero = cmbGenero.Text,
                EstadoCivil = cmbEstadoCivil.Text,
                Movil = txtMovil.Text,
                Telefono = txtTelefono.Text,
                Correo = txtCorreo.Text
            };
            ContactoDAO.Insertar(c);
            MessageBox.Show("Registro insertado correctamente.");
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            Contacto c = ContactoDAO.BuscarPorNombre(txtNombre.Text);
            if (c != null)
            {
                c.Apellido = txtApellido.Text;
                c.FechaNacimiento = dtpFecha.Value;
                c.Direccion = txtDireccion.Text;
                c.Genero = cmbGenero.Text;
                c.EstadoCivil = cmbEstadoCivil.Text;
                c.Movil = txtMovil.Text;
                c.Telefono = txtTelefono.Text;
                c.Correo = txtCorreo.Text;

                ContactoDAO.Modificar(c);
                MessageBox.Show("Registro modificado.");
            }
            else
                MessageBox.Show("No se encontró el contacto.");
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            var c = ContactoDAO.BuscarPorNombre(txtNombre.Text);
            if (c != null)
            {
                txtApellido.Text = c.Apellido;
                dtpFecha.Value = c.FechaNacimiento;
                txtDireccion.Text = c.Direccion;
                cmbGenero.Text = c.Genero;
                cmbEstadoCivil.Text = c.EstadoCivil;
                txtMovil.Text = c.Movil;
                txtTelefono.Text = c.Telefono;
                txtCorreo.Text = c.Correo;
            }
            else
                MessageBox.Show("Contacto no encontrado.");
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            var c = ContactoDAO.BuscarPorNombre(txtNombre.Text);
            if (c != null)
            {
                ContactoDAO.Eliminar(c.Id);
                MessageBox.Show("Registro eliminado.");
            }
            else
                MessageBox.Show("No se encontró el contacto.");
        }
    }
}
