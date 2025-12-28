using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ViVe_3.Core;
using ViVe_3.Core.NativeStructs;
using ViVe_3.Core.NativeEnums;

namespace ViVe_3.Services
{
    public class FeatureService
    {
        private const string DictFileName = "FeatureDictionary.pfs";
        private const string MetadataFileName = "FeatureMetadata.json";
        private readonly string _dictPath;
        private readonly string _metadataPath;
        private List<FeatureMetadata> _richMetadata;

        public FeatureService()
        {
            // Look in the Assets directory
            _dictPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", DictFileName);
            _metadataPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", MetadataFileName);
            LoadMetadata();
        }

        private void LoadMetadata()
        {
            try
            {
                if (File.Exists(_metadataPath))
                {
                    string json = File.ReadAllText(_metadataPath);
                    _richMetadata = System.Text.Json.JsonSerializer.Deserialize<List<FeatureMetadata>>(json);
                }
            }
            catch 
            {
                _richMetadata = new List<FeatureMetadata>();
            }
        }

        public List<FeatureInfo> GetAllFeatures()
        {
            var features = new List<FeatureInfo>();
            
            try
            {
                var runtimeConfigs = FeatureManager.QueryAllFeatureConfigurations(RTL_FEATURE_CONFIGURATION_TYPE.Runtime);
                var bootConfigs = FeatureManager.QueryAllFeatureConfigurations(RTL_FEATURE_CONFIGURATION_TYPE.Boot);

                // Handle null returns from FeatureManager
                if (runtimeConfigs == null) runtimeConfigs = new RTL_FEATURE_CONFIGURATION[0];
                if (bootConfigs == null) bootConfigs = new RTL_FEATURE_CONFIGURATION[0];

                var allIds = runtimeConfigs.Select(x => x.FeatureId).Union(bootConfigs.Select(x => x.FeatureId)).Distinct();
                var names = GetNames(allIds);

                foreach (var id in allIds)
                {
                    var runtime = runtimeConfigs.FirstOrDefault(x => x.FeatureId == id);
                    var boot = bootConfigs.FirstOrDefault(x => x.FeatureId == id);
                    
                    // Metadata resolution: Rich JSON -> Legacy Dictionary -> Fallback ID
                    string name;
                    string description = null;

                    var richData = _richMetadata?.FirstOrDefault(m => m.Id == id);
                    if (richData != null && !string.IsNullOrEmpty(richData.Name))
                    {
                        name = richData.Name;
                        description = richData.Description;
                    }
                    else if (names.ContainsKey(id))
                    {
                        name = names[id];
                    }
                    else
                    {
                        name = $"Feature {id}";
                    }
                    
                    features.Add(new FeatureInfo
                    {
                        Id = id,
                        Name = name,
                        Description = description,
                        IsRuntimeEnabled = runtime.EnabledState == RTL_FEATURE_ENABLED_STATE.Enabled, 
                        IsBootEnabled = boot.EnabledState == RTL_FEATURE_ENABLED_STATE.Enabled
                    });
                }
            }
            catch (Exception)
            {
                // Log error
            }

            return features;
        }

        // ... SetFeatureEnabled and GetNames remain mostly same ...

        public bool SetFeatureEnabled(uint featureId, bool enabled)
        {
            try
            {
                var updates = new[]
                {
                    new RTL_FEATURE_CONFIGURATION_UPDATE
                    {
                        FeatureId = featureId,
                        Priority = RTL_FEATURE_CONFIGURATION_PRIORITY.User,
                        EnabledState = enabled ? RTL_FEATURE_ENABLED_STATE.Enabled : RTL_FEATURE_ENABLED_STATE.Disabled,
                        Operation = RTL_FEATURE_CONFIGURATION_OPERATION.FeatureState
                    }
                };

                // Apply to Boot (Persistent)
                int bootResult = FeatureManager.SetFeatureConfigurations(updates, RTL_FEATURE_CONFIGURATION_TYPE.Boot);
                
                // Try to Apply to Runtime (Immediate)
                FeatureManager.SetFeatureConfigurations(updates, RTL_FEATURE_CONFIGURATION_TYPE.Runtime);

                return bootResult == 0;
            }
            catch
            {
                return false;
            }
        }

        private Dictionary<uint, string> GetNames(IEnumerable<uint> ids)
        {
            var result = new Dictionary<uint, string>();
            if (!File.Exists(_dictPath)) return result;

            var idList = ids.Select(x => "," + x).ToList();
            try
            {
                foreach (var line in File.ReadLines(_dictPath))
                {
                    foreach (var idStr in idList.ToList())
                    {
                        if (line.EndsWith(idStr))
                        {
                            var parts = line.Split(',');
                            if (parts.Length > 0)
                            {
                                result[uint.Parse(idStr.Substring(1))] = parts[0];
                                idList.Remove(idStr);
                            }
                            break;
                        }
                    }
                    if (idList.Count == 0) break;
                }
            }
            catch { }
            return result;
        }
    }

    public class FeatureInfo
    {
        public uint Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool IsRuntimeEnabled { get; set; }
        public bool IsBootEnabled { get; set; }
    }
}
