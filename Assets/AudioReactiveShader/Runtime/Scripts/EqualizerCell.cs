using UnityEngine;
using UnityEngine.UI;

namespace AudioReactiveShader
{
    public class EqualizerCell : MonoBehaviour
    {
        private const float DEFAULT_LIT_ALPHA = 1f;
        private const float DEFAULT_UNLIT_ALPHA = 0f;

        private Image image;
        private Color baseColor;

        public Image Image
        {
            get { return this.image; }
        }

        public Color BaseColor
        {
            get { return this.baseColor; }
            set { this.baseColor = value; }
        }

        private void Awake()
        {
            this.image = GetComponent<Image>();
        }

        public void SetLit(bool lit, float litAlpha = DEFAULT_LIT_ALPHA, float unlitAlpha = DEFAULT_UNLIT_ALPHA)
        {
            Color color = this.baseColor;
            if (lit)
            {
                color.a = litAlpha;
            }
            else
            {
                color.a = unlitAlpha;
            }
            this.image.color = color;
        }

        public void SetColorOverride(Color color)
        {
            this.image.color = color;
        }

        public void RestoreBaseColor()
        {
            Color color = this.baseColor;
            color.a = this.image.color.a;
            this.image.color = color;
        }
    }
}