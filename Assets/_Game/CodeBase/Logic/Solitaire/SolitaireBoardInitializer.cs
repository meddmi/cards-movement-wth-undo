using CodeBase.Data;
using CodeBase.Data.Solitaire;

namespace CodeBase.Logic.Solitaire
{
    public class SolitaireBoardInitializer
    {
        private const string DefaultBackSpriteName = "Back_D1_1";

        public void Initialize(GameModel gameModel)
        {
            gameModel.CleanUp();
            gameModel.AddStack(CreateStack(
                (1, "Deck01_0"),
                (4, "Deck01_24")));
            gameModel.AddStack(CreateStack(
                (7, "Deck01_48"),
                (10, "Deck01_37")));
            gameModel.AddStack(CreateStack(
                (13, "Deck01_26"),
                (12, "Deck01_11")));
            gameModel.PublishChanged();
        }

        private static CardStackState CreateStack(params (int id, string faceSpriteName)[] cards)
        {
            CardStackState stack = new();

            foreach ((int id, string faceSpriteName) in cards)
                stack.Cards.Add(new CardData(id, faceSpriteName, DefaultBackSpriteName));

            return stack;
        }
    }
}
