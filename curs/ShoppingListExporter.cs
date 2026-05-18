using ClosedXML.Excel;
using curs.ModelsDB_DTO;
using Microsoft.Data.SqlClient;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using System.Windows;

public static class ShoppingListExporter
{
    public static void SaveShoppingListToExcel(List<FnWeeklyShoppingList> items)
    {
        if (items == null || items.Count == 0)
        {
            MessageBox.Show("Список покупок пуст.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        using var workbook = new XLWorkbook();
        var ws = workbook.Worksheets.Add("Список покупок");

        // 1. Заголовки
        ws.Cell(1, 1).Value = "Продукт";
        ws.Cell(1, 2).Value = "Кол-во";
        ws.Cell(1, 3).Value = "Ед. изм.";

        // 2. Стили шапки
        var header = ws.Range(1, 1, 1, 3);
        header.Style.Font.Bold = true;
        header.Style.Fill.BackgroundColor = XLColor.LightGreen;
        header.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

        // 3. Данные
        int row = 2;
        foreach (var item in items)
        {
            ws.Cell(row, 1).Value = item.ProductName;
            ws.Cell(row, 2).Value = item.Quantity;
            ws.Cell(row, 3).Value = item.Unit;
            row++;
        }

        // Авто-ширина колонок
        ws.Columns().AdjustToContents();

        // 4. Сохранение
        var dialog = new SaveFileDialog
        {
            Filter = "Excel файлы (*.xlsx)|*.xlsx",
            FileName = $"ShoppingList_{DateTime.Now:yyyyMMdd}.xlsx",
            DefaultExt = ".xlsx"
        };

        if (dialog.ShowDialog() == true)
        {
            try
            {
                workbook.SaveAs(dialog.FileName);
                MessageBox.Show("Файл успешно сохранён!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}