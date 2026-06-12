using SistemaInventario.LogicaNegocio.Service;
using SistemaInventario.LogicaNegocio.Service.DTOs;
using SistemaInventario.Entidades;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace SistemaInventario.Presentacion.Reportes
{
    public partial class FrmReportes : Form
    {
        private ReporteServicio _reporteServicio;
        private CategoriaServicio _categoriaServicio;
        private SuplidorServicio _suplidorServicio;
        private ProductoServicio _productoServicio;

        public FrmReportes()
        {
            InitializeComponent();

            _reporteServicio = new ReporteServicio();
            _categoriaServicio = new CategoriaServicio();
            _suplidorServicio = new SuplidorServicio();
            _productoServicio = new ProductoServicio();

            btnEjecutar.Click += new EventHandler(btnEjecutar_Click);
            btnLimpiar.Click += new EventHandler(btnLimpiar_Click);
            btnExportar.Click += new EventHandler(btnExportar_Click);

            cmbTipoReporte.SelectedIndexChanged += new EventHandler(cmbTipoReporte_SelectedIndexChanged);
            CargarTodas();
        }
        private void CargarTodas()
        {
            CargarPestanaCategorias();
            CargarPestanaSuplidores();
            CargarPestanaProductos();
        }

        private void CargarPestanaCategorias()
        {
            try
            {
                List<Categoria> lista = _categoriaServicio.ObtenerTodas();
                dgvCategorias.DataSource = null;
                dgvCategorias.DataSource = lista;

                if (dgvCategorias.Columns["Activo"] != null)
                    dgvCategorias.Columns["Activo"].Visible = false;
                if (dgvCategorias.Columns["Id"] != null)
                    dgvCategorias.Columns["Id"].HeaderText = "ID";
                if (dgvCategorias.Columns["Nombre"] != null)
                    dgvCategorias.Columns["Nombre"].HeaderText = "Nombre";
                if (dgvCategorias.Columns["Descripcion"] != null)
                    dgvCategorias.Columns["Descripcion"].HeaderText = "Descripcion";
                if (dgvCategorias.Columns["FechaCreacion"] != null)
                    dgvCategorias.Columns["FechaCreacion"].HeaderText = "Fecha Registro";
                if (dgvCategorias.Columns["FechaModificacion"] != null)
                    dgvCategorias.Columns["FechaModificacion"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar categorias: " + ex.Message,"Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarPestanaSuplidores()
        {
            try
            {
                List<Suplidor> lista = _suplidorServicio.ObtenerTodos();
                dgvSuplidores.DataSource = null;
                dgvSuplidores.DataSource = lista;

                if (dgvSuplidores.Columns["Activo"] != null)
                    dgvSuplidores.Columns["Activo"].Visible = false;
                if (dgvSuplidores.Columns["FechaModificacion"] != null)
                    dgvSuplidores.Columns["FechaModificacion"].Visible = false;
                if (dgvSuplidores.Columns["Id"] != null)
                    dgvSuplidores.Columns["Id"].HeaderText = "ID";
                if (dgvSuplidores.Columns["NombreEmpresa"] != null)
                    dgvSuplidores.Columns["NombreEmpresa"].HeaderText = "Empresa";
                if (dgvSuplidores.Columns["NombreContacto"] != null)
                    dgvSuplidores.Columns["NombreContacto"].HeaderText = "Contacto";
                if (dgvSuplidores.Columns["Telefono"] != null)
                    dgvSuplidores.Columns["Telefono"].HeaderText = "Telefono";
                if (dgvSuplidores.Columns["SitioWeb"] != null)
                    dgvSuplidores.Columns["SitioWeb"].HeaderText = "Sitio Web";
                if (dgvSuplidores.Columns["FechaCreacion"] != null)
                    dgvSuplidores.Columns["FechaCreacion"].HeaderText = "Fecha Registro";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar suplidores: " + ex.Message,"Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void CargarPestanaProductos()
        {
            try
            {
                List<Producto> lista = _productoServicio.ObtenerTodos();
                dgvProductos.DataSource = null;
                dgvProductos.DataSource = lista;

                if (dgvProductos.Columns["Activo"] != null)
                    dgvProductos.Columns["Activo"].Visible = false;
                if (dgvProductos.Columns["FechaModificacion"] != null)
                    dgvProductos.Columns["FechaModificacion"].Visible = false;
                if (dgvProductos.Columns["Id"] != null)
                    dgvProductos.Columns["Id"].HeaderText = "ID";
                if (dgvProductos.Columns["Nombre"] != null)
                    dgvProductos.Columns["Nombre"].HeaderText = "Nombre";
                if (dgvProductos.Columns["PrecioUnitario"] != null)
                    dgvProductos.Columns["PrecioUnitario"].HeaderText = "Precio";
                if (dgvProductos.Columns["CategoriaId"] != null)
                    dgvProductos.Columns["CategoriaId"].HeaderText = "ID Categoria";
                if (dgvProductos.Columns["SuplidorId"] != null)
                    dgvProductos.Columns["SuplidorId"].HeaderText = "ID Suplidor";
                if (dgvProductos.Columns["FechaCreacion"] != null)
                    dgvProductos.Columns["FechaCreacion"].HeaderText = "Fecha Registro";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar productos: " + ex.Message,"Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void cmbTipoReporte_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (cmbTipoReporte.SelectedIndex)
            {
                case 0: tabControl.SelectedTab = tabTodos; break;
                case 1: tabControl.SelectedTab = tabCategorias; break;
                case 2: tabControl.SelectedTab = tabSuplidores; break;
                case 3: tabControl.SelectedTab = tabProductos; break;
                case 4: tabControl.SelectedTab = tabTodos; break;
                case 5: tabControl.SelectedTab = tabTodos; break;
            }
        }

        private void btnEjecutar_Click(object sender, EventArgs e)
        {
            if (cmbTipoReporte.SelectedIndex < 0)
            {
                MessageBox.Show("Seleccione un tipo de reporte.",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                string buscar = txtBuscar.Text.Trim();
                switch (cmbTipoReporte.SelectedIndex)
                {
                    case 0:
                        CargarTodas();
                        MostrarEnResultado(_productoServicio.ObtenerTodos());
                        tabControl.SelectedTab = tabTodos;
                        break;
                    case 1:
                        List<Categoria> categorias = _categoriaServicio.ObtenerTodas();
                        MostrarEnResultado(categorias);
                        tabControl.SelectedTab = tabTodos;
                        break;
                    case 2:
                        List<Suplidor> suplidores = _suplidorServicio.ObtenerTodos();
                        MostrarEnResultado(suplidores);
                        tabControl.SelectedTab = tabTodos;
                        break;
                    case 3:
                        List<Producto> productos = _productoServicio.ObtenerTodos();
                        MostrarEnResultado(productos);
                        tabControl.SelectedTab = tabTodos;
                        break;
                    case 4:
                        List<CategoriaConteoDTO> porCategoria = _reporteServicio.ProductosPorCategoria();
                        MostrarEnResultado(porCategoria);
                        tabControl.SelectedTab = tabTodos;
                        break;
                    case 5:
                        var porSuplidor = _reporteServicio.Top5Suplidores();
                        MostrarEnResultado(porSuplidor);
                        tabControl.SelectedTab = tabTodos;
                        break;
                }
                if (!string.IsNullOrWhiteSpace(buscar))
                {
                    List<Producto> filtrados = _reporteServicio.BuscarProductos(buscar);
                    MostrarEnResultado(filtrados);
                    tabControl.SelectedTab = tabTodos;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al ejecutar reporte: " + ex.Message,"Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void MostrarEnResultado(object lista)
        {
            dgvReporte.DataSource = null;
            dgvReporte.DataSource = lista;

            lblTotalRegistros.Text = "Total: " + dgvReporte.Rows.Count + " registros";
            if (dgvReporte.Columns["Activo"] != null)
                dgvReporte.Columns["Activo"].Visible = false;
        }
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            cmbTipoReporte.SelectedIndex = -1;
            txtBuscar.Clear();
            dgvReporte.DataSource = null;
            lblTotalRegistros.Text = "Total: 0 registros";
            CargarTodas();
        }
        private void btnExportar_Click(object sender, EventArgs e)
        {
            if (dgvReporte.Rows.Count == 0)
            {
                MessageBox.Show("No hay datos en el resultado para exportar.","Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaveFileDialog guardar = new SaveFileDialog();
            guardar.Filter   = "CSV|*.csv";
            guardar.FileName = "Reporte_" + DateTime.Now.ToString("yyyyMMdd_HHmm");

            if (guardar.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    System.Text.StringBuilder sb = new System.Text.StringBuilder();
                    foreach (DataGridViewColumn col in dgvReporte.Columns)
                    {
                        if (col.Visible)
                            sb.Append(col.HeaderText + ";");
                    }
                    sb.AppendLine();

                    foreach (DataGridViewRow fila in dgvReporte.Rows)
                    {
                        foreach (DataGridViewColumn col in dgvReporte.Columns)
                        {
                            if (col.Visible)
                                sb.Append(fila.Cells[col.Index].Value + ";");
                        }
                        sb.AppendLine();
                    }

                    System.IO.File.WriteAllText(guardar.FileName, sb.ToString(),System.Text.Encoding.UTF8);

                    MessageBox.Show("Reporte exportado correctamente.", "Exito",MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al exportar: " + ex.Message,"Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
