using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x02000511 RID: 1297
public static class Eqs
{
	// Token: 0x06003CBD RID: 15549 RVA: 0x00173CFC File Offset: 0x00171EFC
	public static void SamplePositionsInDonutShape(Vector3 center, List<Vector3> sampledPositions, float radius = 10f, int itemsPerRing = 8)
	{
		using (TimeWarning.New("SamplePositionsInDonutShape", 0))
		{
			float num = UnityEngine.Random.Range(0f, 6.2831855f);
			for (int i = 0; i < itemsPerRing; i++)
			{
				float f = 6.2831855f * (float)i / (float)itemsPerRing + num;
				Vector3 item = center + new Vector3(Mathf.Cos(f), 0f, Mathf.Sin(f)) * radius;
				sampledPositions.Add(item);
			}
			sampledPositions.Shuffle((uint)Environment.TickCount);
		}
	}

	// Token: 0x06003CBE RID: 15550 RVA: 0x00173D94 File Offset: 0x00171F94
	public static void SamplePositionsInMultiDonutShape(Vector3 center, List<Vector3> sampledPositions, float outerRadius = 10f, float innerRadius = 10f, int numRings = 1, int itemsPerRing = 8)
	{
		using (TimeWarning.New("SamplePositionsInMultiDonutShape", 0))
		{
			float num = UnityEngine.Random.Range(0f, 6.2831855f);
			for (int i = 0; i < numRings; i++)
			{
				float d;
				if (numRings == 1)
				{
					d = outerRadius;
				}
				else
				{
					d = Mathf.Lerp(innerRadius, outerRadius, (float)i / (float)(numRings - 1));
				}
				for (int j = 0; j < itemsPerRing; j++)
				{
					float num2 = num + (float)i * 3.1415927f / (float)numRings;
					float f = 6.2831855f * (float)j / (float)itemsPerRing + num2;
					Vector3 item = center + new Vector3(Mathf.Cos(f), 0f, Mathf.Sin(f)) * d;
					sampledPositions.Add(item);
				}
			}
			sampledPositions.Shuffle((uint)Environment.TickCount);
		}
	}

	// Token: 0x02000512 RID: 1298
	[TupleElementNames(new string[]
	{
		"pos",
		"score"
	})]
	public sealed class PooledScoreList : BasePooledList<ValueTuple<Vector3, float>, global::Eqs.PooledScoreList>
	{
		// Token: 0x06003CBF RID: 15551 RVA: 0x00173E70 File Offset: 0x00172070
		public void SortByScoreDesc(global::BaseEntity baseEntity = null, string debugCategory = "navigation")
		{
			using (TimeWarning.New("SortByScoreDesc", 0))
			{
				base.Sort(([TupleElementNames(new string[]
				{
					"pos",
					"score"
				})] ValueTuple<Vector3, float> a, [TupleElementNames(new string[]
				{
					"pos",
					"score"
				})] ValueTuple<Vector3, float> b) => b.Item2.CompareTo(a.Item2));
			}
		}

		// Token: 0x06003CC0 RID: 15552 RVA: 0x00173ECC File Offset: 0x001720CC
		public void Reorder(List<Vector3> positions)
		{
			using (TimeWarning.New("Reorder", 0))
			{
				for (int i = 0; i < positions.Count; i++)
				{
					positions[i] = base[i].Item1;
				}
			}
		}
	}
}
