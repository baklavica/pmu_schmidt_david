using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// Potreban je NuGet paket: CommunityToolkit.Mvvm
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;


namespace LV9
{
    public partial class ViewModel_Toolkit : ObservableObject
    {

        [ObservableProperty] // rad s varijablama poljima
        private int _count;


        [RelayCommand] // rad s metodama
        private void IncrementCount()
        {
            Count++;
        }

        [RelayCommand]
        private void DecrementCount()
        {
            Count--;
        }

        public string ButtonText => $"Kliknuto: {Count} puta";


        partial void OnCountChanged(int value)
        {
            // Obavijesti UI da se i ButtonText promijenio (jer Toolkit to ne radi automatski za ovisne osobine)
            OnPropertyChanged(nameof(ButtonText));
        }
    }
}

