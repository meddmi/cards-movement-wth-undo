using System;
using UnityEngine;

namespace CodeBase.StaticData
{
    [CreateAssetMenu(fileName = "GameConfig", menuName = "Static Data/GameConfig")]
    public class GameConfig : ScriptableObject
    {
        public int UndoMaxAmount = 10;
    }
}