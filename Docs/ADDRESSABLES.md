# Addressable content

Foundation.Editor.Configure.Run creates default settings through GetSettings(true), registers Assets/Game/Rendering/Example.txt under sample/palette and saves. Run once per clean clone or after changing that address. Keep the local profile for the sample. Configure.Build builds content before the two-scene Windows player. Check the active target and catalog if the Play Mode lease test fails.

~~~csharp
using (var palette = await session.Assets.Load<UnityEngine.TextAsset>("sample/palette"))
{
    var value = palette.Value.text.Trim();
}
~~~

Call on Unity's main thread. Every successful load gives its caller one lease. Retain it through the last consumer, including clones using dependencies. Dispose once on exit, also when a late result arrives after cancellation. Failure releases a valid handle internally. Use a separate ReleaseInstance policy if adding InstantiateAsync. Do not cache raw assets beyond disposal.

Startup uses only the tiny English table and two style resources from UI/Resources via Unity Resources plus scene dependencies. These follow Unity's unused-resource lifecycle. The view destroys its dynamic PanelSettings. Larger localized fonts, voice and level content should use scoped leases. No remote groups, prefetch or startup catalog-wide load.
