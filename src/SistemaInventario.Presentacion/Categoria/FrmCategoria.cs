using SistemaInventario.LogicaNegocio.Service;
using SistemaInventario.Entidades;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace SistemaInventario.Presentacion.Categorias
{
    public partial class FrmCategoria : Form
    {
        private CategoriaServicio _categoriaServicio;
        private FotoCategoriaServicio _fotoServicio;
        private int _idSeleccionado = 0;

        public FrmCategoria()
        {
            InitializeComponent();

            _categoriaServicio = new CategoriaServicio();
            _fotoServicio = new FotoCategoriaServicio();

            btnGuardar.Click += new EventHandler(btnGuardar_Click);
            btnEditar.Click += new EventHandler(btnEditar_Click);
            btnEliminar.Click += new EventHandler(btnEliminar_Click);
            btnLimpiar.Click += new EventHandler(btnLimpiar_Click);
            btnAgregarFoto.Click += new EventHandler(btnAgregarFoto_Click);

            lstFotos.SelectedIndexChanged += new EventHandler(lstFotos_SelectedIndexChanged);
            lstFotos.DoubleClick += new EventHandler(lstFotos_DoubleClick);

            dgvCategorias.CellClick += new DataGridViewCellEventHandler(dgvCategorias_CellClick);
            CargarCategorias();
        }

        private void CargarCategorias()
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
                    dgvCategorias.Columns["Descripcion"].HeaderText = "Descripción";
                if (dgvCategorias.Columns["FechaCreacion"] != null)
                    dgvCategorias.Columns["FechaCreacion"].HeaderText = "Fecha Creación";
                if (dgvCategorias.Columns["FechaModificacion"] != null)
                    dgvCategorias.Columns["FechaModificacion"].HeaderText = "Última Modificación";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar categorías: " + ex.Message,"Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarFotos(int categoriaId)
        {
            lstFotos.Items.Clear();
            picPreview.Image = null;
            try
            {
                var fotos = _fotoServicio.ObtenerPorCategoria(categoriaId);
                foreach (var foto in fotos)
                {
                    lstFotos.Items.Add(foto.RutaFoto);
                }
                if (lstFotos.Items.Count > 0)
                {
                    lstFotos.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar fotos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos()) return;
            try
            {
                Categoria nueva = new Categoria();
                nueva.Nombre = txtNombre.Text.Trim();
                nueva.Descripcion = txtDescripcion.Text.Trim();
                var resultado = _categoriaServicio.Agregar(nueva);
                if (resultado.Exitoso)
                {
                    int catId = resultado.Datos.Id;
                    foreach (var item in lstFotos.Items)
                    {
                        FotoCategoria fc = new FotoCategoria();
                        fc.CategoriaId = catId;
                        fc.RutaFoto = CopiarFotoLocal(item.ToString());
                        _fotoServicio.Agregar(fc);
                    }
                    MessageBox.Show(resultado.Mensaje, "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Limpiar();
                    CargarCategorias();
                }
                else
                {
                    MessageBox.Show(resultado.Mensaje, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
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
                MessageBox.Show("Seleccione una categoría en la tabla.","Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!ValidarCampos()) return;
            try
            {
                Categoria editada = new Categoria();
                editada.Id = _idSeleccionado;
                editada.Nombre = txtNombre.Text.Trim();
                editada.Descripcion = txtDescripcion.Text.Trim();
                _categoriaServicio.Actualizar(editada);
                _fotoServicio.EliminarPorCategoria(_idSeleccionado);
                foreach (var item in lstFotos.Items)
                {
                    FotoCategoria fc = new FotoCategoria();
                    fc.CategoriaId = _idSeleccionado;
                    fc.RutaFoto = CopiarFotoLocal(item.ToString());
                    _fotoServicio.Agregar(fc);
                }
                MessageBox.Show("Categoría actualizada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Limpiar();
                CargarCategorias();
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
                MessageBox.Show("Seleccione una categoría en la tabla.","Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult respuesta = MessageBox.Show("¿Desea enviar esta categoría a la papelera?","Confirmar eliminación",MessageBoxButtons.YesNo,MessageBoxIcon.Question);

            if (respuesta == DialogResult.No) return;

            try
            {
                _categoriaServicio.Eliminar(_idSeleccionado);
                MessageBox.Show("Categoría enviada a la papelera.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Limpiar();
                CargarCategorias();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar: " + ex.Message,"Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAgregarFoto_Click(object sender, EventArgs e)
        {
            if (lstFotos.Items.Count >= 5)
            {
                MessageBox.Show("Una categoría no puede tener más de 5 fotos.","Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            OpenFileDialog dialogo = new OpenFileDialog();
            dialogo.Filter = "Imágenes (*.jpg; *.jpeg; *.png)|*.jpg;*.jpeg;*.png";
            dialogo.Title  = "Seleccionar foto";
            if (dialogo.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    SistemaInventario.LogicaNegocio.Validation.CategoriaValidacion.ValidarFoto(dialogo.FileName);
                    if (_idSeleccionado > 0)
                    {
                        string rutaLocal = CopiarFotoLocal(dialogo.FileName);
                        FotoCategoria fc = new FotoCategoria();
                        fc.CategoriaId = _idSeleccionado;
                        fc.RutaFoto = rutaLocal;
                        _fotoServicio.Agregar(fc);
                        CargarFotos(_idSeleccionado);
                        if (lstFotos.Items.Count > 0)
                        {
                            lstFotos.SelectedIndex = lstFotos.Items.Count - 1;
                        }
                    }
                    else
                    {
                        lstFotos.Items.Add(dialogo.FileName);
                        lstFotos.SelectedIndex = lstFotos.Items.Count - 1;
                    }
                    MessageBox.Show("Foto agregada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al validar o agregar la foto: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void lstFotos_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstFotos.SelectedItem == null)
            {
                picPreview.Image = null;
                return;
            }

            string ruta = lstFotos.SelectedItem.ToString();
            try
            {
                if (System.IO.File.Exists(ruta))
                {
                    byte[] bytes = System.IO.File.ReadAllBytes(ruta);
                    using (var ms = new System.IO.MemoryStream(bytes))
                    {
                        picPreview.Image = System.Drawing.Image.FromStream(ms);
                    }
                }
                else
                {
                    picPreview.Image = null;
                }
            }
            catch
            {
                picPreview.Image = null;
            }
        }

        private void lstFotos_DoubleClick(object sender, EventArgs e)
        {
            if (lstFotos.SelectedItem != null)
            {
                string ruta = lstFotos.SelectedItem.ToString();
                if (_idSeleccionado > 0)
                {
                    try
                    {
                        _fotoServicio.EliminarPorRuta(_idSeleccionado, ruta);
                        CargarFotos(_idSeleccionado);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error al eliminar la foto: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    lstFotos.Items.Remove(lstFotos.SelectedItem);
                    picPreview.Image = null;
                    if (lstFotos.Items.Count > 0)
                    {
                        lstFotos.SelectedIndex = 0;
                    }
                }
            }
        }

        private void dgvCategorias_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow fila = dgvCategorias.Rows[e.RowIndex];

            _idSeleccionado = Convert.ToInt32(fila.Cells["Id"].Value);
            txtNombre.Text = fila.Cells["Nombre"].Value?.ToString();
            txtDescripcion.Text = fila.Cells["Descripcion"].Value?.ToString();

            lblFechaCreacion.Text = "Creado: " + Convert.ToDateTime(fila.Cells["FechaCreacion"].Value).ToString("dd/MM/yyyy HH:mm");
            var fechaMod = fila.Cells["FechaModificacion"].Value;
            lblFechaModificacion.Text = "Modificado: " + (fechaMod == null || fechaMod == DBNull.Value ? "Nunca" : Convert.ToDateTime(fechaMod).ToString("dd/MM/yyyy HH:mm"));

            CargarFotos(_idSeleccionado);
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            Limpiar();
            CargarCategorias();
        }

        private void Limpiar()
        {
            txtNombre.Clear();
            txtDescripcion.Clear();
            lstFotos.Items.Clear();
            picPreview.Image = null;
            _idSeleccionado = 0;
            lblFechaCreacion.Text = "Creado: -";
            lblFechaModificacion.Text = "Modificado: -";
            errorProvider.Clear();
            dgvCategorias.ClearSelection();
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

            if (string.IsNullOrWhiteSpace(txtDescripcion.Text))
            {
                errorProvider.SetError(txtDescripcion, "La descripción es obligatoria.");
                esValido = false;
            }

            return esValido;
        }

        private string CopiarFotoLocal(string rutaOrigen)
        {
            try
            {
                string carpeta = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Imagenes", "Categorias");
                if (!System.IO.Directory.Exists(carpeta))
                {
                    System.IO.Directory.CreateDirectory(carpeta);
                }
                if (rutaOrigen.StartsWith(carpeta, StringComparison.OrdinalIgnoreCase))
                {
                    return rutaOrigen;
                }
                string extension = System.IO.Path.GetExtension(rutaOrigen);
                string nuevoNombre = Guid.NewGuid().ToString() + extension;
                string rutaDestino = System.IO.Path.Combine(carpeta, nuevoNombre);
                System.IO.File.Copy(rutaOrigen, rutaDestino, true);
                return rutaDestino;
            }
            catch
            {
                return rutaOrigen;
            }
        }
    }
}
