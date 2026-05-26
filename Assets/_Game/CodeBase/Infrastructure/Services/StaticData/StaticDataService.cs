using CodeBase.StaticData;
using UnityEngine;

namespace CodeBase.Infrastructure.Services.StaticData
{
    public class StaticDataService : IStaticDataService
    {
        private const string StaticDataGameConfigPath = "StaticData/GameConfig";

        public GameConfig GameConfig { get; private set; }

        public void LoadData()
        {
            GameConfig = Resources.Load<GameConfig>(StaticDataGameConfigPath);
        }
    }
}