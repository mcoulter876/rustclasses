using System;
using UnityEngine;

// Token: 0x02000D8C RID: 3468
public static class EnvironmentVolumeCheckEx
{
	// Token: 0x06006097 RID: 24727 RVA: 0x0022430C File Offset: 0x0022250C
	public static bool ApplyEnvironmentVolumeChecks(this Transform transform, global::EnvironmentVolumeCheck[] anchors, Vector3 pos, Quaternion rot, Vector3 scale)
	{
		if (anchors.Length == 0)
		{
			return true;
		}
		foreach (global::EnvironmentVolumeCheck environmentVolumeCheck in anchors)
		{
			Vector3 a = environmentVolumeCheck.worldPosition + environmentVolumeCheck.worldRotation * environmentVolumeCheck.Center;
			Vector3 b = rot * Vector3.Scale(a, scale);
			OBB obb = new OBB(pos + b, Vector3.Scale(environmentVolumeCheck.Size, scale), rot);
			if (!environmentVolumeCheck.Check(obb))
			{
				return false;
			}
		}
		return true;
	}
}
