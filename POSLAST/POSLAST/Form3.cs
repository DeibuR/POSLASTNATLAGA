using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace POSLAST
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
            dataGridView1.ReadOnly = true;
            dataGridView1.DefaultCellStyle.SelectionBackColor = dataGridView1.DefaultCellStyle.BackColor;
            dataGridView1.DefaultCellStyle.SelectionForeColor = dataGridView1.DefaultCellStyle.ForeColor;
            ApplyHoverEffect(button1);
            ApplyHoverEffect(button2);
            ApplyHoverEffect(button3);
            ApplyHoverEffect(button4);
            ApplyHoverEffect(button5);
            ApplyHoverEffect(button6);
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            foreach (DataGridViewColumn col in dataGridView1.Columns)
            {
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
        }
            private void ApplyHoverEffect(Button btn)
        {
            btn.MouseEnter += (s, e) => { btn.BackColor = ColorTranslator.FromHtml("#005F02"); btn.ForeColor = Color.White; };
            btn.MouseLeave += (s, e) => { btn.BackColor = ColorTranslator.FromHtml("#F2E3BB"); btn.ForeColor = Color.Black; };
        }

        

        private void button1_Click(object sender, EventArgs e)
        {
            AddOrUpdateItem("Espresso", 100);

        }

        private void button4_Click(object sender, EventArgs e)
        {
            AddOrUpdateItem("Cappuccino", 120);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            AddOrUpdateItem("Americano", 110);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            AddOrUpdateItem("Mocha", 115);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            AddOrUpdateItem("Cold Brew", 100);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            AddOrUpdateItem("Macchiato", 134);
        }

        private void button7_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Clear();
            CalculateTotal();
        }
        private void CalculateTotal()
        {
            decimal grandTotal = 0;

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow) continue;

                int qty = 0;
                decimal price = 0;

                int.TryParse(row.Cells[1].Value?.ToString(), out qty);

                string priceText = row.Cells[2].Value?.ToString().Replace("₱", "");
                decimal.TryParse(priceText, out price);

                grandTotal += qty * price;
            }

            ttl.Text = "₱" + grandTotal.ToString("N2");
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton1.Checked == true)
            {
                radioButton1.ForeColor = ColorTranslator.FromHtml("#005F02");
            } 
            else
            {
                radioButton1.ForeColor = Color.White;
            }
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton2.Checked == true)
            {
                radioButton2.ForeColor = ColorTranslator.FromHtml("#005F02");
            }
            else
            {
                radioButton2.ForeColor = Color.White;
            }
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton3.Checked == true)
            {
                radioButton3.ForeColor = ColorTranslator.FromHtml("#005F02");
            }
            else
            {
                radioButton3.ForeColor = Color.White;
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void button8_Click(object sender, EventArgs e)
        {
            DialogResult  result =
            MessageBox.Show("Prooceed payment?", "Payment", MessageBoxButtons.YesNo,MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                MessageBox.Show("Payment Successful", "Payment", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Payment Cancelled", "Payment", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private void AddOrUpdateItem(string itemName, decimal price)
        {
            bool itemExists = false;

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow) continue;

                if (row.Cells[0].Value.ToString() == itemName)
                {
                    int currentQty = Convert.ToInt32(row.Cells[1].Value);
                    row.Cells[1].Value = currentQty + 1; // always +1
                    itemExists = true;
                    break;
                }
            }

            if (!itemExists)
            {
                dataGridView1.Rows.Add(itemName, 1, "₱" + price);
            }

            CalculateTotal();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
