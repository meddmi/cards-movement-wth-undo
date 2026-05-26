using CodeBase.StaticData;

namespace CodeBase.Infrastructure.Services.StaticData
{
    public interface IStaticDataService : IService
    {
        GameConfig GameConfig { get; }

        void LoadData();
    }
}