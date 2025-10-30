using Kino.Classes;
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
    /// Логика взаимодействия для AddKino.xaml
    /// </summary>
    public partial class AddKino : Page
    {
        KinoteatrContext kinoteatr;
        public AddKino(KinoteatrContext kinoteatr = null)
        {
            InitializeComponent();
            if (kinoteatr != null)
            {
                this.kinoteatr = kinoteatr;
                name.Text = kinoteatr.name;
                countZal.Text = kinoteatr.kol_zal.ToString();
                count.Text = kinoteatr.kol_mest.ToString();
                Add.Content = "Изменить";
            }
        }

        private void ADD(object sender, RoutedEventArgs e)
        {
            int countZalInt = -1;
            int countInt = -1;

            if (name.Text == "")
            {
                MessageBox.Show("Укажите наименование");
                return;
            }
            if (countZal.Text == "" || int.TryParse(countZal.Text, out countZalInt) == false)
            {
                MessageBox.Show("Укажите количество залов");
                return;
            }
            if (count.Text == "" || int.TryParse(count.Text, out countInt) == false)
            {
                MessageBox.Show("Укажите количество мест");
                return;
            }

            if (this.kinoteatr == null)
            {
                KinoteatrContext newKinoteatr = new KinoteatrContext(
                    0,
                    name.Text,
                    countZalInt,
                    countInt);
                newKinoteatr.Add();
                MessageBox.Show("Запись добавлена");
            }
            else
            {
                kinoteatr = new KinoteatrContext(
                   kinoteatr.id,
                   name.Text,
                   countZalInt,
                   countInt);
                kinoteatr.Update();
                MessageBox.Show("Запись обновлена");
            }
            MainWindow.init.OpenPage(new Main());
        }
    }
}
