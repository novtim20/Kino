using Kino.Classes;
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
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Xml.Linq;

namespace Kino.Pages
{
    /// <summary>
    /// Логика взаимодействия для AddAf.xaml
    /// </summary>
    public partial class AddAf : Page
    {
        List<KinoteatrContext> AllKinoteatrs = KinoteatrContext.kinoteatrs();
        AfishaContext afisha;
        public AddAf(AfishaContext afisha = null)
        {
            InitializeComponent();
            foreach (var item in AllKinoteatrs)
            {
                kinoteatrs.Items.Add(item.name);
            }

            kinoteatrs.Items.Add("Выберите .....");

            if (afisha != null)
            {
                this.afisha = afisha;
                kinoteatrs.SelectedIndex = AllKinoteatrs.FindIndex(x => x.id == afisha.Id);
                film.Text = afisha.film;
                data.Text = afisha.tme.ToString("yyyy-MM-dd");
                time_film.Text = afisha.tme.ToString("HH:mm");
                price.Text = afisha.price.ToString();
                Add.Content = "Изменить";
            }
            else
            {
                kinoteatrs.SelectedIndex = kinoteatrs.Items.Count - 1;
            }
        }

        private void ADD(object sender, RoutedEventArgs e)
        {
            DateTime dataAfisha;
            TimeSpan timeAfisha;
            int Price = -1;

            if (film.Text == "")
            {
                MessageBox.Show("Укажите наименование");
                return;
            }
            if (kinoteatrs.SelectedIndex == kinoteatrs.Items.Count - 1)
            {
                MessageBox.Show("Выберите кинотеатр");
                return;
            }
            if (data.Text == "")
            {
                MessageBox.Show("Укажите дату");
                return;
            }
            if (time_film.Text == "" || TimeSpan.TryParse(time_film.Text, out timeAfisha) == false)
            {
                MessageBox.Show("Укажите время");
                return;
            }
            if (price.Text == "" || int.TryParse(price.Text, out Price) == false)
            {
                MessageBox.Show("Укажите стоимость");
                return;
            }

            DateTime.TryParse(data.Text, out dataAfisha);
            dataAfisha.Add(timeAfisha);

            if (afisha == null)
            {
                AfishaContext newAfisha = new AfishaContext(
                0,
                    AllKinoteatrs.Find(x => x.name == kinoteatrs.SelectedItem).id,
                    film.Text,
                    dataAfisha,
                    Price);
                newAfisha.Add();
                MessageBox.Show("Запись добавлена");
            }
            else
            {
                afisha = new AfishaContext(
                    afisha.Id,
                    AllKinoteatrs.Find(x => x.name == kinoteatrs.SelectedItem).id,
                film.Text,
                    dataAfisha,
                    Price);
                afisha.Update();
                MessageBox.Show("Запись обновлена");
            }
            MainWindow.init.OpenPage(new Pages.Afishas());
        }
    }
}

