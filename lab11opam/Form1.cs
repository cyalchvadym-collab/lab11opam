using System;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace lab11opam
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        
        private void buttonRun_Click(object sender, EventArgs e)
        {
           
            if (listBoxStrings.SelectedIndex == -1)
            {
                labelResult.Text = "Помилка: виберіть рядок зі списку!";
                labelResult.ForeColor = System.Drawing.Color.Red;
                return;
            }

            
            string text = listBoxStrings.SelectedItem.ToString();

           
            if (!int.TryParse(textBoxI.Text, out int i) || !int.TryParse(textBoxJ.Text, out int j))
            {
                labelResult.Text = "Помилка: введіть числа в поля i та j!";
                labelResult.ForeColor = System.Drawing.Color.Red;
                return;
            }

          
            if (i < 1 || j < 1 || i > text.Length || j > text.Length)
            {
                labelResult.Text = $"Помилка: індекси мають бути від 1 до {text.Length}";
                labelResult.ForeColor = System.Drawing.Color.Red;
                return;
            }

           
            int indexI = i - 1;
            int indexJ = j - 1;

            
            if (text[indexI] == ' ' || text[indexJ] == ' ')
            {
                labelResult.Text = "Помилка: індекси не повинні вказувати на пробіли!";
                labelResult.ForeColor = System.Drawing.Color.Red;
                return;
            }

            
            char[] chars = text.ToCharArray();
            char temp = chars[indexI];
            chars[indexI] = chars[indexJ];
            chars[indexJ] = temp;

            string result = new string(chars);

            
            labelResult.Text = $"Результат: {result}";
            labelResult.ForeColor = System.Drawing.Color.Green;
        }
    }
}