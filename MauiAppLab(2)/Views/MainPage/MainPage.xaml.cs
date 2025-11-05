using MauiAppLab_2_.ViewModels.Pages;  // ✅ using 永远放在 namespace 上面

namespace MauiAppLab_2_
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent(); // This must match the XAML class

            BindingContext = new MainPageViewModel(); // ✅ 现在能找到 ViewModel
        }
    }
}
