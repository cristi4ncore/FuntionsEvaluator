using Evaluator.Core;

namespace Evaluator.UI.Windows
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btn1_Click(object sender, EventArgs e)
        {
            DisplayTex.Text += "1";
        }

        private void btn2_Click(object sender, EventArgs e)
        {
            DisplayTex.Text += "2";
        }

        private void btn3_Click(object sender, EventArgs e)
        {
            DisplayTex.Text += "3";
        }

        private void btn0_Click(object sender, EventArgs e)
        {
            DisplayTex.Text += "0";
        }

        private void btn4_Click(object sender, EventArgs e)
        {
            DisplayTex.Text += "4";
        }

        private void btn5_Click(object sender, EventArgs e)
        {
            DisplayTex.Text += "5";
        }

        private void btn6_Click(object sender, EventArgs e)
        {
            DisplayTex.Text += "6";
        }

        private void btn7_Click(object sender, EventArgs e)
        {
            DisplayTex.Text += "7";
        }

        private void btn8_Click(object sender, EventArgs e)
        {
            DisplayTex.Text += "8";
        }

        private void btn9_Click(object sender, EventArgs e)
        {
            DisplayTex.Text += "9";
        }

        private void btnDivide_Click(object sender, EventArgs e)
        {
            DisplayTex.Text += "/";
        }

        private void btnMultiply_Click(object sender, EventArgs e)
        {
            DisplayTex.Text += "*";
        }

        private void btnMinus_Click(object sender, EventArgs e)
        {
            DisplayTex.Text += "-";
        }

        private void btnPlus_Click(object sender, EventArgs e)
        {
            DisplayTex.Text += "+";
        }

        private void btnPow_Click(object sender, EventArgs e)
        {
            DisplayTex.Text += "^";
        }

        private void btnOpenParenthesis_Click(object sender, EventArgs e)
        {
            DisplayTex.Text += "(";
        }

        private void btnCloseParenthesis_Click(object sender, EventArgs e)
        {
            DisplayTex.Text += ")";
        }

        private void btnDot_Click(object sender, EventArgs e)
        {
            DisplayTex.Text += ".";
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            DisplayTex.Text = string.Empty;
        }

        private void btnDelet_Click(object sender, EventArgs e)
        {
            if (DisplayTex.Text.Length > 0)
            {
                DisplayTex.Text = DisplayTex.Text.Substring(0, DisplayTex.Text.Length - 1);
            }
        }

        private void btnResult_Click(object sender, EventArgs e)
        {
            DisplayTex.Text += $"={ExpressionEvaluator.Evaluate(DisplayTex.Text)}";
        }
    }
}
