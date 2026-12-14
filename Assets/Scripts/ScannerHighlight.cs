using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
public class ScannerHighlight : MonoBehaviour
{
    [SerializeField] private Key key = Key.N;
    [SerializeField] private float duration = 3f;
    [SerializeField] private float fadeIn = 0.15f;
    [SerializeField] private float fadeOut = 0.5f;
    [SerializeField] private float iconSize = 56f;
    [SerializeField] private float heightOffset = 3f;
    [SerializeField] private float pulseAmount = 0.2f;
    [SerializeField] private float pulseSpeed = 6f;
    [SerializeField] private Color rockColor = new Color(1f, 0.6f, 0.15f);
    [SerializeField] private Color wreckColor = new Color(0.2f, 0.9f, 1f);
    [SerializeField] private Color discColor = new Color(1f, 0.95f, 0.2f);
    [SerializeField] private Color columnColor = new Color(1f, 0.25f, 0.25f);
    [SerializeField] private Color mineralColor = new Color(0.3f, 1f, 0.4f);
    private enum Kind { Rock, Wreck, Disc, Column, Mineral }
    private class Entry
    {
        public Kind kind;
        public RockProjectile rock;
        public BossDisc disc;
        public Transform target;
        public Collider targetCol;
        public Image img;
    }

    private readonly List<Entry> entries = new List<Entry>();
    private GameObject canvasGo;
    private Transform iconRoot;
    private Sprite iconSprite;
    private float elapsed;
    private bool active;

    private void Update()
    {
        // Oculta los indicadores y no acepta nuevas activaciones durante cualquier bloqueo.
        if (PlayerActionLock.IsLocked || Time.timeScale == 0f)
        {
            if (active || canvasGo != null)
                Deactivate();

            return;
        }

        if (Keyboard.current != null && Keyboard.current[key].wasPressedThisFrame)
            Activate();

        if (!active) return;

        elapsed += Time.unscaledDeltaTime;
        if (elapsed >= duration)
        {
            Deactivate();
            return;
        }

        float alpha = Mathf.Clamp01(elapsed / Mathf.Max(0.01f, fadeIn))
                      * Mathf.Clamp01((duration - elapsed) / Mathf.Max(0.01f, fadeOut));

        Camera cam = Camera.main;
        if (cam == null) return;

        float pulse = 1f + pulseAmount * Mathf.Sin(Time.unscaledTime * pulseSpeed);

        foreach (var e in entries)
        {
            if (e.img == null) continue;

            if (!TryGetWorldPoint(e, out Vector3 world))
            {
                e.img.enabled = false;
                continue;
            }

            Vector3 sp = cam.WorldToScreenPoint(world);
            if (sp.z <= 0f)
            {
                e.img.enabled = false;
                continue;
            }

            e.img.enabled = true;
            e.img.rectTransform.position = new Vector2(sp.x, sp.y);
            e.img.rectTransform.localScale = Vector3.one * pulse;

            Color c = ColorOf(e.kind);
            c.a = alpha;
            e.img.color = c;
        }
    }
    private void Activate()
    {
        ClearEntries();
        EnsureCanvas();

        foreach (var r in RockProjectile.All)
        {
            if (r == null || !r.IsAvailableToPlayer) continue;

            bool wreck = !r.IsAvailable;
            AddEntry(new Entry { kind = wreck ? Kind.Wreck : Kind.Rock, rock = r });
        }

        foreach (var d in BossDisc.All)
        {
            if (d == null || !d.IsLying) continue;
            AddEntry(new Entry { kind = Kind.Disc, disc = d });
        }

        foreach (var col in FindObjectsByType<DestructibleColumn>(FindObjectsSortMode.None))
        {
            if (col == null || !IsColumnIntact(col.transform)) continue;

            Collider c = FindColumnCollider(col.transform);
            AddEntry(new Entry { kind = Kind.Column, target = col.transform, targetCol = c });
        }
        foreach (var m in FindObjectsByType<MineBlastTarget>(FindObjectsSortMode.None))
        {
            if (m == null) continue;
            AddEntry(new Entry
            {
                kind = Kind.Mineral,
                target = m.transform,
                targetCol = m.GetComponentInChildren<Collider>()
            });
        }

        elapsed = 0f;
        active = true;
    }

    private void Deactivate()
    {
        active = false;
        ClearEntries();
        if (canvasGo != null) canvasGo.SetActive(false);
    }

    private void ClearEntries()
    {
        foreach (var e in entries)
            if (e.img != null) Destroy(e.img.gameObject);
        entries.Clear();
    }

    private void AddEntry(Entry e)
    {
        var go = new GameObject("Marker_" + e.kind);
        go.transform.SetParent(iconRoot, false);

        e.img = go.AddComponent<Image>();
        e.img.sprite = iconSprite;
        e.img.raycastTarget = false;
        e.img.rectTransform.sizeDelta = new Vector2(iconSize, iconSize);
        e.img.color = new Color(1f, 1f, 1f, 0f);

        entries.Add(e);
    }
    private bool TryGetWorldPoint(Entry e, out Vector3 world)
    {
        world = Vector3.zero;

        switch (e.kind)
        {
            case Kind.Rock:
            case Kind.Wreck:
                if (e.rock == null || !e.rock.IsAvailableToPlayer) return false;
                world = e.rock.transform.position + Vector3.up * heightOffset;
                return true;

            case Kind.Disc:
                if (e.disc == null || !e.disc.IsLying) return false;
                world = e.disc.transform.position + Vector3.up * heightOffset;
                return true;

            case Kind.Column:
                if (e.target == null || !IsColumnIntact(e.target)) return false;
                world = TopPoint(e);
                return true;

            case Kind.Mineral:

                if (e.target == null || !e.target.gameObject.activeInHierarchy) return false;
                world = TopPoint(e);
                return true;
        }
        return false;
    }

    private Vector3 TopPoint(Entry e)
    {
        if (e.targetCol != null)
        {
            Bounds b = e.targetCol.bounds;
            return new Vector3(b.center.x, b.max.y + heightOffset, b.center.z);
        }
        return e.target.position + Vector3.up * heightOffset;
    }

    private static bool IsColumnIntact(Transform column)
    {
        Transform pivot = column.Find("FallingPivot");
        return pivot == null || pivot.gameObject.activeSelf;
    }

    private static Collider FindColumnCollider(Transform column)
    {
        Transform pivot = column.Find("FallingPivot");
        return pivot != null
            ? pivot.GetComponentInChildren<Collider>(true)
            : column.GetComponentInChildren<Collider>(true);
    }

    private Color ColorOf(Kind k)
    {
        switch (k)
        {
            case Kind.Rock: return rockColor;
            case Kind.Wreck: return wreckColor;
            case Kind.Disc: return discColor;
            case Kind.Mineral: return mineralColor;
            default: return columnColor;
        }
    }
    private void EnsureCanvas()
    {
        if (canvasGo != null)
        {
            canvasGo.SetActive(true);
            return;
        }

        canvasGo = new GameObject("ScannerHighlightCanvas");
        var canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 500;
        iconRoot = canvasGo.transform;

        iconSprite = BuildIconSprite();
    }

    private Sprite BuildIconSprite()
    {
        const int size = 64;
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;

        var px = new Color32[size * size];
        float half = size * 0.5f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float nx = Mathf.Abs((x + 0.5f - half) / half);
                float ny = Mathf.Abs((y + 0.5f - half) / half);
                float d = nx + ny;

                float outer = Mathf.Clamp01((0.95f - d) / 0.08f);
                float hole = Mathf.Clamp01((d - 0.35f) / 0.08f);
                float a = outer * hole;

                px[y * size + x] = new Color32(255, 255, 255, (byte)(a * 255f));
            }
        }

        tex.SetPixels32(px);
        tex.Apply(false, true);
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
    }

    private void OnDestroy()
    {
        if (canvasGo != null) Destroy(canvasGo);
        if (iconSprite != null)
        {
            Destroy(iconSprite.texture);
            Destroy(iconSprite);
        }
    }
}