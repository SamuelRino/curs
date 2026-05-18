using curs.ModelsDB;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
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

namespace curs
{
    /// <summary>
    /// Логика взаимодействия для wAddI.xaml
    /// </summary>
    public partial class wAddI : Window
    {
        KindergartenMenuContext _db = new();
        DishIngredient _ingredient = new();

        public wAddI()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            _ingredient = new();
            this.DataContext = _ingredient;
            _db.DishIngredients.Load();
            btnUp.Visibility = Visibility.Hidden;
            btnDown.Visibility = Visibility.Hidden;
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            StringBuilder errors = new();
            if (tbName.Text.IsNullOrEmpty()) errors.AppendLine("Введите название ингредиента");
            if (cbNote.SelectedItem == null) errors.AppendLine("Выберите ед. измерения");

            if (errors.Length > 0)
            {
                MessageBox.Show(errors.ToString());
                return;
            }

            try
            {
                _db.DishIngredients.Add(_ingredient);
                _db.SaveChanges();
                this.Close();
            }
            catch (Exception ex)
            {
                _db.DishIngredients.Remove(_ingredient);
                MessageBox.Show(ex.ToString());
            }
        }

        private void Up_Click(object sender, RoutedEventArgs e)
        {
            if (Int32.TryParse(tbUnit.Text, out int digit) && digit < 5)
            {
                digit++;
                tbUnit.Text = digit.ToString();
                _ingredient.Unit = digit;
            }
        }

        private void Down_Click(object sender, RoutedEventArgs e)
        {
            if (Int32.TryParse(tbUnit.Text, out int digit) && digit > 1)
            {
                digit--;
                tbUnit.Text = digit.ToString();
                _ingredient.Unit = digit;
            }
        }

        private void cbNote_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            switch (cbNote.SelectedIndex)
            {
                case 0:
                    _ingredient.Note = "Килограммы";
                    tbUnit.Text = "1";
                    _ingredient.Unit = 1;
                    break;
                case 1:
                    _ingredient.Note = "Литры";
                    tbUnit.Text = "1";
                    _ingredient.Unit = 1;
                    break;

                case 2:
                    _ingredient.Note = "Штуки";
                    tbUnit.Text = "1";
                    _ingredient.Unit = 1;
                    break;
            }
            btnDown.Visibility = Visibility.Visible;
            btnUp.Visibility = Visibility.Visible;
        }
    }
}
