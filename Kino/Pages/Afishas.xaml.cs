using Kino.Classes;
using Kino.Elements;
using Kino.Models;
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
    /// Логика взаимодействия для Afishas.xaml
    /// </summary>
    public partial class Afishas : Page
    {
        public List<AfishaContext> afishas;
        public Afishas()
        {
            InitializeComponent();
            CreateUI();
        }
        public void CreateUI()
        {
            foreach (AfishaContext ticket in afishas)
            {
                view.Children.Add(new Afisha_Tab(ticket));
            }
        }


        private void ADDD(object sender, RoutedEventArgs e) =>
            MainWindow.init.OpenPage(new AddAf());

        private void Glavnaya_Click(object sender, RoutedEventArgs e) =>
            MainWindow.init.OpenPage(new Main());
    }
}
