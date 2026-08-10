using System.Reflection;
using MauiApp1;

namespace MauiApp1
{
    public partial class MainPage : ContentPage
    {
        public MainPage(MainPageViewModel vm)
        {
            try
            {
                InitializeComponent();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error initializing MainPage: {ex.Message}");
            }

            BindingContext = vm;
        }
    }

}
