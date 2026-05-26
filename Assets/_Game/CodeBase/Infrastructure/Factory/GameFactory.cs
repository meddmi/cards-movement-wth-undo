using CodeBase.Infrastructure.Services.AssetsManagement;
using CodeBase.Infrastructure.Services.PersistentProgress;
using CodeBase.Infrastructure.Services.StaticData;
using CodeBase.Logic.HUD;
using CodeBase.Logic.Solitaire;
using System.Collections.Generic;
using UnityEngine;

namespace CodeBase.Infrastructure.Factory
{
    public class GameFactory : IGameFactory
    {
        private readonly IAssetsProvider _assetsProvider;
        private readonly IPersistentProgressService _persistentProgressService;
        private readonly IStaticDataService _staticDataService;
        
        private Dictionary<string, Sprite> _cardSprites;

        public Hud Hud { get; private set; }
        public SolitaireBoardController Board { get; private set; }

        public GameFactory(
            IPersistentProgressService persistentProgressService,
            IAssetsProvider assetsProvider, 
            IStaticDataService staticDataService)
        {
            _persistentProgressService = persistentProgressService;
            _assetsProvider = assetsProvider;
            _staticDataService = staticDataService;
        }

        public Hud CreateHUD()
        {
            Hud = _assetsProvider.Instantiate<Hud>(AssetsPath.HudPrefabPath);
            Hud.Construct();

            return Hud;
        }

        public SolitaireBoardController CreateSolitaireBoard()
        {
            GameObject boardObject = new("SolitaireBoardController");
            Board = boardObject.AddComponent<SolitaireBoardController>();
            int undoCapacity = Mathf.Max(1, _staticDataService.GameConfig.UndoMaxAmount);
            Board.Construct(Hud, _persistentProgressService.GameModel, undoCapacity, this, Camera.main);

            return Board;
        }

        public CardView CreateCard(Transform parent)
        {
            return _assetsProvider.Instantiate<CardView>(AssetsPath.CardPrefabPath, parent);
        }

        public DeckView CreateDeck(Transform parent)
        {
            return _assetsProvider.Instantiate<DeckView>(AssetsPath.DeckPrefabPath, parent);
        }

        public Sprite GetCardSprite(string spriteName)
        {
            if (string.IsNullOrEmpty(spriteName))
                return null;

            EnsureCardSpritesLoaded();
            return _cardSprites.TryGetValue(spriteName, out Sprite sprite)
                ? sprite
                : null;
        }

        private void EnsureCardSpritesLoaded()
        {
            if (_cardSprites != null)
                return;

            _cardSprites = new Dictionary<string, Sprite>();
            Sprite[] sprites = Resources.LoadAll<Sprite>(AssetsPath.DeckSpritesResourcePath);

            foreach (Sprite sprite in sprites)
                _cardSprites[sprite.name] = sprite;
        }
    }
}
