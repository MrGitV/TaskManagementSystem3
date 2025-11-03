using System;
using System.Windows.Input;

namespace TaskManagementWinUI.Infrastructure
{
    // A generic ICommand implementation for use in ViewModels.
    public partial class RelayCommand<T>(Action<T?> execute, Predicate<T?>? canExecute = null) : ICommand
    {
        private readonly Action<T?> _execute = execute ?? throw new ArgumentNullException(nameof(execute));
        private readonly Predicate<T?>? _canExecute = canExecute;

        public event EventHandler? CanExecuteChanged;

        // Determines if the command can be executed.
        public bool CanExecute(object? parameter)
        {
            return _canExecute == null || _canExecute((T?)parameter);
        }

        // Executes the command.
        public void Execute(object? parameter)
        {
            _execute((T?)parameter);
        }

        // Raises the CanExecuteChanged event.
        public void RaiseCanExecuteChanged()
        {
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    // A non-generic ICommand implementation for use in ViewModels.
    public partial class RelayCommand(Action<object?> execute, Predicate<object?>? canExecute = null) : ICommand
    {
        private readonly Action<object?> _execute = execute ?? throw new ArgumentNullException(nameof(execute));
        private readonly Predicate<object?>? _canExecute = canExecute;

        public event EventHandler? CanExecuteChanged;

        // Determines if the command can be executed.
        public bool CanExecute(object? parameter)
        {
            return _canExecute == null || _canExecute(parameter);
        }

        // Executes the command.
        public void Execute(object? parameter)
        {
            _execute(parameter);
        }

        // Raises the CanExecuteChanged event.
        public void RaiseCanExecuteChanged()
        {
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}