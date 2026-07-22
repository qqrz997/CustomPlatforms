using System.Linq;
using System.Reflection;

using CustomFloorPlugin.Configuration;
using CustomFloorPlugin.PlatformManagement;
using JetBrains.Annotations;

using UnityEngine;

using Zenject;


namespace CustomFloorPlugin.Installers;

[UsedImplicitly]
internal class AppInstaller : Installer
{
    private readonly Assembly _assembly;
    private readonly PluginConfig _config;
    private readonly MirrorRendererSO _mirrorRenderer;
    private readonly BoolSO _postProcessEnabled;

    public AppInstaller(Assembly assembly, PluginConfig config)
    {
        _assembly = assembly;
        _config = config;
        _mirrorRenderer = Resources.FindObjectsOfTypeAll<MirrorRendererSO>().First();
        _postProcessEnabled = Resources.FindObjectsOfTypeAll<MainEffectContainerSO>().First()._postProcessEnabled;
    }

    public override void InstallBindings()
    {
        Container.BindInstance(_config).AsSingle();
        Container.BindInstance(_mirrorRenderer).AsSingle().IfNotBound();
        Container.BindInstance(_postProcessEnabled).WithId("PostProcessEnabled").AsSingle().IfNotBound();
        var customPlatformsRoot = new GameObject("CustomPlatforms");
        Object.DontDestroyOnLoad(customPlatformsRoot);
        Container.BindInstance(customPlatformsRoot.transform).WithId("CustomPlatforms").AsSingle();
        Container.Bind<MaterialSwapper>().AsSingle();
        Container.BindInterfacesAndSelfTo<GameAssets>().AsSingle();
        
        Container.Bind<AssetLoader>().AsSingle().WithArguments(_assembly);
        Container.Bind<PlatformLoader>().AsSingle();
        
        Container.BindInterfacesAndSelfTo<PlatformManager>().AsSingle();
        Container.BindInterfacesTo<ConnectionManager>().AsSingle();
    }
}