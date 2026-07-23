using UnityEngine;
using System.Collections.Generic;

namespace AudioReactiveShader
{
    public class MusicSelector : MonoBehaviour
    {
        private const string LOG_TAG = "[MusicSelector]";
        private const string MISSING_CLIP_WARNING = "No AudioClip.";

        [System.Serializable]
        public class Track
        {
            public string displayName;
            public AudioClip clip;
        }

        [Header("Data")]
        [SerializeField] private List<Track> tracks;
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioSpectrumProvider spectrumProvider;

        [Header("UI")]
        [SerializeField] private Transform trackListContainer;
        [SerializeField] private TrackButtonUI trackButtonPrefab;
        [SerializeField] private GameObject equalizerRoot;

        private void Start()
        {
            if (this.equalizerRoot != null)
            {
                this.equalizerRoot.SetActive(false);
            }

            this.BuildTrackList();
        }

        public void PlayTrack(Track track)
        {
            if (track.clip == null)
            {
                Debug.LogWarning(string.Format("{0} Track '{1}' {2}", LOG_TAG, track.displayName, MISSING_CLIP_WARNING));
                return;
            }

            if (this.spectrumProvider != null)
            {
                this.spectrumProvider.ResetBands();
            }

            this.audioSource.clip = track.clip;
            this.audioSource.Play();

            if (this.equalizerRoot != null)
            {
                this.equalizerRoot.SetActive(true);
            }
        }

        public void Stop()
        {
            this.audioSource.Stop();

            if (this.equalizerRoot != null)
            {
                this.equalizerRoot.SetActive(false);
            }
        }

        private void BuildTrackList()
        {
            foreach (Track track in this.tracks)
            {
                this.CreateTrackButton(track);
            }
        }

        private void CreateTrackButton(Track track)
        {
            TrackButtonUI buttonUi = Instantiate(this.trackButtonPrefab, this.trackListContainer);
            buttonUi.SetLabel(track.displayName);
            buttonUi.SetOnClick(() => this.PlayTrack(track));
        }
    }
}