using Kino.Classes;
using Kino.Models;
using Kino.Pages;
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

namespace Kino.Elements
{
    /// <summary>
    /// Логика взаимодействия для Kino_Tab.xaml
    /// </summary>
    public partial class Kino_Tab : UserControl
    {
        KinoteatrContext Kinoteatr;
        Kinotea main;
        public Kino_Tab(KinoteatrContext kino)
        {
            InitializeComponent();
            lName.Content=kino.name;
            lZal.Content=kino.kol_zal.ToString();
            lMest.Content=kino.kol_mest.ToString();
            this.Kinoteatr = Kinoteatr;
            this.main = main;
        }

        private void DeleteDocument(object sender, RoutedEventArgs e)
        {
            Kinoteatr.Delete();
            main.view.Children.Remove(this);
        }

        private void EditDocument(object sender, RoutedEventArgs e) =>
            MainWindow.init.OpenPage(new AddKino(this.Kinoteatr));
    }
}
