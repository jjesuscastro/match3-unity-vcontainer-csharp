using System;
using Enums;
using UnityEngine;
using Views;

namespace Structs {
    [Serializable]
    public struct GemTypeValues {
        public GemType type;
        public GemView gemPrefab;
        public GameObject explosionPrefab;
        public Sprite gemSprite;
        public int scoreValue;
    }
}