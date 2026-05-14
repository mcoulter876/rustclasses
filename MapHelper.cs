using System;
using System.Text.RegularExpressions;
using UnityEngine;

// Token: 0x020010C6 RID: 4294
public static class MapHelper
{
	// Token: 0x06006B5A RID: 27482 RVA: 0x0026C40C File Offset: 0x0026A60C
	public static Vector2i? StringToGrid(string text)
	{
		Match match = new Regex("^([a-zA-Z]+)(\\d+)$").Match(text);
		if (!match.Success)
		{
			return null;
		}
		int num = 0;
		foreach (char c in match.Groups[1].Value.ToLower())
		{
			num = num * 26 + (int)c - 97 + 1;
		}
		num--;
		int y;
		if (!int.TryParse(match.Groups[2].Value, out y))
		{
			return null;
		}
		return new Vector2i?(new Vector2i(num, y));
	}

	// Token: 0x06006B5B RID: 27483 RVA: 0x0026C4B8 File Offset: 0x0026A6B8
	public static Vector3 GridToPosition(Vector2i grid)
	{
		float num = 146.28572f;
		int num2 = Mathf.FloorToInt(global::World.Size / num + 0.001f);
		float num3 = (float)((ulong)global::World.Size / (ulong)((long)num2));
		Vector2 vector = new Vector2((float)(-(float)((ulong)global::World.Size)) / 2f, global::World.Size / 2f);
		Vector2 vector2 = new Vector2((float)grid.x * num3, (float)grid.y * num3);
		return new Vector3(vector.x + vector2.x, 0f, vector.y - vector2.y) + new Vector3(num3 / 2f, 0f, num3 / -2f);
	}

	// Token: 0x06006B5C RID: 27484 RVA: 0x0026C56C File Offset: 0x0026A76C
	public static Vector3? StringToPosition(string text)
	{
		Vector2i? vector2i = global::MapHelper.StringToGrid(text);
		if (vector2i == null)
		{
			return null;
		}
		return new Vector3?(global::MapHelper.GridToPosition(vector2i.Value));
	}

	// Token: 0x06006B5D RID: 27485 RVA: 0x0026C5A4 File Offset: 0x0026A7A4
	public static string PositionToString(Vector3 position)
	{
		return global::MapHelper.GridToString(global::MapHelper.PositionToGrid(position));
	}

	// Token: 0x06006B5E RID: 27486 RVA: 0x0026C5B4 File Offset: 0x0026A7B4
	public static Vector2i PositionToGrid(Vector3 position)
	{
		float num = 146.28572f;
		int num2 = Mathf.FloorToInt(global::World.Size / num + 0.001f);
		float num3 = (float)((ulong)global::World.Size / (ulong)((long)num2));
		Vector2 vector = new Vector2((float)(-(float)((ulong)global::World.Size)) / 2f, global::World.Size / 2f);
		Vector2 vector2 = new Vector2(position.x - vector.x, vector.y - position.z);
		int x = Mathf.FloorToInt(vector2.x / num3);
		int y = Mathf.FloorToInt(vector2.y / num3);
		return new Vector2i(x, y);
	}

	// Token: 0x06006B5F RID: 27487 RVA: 0x0026C650 File Offset: 0x0026A850
	public static string GridToString(Vector2i grid)
	{
		grid.x = Mathf.Max(grid.x, 0);
		int i = grid.x + 1;
		string text = "";
		while (i > 0)
		{
			i--;
			text = ((char)(65 + i % 26)).ToString() + text;
			i /= 26;
		}
		return string.Format("{0}{1}", text, grid.y);
	}
}
