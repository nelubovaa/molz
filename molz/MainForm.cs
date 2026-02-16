using molz.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace molz
{
    public partial class MainForm : Form

    {
        Model1 db = new Model1();
        public MainForm()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Пользователь user = db.Пользователь.Find(LoginTxt.Text);
            if (user != null)
            {
                if (user.Пароль == PswTxt.Text)
                {
                    if (user.Роль == 1)  //администратор системы
                    {
                        AdminF frm = new AdminF();
                        frm.ShowDialog();
                    }
                    if (user.Роль == 2) //обычный пользователь системы
                    {
                        UserF frm = new UserF();
                        frm.ShowDialog();
                    }
                }
            }
            MessageBox.Show("Вы ввели неверный логин или пароль. Пожалуйста проверьте ещё раз введенные данные");
        }

        private void ExitBtn_Click(object sender, EventArgs e)
        {
            // закрываем начальную форму и заканчиваем работу программы
            this.Close();
        }
    }
}
