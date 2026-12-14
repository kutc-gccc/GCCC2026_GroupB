using System;
using UnityEngine;

// Experimental visuals only. Disable the checkbox to restore the original sprite.
public partial class SubjiPlayerMovement
{
    [Header("移動アニメーション（実験用）")]
    [Tooltip("オフで元の画像へ戻します。W=前、S=後ろ、A=左、D=右。停止時は向きを維持して先頭フレーム。")]
    public bool enableExperimentalWalkAnimation = true;

    private Sprite originalWalkSprite;
    private Sprite[][] experimentalWalkFrames;
    private int experimentalWalkDirection;
    private float experimentalWalkTime;

    void UpdateExperimentalWalkAnimation()
    {
        if (playerRenderer == null)
            return;
        if (!enableExperimentalWalkAnimation)
        {
            if (originalWalkSprite != null)
                playerRenderer.sprite = originalWalkSprite;
            experimentalWalkTime = 0f;
            return;
        }
        if (experimentalWalkFrames == null)
        {
            originalWalkSprite = playerRenderer.sprite;
            if (originalWalkSprite == null)
                return;
            string[] names = { "Front", "Back", "Left", "Right" };
            experimentalWalkFrames = new Sprite[names.Length][];
            // Keep the original canvas height without changing the player's Transform or collider.
            float pixelsPerUnit = 32f / originalWalkSprite.bounds.size.y;
            for (int d = 0; d < names.Length; d++)
            {
                Sprite[] sources = Resources.LoadAll<Sprite>("ExperimentalPlayerWalk/" + names[d]);
                Array.Sort(sources, (a, b) => string.CompareOrdinal(a.name, b.name));
                experimentalWalkFrames[d] = new Sprite[sources.Length];
                for (int i = 0; i < sources.Length; i++)
                {
                    Sprite source = sources[i];
                    Vector2 pivot = source.pivot / source.rect.size;
                    experimentalWalkFrames[d][i] = Sprite.Create(source.texture, source.rect,
                        pivot, pixelsPerUnit, 0, SpriteMeshType.FullRect);
                }
            }
        }

        int direction = experimentalWalkDirection;
        bool moving = movement.sqrMagnitude > 0.01f && Time.timeScale > 0f;
        if (moving)
        {
            // Vertical input takes priority for diagonal movement.
            if (Mathf.Abs(movement.y) > 0.01f)
                direction = movement.y > 0f ? 1 : 0;
            else
                direction = movement.x < 0f ? 2 : 3;
        }
        if (!moving || direction != experimentalWalkDirection)
            experimentalWalkTime = 0f;
        else
            experimentalWalkTime += Time.deltaTime * (IsSpeedBoosting ? 1.2f : 1f);
        experimentalWalkDirection = direction;
        Sprite[] frames = experimentalWalkFrames[direction];
        if (frames.Length > 0)
            playerRenderer.sprite = frames[(int)(experimentalWalkTime / 0.2f) % frames.Length];
    }

    void DestroyExperimentalWalkSprites()
    {
        if (experimentalWalkFrames == null)
            return;
        foreach (Sprite[] frames in experimentalWalkFrames)
            foreach (Sprite frame in frames)
                if (frame != null)
                    Destroy(frame);
    }
}
