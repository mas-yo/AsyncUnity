using System;
using System.Collections.Generic;
using System.Linq;
using MessagePack;

namespace AsyncUnity.MasterData
{
    public record GameEntityMaster
    {
        public string Code { get; init; }
        public bool IsPlayerControlled { get; init; }
        public bool IsScriptControlled { get; init; }
        public bool ShowNameLabel { get; init; }
        public bool HasCollision { get; set; }
        public int Altitude { get; init; }
        public int Weight { get; init; }
        public string PrefabPath { get; init; }
        
        public static GameEntityMaster FromDictionary(IReadOnlyDictionary<string, string> dict) =>
            new()
            {
                Code = dict["Code"],
                IsPlayerControlled = dict["IsPlayerControlled"].Length > 0,
                IsScriptControlled = dict["IsScriptControlled"].Length > 0,
                ShowNameLabel = dict["ShowNameLabel"].Length > 0,
                HasCollision = dict["HasCollision"].Length > 0,
                Altitude = int.Parse(dict["Altitude"]),
                Weight = int.Parse(dict["Weight"]),
                PrefabPath = dict["PrefabPath"],
            };
        
    }
}