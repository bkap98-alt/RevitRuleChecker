using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using RevitRuleChecker.ViewModels;
using RevitRuleChecker.Views;


//using RevitRuleChecker.ViewModels;
//using RevitRuleChecker.Views;
using System;
using System.Windows;

namespace RevitRuleChecker
{
    [Transaction(TransactionMode.Manual)]
    [Regeneration(RegenerationOption.Manual)]
    public class Command : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            try
            {
                var viewModel = new RuleEditorViewModel(commandData.Application);
                var window = new RuleEditorWindow
                {
                    DataContext = viewModel,
                    Owner = GetRevitMainWindow(commandData.Application)
                };
                window.ShowDialog();

                return Result.Succeeded;
            }
            catch (Exception ex)
            {
                message = ex.Message;
                TaskDialog.Show("Ошибка", ex.Message);
                return Result.Failed;
            }
        }

        private Window GetRevitMainWindow(UIApplication uiApp)
        {
            return (Window)System.Windows.Interop.HwndSource.FromHwnd(uiApp.MainWindowHandle).RootVisual;
        }
    }
}