using System;
using UnityEngine;

// Token: 0x02000831 RID: 2097
public static class CardinalDirectionEx
{
	// Token: 0x060048DD RID: 18653 RVA: 0x001ABC90 File Offset: 0x001A9E90
	public static global::CardinalDirection Opposite(this global::CardinalDirection direction)
	{
		switch (direction)
		{
		case global::CardinalDirection.North:
			return global::CardinalDirection.South;
		case global::CardinalDirection.East:
			return global::CardinalDirection.West;
		case global::CardinalDirection.South:
			return global::CardinalDirection.North;
		case global::CardinalDirection.West:
			return global::CardinalDirection.East;
		default:
			return global::CardinalDirection.None;
		}
	}

	// Token: 0x060048DE RID: 18654 RVA: 0x001ABCB8 File Offset: 0x001A9EB8
	public static Vector3 ToVectorDirection(this global::CardinalDirection direction)
	{
		switch (direction)
		{
		case global::CardinalDirection.North:
			return new Vector3(0f, 0f, 1f);
		case global::CardinalDirection.East:
			return new Vector3(1f, 0f, 0f);
		case global::CardinalDirection.South:
			return new Vector3(0f, 0f, -1f);
		case global::CardinalDirection.West:
			return new Vector3(-1f, 0f, 0f);
		default:
			return Vector3.zero;
		}
	}
}
