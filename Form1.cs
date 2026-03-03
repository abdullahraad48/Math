using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace Math
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        int Num1, Num2 = 0;
        int Answ = 0;
        int Right = 0;
        int Wrong = 0;
        int Ques = 0;
        string Oper;
        private void btnRest_Click(object sender, EventArgs e)
        {
            Restart();
        }
        private void Restart()
        {
             Right = 0;
             Wrong = 0;
             Ques = 0;

            lbNum1.Text = "?";
            lbNum2.Text = "?";
            lbAnswer.Text = "?";
            lbOper.Text = "_";

            btnAns1.Text = "0";
            btnAns2.Text = "0";
            btnAns3.Text = "0";

            lbRight.Text = "0";
            lbWrong.Text = "0";

            btnSum.Enabled = true;
            btnSub.Enabled = true;
            btnMulti.Enabled = true;
            btndivi.Enabled = true;

            btnAns1.Enabled = false;
            btnAns2.Enabled = false;
            btnAns3.Enabled = false;

            btnStart.Enabled = true;

            btnCheck.Enabled = false;

            txtNumQuestion.Text = "0";

        }
        private void btnOper_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            lbOper.Text = btn.Text;

            Oper = lbOper.Text;
        }
        private void CheckAnswer()
        {
            switch(Oper)
            {
                case "+" :
                    Answ = Num1 + Num2;
                    break;
                case "-":
                    Answ = Num1 - Num2;
                    break;
                case "×":
                    Answ = Num1 * Num2;
                    break;
                case "÷":
                    Answ = Num1 / Num2;
                    break;
            }

            
        }
        private void Putanswerinoptions(int R)
        {
            if(R == 1)
            {
                btnAns1.Text = Answ.ToString();
            }
            else if(R == 2)
            {
                btnAns2.Text = Answ.ToString();
            }
            else
            {
                btnAns3.Text = Answ.ToString();
            }

        }
        private void RandomNumber()
        {
            Random randnum = new Random();

            lbNum1.Text = randnum.Next(1, 50).ToString();
            lbNum2.Text = randnum.Next(1, 50).ToString();

            Num1 = Convert.ToInt32(lbNum1.Text);
            Num2 = Convert.ToInt32(lbNum2.Text);

            

            if (lbOper.Text == "*")
            {
                btnAns1.Text = randnum.Next(1, 3000).ToString();
                btnAns2.Text = randnum.Next(1, 3000).ToString();
                btnAns3.Text = randnum.Next(1, 3000).ToString();
            }
            else
            {
                btnAns1.Text = randnum.Next(1, 200).ToString();
                btnAns2.Text = randnum.Next(1, 200).ToString();
                btnAns3.Text = randnum.Next(1, 200).ToString();
            }

            CheckAnswer();
            int R = randnum.Next(1, 4);
            Putanswerinoptions(R);
        }

        private void btnAns1_Click(object sender, EventArgs e)
        {
            Button btnAnsw = sender as Button;

            btnCheck.Enabled = true;
            lbAnswer.Text = btnAnsw.Text;


            
        }
        private string Winnerorloser()
        {
            string R = "";
            if(Right > Wrong)
            {
                R = "Winner";
            }
            else if(Right < Wrong)
            {
                R = "Loss";
            }
            else
            {
                R = "Draw";
            }
            return R;
        }
        private void Result()
        {
            Ques++;
            if (lbAnswer.Text == Answ.ToString())
            {
                Right++;
                lbRight.Text = Right.ToString();
            }
            else
            {
                Wrong++;
                lbWrong.Text = Wrong.ToString();
            }

            NumberClick();

        }
        private void NumberClick()
        {
            if (txtNumQuestion.Text == Ques.ToString())
            {
                string Result = Winnerorloser();
                MessageBox.Show("Right = " + Right.ToString() + "\nWrong = " + Wrong.ToString() + "\n\nResult = " + Result, "Game Over", MessageBoxButtons.OK);
                Restart();
                return;
            }
            
        }
        private void btnCheck_Click(object sender, EventArgs e)
        {
            btnCheck.Enabled = false;

            Result();
            if(txtNumQuestion.Text == Ques.ToString())
            {
                return;
            }
            RandomNumber();

            lbAnswer.Text = "?";
        }

        private void txtNumQuestion_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtNumQuestion.Text, out _))
                {
                    txtNumQuestion.Text = ""; 
                }
            }
            catch
            {
                MessageBox.Show("Only numbers must be entered ", "Error", MessageBoxButtons.OK);
            }
        }

        private void btnStart_Click(object sender, EventArgs e)
        {

            if (lbOper.Text == "_" || txtNumQuestion.Text == "0" || txtNumQuestion.Text == "")
            {
                return;
            }

            btnAns1.Enabled = true;
            btnAns2.Enabled = true;
            btnAns3.Enabled = true;


            btnSum.Enabled = false;
            btnSub.Enabled = false;
            btnMulti.Enabled = false;
            btndivi.Enabled = false;

            btnStart.Enabled = false;

            
            RandomNumber();
        }
    }
}
