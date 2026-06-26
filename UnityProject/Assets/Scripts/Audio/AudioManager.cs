using UnityEngine;

namespace DriveSmart.Audio
{
    /// <summary>
    /// Manages all game audio including engine, indicators, collision, and voice
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        [Header("Audio Sources")]
        [SerializeField] private AudioSource engineAudioSource;
        [SerializeField] private AudioSource sfxAudioSource;
        [SerializeField] private AudioSource voiceAudioSource;
        [SerializeField] private AudioSource ambientAudioSource;
        [SerializeField] private AudioSource musicAudioSource;

        [Header("Engine Sounds")]
        [SerializeField] private AudioClip engineIdle;
        [SerializeField] private AudioClip engineLow;
        [SerializeField] private AudioClip engineMid;
        [SerializeField] private AudioClip engineHigh;
        [SerializeField] private AudioClip engineRev;

        [Header("Vehicle Sounds")]
        [SerializeField] private AudioClip hornSound;
        [SerializeField] private AudioClip indicatorClick;
        [SerializeField] private AudioClip handbrake;
        [SerializeField] private AudioClip doorOpen;
        [SerializeField] private AudioClip doorClose;

        [Header("Collision Sounds")]
        [SerializeField] private AudioClip lightCollision;
        [SerializeField] private AudioClip mediumCollision;
        [SerializeField] private AudioClip heavyCollision;

        [Header("Traffic Sounds")]
        [SerializeField] private AudioClip[] carPassing;
        [SerializeField] private AudioClip[] ambientTraffic;

        [Header("Weather Sounds")]
        [SerializeField] private AudioClip rainSound;
        [SerializeField] private AudioClip thunderSound;
        [SerializeField] private AudioClip windSound;

        [Header("Voice Prompts")]
        [SerializeField] private AudioClip[] instructionPrompts;
        [SerializeField] private AudioClip[] warningPrompts;
        [SerializeField] private AudioClip[] successPrompts;

        [Header("UI Sounds")]
        [SerializeField] private AudioClip buttonClick;
        [SerializeField] private AudioClip menuNavigate;
        [SerializeField] private AudioClip notification;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void Start()
        {
            PlayAmbientSound();
        }

        #region Engine Sounds

        public void PlayEngineSound(float rpmRatio)
        {
            if (engineAudioSource == null) return;

            AudioClip clip = GetEngineClip(rpmRatio);
            if (clip != null && engineAudioSource.clip != clip)
            {
                engineAudioSource.clip = clip;
                engineAudioSource.Play();
            }

            // Adjust pitch based on RPM
            engineAudioSource.pitch = 0.5f + (rpmRatio * 1.5f);
        }

        private AudioClip GetEngineClip(float rpmRatio)
        {
            if (rpmRatio < 0.3f) return engineIdle;
            if (rpmRatio < 0.5f) return engineLow;
            if (rpmRatio < 0.7f) return engineMid;
            return engineHigh;
        }

        public void PlayEngineRev()
        {
            PlayOneShot(engineRev, engineAudioSource);
        }

        #endregion

        #region Vehicle Sounds

        public void PlayHorn()
        {
            PlayOneShot(hornSound, sfxAudioSource);
        }

        public void PlayIndicatorClick()
        {
            PlayOneShot(indicatorClick, sfxAudioSource);
        }

        public void PlayHandbrake()
        {
            PlayOneShot(handbrake, sfxAudioSource);
        }

        public void PlayDoorOpen()
        {
            PlayOneShot(doorOpen, sfxAudioSource);
        }

        public void PlayDoorClose()
        {
            PlayOneShot(doorClose, sfxAudioSource);
        }

        #endregion

        #region Collision Sounds

        public void PlayCollision(float impactForce)
        {
            AudioClip clip = GetCollisionClip(impactForce);
            PlayOneShot(clip, sfxAudioSource);
        }

        private AudioClip GetCollisionClip(float impactForce)
        {
            if (impactForce < 5f) return lightCollision;
            if (impactForce < 15f) return mediumCollision;
            return heavyCollision;
        }

        #endregion

        #region Traffic Sounds

        public void PlayCarPassing()
        {
            if (carPassing.Length > 0)
            {
                AudioClip clip = carPassing[Random.Range(0, carPassing.Length)];
                PlayOneShot(clip, sfxAudioSource);
            }
        }

        public void PlayAmbientTraffic()
        {
            if (ambientTraffic.Length > 0 && ambientAudioSource != null)
            {
                AudioClip clip = ambientTraffic[Random.Range(0, ambientTraffic.Length)];
                ambientAudioSource.clip = clip;
                ambientAudioSource.Play();
            }
        }

        #endregion

        #region Weather Sounds

        public void PlayRain(bool enable)
        {
            if (enable && rainSound != null && ambientAudioSource != null)
            {
                if (ambientAudioSource.clip != rainSound)
                {
                    ambientAudioSource.clip = rainSound;
                    ambientAudioSource.loop = true;
                    ambientAudioSource.Play();
                }
            }
            else if (!enable)
            {
                ambientAudioSource?.Stop();
            }
        }

        public void PlayThunder()
        {
            PlayOneShot(thunderSound, sfxAudioSource);
        }

        public void PlayWind(bool enable)
        {
            if (enable && windSound != null && ambientAudioSource != null)
            {
                if (ambientAudioSource.clip != windSound)
                {
                    ambientAudioSource.clip = windSound;
                    ambientAudioSource.loop = true;
                    ambientAudioSource.Play();
                }
            }
        }

        #endregion

        #region Voice Prompts

        public void PlayInstructionPrompt()
        {
            if (instructionPrompts.Length > 0)
            {
                AudioClip clip = instructionPrompts[Random.Range(0, instructionPrompts.Length)];
                PlayOneShot(clip, voiceAudioSource);
            }
        }

        public void PlayWarningPrompt()
        {
            if (warningPrompts.Length > 0)
            {
                AudioClip clip = warningPrompts[Random.Range(0, warningPrompts.Length)];
                PlayOneShot(clip, voiceAudioSource);
            }
        }

        public void PlaySuccessPrompt()
        {
            if (successPrompts.Length > 0)
            {
                AudioClip clip = successPrompts[Random.Range(0, successPrompts.Length)];
                PlayOneShot(clip, voiceAudioSource);
            }
        }

        #endregion

        #region UI Sounds

        public void PlayButtonClick()
        {
            PlayOneShot(buttonClick, sfxAudioSource);
        }

        public void PlayMenuNavigate()
        {
            PlayOneShot(menuNavigate, sfxAudioSource);
        }

        public void PlayNotification()
        {
            PlayOneShot(notification, sfxAudioSource);
        }

        #endregion

        #region Utility

        private void PlayOneShot(AudioClip clip, AudioSource source)
        {
            if (clip != null && source != null)
            {
                source.PlayOneShot(clip);
            }
        }

        private void PlayAmbientSound()
        {
            PlayAmbientTraffic();
        }

        public void SetMasterVolume(float volume)
        {
            AudioListener.volume = volume;
        }

        public void SetMusicVolume(float volume)
        {
            if (musicAudioSource != null)
            {
                musicAudioSource.volume = volume;
            }
        }

        public void SetSFXVolume(float volume)
        {
            if (sfxAudioSource != null)
            {
                sfxAudioSource.volume = volume;
            }
            if (engineAudioSource != null)
            {
                engineAudioSource.volume = volume;
            }
        }

        public void SetVoiceVolume(float volume)
        {
            if (voiceAudioSource != null)
            {
                voiceAudioSource.volume = volume;
            }
        }

        #endregion
    }
}
