using curs.ModelsDB;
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

namespace curs
{
    /// <summary>
    /// Логика взаимодействия для wAddRC.xaml
    /// </summary>
    public partial class wAddRC : Window
    {
        KindergartenMenuContext _db = new();
        DishIngredient _ingredient = new();
        Dictionary<DishIngredient, double> _ingredientL = new();

        public wAddRC()
        {
            InitializeComponent();
        }

        private void cb_Click(object sender, RoutedEventArgs e)
        {
            CheckBox cb = (CheckBox)sender;
            var ingr = cb.DataContext as DishIngredient;
            var row = ItemsControl.ContainerFromElement(listView, cb) as ListViewItem;
            var tb = FindVisualChild<TextBox>(row);

            if (cb.IsChecked == true)
            {
                _ingredientL.Add(ingr, 0.0);

                tb.Visibility = Visibility.Visible;
            }
            else
            {
                _ingredientL.Remove(ingr);

                tb.Visibility =Visibility.Hidden;
            }
        }

        public static T FindVisualChild<T>(DependencyObject obj) where T : DependencyObject
        {
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(obj); i++)
            {
                DependencyObject child = VisualTreeHelper.GetChild(obj, i);
                if (child != null && child is T t)  return t;

                T childOfChild = FindVisualChild<T>(child);
                if (childOfChild != null) return childOfChild;
            }
            return null;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            LoadDBInListView();
        }

        void LoadDBInListView()
        {
            var dishes = _db.Dishes.AsNoTracking().ToList();

            dishes.Insert(0, new Dish
            {
                DishId = -1,
                DishName = "— Добавить блюдо —",
                CategoryId = -1
            });
            cbDish.ItemsSource = dishes;
            cbDish.DisplayMemberPath = "DishName";

            int selectedIndex = listView.SelectedIndex;
            if (selectedIndex != -1)
            {
                if (selectedIndex >= listView.Items.Count) selectedIndex = listView.Items.Count - 1;
                listView.SelectedIndex = selectedIndex;
                listView.ScrollIntoView(listView.SelectedItem);
            }
            listView.ItemsSource = _db.DishIngredients.ToList();
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void btnEnter_Click(object sender, RoutedEventArgs e)
        {
            if (cbDish.SelectedItem !=  null)
            {
                int dishID = ((Dish)cbDish.SelectedItem).DishId;
                foreach (var i in _ingredientL)
                {
                    _db.RecipeComms.Add(new()
                    {
                        DishId = dishID,
                        IngredientId = i.Key.IngredientId,
                        Quantity = (Decimal)i.Value
                    });
                }
                this.Close();
                MessageBox.Show("Рецепт сохранен");
            }
        }

        private void tbCount_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            var tb = (TextBox)sender;
            var ingr = tb.DataContext as DishIngredient;
            if (e.Key == Key.Enter)
            {
                if (Double.TryParse(tb.Text, out double digit))
                {
                    _ingredientL[ingr] = digit;
                }
                else MessageBox.Show("Укажите удобоваримое количество");
            }
        }

        private void cbDish_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cbDish.SelectedIndex == 0)
            {
                wAddD f = new();
                f.Owner = this;
                f.ShowDialog();
                LoadDBInListView();
            }
        }

        private void btnAddIngredient_Click(object sender, RoutedEventArgs e)
        {
            wAddI f = new();
            f.Owner = this;
            f.ShowDialog();
            LoadDBInListView();
        }
    }
}
