using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using Network;
using ProtoBuf;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020002CA RID: 714
public class SprayCanSpray_Freehand : global::SprayCanSpray
{
	// Token: 0x06002E54 RID: 11860 RVA: 0x00127150 File Offset: 0x00125350
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("SprayCanSpray_Freehand.OnRpcMessage", 0))
		{
			if (rpc == 2020094435U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - Server_AddPointMidSpray ");
				}
				using (TimeWarning.New("Server_AddPointMidSpray", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						long position = msg.read.Position;
						if (!global::BaseEntity.RPC_Server.InputValidation.Test(msg.read.Read<Vector3>()))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.InputValidation.Test(msg.read.Read<Vector3>()))
						{
							return true;
						}
						msg.read.Position = position;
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
							this.Server_AddPointMidSpray(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in Server_AddPointMidSpray", true);
					}
				}
				return true;
			}
			if (rpc == 117883393U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - Server_FinishEditing ");
				}
				using (TimeWarning.New("Server_FinishEditing", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						long position2 = msg.read.Position;
						msg.read.Read<int>();
						using (SprayList sprayList = msg.read.Proto<SprayList>(null))
						{
							foreach (LinePoint linePoint in sprayList.linePoints)
							{
								if (!global::BaseEntity.RPC_Server.InputValidation.Test(linePoint.localPosition))
								{
									return true;
								}
								if (!global::BaseEntity.RPC_Server.InputValidation.Test(linePoint.worldNormal))
								{
									return true;
								}
							}
							msg.read.Position = position2;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg3 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.Server_FinishEditing(msg3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in Server_FinishEditing", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x17000343 RID: 835
	// (get) Token: 0x06002E55 RID: 11861 RVA: 0x00127548 File Offset: 0x00125748
	private bool AcceptingChanges
	{
		get
		{
			return this.editingPlayer.IsValid(true);
		}
	}

	// Token: 0x06002E56 RID: 11862 RVA: 0x00127558 File Offset: 0x00125758
	public override bool ShouldNetworkOwnerInfo()
	{
		return true;
	}

	// Token: 0x06002E57 RID: 11863 RVA: 0x0012755C File Offset: 0x0012575C
	public override void PostServerLoad()
	{
		base.PostServerLoad();
		if (this.LinePoints == null || this.LinePoints.Count == 0)
		{
			base.Kill(global::BaseNetworkable.DestroyMode.None);
		}
	}

	// Token: 0x06002E58 RID: 11864 RVA: 0x00127580 File Offset: 0x00125780
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		if (info.msg.sprayLine == null)
		{
			info.msg.sprayLine = Facepunch.Pool.Get<SprayLine>();
		}
		if (info.msg.sprayLine.linePoints == null)
		{
			info.msg.sprayLine.linePoints = Facepunch.Pool.Get<List<LinePoint>>();
		}
		bool flag = this.AcceptingChanges && info.forDisk;
		if (this.LinePoints != null && !flag)
		{
			this.CopyPoints(this.LinePoints, info.msg.sprayLine.linePoints);
		}
		info.msg.sprayLine.width = this.width;
		info.msg.sprayLine.colour = new Vector3(this.colour.r, this.colour.g, this.colour.b);
		if (!info.forDisk)
		{
			info.msg.sprayLine.editingPlayer = this.editingPlayer.uid;
		}
	}

	// Token: 0x06002E59 RID: 11865 RVA: 0x00127680 File Offset: 0x00125880
	public void SetColour(Color newColour)
	{
		this.colour = newColour;
	}

	// Token: 0x06002E5A RID: 11866 RVA: 0x0012768C File Offset: 0x0012588C
	public void SetWidth(float lineWidth)
	{
		this.width = lineWidth;
	}

	// Token: 0x06002E5B RID: 11867 RVA: 0x00127698 File Offset: 0x00125898
	[global::BaseEntity.RPC_Server.InputValidation(new Type[]
	{
		typeof(Vector3),
		typeof(Vector3)
	})]
	[global::BaseEntity.RPC_Server]
	private void Server_AddPointMidSpray(global::BaseEntity.RPCMessage msg)
	{
		if (!this.AcceptingChanges || this.editingPlayer.Get(true) != msg.player)
		{
			return;
		}
		if (this.LinePoints.Count + 1 > 60)
		{
			return;
		}
		Vector3 vector = msg.read.Vector3();
		Vector3 worldNormal = msg.read.Vector3();
		if (Vector3.Distance(vector, this.LinePoints[0].LocalPosition) >= 10f)
		{
			return;
		}
		this.LinePoints.Add(new global::AlignedLineDrawer.LinePoint
		{
			LocalPosition = vector,
			WorldNormal = worldNormal
		});
		this.UpdateGroundWatch();
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06002E5C RID: 11868 RVA: 0x00127744 File Offset: 0x00125944
	public void EnableChanges(global::BasePlayer byPlayer)
	{
		base.OwnerID = byPlayer.userID;
		this.editingPlayer.Set(byPlayer);
		base.Invoke(new Action(this.TimeoutEditing), 30f);
	}

	// Token: 0x06002E5D RID: 11869 RVA: 0x0012777C File Offset: 0x0012597C
	public void TimeoutEditing()
	{
		if (this.editingPlayer.IsSet)
		{
			this.editingPlayer.Set(null);
			base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
			base.Kill(global::BaseNetworkable.DestroyMode.None);
		}
	}

	// Token: 0x06002E5E RID: 11870 RVA: 0x001277A8 File Offset: 0x001259A8
	[global::BaseEntity.RPC_Server.InputValidation(new Type[]
	{
		typeof(int),
		typeof(SprayList)
	})]
	[global::BaseEntity.RPC_Server]
	private void Server_FinishEditing(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer basePlayer = this.editingPlayer.Get(true);
		if (msg.player != basePlayer)
		{
			return;
		}
		bool allowNewSprayImmediately = msg.read.Int32() == 1;
		if (basePlayer != null && basePlayer.GetHeldEntity() != null)
		{
			global::SprayCan sprayCan = basePlayer.GetHeldEntity() as global::SprayCan;
			if (sprayCan != null)
			{
				sprayCan.ClearPaintingLine(allowNewSprayImmediately);
			}
		}
		this.editingPlayer.Set(null);
		using (SprayList sprayList = msg.read.Proto<SprayList>(null))
		{
			int count = sprayList.linePoints.Count;
			if (count > 70)
			{
				base.Kill(global::BaseNetworkable.DestroyMode.None);
			}
			else if (this.LinePoints.Count <= 1)
			{
				base.Kill(global::BaseNetworkable.DestroyMode.None);
			}
			else
			{
				foreach (global::AlignedLineDrawer.LinePoint linePoint in this.LinePoints)
				{
					if (linePoint.LocalPosition.IsNaNOrInfinity() || linePoint.WorldNormal.IsNaNOrInfinity())
					{
						base.Kill(global::BaseNetworkable.DestroyMode.None);
						return;
					}
				}
				base.CancelInvoke(new Action(this.TimeoutEditing));
				this.LinePoints.Clear();
				for (int i = 0; i < count; i++)
				{
					if (sprayList.linePoints[i].localPosition.sqrMagnitude < 100f)
					{
						this.LinePoints.Add(new global::AlignedLineDrawer.LinePoint
						{
							LocalPosition = sprayList.linePoints[i].localPosition,
							WorldNormal = sprayList.linePoints[i].worldNormal
						});
					}
				}
				this.OnDeployed(null, basePlayer, null);
				this.UpdateGroundWatch();
				base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
			}
		}
	}

	// Token: 0x06002E5F RID: 11871 RVA: 0x001279A4 File Offset: 0x00125BA4
	public void AddInitialPoint(Vector3 atNormal)
	{
		this.LinePoints = new List<global::AlignedLineDrawer.LinePoint>
		{
			new global::AlignedLineDrawer.LinePoint
			{
				LocalPosition = Vector3.zero,
				WorldNormal = atNormal
			}
		};
	}

	// Token: 0x06002E60 RID: 11872 RVA: 0x001279E0 File Offset: 0x00125BE0
	private void UpdateGroundWatch()
	{
		if (base.isServer && this.LinePoints.Count > 1)
		{
			Vector3 groundPosition = Vector3.Lerp(this.LinePoints[0].LocalPosition, this.LinePoints[this.LinePoints.Count - 1].LocalPosition, 0.5f);
			if (this.groundWatch != null)
			{
				this.groundWatch.groundPosition = groundPosition;
			}
		}
	}

	// Token: 0x06002E61 RID: 11873 RVA: 0x00127A58 File Offset: 0x00125C58
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.sprayLine != null)
		{
			if (info.msg.sprayLine.linePoints != null)
			{
				this.LinePoints.Clear();
				this.CopyPoints(info.msg.sprayLine.linePoints, this.LinePoints);
			}
			this.colour = new Color(info.msg.sprayLine.colour.x, info.msg.sprayLine.colour.y, info.msg.sprayLine.colour.z);
			this.width = info.msg.sprayLine.width;
			this.editingPlayer.uid = info.msg.sprayLine.editingPlayer;
			this.UpdateGroundWatch();
		}
	}

	// Token: 0x06002E62 RID: 11874 RVA: 0x00127B38 File Offset: 0x00125D38
	public void CopyPoints(List<global::AlignedLineDrawer.LinePoint> from, List<LinePoint> to)
	{
		to.Clear();
		foreach (global::AlignedLineDrawer.LinePoint linePoint in from)
		{
			LinePoint linePoint2 = Facepunch.Pool.Get<LinePoint>();
			linePoint2.localPosition = linePoint.LocalPosition;
			linePoint2.worldNormal = linePoint.WorldNormal;
			to.Add(linePoint2);
		}
	}

	// Token: 0x06002E63 RID: 11875 RVA: 0x00127BAC File Offset: 0x00125DAC
	public void CopyPoints(List<global::AlignedLineDrawer.LinePoint> from, List<Vector3> to)
	{
		to.Clear();
		foreach (global::AlignedLineDrawer.LinePoint linePoint in from)
		{
			to.Add(linePoint.LocalPosition);
			to.Add(linePoint.WorldNormal);
		}
	}

	// Token: 0x06002E64 RID: 11876 RVA: 0x00127C14 File Offset: 0x00125E14
	public void CopyPoints(List<LinePoint> from, List<global::AlignedLineDrawer.LinePoint> to)
	{
		to.Clear();
		foreach (LinePoint linePoint in from)
		{
			to.Add(new global::AlignedLineDrawer.LinePoint
			{
				LocalPosition = linePoint.localPosition,
				WorldNormal = linePoint.worldNormal
			});
		}
	}

	// Token: 0x06002E65 RID: 11877 RVA: 0x00127C8C File Offset: 0x00125E8C
	public static void CopyPoints(List<global::AlignedLineDrawer.LinePoint> from, List<global::AlignedLineDrawer.LinePoint> to)
	{
		to.Clear();
		foreach (global::AlignedLineDrawer.LinePoint item in from)
		{
			to.Add(item);
		}
	}

	// Token: 0x06002E66 RID: 11878 RVA: 0x00127CE0 File Offset: 0x00125EE0
	public override void ResetState()
	{
		base.ResetState();
		this.editingPlayer.Set(null);
	}

	// Token: 0x04001A24 RID: 6692
	public global::AlignedLineDrawer LineDrawer;

	// Token: 0x04001A25 RID: 6693
	public List<global::AlignedLineDrawer.LinePoint> LinePoints = new List<global::AlignedLineDrawer.LinePoint>();

	// Token: 0x04001A26 RID: 6694
	public Color colour = Color.white;

	// Token: 0x04001A27 RID: 6695
	public float width;

	// Token: 0x04001A28 RID: 6696
	public global::EntityRef<global::BasePlayer> editingPlayer;

	// Token: 0x04001A29 RID: 6697
	public global::GroundWatch groundWatch;

	// Token: 0x04001A2A RID: 6698
	public MeshCollider meshCollider;

	// Token: 0x04001A2B RID: 6699
	public const int MaxLinePointLength = 60;

	// Token: 0x04001A2C RID: 6700
	public const float SimplifyTolerance = 0.008f;
}
