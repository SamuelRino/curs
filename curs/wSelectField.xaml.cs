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
    /// Логика взаимодействия для wSelectField.xaml
    /// </summary>
    public partial class wSelectField : Window
    {
        public wSelectField()
        {
            InitializeComponent();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            LinkSelectedField.isForth = false;
            LinkSelectedField.filterValue = null;
            LinkSelectedField.columnName = null;
        }

        private void Enter_Click(object sender, RoutedEventArgs e)
        {
            if (cbFields.SelectedItem != null && !tbRes.Text.IsNullOrEmpty())
            {
                switch (cbFields.SelectedIndex)
                {
                    case 0:
                        LinkSelectedField.filterValue = null;
                        LinkSelectedField.columnName = null;
                        break;
                    case 1:
                        LinkSelectedField.columnName = "dish_name";
                        LinkSelectedField.filterValue = tbRes.Text;
                        break;
                    case 2:
                        LinkSelectedField.columnName = "category_ID";
                        switch (tbRes.Text)
                        {
                            case "Первое":
                                LinkSelectedField.filterValue = "1";
                                break;
                            case "Второе":
                                LinkSelectedField.filterValue = "2";
                                break;
                            case "Десерт":
                                LinkSelectedField.filterValue = "3";
                                break;
                            case "Напиток":
                                LinkSelectedField.filterValue = "4";
                                break;
                            default:
                                LinkSelectedField.filterValue = null;
                                LinkSelectedField.columnName = null;
                                break;
                        }
                        break;
                }
                LinkSelectedField.isForth = true;
                this.Close();
            }
            else
            {
                MessageBox.Show("Ошибка ввода!");
                return;
            }
        }
    }
}
