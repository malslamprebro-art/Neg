using neg.Models;
using neg.Repositories;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace neg
{
    public partial class Form1 : Form
    {
        private static string _sqlConnection = @"Server=(localdb)\MSSQLLocalDB; Database=product; Integrated Security=true;";
        public Form1()
        {
            InitializeComponent();
            ReadProducts();
        }

        private void ReadProducts()
        {
            DataTable dataTable = new DataTable();
            dataTable.Columns.Add("ID");
            dataTable.Columns.Add("Name");
            dataTable.Columns.Add("Product");
            dataTable.Columns.Add("Quantity");
            dataTable.Columns.Add("Payment Method");
            dataTable.Columns.Add("Total Amount");


            var repo = new ProductsRepository();
            var products = repo.GetProducts();

            foreach (var product in products)
            {
                var row = dataTable.NewRow();
                row["ID"] = product.Id;
                row["Name"] = product.Name;
                row["Product"] = product.Product;
                row["Quantity"] = product.Quantity;
                row["Payment Method"] = product.PaymentMethod;
                row["Total Amount"] = product.TotalAmount;

                dataTable.Rows.Add(row);

            }
            dataGridView1.DataSource = dataTable;
        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            try
            {
                ProductModel model = new ProductModel();

                // Trim input to remove extra spaces
                model.Name = this.name.Text.Trim();
                model.Product = this.product.Text.Trim();

                // Quantity: safely parse
                if (!int.TryParse(this.quntity.Text.Trim(), out int qty))
                {
                    MessageBox.Show("Please enter a valid number for Quantity.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                model.Quantity = qty;

                // Payment Method
                model.PaymentMethod = this.payment_method.Text.Trim();

                // Total Amount: safely parse
                if (!decimal.TryParse(this.total_amount.Text.Trim(), out decimal total))
                {
                    MessageBox.Show("Please enter a valid number for Total Amount.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                model.TotalAmount = total;

                // Save to repository
                var repo = new ProductsRepository();
                repo.CreateProducts(model);

                // Optionally refresh products list if needed
                var products = repo.GetProducts();
                ReadProducts();

                // Close the form with OK
                this.DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void deletebutton_Click(object sender, EventArgs e)
        {
            var val = dataGridView1.SelectedRows[0].Cells[0].Value.ToString();
            if (val == null || val.Length == 0) return;

            int productId = int.Parse(val);

            //show config

            DialogResult dialogResult =
                MessageBox.Show("Are you sure you want to delete this user?",
                "Delete User", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (dialogResult == DialogResult.No) { return; }
            var repo = new ProductsRepository();
            repo.DeleteProduct(productId);

            //update the list inventories

            ReadProducts();
        }
    }
}
