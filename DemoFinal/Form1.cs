using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using Mysqlx.Crud;

namespace DemoFinal
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            LoadTable();
        }
        private void LoadTable()
        {
            using (MySqlConnection connection = new MySqlConnection(Config.ConnectionString)) 
            {
                try
                {
                    connection.Open();
                    MessageBox.Show("Подключение успешно!");
                    string query = "SELECT * FROM orders";
                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(query, connection))
                    {
                        DataTable database = new DataTable();
                        adapter.Fill(database);
                        dataGridView.DataSource = database;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Подключение не удалось!" + ex.Message);
                }
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            if (dataGridView.SelectedRows.Count > 0)
            {
                var selectRow = dataGridView.SelectedRows[0];
                int orderId = Convert.ToInt32(selectRow.Cells["order_id"].Value);
                using (MySqlConnection connection = new MySqlConnection(Config.ConnectionString))
                {
                    connection.Open();
                    string query = "DELETE FROM orders WHERE order_id = @orderId";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@orderId", orderId);
                        command.ExecuteNonQuery();
                    }
                }
            }
            else
            {
                MessageBox.Show("dadad");
            }
        }

        private void dataGridView_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                int orderId = Convert.ToInt32(dataGridView.Rows[e.RowIndex].Cells["order_id"].Value);

            }
        }
    }
}
