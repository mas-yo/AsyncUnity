using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using AsyncUnity.MasterData;
using AsyncUnity.Scenes;
using AsyncUnity.Scenes.GameScene;
using Cysharp.Threading.Tasks;
using MasterMemory;
using UnityEngine;
using MessagePack;
using MessagePack.Formatters;
using MessagePack.Resolvers;

namespace AsyncUnity
{
    public static class Main
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        public static void SetupMessagePackResolver()
        {
            // Create CompositeResolver
            StaticCompositeResolver.Instance.Register(new[]{
                MasterMemoryResolver.Instance, // set MasterMemory generated resolver
                StandardResolver.Instance      // set default MessagePack resolver
            });

            // Create options with resolver
            var options = MessagePackSerializerOptions.Standard.WithResolver(StaticCompositeResolver.Instance);

            // Optional: as default.
            MessagePackSerializer.DefaultOptions = options;
        }
    
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void StartMainLoop()
        {
            MainLoopAsync().Forget();
        }
    
        private static async UniTask MainLoopAsync()
        {
            var cts = new CancellationTokenSource();
            var token = cts.Token;

            while (true)
            {

                var titleResult = await TitleScene.StartAsync("", "1.0.0", token);
                //
                var masterData = LoadMasterData(token);

                // var mapCode = titleResult.stageCode;

                while(true)
                {
                    var gameResult = await GameScene.StartAsync(
                        masterData: masterData,
                        token: token
                    );

                    // switch (gameResult.ResultNext)
                    // {
                    //     case Game1Scene.ResultNext.NoStage:
                    //         mapCode = 1;
                    //         break;
                    //     case Game1Scene.ResultNext.NextStage:
                    //         mapCode++;
                    //         break;
                    //     case Game1Scene.ResultNext.Retry:
                    //         break;
                    //     default:
                    //         throw new NotImplementedException($"Unsupported ResultNext: {gameResult.ResultNext}");
                    // }
                }
                
            }
        
        }
        
        private static MemoryDatabase LoadMasterData(CancellationToken token)
        {
            // var masterData = Logics.MasterMemoryBuilder.Build(DataTableProcessor.ConvertRowsToDictionary(rows));
            return new MemoryDatabase(new DatabaseBuilder().Build());
        }


    }
    
}
