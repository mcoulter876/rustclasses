using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using ConVar;
using Facepunch;
using Network;
using ProtoBuf;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x0200031F RID: 799
public class ZiplineLaunchPoint : global::BaseEntity
{
	// Token: 0x06003324 RID: 13092 RVA: 0x00149820 File Offset: 0x00147A20
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("ZiplineLaunchPoint.OnRpcMessage", 0))
		{
			if (rpc == 2256922575U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - MountPlayer ");
				}
				using (TimeWarning.New("MountPlayer", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(2256922575U, "MountPlayer", this, player, 2UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(2256922575U, "MountPlayer", this, player, 3f))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg2 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.MountPlayer(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in MountPlayer", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06003325 RID: 13093 RVA: 0x001499F0 File Offset: 0x00147BF0
	public override void ResetState()
	{
		base.ResetState();
		this.ziplineTargets.Clear();
		this.linePoints = null;
	}

	// Token: 0x06003326 RID: 13094 RVA: 0x00149A0C File Offset: 0x00147C0C
	public override void PostMapEntitySpawn()
	{
		base.PostMapEntitySpawn();
		this.FindZiplineTarget(ref this.ziplineTargets);
		this.CalculateZiplinePoints(this.ziplineTargets, ref this.linePoints);
		if (this.ziplineTargets.Count == 0)
		{
			base.Kill(global::BaseNetworkable.DestroyMode.None);
			return;
		}
		Vector3 a = this.linePoints[0];
		List<Vector3> list = this.linePoints;
		if (Vector3.Distance(a, list[list.Count - 1]) > 100f && this.ArrivalPointRef != null && this.ArrivalPointRef.isValid)
		{
			global::GameManager gameManager = base.gameManager;
			string resourcePath = this.ArrivalPointRef.resourcePath;
			List<Vector3> list2 = this.linePoints;
			global::ZiplineArrivalPoint ziplineArrivalPoint = gameManager.CreateEntity(resourcePath, list2[list2.Count - 1], default(Quaternion), true) as global::ZiplineArrivalPoint;
			ziplineArrivalPoint.SetPositions(this.linePoints);
			ziplineArrivalPoint.Spawn();
		}
		this.UpdateBuildingBlocks();
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06003327 RID: 13095 RVA: 0x00149AE8 File Offset: 0x00147CE8
	public void FindZiplineTarget(ref List<Vector3> foundPositions)
	{
		foundPositions.Clear();
		Vector3 position = this.LineDeparturePoint.position;
		List<global::ZiplineTarget> list = Facepunch.Pool.Get<List<global::ZiplineTarget>>();
		global::GamePhysics.OverlapSphere<global::ZiplineTarget>(position + base.transform.forward * 185f, 185f, list, 1084293377, QueryTriggerInteraction.Ignore);
		float num = float.MinValue;
		float num2 = 3f;
		foreach (global::ZiplineTarget ziplineTarget in list)
		{
			if (!ziplineTarget.IsChainPoint)
			{
				Vector3 position2 = ziplineTarget.transform.position;
				float num3 = Vector3.Dot((position2.WithY(position.y) - position).normalized, base.transform.forward);
				float num4 = Vector3.Dot((position - position2.WithY(position.y)).normalized, ziplineTarget.transform.forward);
				float num5 = Vector3.Distance(position, position2) + (position2.y - position.y);
				float num6 = num5 * num3 * num4;
				if (num3 > 0.2f && ziplineTarget.IsValidPosition(position) && position.y + num2 > position2.y && num5 > 10f && num6 > num)
				{
					if (this.CheckLineOfSight(position, position2))
					{
						num = num6;
						global::ZiplineTarget ziplineTarget2 = ziplineTarget;
						foundPositions.Clear();
						foundPositions.Add(ziplineTarget2.transform.position);
					}
					else
					{
						foreach (global::ZiplineTarget ziplineTarget3 in list)
						{
							if (ziplineTarget3.IsChainPoint && ziplineTarget3.IsValidChainPoint(position, position2))
							{
								Vector3 position3 = ziplineTarget3.transform.position;
								num3 = Vector3.Dot((position3.WithY(position.y) - position).normalized, base.transform.forward);
								num4 = Vector3.Dot((position - position3.WithY(position.y)).normalized, ziplineTarget3.transform.forward);
								num6 = num5 * num3 * num4;
								bool flag = this.CheckLineOfSight(position, ziplineTarget3.transform.position);
								bool flag2 = this.CheckLineOfSight(ziplineTarget3.transform.position, position2);
								if (flag && flag2)
								{
									num = num6;
									global::ZiplineTarget ziplineTarget2 = ziplineTarget;
									foundPositions.Clear();
									foundPositions.Add(ziplineTarget3.transform.position);
									foundPositions.Add(ziplineTarget2.transform.position);
								}
								else if (flag)
								{
									foreach (global::ZiplineTarget ziplineTarget4 in list)
									{
										if (!(ziplineTarget4 == ziplineTarget3) && ziplineTarget4.IsValidChainPoint(ziplineTarget3.Target.position, ziplineTarget.Target.position))
										{
											bool flag3 = this.CheckLineOfSight(ziplineTarget3.transform.position, ziplineTarget4.transform.position);
											bool flag4 = this.CheckLineOfSight(ziplineTarget4.transform.position, ziplineTarget.transform.position);
											if (flag3 && flag4)
											{
												num = num6;
												global::ZiplineTarget ziplineTarget2 = ziplineTarget;
												foundPositions.Clear();
												foundPositions.Add(ziplineTarget3.transform.position);
												foundPositions.Add(ziplineTarget4.transform.position);
												foundPositions.Add(ziplineTarget2.transform.position);
											}
										}
									}
								}
							}
						}
					}
				}
			}
		}
	}

	// Token: 0x06003328 RID: 13096 RVA: 0x00149EF0 File Offset: 0x001480F0
	public bool CheckLineOfSight(Vector3 from, Vector3 to)
	{
		Vector3 vector = this.CalculateLineMidPoint(from, to) - Vector3.up * 0.75f;
		return global::GamePhysics.LineOfSightRadius(from, to, 1084293377, 0.5f, 2f, null) && global::GamePhysics.LineOfSightRadius(from, vector, 1084293377, 0.5f, 2f, null) && global::GamePhysics.LineOfSightRadius(vector, to, 1084293377, 0.5f, 2f, null);
	}

	// Token: 0x06003329 RID: 13097 RVA: 0x00149F68 File Offset: 0x00148168
	[global::BaseEntity.RPC_Server.CallsPerSecond(2UL)]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server]
	public void MountPlayer(global::BaseEntity.RPCMessage msg)
	{
		if (base.IsBusy())
		{
			return;
		}
		if (msg.player == null)
		{
			return;
		}
		if (!msg.player.CanInteract())
		{
			return;
		}
		if (msg.player.Distance(this.LineDeparturePoint.position) > 3f)
		{
			return;
		}
		if (!this.IsPlayerFacingValidDirection(msg.player))
		{
			return;
		}
		if (this.ziplineTargets.Count == 0)
		{
			return;
		}
		Vector3 position = this.LineDeparturePoint.position;
		Quaternion lineStartRot = Quaternion.LookRotation((this.ziplineTargets[0].WithY(position.y) - position).normalized);
		Quaternion rot = Quaternion.LookRotation((position - msg.player.transform.position.WithY(position.y)).normalized);
		global::ZiplineMountable ziplineMountable = base.gameManager.CreateEntity(this.MountableRef.resourcePath, msg.player.transform.position + Vector3.up * 2.1f, rot, true) as global::ZiplineMountable;
		if (ziplineMountable != null)
		{
			this.CalculateZiplinePoints(this.ziplineTargets, ref this.linePoints);
			ziplineMountable.SetDestination(this.linePoints, position, lineStartRot);
			ziplineMountable.Spawn();
			ziplineMountable.MountPlayer(msg.player);
			if (msg.player.GetMounted() != ziplineMountable)
			{
				ziplineMountable.Kill(global::BaseNetworkable.DestroyMode.None);
			}
			base.SetFlag(global::BaseEntity.Flags.Busy, true, false, true);
			base.Invoke(new Action(this.ClearBusy), 2f);
		}
	}

	// Token: 0x0600332A RID: 13098 RVA: 0x0014A0FC File Offset: 0x001482FC
	public void ClearBusy()
	{
		base.SetFlag(global::BaseEntity.Flags.Busy, false, false, true);
	}

	// Token: 0x0600332B RID: 13099 RVA: 0x0014A10C File Offset: 0x0014830C
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		if (info.msg.zipline == null)
		{
			info.msg.zipline = Facepunch.Pool.Get<Zipline>();
		}
		info.msg.zipline.destinationPoints = Facepunch.Pool.Get<List<VectorData>>();
		foreach (Vector3 vector in this.ziplineTargets)
		{
			info.msg.zipline.destinationPoints.Add(new VectorData(vector.x, vector.y, vector.z));
		}
	}

	// Token: 0x0600332C RID: 13100 RVA: 0x0014A1C0 File Offset: 0x001483C0
	[ServerVar(ServerAdmin = true)]
	public static void report(ConsoleSystem.Arg arg)
	{
		float num = 0f;
		int num2 = 0;
		int num3 = 0;
		foreach (global::BaseNetworkable baseNetworkable in global::BaseNetworkable.serverEntities)
		{
			global::ZiplineLaunchPoint ziplineLaunchPoint = baseNetworkable as global::ZiplineLaunchPoint;
			if (ziplineLaunchPoint != null)
			{
				float lineLength = ziplineLaunchPoint.GetLineLength();
				num2++;
				num += lineLength;
			}
			else if (baseNetworkable is global::ZiplineArrivalPoint)
			{
				num3++;
			}
		}
		arg.ReplyWith(string.Format("{0} ziplines, total distance: {1:F2}, avg length: {2:F2}, arrival points: {3}", new object[]
		{
			num2,
			num,
			num / (float)num2,
			num3
		}));
	}

	// Token: 0x0600332D RID: 13101 RVA: 0x0014A284 File Offset: 0x00148484
	[ServerVar(ServerAdmin = true)]
	public static void highlight(ConsoleSystem.Arg arg)
	{
		foreach (global::BaseNetworkable baseNetworkable in global::BaseNetworkable.serverEntities)
		{
			global::ZiplineLaunchPoint ziplineLaunchPoint = baseNetworkable as global::ZiplineLaunchPoint;
			if (ziplineLaunchPoint != null)
			{
				global::BasePlayer basePlayer = arg.Player();
				string command = "ddraw.arrow";
				object[] array = new object[7];
				array[0] = "60";
				array[1] = Color.red;
				array[2] = ziplineLaunchPoint.transform.position;
				int num = 3;
				List<Vector3> list = ziplineLaunchPoint.ziplineTargets;
				array[num] = list[list.Count - 1];
				array[4] = 25;
				array[5] = 0;
				array[6] = 0;
				basePlayer.SendConsoleCommand(command, array);
			}
		}
	}

	// Token: 0x0600332E RID: 13102 RVA: 0x0014A354 File Offset: 0x00148554
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.zipline != null)
		{
			this.ziplineTargets.Clear();
			foreach (VectorData v in info.msg.zipline.destinationPoints)
			{
				this.ziplineTargets.Add(v);
			}
		}
	}

	// Token: 0x0600332F RID: 13103 RVA: 0x0014A3DC File Offset: 0x001485DC
	public void CalculateZiplinePoints(List<Vector3> targets, ref List<Vector3> points)
	{
		if (points != null || targets.Count == 0)
		{
			return;
		}
		Vector3[] array = new Vector3[targets.Count + 1];
		array[0] = this.LineDeparturePoint.position;
		for (int i = 0; i < targets.Count; i++)
		{
			array[i + 1] = targets[i];
		}
		float[] array2 = new float[array.Length];
		for (int j = 0; j < array2.Length; j++)
		{
			array2[j] = this.LineSlackAmount;
		}
		points = new List<Vector3>();
		global::Bezier.ApplyLineSlack(array, array2, ref points, 25, null);
	}

	// Token: 0x06003330 RID: 13104 RVA: 0x0014A46C File Offset: 0x0014866C
	public Vector3 CalculateLineMidPoint(Vector3 start, Vector3 endPoint)
	{
		Vector3 result = Vector3.Lerp(start, endPoint, 0.5f);
		result.y -= this.LineSlackAmount;
		return result;
	}

	// Token: 0x06003331 RID: 13105 RVA: 0x0014A498 File Offset: 0x00148698
	public void UpdateBuildingBlocks()
	{
		BoxCollider[] array = this.BuildingBlocks;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].gameObject.SetActive(false);
		}
		array = this.PointBuildingBlocks;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].gameObject.SetActive(false);
		}
		global::SpawnableBoundsBlocker[] spawnableBoundsBlockers = this.SpawnableBoundsBlockers;
		for (int i = 0; i < spawnableBoundsBlockers.Length; i++)
		{
			spawnableBoundsBlockers[i].gameObject.SetActive(false);
		}
		int num = 0;
		if (this.ziplineTargets.Count > 0)
		{
			Vector3 vector = Vector3.zero;
			int startIndex = 0;
			for (int j = 0; j < this.linePoints.Count; j++)
			{
				if (j != 0 && (!base.isClient || j != 1))
				{
					Vector3 vector2 = this.linePoints[j];
					Vector3 normalized = (vector2 - this.linePoints[j - 1].WithY(vector2.y)).normalized;
					if (vector != Vector3.zero && Vector3.Dot(normalized, vector) < 0.98f)
					{
						if (num < this.BuildingBlocks.Length)
						{
							this.<UpdateBuildingBlocks>g__SetUpBuildingBlock|26_0(this.BuildingBlocks[num], this.PointBuildingBlocks[num], this.SpawnableBoundsBlockers[num++], startIndex, j - 1);
						}
						startIndex = j - 1;
					}
					vector = normalized;
				}
			}
			if (num < this.BuildingBlocks.Length)
			{
				this.<UpdateBuildingBlocks>g__SetUpBuildingBlock|26_0(this.BuildingBlocks[num], this.PointBuildingBlocks[num], this.SpawnableBoundsBlockers[num], startIndex, this.linePoints.Count - 1);
			}
		}
	}

	// Token: 0x06003332 RID: 13106 RVA: 0x0014A634 File Offset: 0x00148834
	public bool IsPlayerFacingValidDirection(global::BasePlayer ply)
	{
		return Vector3.Dot(ply.eyes.HeadForward(), base.transform.forward) > 0.2f;
	}

	// Token: 0x06003333 RID: 13107 RVA: 0x0014A658 File Offset: 0x00148858
	public float GetLineLength()
	{
		if (this.linePoints == null)
		{
			return 0f;
		}
		float num = 0f;
		for (int i = 0; i < this.linePoints.Count - 1; i++)
		{
			num += Vector3.Distance(this.linePoints[i], this.linePoints[i + 1]);
		}
		return num;
	}

	// Token: 0x06003335 RID: 13109 RVA: 0x0014A6D4 File Offset: 0x001488D4
	[CompilerGenerated]
	private void <UpdateBuildingBlocks>g__SetUpBuildingBlock|26_0(BoxCollider longCollider, BoxCollider pointCollider, global::SpawnableBoundsBlocker spawnBlocker, int startIndex, int endIndex)
	{
		Vector3 a = this.linePoints[startIndex];
		Vector3 b = this.linePoints[endIndex];
		Vector3 vector = Vector3.zero;
		Quaternion rotation = Quaternion.LookRotation((a - b).normalized, Vector3.up);
		Vector3 position = Vector3.Lerp(a, b, 0.5f);
		longCollider.transform.position = position;
		longCollider.transform.rotation = rotation;
		for (int i = startIndex; i < endIndex; i++)
		{
			Vector3 vector2 = longCollider.transform.InverseTransformPoint(this.linePoints[i]);
			if (vector2.y < vector.y)
			{
				vector = vector2;
			}
		}
		float num = Mathf.Abs(vector.y) + 2f;
		float z = Vector3.Distance(a, b);
		Vector3 vector3 = spawnBlocker.BoxCollider.size = new Vector3(0.5f, num, z) + Vector3.one;
		longCollider.size = vector3;
		BoxCollider boxCollider = spawnBlocker.BoxCollider;
		vector3 = new Vector3(0f, -(num * 0.5f), 0f);
		boxCollider.center = vector3;
		longCollider.center = vector3;
		longCollider.gameObject.SetActive(true);
		pointCollider.transform.position = this.linePoints[endIndex];
		pointCollider.gameObject.SetActive(true);
		spawnBlocker.gameObject.SetActive(true);
		if (base.isServer)
		{
			spawnBlocker.ClearTrees();
		}
	}

	// Token: 0x04001E1C RID: 7708
	public Transform LineDeparturePoint;

	// Token: 0x04001E1D RID: 7709
	public LineRenderer ZiplineRenderer;

	// Token: 0x04001E1E RID: 7710
	public Collider MountCollider;

	// Token: 0x04001E1F RID: 7711
	public BoxCollider[] BuildingBlocks;

	// Token: 0x04001E20 RID: 7712
	public BoxCollider[] PointBuildingBlocks;

	// Token: 0x04001E21 RID: 7713
	public global::SpawnableBoundsBlocker[] SpawnableBoundsBlockers;

	// Token: 0x04001E22 RID: 7714
	public global::GameObjectRef MountableRef;

	// Token: 0x04001E23 RID: 7715
	public float LineSlackAmount = 2f;

	// Token: 0x04001E24 RID: 7716
	public bool RegenLine;

	// Token: 0x04001E25 RID: 7717
	public List<Vector3> ziplineTargets = new List<Vector3>();

	// Token: 0x04001E26 RID: 7718
	private List<Vector3> linePoints;

	// Token: 0x04001E27 RID: 7719
	public global::GameObjectRef ArrivalPointRef;

	// Token: 0x04001E28 RID: 7720
	private const float MaxZiplineLength = 185f;
}
