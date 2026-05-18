using curs.ModelsDB;
using Microsoft.EntityFrameworkCore;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Drawing;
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
using ClosedXML.Excel;
using curs.ModelsDB_DTO;

namespace curs
{
    /// <summary>
    /// Логика взаимодействия для wIngredients.xaml
    /// </summary>
    public partial class wIngredients : Window
    {
        public wIngredients()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            LoadDBInListView();
        }

        void LoadDBInListView()
        {
            using (KindergartenMenuContext _db = new())
            {
                int selectedIndex = listView.SelectedIndex;
                listView.ItemsSource = _db.DishIngredients.ToList();
                if (selectedIndex != -1)
                {
                    if (selectedIndex >= listView.Items.Count) selectedIndex = listView.Items.Count - 1;
                    listView.SelectedIndex = selectedIndex;
                    listView.ScrollIntoView(listView.SelectedItem);
                }
                listView.Focus();
            }
        }

        bool OpenSelectTimeGapWindow()
        {
            wSelectTimeGap t = new();
            t.Owner = this;
            t.ShowDialog();
            if (LinkTimeforTFunc.isForth) return true;
            else return false;
        }

        private void SaveWeeklyShoppingList_Click(object sender, RoutedEventArgs e)
        {
            // №13
            OpenSelectTimeGapWindow();
            if (LinkTimeforTFunc.isForth && LinkTimeforTFunc.dateStart.HasValue && LinkTimeforTFunc.dateEnd.HasValue)
            {
                using (KindergartenMenuContext _db = new())
                {
                    try
                    {
                        var query = _db.DishIngredients.FromSqlInterpolated($"SELECT * FROM dbo.fn_WeeklyShoppingList({LinkTimeforTFunc.dateStart.Value}, {LinkTimeforTFunc.dateEnd.Value})").ToList();

                        var shoppingList = query.Select(x => new FnWeeklyShoppingList
                        {
                            ProductName = x.ProductName,
                            Quantity = 0, 
                            Unit = x.Note ?? string.Empty
                        }).ToList();

                        ShoppingListExporter.SaveShoppingListToExcel(shoppingList);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при формировании списка:\n{ex.Message}", "Ошибка БД", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            LinkTimeforTFunc.dateStart = null;
            LinkTimeforTFunc.dateEnd = null;
            LinkTimeforTFunc.isForth = false;
        }

        private void DeleteI_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show("Удалить запись?", "Удаление записи", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    ModelsDB.DishIngredient row = (ModelsDB.DishIngredient)listView.SelectedValue;
                    if (row != null)
                    {
                        using (KindergartenMenuContext _db = new())
                        {
                            _db.DishIngredients.Remove(row);
                            _db.SaveChanges();
                            LoadDBInListView();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            else listView.Focus();
        }

        private void AddI_Click(object sender, RoutedEventArgs e)
        {
            wAddI f = new();
            f.Owner = this;
            f.ShowDialog();
            LoadDBInListView();
        }

        private void OrphanedIngredients_Click(object sender, RoutedEventArgs e)
        {
            wViewOrphanedIngredients voi = new();
            voi.Owner = this;
            voi.ShowDialog();
        }
    }
}
