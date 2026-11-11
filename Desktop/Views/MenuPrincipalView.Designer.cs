namespace Desktop
{
    partial class MenuPrincipalView
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            iconMenuItem1 = new FontAwesome.Sharp.IconMenuItem();
            SubMenuArticulos = new FontAwesome.Sharp.IconMenuItem();
            SubmenuCategorias = new FontAwesome.Sharp.IconMenuItem();
            subMenuClientesSupabase = new FontAwesome.Sharp.IconMenuItem();
            subMenuClientes = new FontAwesome.Sharp.IconMenuItem();
            SubMenuPruebasGemini = new FontAwesome.Sharp.IconMenuItem();
            SubMenuClientesApi = new FontAwesome.Sharp.IconMenuItem();
            SubMenuLocalidadesApi = new FontAwesome.Sharp.IconMenuItem();
            iconMenuItem3 = new FontAwesome.Sharp.IconMenuItem();
            SubMenuListadoClientes = new FontAwesome.Sharp.IconMenuItem();
            SubMenuListadoLocalidades = new FontAwesome.Sharp.IconMenuItem();
            SubMenuClientesPorLocalidad = new FontAwesome.Sharp.IconMenuItem();
            iconMenuItem2 = new FontAwesome.Sharp.IconMenuItem();
            SubMenuSalirDelSistema = new FontAwesome.Sharp.IconMenuItem();
            barraDeHerramientas = new ToolStrip();
            btnToolClientes = new FontAwesome.Sharp.IconToolStripButton();
            btnToolImprimir = new FontAwesome.Sharp.IconToolStripButton();
            BtnSaludo = new FontAwesome.Sharp.IconButton();
            menuStrip1.SuspendLayout();
            barraDeHerramientas.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(24, 24);
            menuStrip1.Items.AddRange(new ToolStripItem[] { iconMenuItem1, iconMenuItem3, iconMenuItem2 });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(4, 1, 0, 1);
            menuStrip1.Size = new Size(670, 30);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // iconMenuItem1
            // 
            iconMenuItem1.DropDownItems.AddRange(new ToolStripItem[] { SubMenuArticulos, SubmenuCategorias, subMenuClientesSupabase, subMenuClientes, SubMenuPruebasGemini, SubMenuClientesApi, SubMenuLocalidadesApi });
            iconMenuItem1.IconChar = FontAwesome.Sharp.IconChar.House;
            iconMenuItem1.IconColor = Color.Black;
            iconMenuItem1.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconMenuItem1.Name = "iconMenuItem1";
            iconMenuItem1.Size = new Size(89, 28);
            iconMenuItem1.Text = "Principal";
            // 
            // SubMenuArticulos
            // 
            SubMenuArticulos.IconChar = FontAwesome.Sharp.IconChar.Bars;
            SubMenuArticulos.IconColor = Color.Black;
            SubMenuArticulos.IconFont = FontAwesome.Sharp.IconFont.Auto;
            SubMenuArticulos.Name = "SubMenuArticulos";
            SubMenuArticulos.Size = new Size(238, 22);
            SubMenuArticulos.Text = "Articulos";
            SubMenuArticulos.Click += SubMenuArticulos_Click;
            // 
            // SubmenuCategorias
            // 
            SubmenuCategorias.IconChar = FontAwesome.Sharp.IconChar.Neuter;
            SubmenuCategorias.IconColor = Color.Black;
            SubmenuCategorias.IconFont = FontAwesome.Sharp.IconFont.Auto;
            SubmenuCategorias.Name = "SubmenuCategorias";
            SubmenuCategorias.Size = new Size(238, 22);
            SubmenuCategorias.Text = "Categorías";
            SubmenuCategorias.Click += SubmenuCategorias_Click;
            // 
            // subMenuClientesSupabase
            // 
            subMenuClientesSupabase.IconChar = FontAwesome.Sharp.IconChar.User;
            subMenuClientesSupabase.IconColor = Color.Black;
            subMenuClientesSupabase.IconFont = FontAwesome.Sharp.IconFont.Auto;
            subMenuClientesSupabase.Name = "subMenuClientesSupabase";
            subMenuClientesSupabase.Size = new Size(238, 22);
            subMenuClientesSupabase.Text = "Clientes con paquete Supabase";
            subMenuClientesSupabase.Click += subMenuClientesSupabase_Click;
            // 
            // subMenuClientes
            // 
            subMenuClientes.IconChar = FontAwesome.Sharp.IconChar.UserFriends;
            subMenuClientes.IconColor = Color.Black;
            subMenuClientes.IconFont = FontAwesome.Sharp.IconFont.Auto;
            subMenuClientes.Name = "subMenuClientes";
            subMenuClientes.Size = new Size(238, 22);
            subMenuClientes.Text = "Clientes";
            subMenuClientes.Click += subMenuClientes_Click;
            // 
            // SubMenuPruebasGemini
            // 
            SubMenuPruebasGemini.IconChar = FontAwesome.Sharp.IconChar.StarHalfAlt;
            SubMenuPruebasGemini.IconColor = Color.Black;
            SubMenuPruebasGemini.IconFont = FontAwesome.Sharp.IconFont.Auto;
            SubMenuPruebasGemini.Name = "SubMenuPruebasGemini";
            SubMenuPruebasGemini.Size = new Size(238, 22);
            SubMenuPruebasGemini.Text = "Pruebas con IA - Gemini";
            SubMenuPruebasGemini.Click += SubMenuPruebasGemini_Click;
            // 
            // SubMenuClientesApi
            // 
            SubMenuClientesApi.IconChar = FontAwesome.Sharp.IconChar.Atlassian;
            SubMenuClientesApi.IconColor = Color.Black;
            SubMenuClientesApi.IconFont = FontAwesome.Sharp.IconFont.Auto;
            SubMenuClientesApi.Name = "SubMenuClientesApi";
            SubMenuClientesApi.Size = new Size(238, 22);
            SubMenuClientesApi.Text = "Clientes Api";
            SubMenuClientesApi.Click += SubMenuClientesApi_Click;
            // 
            // SubMenuLocalidadesApi
            // 
            SubMenuLocalidadesApi.IconChar = FontAwesome.Sharp.IconChar.LaptopCode;
            SubMenuLocalidadesApi.IconColor = Color.Black;
            SubMenuLocalidadesApi.IconFont = FontAwesome.Sharp.IconFont.Auto;
            SubMenuLocalidadesApi.Name = "SubMenuLocalidadesApi";
            SubMenuLocalidadesApi.Size = new Size(238, 22);
            SubMenuLocalidadesApi.Text = "Localidades Api";
            SubMenuLocalidadesApi.Click += SubMenuLocalidadesApi_Click;
            // 
            // iconMenuItem3
            // 
            iconMenuItem3.DropDownItems.AddRange(new ToolStripItem[] { SubMenuListadoClientes, SubMenuListadoLocalidades, SubMenuClientesPorLocalidad });
            iconMenuItem3.IconChar = FontAwesome.Sharp.IconChar.Print;
            iconMenuItem3.IconColor = Color.Black;
            iconMenuItem3.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconMenuItem3.Name = "iconMenuItem3";
            iconMenuItem3.Size = new Size(89, 28);
            iconMenuItem3.Text = "Reportes";
            // 
            // SubMenuListadoClientes
            // 
            SubMenuListadoClientes.IconChar = FontAwesome.Sharp.IconChar.UserFriends;
            SubMenuListadoClientes.IconColor = Color.Black;
            SubMenuListadoClientes.IconFont = FontAwesome.Sharp.IconFont.Auto;
            SubMenuListadoClientes.Name = "SubMenuListadoClientes";
            SubMenuListadoClientes.Size = new Size(258, 30);
            SubMenuListadoClientes.Text = "Listado de clientes";
            SubMenuListadoClientes.Click += SubMenuListadoClientes_Click;
            // 
            // SubMenuListadoLocalidades
            // 
            SubMenuListadoLocalidades.IconChar = FontAwesome.Sharp.IconChar.LaptopCode;
            SubMenuListadoLocalidades.IconColor = Color.Black;
            SubMenuListadoLocalidades.IconFont = FontAwesome.Sharp.IconFont.Auto;
            SubMenuListadoLocalidades.Name = "SubMenuListadoLocalidades";
            SubMenuListadoLocalidades.Size = new Size(258, 30);
            SubMenuListadoLocalidades.Text = "Listado de localidades";
            SubMenuListadoLocalidades.Click += SubMenuListadoLocalidades_Click;
            // 
            // SubMenuClientesPorLocalidad
            // 
            SubMenuClientesPorLocalidad.IconChar = FontAwesome.Sharp.IconChar.LocationArrow;
            SubMenuClientesPorLocalidad.IconColor = Color.Black;
            SubMenuClientesPorLocalidad.IconFont = FontAwesome.Sharp.IconFont.Auto;
            SubMenuClientesPorLocalidad.Name = "SubMenuClientesPorLocalidad";
            SubMenuClientesPorLocalidad.Size = new Size(258, 30);
            SubMenuClientesPorLocalidad.Text = "Clientes agrupados por Localidad";
            SubMenuClientesPorLocalidad.Click += SubMenuClientesPorLocalidad_Click;
            // 
            // iconMenuItem2
            // 
            iconMenuItem2.DropDownItems.AddRange(new ToolStripItem[] { SubMenuSalirDelSistema });
            iconMenuItem2.IconChar = FontAwesome.Sharp.IconChar.DoorClosed;
            iconMenuItem2.IconColor = Color.Black;
            iconMenuItem2.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconMenuItem2.Name = "iconMenuItem2";
            iconMenuItem2.Size = new Size(65, 28);
            iconMenuItem2.Text = "Salir";
            // 
            // SubMenuSalirDelSistema
            // 
            SubMenuSalirDelSistema.IconChar = FontAwesome.Sharp.IconChar.DoorOpen;
            SubMenuSalirDelSistema.IconColor = Color.Black;
            SubMenuSalirDelSistema.IconFont = FontAwesome.Sharp.IconFont.Auto;
            SubMenuSalirDelSistema.Name = "SubMenuSalirDelSistema";
            SubMenuSalirDelSistema.Size = new Size(158, 22);
            SubMenuSalirDelSistema.Text = "Salir del sistema";
            SubMenuSalirDelSistema.Click += SubMenuSalirDelSistema_Click;
            // 
            // barraDeHerramientas
            // 
            barraDeHerramientas.Items.AddRange(new ToolStripItem[] { btnToolClientes, btnToolImprimir });
            barraDeHerramientas.Location = new Point(0, 30);
            barraDeHerramientas.Name = "barraDeHerramientas";
            barraDeHerramientas.Size = new Size(670, 47);
            barraDeHerramientas.TabIndex = 3;
            barraDeHerramientas.Text = "toolStrip1";
            // 
            // btnToolClientes
            // 
            btnToolClientes.IconChar = FontAwesome.Sharp.IconChar.User;
            btnToolClientes.IconColor = Color.Black;
            btnToolClientes.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnToolClientes.IconSize = 25;
            btnToolClientes.ImageScaling = ToolStripItemImageScaling.None;
            btnToolClientes.ImageTransparentColor = Color.Magenta;
            btnToolClientes.Name = "btnToolClientes";
            btnToolClientes.Size = new Size(53, 44);
            btnToolClientes.Text = "Clientes";
            btnToolClientes.TextImageRelation = TextImageRelation.ImageAboveText;
            btnToolClientes.Click += btnToolClientes_Click;
            // 
            // btnToolImprimir
            // 
            btnToolImprimir.IconChar = FontAwesome.Sharp.IconChar.Print;
            btnToolImprimir.IconColor = Color.Black;
            btnToolImprimir.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnToolImprimir.IconSize = 25;
            btnToolImprimir.ImageScaling = ToolStripItemImageScaling.None;
            btnToolImprimir.ImageTransparentColor = Color.Magenta;
            btnToolImprimir.Name = "btnToolImprimir";
            btnToolImprimir.Size = new Size(100, 44);
            btnToolImprimir.Text = "Imprimir clientes";
            btnToolImprimir.TextImageRelation = TextImageRelation.ImageAboveText;
            btnToolImprimir.Click += btnToolImprimir_Click;
            // 
            // BtnSaludo
            // 
            BtnSaludo.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            BtnSaludo.BackColor = SystemColors.ActiveCaption;
            BtnSaludo.Cursor = Cursors.Hand;
            BtnSaludo.IconChar = FontAwesome.Sharp.IconChar.House;
            BtnSaludo.IconColor = Color.Black;
            BtnSaludo.IconFont = FontAwesome.Sharp.IconFont.Auto;
            BtnSaludo.IconSize = 35;
            BtnSaludo.ImageAlign = ContentAlignment.MiddleLeft;
            BtnSaludo.Location = new Point(8, 280);
            BtnSaludo.Margin = new Padding(2);
            BtnSaludo.Name = "BtnSaludo";
            BtnSaludo.Size = new Size(113, 32);
            BtnSaludo.TabIndex = 0;
            BtnSaludo.Text = "Saludo";
            BtnSaludo.UseVisualStyleBackColor = false;
            BtnSaludo.Click += BtnSaludo_Click;
            // 
            // MenuPrincipalView
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(670, 319);
            Controls.Add(barraDeHerramientas);
            Controls.Add(BtnSaludo);
            Controls.Add(menuStrip1);
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            Margin = new Padding(2);
            Name = "MenuPrincipalView";
            Text = "Sistema de Inventario ISP20 - 2do año TSDS";
            WindowState = FormWindowState.Maximized;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            barraDeHerramientas.ResumeLayout(false);
            barraDeHerramientas.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private MenuStrip menuStrip1;
        private FontAwesome.Sharp.IconMenuItem iconMenuItem1;
        private FontAwesome.Sharp.IconMenuItem iconMenuItem2;
        private FontAwesome.Sharp.IconMenuItem SubMenuSalirDelSistema;
        private FontAwesome.Sharp.IconMenuItem SubMenuArticulos;
        private FontAwesome.Sharp.IconMenuItem SubmenuCategorias;
        private FontAwesome.Sharp.IconMenuItem subMenuClientes;
        private FontAwesome.Sharp.IconMenuItem subMenuClientesSupabase;
        private FontAwesome.Sharp.IconMenuItem SubMenuPruebasGemini;
        private FontAwesome.Sharp.IconMenuItem SubMenuClientesApi;
        private FontAwesome.Sharp.IconMenuItem SubMenuLocalidadesApi;
        private FontAwesome.Sharp.IconMenuItem iconMenuItem3;
        private FontAwesome.Sharp.IconMenuItem SubMenuListadoClientes;
        private FontAwesome.Sharp.IconMenuItem SubMenuListadoLocalidades;
        private ToolStrip barraDeHerramientas;
        private FontAwesome.Sharp.IconToolStripButton btnToolClientes;
        private FontAwesome.Sharp.IconToolStripButton btnToolImprimir;
        private FontAwesome.Sharp.IconButton BtnSaludo;
        private FontAwesome.Sharp.IconMenuItem SubMenuClientesPorLocalidad;
    }
}
