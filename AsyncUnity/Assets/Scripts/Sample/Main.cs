using UnityEngine;
using AsyncUnity;
using Cysharp.Threading.Tasks;

namespace AsyncUnity.Sample
{
    public static class MainGame
    {
            
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void StartMainLoop()
        {
            Main.MainLoopAsync(async (c) =>
            {
                return Main.GameLoopState.Continue;
            }).Forget();
        }

        
    }
}