using UnityEngine;
using UnityEditor;

public class ImportProcessor : AssetPostprocessor
{
    void OnPreprocessModel()
    {
        ModelImporter importer = assetImporter as ModelImporter;
        importer.materialImportMode = ModelImporterMaterialImportMode.None;
    }
}