using System;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace AsyncUnity.Core
{
    public static class Main
    {
        public enum GameLoopState
        {
            Continue,
            End,
        };
    
        public static async UniTask MainLoopAsync(Func<CancellationToken, UniTask<GameLoopState>> mainUpdateFunc)
        {
            var cts = new CancellationTokenSource();
            var token = cts.Token;

            while (true)
            {
                if (await mainUpdateFunc(token) == GameLoopState.End)
                {
                    break;
                }
            }

            cts.Cancel();

        }
        


    }
    
}
