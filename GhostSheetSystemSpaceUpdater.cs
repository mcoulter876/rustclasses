using System;
using EZhex1991.EZSoftBone;
using UnityEngine;

// Token: 0x02000330 RID: 816
public class GhostSheetSystemSpaceUpdater : MonoBehaviour, IClientComponent
{
	// Token: 0x06003391 RID: 13201 RVA: 0x0014C784 File Offset: 0x0014A984
	public void Awake()
	{
		this.ezSoftBones = base.GetComponents<EZSoftBone>();
		this.player = (base.gameObject.ToBaseEntity(false) as global::BasePlayer);
	}

	// Token: 0x06003392 RID: 13202 RVA: 0x0014C7AC File Offset: 0x0014A9AC
	public void Update()
	{
		if (this.ezSoftBones == null || this.ezSoftBones.Length == 0 || this.player == null)
		{
			return;
		}
		global::BaseMountable mounted = this.player.GetMounted();
		if (mounted != null)
		{
			this.SetSimulateSpace(mounted.transform, false);
			return;
		}
		global::BaseEntity parentEntity = this.player.GetParentEntity();
		if (parentEntity != null)
		{
			this.SetSimulateSpace(parentEntity.transform, true);
			return;
		}
		this.SetSimulateSpace(null, true);
	}

	// Token: 0x06003393 RID: 13203 RVA: 0x0014C828 File Offset: 0x0014AA28
	private void SetSimulateSpace(Transform transform, bool collisionEnabled)
	{
		for (int i = 0; i < this.ezSoftBones.Length; i++)
		{
			EZSoftBone ezsoftBone = this.ezSoftBones[i];
			ezsoftBone.simulateSpace = transform;
			ezsoftBone.collisionEnabled = collisionEnabled;
		}
	}

	// Token: 0x04001E8C RID: 7820
	private EZSoftBone[] ezSoftBones;

	// Token: 0x04001E8D RID: 7821
	private global::BasePlayer player;
}
