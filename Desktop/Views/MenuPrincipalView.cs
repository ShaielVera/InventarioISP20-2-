using Desktop.ViewReports;
using Desktop.Views;

namespace Desktop
{
    public partial class MenuPrincipalView : Form
    {
        public MenuPrincipalView()
        {
            InitializeComponent();
        }

        #region código del botón saludo
        private void BtnSaludo_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Hola, bienvenido a mi aplicación de escritorio!");
        }
        #endregion

        private void SubMenuSalirDelSistema_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void SubMenuArticulos_Click(object sender, EventArgs e)
        {
            ArticulosView articulosView = new();
            articulosView.MdiParent = this;
            articulosView.Show();
        }

        private void SubmenuCategorias_Click(object sender, EventArgs e)
        {
            CategoriasView categoriasView = new();
            categoriasView.ShowDialog();
        }

        private void subMenuClientes_Click(object sender, EventArgs e)
        {
            ClientesView clientesView = new();
            clientesView.ShowDialog();
        }

        private void subMenuClientesSupabase_Click(object sender, EventArgs e)
        {
            ClientesSupabaseView clientesSupabaseView = new();
            clientesSupabaseView.ShowDialog();
        }

        private void SubMenuPruebasGemini_Click(object sender, EventArgs e)
        {
            ProbandoIA_Gemini probandoIA_Gemini = new();
            probandoIA_Gemini.ShowDialog();
        }

        private void SubMenuClientesApi_Click(object sender, EventArgs e)
        {
            ClientesApiView clientesApiView = new();
            clientesApiView.ShowDialog();
        }

        private void SubMenuLocalidadesApi_Click(object sender, EventArgs e)
        {
            LocalidadesApiView localidadesApiView = new();
            localidadesApiView.ShowDialog();
        }

        private void SubMenuListadoClientes_Click(object sender, EventArgs e)
        {
            ClientesViewReport clientesViewReport = new();
            clientesViewReport.MdiParent = this;
            clientesViewReport.WindowState = FormWindowState.Maximized;
            clientesViewReport.Show();
        }

        private void SubMenuListadoLocalidades_Click(object sender, EventArgs e)
        {
            LocalidadesViewReport localidadesViewReport = new();
            localidadesViewReport.ShowDialog();
        }

        private void btnToolImprimir_Click(object sender, EventArgs e)
        {
            SubMenuListadoClientes_Click(sender, e);
        }

        private void btnToolClientes_Click(object sender, EventArgs e)
        {
            SubMenuListadoClientes_Click(sender, e);
        }

        private void SubMenuClientesPorLocalidad_Click(object sender, EventArgs e)
        {
            ClientesAgrupadoPorLocalidadViewReport clientesAgrupadoPorLocalidadViewReport = new();
            clientesAgrupadoPorLocalidadViewReport.MdiParent = this;
            clientesAgrupadoPorLocalidadViewReport.WindowState = FormWindowState.Maximized;
            clientesAgrupadoPorLocalidadViewReport.Show();
        }
    }
}
