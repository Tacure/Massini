
using Massini.Bindings.Vulkan;
using Massini.Core.Interop;
using Massini.Flamet2.Impl.Classes;
using Massini.Flamet2.Impl.Structs;

namespace Massini.Flamet2.Impl
{
    internal static unsafe class IntSharedFuncs
    {
        public static unsafe void SetObjectLabel(Device i_device, void* i_ptr_object, VkObjectType i_objectType, string i_label)
        {
            var setObjectName = i_device.Instance.GetFunctionTable().PfnVkSetDebugUtilsObjectNameExt;
            
            if (setObjectName == null) return;

            using HeapString label = HeapString.CreateUTF8(i_label);
            
            VkDebugUtilsObjectNameInfoEXT debugUtilsObjectNameInfo = new VkDebugUtilsObjectNameInfoEXT
            {
                pNext = null,
                sType = VkStructureType.VK_STRUCTURE_TYPE_DEBUG_UTILS_OBJECT_NAME_INFO_EXT,
                pObjectName = (sbyte*)label.RawPtr(),
                objectType = i_objectType,
                objectHandle = (ulong)i_ptr_object,
            };
            
            setObjectName(i_device.VkDevicePtr, &debugUtilsObjectNameInfo);
        }
        
        public static bool CheckLevel1Support(in AdapterLevelFeatures i_levelFeatures)
        {
            // Level 1 requires at least Vulkan 1.3.
            bool level1Supported = true;
            LevelSupportCheckApiVersion(ref level1Supported, i_levelFeatures.p_ptr_properties2->properties.apiVersion, Vk.ApiVersion0130);

            // Core 1.0
            LevelSupportCheckBool(ref level1Supported, i_levelFeatures.p_ptr_features2->features.shaderInt64);
            LevelSupportCheckBool(ref level1Supported, i_levelFeatures.p_ptr_features2->features.shaderFloat64);
            // Core 1.1
            LevelSupportCheckBool(ref level1Supported, i_levelFeatures.p_ptr_vulkan11Features->shaderDrawParameters);
            // Core 1.2
            LevelSupportCheckBool(ref level1Supported, i_levelFeatures.p_ptr_vulkan12Features->timelineSemaphore);
            LevelSupportCheckBool(ref level1Supported, i_levelFeatures.p_ptr_vulkan12Features->bufferDeviceAddress);
            // Core 1.3
            LevelSupportCheckBool(ref level1Supported, i_levelFeatures.p_ptr_vulkan13Features->dynamicRendering);
            LevelSupportCheckBool(ref level1Supported, i_levelFeatures.p_ptr_vulkan13Features->synchronization2);
            
            // Check extensions.
            LevelSupportCheckExtension(ref level1Supported, i_levelFeatures.p_extensions, Vk.VK_EXT_EXTENDED_DYNAMIC_STATE);
            LevelSupportCheckExtension(ref level1Supported, i_levelFeatures.p_extensions, Vk.VK_EXT_EXTENDED_DYNAMIC_STATE_2);
            LevelSupportCheckExtension(ref level1Supported, i_levelFeatures.p_extensions, Vk.VK_EXT_EXTENDED_DYNAMIC_STATE_3);
            
            // Check extensions features.
            LevelSupportCheckBool(ref level1Supported, i_levelFeatures.p_ptr_extendedDynamicStateFeatures->extendedDynamicState);
            LevelSupportCheckBool(ref level1Supported, i_levelFeatures.p_ptr_extendedDynamicState2Features->extendedDynamicState2);
            LevelSupportCheckBool(ref level1Supported, i_levelFeatures.p_ptr_extendedDynamicState3Features->extendedDynamicState3AlphaToCoverageEnable);
            LevelSupportCheckBool(ref level1Supported, i_levelFeatures.p_ptr_extendedDynamicState3Features->extendedDynamicState3ColorBlendEnable);
            LevelSupportCheckBool(ref level1Supported, i_levelFeatures.p_ptr_extendedDynamicState3Features->extendedDynamicState3ColorBlendEquation);
            LevelSupportCheckBool(ref level1Supported, i_levelFeatures.p_ptr_extendedDynamicState3Features->extendedDynamicState3ColorWriteMask);
            LevelSupportCheckBool(ref level1Supported, i_levelFeatures.p_ptr_extendedDynamicState3Features->extendedDynamicState3DepthClampEnable);
            LevelSupportCheckBool(ref level1Supported, i_levelFeatures.p_ptr_extendedDynamicState3Features->extendedDynamicState3DepthClipEnable);
            LevelSupportCheckBool(ref level1Supported, i_levelFeatures.p_ptr_extendedDynamicState3Features->extendedDynamicState3LogicOpEnable);
            LevelSupportCheckBool(ref level1Supported, i_levelFeatures.p_ptr_extendedDynamicState3Features->extendedDynamicState3RasterizationSamples);
            LevelSupportCheckBool(ref level1Supported, i_levelFeatures.p_ptr_extendedDynamicState3Features->extendedDynamicState3SampleMask);
            LevelSupportCheckBool(ref level1Supported, i_levelFeatures.p_ptr_extendedDynamicState3Features->extendedDynamicState3PolygonMode);

            return level1Supported;
        }

        public static void EnableLevel1(ref AdapterLevelFeatures r_levelFeatures)
        {
            // Core 1.1
            r_levelFeatures.p_ptr_vulkan11Features->shaderDrawParameters = Vk.VK_TRUE;
            
            // Core 1.2
            r_levelFeatures.p_ptr_vulkan12Features->timelineSemaphore = Vk.VK_TRUE;
            r_levelFeatures.p_ptr_vulkan12Features->bufferDeviceAddress = Vk.VK_TRUE;
            
            // Core 1.3
            r_levelFeatures.p_ptr_vulkan13Features->dynamicRendering = Vk.VK_TRUE;
            r_levelFeatures.p_ptr_vulkan13Features->synchronization2 = Vk.VK_TRUE;
            
            // Extensions.
            r_levelFeatures.p_extensions.Add(Vk.VK_EXT_EXTENDED_DYNAMIC_STATE);
            r_levelFeatures.p_extensions.Add(Vk.VK_EXT_EXTENDED_DYNAMIC_STATE_2);
            r_levelFeatures.p_extensions.Add(Vk.VK_EXT_EXTENDED_DYNAMIC_STATE_3);
            
            // Features
            r_levelFeatures.p_ptr_extendedDynamicStateFeatures->extendedDynamicState = Vk.VK_TRUE;
            r_levelFeatures.p_ptr_extendedDynamicState2Features->extendedDynamicState2 = Vk.VK_TRUE;
            r_levelFeatures.p_ptr_extendedDynamicState3Features->extendedDynamicState3AlphaToCoverageEnable = Vk.VK_TRUE;
            r_levelFeatures.p_ptr_extendedDynamicState3Features->extendedDynamicState3ColorBlendEnable = Vk.VK_TRUE;
            r_levelFeatures.p_ptr_extendedDynamicState3Features->extendedDynamicState3ColorBlendEquation = Vk.VK_TRUE;
            r_levelFeatures.p_ptr_extendedDynamicState3Features->extendedDynamicState3ColorWriteMask = Vk.VK_TRUE;
            r_levelFeatures.p_ptr_extendedDynamicState3Features->extendedDynamicState3DepthClampEnable = Vk.VK_TRUE;
            r_levelFeatures.p_ptr_extendedDynamicState3Features->extendedDynamicState3DepthClipEnable = Vk.VK_TRUE;
            r_levelFeatures.p_ptr_extendedDynamicState3Features->extendedDynamicState3LogicOpEnable = Vk.VK_TRUE;
            r_levelFeatures.p_ptr_extendedDynamicState3Features->extendedDynamicState3RasterizationSamples = Vk.VK_TRUE;
            r_levelFeatures.p_ptr_extendedDynamicState3Features->extendedDynamicState3SampleMask = Vk.VK_TRUE;
            r_levelFeatures.p_ptr_extendedDynamicState3Features->extendedDynamicState3PolygonMode = Vk.VK_TRUE;
        }
        
        public static void ImportLevel1Functions(VkDevice_T* i_ptr_device, DeviceFunctionTable i_deviceFunctionTable)
        {
            i_deviceFunctionTable.GetProcAddrCmdBeginRenderingKHR(i_ptr_device);
            i_deviceFunctionTable.GetProcAddrCmdEndRenderingKHR(i_ptr_device);
            i_deviceFunctionTable.GetProcAddrGetSemaphoreCounterValueKHR(i_ptr_device);
            i_deviceFunctionTable.GetProcAddrWaitSemaphoresKHR(i_ptr_device);
            i_deviceFunctionTable.GetProcAddrCmdSetScissorWithCountEXT(i_ptr_device);
            i_deviceFunctionTable.GetProcAddrCmdSetViewportWithCountEXT(i_ptr_device);
            i_deviceFunctionTable.GetProcAddrCmdBindVertexBuffers2EXT(i_ptr_device);
            i_deviceFunctionTable.GetProcAddrCmdPushDescriptorSetKHR(i_ptr_device);
            i_deviceFunctionTable.GetProcAddrCreateShadersExt(i_ptr_device);
            i_deviceFunctionTable.GetProcAddrDestroyShaderExt(i_ptr_device);
            i_deviceFunctionTable.GetProcAddrCmdBindShadersExt(i_ptr_device);
            i_deviceFunctionTable.GetProcAddrCmdSetPolygonModeExt(i_ptr_device);
            i_deviceFunctionTable.GetProcAddrCmdSetRasterizationSamplesExt(i_ptr_device);
            i_deviceFunctionTable.GetProcAddrCmdSetSampleMaskExt(i_ptr_device);
            i_deviceFunctionTable.GetProcAddrCmdSetDepthClampEnableExt(i_ptr_device);
            i_deviceFunctionTable.GetProcAddrCmdSetLogicOpExt(i_ptr_device);
            i_deviceFunctionTable.GetProcAddrCmdSetLogicOpEnableExt(i_ptr_device);
            i_deviceFunctionTable.GetProcAddrCmdSetVertexInputExt(i_ptr_device);
            i_deviceFunctionTable.GetProcAddrCmdSetColorBlendEnableExt(i_ptr_device);
            i_deviceFunctionTable.GetProcAddrCmdSetColorBlendEquationExt(i_ptr_device);
            i_deviceFunctionTable.GetProcAddrCmdSetColorWriteMaskExt(i_ptr_device);
            i_deviceFunctionTable.GetProcAddrCmdSetAlphaToCoverageEnableExt(i_ptr_device);
        }
        
        private static void LevelSupportCheckApiVersion(ref bool r_support, uint i_value, uint i_minVersion)
        {
            r_support = r_support && (i_value >= i_minVersion);
        }

        private static void LevelSupportCheckBool(ref bool r_support, uint i_value)
        {
            r_support = r_support && (i_value == 1);
        }

        private static void LevelSupportCheckExtension(ref bool r_support, HashSet<string> i_extensions, string i_extension)
        {
            r_support = r_support && i_extensions.Contains(i_extension);
        }
    }   
}