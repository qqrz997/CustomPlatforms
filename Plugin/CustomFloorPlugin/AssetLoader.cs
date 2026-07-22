using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using CustomFloorPlugin.Helpers;
using CustomFloorPlugin.Models;
using IPA.Utilities;
using JetBrains.Annotations;
using SiraUtil.Logging;
using UnityEngine;
using Zenject;


namespace CustomFloorPlugin;

/// <summary>
/// Loads all images
/// </summary>
[UsedImplicitly]
public class AssetLoader
{
    private readonly Transform _anchor;
    private readonly DiContainer _container;
    private readonly Assembly _assembly;
    private readonly MaterialSwapper _materialSwapper;

    public AssetLoader(
        DiContainer container, 
        Assembly assembly, 
        [Inject(Id = "CustomPlatforms")] Transform anchor,
        MaterialSwapper materialSwapper)
    {
        _anchor = anchor;
        _container = container;
        _assembly = assembly;
        _materialSwapper = materialSwapper;
    }

    /// <summary>
    /// The cover for the default platform
    /// </summary>
    internal Sprite DefaultPlatformCover => _defaultPlatformCover ??= CreateSpriteFromEmbeddedResource("CustomFloorPlugin.Assets.LvlInsaneCover.png");
    private Sprite? _defaultPlatformCover;

    internal Sprite RandomPlatformCover => _randomPlatformCover ??= CreateSpriteFromEmbeddedResource("CustomFloorPlugin.Assets.QuestionMarkIcon.png");
    private Sprite? _randomPlatformCover;

    /// <summary>
    /// The cover used for all platforms normally missing one
    /// </summary>
    internal Sprite FallbackCover => _fallbackCover ??= CreateSpriteFromEmbeddedResource("CustomFloorPlugin.Assets.FeetIcon.png");
    private Sprite? _fallbackCover;

    /// <summary>
    /// Multiplayer light effects
    /// </summary>
    internal LightEffects MultiplayerLightEffects => _lightEffects ??= CreateLightEffects();
    private LightEffects? _lightEffects;

    private Sprite CreateSpriteFromEmbeddedResource(string resourcePath)
    {
        using Stream stream = GetEmbeddedResource(resourcePath);
        return stream.ReadTexture2D().ToSprite();
    }

    private LightEffects CreateLightEffects()
    {
        GameObject lightEffects = new("LightEffects");
        lightEffects.transform.SetParent(_anchor);
        return lightEffects.AddComponent<LightEffects>();
    }

    private Stream GetEmbeddedResource(string name) => _assembly.GetManifestResourceStream(name)!;

    /// <summary>
    /// Replacement for the missing light effects in multiplayer games
    /// </summary>
    internal class LightEffects : MonoBehaviour, INotifyPlatformEnabled, INotifyPlatformDisabled
    {
        private SimpleColorSO _simpleLightColor0 = null!;
        private SimpleColorSO _simpleLightColor1 = null!;
        private SimpleColorSO _simpleHighlightColor0 = null!;
        private SimpleColorSO _simpleHighlightColor1 = null!;
        private SimpleColorSO _simpleLightColor0Boost = null!;
        private SimpleColorSO _simpleLightColor1Boost = null!;
        private SimpleColorSO _simpleHighlightColor0Boost = null!;
        private SimpleColorSO _simpleHighlightColor1Boost = null!;

        private void Awake()
        {
            _simpleLightColor0 = ScriptableObject.CreateInstance<SimpleColorSO>();
            _simpleLightColor1 = ScriptableObject.CreateInstance<SimpleColorSO>();
            _simpleHighlightColor0 = ScriptableObject.CreateInstance<SimpleColorSO>();
            _simpleHighlightColor1 = ScriptableObject.CreateInstance<SimpleColorSO>();
            _simpleLightColor0Boost = ScriptableObject.CreateInstance<SimpleColorSO>();
            _simpleLightColor1Boost = ScriptableObject.CreateInstance<SimpleColorSO>();
            _simpleHighlightColor0Boost = ScriptableObject.CreateInstance<SimpleColorSO>();
            _simpleHighlightColor1Boost = ScriptableObject.CreateInstance<SimpleColorSO>();
        }

        private BeatmapCallbacksController _beatmapCallbacksController = null!;
        private LightWithIdManager _lightWithIdManager = null!;
        private ColorScheme _colorScheme = null!;

        private LightSwitchEventEffect[]? _lightSwitchEventEffects;

        [Inject]
        public void Construct(BeatmapCallbacksController beatmapCallbacksController, LightWithIdManager lightWithIdManager, ColorScheme colorScheme)
        {
            _beatmapCallbacksController = beatmapCallbacksController;
            _lightWithIdManager = lightWithIdManager;
            _colorScheme = colorScheme;
        }

        public void PlatformEnabled(DiContainer container)
        {
            container.Inject(this);
            gameObject.SetActive(false);
            List<ILightWithId>?[] lights = _lightWithIdManager._lights;
            if (_lightSwitchEventEffects == null)
            {
                Color normalColor = new(1f, 1f, 1f, 0.7490196f);
                Color boostColor = new(1f, 1f, 1f, 0.8f);
                Color highlightColor = new(1f, 1f, 1f, 1f);
                _lightSwitchEventEffects = new LightSwitchEventEffect[5];
                for (int i = 0; i < _lightSwitchEventEffects.Length; i++)
                {
                    lights[i] ??= [];
                    _lightSwitchEventEffects[i] = container.InstantiateComponent<LightSwitchEventEffect>(gameObject);
                    _lightSwitchEventEffects[i].SetField("_lightsID", i + 1);
                    _lightSwitchEventEffects[i]._event = (BasicBeatmapEventType)i;
                    _lightSwitchEventEffects[i]._lightColor0 = CreateMultipliedColorSO(_simpleLightColor0, normalColor);
                    _lightSwitchEventEffects[i]._lightColor1 = CreateMultipliedColorSO(_simpleLightColor1, normalColor);
                    _lightSwitchEventEffects[i]._highlightColor0 = CreateMultipliedColorSO(_simpleHighlightColor0, highlightColor);
                    _lightSwitchEventEffects[i]._highlightColor1 = CreateMultipliedColorSO(_simpleHighlightColor1, highlightColor);
                    _lightSwitchEventEffects[i]._lightColor0Boost = CreateMultipliedColorSO(_simpleLightColor0Boost, boostColor);
                    _lightSwitchEventEffects[i]._lightColor1Boost = CreateMultipliedColorSO(_simpleLightColor1Boost, boostColor);
                    _lightSwitchEventEffects[i]._highlightColor0Boost = CreateMultipliedColorSO(_simpleHighlightColor0Boost, highlightColor);
                    _lightSwitchEventEffects[i]._highlightColor1Boost = CreateMultipliedColorSO(_simpleHighlightColor1Boost, highlightColor);
                }
            }
            else
            {
                for (int i = 0; i < _lightSwitchEventEffects.Length; i++)
                {
                    lights[_lightSwitchEventEffects[i].lightsId] ??= [];
                    _lightSwitchEventEffects[i].SetField("_beatmapCallbacksController", _beatmapCallbacksController);
                    _lightSwitchEventEffects[i].SetField("_lightManager", _lightWithIdManager);
                    _lightSwitchEventEffects[i].SetColor(Color.clear);
                    _lightSwitchEventEffects[i].Start();
                }
            }

            _simpleLightColor0.SetColor(_colorScheme.environmentColor0);
            _simpleLightColor1.SetColor(_colorScheme.environmentColor1);
            _simpleHighlightColor0.SetColor(_colorScheme.environmentColor0);
            _simpleHighlightColor1.SetColor(_colorScheme.environmentColor1);
            _simpleLightColor0Boost.SetColor(_colorScheme.environmentColor0Boost);
            _simpleLightColor1Boost.SetColor(_colorScheme.environmentColor1Boost);
            _simpleHighlightColor0Boost.SetColor(_colorScheme.environmentColor0Boost);
            _simpleHighlightColor1Boost.SetColor(_colorScheme.environmentColor1Boost);
            gameObject.SetActive(true);
        }

        public void PlatformDisabled()
        {
            if (_lightSwitchEventEffects == null) return;
            foreach (LightSwitchEventEffect lse in _lightSwitchEventEffects)
                lse.OnDestroy();
            gameObject.SetActive(false);
        }

        private static MultipliedColorSO CreateMultipliedColorSO(SimpleColorSO simpleColor, Color color)
        {
            MultipliedColorSO multipliedColor = ScriptableObject.CreateInstance<MultipliedColorSO>();
            multipliedColor._baseColor = simpleColor;
            multipliedColor._multiplierColor = color;
            return multipliedColor;
        }
    }
}