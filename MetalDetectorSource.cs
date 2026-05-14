using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000473 RID: 1139
public class MetalDetectorSource : global::BaseEntity, global::IMetalDetectable
{
	// Token: 0x17000410 RID: 1040
	// (get) Token: 0x0600391D RID: 14621 RVA: 0x00164660 File Offset: 0x00162860
	// (set) Token: 0x0600391E RID: 14622 RVA: 0x00164668 File Offset: 0x00162868
	public float SpawnRadius { get; private set; }

	// Token: 0x17000411 RID: 1041
	// (get) Token: 0x0600391F RID: 14623 RVA: 0x00164674 File Offset: 0x00162874
	// (set) Token: 0x06003920 RID: 14624 RVA: 0x0016467C File Offset: 0x0016287C
	public List<Vector3> SpawnLocations { get; private set; } = new List<Vector3>();

	// Token: 0x06003921 RID: 14625 RVA: 0x00164688 File Offset: 0x00162888
	[ServerVar]
	public static void ServerCountSources()
	{
		Debug.Log("Server sources: " + global::MetalDetectorSource.ServerCount.ToString());
	}

	// Token: 0x06003922 RID: 14626 RVA: 0x001646A4 File Offset: 0x001628A4
	public override void ServerInit()
	{
		base.ServerInit();
		base.limitNetworking = true;
		global::MetalDetectorSource.ServerCount++;
		this.SpawnRadius = UnityEngine.Random.Range(this.SpawnRadiusMin, this.SpawnRadiusMax);
		this.ResetTimeout();
		base.Invoke(new Action(this.SpawnSources), UnityEngine.Random.Range(0.1f, 1.5f));
	}

	// Token: 0x06003923 RID: 14627 RVA: 0x00164708 File Offset: 0x00162908
	internal override void DoServerDestroy()
	{
		base.DoServerDestroy();
		global::MetalDetectorSource.ServerCount--;
	}

	// Token: 0x06003924 RID: 14628 RVA: 0x0016471C File Offset: 0x0016291C
	private void SpawnSources()
	{
		this.SpawnLocations.Clear();
		int num = UnityEngine.Random.Range(this.MinSources, this.MaxSources);
		for (int i = 0; i < num; i++)
		{
			this.TrySpawnSource();
		}
		this.KillIfNoSources();
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06003925 RID: 14629 RVA: 0x00164768 File Offset: 0x00162968
	private void TrySpawnSource()
	{
		bool flag = true;
		int num = 0;
		while (flag)
		{
			Vector3 vector = UnityEngine.Random.insideUnitCircle;
			Vector3 pos = base.transform.position + new Vector3(vector.x, 0f, vector.y) * (this.SpawnRadius - this.SpawnRadiusBuffer);
			bool flag2 = this.ValidateSourcePosition(ref pos);
			if (flag2)
			{
				this.AddSource(pos);
			}
			flag = (!flag2 && ++num < global::MetalDetectorSource.AttemptsPerSubSourceSpawn);
		}
	}

	// Token: 0x06003926 RID: 14630 RVA: 0x001647E8 File Offset: 0x001629E8
	private bool ValidateSourcePosition(ref Vector3 pos)
	{
		RaycastHit raycastHit;
		if (Physics.Raycast(pos + Vector3.up, Vector3.down, out raycastHit, 4f, 8388608))
		{
			foreach (Vector3 b in this.SpawnLocations)
			{
				if (Vector3.SqrMagnitude(raycastHit.point - b) < global::MetalDetectorSource.MinDistanceBetweenSubSources * global::MetalDetectorSource.MinDistanceBetweenSubSources)
				{
					return false;
				}
			}
			if (!global::GamePhysics.LineOfSight(raycastHit.point, raycastHit.point + Vector3.up * 4f, 1075904769, null))
			{
				return false;
			}
			if (!global::GamePhysics.LineOfSight(base.transform.position, raycastHit.point, 1075904769, null))
			{
				return false;
			}
			pos = raycastHit.point;
			return true;
		}
		return false;
	}

	// Token: 0x06003927 RID: 14631 RVA: 0x001648E8 File Offset: 0x00162AE8
	private void ResetTimeout()
	{
		base.CancelInvoke(new Action(this.Timeout));
		base.Invoke(new Action(this.Timeout), global::MetalDetectorSource.TimeoutDuration * UnityEngine.Random.Range(0.8f, 1.2f));
	}

	// Token: 0x06003928 RID: 14632 RVA: 0x00164924 File Offset: 0x00162B24
	private void Timeout()
	{
		base.Kill(global::BaseNetworkable.DestroyMode.None);
	}

	// Token: 0x06003929 RID: 14633 RVA: 0x00164930 File Offset: 0x00162B30
	private void KillIfNoSources()
	{
		if (this.SpawnLocations.Count == 0)
		{
			base.Kill(global::BaseNetworkable.DestroyMode.None);
		}
	}

	// Token: 0x0600392A RID: 14634 RVA: 0x00164948 File Offset: 0x00162B48
	private void AddSource(Vector3 pos)
	{
		this.SpawnLocations.Add(pos);
	}

	// Token: 0x0600392B RID: 14635 RVA: 0x00164958 File Offset: 0x00162B58
	private void RemoveSource(Vector3 pos)
	{
		this.SpawnLocations.Remove(pos);
		this.KillIfNoSources();
	}

	// Token: 0x0600392C RID: 14636 RVA: 0x00164970 File Offset: 0x00162B70
	public Vector3 FindNearestSubSource(Vector3 scanPosition)
	{
		float num = float.PositiveInfinity;
		Vector3 result = scanPosition;
		foreach (Vector3 vector in this.SpawnLocations)
		{
			float num2 = Vector3.SqrMagnitude(scanPosition - vector);
			if (num2 < num)
			{
				num = num2;
				result = vector;
			}
		}
		return result;
	}

	// Token: 0x0600392D RID: 14637 RVA: 0x001649E0 File Offset: 0x00162BE0
	public void RemoveSweetSpotAndCreateFlag(Vector3 position)
	{
		bool flag = false;
		for (int i = this.SpawnLocations.Count - 1; i >= 0; i--)
		{
			Vector3 vector = this.SpawnLocations[i];
			if (Vector3.SqrMagnitude(position - vector) <= 0.040000003f)
			{
				this.RemoveSource(vector);
				this.CreateFlag(vector);
				flag = true;
			}
		}
		if (flag)
		{
			base.SendNetworkUpdateImmediate();
		}
	}

	// Token: 0x0600392E RID: 14638 RVA: 0x00164A40 File Offset: 0x00162C40
	private void CreateFlag(Vector3 pos)
	{
		global::GameManager.server.CreateEntity(this.FlagPrefab.resourcePath, pos, Quaternion.Euler(0f, (float)UnityEngine.Random.Range(0, 360), 0f), true).Spawn();
		global::Effect.server.Run(this.EffectPrefab.resourcePath, pos + Vector3.up * 0.1f, Vector3.up, null, false, null, 0, global::Effect.Type.Generic);
	}

	// Token: 0x0600392F RID: 14639 RVA: 0x00164AB4 File Offset: 0x00162CB4
	public bool VerifySweetSpotPosition(Vector3 playerPos, Vector3 pos, out Vector3 spotPos)
	{
		spotPos = playerPos;
		if (Vector3.SqrMagnitude(playerPos - pos) >= 4f)
		{
			return false;
		}
		foreach (Vector3 vector in this.SpawnLocations)
		{
			if (Vector3.SqrMagnitude(pos - vector) <= 0.25f)
			{
				spotPos = vector;
				return true;
			}
		}
		return false;
	}

	// Token: 0x06003930 RID: 14640 RVA: 0x00164B40 File Offset: 0x00162D40
	public List<Vector3> GetScanLocations()
	{
		return this.SpawnLocations;
	}

	// Token: 0x06003931 RID: 14641 RVA: 0x00164B48 File Offset: 0x00162D48
	public Vector3 GetNearestPosition(Vector3 pos)
	{
		return this.FindNearestSubSource(pos);
	}

	// Token: 0x06003932 RID: 14642 RVA: 0x00164B54 File Offset: 0x00162D54
	public bool VerifyScanPosition(Vector3 playerPos, Vector3 pos, out Vector3 spotPos)
	{
		return this.VerifySweetSpotPosition(playerPos, pos, out spotPos);
	}

	// Token: 0x06003933 RID: 14643 RVA: 0x00164B60 File Offset: 0x00162D60
	public void Detected(Vector3 pos)
	{
		this.RemoveSweetSpotAndCreateFlag(pos);
	}

	// Token: 0x06003934 RID: 14644 RVA: 0x00164B6C File Offset: 0x00162D6C
	public float GetRadius()
	{
		return this.SpawnRadius;
	}

	// Token: 0x06003935 RID: 14645 RVA: 0x00164B74 File Offset: 0x00162D74
	public virtual bool IsValidSource(global::BasePlayer forPlayer)
	{
		return true;
	}

	// Token: 0x040024EB RID: 9451
	[ServerVar(Help = "Population active on the server, per square km", ShowInAdminUI = true)]
	public static float Population = 1200f;

	// Token: 0x040024EC RID: 9452
	[ServerVar]
	public static int AttemptsPerSubSourceSpawn = 5;

	// Token: 0x040024ED RID: 9453
	[ServerVar]
	public static float MinDistanceBetweenSubSources = 1.5f;

	// Token: 0x040024EE RID: 9454
	[ServerVar]
	public static float TimeoutDuration = 7200f;

	// Token: 0x040024EF RID: 9455
	public static int ServerCount = 0;

	// Token: 0x040024F0 RID: 9456
	[ClientVar(Saved = true)]
	public static bool DrawEditorGizmos = false;

	// Token: 0x040024F1 RID: 9457
	public int MinSources = 2;

	// Token: 0x040024F2 RID: 9458
	public int MaxSources = 5;

	// Token: 0x040024F3 RID: 9459
	public float SpawnRadiusMin = 4f;

	// Token: 0x040024F4 RID: 9460
	public float SpawnRadiusMax = 6f;

	// Token: 0x040024F5 RID: 9461
	public float SpawnRadiusBuffer = 1f;

	// Token: 0x040024F6 RID: 9462
	public global::GameObjectRef FlagPrefab;

	// Token: 0x040024F7 RID: 9463
	public global::GameObjectRef EffectPrefab;

	// Token: 0x040024FA RID: 9466
	public const int placementMask = 8388608;

	// Token: 0x040024FB RID: 9467
	public const int blockMask = 1075904769;
}
