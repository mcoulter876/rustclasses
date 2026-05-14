using System;
using Facepunch;
using ProtoBuf;
using UnityEngine;

// Token: 0x0200083D RID: 2109
public class DeepSeaPortal : global::BaseEntity
{
	// Token: 0x0600490C RID: 18700 RVA: 0x001AC4D4 File Offset: 0x001AA6D4
	public override void InitShared()
	{
		base.InitShared();
		if (base.isServer)
		{
			global::DeepSeaManager.ServerPortals.Add(this);
		}
	}

	// Token: 0x0600490D RID: 18701 RVA: 0x001AC4F0 File Offset: 0x001AA6F0
	public override void DestroyShared()
	{
		base.DestroyShared();
		if (base.isServer)
		{
			global::DeepSeaManager.ServerPortals.Remove(this);
		}
		if (this.PortalMode == global::DeepSeaPortal.PortalModeEnum.Entrance)
		{
			global::DeepSeaManager.PortalEntranceBounds = default(OBB);
			global::DeepSeaManager.PortalEntranceTransform = null;
			return;
		}
		global::DeepSeaManager.PortalExitBounds = default(OBB);
		global::DeepSeaManager.PortalExitTransform = null;
	}

	// Token: 0x0600490E RID: 18702 RVA: 0x001AC544 File Offset: 0x001AA744
	private void InitBounds()
	{
		if (this.PortalMode == global::DeepSeaPortal.PortalModeEnum.Entrance)
		{
			global::DeepSeaManager.PortalEntranceBounds = this.WorldSpaceBounds();
			global::DeepSeaManager.PortalEntranceTransform = base.transform;
			return;
		}
		if (this.PortalMode == global::DeepSeaPortal.PortalModeEnum.Exit)
		{
			global::DeepSeaManager.PortalExitBounds = this.WorldSpaceBounds();
			global::DeepSeaManager.PortalExitTransform = base.transform;
		}
	}

	// Token: 0x0600490F RID: 18703 RVA: 0x001AC590 File Offset: 0x001AA790
	public override void ServerInit()
	{
		base.ServerInit();
		this.InitBounds();
	}

	// Token: 0x06004910 RID: 18704 RVA: 0x001AC5A0 File Offset: 0x001AA7A0
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.deepSeaPortal = Pool.Get<ProtoBuf.DeepSeaPortal>();
		info.msg.deepSeaPortal.triggerSize = base.transform.localScale;
		info.msg.deepSeaPortal.portalMode = (int)this.PortalMode;
	}

	// Token: 0x06004911 RID: 18705 RVA: 0x001AC5F8 File Offset: 0x001AA7F8
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.deepSeaPortal != null)
		{
			base.transform.localScale = info.msg.deepSeaPortal.triggerSize;
			this.PortalMode = (global::DeepSeaPortal.PortalModeEnum)info.msg.deepSeaPortal.portalMode;
			this.InitBounds();
		}
	}

	// Token: 0x04003544 RID: 13636
	public MeshRenderer DebugRenderer;

	// Token: 0x04003545 RID: 13637
	public global::GameObjectRef BuoyPrefab;

	// Token: 0x04003546 RID: 13638
	public global::DeepSeaPortal.PortalModeEnum PortalMode;

	// Token: 0x0200083E RID: 2110
	public enum PortalModeEnum
	{
		// Token: 0x04003548 RID: 13640
		None,
		// Token: 0x04003549 RID: 13641
		Entrance,
		// Token: 0x0400354A RID: 13642
		Exit
	}
}
