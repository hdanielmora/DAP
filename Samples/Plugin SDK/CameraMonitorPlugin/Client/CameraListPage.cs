// Copyright 2025 Genetec Inc.
// Licensed under the Apache License, Version 2.0

namespace Genetec.Dap.CodeSamples.Client;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Genetec.Sdk;
using Genetec.Sdk.Entities;
using Genetec.Sdk.Queries;
using Genetec.Sdk.Workspace.Pages;
using Genetec.Sdk.Workspace.Pages.Contents;
using Genetec.Sdk.Workspace.Pages.Tiles;
using Genetec.Sdk.Workspace.Services;
using Genetec.Sdk.Workspace.SharedComponents;
using Monitor = Genetec.Sdk.Workspace.Monitors.Monitor;

// This attribute associates the page with its descriptor
[Page(typeof(CameraListPageDescriptor))]
public class CameraListPage : TilePage
{
    // The view associated with this page
    private readonly CameraListPageView m_view;

    // Shared component for the tile canvas provided by the monitor
    private SharedComponent m_tileCanvas;

    public CameraListPage()
    {
        m_view = new CameraListPageView();
        m_view.CameraSelected += OnCameraSelected;
        View = m_view;
    }

    protected override void Initialize()
    {
        // Load cameras into the entity cache and populate the camera list
        LoadCameras();
    }

    protected override void OnActivated(Monitor monitor)
    {
        // Get the tile canvas shared component from the monitor
        m_tileCanvas = monitor?.SharedComponents[SharedComponents.TileCanvas].FirstOrDefault();
        if (m_tileCanvas != null)
        {
            // Attach the tile canvas to the view's tile host and connect it
            m_view.TilesHost.Content = m_tileCanvas;
            m_tileCanvas.Connect();
        }
    }

    protected override void OnDeactivated(Monitor monitor)
    {
        // Disconnect the tile canvas and release it from the view
        m_tileCanvas?.Disconnect();
        m_view.TilesHost.Content = null;
    }

    // Loads cameras from the entity cache after running a query to populate it
    private void LoadCameras()
    {
        // Create a query to fetch camera entities and populate the entity cache
        var query = (EntityConfigurationQuery)Workspace.Sdk.ReportManager.CreateReportQuery(ReportType.EntityConfiguration);
        query.EntityTypeFilter.Add(EntityType.Camera);

        // Execute the query asynchronously and then update the camera list
        Task.Factory.FromAsync(query.BeginQuery, query.EndQuery, null).ContinueWith(_ =>
        {
            List<Camera> cameras = Workspace.Sdk.GetEntities(EntityType.Camera).OfType<Camera>().ToList();
            m_view.Dispatcher.Invoke(() => m_view.SetCameras(cameras));
        });
    }

    // Called when the user selects a camera from the list
    private void OnCameraSelected(Guid cameraGuid)
    {
        // Only update the tile if the tile canvas is connected to a monitor
        if (m_tileCanvas == null)
            return;

        // Set a 1x1 tile pattern to show a single camera
        Pattern = TilePattern.Create(1, 1);

        // Build the content group for the selected camera and assign it to the tile
        IContentBuilderService builderService = Workspace.Services.Get<IContentBuilderService>();
        ContentGroup content = builderService.Build(cameraGuid);
        States[0].Content = content;
    }
}
