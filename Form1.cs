using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace пр11_1_кощеев
{
    public partial class student_work : Form
    {
        public student_work()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            student stud = new student();
            stud.name = textBox1.Text;
            stud.rost = (int)numericUpDown1.Value;
            double startves = (double)numericUpDown2.Value;
            stud.eda = (double)numericUpDown3.Value;
            stud.Setstartves(startves);
            string result =$"студент: {stud.name}\n" +
                $"рост: {stud.rost}см \n" +
                $"начальный вес: {stud.GetVes()}кг \n\n";
            stud.Seteat(stud.eda);
            result += $"после еды: {stud.GetVes():F1} кг \n";
            MessageBox.Show(result, "результат");
        }
    }
}
