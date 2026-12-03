
using SFML.Graphics;
using SFML.System;

namespace CoreLogic
{
    public class VisualSprite
    {
        public Texture Texture { get; set; }
        public Sprite Sprite { get; set; }
        public IntRect IntRect { get; set; }

        public Color? Color { get; set; } = null;

        public static int RequiredSizeX { get; set; } = 40; // 10 * 4 = 40
        public static int RequiredSizeY { get; set; } = 56; // 14 * 4 = 56

        public VisualSprite(string filePath, IntRect intrect)
        {
            IntRect = intrect;
            Texture = CreateTexture_(filePath);
            Sprite = CreateSprite_();
        }

        public VisualSprite(string filePath, IntRect intrect, int sizeX, int sizeY)
        {
            IntRect = intrect;
            Texture = CreateTexture_(filePath);
            Sprite = new Sprite(Texture);
            Sprite.TextureRect = IntRect;
            Sprite.Scale = new Vector2f(sizeX, sizeY);
        }

        public VisualSprite(string filePath, IntRect intrect, Color color)
        {
            IntRect = intrect;
            Color = new Color(color);
            Texture = CreateTexture_(filePath);
            Sprite = CreateSprite_();
        }

        private Texture CreateTexture_(string filePath)
        {
            var image = new Image(filePath);
            image.CreateMaskFromColor(new Color(186, 254, 202));

            return new Texture(image);
        }

        private Sprite CreateSprite_()
        {
            var sprite = new Sprite(Texture);
            sprite.TextureRect = IntRect;
            if (Color != null)
                sprite.Color = (Color)Color;
            sprite.Scale = new Vector2f(RequiredSizeX / sprite.GetLocalBounds().Width, RequiredSizeY / sprite.GetLocalBounds().Height);

            return sprite;
        }
    }
}
