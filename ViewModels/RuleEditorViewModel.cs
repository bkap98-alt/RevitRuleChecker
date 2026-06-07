using Autodesk.Revit.UI;
using RevitRuleChecker.Models;
using RevitRuleChecker.Services;
//using RevitRuleChecker.Views;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;

namespace RevitRuleChecker.ViewModels
{
    public class RuleEditorViewModel : BaseViewModel
    {
        private readonly UIApplication _uiApp;
        private readonly IRuleStorageService _storageService;
        private readonly RuleEngine _ruleEngine;

        private ObservableCollection<CheckRule> _rules;
        private CheckRule _selectedRule;
        private string _statusMessage;

        public ObservableCollection<CheckRule> Rules
        {
            get => _rules;
            set => SetProperty(ref _rules, value);
        }

        public CheckRule SelectedRule
        {
            get => _selectedRule;
            set => SetProperty(ref _selectedRule, value);
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        public ObservableCollection<SeverityLevel> SeverityLevels { get; } = new()
        {
            SeverityLevel.Info,
            SeverityLevel.Warning,
            SeverityLevel.Error
        };

        public ICommand NewRuleCommand { get; }
        public ICommand SaveRuleCommand { get; }
        public ICommand LoadRulesCommand { get; }
        public ICommand RunCheckCommand { get; }
        public ICommand ViewResultsCommand { get; }

        public RuleEditorViewModel(UIApplication uiApp)
        {
            _uiApp = uiApp;
            _storageService = new RuleStorageService();
            _ruleEngine = new RuleEngine(_uiApp.ActiveUIDocument.Document);

            NewRuleCommand = new RelayCommand(NewRule);
            SaveRuleCommand = new RelayCommand(SaveRule);
            LoadRulesCommand = new RelayCommand(LoadRules);
            RunCheckCommand = new RelayCommand(RunCheck);
            ViewResultsCommand = new RelayCommand(ViewResults, () => _lastResult != null);

            LoadRules();
        }

        private CheckResult _lastResult;

        private void NewRule()
        {
            var newRule = new CheckRule
            {
                Name = "Новое правило",
                TargetCategories = new System.Collections.Generic.List<BuiltInCategory>(),
                Conditions = new System.Collections.Generic.List<Condition>()
            };
            Rules.Add(newRule);
            SelectedRule = newRule;
        }

        private void SaveRule()
        {
            if (SelectedRule != null)
            {
                _storageService.SaveRules(Rules.ToList());
                StatusMessage = "Правила сохранены";
            }
        }

        private void LoadRules()
        {
            var rules = _storageService.LoadRules();
            Rules = new ObservableCollection<CheckRule>(rules);
            StatusMessage = $"Загружено {Rules.Count} правил";
        }

        private void RunCheck()
        {
            if (SelectedRule == null)
            {
                StatusMessage = "Выберите правило для проверки";
                return;
            }

            try
            {
                _lastResult = _ruleEngine.ExecuteRule(SelectedRule);
                StatusMessage = $"Проверка завершена. Ошибок: {_lastResult.FailedCount}";
                ((RelayCommand)ViewResultsCommand).RaiseCanExecuteChanged();
            }
            catch (Exception ex)
            {
                StatusMessage = $"Ошибка проверки: {ex.Message}";
            }
        }

        private void ViewResults()
        {
            var resultsVm = new ResultsViewModel(_uiApp, _lastResult);
            var window = new ResultsWindow
            {
                DataContext = resultsVm,
                Owner = Application.Current.Windows.OfType<Window>().FirstOrDefault(w => w.IsActive)
            };
            window.ShowDialog();
        }
    }

    public class RelayCommand : ICommand
    {
        private readonly Action _execute;
        private readonly Func<bool> _canExecute;

        public RelayCommand(Action execute, Func<bool> canExecute = null)
        {
            _execute = execute;
            _canExecute = canExecute;
        }

        public bool CanExecute(object parameter) => _canExecute == null || _canExecute();
        public void Execute(object parameter) => _execute();
        public event EventHandler CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

        public void RaiseCanExecuteChanged() => CommandManager.InvalidateRequerySuggested();
    }
}