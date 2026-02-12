using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;
using EventosValidacion;
using System.Drawing.Text;


namespace Registro_Citas_Dentista
{
    public partial class Form1 : Form
    {

        private System.Windows.Forms.ToolTip toolTip1;
       
        


        ClaseListaSimpleOrdenada<Citas> Lista = new ClaseListaSimpleOrdenada<Citas>();
        private CitaDAO dao = new CitaDAO();
        private object toolTip;


        public Form1()
        {
            InitializeComponent();
           
           
            toolTip1 = new System.Windows.Forms.ToolTip();
            

            // Suscribir el evento MouseEnter para btnAgregar
            btnAgregar.MouseEnter += btnAgregar_MouseEnter;


        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                CargarDesdeMongo();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos desde MongoDB: " + ex.Message);
            }
        }
        private void CargarDesdeMongo()
        {
            Lista.Vaciar();

            var citasDB = dao.ObtenerTodas();

            foreach (var c in citasDB)
                Lista.AgregarNodo(c);

            MostrarDatos(); 
        }


        private void btnAgregar_Click(object sender, EventArgs e)
        {
            
            Citas miCitas = new Citas();
            
            try
            {               
                miCitas.Clave = int.Parse(txtClave.Text);
                miCitas.Nombre = txtNombre.Text;
                miCitas.Edad = int.Parse(txtEdad.Text);
                miCitas.Telefono = mtbNumTel.Text;
                miCitas.FechaCitas = dtmFechaCitas.Value;
           
                if (radMasculino.Checked)
                {
                    miCitas.Sexo = "Masculino";
                }
                if (radFemenino.Checked)
                {
                    miCitas.Sexo = "Femenino";
                }

               
                if (MessageBox.Show("Confirmar la alta del Paciente: " + "\n\nDatos del Paciente: " +
                    "\n\nClave: " + miCitas.Clave +
                    "\n\nNombre: " + miCitas.Nombre +
                    "\n\nEdad: " + miCitas.Edad +
                    "\n\nNumero Telefonico: " + miCitas.Telefono +
                    "\n\nFecha de la Citas: " + miCitas.FechaCitas +
                    "\n\nSexo: " + miCitas.Sexo,
                    "Confirmacion", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    dao.Insertar(miCitas);
                    CargarDesdeMongo();

                }
                else
                {
                   
                    MessageBox.Show("El Paciente no fue agregado");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.GetType().Name}\nMensaje: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
           
            MostrarDatos();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            try
            {
                int Clave = int.Parse(txtBuscar.Text);
                Citas miCitas = new Citas { Clave = Clave };
                Citas otroCitas = Lista.BuscarNodo(miCitas);

                
                if (otroCitas != null)
                {
                    MessageBox.Show("Datos del Paciente: " + "\n\nClave: " + otroCitas.Clave +
                        "\n\nNombre: " + otroCitas.Nombre +
                        "\n\nEdad: " + otroCitas.Edad +
                        "\n\nNumero Telefonico: " + otroCitas.Telefono +
                        "\n\nFecha de la Citas: " + otroCitas.FechaCitas +
                        "\n\nSexo: " + otroCitas.Sexo);
                    LimpiarDatos();
                }
                
                else
                {
                    MessageBox.Show("Paciente no encontrado", "Confirmacion", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception)
            {
                MessageBox.Show("No se introdujo la clave del paciente", "Confirmacion", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (Lista.EstaVacia()) 
                {
                    throw new InvalidOperationException("La lista de pacientes está vacía, no se puede eliminar.");
                }

                if (MessageBox.Show("Desea eliminar el paciente?: ", "Confirmacion", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    Citas miCitas = new Citas();
                    int Clave = int.Parse(dtgCitas.CurrentRow.Cells[0].Value.ToString());
                    miCitas.Clave = Clave;

                    miCitas = Lista.EliminarNodo(miCitas);
                    dao.Eliminar(miCitas.Clave);
                    CargarDesdeMongo();

                    MessageBox.Show("Se ha eliminado el superheroe con los datos: " + "\n\nDatos del Superheroe: " +
                                    "\n\nClave: " + miCitas.Clave +
                                    "\n\nNombre: " + miCitas.Nombre +
                                    "\n\nEdad: " + miCitas.Edad +
                                    "\n\nNumero Telefonico: " + miCitas.Telefono +
                                    "\n\nFecha de Nacimiento: " + miCitas.FechaCitas +
                                    "\n\nSexo: " + miCitas.Sexo);
                }
                else
                {
                    MessageBox.Show("La operacion no fue realizada", "Confirmacion", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message);  // Muestra el mensaje de excepción que se lanzó
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocurrió un error: " + ex.Message);
            }
        }

        private void btnVaciar_Click(object sender, EventArgs e)
        {
            try
            {
                if (Lista.EstaVacia()) 
                {
                    throw new InvalidOperationException("La lista está vacía, no se puede eliminar ningún nodo.");
                }


                if (MessageBox.Show("¿Seguro que desea eliminar TODAS las citas?",
                        "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    dao.EliminarTodos();   // Borra MongoDB
                    CargarDesdeMongo();    // Recarga lista (queda vacía)
                }
                else
                {
                    
                    MessageBox.Show("Operacion no realizada", "Confirmacion", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
            }
            catch (Exception ex)
            {
                
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            
            MostrarDatos();
        }

        private void btnGenerarAleatorio_Click(object sender, EventArgs e)
        {
            try
            {
           
                Random aleatorio = new Random();
                int intContador = 0;  

            
                string[] strSexo = { "Masculino", "Femenino" };
                string[] strNombre = { "Daniel Moreno", "Sebastian Castillo", "Saulo Domingues", "Alex Baena", "Roberto Orozco", "Matias Fernandez", "Federico Chiesa", "Alexis Sanchez", "Carmen Martinez", "Daniela Soto", "Silvia Solares", "Cynthia Cerralta" };
                string[] strTelefono = {"5551234567","5559876543","5552468135","5553141592","5556789012", "5554321098","5558765432","5551029384","5557778888","5559990000"};             
                
                while (intContador < 10)
                {
                    
                    Citas miCitas = new Citas();

                    
                    miCitas.Clave = aleatorio.Next(1, 1000);
                    miCitas.Nombre = strNombre[aleatorio.Next(strNombre.Length)];
                    miCitas.Edad = aleatorio.Next(20, 80);
                    miCitas.Telefono = strTelefono[aleatorio.Next(strTelefono.Length)];

                    DateTime start = DateTime.Today; 
                    int range = 365 * 2; 

                    
                    DateTime FechaCitas = start.AddDays(aleatorio.Next(range))
                                              .AddHours(aleatorio.Next(0, 24))
                                              .AddMinutes(aleatorio.Next(0, 60));

                    miCitas.FechaCitas = FechaCitas;

                    
                    miCitas.Sexo = strSexo[aleatorio.Next(strSexo.Length)];
                    dao.Insertar(miCitas);
                    Lista.AgregarNodo(miCitas);

                    intContador++;
                }

                
                MostrarDatos();
                LimpiarDatos();
            }
            catch (Exception ex)
            {
                
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        private void ActualizarTabla()
        {
            dtgCitas.Columns.Clear();
            dtgCitas.Rows.Clear();

            
            dtgCitas.Columns.Add("Clave", "Clave");
            dtgCitas.Columns.Add("Nombre", "Nombre");
            dtgCitas.Columns.Add("Edad", "Edad");
            dtgCitas.Columns.Add("NumeroTelefonico", "NumeroTelefono");
            dtgCitas.Columns.Add("FechaCitas", "FechaCitas");
            dtgCitas.Columns.Add("Sexo", "Sexo");
        }

        
        private void MostrarDatos()
        {
            ActualizarTabla();

            // Si la lista de superhéroes no está vacía, se agregan los datos a la tabla.
            if (!Lista.EstaVacia())
            {
                foreach (Citas s in Lista)
                {
                    dtgCitas.Rows.Add(s.Clave, s.Nombre, s.Edad, s.Telefono, s.FechaCitas, s.Sexo);
                }
            }

            
        }

        
        private void LimpiarDatos()
        {
            txtClave.Text = null;
            txtNombre.Text = null;
            txtEdad.Text = null;
            txtBuscar.Text = null;
            mtbNumTel.Text = null;
            dtmFechaCitas.Text = null;
            radMasculino.Checked = true; 
            radFemenino.Checked = false;
        }

        private void dtgCitas_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
            
                txtClave.Text = dtgCitas.CurrentRow.Cells[0].Value.ToString();
                txtNombre.Text = dtgCitas.CurrentRow.Cells[1].Value.ToString();
                txtEdad.Text = dtgCitas.CurrentRow.Cells[2].Value.ToString();
                mtbNumTel.Text = dtgCitas.CurrentRow.Cells[3].Value.ToString();

                DateTime a = (DateTime)(dtgCitas.CurrentRow.Cells[4].Value);
                dtmFechaCitas.Value = a;

                string x = dtgCitas.CurrentRow.Cells[5].Value.ToString();
                if (x == "Masculino")
                {
                    radMasculino.Checked = true;
                    radFemenino.Checked = false;
                }
                else
                {
                    radMasculino.Checked = false;
                    radFemenino.Checked = true;
                }
            }
            catch (System.NullReferenceException)
            {
                
                MessageBox.Show("El renglon seleccionado es invalido", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception)
            {
                
                MessageBox.Show("El renglon seleccionado es invalido", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnAgregar_MouseEnter(object sender, EventArgs e)
        {
            toolTip1.SetToolTip(btnAgregar, "Este es un botón para agregar los datos que acabas de escribir.");
        }

       

        private void btnEditar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dtgCitas.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Seleccione una cita primero");
                    return;
                }

                int clave = Convert.ToInt32(dtgCitas.CurrentRow.Cells[0].Value);

                // 🔹 Cita original en memoria
                Citas citaOriginal = Lista.BuscarNodo(new Citas { Clave = clave });

                if (citaOriginal == null)
                {
                    MessageBox.Show("Cita no encontrada en memoria");
                    return;
                }

                
                Citas citaEditada = new Citas
                {
                    Clave = citaOriginal.Clave,
                    Nombre = txtNombre.Text,
                    Edad = int.Parse(txtEdad.Text),
                    Telefono = mtbNumTel.Text,
                    FechaCitas = dtmFechaCitas.Value,
                    Sexo = radMasculino.Checked ? "Masculino" : "Femenino"
                };

                if (MessageBox.Show("¿Guardar cambios?", "Editar", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    dao.Actualizar(citaOriginal, citaEditada);
                    CargarDesdeMongo(); 
                    MessageBox.Show("Cita actualizada correctamente");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void txtClave_Enter(object sender, EventArgs e)
        {
            lblMensajeClave.Visible = true;
            txtClave.BackColor=Color.Yellow;
        }

        private void txtClave_Leave(object sender, EventArgs e)
        {
            lblMensajeClave.Visible = false;
            txtClave.BackColor = Color.White;
        }

        private void Form1_Enter(object sender, EventArgs e)
        {

        }

        private int tiempoRestante = 5; // Mostrar por 5 segundos
        private void timer1_Tick(object sender, EventArgs e)
        {
            //lblMensajeClave.Visible = true;
            //lblMensajeNombre.Visible = true;
            //lblMensajeEdad.Visible = true;
            //lblMensajeTelefono.Visible = true;

            //tiempoRestante--;
            //if (tiempoRestante <= 0)
            //{
            //    lblMensajeClave.Visible = false;
            //    lblMensajeNombre.Visible = false;
            //    lblMensajeEdad.Visible = false;
            //    lblMensajeTelefono.Visible = false;
            //    timer1.Stop(); // Detiene el Timer después de ocultar los mensajes
            //}
        }

        private void txtNombre_Enter(object sender, EventArgs e)
        {
            lblMensajeNombre.Visible = true;
            txtNombre.BackColor = Color.Yellow;
        }

        private void txtNombre_Leave(object sender, EventArgs e)
        {
            lblMensajeNombre.Visible = false;
            txtNombre.BackColor = Color.White;
        }

        private void txtEdad_Enter(object sender, EventArgs e)
        {
            lblMensajeEdad.Visible = true;
            txtEdad.BackColor = Color.Yellow;
        }

        private void txtEdad_Leave(object sender, EventArgs e)
        {
            lblMensajeEdad.Visible = false;
            txtEdad.BackColor = Color.White;
        }

        private void mtbNumTel_Enter(object sender, EventArgs e)
        {
            lblMensajeTelefono.Visible = true;
            mtbNumTel.BackColor = Color.Yellow;
        }

        private void mtbNumTel_Leave(object sender, EventArgs e)
        {
            lblMensajeTelefono.Visible = false;
            mtbNumTel.BackColor = Color.White;
        }

        private void txtBuscar_Enter(object sender, EventArgs e)
        {
            lblMensajeBuscar.Visible = true;
            txtBuscar.BackColor = Color.Yellow;
        }

        private void txtBuscar_Leave(object sender, EventArgs e)
        {
            lblMensajeBuscar.Visible = false;
            txtBuscar.BackColor = Color.White;
        }

        private void grpCitas_Enter(object sender, EventArgs e)
        {

        }

        private void Form1_Resize(object sender, EventArgs e)
        {

        }

        private void txtClave_KeyPress(object sender, System.Windows.Forms.KeyPressEventArgs e)
        {
            Validador.SoloNumeros(sender, e);
        }

        private void txtNombre_KeyPress(object sender, KeyPressEventArgs e)
        {
            Validador.SoloTexto(sender, e);
        }

        private void txtEdad_KeyPress(object sender, KeyPressEventArgs e)
        {
            Validador.SoloNumeros(sender, e);
        }

        private void mtbNumTel_KeyPress(object sender, KeyPressEventArgs e)
        {
            Validador.SoloNumeros(sender, e);
        }

        private void txtBuscar_KeyPress(object sender, KeyPressEventArgs e)
        {
            Validador.SoloNumeros(sender, e);
        }
    }
}
