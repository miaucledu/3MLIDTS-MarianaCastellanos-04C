using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO; //libreria para archivos
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _3MLIDTS_MarianaCastellanos_04C
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnBoton_Click(object sender, EventArgs e)
        {
            txtNombre.Clear();
            txtApellidos.Clear();
            txtEstatura.Clear();
            txtTelefono.Clear();
            txtEdad.Clear();
            rdbHombre.Checked = false;
            rdbMujer.Checked = false;   
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            string Nombres = txtNombre.Text;
            string Apellidos = txtApellidos.Text;
            string Edad = txtEdad.Text;
            string Estatura = txtEstatura.Text;
            string Telefono = txtTelefono.Text;

            string genero = "";
            if (rdbHombre.Checked)
            {
                genero = "Hombre";
            }
            else if (rdbMujer.Checked)
            {
                genero = "Mujer";
            }
            if (!string.IsNullOrEmpty(txtNombre.Text)&& !string.IsNullOrEmpty(txtApellidos.Text) && !string.IsNullOrEmpty(txtEdad.Text) && !string.IsNullOrEmpty(txtEstatura.Text) && !string.IsNullOrEmpty(txtTelefono.Text))
            {

            string datos = $"Nombres: {Nombres}\r\nApellidos: {Apellidos}\r\nEdad: {Edad}\r\nEstatura: {Estatura}\r\nTelefono: {Telefono}\r\nGenero: {genero}";
            MessageBox.Show(datos,"Información de Registro", MessageBoxButtons.OK, MessageBoxIcon.Information);
            string rutaArchivo = @"C:\Users\keny0\Downloads\ProgramacionAvanzade\\3MDatosAgosto2025.txt";
            bool archexiste = File.Exists(rutaArchivo);
            using (StreamWriter writer = new StreamWriter(rutaArchivo, true))
            {
                if(archexiste)
                {
                    writer.WriteLine();
                }
                writer.WriteLine(datos);
            }

            }
            else
            {
                MessageBox.Show("Ingrese valores a los textbox","Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }

            // Guardar datos en un archivo de texto


        }  
    }
}
