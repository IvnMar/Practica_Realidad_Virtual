using UnityEditor;

// Ajustes de importación para los modelos de Assets/Modelos/Comedor:
// sin materiales importados (el constructor les pone los suyos) y normales suavizadas.
public class ImportadorModelosComedor : AssetPostprocessor
{
    void OnPreprocessModel()
    {
        if (!assetPath.StartsWith("Assets/Modelos/Comedor")) return;
        var imp = (ModelImporter)assetImporter;
        imp.materialImportMode = ModelImporterMaterialImportMode.None;
        imp.importNormals = ModelImporterNormals.Calculate;
        imp.normalSmoothingAngle = 50f;
        imp.globalScale = 1f;
    }
}
