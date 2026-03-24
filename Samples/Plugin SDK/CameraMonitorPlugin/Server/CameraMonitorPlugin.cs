// Copyright 2025 Genetec Inc.
// Licensed under the Apache License, Version 2.0

namespace Genetec.Dap.CodeSamples.Server;

using Genetec.Sdk.EventsArgs;
using Genetec.Sdk.Plugin;

[PluginProperty(typeof(CameraMonitorPluginDescriptor))]
public class CameraMonitorPlugin : Plugin
{
    // The static constructor initializes the AssemblyResolver to ensure that
    // the plugin can dynamically resolve and load required assemblies at runtime.
    static CameraMonitorPlugin() => AssemblyResolver.Initialize();

    protected override void OnPluginLoaded()
    {
    }

    protected override void OnPluginStart()
    {
        ModifyPluginState(new PluginStateEntry("PluginState", "Camera Monitor Plugin started"));
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
        }
    }

    protected override void OnQueryReceived(ReportQueryReceivedEventArgs args)
    {
    }
}
