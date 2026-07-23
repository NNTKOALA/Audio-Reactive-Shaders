using UnityEngine;

namespace AudioReactiveShader
{
    public class AudioSpectrumProvider : MonoBehaviour
    {
        [Header("Source")]
        [SerializeField] private AudioSource audioSource;

        [Header("Spectrum")]
        [SerializeField] private int sampleSize = 512;
        [SerializeField] private FFTWindow fftWindow = FFTWindow.BlackmanHarris;

        [Header("Bands")]
        [SerializeField] private int bandCount = 16;
        [SerializeField] private float amplifyFactor = 60f;

        [Header("Damping")]
        [SerializeField] private float attackSpeed = 20f;
        [SerializeField] private float releaseSpeed = 6f;

        private float[] spectrumData;
        private float[] bandTargets;
        private float[] bandSmoothed;

        public float[] BandValues
        {
            get { return this.bandSmoothed; }
        }

        private void Awake()
        {
            this.spectrumData = new float[this.sampleSize];
            this.bandTargets = new float[this.bandCount];
            this.bandSmoothed = new float[this.bandCount];
        }

        private void Update()
        {
            if (this.audioSource == null || !this.audioSource.isPlaying)
            {
                this.DecayToZero();
                return;
            }

            this.audioSource.GetSpectrumData(this.spectrumData, 0, this.fftWindow);
            this.GroupIntoBands();
            this.ApplyDamping();
        }

        public void SetAudioSource(AudioSource newAudioSource)
        {
            this.audioSource = newAudioSource;
        }

        public void ResetBands()
        {
            for (int i = 0; i < this.bandCount; i++)
            {
                this.bandTargets[i] = 0f;
                this.bandSmoothed[i] = 0f;
            }
        }

        private void DecayToZero()
        {
            for (int i = 0; i < this.bandCount; i++)
            {
                this.bandSmoothed[i] = Mathf.Lerp(this.bandSmoothed[i], 0f, Time.deltaTime * this.releaseSpeed);
            }
        }

        private void GroupIntoBands()
        {
            int sampleIndex = 0;

            for (int bandIndex = 0; bandIndex < this.bandCount; bandIndex++)
            {
                float t = (float)(bandIndex + 1) / this.bandCount;
                int upperBound = Mathf.Clamp(
                    Mathf.FloorToInt(Mathf.Pow(this.sampleSize, t)),
                    sampleIndex + 1,
                    this.sampleSize
                );

                float sum = 0f;
                int count = 0;

                for (; sampleIndex < upperBound; sampleIndex++)
                {
                    sum += this.spectrumData[sampleIndex];
                    count++;
                }

                float average;
                if (count > 0)
                {
                    average = sum / count;
                }
                else
                {
                    average = 0f;
                }

                this.bandTargets[bandIndex] = Mathf.Clamp01(average * this.amplifyFactor);
            }
        }

        private void ApplyDamping()
        {
            for (int bandIndex = 0; bandIndex < this.bandCount; bandIndex++)
            {
                float target = this.bandTargets[bandIndex];
                float current = this.bandSmoothed[bandIndex];

                float speed;
                if (target > current)
                {
                    speed = this.attackSpeed;
                }
                else
                {
                    speed = this.releaseSpeed;
                }

                this.bandSmoothed[bandIndex] = Mathf.Lerp(current, target, Time.deltaTime * speed);
            }
        }
    }
}