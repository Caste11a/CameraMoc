using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;

namespace MauiApp1
{
    public partial class MainPageViewModel: ObservableObject
    {
        [RelayCommand]
        private void IncrementCounter()
        {
            // ボタンがクリックされたときの処理
            Console.WriteLine("Button clicked!");
        }
    }
}
