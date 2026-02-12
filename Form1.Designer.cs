namespace Registro_Citas_Dentista
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lblSexo = new System.Windows.Forms.Label();
            this.radFemenino = new System.Windows.Forms.RadioButton();
            this.radMasculino = new System.Windows.Forms.RadioButton();
            this.dtmFechaCitas = new System.Windows.Forms.DateTimePicker();
            this.lblFechaCitas = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.txtEdad = new System.Windows.Forms.TextBox();
            this.txtClave = new System.Windows.Forms.TextBox();
            this.lblNombre = new System.Windows.Forms.Label();
            this.lblEdad = new System.Windows.Forms.Label();
            this.lblClave = new System.Windows.Forms.Label();
            this.grpCitas = new System.Windows.Forms.GroupBox();
            this.lblMensajeTelefono = new System.Windows.Forms.Label();
            this.lblMensajeEdad = new System.Windows.Forms.Label();
            this.lblMensajeNombre = new System.Windows.Forms.Label();
            this.lblMensajeClave = new System.Windows.Forms.Label();
            this.mtbNumTel = new System.Windows.Forms.MaskedTextBox();
            this.lblTelefono = new System.Windows.Forms.Label();
            this.txtBuscar = new System.Windows.Forms.TextBox();
            this.btnVaciar = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.btnGenerarAleatorio = new System.Windows.Forms.Button();
            this.btnAgregar = new System.Windows.Forms.Button();
            this.dtgCitas = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Edad = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NumeroTelefonico = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FechaCitas = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Sexo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnEditar = new System.Windows.Forms.Button();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.lblMensajeBuscar = new System.Windows.Forms.Label();
            this.grpBotones = new System.Windows.Forms.GroupBox();
            this.grpCitas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgCitas)).BeginInit();
            this.grpBotones.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblSexo
            // 
            this.lblSexo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSexo.AutoSize = true;
            this.lblSexo.Location = new System.Drawing.Point(625, 133);
            this.lblSexo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSexo.Name = "lblSexo";
            this.lblSexo.Size = new System.Drawing.Size(45, 20);
            this.lblSexo.TabIndex = 34;
            this.lblSexo.Text = "Sexo";
            // 
            // radFemenino
            // 
            this.radFemenino.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.radFemenino.AutoSize = true;
            this.radFemenino.Location = new System.Drawing.Point(690, 165);
            this.radFemenino.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.radFemenino.Name = "radFemenino";
            this.radFemenino.Size = new System.Drawing.Size(105, 24);
            this.radFemenino.TabIndex = 7;
            this.radFemenino.Text = "Femenino";
            this.radFemenino.UseVisualStyleBackColor = true;
            // 
            // radMasculino
            // 
            this.radMasculino.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.radMasculino.AutoSize = true;
            this.radMasculino.Checked = true;
            this.radMasculino.Location = new System.Drawing.Point(690, 131);
            this.radMasculino.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.radMasculino.Name = "radMasculino";
            this.radMasculino.Size = new System.Drawing.Size(105, 24);
            this.radMasculino.TabIndex = 6;
            this.radMasculino.TabStop = true;
            this.radMasculino.Text = "Masculino";
            this.radMasculino.UseVisualStyleBackColor = true;
            // 
            // dtmFechaCitas
            // 
            this.dtmFechaCitas.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dtmFechaCitas.CustomFormat = "MM/dd/yyyy hh:mm tt";
            this.dtmFechaCitas.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtmFechaCitas.Location = new System.Drawing.Point(629, 64);
            this.dtmFechaCitas.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dtmFechaCitas.Name = "dtmFechaCitas";
            this.dtmFechaCitas.Size = new System.Drawing.Size(226, 26);
            this.dtmFechaCitas.TabIndex = 5;
            // 
            // lblFechaCitas
            // 
            this.lblFechaCitas.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblFechaCitas.AutoSize = true;
            this.lblFechaCitas.Location = new System.Drawing.Point(625, 30);
            this.lblFechaCitas.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblFechaCitas.Name = "lblFechaCitas";
            this.lblFechaCitas.Size = new System.Drawing.Size(116, 20);
            this.lblFechaCitas.TabIndex = 32;
            this.lblFechaCitas.Text = "Fecha de Citas";
            // 
            // txtNombre
            // 
            this.txtNombre.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtNombre.Location = new System.Drawing.Point(186, 82);
            this.txtNombre.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(259, 26);
            this.txtNombre.TabIndex = 2;
            this.txtNombre.Enter += new System.EventHandler(this.txtNombre_Enter);
            this.txtNombre.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtNombre_KeyPress);
            this.txtNombre.Leave += new System.EventHandler(this.txtNombre_Leave);
            // 
            // txtEdad
            // 
            this.txtEdad.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtEdad.Location = new System.Drawing.Point(186, 140);
            this.txtEdad.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtEdad.Name = "txtEdad";
            this.txtEdad.Size = new System.Drawing.Size(74, 26);
            this.txtEdad.TabIndex = 3;
            this.txtEdad.Enter += new System.EventHandler(this.txtEdad_Enter);
            this.txtEdad.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtEdad_KeyPress);
            this.txtEdad.Leave += new System.EventHandler(this.txtEdad_Leave);
            // 
            // txtClave
            // 
            this.txtClave.Location = new System.Drawing.Point(186, 35);
            this.txtClave.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtClave.Name = "txtClave";
            this.txtClave.Size = new System.Drawing.Size(74, 26);
            this.txtClave.TabIndex = 1;
            this.txtClave.Enter += new System.EventHandler(this.txtClave_Enter);
            this.txtClave.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtClave_KeyPress);
            this.txtClave.Leave += new System.EventHandler(this.txtClave_Leave);
            this.txtClave.MouseEnter += new System.EventHandler(this.Form1_Load);
            // 
            // lblNombre
            // 
            this.lblNombre.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblNombre.AutoSize = true;
            this.lblNombre.Location = new System.Drawing.Point(21, 88);
            this.lblNombre.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(137, 20);
            this.lblNombre.TabIndex = 25;
            this.lblNombre.Text = "Nombre Completo";
            // 
            // lblEdad
            // 
            this.lblEdad.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblEdad.AutoSize = true;
            this.lblEdad.Location = new System.Drawing.Point(22, 140);
            this.lblEdad.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblEdad.Name = "lblEdad";
            this.lblEdad.Size = new System.Drawing.Size(47, 20);
            this.lblEdad.TabIndex = 21;
            this.lblEdad.Text = "Edad";
            // 
            // lblClave
            // 
            this.lblClave.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblClave.AutoSize = true;
            this.lblClave.Location = new System.Drawing.Point(21, 41);
            this.lblClave.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblClave.Name = "lblClave";
            this.lblClave.Size = new System.Drawing.Size(48, 20);
            this.lblClave.TabIndex = 19;
            this.lblClave.Text = "Clave";
            // 
            // grpCitas
            // 
            this.grpCitas.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpCitas.BackColor = System.Drawing.Color.AliceBlue;
            this.grpCitas.Controls.Add(this.lblMensajeTelefono);
            this.grpCitas.Controls.Add(this.lblMensajeEdad);
            this.grpCitas.Controls.Add(this.lblMensajeNombre);
            this.grpCitas.Controls.Add(this.lblMensajeClave);
            this.grpCitas.Controls.Add(this.mtbNumTel);
            this.grpCitas.Controls.Add(this.lblTelefono);
            this.grpCitas.Controls.Add(this.lblClave);
            this.grpCitas.Controls.Add(this.lblSexo);
            this.grpCitas.Controls.Add(this.lblEdad);
            this.grpCitas.Controls.Add(this.radFemenino);
            this.grpCitas.Controls.Add(this.radMasculino);
            this.grpCitas.Controls.Add(this.lblNombre);
            this.grpCitas.Controls.Add(this.txtClave);
            this.grpCitas.Controls.Add(this.dtmFechaCitas);
            this.grpCitas.Controls.Add(this.txtEdad);
            this.grpCitas.Controls.Add(this.lblFechaCitas);
            this.grpCitas.Controls.Add(this.txtNombre);
            this.grpCitas.Location = new System.Drawing.Point(1, 3);
            this.grpCitas.Name = "grpCitas";
            this.grpCitas.Size = new System.Drawing.Size(879, 263);
            this.grpCitas.TabIndex = 36;
            this.grpCitas.TabStop = false;
            this.grpCitas.Text = "Citas";
            this.grpCitas.Enter += new System.EventHandler(this.grpCitas_Enter);
            // 
            // lblMensajeTelefono
            // 
            this.lblMensajeTelefono.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblMensajeTelefono.AutoSize = true;
            this.lblMensajeTelefono.Location = new System.Drawing.Point(338, 196);
            this.lblMensajeTelefono.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblMensajeTelefono.Name = "lblMensajeTelefono";
            this.lblMensajeTelefono.Size = new System.Drawing.Size(160, 20);
            this.lblMensajeTelefono.TabIndex = 42;
            this.lblMensajeTelefono.Text = "Solo acepta numeros";
            this.lblMensajeTelefono.Visible = false;
            // 
            // lblMensajeEdad
            // 
            this.lblMensajeEdad.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblMensajeEdad.AutoSize = true;
            this.lblMensajeEdad.Location = new System.Drawing.Point(281, 146);
            this.lblMensajeEdad.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblMensajeEdad.Name = "lblMensajeEdad";
            this.lblMensajeEdad.Size = new System.Drawing.Size(160, 20);
            this.lblMensajeEdad.TabIndex = 41;
            this.lblMensajeEdad.Text = "Solo acepta numeros";
            this.lblMensajeEdad.Visible = false;
            // 
            // lblMensajeNombre
            // 
            this.lblMensajeNombre.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblMensajeNombre.AutoSize = true;
            this.lblMensajeNombre.Location = new System.Drawing.Point(465, 85);
            this.lblMensajeNombre.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblMensajeNombre.Name = "lblMensajeNombre";
            this.lblMensajeNombre.Size = new System.Drawing.Size(137, 20);
            this.lblMensajeNombre.TabIndex = 40;
            this.lblMensajeNombre.Text = "Solo acepta letras";
            this.lblMensajeNombre.Visible = false;
            // 
            // lblMensajeClave
            // 
            this.lblMensajeClave.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblMensajeClave.AutoSize = true;
            this.lblMensajeClave.Location = new System.Drawing.Point(281, 41);
            this.lblMensajeClave.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblMensajeClave.Name = "lblMensajeClave";
            this.lblMensajeClave.Size = new System.Drawing.Size(160, 20);
            this.lblMensajeClave.TabIndex = 39;
            this.lblMensajeClave.Text = "Solo acepta numeros";
            this.lblMensajeClave.Visible = false;
            // 
            // mtbNumTel
            // 
            this.mtbNumTel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.mtbNumTel.Location = new System.Drawing.Point(189, 196);
            this.mtbNumTel.Mask = "(999)000-0000";
            this.mtbNumTel.Name = "mtbNumTel";
            this.mtbNumTel.Size = new System.Drawing.Size(121, 26);
            this.mtbNumTel.TabIndex = 4;
            this.mtbNumTel.Enter += new System.EventHandler(this.mtbNumTel_Enter);
            this.mtbNumTel.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.mtbNumTel_KeyPress);
            this.mtbNumTel.Leave += new System.EventHandler(this.mtbNumTel_Leave);
            // 
            // lblTelefono
            // 
            this.lblTelefono.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTelefono.AutoSize = true;
            this.lblTelefono.Location = new System.Drawing.Point(22, 196);
            this.lblTelefono.Name = "lblTelefono";
            this.lblTelefono.Size = new System.Drawing.Size(153, 20);
            this.lblTelefono.TabIndex = 36;
            this.lblTelefono.Text = "Numero de Telefono";
            // 
            // txtBuscar
            // 
            this.txtBuscar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtBuscar.Location = new System.Drawing.Point(127, 137);
            this.txtBuscar.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.Size = new System.Drawing.Size(148, 26);
            this.txtBuscar.TabIndex = 12;
            this.txtBuscar.Enter += new System.EventHandler(this.txtBuscar_Enter);
            this.txtBuscar.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtBuscar_KeyPress);
            this.txtBuscar.Leave += new System.EventHandler(this.txtBuscar_Leave);
            // 
            // btnVaciar
            // 
            this.btnVaciar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnVaciar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(152)))), ((int)(((byte)(0)))));
            this.btnVaciar.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVaciar.Location = new System.Drawing.Point(1, 220);
            this.btnVaciar.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnVaciar.Name = "btnVaciar";
            this.btnVaciar.Size = new System.Drawing.Size(112, 35);
            this.btnVaciar.TabIndex = 14;
            this.btnVaciar.Text = "Vaciar";
            this.btnVaciar.UseVisualStyleBackColor = false;
            this.btnVaciar.Click += new System.EventHandler(this.btnVaciar_Click);
            // 
            // btnEliminar
            // 
            this.btnEliminar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnEliminar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(67)))), ((int)(((byte)(54)))));
            this.btnEliminar.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEliminar.Location = new System.Drawing.Point(7, 177);
            this.btnEliminar.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(112, 35);
            this.btnEliminar.TabIndex = 13;
            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.UseVisualStyleBackColor = false;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            // 
            // btnBuscar
            // 
            this.btnBuscar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBuscar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(150)))), ((int)(((byte)(243)))));
            this.btnBuscar.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBuscar.Location = new System.Drawing.Point(7, 132);
            this.btnBuscar.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(112, 35);
            this.btnBuscar.TabIndex = 11;
            this.btnBuscar.Text = "Buscar";
            this.btnBuscar.UseVisualStyleBackColor = false;
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);
            // 
            // btnGenerarAleatorio
            // 
            this.btnGenerarAleatorio.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnGenerarAleatorio.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGenerarAleatorio.Location = new System.Drawing.Point(7, 61);
            this.btnGenerarAleatorio.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnGenerarAleatorio.Name = "btnGenerarAleatorio";
            this.btnGenerarAleatorio.Size = new System.Drawing.Size(112, 55);
            this.btnGenerarAleatorio.TabIndex = 10;
            this.btnGenerarAleatorio.Text = "Generar Aleatorio";
            this.btnGenerarAleatorio.UseVisualStyleBackColor = true;
            this.btnGenerarAleatorio.Click += new System.EventHandler(this.btnGenerarAleatorio_Click);
            // 
            // btnAgregar
            // 
            this.btnAgregar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAgregar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(175)))), ((int)(((byte)(80)))));
            this.btnAgregar.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAgregar.Location = new System.Drawing.Point(7, 20);
            this.btnAgregar.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnAgregar.Name = "btnAgregar";
            this.btnAgregar.Size = new System.Drawing.Size(112, 35);
            this.btnAgregar.TabIndex = 8;
            this.btnAgregar.Text = "Agregar";
            this.btnAgregar.UseVisualStyleBackColor = false;
            this.btnAgregar.Click += new System.EventHandler(this.btnAgregar_Click);
            this.btnAgregar.MouseEnter += new System.EventHandler(this.btnAgregar_MouseEnter);
            // 
            // dtgCitas
            // 
            this.dtgCitas.AllowUserToAddRows = false;
            this.dtgCitas.AllowUserToDeleteRows = false;
            this.dtgCitas.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dtgCitas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgCitas.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column4,
            this.Edad,
            this.NumeroTelefonico,
            this.FechaCitas,
            this.Sexo});
            this.dtgCitas.Location = new System.Drawing.Point(1, 274);
            this.dtgCitas.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dtgCitas.Name = "dtgCitas";
            this.dtgCitas.ReadOnly = true;
            this.dtgCitas.RowHeadersWidth = 62;
            this.dtgCitas.Size = new System.Drawing.Size(1183, 483);
            this.dtgCitas.TabIndex = 44;
            this.dtgCitas.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtgCitas_CellClick);
            // 
            // Column1
            // 
            this.Column1.HeaderText = "Clave";
            this.Column1.MinimumWidth = 8;
            this.Column1.Name = "Column1";
            this.Column1.ReadOnly = true;
            // 
            // Column4
            // 
            this.Column4.HeaderText = "Nombre Completo";
            this.Column4.MinimumWidth = 8;
            this.Column4.Name = "Column4";
            this.Column4.ReadOnly = true;
            // 
            // Edad
            // 
            this.Edad.HeaderText = "Edad";
            this.Edad.MinimumWidth = 8;
            this.Edad.Name = "Edad";
            this.Edad.ReadOnly = true;
            // 
            // NumeroTelefonico
            // 
            this.NumeroTelefonico.HeaderText = "Numero Telefonico";
            this.NumeroTelefonico.MinimumWidth = 8;
            this.NumeroTelefonico.Name = "NumeroTelefonico";
            this.NumeroTelefonico.ReadOnly = true;
            // 
            // FechaCitas
            // 
            this.FechaCitas.HeaderText = "Fecha de Citas";
            this.FechaCitas.MinimumWidth = 8;
            this.FechaCitas.Name = "FechaCitas";
            this.FechaCitas.ReadOnly = true;
            // 
            // Sexo
            // 
            this.Sexo.HeaderText = "Sexo";
            this.Sexo.MinimumWidth = 8;
            this.Sexo.Name = "Sexo";
            this.Sexo.ReadOnly = true;
            // 
            // btnEditar
            // 
            this.btnEditar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(193)))), ((int)(((byte)(7)))));
            this.btnEditar.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEditar.Location = new System.Drawing.Point(163, 20);
            this.btnEditar.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnEditar.Name = "btnEditar";
            this.btnEditar.Size = new System.Drawing.Size(112, 35);
            this.btnEditar.TabIndex = 9;
            this.btnEditar.Text = "Editar";
            this.btnEditar.UseVisualStyleBackColor = false;
            this.btnEditar.Click += new System.EventHandler(this.btnEditar_Click);
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // lblMensajeBuscar
            // 
            this.lblMensajeBuscar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblMensajeBuscar.AutoSize = true;
            this.lblMensajeBuscar.Location = new System.Drawing.Point(127, 112);
            this.lblMensajeBuscar.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblMensajeBuscar.Name = "lblMensajeBuscar";
            this.lblMensajeBuscar.Size = new System.Drawing.Size(162, 20);
            this.lblMensajeBuscar.TabIndex = 43;
            this.lblMensajeBuscar.Text = "Se busca con la clave";
            this.lblMensajeBuscar.Visible = false;
            // 
            // grpBotones
            // 
            this.grpBotones.BackColor = System.Drawing.Color.Azure;
            this.grpBotones.Controls.Add(this.btnAgregar);
            this.grpBotones.Controls.Add(this.lblMensajeBuscar);
            this.grpBotones.Controls.Add(this.btnGenerarAleatorio);
            this.grpBotones.Controls.Add(this.btnEditar);
            this.grpBotones.Controls.Add(this.btnBuscar);
            this.grpBotones.Controls.Add(this.btnEliminar);
            this.grpBotones.Controls.Add(this.txtBuscar);
            this.grpBotones.Controls.Add(this.btnVaciar);
            this.grpBotones.Location = new System.Drawing.Point(886, 3);
            this.grpBotones.Name = "grpBotones";
            this.grpBotones.Size = new System.Drawing.Size(289, 263);
            this.grpBotones.TabIndex = 45;
            this.grpBotones.TabStop = false;
            this.grpBotones.Text = "Botones";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.AliceBlue;
            this.ClientSize = new System.Drawing.Size(1184, 759);
            this.Controls.Add(this.grpBotones);
            this.Controls.Add(this.dtgCitas);
            this.Controls.Add(this.grpCitas);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.Enter += new System.EventHandler(this.Form1_Enter);
            this.Resize += new System.EventHandler(this.Form1_Resize);
            this.grpCitas.ResumeLayout(false);
            this.grpCitas.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgCitas)).EndInit();
            this.grpBotones.ResumeLayout(false);
            this.grpBotones.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblSexo;
        private System.Windows.Forms.RadioButton radFemenino;
        private System.Windows.Forms.RadioButton radMasculino;
        private System.Windows.Forms.DateTimePicker dtmFechaCitas;
        private System.Windows.Forms.Label lblFechaCitas;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.TextBox txtEdad;
        private System.Windows.Forms.TextBox txtClave;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.Label lblEdad;
        private System.Windows.Forms.Label lblClave;
        private System.Windows.Forms.GroupBox grpCitas;
        private System.Windows.Forms.Label lblTelefono;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.Button btnVaciar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.Button btnGenerarAleatorio;
        private System.Windows.Forms.Button btnAgregar;
        private System.Windows.Forms.DataGridView dtgCitas;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.DataGridViewTextBoxColumn Edad;
        private System.Windows.Forms.DataGridViewTextBoxColumn NumeroTelefonico;
        private System.Windows.Forms.DataGridViewTextBoxColumn FechaCitas;
        private System.Windows.Forms.DataGridViewTextBoxColumn Sexo;
        private System.Windows.Forms.MaskedTextBox mtbNumTel;
        private System.Windows.Forms.Button btnEditar;
        private System.Windows.Forms.Label lblMensajeTelefono;
        private System.Windows.Forms.Label lblMensajeEdad;
        private System.Windows.Forms.Label lblMensajeNombre;
        private System.Windows.Forms.Label lblMensajeClave;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Label lblMensajeBuscar;
        private System.Windows.Forms.GroupBox grpBotones;
    }
}

