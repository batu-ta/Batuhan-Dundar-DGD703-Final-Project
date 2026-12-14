using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class Board : MonoBehaviour
{
    [SerializeField] RectTransform pivot;
    [SerializeField] RectTransform tiles;
    [SerializeField] RectTransform marble;
    [SerializeField] Image marbleImage;
    [SerializeField] Sprite[] wallSprites;
    [SerializeField] Sprite exitSprite;
    [SerializeField] Sprite arrowSprite;
    [SerializeField] Sprite spikeSprite;
    [SerializeField] Color arrowColor = new Color(0.184f, 0.353f, 0.188f);
    [SerializeField] float gridSpan = 740f;
    [SerializeField] float turnDuration = 0.35f;

    LevelData level;
    Vector2Int cell;
    int quarter;
    float angle;
    float targetAngle;
    float pitch;
    RectTransform exitTile;
    RectTransform exitArrow;
    Action<SlideResult> onSlideDone;

    public bool Busy { get; private set; }

    public void Load(LevelData data)
    {
        KillTweens();
        level = data;
        Busy = false;
        quarter = 0;
        angle = 0f;
        targetAngle = 0f;
        pitch = gridSpan / data.Size;
        exitTile = null;
        exitArrow = null;

        for (int i = tiles.childCount - 1; i >= 0; i--)
        {
            Transform old = tiles.GetChild(i);
            old.gameObject.SetActive(false);
            Destroy(old.gameObject);
        }

        for (int row = 0; row < data.Size; row++)
        {
            for (int col = 0; col < data.Size; col++)
            {
                BuildCell(data.CellAt(col, row), col, row);
            }
        }

        cell = data.FindCell(LevelData.MarbleSymbol);
        float marbleSize = pitch * 0.83f;
        marble.sizeDelta = Vector2.one * marbleSize;
        marble.anchoredPosition = CellToPosition(cell.x, cell.y);
        marble.localScale = Vector3.one;
        marbleImage.color = Color.white;
        marble.SetAsLastSibling();
        SetAngle(0f);
    }

    public void Turn(int direction, Action<SlideResult> done)
    {
        if (Busy)
        {
            return;
        }

        Busy = true;
        onSlideDone = done;
        quarter = (quarter + direction + 4) % 4;
        targetAngle += 90f * direction;

        DOTween.To(GetAngle, SetAngle, targetAngle, turnDuration).SetEase(Ease.OutBack).SetTarget(this).OnComplete(Slide);
    }

    public void Celebrate()
    {
        Sequence sequence = DOTween.Sequence().SetTarget(marble);
        sequence.Append(marble.DOScale(1.3f, 0.12f).SetEase(Ease.OutQuad));
        sequence.Append(marble.DOScale(0.2f, 0.3f).SetEase(Ease.InBack));
        sequence.Join(marbleImage.DOFade(0f, 0.3f));

        if (exitTile != null)
        {
            sequence.Insert(0.1f, exitTile.DOPunchScale(Vector3.one * 0.2f, 0.4f, 6));
        }
    }

    public void Hit()
    {
        marble.DOShakeAnchorPos(0.4f, 14f, 20, 90f, false, true);
        marbleImage.DOColor(new Color(1f, 0.55f, 0.5f), 0.2f);
    }

    void Slide()
    {
        Vector2Int end;
        SlideResult result = level.Slide(cell, quarter, out end);
        int distance = Mathf.Abs(end.x - cell.x) + Mathf.Abs(end.y - cell.y);
        cell = end;

        marble.DOKill();
        marble.localScale = Vector3.one;

        if (distance == 0)
        {
            Land(result);
            return;
        }

        float duration = 0.1f + 0.05f * distance;
        marble.DOAnchorPos(CellToPosition(end.x, end.y), duration).SetEase(Ease.InQuad).OnComplete(() => Land(result));
    }

    void Land(SlideResult result)
    {
        marble.DOPunchScale(new Vector3(0.25f, -0.25f, 0f), 0.25f, 6);
        Busy = false;
        onSlideDone(result);
    }

    float GetAngle()
    {
        return angle;
    }

    void SetAngle(float value)
    {
        angle = value;
        pivot.localEulerAngles = new Vector3(0f, 0f, value);
        marble.localEulerAngles = new Vector3(0f, 0f, -value);

        if (exitArrow != null)
        {
            exitArrow.localEulerAngles = new Vector3(0f, 0f, -value);
        }
    }

    void BuildCell(char symbol, int col, int row)
    {
        if (symbol == LevelData.WallSymbol)
        {
            CreateTile("Wall_" + col + "_" + row, wallSprites[(col + row * 2) % wallSprites.Length], col, row);
        }
        else if (symbol == LevelData.SpikeSymbol)
        {
            CreateTile("Spike_" + col + "_" + row, spikeSprite, col, row);
        }
        else if (symbol == LevelData.ExitSymbol)
        {
            exitTile = CreateTile("Exit", exitSprite, col, row);
            exitArrow = CreateImage("Arrow", arrowSprite, exitTile, pitch * 0.52f);
            exitArrow.GetComponent<Image>().color = arrowColor;
        }
    }

    RectTransform CreateTile(string tileName, Sprite sprite, int col, int row)
    {
        RectTransform rect = CreateImage(tileName, sprite, tiles, pitch - 4f);
        rect.anchoredPosition = CellToPosition(col, row);
        return rect;
    }

    static RectTransform CreateImage(string imageName, Sprite sprite, Transform parent, float size)
    {
        GameObject go = new GameObject(imageName, typeof(RectTransform), typeof(Image));
        RectTransform rect = (RectTransform)go.transform;
        rect.SetParent(parent, false);
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = Vector2.one * size;

        Image image = go.GetComponent<Image>();
        image.sprite = sprite;
        image.type = Image.Type.Sliced;
        image.raycastTarget = false;
        return rect;
    }

    Vector2 CellToPosition(int col, int row)
    {
        float half = (level.Size - 1) * 0.5f;
        return new Vector2((col - half) * pitch, -(row - half) * pitch);
    }

    void KillTweens()
    {
        DOTween.Kill(this);
        marble.DOKill();
        marbleImage.DOKill();

        if (exitTile != null)
        {
            exitTile.DOKill();
        }
    }

    void OnDestroy()
    {
        KillTweens();
    }
}
