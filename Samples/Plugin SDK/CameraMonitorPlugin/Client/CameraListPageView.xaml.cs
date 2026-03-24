// Copyright 2025 Genetec Inc.
// Licensed under the Apache License, Version 2.0

namespace Genetec.Dap.CodeSamples.Client;

using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Genetec.Sdk.Entities;
using Microsoft.Win32;

public partial class CameraListPageView
{
    // Event raised when the user selects a camera from the list
    public event Action<Guid> CameraSelected;

    public CameraListPageView()
    {
        InitializeComponent();
    }

    // Exposes the tile host ContentPresenter so the page can assign the tile canvas to it
    public ContentPresenter TilesHost => m_tilesHost;

    // Populates the camera list with the provided cameras
    public void SetCameras(IReadOnlyList<Camera> cameras)
    {
        m_cameraList.ItemsSource = cameras;
    }

    // Handles camera selection changes in the ListBox
    private void OnCameraSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (m_cameraList.SelectedItem is Camera camera)
        {
            // Hide the placeholder text when a camera is selected
            m_placeholder.Visibility = Visibility.Collapsed;

            // Notify the page that a camera was selected
            CameraSelected?.Invoke(camera.Guid);
        }
    }

    // Handles the "Export Frame" context menu item click
    private void OnExportFrameClicked(object sender, RoutedEventArgs e)
    {
        // Ensure there is content to capture
        if (m_tilesHost.Content == null)
        {
            MessageBox.Show(
                "No camera is currently displayed. Please select a camera from the list first.",
                "Export Frame",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
            return;
        }

        // Prompt the user for a save location
        var saveDialog = new SaveFileDialog
        {
            Title = "Export Frame",
            Filter = "JPEG Image (*.jpg)|*.jpg|PNG Image (*.png)|*.png",
            FileName = $"frame_{DateTime.Now:yyyyMMdd_HHmmss}",
            DefaultExt = ".jpg"
        };

        if (saveDialog.ShowDialog() != true)
            return;

        try
        {
            // Capture the current visual of the tile host using WPF rendering
            // Note: Hardware-accelerated video content may appear black in the captured image.
            // In that case, use the Platform SDK ThumbnailQuerySample to retrieve camera thumbnails.
            var bitmap = new RenderTargetBitmap(
                (int)m_tileContainer.ActualWidth,
                (int)m_tileContainer.ActualHeight,
                96, 96,
                PixelFormats.Pbgra32);

            bitmap.Render(m_tileContainer);

            // Encode and save the bitmap in the chosen format
            BitmapEncoder encoder = Path.GetExtension(saveDialog.FileName).ToLowerInvariant() == ".png"
                ? new PngBitmapEncoder()
                : new JpegBitmapEncoder { QualityLevel = 90 };

            encoder.Frames.Add(BitmapFrame.Create(bitmap));

            using FileStream stream = File.OpenWrite(saveDialog.FileName);
            encoder.Save(stream);

            MessageBox.Show(
                $"Frame exported successfully to:\n{saveDialog.FileName}",
                "Export Frame",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Failed to export frame: {ex.Message}",
                "Export Frame",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }
}
