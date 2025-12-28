using Microsoft.UI.Xaml.Controls;
using System;
using System.Threading.Tasks;
using ViVe_3.ViewModels;

namespace ViVe_3.Views
{
    public sealed partial class FeaturesPage : Page
    {
        public FeaturesViewModel ViewModel { get; }

        public FeaturesPage()
        {
            ViewModel = new FeaturesViewModel();
            this.InitializeComponent();
        }

        private async void ShowNotification(string title, string message)
        {
            if (this.XamlRoot == null) return;

            var dialog = new ContentDialog
            {
                Title = title,
                Content = message,
                CloseButtonText = "OK",
                XamlRoot = this.XamlRoot
            };

            try
            {
                await dialog.ShowAsync();
            }
            catch
            {
                // Handle potential concurrent dialog issues
            }
        }
    }
}
