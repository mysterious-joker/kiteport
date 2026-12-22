using UnityEditor;

sealed class CanopyImport : AssetPostprocessor
{
    void OnPreprocessTexture()
    {
        if(assetPath!="Assets/Resources/CanopySprays.png")return;
        var t=(TextureImporter)assetImporter;
        t.alphaIsTransparency=true;t.sRGBTexture=true;t.mipmapEnabled=true;
        t.mipMapsPreserveCoverage=true;t.alphaTestReferenceValue=.43f;
        t.textureCompression=TextureImporterCompression.Uncompressed;
        t.anisoLevel=4;
    }
}
