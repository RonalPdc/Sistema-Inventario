using System;
using System.Windows.Forms;
using SistemaInventario.Presentacion.Categorias;
using SistemaInventario.Presentacion.Suplidores;
using SistemaInventario.Presentacion.Productos;
using SistemaInventario.Presentacion.Papelera;
using SistemaInventario.Presentacion.Reportes;

namespace SistemaInventario.Presentacion
{
    public partial class FrmPrincipal : Form
    {
        public FrmPrincipal()
        {
            InitializeComponent();
            mnuCategorias.Click += new EventHandler(mnuCategorias_Click);
            mnuSuplidores.Click += new EventHandler(mnuSuplidores_Click);
            mnuProductos.Click += new EventHandler(mnuProductos_Click);
            mnuPapelera.Click += new EventHandler(mnuPapelera_Click);
            mnuReportes.Click += new EventHandler(mnuReportes_Click);
            mnuSalir.Click += new EventHandler(mnuSalir_Click);
        }
        private void AbrirFormulario(Form formulario)
        {
            foreach (Form f in this.MdiChildren)
            {
                if (f.GetType() == formulario.GetType())
                {
                    f.Activate();
                    formulario.Dispose();
                    return;
                }
            }

            formulario.MdiParent = this;
            formulario.Show();
        }
        private void mnuCategorias_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmCategoria());
        }

        private void mnuSuplidores_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmSuplidores());
        }

        private void mnuProductos_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmProductos());
        }

        private void mnuPapelera_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmPapelera());
        }

        private void mnuReportes_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmReportes());
        }

        private void mnuSalir_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show("¿Está seguro de que desea salir?","Confirmar salida",MessageBoxButtons.YesNo,MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
                System.Windows.Forms.Application.Exit();
        }
    }
}
