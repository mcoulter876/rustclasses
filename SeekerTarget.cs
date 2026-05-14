using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020008AB RID: 2219
public class SeekerTarget
{
	// Token: 0x06004B3D RID: 19261 RVA: 0x001B7C2C File Offset: 0x001B5E2C
	public bool IsValidTarget()
	{
		return !this.owner.IsUnityNull<global::SeekerTarget.ISeekerTargetOwner>() && !this.owner.InSafeZone() && this.owner.IsValidHomingTarget();
	}

	// Token: 0x06004B3E RID: 19262 RVA: 0x001B7C58 File Offset: 0x001B5E58
	public bool TryGetPosition(out Vector3 result)
	{
		if (this.owner.IsUnityNull<global::SeekerTarget.ISeekerTargetOwner>())
		{
			result = Vector3.zero;
			return false;
		}
		result = this.owner.CenterPoint();
		return true;
	}

	// Token: 0x06004B3F RID: 19263 RVA: 0x001B7C88 File Offset: 0x001B5E88
	public void SendOwnerMessage(global::BaseEntity from, string message)
	{
		if (this.owner.IsUnityNull<global::SeekerTarget.ISeekerTargetOwner>())
		{
			return;
		}
		this.owner.OnEntityMessage(from, message);
	}

	// Token: 0x06004B40 RID: 19264 RVA: 0x001B7CA8 File Offset: 0x001B5EA8
	public static global::SeekerTarget GetBestForPoint(Vector3 from, Vector3 forward, float maxCone, float maxDist, global::SeekerTarget.SeekerStrength minStrength = global::SeekerTarget.SeekerStrength.LOW)
	{
		global::SeekerTarget result = null;
		float num = 0f;
		foreach (KeyValuePair<global::SeekerTarget.ISeekerTargetOwner, global::SeekerTarget> keyValuePair in global::SeekerTarget.seekerTargets)
		{
			global::SeekerTarget.ISeekerTargetOwner key = keyValuePair.Key;
			global::SeekerTarget value = keyValuePair.Value;
			Vector3 vector;
			if (value.strength >= minStrength && value.IsValidTarget() && value.TryGetPosition(out vector))
			{
				Vector3 rhs = Vector3Ex.Direction(vector, from);
				float num2 = Vector3.Dot(forward, rhs);
				float num3 = Vector3.Distance(vector, from);
				if (num3 < maxDist && num2 > maxCone)
				{
					float num4 = 1f - num3 / maxDist * 0.3f;
					float num5 = num2 / maxCone * 1f;
					float num6 = (float)value.strength / 1000f * 0.5f;
					float num7 = num4 + num5 + num6;
					if (num7 > num && key.IsVisible(from, maxDist))
					{
						result = value;
						num = num7;
					}
				}
			}
		}
		return result;
	}

	// Token: 0x06004B41 RID: 19265 RVA: 0x001B7DB4 File Offset: 0x001B5FB4
	public static void SetSeekerTarget(global::SeekerTarget.ISeekerTargetOwner toAdd, global::SeekerTarget.SeekerStrength strength)
	{
		if (strength == global::SeekerTarget.SeekerStrength.OFF)
		{
			if (global::SeekerTarget.seekerTargets.ContainsKey(toAdd))
			{
				global::SeekerTarget.seekerTargets.Remove(toAdd);
				return;
			}
		}
		else if (!global::SeekerTarget.seekerTargets.ContainsKey(toAdd))
		{
			global::SeekerTarget value = new global::SeekerTarget
			{
				strength = strength,
				owner = toAdd
			};
			global::SeekerTarget.seekerTargets.Add(toAdd, value);
		}
	}

	// Token: 0x040037D6 RID: 14294
	[NonSerialized]
	public global::SeekerTarget.SeekerStrength strength;

	// Token: 0x040037D7 RID: 14295
	public global::SeekerTarget.ISeekerTargetOwner owner;

	// Token: 0x040037D8 RID: 14296
	private static Dictionary<global::SeekerTarget.ISeekerTargetOwner, global::SeekerTarget> seekerTargets = new Dictionary<global::SeekerTarget.ISeekerTargetOwner, global::SeekerTarget>();

	// Token: 0x020008AC RID: 2220
	public enum SeekerStrength
	{
		// Token: 0x040037DA RID: 14298
		OFF,
		// Token: 0x040037DB RID: 14299
		LOW = 100,
		// Token: 0x040037DC RID: 14300
		MEDIUM = 200,
		// Token: 0x040037DD RID: 14301
		HIGH = 1000,
		// Token: 0x040037DE RID: 14302
		HIGHEST = 1000
	}

	// Token: 0x020008AD RID: 2221
	public interface ISeekerTargetOwner
	{
		// Token: 0x06004B44 RID: 19268
		Vector3 CenterPoint();

		// Token: 0x06004B45 RID: 19269
		bool InSafeZone();

		// Token: 0x06004B46 RID: 19270
		bool IsValidHomingTarget();

		// Token: 0x06004B47 RID: 19271
		bool IsVisible(Vector3 position, float maxDistance = float.PositiveInfinity);

		// Token: 0x06004B48 RID: 19272
		void OnEntityMessage(global::BaseEntity from, string msg);
	}
}
