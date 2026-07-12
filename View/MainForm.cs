using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace View
{
    public partial class frmMain : Form
    {

        public frmMain()
        {
            InitializeComponent();
        }

        private void btnShowPersons_Click(object sender, EventArgs e)
        {
            NavigationManager.Instance.Navigate<frmPerson>();
        }

        private void btnShowProducts_Click(object sender, EventArgs e)
        {
            NavigationManager.Instance.Navigate<frmProduct>();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {

        }
    }

}
