using System;
using UnityEngine;

// Token: 0x02000924 RID: 2340
public class Ballista : global::BaseSiegeWeapon
{
	// Token: 0x06004D6B RID: 19819 RVA: 0x001C1B0C File Offset: 0x001BFD0C
	protected override void OnChildAdded(global::BaseEntity child)
	{
		base.OnChildAdded(child);
		if (child.prefabID == this.ballistaGunPrefab.GetEntity().prefabID)
		{
			global::BallistaGun ballistaGun = (global::BallistaGun)child;
			this.ballistaGunRef.Set(ballistaGun);
			ballistaGun.ballistaOwner = this;
		}
	}

	// Token: 0x06004D6C RID: 19820 RVA: 0x001C1B54 File Offset: 0x001BFD54
	private global::BallistaGun GetBallistaGun()
	{
		global::BallistaGun ballistaGun = this.ballistaGunRef.Get(base.isServer);
		if (ballistaGun.IsValid())
		{
			return ballistaGun;
		}
		return null;
	}

	// Token: 0x06004D6D RID: 19821 RVA: 0x001C1B80 File Offset: 0x001BFD80
	protected override bool CanPullNow(global::BasePlayer puller)
	{
		return base.CanPullNow(puller) && !this.IsGunMounted();
	}

	// Token: 0x06004D6E RID: 19822 RVA: 0x001C1B98 File Offset: 0x001BFD98
	protected override bool CanPushNow(global::BasePlayer pusher)
	{
		return base.CanPushNow(pusher) && !this.IsGunMounted();
	}

	// Token: 0x06004D6F RID: 19823 RVA: 0x001C1BB0 File Offset: 0x001BFDB0
	public bool IsGunMounted()
	{
		global::BallistaGun ballistaGun = this.GetBallistaGun();
		return ballistaGun != null && ballistaGun.IsMounted();
	}

	// Token: 0x06004D70 RID: 19824 RVA: 0x001C1BD8 File Offset: 0x001BFDD8
	protected override void CreateEngineController()
	{
	}

	// Token: 0x170005E4 RID: 1508
	// (get) Token: 0x06004D71 RID: 19825 RVA: 0x001C1BDC File Offset: 0x001BFDDC
	public override float DriveWheelVelocity { get; }

	// Token: 0x06004D72 RID: 19826 RVA: 0x001C1BE4 File Offset: 0x001BFDE4
	private void RotateDismountPositions()
	{
		if (this.ballistaGunRef.Get(base.isServer) != null)
		{
			this.dismountPositionsParent.rotation = this.ballistaGunRef.Get(base.isServer).transform.rotation;
		}
	}

	// Token: 0x06004D73 RID: 19827 RVA: 0x001C1C30 File Offset: 0x001BFE30
	public override void ServerInit()
	{
		base.ServerInit();
		this.mountPose = global::PlayerModel.MountPoses.StandDrive;
		base.DisablePhysics();
		base.Invoke(new Action(base.EnablePhysics), 1f);
	}

	// Token: 0x06004D74 RID: 19828 RVA: 0x001C1C60 File Offset: 0x001BFE60
	public override global::BasePlayer GetMounted()
	{
		return base.GetDriver();
	}

	// Token: 0x06004D75 RID: 19829 RVA: 0x001C1C68 File Offset: 0x001BFE68
	public override void OnTowAttach()
	{
		base.OnTowAttach();
		this.DismountAllPlayers();
	}

	// Token: 0x06004D76 RID: 19830 RVA: 0x001C1C78 File Offset: 0x001BFE78
	public void OnFired()
	{
		if (this.fireEffectPrefab != null && this.fireEffectPrefab.isValid)
		{
			global::Effect.server.Run(this.fireEffectPrefab.resourcePath, this, 0U, Vector3.zero, Vector3.up, null, true, null, 0, global::Effect.Type.Generic);
		}
	}

	// Token: 0x06004D77 RID: 19831 RVA: 0x001C1CBC File Offset: 0x001BFEBC
	public override void VehicleFixedUpdate()
	{
		base.VehicleFixedUpdate();
		if (base.GetWorldVelocity().magnitude > 5f || base.IsFlipping())
		{
			this.DismountAllPlayers();
		}
		this.RotateDismountPositions();
	}

	// Token: 0x06004D78 RID: 19832 RVA: 0x001C1CF8 File Offset: 0x001BFEF8
	protected override void DoPushAction(global::BasePlayer player)
	{
		if (this.rigidBody == null)
		{
			return;
		}
		Vector3 normalized = Vector3.ProjectOnPlane(base.transform.position - player.eyes.position, base.transform.up).normalized;
		float d = this.rigidBody.mass * 2.4f;
		this.rigidBody.AddForce(normalized * d, ForceMode.Impulse);
	}

	// Token: 0x06004D79 RID: 19833 RVA: 0x001C1D70 File Offset: 0x001BFF70
	public override void OnEngineStartFailed()
	{
	}

	// Token: 0x06004D7A RID: 19834 RVA: 0x001C1D74 File Offset: 0x001BFF74
	public override bool MeetsEngineRequirements()
	{
		return false;
	}

	// Token: 0x06004D7B RID: 19835 RVA: 0x001C1D78 File Offset: 0x001BFF78
	public override void LightToggle(global::BasePlayer player)
	{
	}

	// Token: 0x04003AA9 RID: 15017
	[Header("Ballista")]
	public global::GameObjectRef ballistaGunPrefab;

	// Token: 0x04003AAA RID: 15018
	public global::EntityRef<global::BallistaGun> ballistaGunRef;

	// Token: 0x04003AAB RID: 15019
	public Transform dismountPositionsParent;

	// Token: 0x04003AAC RID: 15020
	[SerializeField]
	[Header("Effects")]
	private global::GameObjectRef fireEffectPrefab;
}
