// Copyright 2025 Genetec Inc.
// Licensed under the Apache License, Version 2.0

namespace Genetec.Dap.CodeSamples.Client;

using System;
using Genetec.Sdk.Workspace.Pages;
using Genetec.Sdk.Workspace.Tasks;

public class CameraListPageDescriptor : PageDescriptor
{
    // The name of the page as it appears in the Tasks view
    public override string Name => "Camera Monitor";

    // A unique identifier for this page type
    // TODO: Generate a new GUID using a tool like Visual Studio's Create GUID tool
    public override Guid Type { get; } = new Guid("F3A7B2C1-4D5E-6F78-9A0B-C1D2E3F40001");

    // A brief description of the page's purpose and functionality
    public override string Description => "Displays a camera list and shows the selected camera's live video feed. Right-click the tile to export the current frame.";

    // Specifies the category of this page in the Tasks view
    // Using the Operation category for tasks related to day-to-day system operations
    public override Guid CategoryId { get; } = Guid.Parse(TaskCategories.Operation);

    // Sets the color scheme for the page's icon in the Tasks view
    // VideoIconColor is appropriate for pages dealing with video feeds
    public override TaskIconColor IconColor => TaskIconColor.VideoIconColor;

    // This page requires an active connection to load live camera feeds
    public override bool AllowOfflineExecution => false;

    // All users have access to this page in this sample
    // TODO: Implement proper privilege checking based on your security model
    public override bool HasPrivilege() => true;
}
