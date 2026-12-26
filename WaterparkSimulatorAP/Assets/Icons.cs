using System.IO;
using System.Reflection;
using UnityEngine;

namespace WaterparkArchipelago.Assets;

public static class Icons
{
    private static Sprite _item;
    
    public static Sprite Item => _item ??= PathToSprite("item.png"); 
    private static Sprite PathToSprite(string resourceName)
    {
        var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceName);
        
        if (stream == null)
        {
            Plugin.Logger.LogError($"Undefined resource : {resourceName}");
            return null;
        }
        
        using var ms = new MemoryStream();
        stream.CopyTo(ms);
        var bytes = ms.ToArray();

        var texture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        ImageConversion.LoadImage(texture, bytes);
        texture.hideFlags = HideFlags.DontUnloadUnusedAsset;

        var sprite = Sprite.Create(
            texture,
            new Rect(0, 0, texture.width, texture.height),
            new Vector2(0.5f, 0.5f)
        );
        sprite.hideFlags = HideFlags.DontUnloadUnusedAsset;

        return sprite;
    }
}