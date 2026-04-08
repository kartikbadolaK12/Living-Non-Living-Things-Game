using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class TileManager : MonoBehaviour
{
//     public List<Tile> level1; // bottom
//     public List<Tile> level2;
//     public List<Tile> level3; // top

//     public List<GameObject> tilePrefabs;

//     private List<Tile> allTiles = new List<Tile>();
//     private Tile selectedTile;

//     void Start()
//     {
//         CollectAllTiles();
//         InitTiles();
//         AssignPairs();
//         SetupInitialState();
//     }

//     void CollectAllTiles()
//     {
//         allTiles.AddRange(level1);
//         allTiles.AddRange(level2);
//         allTiles.AddRange(level3);
//     }

//     void InitTiles()
//     {
//         foreach (var tile in allTiles)
//         {
//             tile.Init(this);
//         }
//     }

//     // 🎲 PAIR SYSTEM (66 tiles → 33 pairs)
//     void AssignPairs()
//     {
//         int totalTiles = allTiles.Count;
//         int pairCount = totalTiles / 2;

//         List<int> ids = new List<int>();

//         for (int i = 0; i < pairCount; i++)
//         {
//             int prefabIndex = i % tilePrefabs.Count;
//             ids.Add(prefabIndex);
//             ids.Add(prefabIndex);
//         }

//         ids = ids.OrderBy(x => Random.value).ToList();

//         for (int i = 0; i < allTiles.Count; i++)
//         {
//             int id = ids[i];
//             allTiles[i].id = id;

//             GameObject img = Instantiate(tilePrefabs[id], allTiles[i].contentParent);
//             img.transform.localPosition = Vector3.zero;
//             img.transform.localScale = Vector3.one;
//         }
//     }

//     // 🔥 ONLY TOP LAYER ACTIVE INITIALLY
//     void SetupInitialState()
//     {
//         foreach (var tile in allTiles)
//         {
//             tile.SetActiveState();
//         }
//     }

//     // 🖱️ CLICK SYSTEM
//     public void OnTileClicked(Tile tile)
//     {
//         if (!tile.IsFree()) return;

//         if (selectedTile == null)
//         {
//             selectedTile = tile;
//             Highlight(tile);
//         }
//         else
//         {
//             if (selectedTile == tile) return;

//             if (selectedTile.id == tile.id)
//             {
//                 MatchTiles(selectedTile, tile);
//             }
//             else
//             {
//                 Unhighlight(selectedTile);
//             }

//             selectedTile = null;
//         }
//     }

//     // 💥 REMOVE + UNLOCK
//     void MatchTiles(Tile a, Tile b)
//     {
//         RemoveTile(a);
//         RemoveTile(b);
//     }

//     void RemoveTile(Tile tile)
//     {
//         foreach (var below in tile.tilesBelow)
//         {
//             below.tilesAbove.Remove(tile);
//             below.SetActiveState(); // 🔥 unlock here
//         }

//         tile.gameObject.SetActive(false);
//     }

//     // ✨ FEEDBACK
//     void Highlight(Tile tile)
//     {
//         tile.transform.localScale = Vector3.one * 1.1f;
//     }

//     void Unhighlight(Tile tile)
//     {
//         tile.transform.localScale = Vector3.one;
//     }
}