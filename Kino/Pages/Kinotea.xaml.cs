using Kino.Classes;
using Kino.Elements;
using MySqlX.XDevAPI.Relational;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Kino.Pages
{
    /// <summary>
    /// Логика взаимодействия для Kinotea.xaml
    /// </summary>
    public partial class Kinotea : Page
    {
        public List<KinoteatrContext> kinoteatrs;
        public Kinotea()
        {
            InitializeComponent();
            CreateUI();
        }
        public void CreateUI()
        {
            foreach (KinoteatrContext ticket in kinoteatrs)
            {
                view.Children.Add(new Kino_Tab(ticket));
            }
        }
        private void ADDD(object sender, RoutedEventArgs e)
        {

        }

        private void Glavnaya_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
