using Kino.Classes;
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
using static Google.Protobuf.WellKnownTypes.Field.Types;

namespace Kino.Elements
{
    /// <summary>
    /// Логика взаимодействия для Afisha_Tab.xaml
    /// </summary>
    public partial class Afisha_Tab : UserControl
    {
        List<KinoteatrContext> AllKinoteatrs = KinoteatrContext.kinoteatrs();
        AfishaContext item;
        Afishas main;
        public Afisha_Tab(AfishaContext afisha)
        {
            InitializeComponent();
            lName.Content = afisha.nameA;
            lZal.Content = afisha.film;
            ldata.Content = afisha.tme.ToString("yyyy-MM-dd");
            lTime.Content = afisha.tme.ToString("HH:mm");
            lPrice.Content=afisha.price;

        }


       

        private void DeleteDocument(object sender, RoutedEventArgs e)
        {
            item.Delete();
            main.view.Children.Remove(this);
        }

        private void EditDocument(object sender, RoutedEventArgs e) =>
         MainWindow.init.OpenPage(new AddAf());
    }
}
