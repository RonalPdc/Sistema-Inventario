using SistemaInventario.LogicaNegocio.Service;
using SistemaInventario.Entidades;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace SistemaInventario.Presentacion.Suplidores
{
    public partial class FrmSuplidores : Form
    {
        private SuplidorServicio _servicio;
        private int _idSeleccionado = 0;

        public FrmSuplidores()
        {
            InitializeComponent();

            _servicio = new SuplidorServicio();

            btnGuardar.Click  += new EventHandler(btnGuardar_Click);
            btnEditar.Click   += new EventHandler(btnEditar_Click);
            btnEliminar.Click += new EventHandler(btnEliminar_Click);
            btnLimpiar.Click  += new EventHandler(btnLimpiar_Click);

            dgvSuplidores.CellClick += new DataGridViewCellEventHandler(dgvSuplidores_CellClick);

            CargarSuplidores();
        }

        private void CargarSuplidores()
        {
            try
            {
                List<Suplidor> lista = _servicio.ObtenerTodos();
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
                    dgvSuplidores.Columns["Telefono"].HeaderText = "Teléfono";
                if (dgvSuplidores.Columns["Email"] != null)
                    dgvSuplidores.Columns["Email"].HeaderText = "Email";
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
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos()) return;

            try
            {
                Suplidor nuevo = new Suplidor();
                nuevo.NombreEmpresa = txtNombreEmpresa.Text.Trim();
                nuevo.NombreContacto = txtNombreContacto.Text.Trim();
                nuevo.Telefono = txtTelefono.Text.Trim();
                nuevo.Email = txtEmail.Text.Trim();
                nuevo.SitioWeb = txtSitioWeb.Text.Trim();

                _servicio.Agregar(nuevo);

                MessageBox.Show("Suplidor guardado correctamente.", "Éxito",MessageBoxButtons.OK, MessageBoxIcon.Information);

                Limpiar();
                CargarSuplidores();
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
                MessageBox.Show("Seleccione un suplidor en la tabla.","Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidarCampos()) return;

            try
            {
                Suplidor editado = new Suplidor();
                editado.Id = _idSeleccionado;
                editado.NombreEmpresa = txtNombreEmpresa.Text.Trim();
                editado.NombreContacto = txtNombreContacto.Text.Trim();
                editado.Telefono = txtTelefono.Text.Trim();
                editado.Email = txtEmail.Text.Trim();
                editado.SitioWeb = txtSitioWeb.Text.Trim();

                _servicio.Actualizar(editado);

                MessageBox.Show("Suplidor actualizado correctamente.", "Éxito",MessageBoxButtons.OK, MessageBoxIcon.Information);

                Limpiar();
                CargarSuplidores();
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
                MessageBox.Show("Seleccione un suplidor en la tabla.","Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult respuesta = MessageBox.Show("¿Desea enviar este suplidor a la papelera?","Confirmar eliminación",MessageBoxButtons.YesNo,MessageBoxIcon.Question);

            if (respuesta == DialogResult.No) return;

            try
            {
                _servicio.Eliminar(_idSeleccionado);

                MessageBox.Show("Suplidor enviado a la papelera.", "Éxito",MessageBoxButtons.OK, MessageBoxIcon.Information);

                Limpiar();
                CargarSuplidores();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar: " + ex.Message,"Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void dgvSuplidores_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow fila = dgvSuplidores.Rows[e.RowIndex];

            _idSeleccionado = Convert.ToInt32(fila.Cells["Id"].Value);
            txtNombreEmpresa.Text = fila.Cells["NombreEmpresa"].Value?.ToString();
            txtNombreContacto.Text = fila.Cells["NombreContacto"].Value?.ToString();
            txtTelefono.Text = fila.Cells["Telefono"].Value?.ToString();
            txtEmail.Text = fila.Cells["Email"].Value?.ToString();
            txtSitioWeb.Text = fila.Cells["SitioWeb"].Value?.ToString();
        }
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            Limpiar();
            CargarSuplidores();
        }

        private void Limpiar()
        {
            txtNombreEmpresa.Clear();
            txtNombreContacto.Clear();
            txtTelefono.Clear();
            txtEmail.Clear();
            txtSitioWeb.Clear();
            _idSeleccionado = 0;
            errorProvider.Clear();
            dgvSuplidores.ClearSelection();
        }
        private bool ValidarCampos()
        {
            bool esValido = true;
            errorProvider.Clear();

            if (string.IsNullOrWhiteSpace(txtNombreEmpresa.Text))
            {
                errorProvider.SetError(txtNombreEmpresa, "El nombre de empresa es obligatorio.");
                esValido = false;
            }

            if (string.IsNullOrWhiteSpace(txtNombreContacto.Text))
            {
                errorProvider.SetError(txtNombreContacto, "El nombre de contacto es obligatorio.");
                esValido = false;
            }

            if (string.IsNullOrWhiteSpace(txtTelefono.Text))
            {
                errorProvider.SetError(txtTelefono, "El teléfono es obligatorio.");
                esValido = false;
            }

            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                errorProvider.SetError(txtEmail, "El email es obligatorio.");
                esValido = false;
            }

            return esValido;
        }
    }
}
