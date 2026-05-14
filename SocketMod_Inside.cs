using System;
using Rust;
using UnityEngine;

// Token: 0x020005ED RID: 1517
public class SocketMod_Inside : global::SocketMod
{
	// Token: 0x1700049E RID: 1182
	// (get) Token: 0x06003FC0 RID: 16320 RVA: 0x0018194C File Offset: 0x0017FB4C
	protected override Translate.Phrase ErrorPhrase
	{
		get
		{
			if (!this.wantsInside)
			{
				return global::ConstructionErrors.WantsOutside;
			}
			return global::ConstructionErrors.WantsInside;
		}
	}

	// Token: 0x06003FC1 RID: 16321 RVA: 0x00181964 File Offset: 0x0017FB64
	public override bool DoCheck(global::Construction.Placement place)
	{
		Vector3 a = place.position + place.rotation * this.baseSocket.localPosition;
		Quaternion quaternion = place.rotation * this.baseSocket.localRotation;
		Vector3 pos = a + quaternion * this.localPosition;
		Quaternion rotation = quaternion * this.localRotation;
		bool flag = global::SocketMod_Inside.IsOutside(pos, rotation, this.directions, 2162688);
		return !this.wantsInside == flag;
	}

	// Token: 0x1700049F RID: 1183
	// (get) Token: 0x06003FC2 RID: 16322 RVA: 0x001819E8 File Offset: 0x0017FBE8
	private Vector3[] directions
	{
		get
		{
			if (!this.customDirections)
			{
				return global::SocketMod_Inside.outsideLookupDirs;
			}
			return this.customRayDirections;
		}
	}

	// Token: 0x06003FC3 RID: 16323 RVA: 0x00181A00 File Offset: 0x0017FC00
	public static bool IsOutside(Vector3 pos, Transform tr, int layerMask = 2162688)
	{
		return global::SocketMod_Inside.IsOutside(pos, tr.rotation, global::SocketMod_Inside.outsideLookupDirs, layerMask);
	}

	// Token: 0x06003FC4 RID: 16324 RVA: 0x00181A14 File Offset: 0x0017FC14
	public static bool IsOutside(Vector3 pos, Transform tr, Vector3[] dirs, int layerMask = 2162688)
	{
		return global::SocketMod_Inside.IsOutside(pos, tr.rotation, dirs, layerMask);
	}

	// Token: 0x06003FC5 RID: 16325 RVA: 0x00181A24 File Offset: 0x0017FC24
	public static bool IsOutside(Vector3 pos, Quaternion rotation, Vector3[] dirs, int layerMask = 2162688)
	{
		bool result;
		using (TimeWarning.New("SocketMod_Inside.IsOutside", 0))
		{
			float num = 20f;
			int num2 = 0;
			bool flag = true;
			for (int i = 0; i < dirs.Length; i++)
			{
				Vector3 direction = rotation * dirs[i];
				RaycastHit raycastHit;
				if (Physics.Raycast(new Ray(pos, direction), out raycastHit, num - 0.5f, layerMask))
				{
					if (raycastHit.collider.gameObject.IsOnLayer(Layer.Construction))
					{
						num2++;
					}
				}
				else
				{
					flag = false;
				}
			}
			if (flag)
			{
				result = (num2 < 2);
			}
			else
			{
				result = true;
			}
		}
		return result;
	}

	// Token: 0x04002C29 RID: 11305
	public bool wantsInside = true;

	// Token: 0x04002C2A RID: 11306
	public bool customDirections;

	// Token: 0x04002C2B RID: 11307
	public Vector3[] customRayDirections;

	// Token: 0x04002C2C RID: 11308
	private static readonly Vector3[] outsideLookupDirs = new Vector3[]
	{
		new Vector3(1f, 1f, 0f).normalized,
		new Vector3(0f, -1f, 0f).normalized,
		new Vector3(0f, 1f, 1f).normalized,
		new Vector3(-1f, 1f, 0f).normalized,
		new Vector3(0f, 0f, 1f).normalized,
		new Vector3(0f, 1f, 0f).normalized,
		new Vector3(1f, 0f, 0.5f).normalized,
		new Vector3(-1f, 0f, 0.5f).normalized
	};
}
