using System;
using System.Windows.Input;

namespace The_Mystery_Of_Abild.Commands;

public sealed class RelayCommand : ICommand
{
    private readonly Action _execution;
    private readonly Func<bool>? _canExecute;

    public RelayCommand(Action execution, Func<bool>? canExecute = null)
    {
        _execution = execution ?? throw new ArgumentNullException(nameof(execution));
        _canExecute = canExecute;
    }
    
    public bool CanExecute(object parameter) => _canExecute?.Invoke() ?? true;
    
    public void Execute(object? parameter) => _execution();
    
    public event EventHandler? canExecuteChanged;
    
    public void RaiseCanExecuteChanged() => canExecuteChanged?.Invoke(this, EventArgs.Empty);
}