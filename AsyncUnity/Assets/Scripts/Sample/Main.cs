using UnityEngine;
using AsyncUnity;
using AsyncUnity.Core;
using Cysharp.Threading.Tasks;

namespace AsyncUnity.Sample
{
    public static class MainGame
    {
            
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void StartMainLoop()
        {
            Main.MainLoopAsync(async (token) =>
            {
                // await DebugStartScene.StartAsync(token);
                // await TitleScene.StartAsync(token);
                await GameScene.StartAsync(token);
                return Main.GameLoopState.Continue;
            }).Forget();
        }

        
    }
}