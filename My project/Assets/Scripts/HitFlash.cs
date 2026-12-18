using System.Collections;
using UnityEngine;

public class HitFlash : MonoBehaviour
{
    [SerializeField] private Color flashColor = Color.red;
    [SerializeField] private float duration = 0.15f;
    [SerializeField] private float blinkInterval = 0.035f;

    private SpriteRenderer[] renderers;
    private Color[] originalColors;
    private Coroutine flashRoutine;

    void Awake()
    {
        CacheRenderers();
    }

    public void CacheRenderers()
    {
        renderers = GetComponentsInChildren<SpriteRenderer>(true);
        originalColors = new Color[renderers.Length];
        for (int i = 0; i < renderers.Length; i++)
            originalColors[i] = renderers[i].color;
    }

    public void Flash()
    {
        if (renderers == null || renderers.Length == 0)
            CacheRenderers();

        if (flashRoutine != null)
        {
            StopCoroutine(flashRoutine);
            RestoreColors();
        }

        flashRoutine = StartCoroutine(FlashRoutine());
    }

    private IEnumerator FlashRoutine()
    {
        float elapsed = 0f;
        bool red = true;

        while (elapsed < duration)
        {
            for (int i = 0; i < renderers.Length; i++)
            {
                if (renderers[i] == null) continue;
                renderers[i].color = red ? flashColor : originalColors[i];
            }

            red = !red;
            float wait = Mathf.Min(blinkInterval, duration - elapsed);
            yield return new WaitForSeconds(wait);
            elapsed += wait;
        }

        RestoreColors();
        flashRoutine = null;
    }

    private void RestoreColors()
    {
        if (renderers == null) return;
        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i] != null && i < originalColors.Length)
                renderers[i].color = originalColors[i];
        }
    }
}