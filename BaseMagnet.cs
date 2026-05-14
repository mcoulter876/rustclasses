using System;
using UnityEngine;

// Token: 0x0200099E RID: 2462
public class BaseMagnet : MonoBehaviour
{
	// Token: 0x06005001 RID: 20481 RVA: 0x001CEE6C File Offset: 0x001CD06C
	public bool HasConnectedObject()
	{
		return this.fixedJoint.connectedBody != null && this.isMagnetOn;
	}

	// Token: 0x06005002 RID: 20482 RVA: 0x001CEE8C File Offset: 0x001CD08C
	public OBB GetConnectedOBB(float scale = 1f)
	{
		if (this.fixedJoint.connectedBody == null)
		{
			Debug.LogError("BaseMagnet returning fake OBB because no connected body!");
			return new OBB(Vector3.zero, Vector3.one, Quaternion.identity);
		}
		global::BaseEntity component = this.fixedJoint.connectedBody.gameObject.GetComponent<global::BaseEntity>();
		Bounds bounds = component.bounds;
		bounds.extents *= scale;
		return new OBB(component.transform.position, component.transform.rotation, bounds);
	}

	// Token: 0x06005003 RID: 20483 RVA: 0x001CEF18 File Offset: 0x001CD118
	public void SetCollisionsEnabled(GameObject other, bool wants)
	{
		Collider[] componentsInChildren = other.GetComponentsInChildren<Collider>();
		Collider[] componentsInChildren2 = this.colliderSource.GetComponentsInChildren<Collider>();
		foreach (Collider collider in componentsInChildren)
		{
			foreach (Collider collider2 in componentsInChildren2)
			{
				Physics.IgnoreCollision(collider, collider2, !wants);
			}
		}
	}

	// Token: 0x06005004 RID: 20484 RVA: 0x001CEF74 File Offset: 0x001CD174
	public virtual void SetMagnetEnabled(bool wantsOn, global::BasePlayer forPlayer)
	{
		if (this.isMagnetOn == wantsOn)
		{
			return;
		}
		this.associatedPlayer = forPlayer;
		this.isMagnetOn = wantsOn;
		if (this.isMagnetOn)
		{
			this.OnMagnetEnabled();
		}
		else
		{
			this.OnMagnetDisabled();
		}
		if (this.entityOwner != null)
		{
			this.entityOwner.SetFlag(this.magnetFlag, this.isMagnetOn, false, true);
		}
	}

	// Token: 0x06005005 RID: 20485 RVA: 0x001CEFD8 File Offset: 0x001CD1D8
	public virtual void OnMagnetEnabled()
	{
	}

	// Token: 0x06005006 RID: 20486 RVA: 0x001CEFDC File Offset: 0x001CD1DC
	public virtual void OnMagnetDisabled()
	{
		if (this.fixedJoint.connectedBody)
		{
			this.SetCollisionsEnabled(this.fixedJoint.connectedBody.gameObject, true);
			Rigidbody connectedBody = this.fixedJoint.connectedBody;
			this.fixedJoint.connectedBody = null;
			connectedBody.WakeUp();
		}
	}

	// Token: 0x06005007 RID: 20487 RVA: 0x001CF030 File Offset: 0x001CD230
	public bool IsMagnetOn()
	{
		return this.isMagnetOn;
	}

	// Token: 0x06005008 RID: 20488 RVA: 0x001CF038 File Offset: 0x001CD238
	public void MagnetThink(float delta)
	{
		if (!this.isMagnetOn)
		{
			return;
		}
		Vector3 position = this.magnetTrigger.transform.position;
		if (this.magnetTrigger.entityContents != null)
		{
			foreach (global::BaseEntity baseEntity in this.magnetTrigger.entityContents)
			{
				if (!(baseEntity == null) && baseEntity.syncPosition)
				{
					Rigidbody component = baseEntity.GetComponent<Rigidbody>();
					if (!(component == null) && !component.isKinematic && !baseEntity.isClient)
					{
						OBB obb = new OBB(baseEntity.transform.position, baseEntity.transform.rotation, baseEntity.bounds);
						if (obb.Contains(this.attachDepthPoint.position))
						{
							global::MagnetLiftable component2 = baseEntity.GetComponent<global::MagnetLiftable>();
							if (component2 != null)
							{
								if (component2.requireObjectOff && baseEntity.IsOn())
								{
									continue;
								}
								component2.SetMagnetized(true, this, this.associatedPlayer);
								if (this.fixedJoint.connectedBody == null)
								{
									global::Effect.server.Run(this.attachEffect.resourcePath, this.attachDepthPoint.position, -this.attachDepthPoint.up, null, false, null, 0, global::Effect.Type.Generic);
									this.fixedJoint.connectedBody = component;
									this.SetCollisionsEnabled(component.gameObject, false);
									continue;
								}
							}
						}
						if (this.fixedJoint.connectedBody == null)
						{
							Vector3 position2 = baseEntity.transform.position;
							float b = Vector3.Distance(position2, position);
							Vector3 a = Vector3Ex.Direction(position, position2);
							float d = 1f / Mathf.Max(1f, b);
							component.AddForce(a * this.magnetForce * d, ForceMode.Acceleration);
						}
					}
				}
			}
		}
	}

	// Token: 0x04003DDE RID: 15838
	public global::BaseEntity entityOwner;

	// Token: 0x04003DDF RID: 15839
	public global::BaseEntity.Flags magnetFlag = global::BaseEntity.Flags.Reserved6;

	// Token: 0x04003DE0 RID: 15840
	public global::TriggerMagnet magnetTrigger;

	// Token: 0x04003DE1 RID: 15841
	public FixedJoint fixedJoint;

	// Token: 0x04003DE2 RID: 15842
	public Rigidbody kinematicAttachmentBody;

	// Token: 0x04003DE3 RID: 15843
	public float magnetForce;

	// Token: 0x04003DE4 RID: 15844
	public Transform attachDepthPoint;

	// Token: 0x04003DE5 RID: 15845
	public global::GameObjectRef attachEffect;

	// Token: 0x04003DE6 RID: 15846
	public bool isMagnetOn;

	// Token: 0x04003DE7 RID: 15847
	public GameObject colliderSource;

	// Token: 0x04003DE8 RID: 15848
	private global::BasePlayer associatedPlayer;
}
