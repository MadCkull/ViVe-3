using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Linq;
using ViVe_3.ViewModels;

namespace ViVe_3
{
    public sealed partial class MainWindow : Window
    {
        public MainViewModel ViewModel { get; }

        public MainWindow()
        {
            this.InitializeComponent();
            ViewModel = new MainViewModel();

            // Navigate to the first page by default
            if (ViewModel.MenuItems.Count > 0)
            {
                NavView.SelectedItem = ViewModel.MenuItems[0];
                ContentFrame.Navigate(ViewModel.MenuItems[0].TargetPageType);
            }
        }

        private void NavView_SelectionChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
        {
            if (args.SelectedItem is NavItem item)
            {
                ContentFrame.Navigate(item.TargetPageType);
            }
        }
    }
}
