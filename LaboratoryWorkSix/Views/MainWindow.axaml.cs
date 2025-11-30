using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Threading;
using LaboratoryWorkSix.ViewModels;

namespace LaboratoryWorkSix.Views;

public partial class MainWindow : Window
{
    private bool _isClosing = false;
    private bool _isClosed = false;

    public MainWindow()
    {
        InitializeComponent();
    }

    protected override void OnClosing(WindowClosingEventArgs e)
    {
        e.Cancel = true;
        if (_isClosing || DataContext is not MainWindowViewModel viewModel)
        {
            if (_isClosed)
            {
                e.Cancel = false;
            }

            return;
        }

        _isClosing = true;
        Task.Run(() =>
        {
            viewModel.CanselAll();
            _isClosed = true;
            Dispatcher.UIThread.Invoke(this.Close);
        });
    }
}