using System;
using UnityEngine;

// Token: 0x020003B4 RID: 948
public class StringFirecracker : global::TimedExplosive
{
	// Token: 0x060035D8 RID: 13784 RVA: 0x00155720 File Offset: 0x00153920
	public override void InitShared()
	{
		base.InitShared();
		if (base.isServer)
		{
			foreach (Rigidbody rigidbody in this.clientParts)
			{
				if (rigidbody != null)
				{
					rigidbody.isKinematic = true;
				}
			}
		}
	}

	// Token: 0x060035D9 RID: 13785 RVA: 0x00155764 File Offset: 0x00153964
	public void CreatePinJoint()
	{
		if (this.serverClientJoint != null)
		{
			return;
		}
		this.serverClientJoint = base.gameObject.AddComponent<SpringJoint>();
		this.serverClientJoint.connectedBody = this.clientMiddleBody;
		this.serverClientJoint.autoConfigureConnectedAnchor = false;
		this.serverClientJoint.anchor = Vector3.zero;
		this.serverClientJoint.connectedAnchor = Vector3.zero;
		this.serverClientJoint.minDistance = 0f;
		this.serverClientJoint.maxDistance = 1f;
		this.serverClientJoint.damper = 1000f;
		this.serverClientJoint.spring = 5000f;
		this.serverClientJoint.enableCollision = false;
		this.serverClientJoint.enablePreprocessing = false;
	}

	// Token: 0x04002100 RID: 8448
	public Rigidbody serverRigidBody;

	// Token: 0x04002101 RID: 8449
	public Rigidbody clientMiddleBody;

	// Token: 0x04002102 RID: 8450
	public Rigidbody[] clientParts;

	// Token: 0x04002103 RID: 8451
	public SpringJoint serverClientJoint;

	// Token: 0x04002104 RID: 8452
	public Transform clientFirecrackerTransform;
}
