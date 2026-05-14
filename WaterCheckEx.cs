using System;
using UnityEngine;

// Token: 0x02000ECF RID: 3791
public static class WaterCheckEx
{
	// Token: 0x06006588 RID: 25992 RVA: 0x002497DC File Offset: 0x002479DC
	public static bool ApplyWaterChecks(this Transform transform, global::WaterCheck[] anchors, Vector3 pos, Quaternion rot, Vector3 scale)
	{
		if (anchors.Length == 0)
		{
			return true;
		}
		foreach (global::WaterCheck waterCheck in anchors)
		{
			Vector3 vector = Vector3.Scale(waterCheck.worldPosition, scale);
			if (waterCheck.Rotate)
			{
				vector = rot * vector;
			}
			Vector3 pos2 = pos + vector;
			if (!waterCheck.Check(pos2))
			{
				return false;
			}
		}
		return true;
	}
}
