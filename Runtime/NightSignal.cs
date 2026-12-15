using UnityEngine;

namespace Winterrks
{
    [DisallowMultipleComponent]
    public sealed class NightSignal : MonoBehaviour
    {
        AudioSource bed, cues;
        AudioClip report, attack;
        float nextReport, nextAttack;

        public float Ambience { get => bed.volume; set => bed.volume = Mathf.Clamp01(value); }
        public float Alerts { get => cues.volume; set => cues.volume = Mathf.Clamp01(value); }

        void Awake()
        {
            bed = gameObject.AddComponent<AudioSource>();
            cues = gameObject.AddComponent<AudioSource>();
            bed.playOnAwake = cues.playOnAwake = false;
            bed.loop = true;
            bed.clip = Resources.Load<AudioClip>("NightSignal/Ambience");
            report = Resources.Load<AudioClip>("NightSignal/Report");
            attack = Resources.Load<AudioClip>("NightSignal/Attack");
            Ambience = .35f;
            Alerts = .4f;
        }

        void OnEnable() => bed.Play();
        void OnDisable()
        {
            if (bed != null) bed.Stop();
        }

        public void Report()
        {
            if (!isActiveAndEnabled || cues == null || Time.unscaledTime < nextReport || cues.isPlaying || Alerts == 0) return;
            cues.PlayOneShot(report);
            nextReport = Time.unscaledTime + 12;
        }

        public void Attack()
        {
            if (!isActiveAndEnabled || cues == null || Time.unscaledTime < nextAttack || Alerts == 0) return;
            cues.PlayOneShot(attack);
            nextAttack = Time.unscaledTime + 10;
        }
    }
}
