using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;
using System.Linq;
using System.Collections.Generic;
using System;
using System.Threading.Tasks;
using ViVe_3.Services;

namespace ViVe_3.ViewModels
{
    public partial class FeatureItemViewModel : ObservableObject
    {
        [ObservableProperty] private uint _id;
        [ObservableProperty] private string _name;
        [ObservableProperty] private string _description;
        public bool HasDescription => !string.IsNullOrEmpty(_description);
        [ObservableProperty] private bool _isEnabled;
        [ObservableProperty] private bool _isRebootRequired;
        
        public bool RuntimeState { get; set; }
        public bool BootState { get; set; }

        private readonly FeatureService _service;
        public Func<uint, bool, Task<bool>> ToggleAction { get; set; }

        public FeatureItemViewModel(FeatureService service)
        {
            _service = service;
        }

        async partial void OnIsEnabledChanged(bool value)
        {
             if (ToggleAction != null)
             {
                 bool success = await ToggleAction(Id, value);
                 if (success)
                 {
                     BootState = value;
                     UpdateRebootStatus();
                 }
                 else
                 {
                     // Failed. Ideally revert UI or show error.
                 }
             }
        }

        public Microsoft.UI.Xaml.Visibility RebootVisibility => _isRebootRequired ? Microsoft.UI.Xaml.Visibility.Visible : Microsoft.UI.Xaml.Visibility.Collapsed;

        public void UpdateRebootStatus()
        {
             IsRebootRequired = BootState != RuntimeState;
             OnPropertyChanged(nameof(RebootVisibility));
        }
    }

    public partial class FeaturesViewModel : ObservableObject
    {
        private readonly FeatureService _featureService = new();
        private List<FeatureItemViewModel> _allFeatures = new();
        
        [ObservableProperty]
        private ObservableCollection<FeatureItemViewModel> _filteredFeatures = new();

        [ObservableProperty]
        private string _searchText = string.Empty;

        [ObservableProperty]
        private bool _isLoading;

        [ObservableProperty]
        private bool _hideUnknownFeatures = true; // Default to hiding unknown

        [ObservableProperty]
        private bool _showEnabled = true;

        [ObservableProperty]
        private bool _showDisabled = true;

        [ObservableProperty]
        private bool _showModifiedOnly = false;

        public bool IsFilterActive => HideUnknownFeatures || !ShowEnabled || !ShowDisabled || ShowModifiedOnly;

        // Toast Notification State
        [ObservableProperty] private bool _isToastOpen;
        [ObservableProperty] private string _toastMessage = string.Empty;
        [ObservableProperty] private string _toastTitle = string.Empty;
        [ObservableProperty] private Microsoft.UI.Xaml.Controls.InfoBarSeverity _toastSeverity = Microsoft.UI.Xaml.Controls.InfoBarSeverity.Informational;

        public Action<string, string> ShowNotification { get; set; }

        public FeaturesViewModel()
        {
            _ = LoadFeaturesAsync();
        }

        partial void OnSearchTextChanged(string value) => ApplyFilter();
        partial void OnHideUnknownFeaturesChanged(bool value) => OnFilterChanged();
        partial void OnShowEnabledChanged(bool value) => OnFilterChanged();
        partial void OnShowDisabledChanged(bool value) => OnFilterChanged();
        partial void OnShowModifiedOnlyChanged(bool value) => OnFilterChanged();

        private void OnFilterChanged()
        {
            OnPropertyChanged(nameof(IsFilterActive));
            ApplyFilter();
        }

        private async Task LoadFeaturesAsync()
        {
            IsLoading = true;
            try
            {
                var features = await Task.Run(() => _featureService.GetAllFeatures());
                
                _allFeatures = features.Select(f => 
                {
                    var vm = new FeatureItemViewModel(_featureService)
                    {
                        Id = f.Id,
                        Name = f.Name,
                        Description = f.Description,
                        IsEnabled = f.IsBootEnabled,
                        RuntimeState = f.IsRuntimeEnabled,
                        BootState = f.IsBootEnabled
                    };
                    vm.UpdateRebootStatus();
                    vm.ToggleAction = async (id, enabled) => await HandleToggleAsync(id, enabled);
                    return vm;
                }).ToList();
                
                ApplyFilter();
            }
            catch (Exception ex)
            {
                ShowToast("Error", $"Failed to load features: {ex.Message}", Microsoft.UI.Xaml.Controls.InfoBarSeverity.Error);
            }
            finally
            {
                IsLoading = false;
            }
        }

        private void ApplyFilter()
        {
            IEnumerable<FeatureItemViewModel> query = _allFeatures;

            // 1. Text Search
            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                query = query.Where(f => f.Name.Contains(SearchText, StringComparison.OrdinalIgnoreCase) || 
                                          f.Id.ToString().Contains(SearchText));
            }

            // 2. State Filters
            if (!ShowEnabled && !ShowDisabled)
            {
                FilteredFeatures = new ObservableCollection<FeatureItemViewModel>();
                return;
            }
            
            if (!ShowEnabled) query = query.Where(f => !f.IsEnabled);
            if (!ShowDisabled) query = query.Where(f => f.IsEnabled);

            // 3. Attribute Filters
            if (HideUnknownFeatures)
            {
                query = query.Where(f => !f.Name.StartsWith("Feature ", StringComparison.OrdinalIgnoreCase) && 
                                          !f.Name.Equals(f.Id.ToString()));
            }

            if (ShowModifiedOnly)
            {
                query = query.Where(f => f.IsRebootRequired);
            }

            // 4. Multi-Level Sorting
            var sorted = query
                .OrderByDescending(f => f.IsRebootRequired) // Modified features at top
                .ThenByDescending(f => f.HasDescription)    // Rich metadata next
                .ThenBy(f => f.Name.StartsWith("Feature ", StringComparison.OrdinalIgnoreCase)) // Known names before generic
                .ThenBy(f => f.Name)
                .ToList();

            FilteredFeatures = new ObservableCollection<FeatureItemViewModel>(sorted);
        }

        private async Task<bool> HandleToggleAsync(uint id, bool enabled)
        {
            bool success = await Task.Run(() => _featureService.SetFeatureEnabled(id, enabled));
            
            if (success)
            {
                ShowToast("Success", $"Feature {id} updated. System restart required.", Microsoft.UI.Xaml.Controls.InfoBarSeverity.Success);
            }
            else
            {
                ShowToast("Error", $"Failed to update feature {id}. Ensure you have Admin rights.", Microsoft.UI.Xaml.Controls.InfoBarSeverity.Error);
            }
            
            // Re-apply filter/sort because 'IsRebootRequired' might have changed
            ApplyFilter();
            
            return success;
        }

        private async void ShowToast(string title, string message, Microsoft.UI.Xaml.Controls.InfoBarSeverity severity)
        {
            ToastTitle = title;
            ToastMessage = message;
            ToastSeverity = severity;
            IsToastOpen = true;

            await Task.Delay(3000);
            IsToastOpen = false;
        }
    }
}
