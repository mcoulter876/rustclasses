using System;
using Facepunch;
using ProtoBuf;
using UnityEngine;

// Token: 0x02000CDC RID: 3292
public class HarborCraneStatic : global::HarborCrane
{
	// Token: 0x06005DFD RID: 24061 RVA: 0x00214498 File Offset: 0x00212698
	public override void PostMapEntitySpawn()
	{
		base.PostMapEntitySpawn();
		this.SetArmPos(this.StartingAngle, this.StartingHeight, this.StartingDepth);
	}

	// Token: 0x06005DFE RID: 24062 RVA: 0x002144B8 File Offset: 0x002126B8
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.harborCrane = Pool.Get<ProtoBuf.HarborCrane>();
		info.msg.harborCrane.depth = this.CraneGrab.localPosition.x;
		info.msg.harborCrane.height = this.CraneGrab.localPosition.y;
		info.msg.harborCrane.yaw = this.ArmRoot.localEulerAngles.z;
	}

	// Token: 0x06005DFF RID: 24063 RVA: 0x0021453C File Offset: 0x0021273C
	private void SetArmPos(float angle, float height, float depth)
	{
		this.ArmRoot.localEulerAngles = new Vector3(0f, 0f, angle);
		this.CraneGrab.localPosition = new Vector3(depth, height, 0f);
		this.HangingLadder.rotation = Quaternion.LookRotation(base.transform.right, Vector3.up);
		base.UpdateArmSupports(base.transform.forward);
	}

	// Token: 0x06005E00 RID: 24064 RVA: 0x002145AC File Offset: 0x002127AC
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.harborCrane != null)
		{
			this.SetArmPos(info.msg.harborCrane.yaw, info.msg.harborCrane.height, info.msg.harborCrane.depth);
		}
	}

	// Token: 0x04004CBF RID: 19647
	public float StartingDepth;

	// Token: 0x04004CC0 RID: 19648
	public float StartingHeight;

	// Token: 0x04004CC1 RID: 19649
	public float StartingAngle;

	// Token: 0x04004CC2 RID: 19650
	public Transform HangingLadder;
}
