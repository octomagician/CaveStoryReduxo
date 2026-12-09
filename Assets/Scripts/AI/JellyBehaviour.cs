using UnityEngine;

// Vuela igual que FollowerBehaviour. Idle corre tres veces, el sprite se voltea y corre otras tres.
public class JellyBehaviour : FollowerBehaviour
{
    float sideTime;
    float sideLength = 1.44f;

    protected override void Start()
    {
        base.Start();
        sideLength = ClipLength("Idle", 0.48f) * 3f;
    }

    protected override void LateUpdate()
    {
        if (spriteRenderer == null)
            return;

        sideTime += Time.deltaTime;
        if (sideTime < sideLength)
            return;

        sideTime = 0f;
        spriteRenderer.flipX = !spriteRenderer.flipX;
        if (animator != null)
            animator.Play("Idle", 0, 0f);
    }

    float ClipLength(string clipName, float fallback)
    {
        if (animator == null || animator.runtimeAnimatorController == null)
            return fallback;

        foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
        {
            if (clip != null && clip.name == clipName && clip.length > 0f)
                return clip.length;
        }

        return fallback;
    }
}
