using Neuston.UnusedAssetFinder;
using System.Collections.Generic;

public class UnusedAssetConfig : IUnusedAssetConfiguration
{
    public void FilterAssetPaths(List<string> assetPaths)
    {
        assetPaths.RemoveAll(path => path.Contains("Blinktool"));
        assetPaths.RemoveAll(path => path.Contains("Assets/Skrypty"));
        assetPaths.RemoveAll(path => path.Contains("Assets/Moje sceny"));
        assetPaths.RemoveAll(path => path.Contains("Assets/Scenes"));
        assetPaths.RemoveAll(path => path.Contains("Assets/Settings"));
        assetPaths.RemoveAll(path => path.Contains("Assets/Shadery"));
    }
}