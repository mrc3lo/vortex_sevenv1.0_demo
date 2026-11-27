using UnityEngine;

public static class RuntimeAudio
{
    public static AudioClip MakeTone(float frequency, float duration)
    {
        const int sampleRate = 44100;
        var samples = Mathf.Max(1, Mathf.RoundToInt(sampleRate * duration));
        var clip = AudioClip.Create("RuntimeTone", samples, 1, sampleRate, false);
        var data = new float[samples];
        for (var i = 0; i < samples; i++)
        {
            var envelope = 1f - (float)i / samples;
            data[i] = Mathf.Sin(2f * Mathf.PI * frequency * i / sampleRate) * envelope * 0.25f;
        }
        clip.SetData(data, 0);
        return clip;
    }
}
