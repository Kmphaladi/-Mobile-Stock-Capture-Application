using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;
using MobileStockCaptureApplicationInventory;
namespace MobileStockCaptureApplication
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // Validating Mobile Code
            if (!int.TryParse(txtCode.Text, out int mobileCode))
            {
                //Displaying Error message if Mobile Code is not a valid integer
                lblOutput.Text = "Please enter a valid Mobile Code.";
                return;
            }
            // Validating Mobile Make
            string make = txtMake.Text?.Trim();
            if (string.IsNullOrWhiteSpace(make) || !make.All(char.IsLetter))
            {
                // Displaying Error message if Mobile Make is empty or contains non-letter characters
                lblOutput.Text = "Please enter a valid Mobile Make.";
                return;
            }

            // Validating Quantity
            if (!int.TryParse(txtQuantity.Text, out int quantity))
            {
                // Displaying Error message if Quantity is not a valid integer
                lblOutput.Text = "Please enter a valid Quantity.";
                return;
            }
            // Adding the record to Inventory and displaying appropriate message based on the result
            bool added = Inventory.Add(mobileCode, make, quantity);
            lblOutput.Text = added ? "Added to inventory" : "NOT Added TO Inventory";
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            // Validating Mobile Code
            if (!int.TryParse(txtCode.Text, out int mobileCode))
            {
                // Displaying Error message if Mobile Code is not a valid integer
                lblOutput.Text = "Please enter a valid Mobile Code.";
                return;
            }
            // Deleting the record from Inventory and displaying appropriate message based on the result
            bool deleted = Inventory.Delete(mobileCode);
            lblOutput.Text = deleted ? "Inventory Deleted" : "Inventory NOT Found";
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            // Validating Mobile Code
            if (!int.TryParse(txtCode.Text, out int mobileCode))
            {
                lblOutput.Text = "Please enter a valid Mobile Code.";
                return;
            }
            // Finding the record in Inventory and displaying appropriate message based on the result
            if (Inventory.Find(mobileCode, out string make, out int quantity))
            {
                // Displaying the found record details in the respective text boxes
                txtMake.Text = make;
                txtQuantity.Text = quantity.ToString();
                lblOutput.Text = "Inventory found";
            }
            // Displaying message if record is not found
            else
            {
                lblOutput.Text = "Inventory NOT Found";
            }
        }
    }
}
