using curs.ModelsDB;
using Microsoft.EntityFrameworkCore;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace curs
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        int countClickOnSortByMealType = 0;
        List<VDailyMenuSummary> _reserveDMS;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void TabItem1_Loaded(object sender, RoutedEventArgs e)
        {
            LoadViewInListViewM();
        }

        private void TabItem2_Loaded(object sender, RoutedEventArgs e)
        {
            LoadDBInListViewD_RC();
        }

        void LoadViewInListViewM()
        {
            using (KindergartenMenuContext _db = new())
            {
                int selectedIndex = listViewM.SelectedIndex;
                _db.Menus.Load();
                _db.MealTypeDicts.Load();
                _db.Dishes.Load();
                listViewM.ItemsSource = _db.VDailyMenuSummaries.ToList();
                if (selectedIndex != -1)
                {
                    if (selectedIndex >= listViewM.Items.Count) selectedIndex = listViewM.Items.Count - 1;
                    listViewM.SelectedIndex = selectedIndex;
                    listViewM.ScrollIntoView(listViewM.SelectedItem);
                }
                listViewM.Focus();
                _reserveDMS = _db.VDailyMenuSummaries.ToList();
            }
        }

        void LoadDBInListViewD_RC()
        {
            using (KindergartenMenuContext _db = new())
            {
                int selectedIndexD = listViewD.SelectedIndex;
                int selectedIndexRC = listViewRC.SelectedIndex;
                _db.Menus.Load();
                _db.DishCategoriesDicts.Load();
                _db.DishIngredients.Load();
                listViewD.ItemsSource = _db.Dishes.ToList();
                if (selectedIndexD != -1)
                {
                    if (selectedIndexD >= listViewD.Items.Count) selectedIndexD = listViewD.Items.Count - 1;
                    listViewD.SelectedIndex = selectedIndexD;
                    listViewD.ScrollIntoView(listViewD.SelectedItem);
                }
                listViewRC.ItemsSource = _db.RecipeComms.ToList();
                if (selectedIndexRC != -1)
                {
                    if (selectedIndexRC >= listViewRC.Items.Count) selectedIndexRC = listViewRC.Items.Count - 1;
                    listViewRC.SelectedIndex = selectedIndexRC;
                    listViewRC.ScrollIntoView(listViewRC.SelectedItem);
                }
                listViewD.Focus();
            }
        }

        private void FindUnusedDishes_Click(object sender, RoutedEventArgs e)
        {
            // №4
            wViewUnusedDishes fud = new();
            fud.Owner = this;
            fud.ShowDialog();
        }

        private void CheckMenuCompleteness_Click(object sender, RoutedEventArgs e)
        {
            // №7
            OpenSelectTimeGapWindow();
            if (LinkTimeforTFunc.isForth)
            {
                wFnCheckMenuCompleteness fcmc = new();
                fcmc.Owner = this;
                fcmc.ShowDialog();
            }
            LinkTimeforTFunc.dateStart = null;
            LinkTimeforTFunc.dateEnd = null;
            LinkTimeforTFunc.isForth = false;
        }

        private void GetvDMSByDateRange_Click(object sender, RoutedEventArgs e)
        {
            // №11
            OpenSelectTimeGapWindow();
            if (LinkTimeforTFunc.isForth)
            {
                using (KindergartenMenuContext _db = new())
                {
                    listViewM.ItemsSource = _db.GetvDMSByDateRange((DateOnly)LinkTimeforTFunc.dateStart, (DateOnly)LinkTimeforTFunc.dateEnd).ToList();
                }
            }
            else listViewM.ItemsSource = _reserveDMS.ToList();
            LinkTimeforTFunc.dateStart = null;
            LinkTimeforTFunc.dateEnd = null;
            LinkTimeforTFunc.isForth = false;
        }

        private void SortvDMSByMealType_Click(object sender, RoutedEventArgs e)
        {
            // №12
            using (KindergartenMenuContext _db = new())
            {
                if (countClickOnSortByMealType == 0)
                {
                    //По возрастанию
                    listViewM.ItemsSource = _db.SortDailyMenuSummaryAscending().ToList();
                    countClickOnSortByMealType = 1;
                }
                else if (countClickOnSortByMealType == 1)
                {
                    //По убыванию
                    listViewM.ItemsSource = _db.SortDailyMenuSummaryDecreasing().ToList();
                    countClickOnSortByMealType = 2;
                }
                else
                {
                    //По умолчанию
                    listViewM.ItemsSource = _reserveDMS.ToList();
                    countClickOnSortByMealType = 0;
                }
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

        private void EditAddM_Click(object sender, RoutedEventArgs e)
        {
            wAdd f = new();
            f.Owner = this;
            f.ShowDialog();
            LoadViewInListViewM();
        }

        private void DeleteM_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show("Удалить запись?", "Удаление записи", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    ModelsDB.Menu row = (ModelsDB.Menu)listViewM.SelectedValue;
                    if (row != null)
                    {
                        using (KindergartenMenuContext _db = new())
                        {
                            _db.Menus.Remove(row);
                            _db.SaveChanges();
                            LoadViewInListViewM();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            else listViewM.Focus();
        }

        private void Window_Initialized(object sender, EventArgs e)
        {

        }

        private void CategoryPopularity_Click(object sender, RoutedEventArgs e)
        {
            // №1
            wViewCategoryPopularity cp = new();
            cp.Owner = this;
            cp.ShowDialog();
        }

        private void CategoryRotationCompliance_Click(object sender, RoutedEventArgs e)
        {
            // №2
            wViewCategoryRotationCompliance crc = new();
            crc.Owner = this;
            crc.ShowDialog();
        }

        private void DishServingDates_Click(object sender, RoutedEventArgs e)
        {
            // №6
            wViewDishServingDate dsd = new();
            dsd.Owner = this;
            dsd.ShowDialog();
        }

        private void GetConsecutiveServingDays_Click(object sender, RoutedEventArgs e)
        {
            // №10
            wFnGetConsecutiveServingDays fgcsd = new();
            fgcsd.Owner = this;
            fgcsd.ShowDialog();
        }

        private void CountDishServings_Click(object sender, RoutedEventArgs e)
        {
            // №14
            OpenSelectTimeGapWindow();
            if (LinkTimeforTFunc.isForth)
            {
                using(KindergartenMenuContext _db = new())
                {
                    if (listViewD.SelectedItem  != null) 
                    {
                        int res = _db.GetCountDishServings(((Dish)listViewD.SelectedItem).DishId, (DateOnly)LinkTimeforTFunc.dateStart, (DateOnly)LinkTimeforTFunc.dateEnd);
                        MessageBox.Show($"Блюдо {((Dish)listViewD.SelectedItem).DishName} подавалось {res} раз \nв диапазоне между {((DateOnly)LinkTimeforTFunc.dateStart).ToString()} и {((DateOnly)LinkTimeforTFunc.dateEnd).ToString()}.");
                    }
                }
            }
            LinkTimeforTFunc.dateStart = null;
            LinkTimeforTFunc.dateEnd = null;
            LinkTimeforTFunc.isForth = false;
        }

        private void EditAddD_Click(object sender, RoutedEventArgs e)
        {
            wAddD f = new();
            f.Owner = this;
            f.ShowDialog();
            LoadDBInListViewD_RC();
        }

        private void FilterD_Click(object sender, RoutedEventArgs e)
        {
            wSelectField sf = new();
            sf.Owner = this;
            sf.ShowDialog();
            if (LinkSelectedField.isForth)
            {
                using (KindergartenMenuContext _db = new())
                {
                    listViewD.ItemsSource = _db.Dishes.FromSqlInterpolated($"SELECT * FROM dbo.fn_FilterDishes({LinkSelectedField.columnName}, {LinkSelectedField.filterValue})").ToList();
                    //gvcCategoryInDish.DisplayMemberBinding = "";
                }
            }
        }

        private void DeleteD_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show("Удалить запись?", "Удаление записи", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    ModelsDB.Dish row = (ModelsDB.Dish)listViewD.SelectedValue;
                    if (row != null)
                    {
                        using (KindergartenMenuContext _db = new())
                        {
                            _db.Dishes.Remove(row);
                            _db.SaveChanges();
                            LoadViewInListViewM();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            else listViewD.Focus();
        }

        private void EditAddRC_Click(object sender, RoutedEventArgs e)
        {
            wAddRC f = new();
            f.Owner = this;
            f.ShowDialog();
            LoadDBInListViewD_RC();
        }

        private void DeleteRC_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show("Удалить запись?", "Удаление записи", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    ModelsDB.RecipeComm row = (ModelsDB.RecipeComm)listViewRC.SelectedValue;
                    if (row != null)
                    {
                        using (KindergartenMenuContext _db = new())
                        {
                            _db.RecipeComms.Remove(row);
                            _db.SaveChanges();
                            LoadViewInListViewM();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            else listViewRC.Focus();
        }

        private void OpenDI_Click(object sender, RoutedEventArgs e)
        {
            wIngredients i = new();
            i.Owner = this;
            i.ShowDialog();
        }

        private void listViewD_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }
    }
}