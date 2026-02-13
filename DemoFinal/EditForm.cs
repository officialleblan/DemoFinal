using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DemoFinal
{
    public partial class EditForm : Form
    {
        private int orderId;
        public EditForm(int orderId)
        {
            InitializeComponent();
            this.orderId = orderId;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string employeeId = textBoxEmp.Text;
            string date = textBoxDate.Text;
            string amount = textBoxAmount.Text;
            string status = textBoxStatus.Text;
            string address = textBoxAddress.Text;
            using (MySqlConnection conn = new MySqlConnection(Config.ConnectionString))
            {
                try
                {
                    conn.Open();
                    string query = "UPDATE orders SET employee_id = @employeeId, order_date = @Date, total_amount = @amount, status = @status, delivery_address = @address WHERE order_id = @orderId";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        try
                        {
                            cmd.Parameters.AddWithValue("@orderId", orderId);
                            cmd.Parameters.AddWithValue("@employeeId", employeeId);
                            cmd.Parameters.AddWithValue("@Date", date);
                            cmd.Parameters.AddWithValue("@amount", amount);
                            cmd.Parameters.AddWithValue("@status", status);
                            cmd.Parameters.AddWithValue("@address", address);
                            cmd.ExecuteNonQuery();
                            MessageBox.Show("Обновление прошло успешно!");
                            this.Close();
                        }
                        catch(Exception ex)
                        {
                            MessageBox.Show("Обновление не удалось" + ex.Message);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Подключение не удалось!" + ex.Message);
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
            Form1 form = new Form1();
            form.ShowDialog();
        }
    }
}
