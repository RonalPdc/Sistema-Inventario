using SistemaInventario.LogicaNegocio.Service;
using SistemaInventario.Entidades;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace SistemaInventario.Presentacion.Papelera
{
    public partial class FrmPapelera : Form
    {
        private CategoriaServicio _categoriaServicio;
        private SuplidorServicio _suplidorServicio;
        private ProductoServicio _productoServicio;

        public FrmPapelera()
        {
            InitializeComponent();

            _categoriaServicio = new CategoriaServicio();
            _suplidorServicio = new SuplidorServicio();
            _productoServicio = new ProductoServicio();

            btnRestaurar.Click += new EventHandler(btnRestaurar_Click);
            btnActualizar.Click += new EventHandler(btnActualizar_Click);

            CargarTodos();
        }
        private void CargarTodos()
        {
            CargarCategoriasEliminadas();
            CargarSuplidoresEliminados();
            CargarProductosEliminados();
        }

        private void CargarCategoriasEliminadas()
        {
            try
            {
                List<Categoria> lista = _categoriaServicio.ObtenerEliminadas();
                dgvCategorias.DataSource = null;
                dgvCategorias.DataSource = lista;

                if (dgvCategorias.Columns["Activo"] != null)
                    dgvCategorias.Columns["Activo"].Visible = false;
                if (dgvCategorias.Columns["Id"] != null)
                    dgvCategorias.Columns["Id"].HeaderText = "ID";
                if (dgvCategorias.Columns["Nombre"] != null)
                    dgvCategorias.Columns["Nombre"].HeaderText = "Nombre";
                if (dgvCategorias.Columns["Descripcion"] != null)
                    dgvCategorias.Columns["Descripcion"].HeaderText = "Descripción";
                if (dgvCategorias.Columns["FechaCreacion"] != null)
                    dgvCategorias.Columns["FechaCreacion"].HeaderText = "Fecha Creación";
                if (dgvCategorias.Columns["FechaModificacion"] != null)
                    dgvCategorias.Columns["FechaModificacion"].HeaderText = "Fecha Eliminación";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar categorías eliminadas: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarSuplidoresEliminados()
        {
            try
            {
                List<Suplidor> lista = _suplidorServicio.ObtenerEliminados();
                dgvSuplidores.DataSource = null;
                dgvSuplidores.DataSource = lista;

                if (dgvSuplidores.Columns["Activo"] != null)
                    dgvSuplidores.Columns["Activo"].Visible = false;
                if (dgvSuplidores.Columns["Id"] != null)
                    dgvSuplidores.Columns["Id"].HeaderText = "ID";
                if (dgvSuplidores.Columns["NombreEmpresa"] != null)
                    dgvSuplidores.Columns["NombreEmpresa"].HeaderText = "Empresa";
                if (dgvSuplidores.Columns["NombreContacto"] != null)
                    dgvSuplidores.Columns["NombreContacto"].HeaderText = "Contacto";
                if (dgvSuplidores.Columns["Telefono"] != null)
                    dgvSuplidores.Columns["Telefono"].HeaderText = "Teléfono";
                if (dgvSuplidores.Columns["Email"] != null)
                    dgvSuplidores.Columns["Email"].HeaderText = "Email";
                if (dgvSuplidores.Columns["SitioWeb"] != null)
                    dgvSuplidores.Columns["SitioWeb"].HeaderText = "Sitio Web";
                if (dgvSuplidores.Columns["FechaCreacion"] != null)
                    dgvSuplidores.Columns["FechaCreacion"].HeaderText = "Fecha Registro";
                if (dgvSuplidores.Columns["FechaModificacion"] != null)
                    dgvSuplidores.Columns["FechaModificacion"].HeaderText = "Fecha Eliminación";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar suplidores eliminados: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarProductosEliminados()
        {
            try
            {
                List<Producto> lista = _productoServicio.ObtenerEliminados();
                dgvProductos.DataSource = null;
                dgvProductos.DataSource = lista;

                if (dgvProductos.Columns["Activo"] != null)
                    dgvProductos.Columns["Activo"].Visible = false;
                if (dgvProductos.Columns["Id"] != null)
                    dgvProductos.Columns["Id"].HeaderText = "ID";
                if (dgvProductos.Columns["Nombre"] != null)
                    dgvProductos.Columns["Nombre"].HeaderText = "Nombre";
                if (dgvProductos.Columns["PrecioUnitario"] != null)
                    dgvProductos.Columns["PrecioUnitario"].HeaderText = "Precio";
                if (dgvProductos.Columns["CategoriaId"] != null)
                    dgvProductos.Columns["CategoriaId"].HeaderText = "ID Categoría";
                if (dgvProductos.Columns["SuplidorId"] != null)
                    dgvProductos.Columns["SuplidorId"].HeaderText = "ID Suplidor";
                if (dgvProductos.Columns["FechaCreacion"] != null)
                    dgvProductos.Columns["FechaCreacion"].HeaderText = "Fecha Registro";
                if (dgvProductos.Columns["FechaModificacion"] != null)
                    dgvProductos.Columns["FechaModificacion"].HeaderText = "Fecha Eliminación";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar productos eliminados: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRestaurar_Click(object sender, EventArgs e)
        {
            if (tabControl.SelectedTab == tabCategorias)
            {
                RestaurarCategoria();
            }
            else if (tabControl.SelectedTab == tabSuplidores)
            {
                RestaurarSuplidor();
            }
            else if (tabControl.SelectedTab == tabProductos)
            {
                RestaurarProducto();
            }
        }

        private void RestaurarCategoria()
        {
            if (dgvCategorias.CurrentRow == null)
            {
                MessageBox.Show("Seleccione una categoría para restaurar.","Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult respuesta = MessageBox.Show("¿Desea restaurar esta categoría?","Confirmar restauración", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (respuesta == DialogResult.No) return;

            try
            {
                int id = Convert.ToInt32(dgvCategorias.CurrentRow.Cells["Id"].Value);
                _categoriaServicio.Restaurar(id);

                MessageBox.Show("Categoría restaurada correctamente.", "Éxito",MessageBoxButtons.OK, MessageBoxIcon.Information);

                CargarCategoriasEliminadas();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al restaurar: " + ex.Message,"Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RestaurarSuplidor()
        {
            if (dgvSuplidores.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un suplidor para restaurar.","Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult respuesta = MessageBox.Show("¿Desea restaurar este suplidor?", "Confirmar restauración", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (respuesta == DialogResult.No) return;

            try
            {
                int id = Convert.ToInt32(dgvSuplidores.CurrentRow.Cells["Id"].Value);
                _suplidorServicio.Restaurar(id);

                MessageBox.Show("Suplidor restaurado correctamente.", "Éxito",MessageBoxButtons.OK, MessageBoxIcon.Information);

                CargarSuplidoresEliminados();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al restaurar: " + ex.Message,"Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RestaurarProducto()
        {
            if (dgvProductos.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un producto para restaurar.","Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult respuesta = MessageBox.Show("¿Desea restaurar este producto?", "Confirmar restauración", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (respuesta == DialogResult.No) return;

            try
            {
                int id = Convert.ToInt32(dgvProductos.CurrentRow.Cells["Id"].Value);
                _productoServicio.Restaurar(id);

                MessageBox.Show("Producto restaurado correctamente.", "Éxito",MessageBoxButtons.OK, MessageBoxIcon.Information);

                CargarProductosEliminados();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al restaurar: " + ex.Message,"Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            CargarTodos();
        }
    }
}
