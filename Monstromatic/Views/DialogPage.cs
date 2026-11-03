using System;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Input;

namespace Monstromatic.Views;

/// <summary>Одна форма для самостоятельного диалога и перехода внутри уже открытых настроек.</summary>
public abstract class DialogPage<TResult> : UserControl
{
    private event Action<TResult>? Finished;

    protected void Finish(TResult result) => Finished?.Invoke(result);

    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.Key == Key.Escape)
        {
            e.Handled = true;
            Finish(default!);
            return;
        }

        base.OnKeyDown(e);
    }

    public async Task<TResult> ShowDialogAsync(Window owner, string title, double width, double height)
    {
        var header = new DialogHeader();
        DockPanel.SetDock(header, Dock.Top);
        var layout = new DockPanel { Children = { header, this } };
        var window = new Window
        {
            Title = title,
            Classes = { "dialog" },
            Content = layout,
            Width = width,
            Height = height + header.Height,
            MinWidth = 360,
            MinHeight = 230 + header.Height,
            ShowInTaskbar = false,
            WindowStartupLocation = WindowStartupLocation.CenterOwner
        };

        Finished += CloseDialog;
        try
        {
            return await window.ShowDialog<TResult>(owner);
        }
        finally
        {
            Finished -= CloseDialog;
        }

        void CloseDialog(TResult result) => window.Close(result);
    }

    public async Task<TResult> ShowInsideAsync(Window owner, Panel pages)
    {
        var previousPage = pages.Children[^1];
        var previousFocus = owner.FocusManager?.GetFocusedElement();
        var completion = new TaskCompletionSource<TResult>(TaskCreationOptions.RunContinuationsAsynchronously);
        Finished += Complete;
        owner.Closed += CancelOnClose;
        previousPage.IsVisible = false;
        pages.Children.Add(this);

        try
        {
            return await completion.Task;
        }
        finally
        {
            Finished -= Complete;
            owner.Closed -= CancelOnClose;
            pages.Children.Remove(this);
            previousPage.IsVisible = true;
            if (owner.IsVisible)
            {
                previousFocus?.Focus();
            }
        }

        void Complete(TResult result) => completion.TrySetResult(result);
        void CancelOnClose(object? sender, EventArgs e) => Complete(default!);
    }
}
