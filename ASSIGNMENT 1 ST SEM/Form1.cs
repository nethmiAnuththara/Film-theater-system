using System.Windows.Forms;

namespace ASSIGNMENT_1_ST_SEM
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int price = 0;

            //TICKETS

            if (tickets.SelectedItem.ToString() == "Standard Tickets")
            {
                price = 200 * Convert.ToInt16(textBox1.Text);
            }
            if (tickets.SelectedItem.ToString() == "VIP")
            {
                price = 1000 * Convert.ToInt16(textBox1.Text);
            }
            if (tickets.SelectedItem.ToString() == "3D Tickets")
            {
                price = 1500 * Convert.ToInt16(textBox1.Text);
            }
            if (tickets.SelectedItem.ToString() == "Student  Tickets")
            {
                price = 100 * Convert.ToInt16(textBox1.Text);
            }
            if (tickets.SelectedItem.ToString() == "Boking Tickets")
            {
                price = 700 * Convert.ToInt16(textBox1.Text);
            }
            if (tickets.SelectedItem.ToString() == "Family Tickets")
            {
                price = 300 * Convert.ToInt16(textBox1.Text);
            }

            //FOODS


            if (checkedListBox1.GetItemChecked(0))
            { price = price + 100; }

            if (checkedListBox1.GetItemChecked(1))
            { price = price + 200; }

            if (checkedListBox1.GetItemChecked(2))
            { price = price + 300; }

            if (checkedListBox1.GetItemChecked(3))
            { price = price + 400; }

            //BEVERAGES


            if (radioButton1.Checked)
            { price = price + 100; }

            if (radioButton2.Checked)
            { price = price + 200; }

            if (radioButton3.Checked)
            { price = price + 300; }

            if (radioButton4.Checked)
            { price = price + 300; }

            if (radioButton5.Checked)
            { price = price + 400; }

            //TOTAL

            billValue.Text = Convert.ToString(price);

        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("COME IN");
        }

        private void radioButton1_Click(object sender, EventArgs e)
        {

        }

        private void radioButton2_Click(object sender, EventArgs e)
        {

        }
    }
}
