using System;

namespace CodeBase.Data.Solitaire
{
    [Serializable]
    public class CardData
    {
        public int Id;
        public string FaceSpriteName;
        public string BackSpriteName;

        public CardData(int id, string faceSpriteName, string backSpriteName)
        {
            Id = id;
            FaceSpriteName = faceSpriteName;
            BackSpriteName = backSpriteName;
        }
    }
}
