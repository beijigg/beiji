using System.Threading.Tasks;
using asap.core;
using UnityEngine.SceneManagement;

namespace game
{
    public class QuitStage : AStage
    {
        public static  bool Logout {get; set;}

        protected override void OnDestroy() { }

        protected override async Task RequestNextAct(string actId)
        {
            await SceneManager.LoadSceneAsync("PreBoot", LoadSceneMode.Single);
        }
    }
}
