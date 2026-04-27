using UnityEditor;

namespace zz.water.editor
{
    public class ZZWaterEditor
    {

        [MenuItem("Assets/Create/ZZWater/Mesh")]
        private static void CreateWaterPlaneAsset() {
            ProjectWindowUtil.CreateAssetWithContent("NewWatermesh.watermesh", "");
        }
    }
}
