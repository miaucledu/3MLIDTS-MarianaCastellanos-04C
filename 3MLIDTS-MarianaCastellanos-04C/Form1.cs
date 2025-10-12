using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO; //libreria para archivos
using System.Text.RegularExpressions;//Libreria para comparar tiempo 
using MySql.Data.MySqlClient; //nueva libreria
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _3MLIDTS_MarianaCastellanos_04C
{
    public partial class Form1 : Form
    {

        string conexionSQL = "Server=localhost;Database=formulario3m;Port=3306;Uid=root;Pwd=1234;";
        public Form1()
        {
            InitializeComponent();
            
           //Creando los manejadores de eventos

           txtEdad.TextChanged += ValidarEdad;
           txtEstatura.TextChanged += ValidarEstatura;
           txtTelefono.Leave += ValidarTelefono;
           txtNombre.TextChanged += ValidarNombre;
           txtApellidos.TextChanged += ValidarApellidos;
        }

        private void InsertarRegistro(string nombre, string apellidos, decimal estatura, int edad, string telefono, string genero)
        {
            using (MySqlConnection conection = new MySqlConnection(conexionSQL))
            {
                conection.Open();

                string insertQuery = "INSERT INTO registro_usuarios (Nombre, Apellidos, Estatura, Edad, Telefono, Genero)" +
                    "VALUES (@Nombre, @Apellidos, @Estatura, @Edad, " +
                    "@Telefono, @Genero)";

                using (MySqlCommand command = new MySqlCommand(insertQuery, conection))
                {
                    command.Parameters.AddWithValue("@Nombre", nombre);
                    command.Parameters.AddWithValue("@Apellidos", apellidos);
                    command.Parameters.AddWithValue("@Estatura", estatura);
                    command.Parameters.AddWithValue("@Edad", edad);
                    command.Parameters.AddWithValue("@Telefono", telefono);
                    command.Parameters.AddWithValue("@Genero", genero);

                    command.ExecuteNonQuery();
                }
                conection.Close();
            }
        }
        private void ValidarNombre(object sender, EventArgs e)
        {

            TextBox textBox = (TextBox)sender;
            if (!EsTextoValido(textBox.Text))
            {
                MessageBox.Show("Porfavor, ingrese valores correctos para el nombre (solo letras y espacios)","Error Nombre", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox.Clear();
            }

        }
        private bool EsTextoValido(string texto)
        {
            return Regex.IsMatch(texto, @"^[a-zA-Z\s]+$");
        }
        private void ValidarApellidos(object sender, EventArgs e)
        {
            TextBox textBox = (TextBox)sender;
            if (!EsTextoValido(textBox.Text))
            {
                MessageBox.Show("Por favor ingrese valores correctos");
                textBox.Clear();
            }

        }

        private bool EsEdadValida(string valor)
        {
            decimal resultado;
            return decimal.TryParse(valor, out resultado);
            //return false;

        }   

        private bool EsEstaturaValida(string valor)
        {
            int resultado;
            return int.TryParse(valor,out resultado);  
            //return false;

        }

        private void ValidarEstatura(object sender, EventArgs e)
        {

            TextBox textBox = (TextBox)sender;
            if(!EsEstaturaValida(textBox.Text))
            {
                MessageBox.Show("Ingrese un valor decimal valido para estatura", "Error Estatura", MessageBoxButtons.YesNo, MessageBoxIcon.Error);
                //textBox.Clear();
            }

        }

        private void ValidarTelefono(object sender, EventArgs e)
        {

            TextBox textbox = (TextBox)sender;
            if (textbox.Text.Length == 10 && EsEnteroValido10Digitos(textbox.Text))
            {
                textbox.BackColor = Color.Green;
            }
            else
            {
                textbox.BackColor= Color.Red;
                MessageBox.Show("Ingrese u n telefono de 10 digitos", "Error telefono", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private bool EsEnteroValido10Digitos(string valor)
        {
            //long resultado;
            //return long.TryParse(valor, out resultado) && valor.Length == 10;
            return valor.Length == 10 && valor.All(char.IsDigit) && long.TryParse(valor, out _);
            //string formato = @"^\d{10}$";
            //return Regex.IsMatch(valor, formato);

        }

        private void ValidarEdad(object sender, EventArgs e)
        {

            TextBox textBox = (TextBox)sender;
            if (!EsEdadValida(textBox.Text))
            {
                MessageBox.Show("Ingrese un valor decimal valido para edad", "Error Edad", MessageBoxButtons.YesNo, MessageBoxIcon.Error);
                //textBox.Clear();
            }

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

                        InsertarRegistro(Nombres, Apellidos, decimal.Parse(Estatura), int.Parse(Edad), Telefono, genero);
                        MessageBox.Show("Datos Ingresados correctamente.");
                }
                 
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
