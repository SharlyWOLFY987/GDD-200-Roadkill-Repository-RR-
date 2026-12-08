
using UnityEngine;
using System.Collections;

public class EmojiParticleLoop : MonoBehaviour
{
    public ParticleSystem emojiParticles;

    void Start()
    {
        StartCoroutine(PlayParticles());
    }

    IEnumerator PlayParticles()
    {
        while (true)
        {
            // Play emojis
            emojiParticles.Play();

            // Emit for 7 seconds
            yield return new WaitForSeconds(7f);

            // Stop and clear particles
            emojiParticles.Stop(
                true,
                ParticleSystemStopBehavior.StopEmittingAndClear
            );

            // Wait 10 seconds
            yield return new WaitForSeconds(10f);
        }
    }
}
