using Massini.Bindings.Vma;
using Massini.Bindings.Vma.Enums;
using Massini.Bindings.Vma.Handles;
using Massini.Bindings.Vma.Structs;
using Massini.Bindings.Vulkan;
using Massini.Core.Interop;
using Massini.Flamet2.Api.Level1.Classes;
using Massini.Flamet2.Api.Level1.Enums;
using Massini.Flamet2.Api.Level1.Interfaces;
using Massini.Flamet2.Api.Level1.Structs;
using Massini.Flamet2.Impl.Structs;

namespace Massini.Flamet2.Impl.Classes
{
    internal sealed unsafe class Device : IDevice1
    {
        public Device(in DeviceCreateParams i_createParams, IAdapterSelector i_selector)
        {
            // Create instance.
            m_instance = new Instance(new InstanceCreateParams()
            {
                p_label = "Flamet Instance",
                p_windowManager = i_createParams.p_windowManager,
                p_features = new InstanceFeatures()
                {
                    p_debugUtils = i_createParams.p_enableDebugMode,
                    p_headlessMode = i_createParams.p_headlessMode,
                },
            });

            m_instance.OnLog += i_createParams.p_logCallback;
            
            // Select an adapter.
            if (i_selector.Select(m_instance.GetAdapters()) is not Adapter adapter)
            {
                m_instance.Dispose();
                throw new Exception("Adapter not selected.");
            }
            m_adapter = adapter;
            
            // Feature level must be at least 1.
            if (m_adapter.GetInfo().FeatureLevel == FeatureLevel.None) 
            {
                throw new Exception("Feature level must be at least 1.");
            }
            
            // Build queue family infos.

            uint queueFamilyCount = 0;
            Vk.vkGetPhysicalDeviceQueueFamilyProperties(m_adapter.VkPhysicalDevicePtr, &queueFamilyCount, null);
            if (queueFamilyCount == 0)
            {
                throw new Exception("No queue families found.");
            }

            VkQueueFamilyProperties[] queueFamilyProperties = new VkQueueFamilyProperties[queueFamilyCount];
            fixed (VkQueueFamilyProperties* queueFamilyPropertiesPtr = queueFamilyProperties)
            {
                Vk.vkGetPhysicalDeviceQueueFamilyProperties(m_adapter.VkPhysicalDevicePtr, &queueFamilyCount, queueFamilyPropertiesPtr);
            }

            VkDeviceQueueCreateInfo[] vkDeviceQueueCreateInfos = new VkDeviceQueueCreateInfo[queueFamilyProperties.Length];

            // Get total queue count.
            int totalQueueCount = 0;
            for (int i = 0; i < queueFamilyProperties.Length; i++)
            {
                totalQueueCount += (int)queueFamilyProperties[i].queueCount;
            }

            // Set queue priorities.
            float* queuePriorityPtr = stackalloc float[totalQueueCount];
            for (int i = 0; i < totalQueueCount; i++)
            {
                queuePriorityPtr[i] = 1.0f;
            }

            int offset = 0;
            for (int i = 0; i < queueFamilyProperties.Length; i++)
            {
                VkDeviceQueueCreateInfo vkDeviceQueueCreateInfo = new()
                {
                    sType = VkStructureType.VK_STRUCTURE_TYPE_DEVICE_QUEUE_CREATE_INFO,
                    queueFamilyIndex = (uint)i,
                    queueCount = queueFamilyProperties[i].queueCount,
                    pQueuePriorities = queuePriorityPtr + offset,
                };
                vkDeviceQueueCreateInfos[i] = vkDeviceQueueCreateInfo;

                offset += (int)queueFamilyProperties[i].queueCount;
            }

            // Setup levels.
            
            VkPhysicalDeviceExtendedDynamicStateFeaturesEXT deviceExtendedDynamicStateFeatures = new()
            {
                sType = VkStructureType.VK_STRUCTURE_TYPE_PHYSICAL_DEVICE_EXTENDED_DYNAMIC_STATE_FEATURES_EXT,
                pNext = null,
            };

            VkPhysicalDeviceExtendedDynamicState2FeaturesEXT deviceExtendedDynamicState2Features = new()
            {
                sType = VkStructureType.VK_STRUCTURE_TYPE_PHYSICAL_DEVICE_EXTENDED_DYNAMIC_STATE_2_FEATURES_EXT,
                pNext = &deviceExtendedDynamicStateFeatures,
            };

            VkPhysicalDeviceExtendedDynamicState3FeaturesEXT deviceExtendedDynamicState3Features = new()
            {
                sType = VkStructureType.VK_STRUCTURE_TYPE_PHYSICAL_DEVICE_EXTENDED_DYNAMIC_STATE_3_FEATURES_EXT,
                pNext = &deviceExtendedDynamicState2Features,
            };

            VkPhysicalDeviceVulkan13Features deviceVulkan13Features = new()
            {
                sType = VkStructureType.VK_STRUCTURE_TYPE_PHYSICAL_DEVICE_VULKAN_1_3_FEATURES,
                pNext = &deviceExtendedDynamicState3Features,
            };

            VkPhysicalDeviceVulkan12Features deviceVulkan12Features = new()
            {
                sType = VkStructureType.VK_STRUCTURE_TYPE_PHYSICAL_DEVICE_VULKAN_1_2_FEATURES,
                pNext = &deviceVulkan13Features,
            };

            VkPhysicalDeviceVulkan11Features deviceVulkan11Features = new()
            {
                sType = VkStructureType.VK_STRUCTURE_TYPE_PHYSICAL_DEVICE_VULKAN_1_1_FEATURES,
                pNext = &deviceVulkan12Features,
            };

            VkPhysicalDeviceFeatures deviceFeatures = new()
            {
            };

            VkPhysicalDeviceFeatures2 deviceFeatures2 = new()
            {
                sType = VkStructureType.VK_STRUCTURE_TYPE_PHYSICAL_DEVICE_FEATURES_2,
                pNext = &deviceVulkan11Features,
                features = deviceFeatures,
            };
            
            AdapterLevelFeatures adapterFeatures = new AdapterLevelFeatures()
            {
                p_extensions = [],
                p_ptr_properties2 = null,
                p_ptr_features2 = &deviceFeatures2,
                p_ptr_vulkan11Features = &deviceVulkan11Features,
                p_ptr_vulkan12Features = &deviceVulkan12Features,
                p_ptr_vulkan13Features = &deviceVulkan13Features,
                p_ptr_vulkan14Features = null,
                p_ptr_extendedDynamicStateFeatures = &deviceExtendedDynamicStateFeatures,
                p_ptr_extendedDynamicState2Features = &deviceExtendedDynamicState2Features,
                p_ptr_extendedDynamicState3Features = &deviceExtendedDynamicState3Features,
            };
            
            // Level 1.
            IntSharedFuncs.EnableLevel1(ref adapterFeatures);

            // Additional features.
            AdapterInfo adapterInfo = m_adapter.GetInfo();

            deviceFeatures.fillModeNonSolid = adapterInfo.AdditionalFeatures.FillModeNonSolid ? Vk.VK_TRUE : Vk.VK_FALSE;
            deviceFeatures.depthClamp = adapterInfo.AdditionalFeatures.DepthClamp ? Vk.VK_TRUE : Vk.VK_FALSE;
            deviceFeatures.fragmentStoresAndAtomics = adapterInfo.AdditionalFeatures.FragmentStoresAndAtomics ? Vk.VK_TRUE : Vk.VK_FALSE;
            deviceFeatures.samplerAnisotropy = adapterInfo.AdditionalFeatures.SamplerAnisotropy ? Vk.VK_TRUE : Vk.VK_FALSE;
            deviceFeatures.wideLines = adapterInfo.AdditionalFeatures.WideLines ? Vk.VK_TRUE : Vk.VK_FALSE;
            deviceFeatures.shaderInt64 = adapterInfo.AdditionalFeatures.ShaderInt64 ? Vk.VK_TRUE : Vk.VK_FALSE;
            deviceFeatures.shaderFloat64 = adapterInfo.AdditionalFeatures.ShaderFloat64 ? Vk.VK_TRUE : Vk.VK_FALSE;
            
            // Setup extensions.
            List<HeapString> extensionNamesNativeStringsList = [];
            foreach (string extensionName in adapterFeatures.p_extensions)
            {
                extensionNamesNativeStringsList.AddRange(HeapString.CreateUTF8(extensionName));
            }
            
            // Optional extensions.
            if (!i_createParams.p_headlessMode)
            {
                extensionNamesNativeStringsList.AddRange(HeapString.CreateUTF8(Vk.VK_KHR_SWAPCHAIN));
            }
            
            // Create device.
            VkDevice_T* device = null;
            fixed (VkDeviceQueueCreateInfo* vkDeviceQueueCreateInfosPtr = vkDeviceQueueCreateInfos)
            {
                sbyte*[] extensionNames = new sbyte*[extensionNamesNativeStringsList.Count];
                for (int i = 0; i < extensionNamesNativeStringsList.Count; i++)
                {
                    extensionNames[i] = (sbyte*)extensionNamesNativeStringsList[i].RawPtr();
                }

                fixed (sbyte** extensionNamesPtr = extensionNames)
                {
                    VkDeviceCreateInfo vkDeviceCreateInfo = new()
                    {
                        sType = VkStructureType.VK_STRUCTURE_TYPE_DEVICE_CREATE_INFO,
                        pNext = &deviceFeatures2,//&deviceDynamicRenderingFeatures,
                        queueCreateInfoCount = (uint)vkDeviceQueueCreateInfos.Length,
                        pQueueCreateInfos = vkDeviceQueueCreateInfosPtr,
                        enabledExtensionCount = (uint)extensionNames.Length,
                        ppEnabledExtensionNames = (sbyte**)extensionNamesPtr,
                        pEnabledFeatures = null,//&deviceFeatures,
                    };

                    VkResult result1 = Vk.vkCreateDevice(m_adapter.VkPhysicalDevicePtr, &vkDeviceCreateInfo, null, &device);
                    if (result1 != VkResult.VK_SUCCESS)
                    {
                        throw new Exception("Failed to create device.");
                    }

                    m_ptr_device = device;
                }
            }

            // Import extension functions.
            m_deviceFunctionTable = new DeviceFunctionTable();  

            // Import level functions.
            IntSharedFuncs.ImportLevel1Functions(m_ptr_device, m_deviceFunctionTable);

            // Setup lanes.
            m_lanes = [];
            for (int familyIndex = 0; familyIndex < queueFamilyProperties.Length; familyIndex++)
            {
                VkQueue_T*[] queues = new VkQueue_T*[queueFamilyProperties[familyIndex].queueCount];
                for (int queueIndex = 0; queueIndex < queues.Length; queueIndex++)
                {
                    VkQueue_T* queue = null;
                    Vk.vkGetDeviceQueue(m_ptr_device, (uint)familyIndex, (uint)queueIndex, &queue);
                    queues[queueIndex] = queue;
                }
                
                m_lanes.Add(new Lane(this, IntSharedCvs.VkQueueFlagBitsToLaneUsageFlags((VkQueueFlagBits)queueFamilyProperties[familyIndex].queueFlags), (uint)familyIndex, queues));
            }

            // Create memory allocator.
            VmaAllocatorCreateInfo allocatorCreateInfo = new()
            {
                p_ptr_instance = m_instance.VkInstancePtr,
                p_ptr_physicalDevice = m_adapter.VkPhysicalDevicePtr,
                p_ptr_device = m_ptr_device,
                p_flags = VmaAllocatorCreateFlagBits.VMA_ALLOCATOR_CREATE_BUFFER_DEVICE_ADDRESS_BIT,
            };

            VmaAllocator* allocator = null;
            VkResult result2 = Vma.vmaCreateAllocator(&allocatorCreateInfo, &allocator);
            if (result2 != VkResult.VK_SUCCESS)
            {
                throw new Exception("Failed to create allocator.");
            }
            m_ptr_vmaAllocator = allocator;

            // Free memory.
            foreach (var extensionName in extensionNamesNativeStringsList)
            {
                extensionName.Dispose();
            }
        }

        public void Dispose()
        {
            if (!m_isDisposed)
            {
                m_isDisposed = true;

                Vma.vmaDestroyAllocator(m_ptr_vmaAllocator);
                foreach (Lane lane in m_lanes)
                {
                    lane.Dispose();
                }
                Vk.vkDestroyDevice(m_ptr_device, null);
                m_instance.Dispose();
            }
        }

        public IReadOnlyList<ILane1> GetLanes()
        {
            return m_lanes;
        }

        public ISetAllocator1 CreateSetAllocator(in SetAllocatorCreateParams i_createParams)
        {
            return new SetAllocator(this, in i_createParams);
        }
        
        public IBuffer1 CreateBuffer(in BufferCreateParams i_createParams)
        {
            return new Buffer(this, in i_createParams);
        }
        
        public ITexture1 CreateTexture(in TextureCreateParams i_createParams)
        {
            return new Texture(this, in i_createParams);
        }
        
        public ISampler1 CreateSampler(in SamplerCreateParams i_createParams)
        {
            return new Sampler(this, in i_createParams);
        }
        
        public ILayout1 CreateLayout(in LayoutCreateParams i_createParams)
        {
            return new Layout(this, in i_createParams);
        }
        
        public IKernel1 CreateGraphicsKernel(in GraphicsKernelCreateParams i_createParams)
        {
            return new Kernel(this, in i_createParams);
        }

        public ISurface1 CreateSurface(in SurfaceCreateParams i_createParams)
        {
            return new Surface(this, in i_createParams);
        }

        public ISwapchain1 CreateSwapchain(in SwapchainCreateParams i_createParams)
        {
            return new Swapchain(this, in i_createParams);
        }
        
        internal Instance Instance => m_instance;
        
        internal Adapter Adapter => m_adapter;
        
        internal VkDevice_T* VkDevicePtr => m_ptr_device;

        internal VmaAllocator* VmaAllocatorPtr => m_ptr_vmaAllocator;
        
        private bool m_isDisposed = false;
        private readonly Instance m_instance;
        private readonly Adapter m_adapter;
        private readonly List<Lane> m_lanes;
        private readonly VkDevice_T* m_ptr_device;
        private readonly VmaAllocator* m_ptr_vmaAllocator;
        private readonly DeviceFunctionTable m_deviceFunctionTable;
    }   
}