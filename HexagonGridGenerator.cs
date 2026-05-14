using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200040E RID: 1038
public class HexagonGridGenerator : global::BaseEntity
{
	// Token: 0x0600371B RID: 14107 RVA: 0x0015B444 File Offset: 0x00159644
	public override void ServerInit()
	{
		base.ServerInit();
		global::HexagonGridGenerator.Instance = this;
		this.GenerateHexGrid();
	}

	// Token: 0x0600371C RID: 14108 RVA: 0x0015B458 File Offset: 0x00159658
	public void GenerateHexGrid()
	{
		for (int i = this.hexTiles.Count; i > 0; i--)
		{
			this.hexTiles[i - 1].Kill(global::BaseNetworkable.DestroyMode.None);
		}
		this.hexTiles.Clear();
		int num = 0;
		while ((float)num < this.levelCount)
		{
			this.GenerateLevel(base.transform.position + Vector3.up * (this.levelSpacing * (float)(num + 1)), num);
			num++;
		}
	}

	// Token: 0x0600371D RID: 14109 RVA: 0x0015B4D8 File Offset: 0x001596D8
	private void GenerateLevel(Vector3 basePos, int level)
	{
		float num = this.tileSpacing * 2f;
		float num2 = Mathf.Sqrt(3f) * this.tileSpacing;
		for (int i = -this.gridRadius; i <= this.gridRadius; i++)
		{
			int num3 = Mathf.Max(-this.gridRadius, -i - this.gridRadius);
			int num4 = Mathf.Min(this.gridRadius, -i + this.gridRadius);
			for (int j = num3; j <= num4; j++)
			{
				float x = ((float)i + (float)j / 2f) * num;
				float z = (float)j * num2;
				Vector3 pos = basePos + new Vector3(x, 0f, z);
				int num5 = UnityEngine.Random.Range(-5, 6);
				float y = 30f + 180f * (float)num5;
				Quaternion rot = Quaternion.Euler(0f, y, 0f);
				global::HexagonTile hexagonTile = global::GameManager.server.CreateEntity(this.hexTilePrefabs[level].resourcePath, pos, rot, true) as global::HexagonTile;
				hexagonTile.Spawn();
				this.hexTiles.Add(hexagonTile);
			}
		}
	}

	// Token: 0x0600371E RID: 14110 RVA: 0x0015B5F4 File Offset: 0x001597F4
	[ServerVar(Help = "<gridSize> 5 <tileSpacing> 1.35")]
	public static void generategrid(ConsoleSystem.Arg args)
	{
		int value = args.GetInt(0, 5);
		float value2 = args.GetFloat(1, 1.35f);
		value = Math.Clamp(value, 1, 50);
		value2 = Mathf.Clamp(value2, 1.35f, float.PositiveInfinity);
		global::HexagonGridGenerator.Instance.gridRadius = value;
		global::HexagonGridGenerator.Instance.tileSpacing = value2;
		global::HexagonGridGenerator.Instance.GenerateHexGrid();
	}

	// Token: 0x040022EF RID: 8943
	public global::GameObjectRef[] hexTilePrefabs;

	// Token: 0x040022F0 RID: 8944
	[Space]
	public int gridRadius = 5;

	// Token: 0x040022F1 RID: 8945
	public float tileSpacing = 1.5f;

	// Token: 0x040022F2 RID: 8946
	[Space]
	public float levelCount = 5f;

	// Token: 0x040022F3 RID: 8947
	public float levelSpacing = 20f;

	// Token: 0x040022F4 RID: 8948
	private readonly List<global::HexagonTile> hexTiles = new List<global::HexagonTile>();

	// Token: 0x040022F5 RID: 8949
	public static global::HexagonGridGenerator Instance;
}
