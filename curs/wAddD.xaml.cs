using curs.ModelsDB;
using DocumentFormat.OpenXml.Bibliography;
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
    /// Логика взаимодействия для wAddD.xaml
    /// </summary>
    public partial class wAddD : Window
    {
        KindergartenMenuContext _db = new();
        Dish _dish = new();

        public wAddD()
        {
            InitializeComponent();
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            StringBuilder errors = new();
            if (tbName.Text.IsNullOrEmpty()) errors.AppendLine("Введите название блюда");
            if (cbCategory.SelectedItem == null) errors.AppendLine("Выберите категорию");
            if (cbRecipe.SelectedItem == null) errors.AppendLine("Выберите рецепт");

            if (errors.Length > 0)
            {
                MessageBox.Show(errors.ToString());
                return;
            }

            try
            {
                _db.Dishes.Add(_dish);
                _db.SaveChanges();
                this.Close();
            }
            catch (Exception ex)
            {
                _db.Dishes.Remove(_dish);
                MessageBox.Show(ex.ToString());
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            _dish = new();
            this.DataContext = _dish;
            _db.Dishes.Load();
            cbCategory.ItemsSource = _db.DishCategoriesDicts.ToList();
            cbCategory.DisplayMemberPath = "CategoryName";
            cbRecipe.ItemsSource = _db.Dishes.ToList();
            cbRecipe.DisplayMemberPath = "Recipe";
        }
    }
}
