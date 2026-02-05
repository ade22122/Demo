using Demo3.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Demo3.Models;

namespace Demo3
{
    public partial class Window1 : Window
    {
        public Window1(string fio, string role)
        {
            InitializeComponent();

            fioBOX.Content = fio;
            roleBOX.Content = role;

            LoadTovars();
        }

        private void LoadTovars()
        {
            using (var db = new ApplicationContext())
            {
                TovarsList.ItemsSource = db.Tovar.ToList();
            }
        }
    }
}
