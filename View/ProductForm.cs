using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Service;

namespace View
{
    public partial class frmProduct : Form
    {
        private ProductApplicationService _productApplicationService;

        public frmProduct()
        {
            InitializeComponent();
            _productApplicationService = new ProductApplicationService();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            dgvProduct.DataSource = _productApplicationService.GetAllProduct();
            MessageBox.Show("done!");
        }

        private void ProductForm_Load(object sender, EventArgs e)
        {

        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            NavigationManager.Instance.Navigate<frmMain>();
        }
    }
}
