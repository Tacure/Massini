using System.Runtime.InteropServices;
using Massini.Bindings.Vulkan;
using Massini.Flamet2.Api.Level1.Classes;
using Massini.Flamet2.Api.Level1.Enums;
using Massini.Flamet2.Api.Level1.Interfaces;
using Massini.Flamet2.Impl.Structs;

namespace Massini.Flamet2.Impl.Classes
{
    /// <summary>
    /// Physical device.
    /// </summary>
    internal unsafe class Adapter : IAdapter1
    {
        /// <summary>
        /// Get adapter info.
        /// </summary>
        /// <returns></returns>
        public AdapterInfo GetInfo()
        {
            if (m_adapterInfo != null)
            {
                return m_adapterInfo;
            }
            
            VkPhysicalDeviceProperties2 properties2 = new()
            {
                sType = VkStructureType.VK_STRUCTURE_TYPE_PHYSICAL_DEVICE_PROPERTIES_2,  
                pNext = null,
                properties = new VkPhysicalDeviceProperties(),
            };
            Vk.vkGetPhysicalDeviceProperties2(VkPhysicalDevicePtr, &properties2);

            // Get features.
            
            VkPhysicalDeviceExtendedDynamicState3FeaturesEXT extendedDynamicStateFeatures3 = new()
            {
                sType = VkStructureType.VK_STRUCTURE_TYPE_PHYSICAL_DEVICE_EXTENDED_DYNAMIC_STATE_3_FEATURES_EXT,
            };
            
            VkPhysicalDeviceExtendedDynamicState2FeaturesEXT extendedDynamicStateFeatures2 = new()
            {
                sType = VkStructureType.VK_STRUCTURE_TYPE_PHYSICAL_DEVICE_EXTENDED_DYNAMIC_STATE_2_FEATURES_EXT,  
                pNext = &extendedDynamicStateFeatures3,
            };
            
            VkPhysicalDeviceExtendedDynamicStateFeaturesEXT extendedDynamicStateFeatures = new()
            {
                sType = VkStructureType.VK_STRUCTURE_TYPE_PHYSICAL_DEVICE_EXTENDED_DYNAMIC_STATE_FEATURES_EXT,  
                pNext = &extendedDynamicStateFeatures2,
            };

            VkPhysicalDeviceVulkan14Features vulkan14Features = new()
            {
                sType = VkStructureType.VK_STRUCTURE_TYPE_PHYSICAL_DEVICE_VULKAN_1_4_FEATURES,  
                pNext = &extendedDynamicStateFeatures,
            };

            VkPhysicalDeviceVulkan13Features vulkan13Features = new()
            {
                sType = VkStructureType.VK_STRUCTURE_TYPE_PHYSICAL_DEVICE_VULKAN_1_3_FEATURES,  
                pNext = &vulkan14Features,
            };

            VkPhysicalDeviceVulkan12Features vulkan12Features = new()
            {
                sType = VkStructureType.VK_STRUCTURE_TYPE_PHYSICAL_DEVICE_VULKAN_1_2_FEATURES,  
                pNext = &vulkan13Features,
            };

            VkPhysicalDeviceVulkan11Features vulkan11Features = new()
            {
                sType = VkStructureType.VK_STRUCTURE_TYPE_PHYSICAL_DEVICE_VULKAN_1_1_FEATURES,  
                pNext = &vulkan12Features,
            };

            VkPhysicalDeviceFeatures2 features2 = new()
            {
                sType = VkStructureType.VK_STRUCTURE_TYPE_PHYSICAL_DEVICE_FEATURES_2,
                pNext = &vulkan11Features,
                features = new VkPhysicalDeviceFeatures(),  
            };

            Vk.vkGetPhysicalDeviceFeatures2(VkPhysicalDevicePtr, &features2);

            // Get extensions.
            uint propertyCount = 0;
            Vk.vkEnumerateDeviceExtensionProperties(VkPhysicalDevicePtr, null, &propertyCount, null);
            VkExtensionProperties[] extensionProperties = new VkExtensionProperties[propertyCount];
            fixed (VkExtensionProperties* extensionPropertiesPtr = extensionProperties) 
            {
                Vk.vkEnumerateDeviceExtensionProperties(VkPhysicalDevicePtr, null, &propertyCount, extensionPropertiesPtr);
            }

            string[] extensions = new string[propertyCount];
            uint[] extensionVersions = new uint[propertyCount];
            for (int i = 0; i < propertyCount; i++) 
            {
                // Get extension name.
                sbyte[] extensionName = new sbyte[256];
                for (int j = 0; j < 256; j++) 
                {
                    extensionName[j] = extensionProperties[i].extensionName[j];
                }

                string extension = string.Empty;
                fixed (sbyte* extensionNamePtr = extensionName) 
                {
                    extension = Marshal.PtrToStringUTF8((nint)extensionNamePtr) ?? string.Empty;
                }
                extensions[i] = extension;

                // Get extension version.
                extensionVersions[i] = extensionProperties[i].specVersion;
            }

            // Get device name.
            sbyte[] deviceName = new sbyte[256];
            for (int i = 0; i < 256; i++) 
            {
                deviceName[i] = properties2.properties.deviceName[i];
            }

            string name = string.Empty;
            fixed (sbyte* deviceNamePtr = deviceName) 
            {
                name = Marshal.PtrToStringUTF8((nint)deviceNamePtr) ?? string.Empty;
            }

            // Get device type.
            AdapterType type = AdapterType.Other;
            switch (properties2.properties.deviceType)
            {
                case VkPhysicalDeviceType.VK_PHYSICAL_DEVICE_TYPE_OTHER:
                    type = AdapterType.Other;
                    break;
                case VkPhysicalDeviceType.VK_PHYSICAL_DEVICE_TYPE_INTEGRATED_GPU:
                    type = AdapterType.Integrated;
                    break;
                case VkPhysicalDeviceType.VK_PHYSICAL_DEVICE_TYPE_DISCRETE_GPU:
                    type = AdapterType.Discrete;
                    break;
                case VkPhysicalDeviceType.VK_PHYSICAL_DEVICE_TYPE_VIRTUAL_GPU:
                    type = AdapterType.Virtual;
                    break;
                case VkPhysicalDeviceType.VK_PHYSICAL_DEVICE_TYPE_CPU:
                    type = AdapterType.CPU;
                    break;
                default:
                    type = AdapterType.Other;
                    break;
            }

            // Check the feature level.
            FeatureLevel level = FeatureLevel.None;

            AdapterLevelFeatures adapterFeatures = new AdapterLevelFeatures()
            {
                p_extensions = [..extensions],
                p_ptr_properties2 = &properties2,
                p_ptr_features2 = &features2,
                p_ptr_vulkan11Features = &vulkan11Features,
                p_ptr_vulkan12Features = &vulkan12Features,
                p_ptr_vulkan13Features = &vulkan13Features,
                p_ptr_vulkan14Features = &vulkan14Features,
                p_ptr_extendedDynamicStateFeatures = &extendedDynamicStateFeatures,
                p_ptr_extendedDynamicState2Features = &extendedDynamicStateFeatures2,
                p_ptr_extendedDynamicState3Features = &extendedDynamicStateFeatures3,
            };
            
            bool level1Supported = IntSharedFuncs.CheckLevel1Support(in adapterFeatures);
            if (level1Supported)
            {
                level = FeatureLevel.Level1;
            }
            
            m_adapterInfo = new AdapterInfo
            {
                Name = name,
                ApiVersion = properties2.properties.apiVersion,
                DriverVersion = properties2.properties.driverVersion,
                DeviceId = properties2.properties.deviceID,
                VendorId = properties2.properties.vendorID,
                AdapterType = type,
                AdditionalFeatures = new AdapterAdditionalFeatures() 
                {
                    DepthClamp = features2.features.depthClamp is Vk.VK_TRUE,
                    FillModeNonSolid = features2.features.fillModeNonSolid is Vk.VK_TRUE,
                    WideLines = features2.features.wideLines is Vk.VK_TRUE,
                    FragmentStoresAndAtomics = features2.features.fragmentStoresAndAtomics is Vk.VK_TRUE,
                    SamplerAnisotropy = features2.features.samplerAnisotropy is Vk.VK_TRUE,
                    ShaderInt64 = features2.features.shaderInt64 is Vk.VK_TRUE,
                    ShaderFloat64 = features2.features.shaderFloat64 is Vk.VK_TRUE,
                },
                FeatureLevel = level,
            };

            return m_adapterInfo;
        }

        internal VkPhysicalDevice_T* VkPhysicalDevicePtr => m_ptr_physicalDevice;

        internal static Adapter Create(Instance i_instance, VkPhysicalDevice_T* i_ptr_physicalDevice)
        {
            return new Adapter(i_instance, i_ptr_physicalDevice);
        }

        private readonly Instance m_instance;
        private readonly VkPhysicalDevice_T* m_ptr_physicalDevice;
        private AdapterInfo? m_adapterInfo = null;

        private Adapter(Instance i_instance, VkPhysicalDevice_T* i_ptr_physicalDevice)
        {
            m_instance = i_instance;
            m_ptr_physicalDevice = i_ptr_physicalDevice;
        }

        private static void LevelSupportCheckApiVersion(ref bool r_support, uint i_value, uint i_minVersion)
        {
            r_support = r_support && (i_value >= i_minVersion);
        }

        private static void LevelSupportCheckBool(ref bool r_support, uint i_value)
        {
            r_support = r_support && (i_value == 1);
        }

        private static void LevelSupportCheckExtension(ref bool r_support, string[] i_extensions, string i_extension)
        {
            r_support = r_support && i_extensions.Contains(i_extension);
        }
    }
}
