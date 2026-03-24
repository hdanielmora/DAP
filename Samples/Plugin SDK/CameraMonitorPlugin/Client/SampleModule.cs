// Copyright 2025 Genetec Inc.
// Licensed under the Apache License, Version 2.0

namespace Genetec.Dap.CodeSamples.Client;

using Genetec.Sdk;
using Genetec.Sdk.Workspace.Modules;
using Genetec.Sdk.Workspace.Pages;
using Genetec.Sdk.Workspace.Tasks;

public class SampleModule : Module
{
    static SampleModule() => AssemblyResolver.Initialize();

    public override void Load()
    {
        // The camera monitor page is only available in Security Desk
        // where live video and tile functionality is supported
        if (Workspace.ApplicationType == ApplicationType.SecurityDesk)
        {
            // Create and register the task that opens the camera monitor page
            var task = new CreatePageTask<CameraListPage>();
            task.Initialize(Workspace);
            Workspace.Tasks.Register(task);
        }
    }

    public override void Unload()
    {
    }
}
