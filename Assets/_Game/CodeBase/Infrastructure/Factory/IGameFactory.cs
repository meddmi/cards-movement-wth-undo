using CodeBase.Infrastructure.Services;
using CodeBase.Logic.HUD;
using CodeBase.Logic.Solitaire;
using UnityEngine;

namespace CodeBase.Infrastructure.Factory
{
    public interface IGameFactory : IService
    {
        Hud Hud { get; }
        SolitaireBoardController Board { get; }

        Hud CreateHUD();
        SolitaireBoardController CreateSolitaireBoard();
        CardView CreateCard(Transform parent);
        DeckView CreateDeck(Transform parent);
        Sprite GetCardSprite(string spriteName);
    }
}
