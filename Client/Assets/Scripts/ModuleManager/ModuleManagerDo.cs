using asap.core;

namespace ModuleManager
{
    public partial class ModuleManager :IManager
    {
        public void RegisterAllManager()
        {
            // GContext.container.Register<DiggingGameManager>().AsSingleton();
        }
        public void RegisterAllModel()
        {
            // RegisterMoudle(new DiggingGameModel());
        }
        
    }
}