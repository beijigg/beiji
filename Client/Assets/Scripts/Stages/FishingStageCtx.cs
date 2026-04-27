

using System.Threading.Tasks;
using asap.core;

namespace game
{
    public class FishingStageCtx : GContext
    {
        protected override async Task SetupAsync()
        {
#if UNITY_EDITOR
            var container = GContext.container;
            var userService = container.Resolve<IUserService>();
            if(!userService.IsLogin)
            {
                await InternalEditorBoost.Boost();
                await userService.Login(null);
            }
#endif
            await Awaiters.NextFrame;
        }
    }
}
