using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Facepunch;
using UnityEngine;

// Token: 0x0200050C RID: 1292
public class SparseGrid<T>
{
	// Token: 0x06003C96 RID: 15510 RVA: 0x00172DF4 File Offset: 0x00170FF4
	public SparseGrid(int cellSize = 32)
	{
		this.cellSize = cellSize;
	}

	// Token: 0x06003C97 RID: 15511 RVA: 0x00172E10 File Offset: 0x00171010
	public void Add(Vector3 position, T value)
	{
		ValueTuple<int, int> cellKey = this.GetCellKey(position);
		HashSet<T> hashSet;
		if (this.grid.TryGetValue(cellKey, out hashSet))
		{
			hashSet.Add(value);
			return;
		}
		hashSet = Pool.Get<HashSet<T>>();
		hashSet.Add(value);
		this.grid[cellKey] = hashSet;
	}

	// Token: 0x06003C98 RID: 15512 RVA: 0x00172E5C File Offset: 0x0017105C
	public void Remove(Vector3 position, T value)
	{
		ValueTuple<int, int> cellKey = this.GetCellKey(position);
		HashSet<T> hashSet;
		if (this.grid.TryGetValue(cellKey, out hashSet))
		{
			hashSet.Remove(value);
			if (hashSet.Count == 0)
			{
				Pool.FreeUnmanaged<T>(ref hashSet);
				this.grid.Remove(cellKey);
			}
		}
	}

	// Token: 0x06003C99 RID: 15513 RVA: 0x00172EA8 File Offset: 0x001710A8
	public void GetNeighboors(Vector3 position, List<T> values)
	{
		ValueTuple<int, int> cellKey = this.GetCellKey(position);
		for (int i = -1; i <= 1; i++)
		{
			for (int j = -1; j <= 1; j++)
			{
				ValueTuple<int, int> key = new ValueTuple<int, int>(cellKey.Item1 + i, cellKey.Item2 + j);
				HashSet<T> collection;
				if (this.grid.TryGetValue(key, out collection))
				{
					values.AddRange(collection);
				}
			}
		}
	}

	// Token: 0x06003C9A RID: 15514 RVA: 0x00172F04 File Offset: 0x00171104
	public void GetInBounds(Bounds bounds, List<T> values)
	{
		ValueTuple<int, int> cellKey = this.GetCellKey(bounds.min);
		ValueTuple<int, int> cellKey2 = this.GetCellKey(bounds.max);
		for (int i = cellKey.Item1; i <= cellKey2.Item1; i++)
		{
			for (int j = cellKey.Item2; j <= cellKey2.Item2; j++)
			{
				ValueTuple<int, int> key = new ValueTuple<int, int>(i, j);
				HashSet<T> collection;
				if (this.grid.TryGetValue(key, out collection))
				{
					values.AddRange(collection);
				}
			}
		}
	}

	// Token: 0x06003C9B RID: 15515 RVA: 0x00172F7C File Offset: 0x0017117C
	[return: TupleElementNames(new string[]
	{
		"x",
		"z"
	})]
	public ValueTuple<int, int> GetCellKey(Vector3 position)
	{
		int item = Mathf.FloorToInt(position.x / (float)this.cellSize);
		int item2 = Mathf.FloorToInt(position.z / (float)this.cellSize);
		return new ValueTuple<int, int>(item, item2);
	}

	// Token: 0x06003C9C RID: 15516 RVA: 0x00172FB8 File Offset: 0x001711B8
	public void Clear()
	{
		foreach (HashSet<T> hashSet in this.grid.Values)
		{
			Pool.FreeUnmanaged<T>(ref hashSet);
		}
		this.grid.Clear();
	}

	// Token: 0x0400279D RID: 10141
	[TupleElementNames(new string[]
	{
		"x",
		"z"
	})]
	private Dictionary<ValueTuple<int, int>, HashSet<T>> grid = new Dictionary<ValueTuple<int, int>, HashSet<T>>();

	// Token: 0x0400279E RID: 10142
	private int cellSize;
}
