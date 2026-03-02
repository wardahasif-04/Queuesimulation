using System;
using System.Windows.Forms;
namespace Queuesimulation
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            comboModel.SelectedIndex = 0;

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            double lambda, mu;

            if (!double.TryParse(txtLambda.Text, out lambda) ||
                !double.TryParse(txtMu.Text, out mu))
            {
                MessageBox.Show("Invalid Input");
                return;
            }

            if (lambda >= mu)
            {
                MessageBox.Show("System is Unstable (λ must be < μ)");
                return;
            }

            double rho = lambda / mu;
            double Wq = 0;
            double W = 0;
            double Lq = 0;

            string model = comboModel.SelectedItem.ToString();

            if (model == "M/M/1")
            {
                Wq = rho / (mu - lambda);
                W = 1 / (mu - lambda);
                Lq = lambda * Wq;
            }
            else if (model == "M/G/1")
            {
                double Es2 = 2 / (mu * mu);  // simplified assumption
                Wq = (lambda * Es2) / (2 * (1 - rho));
                W = Wq + (1 / mu);
                Lq = lambda * Wq;
            }
            else if (model == "G/G/1")
            {
                double Ca, Cs;

                if (!double.TryParse(txtCa.Text, out Ca) ||
                    !double.TryParse(txtCs.Text, out Cs))
                {
                    MessageBox.Show("Enter Ca and Cs");
                    return;
                }

                Wq = (rho / (1 - rho)) * ((Ca * Ca + Cs * Cs) / 2) * (1 / mu);
                W = Wq + (1 / mu);
                Lq = lambda * Wq;
            }

            lblRho.Text = rho.ToString("F4");
            lblWq.Text = Wq.ToString("F4");
            lblW.Text = W.ToString("F4");
            lblLq.Text = Lq.ToString("F4");
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void label13_Click(object sender, EventArgs e)
        {

        }

        private void lblRho_Click(object sender, EventArgs e)
        {

        }

        private void lblwq_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboModel_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
