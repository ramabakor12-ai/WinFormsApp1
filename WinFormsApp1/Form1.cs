using static System.Net.Mime.MediaTypeNames;

namespace WinFormsApp1
{
    public partial class Calculator : Form
    {
        public Calculator()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            B1.Text = "0";
        }

        private void button13_Click(object sender, EventArgs e)
        {
            if (B1.Text == "0") { B1.Text = "1"; }
            else { B1.Text += "1"; }
        }

        private void button14_Click(object sender, EventArgs e)
        {
            if (B1.Text == "0") { B1.Text = "2"; }
            else { B1.Text += "2"; }
        }

        private void button15_Click(object sender, EventArgs e)
        {
            if (B1.Text == "0") { B1.Text = "3"; }
            else { B1.Text += "3"; }
        }

        private void button9_Click(object sender, EventArgs e)
        {
            if (B1.Text == "0") { B1.Text = "4"; }
            else { B1.Text += "4"; }
        }

        private void button10_Click(object sender, EventArgs e)
        {
            if (B1.Text == "0") { B1.Text = "5"; }
            else { B1.Text += "5"; }
        }

        private void button11_Click(object sender, EventArgs e)
        {
            if (B1.Text == "0") { B1.Text = "6"; }
            else { B1.Text += "6"; }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (B1.Text == "0") { B1.Text = "7"; }
            else { B1.Text += "7"; }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (B1.Text == "0") { B1.Text = "8"; }
            else { B1.Text += "8"; }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (B1.Text == "0") { B1.Text = "9"; }
            else { B1.Text += "9"; }
        }

        private void button18_Click(object sender, EventArgs e)
        {
            if (B1.Text == "0") { B1.Text = "0"; }
            else { B1.Text += "0"; }
        }

        private void button17_Click(object sender, EventArgs e)
        {
            if (B1.Text == "0") { B1.Text = "0."; }
            else { B1.Text += "."; }
        }
        double num1 = 0;
        double num2 = 0;
        //double result = 0;
        bool sum = false;
        bool sub = false;
        bool mul = false;
        bool div = false;

        private void button16_Click(object sender, EventArgs e)//الجمع
        {
            num1 = Convert.ToDouble(B1.Text);
            sum = true;
            B1.Text += "+";
        }
        private void button12_Click(object sender, EventArgs e)//الطرح
        {

            if (B1.Text == "0")
            {
                B1.Text = "-";
            }
            else if (B1.Text.EndsWith("+") || B1.Text.EndsWith("-") || B1.Text.EndsWith("*") || B1.Text.EndsWith("/"))
            {
                B1.Text += "-";
            }
            else
            {
                num1 = Convert.ToDouble(B1.Text);
                sub = true;
                B1.Text += "-";
            }
        }
        private void button8_Click(object sender, EventArgs e)//الضرب
        {
            num1 = Convert.ToDouble(B1.Text);
            mul = true;
            B1.Text += "*";
        }
        private void button1_Click(object sender, EventArgs e)//القسمة
        {
            num1 = Convert.ToDouble(B1.Text);
            div = true;
            B1.Text += "/";
        }

        private void button19_Click(object sender, EventArgs e)
        {
            string text = B1.Text;
            if (sum)
            {

                int position = text.IndexOf("+");
                string secondNum = text.Substring(position + 1);
                num2 = Convert.ToDouble(secondNum);
                double result = num1 + num2;
                B1.Text = result.ToString();
                sum = false;
            }
            else if (sub)
            {

                int position = text.LastIndexOf("-");
                string secondNum = text.Substring(position + 1);
                num2 = Convert.ToDouble(secondNum);
                double result = num1 - num2;
                B1.Text = result.ToString();
                sub = false;
            }
            else if (mul)
            {
                int position = text.IndexOf("*");
                string secondNum = text.Substring(position + 1);
                num2 = Convert.ToDouble(secondNum);
                double result = num1 * num2;
                B1.Text = result.ToString();
                mul = false;
            }
            else if (div)
            {
                int position = text.IndexOf("/");
                string secondNum = text.Substring(position + 1);
                num2 = Convert.ToDouble(secondNum);

                if (num2 == 0)
                {
                    MessageBox.Show("ERRORR!");
                    B1.Text = "0";
                }
                else
                {
                    double result = num1 / num2;
                    B1.Text = result.ToString();
                }
                div = false;
            }

        }

        private void button4_Click(object sender, EventArgs e)
        {

            if (B1.Text.Length > 1 && !(B1.Text.Length == 2 && B1.Text.StartsWith("-")))
            {
                // نأخذ النص كاملاً ما عدا آخر حرف
                B1.Text = B1.Text.Substring(0, B1.Text.Length - 1);
            }
            else
            {
                // إذا تبقى حرف واحد فقط  ومسحناه  
                B1.Text = "0";
            }
            if (!B1.Text.Contains("+")) sum = false;
            if (!B1.Text.Contains("*")) mul = false;
            if (!B1.Text.Contains("/")) div = false;
            if (B1.Text.IndexOf("-", 1) == -1) sub = false;
        }

        private void button3_Click(object sender, EventArgs e)//عملية %
        {
            double num = Convert.ToDouble(B1.Text);
            B1.Text = (num / 100).ToString();

        }

    }
}
