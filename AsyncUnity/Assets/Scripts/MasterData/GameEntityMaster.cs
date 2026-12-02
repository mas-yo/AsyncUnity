using System;
using System.Collections.Generic;
using System.Linq;
using MasterMemory;
using MessagePack;

namespace AsyncUnity.MasterData
{
    [MemoryTable("GameEntityMaster"), MessagePackObject(false)]
    public record GameEntityMaster
    {
        [PrimaryKey]
        [Key(0)]
        public string Code { get; init; }
        [Key(1)]
        
        public bool IsPlayerControlled { get; init; }
        [Key(2)]
        public bool IsScriptControlled { get; init; }
        [Key(3)]
        public bool ShowNameLabel { get; init; }
        [Key(4)]
        public bool HasCollision { get; set; }
        [Key(5)] 
        public int Altitude { get; init; }
        [Key(6)] 
        public int Weight { get; init; }
        [Key(7)]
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