using System.Threading.Tasks;
using CustomFloorPlugin.Helpers;
using CustomFloorPlugin.Models;

namespace CustomFloorPlugin.PlatformManagement;

internal sealed class MenuEnvironmentHider : IEnvironmentHider
{
    private readonly PlatformManager _platformManager;
    private readonly IEnvironmentObjectSource _environmentObjectSource;
    private readonly PlayersPlaceManager _playersPlaceManager;
    
    public MenuEnvironmentHider(
        PlatformManager platformManager,
        IEnvironmentObjectSource environmentObjectSource,
        PlayersPlaceManager playersPlaceManager)
    {
        _platformManager = platformManager;
        _environmentObjectSource = environmentObjectSource;
        _playersPlaceManager = playersPlaceManager;
    }

    public async Task HideObjectsForPlatform(CustomPlatform platform)
    {
        await _environmentObjectSource.InitializationTask;
        
        // Show the environment only when there is no custom platform
        bool isCustomPlatform = _platformManager.DefaultPlatform != platform;
        _environmentObjectSource.AlwaysHide.SetActive(!isCustomPlatform);
        
        _playersPlaceManager.SetActive(isCustomPlatform && !platform.hideDefaultPlatform);
    }
}