using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using AsyncUnity.MasterData;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.Linq;
using AsyncUnity.Scenes.Game1;
using AsyncUnity.Views;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

namespace AsyncUnity.Scenes.GameScene
{
    public static class GameScene
    {

        public enum ResultNext
        {
            NoStage,
            NextStage,
            Retry,
        }
        public struct Result
        {
            public ResultNext ResultNext;
        }



        public static async UniTask<Result> StartAsync(
            CancellationToken token
        )
        {

            var tokenSource = CancellationTokenSource.CreateLinkedTokenSource(token);
            

            
            await SceneManager.LoadSceneAsync("GameScene", LoadSceneMode.Single);

            var camera = await GameCamera.CreateAsync();

            var retry = false;
            var nextStage = false;
            
            var gameResult = new Result
            {
                ResultNext = ResultNext.NextStage
            };


            await Game.SetupGameAsync(
                environmentAccessor,
                () => retry = true,
                () => nextStage = true,
                tokenSource.Token);


            foreach (var e in entityContainer.EnumerateEntities())
            {
                await e.StartAsync(environmentAccessor, token);
            }
            
            await foreach (var _ in UniTaskAsyncEnumerable.EveryUpdate())
            {
                foreach (var e in entityContainer.EnumerateEntities())
                {
                    e.ClearEvents();
                    foreach (var otherEntity in entityContainer.EnumerateNeighborEntities(e.View.GridPosition, 2))
                    {
                        e.UpdateEvents(otherEntity);
                    }
                }
                foreach (var e in entityContainer.EnumerateEntities())
                { 
                    e.UpdatePhysics(entityContainer.EnumerateNeighborEntities(e.View.GridPosition, 2));
                }


                foreach (var e in entityContainer.EnumerateEntities())
                {
                    if (e.View.PreviousGridPosition != e.View.GridPosition)
                    {
                        entityContainer.MoveEntityPosition(e.View.PreviousGridPosition, e.View.GridPosition, e);
                    }
                }

                if (Keyboard.current.escapeKey.isPressed || nextStage)
                {
                    break;
                }
                if (Keyboard.current.rKey.isPressed || retry)
                {
                    gameResult.ResultNext = ResultNext.Retry;
                    break;
                }
                // if (Keyboard.current.eKey.isPressed || openScriptFolder)
                // {
                //     Scripting.OpenScriptDirectory(stageName);
                //     openScriptFolder = false;
                // }

            }
            
            tokenSource.Cancel();

            return gameResult;
        }
        
    }
}