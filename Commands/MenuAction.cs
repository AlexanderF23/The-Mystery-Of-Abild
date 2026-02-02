using System;
using System.Windows.Input;

namespace The_Mystery_Of_Abild.Commands;

public sealed class MenuAction
{
    public string Title { get; set; }
    public ICommand Command { get; }

    public MenuAction(string title, ICommand command)
    {
        Title = title;
        Command = command;
    }
}