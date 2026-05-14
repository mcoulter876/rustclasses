using System;
using Unity.Collections;
using UnityEngine;

// Token: 0x02000DCE RID: 3534
public class TerrainPlacementMap : global::TerrainMap<bool>
{
	// Token: 0x060061CA RID: 25034 RVA: 0x0022A934 File Offset: 0x00228B34
	public override void Setup()
	{
		this.res = this.terrain.terrainData.alphamapResolution;
		base.InitArrays(this.res * this.res);
		this.Enable();
	}

	// Token: 0x060061CB RID: 25035 RVA: 0x0022A968 File Offset: 0x00228B68
	public override void PostSetup()
	{
		this.res = 0;
		if (this.src == this.dst)
		{
			if (this.src.IsCreated)
			{
				this.src.Dispose();
			}
		}
		else
		{
			if (this.src.IsCreated)
			{
				this.src.Dispose();
			}
			if (this.dst.IsCreated)
			{
				this.dst.Dispose();
			}
		}
		this.src = default(NativeArray<bool>);
		this.dst = default(NativeArray<bool>);
		this.Disable();
	}

	// Token: 0x060061CC RID: 25036 RVA: 0x0022A9F8 File Offset: 0x00228BF8
	public void Enable()
	{
		this.isEnabled = true;
	}

	// Token: 0x060061CD RID: 25037 RVA: 0x0022AA04 File Offset: 0x00228C04
	public void Disable()
	{
		this.isEnabled = false;
	}

	// Token: 0x060061CE RID: 25038 RVA: 0x0022AA10 File Offset: 0x00228C10
	public void Reset()
	{
		for (int i = 0; i < this.res; i++)
		{
			for (int j = 0; j < this.res; j++)
			{
				this.dst[i * this.res + j] = false;
			}
		}
	}

	// Token: 0x060061CF RID: 25039 RVA: 0x0022AA58 File Offset: 0x00228C58
	public bool GetBlocked(Vector3 worldPos)
	{
		float normX = global::TerrainMeta.NormalizeX(worldPos.x);
		float normZ = global::TerrainMeta.NormalizeZ(worldPos.z);
		return this.GetBlocked(normX, normZ);
	}

	// Token: 0x060061D0 RID: 25040 RVA: 0x0022AA88 File Offset: 0x00228C88
	public bool GetBlocked(float normX, float normZ)
	{
		int x = base.Index(normX);
		int z = base.Index(normZ);
		return this.GetBlocked(x, z);
	}

	// Token: 0x060061D1 RID: 25041 RVA: 0x0022AAB0 File Offset: 0x00228CB0
	public bool GetBlocked(int x, int z)
	{
		return this.isEnabled && this.res > 0 && this.src[z * this.res + x];
	}

	// Token: 0x060061D2 RID: 25042 RVA: 0x0022AADC File Offset: 0x00228CDC
	public void SetBlocked(Vector3 worldPos)
	{
		float normX = global::TerrainMeta.NormalizeX(worldPos.x);
		float normZ = global::TerrainMeta.NormalizeZ(worldPos.z);
		this.SetBlocked(normX, normZ);
	}

	// Token: 0x060061D3 RID: 25043 RVA: 0x0022AB0C File Offset: 0x00228D0C
	public void SetBlocked(float normX, float normZ)
	{
		int x = base.Index(normX);
		int z = base.Index(normZ);
		this.SetBlocked(x, z);
	}

	// Token: 0x060061D4 RID: 25044 RVA: 0x0022AB34 File Offset: 0x00228D34
	public void SetBlocked(int x, int z)
	{
		this.dst[z * this.res + x] = true;
	}

	// Token: 0x060061D5 RID: 25045 RVA: 0x0022AB4C File Offset: 0x00228D4C
	public bool GetBlocked(Vector3 worldPos, float radius)
	{
		float normX = global::TerrainMeta.NormalizeX(worldPos.x);
		float normZ = global::TerrainMeta.NormalizeZ(worldPos.z);
		return this.GetBlocked(normX, normZ, radius);
	}

	// Token: 0x060061D6 RID: 25046 RVA: 0x0022AB7C File Offset: 0x00228D7C
	public bool GetBlocked(float normX, float normZ, float radius)
	{
		float num = global::TerrainMeta.OneOverSize.x * radius;
		int num2 = base.Index(normX - num);
		int num3 = base.Index(normX + num);
		int num4 = base.Index(normZ - num);
		int num5 = base.Index(normZ + num);
		for (int i = num4; i <= num5; i++)
		{
			for (int j = num2; j <= num3; j++)
			{
				if (this.src[i * this.res + j])
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x060061D7 RID: 25047 RVA: 0x0022ABF8 File Offset: 0x00228DF8
	public void SetBlocked(Vector3 worldPos, float radius, float fade = 0f)
	{
		float normX = global::TerrainMeta.NormalizeX(worldPos.x);
		float normZ = global::TerrainMeta.NormalizeZ(worldPos.z);
		this.SetBlocked(normX, normZ, radius, fade);
	}

	// Token: 0x060061D8 RID: 25048 RVA: 0x0022AC28 File Offset: 0x00228E28
	public void SetBlocked(float normX, float normZ, float radius, float fade = 0f)
	{
		Action<int, int, float> action = delegate(int x, int z, float lerp)
		{
			if ((double)lerp > 0.5)
			{
				this.dst[z * this.res + x] = true;
			}
		};
		base.ApplyFilter(normX, normZ, radius, fade, action);
	}

	// Token: 0x0400509A RID: 20634
	private bool isEnabled;
}
