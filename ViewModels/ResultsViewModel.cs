using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using RevitRuleChecker.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace RevitRuleChecker.ViewModels
{
    public class ResultsViewModel : BaseViewModel
    {
        private readonly UIApplication _uiApp;
        private CheckResult _currentResult;

        public CheckResult CurrentResult
        {
            get => _currentResult;
            set => SetProperty(ref _currentResult, value);
        }

        public ICommand SelectElementsCommand { get; }
        public ICommand ExportToExcelCommand { get; }

        public ResultsViewModel(UIApplication uiApp, CheckResult result)
        {
            _uiApp = uiApp;
            CurrentResult = result;

            SelectElementsCommand = new RelayCommand(SelectElements);
            ExportToExcelCommand = new RelayCommand(ExportToExcel);
        }

        private void SelectElements()
        {
            if (CurrentResult?.FailedElements == null || CurrentResult.FailedElements.Count == 0)
            {
                MessageBox.Show("Нет элементов для выделения", "Информация",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var elementIds = CurrentResult.FailedElements.Select(e => e.Id).ToList();
            _uiApp.ActiveUIDocument.Selection.SetElementIds(elementIds);
        }

        private void ExportToExcel()
        {
            // Упрощённый экспорт в CSV
            var dialog = new Microsoft.Win32.SaveFileDialog
            {
                Filter = "CSV files (*.csv)|*.csv",
                DefaultExt = ".csv",
                FileName = $"CheckResult_{DateTime.Now:yyyyMMdd_HHmmss}.csv"
            };

            if (dialog.ShowDialog() == true)
            {
                using var writer = new System.IO.StreamWriter(dialog.FileName, false, System.Text.Encoding.UTF8);
                writer.WriteLine("ID;Имя элемента;Категория;Ошибка");

                foreach (var element in CurrentResult.FailedElements)
                {
                    writer.WriteLine($"{element.Id.IntegerValue};{element.Name};{element.Category?.Name};{CurrentResult.Rule.ErrorMessage}");
                }

                MessageBox.Show($"Результаты экспортированы в {dialog.FileName}", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}