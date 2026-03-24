// Copyright 2025 Genetec Inc.
// Licensed under the Apache License, Version 2.0

namespace Genetec.Dap.CodeSamples.Server;

using System;
using System.Collections.Generic;
using Genetec.Sdk.Plugin;

public class CameraMonitorPluginDescriptor : PluginDescriptor
{
    public override string Description => "A plugin that provides a camera monitoring page with live video and frame export functionality.";

    public override string Name => "Camera Monitor Plugin";

    // TODO: Replace with your own unique plugin GUID
    public override Guid PluginGuid => new Guid("A1B2C3D4-E5F6-7890-ABCD-EF1234567890");

    public override string SpecificDefaultConfig => null;

    public override bool IsSingleInstance => true;

    public override List<string> ApplicationId => new List<string>
    {
        "KxsD11z743Hf5Gq9mv3+5ekxzemlCiUXkTFY5ba1NOGcLCmGstt2n0zYE9NsNimv", // Allow the plugin to run on a demo system
        //TODO: Add your SDK certificate application ID
    };
}
