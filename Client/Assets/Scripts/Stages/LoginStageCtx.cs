
using System.Threading.Tasks;
using asap.core;

namespace game
{
    public class LoginStageCtx : GContext
    {
        protected override async Task SetupAsync()
        {
#if UNITY_EDITOR
            UnityEngine.Debug.Log("<color=orange>LoginStageCtx Setup</color>");
            var container = GContext.container;
            var config = container.Resolve<IConfig>();
            if(config.Get<string>(GConstant.K_PlayFab_Title, string.Empty) == string.Empty)
            {
                await InternalEditorBoost.Boost();
            }
#endif
            await Awaiters.NextFrame;
        }
    }
}
