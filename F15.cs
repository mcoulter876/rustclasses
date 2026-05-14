using System;
using UnityEngine;

// Token: 0x0200088B RID: 2187
public class F15 : global::BaseCombatEntity
{
	// Token: 0x17000595 RID: 1429
	// (get) Token: 0x06004A26 RID: 18982 RVA: 0x001B0980 File Offset: 0x001AEB80
	protected override float PositionTickRate
	{
		get
		{
			return 0.05f;
		}
	}

	// Token: 0x17000596 RID: 1430
	// (get) Token: 0x06004A27 RID: 18983 RVA: 0x001B0988 File Offset: 0x001AEB88
	protected override bool PositionTickFixedTime
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06004A28 RID: 18984 RVA: 0x001B098C File Offset: 0x001AEB8C
	public override float GetNetworkTime()
	{
		return Time.fixedTime;
	}

	// Token: 0x06004A29 RID: 18985 RVA: 0x001B0994 File Offset: 0x001AEB94
	public float GetDesiredAltitude()
	{
		Vector3 vector = base.transform.position + base.transform.forward * 200f;
		return (global::TerrainMeta.HeightMap.GetHeight(base.transform.position) + global::TerrainMeta.HeightMap.GetHeight(vector) + global::TerrainMeta.HeightMap.GetHeight(vector + Vector3.right * 50f) + global::TerrainMeta.HeightMap.GetHeight(vector - Vector3.right * 50f) + global::TerrainMeta.HeightMap.GetHeight(vector + Vector3.forward * 50f) + global::TerrainMeta.HeightMap.GetHeight(vector - Vector3.forward * 50f)) / 6f + this.defaultAltitude;
	}

	// Token: 0x06004A2A RID: 18986 RVA: 0x001B0A78 File Offset: 0x001AEC78
	public override void ServerInit()
	{
		base.ServerInit();
		base.Invoke(new Action(this.RetireToSunset), 600f);
		this.movePosition = base.transform.position;
		this.movePosition.y = this.defaultAltitude;
		base.transform.position = this.movePosition;
	}

	// Token: 0x06004A2B RID: 18987 RVA: 0x001B0AD8 File Offset: 0x001AECD8
	public void RetireToSunset()
	{
		this.isRetiring = true;
		this.movePosition = new Vector3(10000f, this.defaultAltitude, 10000f);
	}

	// Token: 0x06004A2C RID: 18988 RVA: 0x001B0AFC File Offset: 0x001AECFC
	public void PickNewPatrolPoint()
	{
		this.movePosition = this.pathFinder.GetRandomPatrolPoint();
		float num = 0f;
		if (global::TerrainMeta.HeightMap != null)
		{
			num = global::TerrainMeta.HeightMap.GetHeight(this.movePosition);
		}
		this.movePosition.y = num + this.defaultAltitude;
	}

	// Token: 0x06004A2D RID: 18989 RVA: 0x001B0B54 File Offset: 0x001AED54
	private void FixedUpdate()
	{
		if (base.isClient)
		{
			return;
		}
		if (this.isRetiring && Vector3.Distance(base.transform.position, Vector3.zero) > 4900f)
		{
			base.Invoke(new Action(this.DelayedDestroy), 0f);
		}
		if (base.IsInvoking(new Action(this.DelayedDestroy)))
		{
			return;
		}
		this.altitude = Mathf.Lerp(this.altitude, this.GetDesiredAltitude(), Time.fixedDeltaTime * 0.25f);
		if (Vector3Ex.Distance2D(this.movePosition, base.transform.position) < 10f)
		{
			this.PickNewPatrolPoint();
			this.blockTurningFor = 6f;
		}
		this.blockTurningFor -= Time.fixedDeltaTime;
		bool flag = this.blockTurningFor > 0f;
		this.movePosition.y = this.altitude;
		Vector3 vector = Vector3Ex.Direction(this.movePosition, base.transform.position);
		if (flag)
		{
			Vector3 position = base.transform.position;
			position.y = this.altitude;
			Vector3 a = UnityEngine.QuaternionEx.LookRotationForcedUp(base.transform.forward, Vector3.up) * Vector3.forward;
			vector = Vector3Ex.Direction(position + a * 2000f, base.transform.position);
		}
		Vector3 forward = Vector3.Lerp(base.transform.forward, vector, Time.fixedDeltaTime * this.turnRate);
		base.transform.forward = forward;
		bool flag2 = Vector3.Dot(base.transform.right, vector) > 0.55f;
		bool flag3 = Vector3.Dot(-base.transform.right, vector) > 0.55f;
		base.SetFlag(global::BaseEntity.Flags.Reserved1, flag2, false, true);
		base.SetFlag(global::BaseEntity.Flags.Reserved2, flag3, false, true);
		if (flag3 || flag2)
		{
			this.turnSeconds += Time.fixedDeltaTime;
		}
		else
		{
			this.turnSeconds = 0f;
		}
		if (this.turnSeconds > 10f)
		{
			this.turnSeconds = 0f;
			this.blockTurningFor = 8f;
		}
		base.transform.position += base.transform.forward * this.speed * Time.fixedDeltaTime;
		this.nextMissileTime = Time.realtimeSinceStartup + 10f;
	}

	// Token: 0x06004A2E RID: 18990 RVA: 0x001B0DC0 File Offset: 0x001AEFC0
	public void DelayedDestroy()
	{
		base.Kill(global::BaseNetworkable.DestroyMode.None);
	}

	// Token: 0x040036A1 RID: 13985
	public float speed = 150f;

	// Token: 0x040036A2 RID: 13986
	public float defaultAltitude = 150f;

	// Token: 0x040036A3 RID: 13987
	public float altitude = 250f;

	// Token: 0x040036A4 RID: 13988
	public float altitudeLerpSpeed = 30f;

	// Token: 0x040036A5 RID: 13989
	public float turnRate = 1f;

	// Token: 0x040036A6 RID: 13990
	public float flybySoundLengthUntilMax = 4.5f;

	// Token: 0x040036A7 RID: 13991
	public global::SoundPlayer flybySound;

	// Token: 0x040036A8 RID: 13992
	public GameObject body;

	// Token: 0x040036A9 RID: 13993
	public float rollSpeed = 1f;

	// Token: 0x040036AA RID: 13994
	public Vector3 movePosition;

	// Token: 0x040036AB RID: 13995
	public global::GameObjectRef missilePrefab;

	// Token: 0x040036AC RID: 13996
	private float nextMissileTime;

	// Token: 0x040036AD RID: 13997
	private float blockTurningFor;

	// Token: 0x040036AE RID: 13998
	private bool isRetiring;

	// Token: 0x040036AF RID: 13999
	private global::CH47PathFinder pathFinder = new global::CH47PathFinder();

	// Token: 0x040036B0 RID: 14000
	private float turnSeconds;
}
