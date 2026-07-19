using Microsoft.IdentityModel.Tokens;
using Service;
using Service.Dtos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace View
{
    public partial class frmPerson : Form
    {
        private readonly PersonApplicationService _personApplicationService;
        public frmPerson()
        {
            InitializeComponent();
            _personApplicationService = new PersonApplicationService();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            dgvPerson.DataSource = _personApplicationService.GetAllPerson();
            dgvPerson.ClearSelection();

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            var postPersonDto = new PostPersonDto()
            {
                FirstName = txtFName.Text,
                LastName = txtLName.Text,
            };
            _personApplicationService.Post(postPersonDto);
            MessageBox.Show("saving is done!");

            dgvPerson.DataSource = _personApplicationService.GetAllPerson();
            dgvPerson.ClearSelection();
        }

        private void frmPerson_Load(object sender, EventArgs e)
        {
            dgvPerson.DataSource = _personApplicationService.GetAllPerson();
            dgvPerson.ClearSelection();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            NavigationManager.Instance.Navigate<frmMain>();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            List<int> selectedPersonIds = new List<int>();

            foreach (DataGridViewRow row in dgvPerson.SelectedRows)
            {
                if (row.IsNewRow)
                {
                    continue;
                }

                GetPersonDto? person = row.DataBoundItem as GetPersonDto;

                if (person == null)
                {
                    continue;
                }

                if (!selectedPersonIds.Contains(person.Id))
                {
                    selectedPersonIds.Add(person.Id);
                }
            }

            if (selectedPersonIds.Count == 0)
            {
                MessageBox.Show(
                    "ابتدا یک یا چند شخص را انتخاب کنید.",
                    "Delete",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            var result = MessageBox.Show(
                $"آیا از حذف {selectedPersonIds.Count} شخص مطمئن هستید؟",
                "تأیید حذف",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                _personApplicationService.Delete(selectedPersonIds);

                dgvPerson.DataSource = _personApplicationService.GetAllPerson();
                dgvPerson.ClearSelection();

                MessageBox.Show(
                    $"{selectedPersonIds.Count} شخص با موفقیت حذف شد.",
                    "Delete",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"خطا در حذف اطلاعات:\n{ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            DataGridViewRow? selectedRow = dgvPerson.CurrentRow;

            if (selectedRow == null)
            {
                Debug.WriteLine("هیچ ردیفی انتخاب نشده است.");
                return;
            }


            // اطلاعات عمومی ردیف
            Debug.WriteLine($"Row Index: {selectedRow.Index}");
            Debug.WriteLine($"DataBoundItem Type: {selectedRow.DataBoundItem?.GetType().FullName ?? "null"}");

            // چاپ تمام سلول‌های ردیف
            Debug.WriteLine("----- Cells -----");

            foreach (DataGridViewCell cell in selectedRow.Cells)
            {

                string columnName = dgvPerson.Columns[cell.ColumnIndex].Name;
                object? value = cell.Value;

                Debug.WriteLine(
                    $"{columnName} = {value ?? "null"} | Type = {value?.GetType().Name ?? "null"}"
                );
            }


            if (selectedRow.DataBoundItem is GetPersonDto person)
            {
                MessageBox.Show("aaaaaaaaaaaaaa");
                int searchedPersonId = Convert.ToInt32(selectedRow.Cells[0].Value);

                var postUpdatedPersonDto = new GetPersonDto()
                {
                    Id = searchedPersonId,
                    FirstName = txtFName.Text,
                    LastName = txtLName.Text,
                };
                _personApplicationService.Update(postUpdatedPersonDto);
            }

            dgvPerson.DataSource = _personApplicationService.GetAllPerson();

        }

        private void dgvPerson_SelectionChanged(object sender, EventArgs e)
        {
            HandleSelectedRows();
        }

        private void HandleSelectedRows()
        {
            int selectedCount = dgvPerson.SelectedRows.Count;

            if (selectedCount == 0)
            {
                // هیچ ردیفی انتخاب نشده است
                ClearTextBoxes();

                btnEdit.Enabled = false;
                btnDelete.Enabled = false;

                return;
            }

            if (selectedCount == 1)
            {
                // فقط یک ردیف انتخاب شده است
                ShowSelectedPerson();

                btnSave.Enabled = false;
                btnEdit.Enabled = false;
                btnClear.Enabled = true;
                btnDelete.Enabled = true;

                return;
            }

            // چند ردیف انتخاب شده است
            ClearTextBoxes();

            btnSave.Enabled = false;
            btnEdit.Enabled = false;
            btnClear.Enabled = false;
            btnDelete.Enabled = true;
        }

        private void ShowSelectedPerson()
        {
            DataGridViewRow selectedRow = dgvPerson.SelectedRows[0];

            if (selectedRow.IsNewRow)
                return;

            if (selectedRow.DataBoundItem is GetPersonDto person)
            {
                txtFName.Text = person.FirstName;
                txtLName.Text = person.LastName;
            }
        }

        private void ClearTextBoxes()
        {
            txtFName.Clear();
            txtLName.Clear();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            dgvPerson.ClearSelection();
            ClearTextBoxes();
        }

        private void txtFName_TextChanged(object sender, EventArgs e)
        {
            int selectedCount = dgvPerson.SelectedRows.Count;

            if (selectedCount == 1)
            {
                DataGridViewRow selectedRow = dgvPerson.SelectedRows[0];

                if (!selectedRow.IsNewRow && selectedRow.DataBoundItem is GetPersonDto person)
                {
                    if (txtFName.Text == person.FirstName && txtLName.Text == person.LastName)
                        btnEdit.Enabled = false;
                    else
                        btnEdit.Enabled = true;
                }
            }

            if (selectedCount == 0 &&
                !string.IsNullOrWhiteSpace(txtFName.Text) &&
                !string.IsNullOrWhiteSpace(txtLName.Text))

                btnSave.Enabled = true;
            else
                btnSave.Enabled = false;

            if (!string.IsNullOrWhiteSpace(txtFName.Text) ||
                !string.IsNullOrWhiteSpace(txtLName.Text))

                btnClear.Enabled = true;
            else
                btnClear.Enabled = false;
        }

        private void txtLName_TextChanged(object sender, EventArgs e)
        {
            int selectedCount = dgvPerson.SelectedRows.Count;

            if (selectedCount == 1)
            {
                DataGridViewRow selectedRow = dgvPerson.SelectedRows[0];

                if (!selectedRow.IsNewRow && selectedRow.DataBoundItem is GetPersonDto person)
                {
                    if (txtFName.Text == person.FirstName && txtLName.Text == person.LastName)
                        btnEdit.Enabled = false;
                    else
                        btnEdit.Enabled = true;
                }
            }

            if (selectedCount == 0 &&
                !string.IsNullOrWhiteSpace(txtFName.Text) &&
                !string.IsNullOrWhiteSpace(txtLName.Text))

                btnSave.Enabled = true;
            else
                btnSave.Enabled = false;

            if (!string.IsNullOrWhiteSpace(txtFName.Text) ||
                !string.IsNullOrWhiteSpace(txtLName.Text))

                btnClear.Enabled = true;
            else
                btnClear.Enabled = false;
        }
    }
}