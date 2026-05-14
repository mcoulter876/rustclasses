using System;
using Network;
using UnityEngine;

// Token: 0x020002A2 RID: 674
public class SantaSleigh : global::BaseEntity
{
	// Token: 0x06002C2F RID: 11311 RVA: 0x00118728 File Offset: 0x00116928
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("SantaSleigh.OnRpcMessage", 0))
		{
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06002C30 RID: 11312 RVA: 0x00118768 File Offset: 0x00116968
	public override float GetNetworkTime()
	{
		return Time.fixedTime;
	}

	// Token: 0x06002C31 RID: 11313 RVA: 0x00118770 File Offset: 0x00116970
	public void InitDropPosition(Vector3 newDropPosition)
	{
		this.dropPosition = newDropPosition;
		this.dropPosition.y = 0f;
	}

	// Token: 0x06002C32 RID: 11314 RVA: 0x0011878C File Offset: 0x0011698C
	public override void ServerInit()
	{
		base.ServerInit();
		if (this.dropPosition == Vector3.zero)
		{
			this.dropPosition = this.RandomDropPosition();
		}
		this.UpdateDropPosition(this.dropPosition);
		base.Invoke(new Action(this.SendHoHoHo), 0f);
	}

	// Token: 0x06002C33 RID: 11315 RVA: 0x001187E0 File Offset: 0x001169E0
	public void SendHoHoHo()
	{
		base.Invoke(new Action(this.SendHoHoHo), this.hohohospacing + UnityEngine.Random.Range(0f, this.hohoho_additional_spacing));
		base.ClientRPC(global::RpcTarget.NetworkGroup("ClientPlayHoHoHo"));
	}

	// Token: 0x06002C34 RID: 11316 RVA: 0x0011881C File Offset: 0x00116A1C
	public Vector3 RandomDropPosition()
	{
		Vector3 vector = Vector3.zero;
		float num = 100f;
		float x = global::TerrainMeta.Size.x;
		do
		{
			vector = Vector3Ex.Range(-(x / 3f), x / 3f);
		}
		while (this.filter.GetFactor(vector, true, 0f) == 0f && (num -= 1f) > 0f);
		vector.y = 0f;
		return vector;
	}

	// Token: 0x06002C35 RID: 11317 RVA: 0x0011888C File Offset: 0x00116A8C
	public void UpdateDropPosition(Vector3 newDropPosition)
	{
		float x = global::TerrainMeta.Size.x;
		float y = global::SantaSleigh.altitudeAboveTerrain;
		this.startPos = Vector3Ex.Range(-1f, 1f);
		this.startPos.y = 0f;
		this.startPos.Normalize();
		this.startPos *= x * 1.25f;
		this.startPos.y = y;
		this.endPos = this.startPos * -1f;
		this.endPos.y = this.startPos.y;
		this.startPos += newDropPosition;
		this.endPos += newDropPosition;
		this.secondsToTake = Vector3.Distance(this.startPos, this.endPos) / 25f;
		this.secondsToTake *= UnityEngine.Random.Range(0.95f, 1.05f);
		base.transform.SetPositionAndRotation(this.startPos, Quaternion.LookRotation(this.endPos - this.startPos));
		this.dropPosition = newDropPosition;
	}

	// Token: 0x06002C36 RID: 11318 RVA: 0x001189B8 File Offset: 0x00116BB8
	private void FixedUpdate()
	{
		if (!base.isServer)
		{
			return;
		}
		Vector3 vector = base.transform.position;
		Quaternion rotation = base.transform.rotation;
		this.secondsTaken += Time.deltaTime;
		float num = Mathf.InverseLerp(0f, this.secondsToTake, this.secondsTaken);
		if (!this.dropped && num >= 0.5f)
		{
			this.dropped = true;
			global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(this.prefabDrop.resourcePath, this.dropOrigin.transform.position, default(Quaternion), true);
			if (baseEntity)
			{
				baseEntity.globalBroadcast = true;
				baseEntity.Spawn();
			}
		}
		vector = Vector3.Lerp(this.startPos, this.endPos, num);
		Vector3 normalized = (this.endPos - this.startPos).normalized;
		Vector3 vector2 = Vector3.zero;
		if (this.swimScale != Vector3.zero)
		{
			if (this.swimRandom == 0f)
			{
				this.swimRandom = UnityEngine.Random.Range(0f, 20f);
			}
			float num2 = Time.time + this.swimRandom;
			vector2 = new Vector3(Mathf.Sin(num2 * this.swimSpeed.x) * this.swimScale.x, Mathf.Cos(num2 * this.swimSpeed.y) * this.swimScale.y, Mathf.Sin(num2 * this.swimSpeed.z) * this.swimScale.z);
			vector2 = base.transform.InverseTransformDirection(vector2);
			vector += vector2 * this.appliedSwimScale;
		}
		rotation = Quaternion.LookRotation(normalized) * Quaternion.Euler(Mathf.Cos(Time.time * this.swimSpeed.y) * this.appliedSwimRotation, 0f, Mathf.Sin(Time.time * this.swimSpeed.x) * this.appliedSwimRotation);
		Vector3 vector3 = vector;
		float height = global::TerrainMeta.HeightMap.GetHeight(vector3 + base.transform.forward * 30f);
		float height2 = global::TerrainMeta.HeightMap.GetHeight(vector3);
		float num3 = Mathf.Max(height, height2);
		float b = Mathf.Max(global::SantaSleigh.desiredAltitude, num3 + global::SantaSleigh.altitudeAboveTerrain);
		vector3.y = Mathf.Lerp(base.transform.position.y, b, Time.fixedDeltaTime * 0.5f);
		vector = vector3;
		base.transform.hasChanged = true;
		if (num >= 1f)
		{
			base.Kill(global::BaseNetworkable.DestroyMode.None);
		}
		base.transform.SetPositionAndRotation(vector, rotation);
	}

	// Token: 0x06002C37 RID: 11319 RVA: 0x00118C64 File Offset: 0x00116E64
	[ServerVar]
	public static void drop(ConsoleSystem.Arg arg)
	{
		global::BasePlayer basePlayer = arg.Player();
		if (!basePlayer)
		{
			return;
		}
		Debug.Log("Santa Inbound");
		global::BaseEntity baseEntity = global::GameManager.server.CreateEntity("assets/prefabs/misc/xmas/sleigh/santasleigh.prefab", default(Vector3), default(Quaternion), true);
		if (baseEntity)
		{
			baseEntity.GetComponent<global::SantaSleigh>().InitDropPosition(basePlayer.transform.position + new Vector3(0f, 10f, 0f));
			baseEntity.Spawn();
		}
	}

	// Token: 0x04001891 RID: 6289
	public global::GameObjectRef prefabDrop;

	// Token: 0x04001892 RID: 6290
	public global::SpawnFilter filter;

	// Token: 0x04001893 RID: 6291
	public Transform dropOrigin;

	// Token: 0x04001894 RID: 6292
	[ServerVar]
	public static float altitudeAboveTerrain = 50f;

	// Token: 0x04001895 RID: 6293
	[ServerVar]
	public static float desiredAltitude = 60f;

	// Token: 0x04001896 RID: 6294
	public Light bigLight;

	// Token: 0x04001897 RID: 6295
	public global::SoundPlayer hohoho;

	// Token: 0x04001898 RID: 6296
	public float hohohospacing = 4f;

	// Token: 0x04001899 RID: 6297
	public float hohoho_additional_spacing = 2f;

	// Token: 0x0400189A RID: 6298
	public Vector3 swimScale;

	// Token: 0x0400189B RID: 6299
	public Vector3 swimSpeed;

	// Token: 0x0400189C RID: 6300
	public float appliedSwimScale = 1f;

	// Token: 0x0400189D RID: 6301
	public float appliedSwimRotation = 20f;

	// Token: 0x0400189E RID: 6302
	private Vector3 startPos;

	// Token: 0x0400189F RID: 6303
	private Vector3 endPos;

	// Token: 0x040018A0 RID: 6304
	private float secondsToTake;

	// Token: 0x040018A1 RID: 6305
	private float secondsTaken;

	// Token: 0x040018A2 RID: 6306
	private bool dropped;

	// Token: 0x040018A3 RID: 6307
	public Vector3 dropPosition = Vector3.zero;

	// Token: 0x040018A4 RID: 6308
	private float swimRandom;

	// Token: 0x040018A5 RID: 6309
	private const string path = "assets/prefabs/misc/xmas/sleigh/santasleigh.prefab";
}
