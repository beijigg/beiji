//using UnityEditor;
//using UnityEditor.Localization;
//using UnityEditor.SceneManagement;
//using UnityEngine;
//using UnityEngine.Localization;
//using UnityEngine.Localization.PropertyVariants;
//using UnityEngine.Localization.Settings;

//[InitializeOnLoad]
//public class PrefabSaveListener
//{
//    static PrefabSaveListener()
//    {
//        // 监听 Prefab 保存事件
//        PrefabStage.prefabSaving += OnPrefabSaving;
//    }

//    private static void OnPrefabSaving(GameObject gameObject)
//    {
//        // 在保存前执行逻辑
//        BeforeSaveLogic(gameObject);
//    }

//    private static void BeforeSaveLogic(GameObject obj)
//    {
//        Locale locale = LocalizationSettings.AvailableLocales.GetLocale("en");
//        GameObjectLocalizer[] list = obj.GetComponentsInChildren<GameObjectLocalizer>(true);
//        foreach (var localizer in list)
//        {
//            // 重置本地化设置
//            try
//            {
//                localizer.ApplyLocaleVariant(locale).WaitForCompletion();
//            }
//            catch
//            {
//                Debug.LogError($"Error applying locale variant: {localizer.gameObject.name} ");
//            }
//        }
//        Debug.Log($"Prefab '{obj.name}' is being saved. Resetting localization settings.");
//    }
//}
