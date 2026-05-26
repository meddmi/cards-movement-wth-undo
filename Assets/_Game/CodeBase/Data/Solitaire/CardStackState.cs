using System;
using System.Collections.Generic;

namespace CodeBase.Data.Solitaire
{
    [Serializable]
    public class CardStackState
    {
        public List<CardData> Cards = new();

        public bool HasCards => Cards.Count > 0;
        public CardData TopCard => HasCards ? Cards[^1] : null;
    }
}
