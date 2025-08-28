using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace Asteroides.Shared.Models
{
    [Serializable]
    public class GameState
    {
        public List<NaveData> Naves { get; set; } = new();
        public List<TiroData> Tiros { get; set; } = new();
        public List<AsteroideData> Asteroides { get; set; } = new();
        public int Pontuacao { get; set; }
    }

    [Serializable]
    public class NaveData
    {
        public int PlayerId { get; set; }
        public Vector2 Posicao { get; set; }
        public bool IsAlive { get; set; }
    }

    [Serializable]
    public class TiroData
    {
        public float X { get; set; }
        public float Y { get; set; }
    }

    [Serializable]
    public class AsteroideData
    {
        public float X { get; set; }
        public float Y { get; set; }
        public float Raio { get; set; }
    }
}