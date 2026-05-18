using curs.ModelsDB;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace curs.ModelsDB_DTO
{
    public partial class FnCheckMenuCompleteness    //
    {
        [Column("meal_type_ID")]
        public int MealTypeId { get; set; }

        [Column("Отсутствующий_прием_пищи")]
        public string TypeName { get; set; } = null!;

        [Column("Порядок_подачи")]
        public int? ServingOrder { get; set; }

        public virtual ICollection<Menu> Menus { get; set; } = new List<Menu>();
    }

    public partial class FnWeeklyShoppingList
    {
        [Column("Продукт")]
        public string ProductName { get; set; } = null!;

        [Column("Общее_количество")]
        public decimal Quantity { get; set; }

        [Column("Ед_измерения")]
        public string? Unit { get; set; }
    }

    public partial class FnGetConsecutiveServingDays    //
    {
        [Column("dish_ID")]
        public int DishId { get; set; }

        [Column("Блюдо")]
        public string DishName { get; set; } = null!;

        [Column("Начало_серии")]
        public DateOnly StartDate { get; set; }

        [Column("Конец_серии")]
        public DateOnly EndDate { get; set; }

        [Column("Дней_подряд")]
        public int DayCount { get; set; }
    }

    public partial class FnSortDailyMenuSummaryAscending    //
    {
        [Column("Дата")]
        public DateOnly Дата { get; set; }

        [Column("Завтрак")]
        public string? Завтрак { get; set; }

        [Column("Обед")]
        public string? Обед { get; set; }

        [Column("Полдник")]
        public string? Полдник { get; set; }
    }

    public partial class FnSortDailyMenuSummaryDecreasing   //
    {
        [Column("Дата")]
        public DateOnly Дата { get; set; }

        [Column("Завтрак")]
        public string? Завтрак { get; set; }

        [Column("Обед")]
        public string? Обед { get; set; }

        [Column("Полдник")]
        public string? Полдник { get; set; }
    }

    public partial class FnGetvDMSByDateRange   //
    {
        [Column("Дата")]
        public DateOnly Дата { get; set; }

        [Column("Завтрак")]
        public string? Завтрак { get; set; }

        [Column("Обед")]
        public string? Обед { get; set; }

        [Column("Полдник")]
        public string? Полдник { get; set; }
    }

    public partial class FnFilterMenu
    {
        [Column("menu_ID")]
        public int MenuId { get; set; }

        [Column("menu_date")]
        public DateOnly MenuDate { get; set; }

        [Column("meal_type_ID")]
        public int MealTypeId { get; set; }

        [Column("dish_ID")]
        public int DishId { get; set; }
    }

    public partial class FnFilterDishes
    {
        [Column("dish_ID")]
        public int DishId { get; set; }

        [Column("dish_name")]
        public string DishName { get; set; } = null!;

        [Column("category_ID")]
        public int CategoryId { get; set; }

        [Column("recipe")]
        public string? Recipe { get; set; }
    }
}
