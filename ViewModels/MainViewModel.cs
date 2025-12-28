using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.ObjectModel;

namespace ViVe_3.ViewModels
{
    public class NavItem
    {
        public string Content { get; set; }
        public Type TargetPageType { get; set; }

        public Symbol IconSymbol { get; set; } 

        public NavItem(string content, Type targetPageType, Symbol iconSymbol = Symbol.Document)
        {
            Content = content;
            TargetPageType = targetPageType;
            IconSymbol = iconSymbol;
        }
    }

    public partial class MainViewModel : ObservableObject
    {
        public MainViewModel()
        {
            // Initialization if needed
        }

        [ObservableProperty]
        private ObservableCollection<NavItem> _menuItems = new()
        {
            // Note: Views namespace and classes will be created in Views folder
            new NavItem("Dashboard", typeof(Views.DashboardPage), Symbol.Home),
            new NavItem("Features", typeof(Views.FeaturesPage), Symbol.List),
            new NavItem("Subscriptions", typeof(Views.SubscriptionsPage), Symbol.Library),
        };

        [ObservableProperty]
        private ObservableCollection<NavItem> _footerMenuItems = new()
        {
            new NavItem("Settings", typeof(Views.SettingsPage), Symbol.Setting)
        };
    }
}
