using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using ConVar;
using Facepunch;
using Facepunch.MarchingCubes;
using LZ4;
using Network;
using ProtoBuf;
using Rust;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x0200013F RID: 319
public class BaseSculpture : global::IOEntity, global::IServerFileReceiver, global::IUGCBrowserEntity, global::ISplashable, IDisposable
{
	// Token: 0x060018A6 RID: 6310 RVA: 0x00094D44 File Offset: 0x00092F44
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("BaseSculpture.OnRpcMessage", 0))
		{
			if (rpc == 3180266995U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SV_Add ");
				}
				using (TimeWarning.New("SV_Add", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						long position = msg.read.Position;
						if (!global::BaseEntity.RPC_Server.InputValidation.Test(msg.read.Read<Vector3>()))
						{
							return true;
						}
						msg.read.Read<int>();
						msg.read.Position = position;
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(3180266995U, "SV_Add", this, player, 3f, false))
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
							this.SV_Add(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in SV_Add", true);
					}
				}
				return true;
			}
			if (rpc == 737203553U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SV_Carve ");
				}
				using (TimeWarning.New("SV_Carve", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						long position2 = msg.read.Position;
						if (!global::BaseEntity.RPC_Server.InputValidation.Test(msg.read.Read<Vector3>()))
						{
							return true;
						}
						msg.read.Read<int>();
						msg.read.Position = position2;
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(737203553U, "SV_Carve", this, player, 3f, false))
						{
							return true;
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
							this.SV_Carve(msg3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in SV_Carve", true);
					}
				}
				return true;
			}
			if (rpc == 3650562316U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SV_LoadFromData ");
				}
				using (TimeWarning.New("SV_LoadFromData", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(3650562316U, "SV_LoadFromData", this, player, 1UL))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg4 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.SV_LoadFromData(msg4);
						}
					}
					catch (Exception exception3)
					{
						Debug.LogException(exception3);
						player.Kick("RPC Error in SV_LoadFromData", true);
					}
				}
				return true;
			}
			if (rpc == 4267718869U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SV_LockSculpture ");
				}
				using (TimeWarning.New("SV_LockSculpture", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(4267718869U, "SV_LockSculpture", this, player, 3f, false))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg5 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.SV_LockSculpture(msg5);
						}
					}
					catch (Exception exception4)
					{
						Debug.LogException(exception4);
						player.Kick("RPC Error in SV_LockSculpture", true);
					}
				}
				return true;
			}
			if (rpc == 2374043062U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SV_SetColorIndex ");
				}
				using (TimeWarning.New("SV_SetColorIndex", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(2374043062U, "SV_SetColorIndex", this, player, 3f, false))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg6 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.SV_SetColorIndex(msg6);
						}
					}
					catch (Exception exception5)
					{
						Debug.LogException(exception5);
						player.Kick("RPC Error in SV_SetColorIndex", true);
					}
				}
				return true;
			}
			if (rpc == 2622097655U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SV_Smooth ");
				}
				using (TimeWarning.New("SV_Smooth", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						long position3 = msg.read.Position;
						if (!global::BaseEntity.RPC_Server.InputValidation.Test(msg.read.Read<Vector3>()))
						{
							return true;
						}
						msg.read.Read<int>();
						msg.read.Position = position3;
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(2622097655U, "SV_Smooth", this, player, 3f, false))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg7 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.SV_Smooth(msg7);
						}
					}
					catch (Exception exception6)
					{
						Debug.LogException(exception6);
						player.Kick("RPC Error in SV_Smooth", true);
					}
				}
				return true;
			}
			if (rpc == 1358295833U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SV_UnlockSculpture ");
				}
				using (TimeWarning.New("SV_UnlockSculpture", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(1358295833U, "SV_UnlockSculpture", this, player, 3f, false))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg8 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.SV_UnlockSculpture(msg8);
						}
					}
					catch (Exception exception7)
					{
						Debug.LogException(exception7);
						player.Kick("RPC Error in SV_UnlockSculpture", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x1700014D RID: 333
	// (get) Token: 0x060018A7 RID: 6311 RVA: 0x00095838 File Offset: 0x00093A38
	// (set) Token: 0x060018A8 RID: 6312 RVA: 0x00095840 File Offset: 0x00093A40
	private int CarveRadius
	{
		get
		{
			return this._carveRadius;
		}
		set
		{
			this._carveRadius = math.clamp(value, this._minCarveRadius, this._maxCarveRadius);
		}
	}

	// Token: 0x060018A9 RID: 6313 RVA: 0x0009585C File Offset: 0x00093A5C
	public override void InitShared()
	{
		base.InitShared();
		this._grid = new Facepunch.MarchingCubes.Point3DGrid(this.gridResolution.x, this.gridResolution.y, this.gridResolution.z);
		this._hasMovementBlocker = (this.blockerCollider != null);
		if (this._hasMovementBlocker)
		{
			this._movementBlockerTransform = this.blockerCollider.transform;
			this._cachedMaxY = this.gridResolution.y - 1;
		}
	}

	// Token: 0x060018AA RID: 6314 RVA: 0x000958DC File Offset: 0x00093ADC
	public override void ServerInit()
	{
		base.ServerInit();
		if (this._crc == 4294967295U)
		{
			global::BaseSculpture.FillGrid(this._grid);
		}
		else
		{
			byte[] array = global::FileStorage.server.Get(this._crc, global::FileStorage.Type.sculpt, this.net.ID, 0U);
			if (array == null)
			{
				Debug.LogError("Missing sculpt data on-disk - fill with default");
				global::BaseSculpture.FillGrid(this._grid);
			}
			else
			{
				this.PopulateGridFromEncodedData(array);
			}
		}
		this.MarkServerGridUpdate();
		this._resetSplashedThisFrame = new Action(this.ResetSplashedThisFrame);
		global::SplashableStaticGrid.RegisterSplashable(this);
	}

	// Token: 0x060018AB RID: 6315 RVA: 0x00095964 File Offset: 0x00093B64
	public bool CanUpdateSculpture(global::BasePlayer player)
	{
		return !base.IsLocked() && (player.IsAdmin || player.IsDeveloper || player.CanBuild());
	}

	// Token: 0x060018AC RID: 6316 RVA: 0x00095990 File Offset: 0x00093B90
	public override void OnAttacked(global::HitInfo info)
	{
		if (info.damageTypes.Contains(this.carvingDamageType) && base.isServer)
		{
			info.DidHit = false;
			info.DoHitEffects = false;
			return;
		}
		base.OnAttacked(info);
	}

	// Token: 0x060018AD RID: 6317 RVA: 0x000959C4 File Offset: 0x00093BC4
	private void PopulateGridFromEncodedData(byte[] encoded)
	{
		int count = LZ4Codec.Decode(encoded, 0, encoded.Length, global::BaseSculpture._decompressArr, 0, global::BaseSculpture._decompressArr.Length, false);
		this._grid.CopyFromByteArray(global::BaseSculpture._decompressArr, count);
	}

	// Token: 0x060018AE RID: 6318 RVA: 0x000959FC File Offset: 0x00093BFC
	private static void FillGrid(Facepunch.MarchingCubes.Point3DGrid grid)
	{
		for (int i = 1; i < grid.Width - 1; i++)
		{
			for (int j = 1; j < grid.Height - 1; j++)
			{
				for (int k = 1; k < grid.Depth - 1; k++)
				{
					grid[i, j, k] = true;
				}
			}
		}
	}

	// Token: 0x060018AF RID: 6319 RVA: 0x00095A50 File Offset: 0x00093C50
	private int3 GetInBlockSpace(Vector3 worldSpace)
	{
		return new int3(this.GetInBlockSpaceFloat(worldSpace));
	}

	// Token: 0x060018B0 RID: 6320 RVA: 0x00095A60 File Offset: 0x00093C60
	private float3 GetInBlockSpaceFloat(Vector3 worldSpace)
	{
		Vector3 a = this.clientMeshCollider.transform.InverseTransformPoint(worldSpace);
		Vector3 a2 = new Vector3((float)this.gridResolution.x, (float)this.gridResolution.y, (float)this.gridResolution.z) * 0.5f;
		return a * (1f / this.gridScale) + (a2 + this.gridOffset);
	}

	// Token: 0x060018B1 RID: 6321 RVA: 0x00095ADC File Offset: 0x00093CDC
	private Vector3 GetInWorldSpace(int3 blockSpace)
	{
		Vector3 a = new Vector3((float)this.gridResolution.x, (float)this.gridResolution.y, (float)this.gridResolution.z) * 0.5f;
		Vector3 position = (blockSpace - (a + this.gridOffset)) * this.gridScale;
		return this.clientMeshCollider.transform.TransformPoint(position);
	}

	// Token: 0x060018B2 RID: 6322 RVA: 0x00095B58 File Offset: 0x00093D58
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.baseSculpture = Facepunch.Pool.Get<ProtoBuf.BaseSculpture>();
		info.msg.baseSculpture.crc = this._crc;
		info.msg.baseSculpture.colourSelection = this._currentColorIndex;
	}

	// Token: 0x060018B3 RID: 6323 RVA: 0x00095BA8 File Offset: 0x00093DA8
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.baseSculpture == null)
		{
			return;
		}
		uint crc = this._crc;
		int currentColorIndex = this._currentColorIndex;
		this._crc = info.msg.baseSculpture.crc;
		this._currentColorIndex = info.msg.baseSculpture.colourSelection;
		if (base.isServer && info.fromDisk && crc != this._crc)
		{
			byte[] array = global::FileStorage.server.Get(this._crc, global::FileStorage.Type.sculpt, this.net.ID, 0U);
			if (array == null)
			{
				Debug.LogError("Missing sculpt data on-disk - fill with default");
				global::BaseSculpture.FillGrid(this._grid);
				return;
			}
			this.PopulateGridFromEncodedData(array);
			this.MarkServerGridUpdate();
		}
	}

	// Token: 0x060018B4 RID: 6324 RVA: 0x00095C64 File Offset: 0x00093E64
	private void UpdateMovementBlocker()
	{
		using (TimeWarning.New("UpdateMovementBlocker", 0))
		{
			if (this._hasMovementBlocker)
			{
				int num = this.<UpdateMovementBlocker>g__FindMaxY|46_0();
				if (num <= 0)
				{
					this.blockerCollider.enabled = false;
				}
				else
				{
					float y = (float)num / (float)this.gridResolution.y;
					this._movementBlockerTransform.localScale = this._movementBlockerTransform.localScale.WithY(y);
				}
			}
		}
	}

	// Token: 0x060018B5 RID: 6325 RVA: 0x00095CE8 File Offset: 0x00093EE8
	public override void DestroyShared()
	{
		base.DestroyShared();
		this.Dispose();
	}

	// Token: 0x060018B6 RID: 6326 RVA: 0x00095CF8 File Offset: 0x00093EF8
	public void Dispose()
	{
		this._grid.Dispose();
	}

	// Token: 0x060018B7 RID: 6327 RVA: 0x00095D08 File Offset: 0x00093F08
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	public void SV_SetColorIndex(global::BaseEntity.RPCMessage msg)
	{
		if (!this.CanUpdateSculpture(msg.player))
		{
			return;
		}
		int num = msg.read.Int32();
		if (num < 0 || num >= this.colorSettings.Length)
		{
			return;
		}
		this._currentColorIndex = num;
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x060018B8 RID: 6328 RVA: 0x00095D50 File Offset: 0x00093F50
	[global::BaseEntity.RPC_Server.CallsPerSecond(1UL)]
	[global::BaseEntity.RPC_Server]
	public void SV_LoadFromData(global::BaseEntity.RPCMessage msg)
	{
		if (!msg.player.IsAdmin || !msg.player.IsDeveloper)
		{
			return;
		}
		ArraySegment<byte> arraySegment = msg.read.BytesSegmentWithSize(6291456U, false);
		int count = LZ4Codec.Decode(arraySegment.Array, arraySegment.Offset, arraySegment.Count, global::BaseSculpture._decompressArr, 0, global::BaseSculpture._decompressArr.Length, false);
		this._grid.CopyFromByteArray(global::BaseSculpture._decompressArr, count);
		this.MarkServerGridUpdate();
	}

	// Token: 0x060018B9 RID: 6329 RVA: 0x00095DCC File Offset: 0x00093FCC
	private bool TryGetHeldCarvingAttributeServer(global::BasePlayer player, out global::SculptingToolData attribute)
	{
		attribute = null;
		if (player == null)
		{
			return false;
		}
		global::HeldEntity heldEntity = player.GetHeldEntity();
		if (heldEntity == null)
		{
			return false;
		}
		attribute = global::PrefabAttribute.server.Find<global::SculptingToolData>(heldEntity.prefabID);
		return !(attribute == null);
	}

	// Token: 0x060018BA RID: 6330 RVA: 0x00095E18 File Offset: 0x00094018
	[global::BaseEntity.RPC_Server.InputValidation(new Type[]
	{
		typeof(Vector3),
		typeof(int)
	})]
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	[global::BaseEntity.RPC_Server]
	public void SV_Add(global::BaseEntity.RPCMessage msg)
	{
		if (!this.CanUpdateSculpture(msg.player))
		{
			return;
		}
		Vector3 worldSpacePosition = msg.read.Vector3();
		global::SculptingToolData sculptingToolData;
		if (!this.TryGetHeldCarvingAttributeServer(msg.player, out sculptingToolData))
		{
			return;
		}
		if (!sculptingToolData.AllowCarve)
		{
			return;
		}
		int r = Mathf.Clamp(msg.read.Int32(), sculptingToolData.MinCarvingSize, sculptingToolData.MaxCarvingSize);
		this.AddSphere(worldSpacePosition, r);
	}

	// Token: 0x060018BB RID: 6331 RVA: 0x00095E80 File Offset: 0x00094080
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	[global::BaseEntity.RPC_Server.InputValidation(new Type[]
	{
		typeof(Vector3),
		typeof(int)
	})]
	public void SV_Carve(global::BaseEntity.RPCMessage msg)
	{
		if (!this.CanUpdateSculpture(msg.player))
		{
			return;
		}
		Vector3 worldSpacePosition = msg.read.Vector3();
		global::SculptingToolData sculptingToolData;
		if (!this.TryGetHeldCarvingAttributeServer(msg.player, out sculptingToolData))
		{
			return;
		}
		if (!sculptingToolData.AllowCarve)
		{
			return;
		}
		int r = Mathf.Clamp(msg.read.Int32(), sculptingToolData.MinCarvingSize, sculptingToolData.MaxCarvingSize);
		switch (sculptingToolData.CarvingShape)
		{
		case global::SculptingToolData.CarvingShapeType.Cylinder:
			this.CarveCylinder(worldSpacePosition, msg.player.eyes.HeadForward(), r, 3);
			return;
		case global::SculptingToolData.CarvingShapeType.Sphere:
			this.CarveSphere(worldSpacePosition, r);
			return;
		case global::SculptingToolData.CarvingShapeType.Rectangle:
			return;
		default:
			return;
		}
	}

	// Token: 0x060018BC RID: 6332 RVA: 0x00095F1C File Offset: 0x0009411C
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	[global::BaseEntity.RPC_Server.InputValidation(new Type[]
	{
		typeof(Vector3),
		typeof(int)
	})]
	[global::BaseEntity.RPC_Server]
	public void SV_Smooth(global::BaseEntity.RPCMessage msg)
	{
		if (!this.CanUpdateSculpture(msg.player))
		{
			return;
		}
		Vector3 worldSpacePosition = msg.read.Vector3();
		global::SculptingToolData sculptingToolData;
		if (!this.TryGetHeldCarvingAttributeServer(msg.player, out sculptingToolData))
		{
			return;
		}
		if (!sculptingToolData.AllowSmooth)
		{
			return;
		}
		int r = Mathf.Clamp(msg.read.Int32(), sculptingToolData.MinCarvingSize, sculptingToolData.MaxCarvingSize);
		switch (sculptingToolData.CarvingShape)
		{
		case global::SculptingToolData.CarvingShapeType.Cylinder:
			this.SmoothCylinder(worldSpacePosition, msg.player.eyes.HeadForward(), r, 3);
			return;
		case global::SculptingToolData.CarvingShapeType.Sphere:
			this.SmoothSphere(worldSpacePosition, r);
			return;
		case global::SculptingToolData.CarvingShapeType.Rectangle:
			return;
		default:
			return;
		}
	}

	// Token: 0x060018BD RID: 6333 RVA: 0x00095FB8 File Offset: 0x000941B8
	private void CarveCylinder(Vector3 worldSpacePosition, Vector3 worldSpaceView, int r, int depth)
	{
		Vector3 v = this.clientMeshCollider.transform.InverseTransformDirection(worldSpaceView);
		float3 inBlockSpaceFloat = this.GetInBlockSpaceFloat(worldSpacePosition);
		global::CarveAndBlurCylinderJob carveAndBlurCylinderJob = new global::CarveAndBlurCylinderJob
		{
			Grid = this._grid,
			P0 = inBlockSpaceFloat,
			P1 = inBlockSpaceFloat + v * (float)depth,
			R = (float)r
		};
		ref carveAndBlurCylinderJob.RunByRef<global::CarveAndBlurCylinderJob>();
		this.MarkServerGridUpdate();
	}

	// Token: 0x060018BE RID: 6334 RVA: 0x00096030 File Offset: 0x00094230
	private void SmoothCylinder(Vector3 worldSpacePosition, Vector3 worldSpaceView, int r, int depth)
	{
		Vector3 v = this.clientMeshCollider.transform.InverseTransformDirection(worldSpaceView);
		float3 inBlockSpaceFloat = this.GetInBlockSpaceFloat(worldSpacePosition);
		global::BoxBlurCylinderJob boxBlurCylinderJob = new global::BoxBlurCylinderJob
		{
			Grid = this._grid,
			P0 = inBlockSpaceFloat,
			P1 = inBlockSpaceFloat + v * (float)depth,
			R = (float)r
		};
		ref boxBlurCylinderJob.RunByRef<global::BoxBlurCylinderJob>();
		this.MarkServerGridUpdate();
	}

	// Token: 0x060018BF RID: 6335 RVA: 0x000960A8 File Offset: 0x000942A8
	private void AddSphere(Vector3 worldSpacePosition, int r)
	{
		int3 inBlockSpace = this.GetInBlockSpace(worldSpacePosition);
		AddAndBlurSphereJob addAndBlurSphereJob = new AddAndBlurSphereJob
		{
			Grid = this._grid,
			Origin = inBlockSpace,
			R = r
		};
		ref addAndBlurSphereJob.RunByRef<AddAndBlurSphereJob>();
		this.MarkServerGridUpdate();
	}

	// Token: 0x060018C0 RID: 6336 RVA: 0x000960F4 File Offset: 0x000942F4
	private void CarveSphere(Vector3 worldSpacePosition, int r)
	{
		int3 inBlockSpace = this.GetInBlockSpace(worldSpacePosition);
		CarveAndBlurSphereJob carveAndBlurSphereJob = new CarveAndBlurSphereJob
		{
			Grid = this._grid,
			Origin = inBlockSpace,
			R = r
		};
		ref carveAndBlurSphereJob.RunByRef<CarveAndBlurSphereJob>();
		this.MarkServerGridUpdate();
	}

	// Token: 0x060018C1 RID: 6337 RVA: 0x00096140 File Offset: 0x00094340
	private void SmoothSphere(Vector3 worldSpacePosition, int r)
	{
		int3 inBlockSpace = this.GetInBlockSpace(worldSpacePosition);
		BoxBlurSphereJob boxBlurSphereJob = new BoxBlurSphereJob
		{
			Grid = this._grid,
			Origin = inBlockSpace,
			R = r
		};
		ref boxBlurSphereJob.RunByRef<BoxBlurSphereJob>();
		this.MarkServerGridUpdate();
	}

	// Token: 0x060018C2 RID: 6338 RVA: 0x0009618C File Offset: 0x0009438C
	public bool WantsSplash(global::ItemDefinition splashType, int amount)
	{
		return !base.IsLocked() && splashType != global::WaterTypes.RadioactiveWaterItemDef;
	}

	// Token: 0x060018C3 RID: 6339 RVA: 0x000961A4 File Offset: 0x000943A4
	private void ResetSplashedThisFrame()
	{
		this._splashedThisFrame = false;
	}

	// Token: 0x060018C4 RID: 6340 RVA: 0x000961B0 File Offset: 0x000943B0
	public int DoSplash(global::ItemDefinition splashType, int amount)
	{
		if (this._splashedThisFrame)
		{
			return 0;
		}
		if (amount < 200)
		{
			return amount;
		}
		this._splashedThisFrame = true;
		base.Invoke(this._resetSplashedThisFrame, 0f);
		Debug.Log("Splash");
		if (splashType == global::WaterTypes.WaterItemDef)
		{
			NativeBitArray outputGrid = new NativeBitArray(this._grid.Length, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
			BoxBlur3DJob boxBlur3DJob = new BoxBlur3DJob
			{
				InputGrid = this._grid,
				OutputGrid = outputGrid,
				Width = this._grid.Width,
				WidthHeight = this._grid.Width * this._grid.Height
			};
			ref boxBlur3DJob.RunByRef(this._grid.Length);
			this._grid.CopyFromNativeBitArray(ref outputGrid);
			outputGrid.Dispose();
			this.MarkServerGridUpdate();
		}
		return 200;
	}

	// Token: 0x060018C5 RID: 6341 RVA: 0x0009629C File Offset: 0x0009449C
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	public void SV_LockSculpture(global::BaseEntity.RPCMessage msg)
	{
		if (!msg.player.CanInteract())
		{
			return;
		}
		if (!this.CanUpdateSculpture(msg.player))
		{
			return;
		}
		base.SetFlag(global::BaseEntity.Flags.Locked, true, false, true);
	}

	// Token: 0x060018C6 RID: 6342 RVA: 0x000962C8 File Offset: 0x000944C8
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	public void SV_UnlockSculpture(global::BaseEntity.RPCMessage msg)
	{
		if (!msg.player.CanInteract())
		{
			return;
		}
		if (!this.CanUpdateSculpture(msg.player))
		{
			return;
		}
		base.SetFlag(global::BaseEntity.Flags.Locked, false, false, true);
	}

	// Token: 0x060018C7 RID: 6343 RVA: 0x000962F4 File Offset: 0x000944F4
	private void MarkServerGridUpdate()
	{
		if (!this._gridDirty)
		{
			this._gridDirty = true;
			global::BaseSculpture.ServerUpdateProcessQueue.Add(this);
		}
	}

	// Token: 0x060018C8 RID: 6344 RVA: 0x00096310 File Offset: 0x00094510
	private JobHandle ScheduleRemoveIslandsFromGrid()
	{
		return new CleanFloatingIslandsJob
		{
			Sampler = this._grid
		}.Schedule(default(JobHandle));
	}

	// Token: 0x060018C9 RID: 6345 RVA: 0x00096344 File Offset: 0x00094544
	public static void ProcessGridUpdates()
	{
		if (global::BaseSculpture.ServerUpdateProcessQueue.Count == 0)
		{
			return;
		}
		using (TimeWarning.New("RemoveIslandsFromGrid", 0))
		{
			NativeArray<JobHandle> jobs = new NativeArray<JobHandle>(global::BaseSculpture.ServerUpdateProcessQueue.Count, Allocator.Temp, NativeArrayOptions.ClearMemory);
			for (int i = 0; i < global::BaseSculpture.ServerUpdateProcessQueue.Count; i++)
			{
				global::BaseSculpture baseSculpture = global::BaseSculpture.ServerUpdateProcessQueue[i];
				if (!(baseSculpture == null))
				{
					jobs[i] = baseSculpture.ScheduleRemoveIslandsFromGrid();
				}
			}
			JobHandle.CompleteAll(jobs);
		}
		using (TimeWarning.New("FileUpdates", 0))
		{
			for (int j = 0; j < global::BaseSculpture.ServerUpdateProcessQueue.Count; j++)
			{
				global::BaseSculpture baseSculpture2 = global::BaseSculpture.ServerUpdateProcessQueue[j];
				if (!(baseSculpture2 == null))
				{
					baseSculpture2.ServerGridUpdate();
				}
			}
		}
		global::BaseSculpture.ServerUpdateProcessQueue.Clear();
	}

	// Token: 0x060018CA RID: 6346 RVA: 0x00096440 File Offset: 0x00094640
	private void ServerGridUpdate()
	{
		byte[] array = global::FileStorage.server.Get(this._crc, global::FileStorage.Type.sculpt, this.net.ID, 0U);
		bool flag = array != null;
		if (!flag)
		{
			array = Array.Empty<byte>();
		}
		this._grid.CopyToByteArray(ref array);
		if (flag)
		{
			global::FileStorage.server.Remove(this._crc, global::FileStorage.Type.sculpt, this.net.ID);
		}
		array = LZ4Codec.Encode(array, 0, array.Length);
		this._crc = global::FileStorage.server.Store(array, global::FileStorage.Type.sculpt, this.net.ID, 0U);
		base.InvalidateNetworkCache();
		base.ClientRPC(global::RpcTarget.NetworkGroup("CL_UpdateCrc"), this._crc);
		this.UpdateMovementBlocker();
		this._gridDirty = false;
	}

	// Token: 0x060018CB RID: 6347 RVA: 0x000964F8 File Offset: 0x000946F8
	public override void OnPickedUpPreItemMove(global::Item createdItem, global::BasePlayer player)
	{
		base.OnPickedUpPreItemMove(createdItem, player);
		global::ItemModSculpture itemModSculpture;
		if (this._crc != 4294967295U && createdItem.info.TryGetComponent<global::ItemModSculpture>(out itemModSculpture))
		{
			itemModSculpture.OnSculpturePickUp(this.net.ID, this._crc, createdItem);
		}
	}

	// Token: 0x060018CC RID: 6348 RVA: 0x00096540 File Offset: 0x00094740
	public override void OnDeployed(global::BaseEntity parent, global::BasePlayer deployedBy, global::Item fromItem)
	{
		base.OnDeployed(parent, deployedBy, fromItem);
		if (fromItem.info.HasComponent<global::ItemModSculpture>())
		{
			global::AssociatedSculptureStorage associatedEntity = global::ItemModAssociatedEntity<global::AssociatedSculptureStorage>.GetAssociatedEntity(fromItem, true);
			if (associatedEntity != null)
			{
				this._crc = associatedEntity.Crc;
				global::FileStorage.server.ReassignEntityId(associatedEntity.net.ID, this.net.ID);
				byte[] array = global::FileStorage.server.Get(this._crc, global::FileStorage.Type.sculpt, this.net.ID, 0U);
				if (array == null)
				{
					Debug.LogError("Missing sculpt data on-disk - fill with default");
					global::BaseSculpture.FillGrid(this._grid);
					return;
				}
				this.PopulateGridFromEncodedData(array);
				base.InvalidateNetworkCache();
				base.ClientRPC(global::RpcTarget.NetworkGroup("CL_UpdateCrc"), this._crc);
			}
		}
	}

	// Token: 0x1700014E RID: 334
	// (get) Token: 0x060018CD RID: 6349 RVA: 0x00096600 File Offset: 0x00094800
	public uint[] GetContentCRCs
	{
		get
		{
			return new uint[]
			{
				this._crc
			};
		}
	}

	// Token: 0x060018CE RID: 6350 RVA: 0x00096614 File Offset: 0x00094814
	public void ClearContent()
	{
		global::BaseSculpture.FillGrid(this._grid);
		this.MarkServerGridUpdate();
	}

	// Token: 0x1700014F RID: 335
	// (get) Token: 0x060018CF RID: 6351 RVA: 0x00096628 File Offset: 0x00094828
	public global::UGCType ContentType
	{
		get
		{
			return global::UGCType.Sculpt;
		}
	}

	// Token: 0x17000150 RID: 336
	// (get) Token: 0x060018D0 RID: 6352 RVA: 0x0009662C File Offset: 0x0009482C
	public List<ulong> EditingHistory
	{
		get
		{
			return new List<ulong>
			{
				base.OwnerID
			};
		}
	}

	// Token: 0x17000151 RID: 337
	// (get) Token: 0x060018D1 RID: 6353 RVA: 0x00096640 File Offset: 0x00094840
	public global::BaseNetworkable UgcEntity
	{
		get
		{
			return this;
		}
	}

	// Token: 0x17000152 RID: 338
	// (get) Token: 0x060018D2 RID: 6354 RVA: 0x00096644 File Offset: 0x00094844
	public string ContentString
	{
		get
		{
			return string.Empty;
		}
	}

	// Token: 0x060018D3 RID: 6355 RVA: 0x0009664C File Offset: 0x0009484C
	internal override void DoServerDestroy()
	{
		base.DoServerDestroy();
		global::FileStorage.server.RemoveAllByEntity(this.net.ID);
		global::SplashableStaticGrid.DeregisterSplashable(this);
	}

	// Token: 0x060018D4 RID: 6356 RVA: 0x00096670 File Offset: 0x00094870
	public override void ResetIOState()
	{
		base.ResetIOState();
		base.SetFlag(global::BaseEntity.Flags.On, false, false, true);
	}

	// Token: 0x060018D5 RID: 6357 RVA: 0x00096684 File Offset: 0x00094884
	public override void UpdateFromInput(int inputAmount, int inputSlot)
	{
		base.UpdateFromInput(inputAmount, inputSlot);
		base.SetFlag(global::BaseEntity.Flags.On, this.IsPowered(), false, true);
	}

	// Token: 0x060018D8 RID: 6360 RVA: 0x000966F0 File Offset: 0x000948F0
	[CompilerGenerated]
	private int <UpdateMovementBlocker>g__FindMaxY|46_0()
	{
		for (int i = this._cachedMaxY; i >= 0; i--)
		{
			for (int j = 0; j < this.gridResolution.x; j++)
			{
				for (int k = 0; k < this.gridResolution.z; k++)
				{
					if (this._grid[j, i, k])
					{
						this._cachedMaxY = i;
						return i;
					}
				}
			}
		}
		return -1;
	}

	// Token: 0x040009FF RID: 2559
	[SerializeField]
	[Header("BaseSculpture")]
	private MeshFilter targetMesh;

	// Token: 0x04000A00 RID: 2560
	[SerializeField]
	private MeshCollider clientMeshCollider;

	// Token: 0x04000A01 RID: 2561
	[SerializeField]
	private Renderer clientBlockRenderer;

	// Token: 0x04000A02 RID: 2562
	[SerializeField]
	private Rust.DamageType carvingDamageType;

	// Token: 0x04000A03 RID: 2563
	[SerializeField]
	private Vector3Int gridResolution = new Vector3Int(32, 32, 32);

	// Token: 0x04000A04 RID: 2564
	[SerializeField]
	private Vector3 gridOffset;

	// Token: 0x04000A05 RID: 2565
	[SerializeField]
	private float gridScale;

	// Token: 0x04000A06 RID: 2566
	[SerializeField]
	private global::GameObjectRef blockImpactEffect;

	// Token: 0x04000A07 RID: 2567
	[SerializeField]
	private Collider blockerCollider;

	// Token: 0x04000A08 RID: 2568
	[Header("HitGuide")]
	[SerializeField]
	private GameObject hitGuide;

	// Token: 0x04000A09 RID: 2569
	[SerializeField]
	private GameObject carvingGuide;

	// Token: 0x04000A0A RID: 2570
	[SerializeField]
	private GameObject smoothingGuide;

	// Token: 0x04000A0B RID: 2571
	[SerializeField]
	private float guideLerpSpeed = 5f;

	// Token: 0x04000A0C RID: 2572
	[SerializeField]
	private Vector3 carveColorMultiplier;

	// Token: 0x04000A0D RID: 2573
	[SerializeField]
	private Vector3 smoothColorMultiplier;

	// Token: 0x04000A0E RID: 2574
	[SerializeField]
	[Header("IO")]
	private global::BaseSculpture.ColorSetting[] colorSettings;

	// Token: 0x04000A0F RID: 2575
	[SerializeField]
	private Renderer[] lightRenderers;

	// Token: 0x04000A10 RID: 2576
	[SerializeField]
	private Material noLightMaterial;

	// Token: 0x04000A11 RID: 2577
	[SerializeField]
	private Material lightMaterial;

	// Token: 0x04000A12 RID: 2578
	public const int CarveDepth = 3;

	// Token: 0x04000A13 RID: 2579
	private Facepunch.MarchingCubes.Point3DGrid _grid;

	// Token: 0x04000A14 RID: 2580
	private uint _crc = uint.MaxValue;

	// Token: 0x04000A15 RID: 2581
	private int _currentColorIndex;

	// Token: 0x04000A16 RID: 2582
	private bool _hasMovementBlocker;

	// Token: 0x04000A17 RID: 2583
	private Transform _movementBlockerTransform;

	// Token: 0x04000A18 RID: 2584
	private int _cachedMaxY;

	// Token: 0x04000A19 RID: 2585
	private int _carveRadius;

	// Token: 0x04000A1A RID: 2586
	private int _minCarveRadius;

	// Token: 0x04000A1B RID: 2587
	private int _maxCarveRadius;

	// Token: 0x04000A1C RID: 2588
	private static readonly byte[] _decompressArr = new byte[8192];

	// Token: 0x04000A1D RID: 2589
	[ClientVar(Default = "false")]
	public static bool LogMeshStats = false;

	// Token: 0x04000A1E RID: 2590
	private static readonly ListHashSet<global::BaseSculpture> ServerUpdateProcessQueue = new ListHashSet<global::BaseSculpture>();

	// Token: 0x04000A1F RID: 2591
	private bool _gridDirty;

	// Token: 0x04000A20 RID: 2592
	private Action _resetSplashedThisFrame;

	// Token: 0x04000A21 RID: 2593
	private bool _splashedThisFrame;

	// Token: 0x02000140 RID: 320
	[Serializable]
	public struct ColorSetting
	{
		// Token: 0x04000A22 RID: 2594
		public GameObject toggleObj;

		// Token: 0x04000A23 RID: 2595
		public Translate.Phrase name;

		// Token: 0x04000A24 RID: 2596
		public Translate.Phrase desc;

		// Token: 0x04000A25 RID: 2597
		public Color color;

		// Token: 0x04000A26 RID: 2598
		[ColorUsage(false, true)]
		public Color materialColor;
	}
}
