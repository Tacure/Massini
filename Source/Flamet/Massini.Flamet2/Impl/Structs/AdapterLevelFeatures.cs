using Massini.Bindings.Vulkan;

namespace Massini.Flamet2.Impl.Structs
{
    internal unsafe struct AdapterLevelFeatures
    {
        public VkPhysicalDeviceProperties2* p_ptr_properties2;
        public HashSet<string> p_extensions;
        public VkPhysicalDeviceFeatures2* p_ptr_features2;
        public VkPhysicalDeviceVulkan11Features* p_ptr_vulkan11Features;
        public VkPhysicalDeviceVulkan12Features* p_ptr_vulkan12Features;
        public VkPhysicalDeviceVulkan13Features* p_ptr_vulkan13Features;
        public VkPhysicalDeviceVulkan14Features* p_ptr_vulkan14Features;
        public VkPhysicalDeviceExtendedDynamicStateFeaturesEXT* p_ptr_extendedDynamicStateFeatures;
        public VkPhysicalDeviceExtendedDynamicState2FeaturesEXT* p_ptr_extendedDynamicState2Features;
        public VkPhysicalDeviceExtendedDynamicState3FeaturesEXT* p_ptr_extendedDynamicState3Features;
    }   
}