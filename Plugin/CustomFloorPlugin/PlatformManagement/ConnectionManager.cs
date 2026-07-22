using System;
using SiraUtil.Logging;
using SongCore;
using Zenject;

namespace CustomFloorPlugin.PlatformManagement;

/// <summary>
/// Responsible for downloading platforms from custom levels that require a custom platform, and disabling custom
/// platforms on levels that require Cinema.
/// </summary>
internal class ConnectionManager : IInitializable, IDisposable
{
    private readonly SiraLog _siraLog;
    private readonly PlatformManager _platformManager;
    private readonly CapabilityRegistry _capabilityRegistry;

    public ConnectionManager(SiraLog siraLog, PlatformManager platformManager, CapabilityRegistry capabilityRegistry)
    {
        _siraLog = siraLog;
        _platformManager = platformManager;
        _capabilityRegistry = capabilityRegistry;
    }

    public void Initialize()
    {
        // todo - cinema will not be available on this version of beat saber until a rewrite is made or let's hope
        //      - that the theatre devs come up with an idea to get around this dependency if they haven't already
        // if (InstalledMods.Cinema)
        // {
        //     InitializeCinemaConnection();
        // }
        if (InstalledMods.SongCore)
        {
            InitializeSongCoreConnection();
        }
    }

    public void Dispose()
    {
        // todo - cinema
        // if (InstalledMods.Cinema)
        //     DisposeCinemaConnection();
        if (InstalledMods.SongCore)
            DisposeSongCoreConnection();
    }

    // IMPORTANT !!!
    // Make sure to check SongCore and Cinema respectively are installed before calling the following methods
    private void InitializeSongCoreConnection() => _capabilityRegistry.Register("Custom Platforms");
    private void DisposeSongCoreConnection() => _capabilityRegistry.Unregister("Custom Platforms");
    
    // todo - cinema
    // private void InitializeCinemaConnection() => BeatSaberCinema.Events.AllowCustomPlatform += OnCinemaEvent;
    // private void DisposeCinemaConnection() => BeatSaberCinema.Events.AllowCustomPlatform -= OnCinemaEvent;

    // private void OnCinemaEvent(bool allowPlatform)
    // {
    //     if (!allowPlatform)
    //     {
    //         // Setting this will make the platform spawner use the default platform
    //         _siraLog.Debug("Setting platform to default for Cinema.");
    //         _platformManager.APIRequestedPlatform = _platformManager.DefaultPlatform;
    //     }
    // }
}