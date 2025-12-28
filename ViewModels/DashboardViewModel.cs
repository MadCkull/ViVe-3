using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Threading.Tasks;
using System.Linq;
using ViVe_3.Core;
using ViVe_3.Core.NativeEnums;
using ViVe_3.Services;

namespace ViVe_3.ViewModels
{
    public partial class DashboardViewModel : ObservableObject
    {
        private readonly FeatureService _featureService;

        [ObservableProperty]
        private string _systemVersion = $"Windows Build: {Environment.OSVersion.Version.Build}";

        [ObservableProperty]
        private string _lkgStatus = "Querying...";

        [ObservableProperty]
        private int _totalFeatures;

        [ObservableProperty]
        private int _enabledFeatures;

        public DashboardViewModel()
        {
            _featureService = new FeatureService(); // Ideally DI, but new is fine here for now
            UpdateStatus();
        }

        public async Task LoadStatsAsync()
        {
            var features = await Task.Run(() => _featureService.GetAllFeatures());
            
            // This runs on the captured context (UI thread) if called from UI
            TotalFeatures = features.Count;
            EnabledFeatures = features.Count(f => f.IsBootEnabled);
        }

        private void UpdateStatus()
        {
            try
            {
                var result = FeatureManager.GetBootFeatureConfigurationState(out var state);
                if (result == 0)
                {
                    LkgStatus = state.ToString();
                }
                else
                {
                    LkgStatus = $"Error: 0x{result:X8}";
                }
            }
            catch (Exception ex)
            {
                LkgStatus = $"Error: {ex.Message}";
            }
        }
    }
}
