// using System;
// using System.Collections.Generic;
// using System.Threading;
// using Cysharp.Threading.Tasks;
// using AsyncUnity.Views;
//
// namespace AsyncUnity.Scenes.GameScene
// {
//     public static class Game
//     {
//
//         public static async UniTask SetupGameAsync(
//             EnvironmentAccessor environmentAccessor,
//             Action setRetryFunc,
//             Action setNextStageFunc,
//             CancellationToken token)
//         {
//             var clearVfx = await ClearVfx.CreateAsync();
//
//             // var gameLuaState = Scripting.CreateLuaState();
//             // var gameEventListeners = new List<GameEventListener>();
//             // gameLuaState.SetupBasicFunctions(
//             //     environmentAccessor,
//             //     (l) => gameEventListeners.Add(l)
//             // );
//             //
//             // var startScriptPath = Scripting.CalcScriptFilePath(stageName, "Game");
//             // var updateScriptPaths = Scripting.CalcUpdateScriptFilePaths(stageName, "Game").ToArray();
//             // gameLuaState.SetupStartUpdateFunctions(startScriptPath, isGameStartedFunc, gameEventListeners, token);
//
//
//             // await gameLuaState.StartScriptAsync(startScriptPath, gameEventListeners, token);
//
//         }
//         
//     }
// }