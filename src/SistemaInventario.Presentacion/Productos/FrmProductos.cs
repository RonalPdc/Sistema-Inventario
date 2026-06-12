using SistemaInventario.LogicaNegocio.Service;
using SistemaInventario.Entidades;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace SistemaInventario.Presentacion.Productos
{
    public partial class FrmProductos : Form
    {
        private ProductoServicio _productoServicio;
        private CategoriaServicio _categoriaServicio;
        private SuplidorServicio _suplidorServicio;

        private int _idSeleccionado = 0;

        public FrmProductos()
        {
            InitializeComponent();

            _productoServicio = new ProductoServicio();
            _categoriaServicio = new CategoriaServicio();
            _suplidorServicio = new SuplidorServicio();

            btnGuardar.Click += new EventHandler(btnGuardar_Click);
            btnEditar.Click += new EventHandler(btnEditar_Click);
            btnEliminar.Click += new EventHandler(btnEliminar_Click);
            btnLimpiar.Click += new EventHandler(btnLimpiar_Click);

            dgvProductos.CellClick += new DataGridViewCellEventHandler(dgvProductos_CellClick);

            CargarCombos();
            CargarProductos();
        }
        private void CargarCombos()
        {
            try
            {
                List<Categoria> categorias = _categoriaServicio.ObtenerTodas();
                cmbCategoria.DisplayMember = "Nombre";
                cmbCategoria.ValueMember = "Id";
                cmbCategoria.DataSource = categorias;
                cmbCategoria.SelectedIndex = -1;

                List<Suplidor> suplidores = _suplidorServicio.ObtenerTodos();
                cmbSuplidor.DisplayMember = "NombreEmpresa";
                cmbSuplidor.ValueMember = "Id";
                cmbSuplidor.DataSource = suplidores;
                cmbSuplidor.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar combos: " + ex.Message,"Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void CargarProductos()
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
                    dgvProductos.Columns["CategoriaId"].HeaderText = "ID Categoría";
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
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos()) return;

            try
            {
                Producto nuevo = new Producto();
                nuevo.Nombre = txtNombre.Text.Trim();
                nuevo.PrecioUnitario = Convert.ToDecimal(txtPrecio.Text.Trim());
                nuevo.CategoriaId = Convert.ToInt32(cmbCategoria.SelectedValue);
                nuevo.SuplidorId = Convert.ToInt32(cmbSuplidor.SelectedValue);

                _productoServicio.Agregar(nuevo);

                MessageBox.Show("Producto guardado correctamente.", "Éxito",MessageBoxButtons.OK, MessageBoxIcon.Information);

                Limpiar();
                CargarProductos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message,"Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (_idSeleccionado == 0)
            {
                MessageBox.Show("Seleccione un producto en la tabla.","Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidarCampos()) return;

            try
            {
                Producto editado = new Producto();
                editado.Id = _idSeleccionado;
                editado.Nombre = txtNombre.Text.Trim();
                editado.PrecioUnitario = Convert.ToDecimal(txtPrecio.Text.Trim());
                editado.CategoriaId = Convert.ToInt32(cmbCategoria.SelectedValue);
                editado.SuplidorId = Convert.ToInt32(cmbSuplidor.SelectedValue);

                _productoServicio.Actualizar(editado);

                MessageBox.Show("Producto actualizado correctamente.", "Éxito",MessageBoxButtons.OK, MessageBoxIcon.Information);

                Limpiar();
                CargarProductos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al editar: " + ex.Message,"Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (_idSeleccionado == 0)
            {
                MessageBox.Show("Seleccione un producto en la tabla.","Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult respuesta = MessageBox.Show("¿Desea enviar este producto a la papelera?","Confirmar eliminación",MessageBoxButtons.YesNo,MessageBoxIcon.Question);

            if (respuesta == DialogResult.No) return;

            try
            {
                _productoServicio.Eliminar(_idSeleccionado);
                MessageBox.Show("Producto enviado a la papelera.", "Éxito",MessageBoxButtons.OK, MessageBoxIcon.Information);

                Limpiar();
                CargarProductos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar: " + ex.Message,"Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void dgvProductos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow fila = dgvProductos.Rows[e.RowIndex];

            _idSeleccionado = Convert.ToInt32(fila.Cells["Id"].Value);
            txtNombre.Text = fila.Cells["Nombre"].Value?.ToString();
            txtPrecio.Text = fila.Cells["PrecioUnitario"].Value?.ToString();

            int categoriaId = Convert.ToInt32(fila.Cells["CategoriaId"].Value);
            cmbCategoria.SelectedValue = categoriaId;
            int suplidorId = Convert.ToInt32(fila.Cells["SuplidorId"].Value);
            cmbSuplidor.SelectedValue = suplidorId;
        }
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            Limpiar();
            CargarProductos();
        }

        private void Limpiar()
        {
            txtNombre.Clear();
            txtPrecio.Clear();
            cmbCategoria.SelectedIndex = -1;
            cmbSuplidor.SelectedIndex  = -1;
            _idSeleccionado = 0;
            errorProvider.Clear();
            dgvProductos.ClearSelection();
        }
        private bool ValidarCampos()
        {
            bool esValido = true;
            errorProvider.Clear();

            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                errorProvider.SetError(txtNombre, "El nombre es obligatorio.");
                esValido = false;
            }

            if (string.IsNullOrWhiteSpace(txtPrecio.Text))
            {
                errorProvider.SetError(txtPrecio, "El precio es obligatorio.");
                esValido = false;
            }
            else
            {
                decimal precio;
                if (!decimal.TryParse(txtPrecio.Text.Trim(), out precio) || precio < 0)
                {
                    errorProvider.SetError(txtPrecio, "Ingrese un precio válido.");
                    esValido = false;
                }
            }

            if (cmbCategoria.SelectedValue == null)
            {
                errorProvider.SetError(cmbCategoria, "Seleccione una categoría.");
                esValido = false;
            }

            if (cmbSuplidor.SelectedValue == null)
            {
                errorProvider.SetError(cmbSuplidor, "Seleccione un suplidor.");
                esValido = false;
            }

            return esValido;
        }
    }
}
