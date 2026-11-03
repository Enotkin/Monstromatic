using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using System.Linq;
using Avalonia.VisualTree;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Threading;
using Monstromatic.ViewModels;

namespace Monstromatic.Views
{
    public partial class MonsterView : UserControl
    {
        public MonsterView()
        {
            InitializeComponent();
        }

        private void ChangeExpandState(object sender, RoutedEventArgs routedEventArgs)
        {
            var expanded = !ExpanderGrid.IsVisible;
            if (!expanded)
                ExpanderGrid.GetVisualDescendants().OfType<SkillLensPanel>().FirstOrDefault()?.ResetSelection();
            ExpanderGrid.IsVisible = expanded;
            if (CollapseChevron.RenderTransform is RotateTransform rotation)
                rotation.Angle = expanded ? 0 : 180;

            var label = expanded ? "Свернуть карточку монстра" : "Раскрыть карточку монстра";
            ToolTip.SetTip(HideButton, label);
            AutomationProperties.SetName(HideButton, label);
        }

        private void MonsterName_OnPointerPressed(object sender, PointerPressedEventArgs e)
        {
            var nameEditor = this.GetControl<TextBox>("MonsterNameEditor");
            if (e.ClickCount != 2 || nameEditor.IsVisible || DataContext is not MonsterViewModel viewModel)
            {
                return;
            }

            viewModel.BeginNameEditing();

            var nameText = this.GetControl<TextBlock>("MonsterNameText");
            nameText.IsVisible = false;
            nameEditor.IsVisible = true;

            e.Handled = true;

            Dispatcher.UIThread.Post(() =>
            {
                nameEditor.Focus();
                nameEditor.SelectAll();
            }, DispatcherPriority.Input);
        }

        private void MonsterNameEditor_OnKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                CommitNameEditing();
                e.Handled = true;
            }
            else if (e.Key == Key.Escape)
            {
                CancelNameEditing();
                e.Handled = true;
            }
        }

        private void MonsterNameEditor_OnLostFocus(object sender, RoutedEventArgs e)
        {
            if (this.GetControl<TextBox>("MonsterNameEditor").IsVisible)
            {
                CommitNameEditing();
            }
        }

        private void CommitNameEditing()
        {
            if (DataContext is MonsterViewModel viewModel)
            {
                viewModel.CommitNameEditing();
            }

            FinishNameEditing();
        }

        private void CancelNameEditing()
        {
            if (DataContext is MonsterViewModel viewModel)
            {
                viewModel.CancelNameEditing();
            }

            FinishNameEditing();
        }

        private void FinishNameEditing()
        {
            this.GetControl<TextBox>("MonsterNameEditor").IsVisible = false;
            this.GetControl<TextBlock>("MonsterNameText").IsVisible = true;
        }
    }
}
