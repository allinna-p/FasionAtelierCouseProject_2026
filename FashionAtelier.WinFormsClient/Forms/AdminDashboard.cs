using System;
using System.Windows.Forms;

namespace FashionAtelier.WinFormsClient.Forms
{
    public partial class AdminDashboard : Form
    {
        private int adminId;

        public AdminDashboard()
        {
            InitializeComponent();
        }

        public AdminDashboard(int adminId)
        {
            InitializeComponent();
            this.adminId = adminId;
        }

        private void AdminDashboard_Load(object sender, EventArgs e)
        {
        }

        private void btnManageFabrics_Click(object sender, EventArgs e)
        {
            ManageFabricsForm manageFabricsForm = new ManageFabricsForm();
            manageFabricsForm.ShowDialog();
        }

        private void btnCreateOrder_Click(object sender, EventArgs e)
        {
            CreateOrderForm createOrderForm = new CreateOrderForm();
            createOrderForm.ShowDialog();
        }

        private void btnManageModels_Click(object sender, EventArgs e)
        {
            ManageModelsForm manageModelsForm = new ManageModelsForm();
            manageModelsForm.ShowDialog();
        }

        private void btnManageStock_Click(object sender, EventArgs e)
        {

            ManageStockForm manageStockForm = new ManageStockForm();
            manageStockForm.ShowDialog();
        }

        private void btnViewOrders_Click(object sender, EventArgs e)
        {
            ViewOrdersForm viewOrdersForm = new ViewOrdersForm();
            viewOrdersForm.ShowDialog();
        }

        private void btnAnalytics_Click(object sender, EventArgs e)
        {
            AnalyticsForm analyticsForm = new AnalyticsForm();
            analyticsForm.ShowDialog();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            LoginForm loginForm = new LoginForm();
            loginForm.Show();
            Close();
        }

       
    }
}