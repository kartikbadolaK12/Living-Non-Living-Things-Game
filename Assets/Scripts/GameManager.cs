using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public AudioSource audioSource;
public AudioClip matchSound;
    public GameObject tileParentPrefab;
        private HashSet<int> usedCategoryIds = new HashSet<int>();
    public Transform livingParent;
    public Transform nonLivingParent;

    private List<Transform> livingSlots = new List<Transform>();
    private List<Transform> nonLivingSlots = new List<Transform>();

    private int livingIndex = 0;
    private int nonLivingIndex = 0;
    private bool canSelect = true;
    public static GameManager Instance;

    public List<Tile> levelTop;
    public List<Tile> levelMiddle;
    public List<Tile> levelBottom;

    public List<GameObject> itemPrefabs;

    private List<Tile> allTiles = new List<Tile>();

    private Tile firstTile;
    private Tile secondTile;
    public GameObject finalPanel;
    private TimeTracker timeTracker;

    void Awake()
    {
        Instance = this;
    }

    [System.Obsolete]
    void Start()
    {
        BuildAllTiles();
        AssignPairs();

        SetupSlots(); // ⭐ ADD THIS

        timeTracker = FindObjectOfType<TimeTracker>();

        finalPanel.SetActive(false);
    }
    void SetupSlots()
    {
        livingSlots.Clear();
        nonLivingSlots.Clear();

        foreach (Transform child in livingParent)
            livingSlots.Add(child);

        foreach (Transform child in nonLivingParent)
            nonLivingSlots.Add(child);

        livingIndex = 0;
        nonLivingIndex = 0;
    }
void AddToCategory(int id)
{
    // ❌ STOP if already added before
    if (usedCategoryIds.Contains(id))
        return;

    usedCategoryIds.Add(id);

    GameObject prefab = itemPrefabs[id];

    if (id < 8) // LIVING
    {
        if (livingIndex >= livingSlots.Count) return;

        Transform slot = livingSlots[livingIndex];
        FillSlot(slot, prefab);

        livingIndex++;
    }
    else // NON-LIVING
    {
        if (nonLivingIndex >= nonLivingSlots.Count) return;

        Transform slot = nonLivingSlots[nonLivingIndex];
        FillSlot(slot, prefab);

        nonLivingIndex++;
    }
}
    void FillSlot(Transform slot, GameObject prefab)
    {
        // remove existing child inside slot
        for (int i = slot.childCount - 1; i >= 0; i--)
        {
            Destroy(slot.GetChild(i).gameObject);
        }

        GameObject obj = Instantiate(prefab, slot);

        RectTransform rect = obj.GetComponent<RectTransform>();
        // rect.localScale = Vector3.one;
        rect.anchoredPosition = Vector2.zero;
    }
    void BuildAllTiles()
    {
        allTiles.Clear();
        allTiles.AddRange(levelTop);
        allTiles.AddRange(levelMiddle);
        allTiles.AddRange(levelBottom);
    }

    // 🔥 ASSIGN WITH STACK SAFETY
void AssignPairs()
{
    List<int> allIds = Enumerable.Range(0, itemPrefabs.Count).ToList();

    // Shuffle once
    allIds = allIds.OrderBy(x => Random.value).ToList();

    // ✅ TOP → first 8
    List<int> topIds = allIds.Take(8).ToList();

    // ✅ MIDDLE → next 8
    List<int> middleIds = allIds.Skip(8).Take(8).ToList();

    // ✅ BOTTOM → reuse (mix of all)
    List<int> bottomIds = allIds.OrderBy(x => Random.value).Take(8).ToList();

    AssignLevel(levelTop, topIds);
    AssignLevel(levelMiddle, middleIds);
    AssignLevel(levelBottom, bottomIds);

    Debug.Log("✅ Top & Middle unique, Bottom reused safely");
}
void AssignLevel(List<Tile> level, List<int> ids)
{
    for (int i = 0; i < level.Count; i++)
    {
        if (level[i] == null) continue;

        AssignTile(level[i], ids[i]);
    }
}

    // 🔥 TILE ASSIGN
    void AssignTile(Tile tile, int id)
    {
        tile.id = id;
        tile.isRemoved = false;

        for (int i = tile.transform.childCount - 1; i >= 0; i--)
        {
            DestroyImmediate(tile.transform.GetChild(i).gameObject);
        }

        GameObject obj = Instantiate(itemPrefabs[id], tile.transform);

        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.anchoredPosition = Vector2.zero;
    }

    // 🖱️ CLICK
    public void SelectTile(Tile tile)
    {
        if (!canSelect) return; // ⭐ BLOCK FAST CLICKS

        if (tile.isRemoved || tile.IsBlocked()) return;

        if (firstTile == null)
        {
            firstTile = tile;
            firstTile.Select();
            return;
        }

        if (firstTile == tile) return;

        secondTile = tile;
        secondTile.Select();

        canSelect = false; // ⭐ LOCK INPUT

        CheckMatch();
    }

    // 🔍 MATCH
 bool IsLiving(int id) => id < 8;
bool IsNonLiving(int id) => id >= 8;

void CheckMatch()
{
    bool isMatch = false;

    if (firstTile.id == secondTile.id)
    {
        isMatch = true;
    }
    else if (IsLiving(firstTile.id) && IsLiving(secondTile.id))
    {
        isMatch = true;
    }
    else if (IsNonLiving(firstTile.id) && IsNonLiving(secondTile.id))
    {
        isMatch = true;
    }

    if (isMatch)
    {
        if (audioSource != null && matchSound != null)
            audioSource.PlayOneShot(matchSound);

        // ✅ KEY CHANGE
      // ⭐ SHOW GREEN
firstTile.ShowCorrect();
secondTile.ShowCorrect();

// Delay removal so player can see feedback
Invoke(nameof(RemoveMatchedTiles), 0.3f);
    }
    else
    {
        // ⭐ SHOW RED
firstTile.ShowWrong();
secondTile.ShowWrong();

Invoke(nameof(ResetSelection), 0.3f);
Invoke(nameof(ClearSelection), 0.35f);
    }
}

    [System.Obsolete]
    void RemoveMatchedTiles()
{
    AddToCategory(firstTile.id);
    AddToCategory(secondTile.id);

    RemoveTile(firstTile);
    RemoveTile(secondTile);

    ClearSelection();
}
    void ResetSelection()
    {
        if (firstTile != null) firstTile.ResetTile();
        if (secondTile != null) secondTile.ResetTile();
    }

    [System.Obsolete]
    void ClearSelection()
    {
        firstTile = null;
        secondTile = null;

        canSelect = true; // ⭐ UNLOCK INPUT

        CheckGameState();
    }
    // 💥 REMOVE
    void RemoveTile(Tile tile)
    {
        tile.isRemoved = true;
        tile.gameObject.SetActive(false);
    }

    // 🔍 GAME STATE CHECK
    [System.Obsolete]
void CheckGameState()
{
    List<Tile> remaining = allTiles.Where(t => !t.isRemoved).ToList();

    // 🎉 NORMAL COMPLETE
    if (remaining.Count == 0)
    {
        FinishGame();
        return;
    }

    // ⭐ DEADLOCK CASE (ONLY 2 LEFT BUT BLOCKED)
    if (remaining.Count == 2 && !HasTopMatch(remaining))
    {
        Debug.Log("⚠️ Last 2 tiles blocked → Auto Complete");

        foreach (var tile in remaining)
        {
            AddToCategory(tile.id); // optional (if you want to show them)
            RemoveTile(tile);
        }

        FinishGame();
        return;
    }

    // 🔁 NORMAL SHUFFLE
    if (!HasTopMatch(remaining))
    {
        Debug.Log("⚠️ No TOP match → Shuffle");
        ShuffleTopSafe(remaining);
    }
}
void FinishGame()
{
    Debug.Log("🎉 LEVEL COMPLETE!");

    timeTracker.StopTimer();

    finalPanel.SetActive(true);
     tileParentPrefab.SetActive(false);

    timeTracker.finalTimeText.text = timeTracker.GetFormattedTime();
}
    // 🔝 GET ONLY FREE (TOP) TILES
    List<Tile> GetTopFreeTiles(List<Tile> tiles)
    {
        return tiles.Where(t => !t.isRemoved && !t.IsBlocked()).ToList();
    }

    // 🔍 CHECK TOP MATCH
  bool HasTopMatch(List<Tile> tiles)
{
    var freeTiles = GetTopFreeTiles(tiles);

    int livingCount = 0;
    int nonLivingCount = 0;

    Dictionary<int, int> sameIdCount = new Dictionary<int, int>();

    foreach (var t in freeTiles)
    {
        // same prefab check
        if (!sameIdCount.ContainsKey(t.id))
            sameIdCount[t.id] = 0;

        sameIdCount[t.id]++;

        // category count
        if (t.id < 8)
            livingCount++;
        else
            nonLivingCount++;
    }

    // ✅ SAME PREFAB
    if (sameIdCount.Values.Any(v => v >= 2))
        return true;

    // ✅ LIVING ↔ LIVING
    if (livingCount >= 2)
        return true;

    // ✅ NON-LIVING ↔ NON-LIVING
    if (nonLivingCount >= 2)
        return true;

    return false;
}

    // 🔁 SMART SHUFFLE
    void ShuffleTopSafe(List<Tile> tiles)
    {
        bool valid = false;
        int attempts = 0;

        while (!valid && attempts < 100)
        {
            attempts++;

            List<int> ids = tiles.Select(t => t.id).ToList();
            ids = ids.OrderBy(x => Random.value).ToList();

            for (int i = 0; i < tiles.Count; i++)
            {
                AssignTile(tiles[i], ids[i]);
            }

            valid = HasTopMatch(tiles) && NoSameStackConflict();
        }

        Debug.Log("🔄 Shuffle fixed in " + attempts + " tries");
    }

    // 🚫 PREVENT SAME STACK DUPLICATE
    bool NoSameStackConflict()
    {
        for (int i = 0; i < levelTop.Count; i++)
        {
            HashSet<int> set = new HashSet<int>();

            Tile t = levelTop[i];
            Tile m = levelMiddle[i];
            Tile b = levelBottom[i];

            if (t != null && !t.isRemoved)
            {
                if (set.Contains(t.id)) return false;
                set.Add(t.id);
            }

            if (m != null && !m.isRemoved)
            {
                if (set.Contains(m.id)) return false;
                set.Add(m.id);
            }

            if (b != null && !b.isRemoved)
            {
                if (set.Contains(b.id)) return false;
                set.Add(b.id);
            }
        }

        return true;
    }
    // 🔘 BUTTON SHUFFLE (CALL FROM UI)
    public void ShuffleButton()
    {
        List<Tile> remaining = allTiles.Where(t => !t.isRemoved).ToList();

        Debug.Log("🔘 Shuffle Button Pressed");

        ShuffleTopSafe(remaining);
    }
}