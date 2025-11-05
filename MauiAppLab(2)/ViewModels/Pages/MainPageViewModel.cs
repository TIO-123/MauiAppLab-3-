using System.Windows.Input;
using MauiAppLab_2_.Models;
using MauiAppLab_2_.ViewModels;

namespace MauiAppLab_2_.ViewModels.Pages
{
    public class MainPageViewModel : BaseViewModel
    {
        private MyModel _model;
        private string _message;
        private int _counter;

        public MyModel Model
        {
            get => _model;
            set => SetProperty(ref _model, value);
        }

        public string Message
        {
            get => _message;
            set => SetProperty(ref _message, value);
        }

        public ICommand TestCommand { get; set; }

        public MainPageViewModel()
        {
            Message = "Click me.";
            Model = new MyModel();
            TestCommand = new DelegateCommand(Count);
        }

        private void Count()
        {
            _counter++;
            Message = $"Clicked {_counter}";
        }
    }
}
