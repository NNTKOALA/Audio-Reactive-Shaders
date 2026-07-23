using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace AudioReactiveShader
{
    public class TrackButtonUI : MonoBehaviour
    {
        private const string LOG_TAG = "[TrackButtonUI]";
        private const string MISSING_LABEL_WARNING = "Not found TMP_Text";

        [SerializeField] private TMP_Text labelTmp;

        private Button button;
        private bool isInitialized;

        public Button Button
        {
            get { return this.button; }
        }

        private void Awake()
        {
            this.EnsureInitialized();
        }

        public void SetLabel(string text)
        {
            this.EnsureInitialized();

            if (this.labelTmp != null)
            {
                this.labelTmp.text = text;
            }
        }

        public void SetOnClick(System.Action callback)
        {
            this.EnsureInitialized();
            this.button.onClick.RemoveAllListeners();
            this.button.onClick.AddListener(() =>
            {
                if (callback != null)
                {
                    callback.Invoke();
                }
            });
        }

        private void EnsureInitialized()
        {
            if (this.isInitialized)
            {
                return;
            }

            this.button = GetComponent<Button>();

            if (this.labelTmp == null)
            {
                this.labelTmp = GetComponentInChildren<TMP_Text>(true);
            }

            if (this.labelTmp == null)
            {
                Debug.LogWarning(string.Format("{0} '{1}' {2}", LOG_TAG, this.name, MISSING_LABEL_WARNING));
            }

            this.isInitialized = true;
        }
    }
}