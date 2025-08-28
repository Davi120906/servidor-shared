using Microsoft.Xna.Framework;

namespace Asteroides.Shared.Utils
{
    public static class Extensions
    {
        /// <summary>
        /// Converte um Vector2 do MonoGame em uma struct simples (para rede).
        /// </summary>
        public static Vec2 ToVec2(this Vector2 v)
        {
            return new Vec2 { X = v.X, Y = v.Y };
        }

        /// <summary>
        /// Converte uma struct simples em Vector2 do MonoGame.
        /// </summary>
        public static Vector2 ToVector2(this Vec2 v)
        {
            return new Vector2(v.X, v.Y);
        }
    }

    /// <summary>
    /// Struct leve para transportar coordenadas pela rede.
    /// </summary>
    public struct Vec2
    {
        public float X { get; set; }
        public float Y { get; set; }
    }
}
