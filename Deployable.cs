using System;
using UnityEngine;

// Token: 0x02000A7B RID: 2683
public class Deployable : global::PrefabAttribute
{
	// Token: 0x0600543F RID: 21567 RVA: 0x001E1FA8 File Offset: 0x001E01A8
	protected override void AttributeSetup(GameObject rootObj, string name, bool serverside, bool clientside, bool bundling)
	{
		base.AttributeSetup(rootObj, name, serverside, clientside, bundling);
		this.bounds = rootObj.GetComponent<global::BaseEntity>().bounds;
	}

	// Token: 0x06005440 RID: 21568 RVA: 0x001E1FC8 File Offset: 0x001E01C8
	protected override Type GetIndexedType()
	{
		return typeof(global::Deployable);
	}

	// Token: 0x06005441 RID: 21569 RVA: 0x001E1FD4 File Offset: 0x001E01D4
	public bool IsGuideTarget(Transform t)
	{
		if (this.guideTargets != null)
		{
			Transform[] array = this.guideTargets;
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] == t)
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x0400420D RID: 16909
	public global::GameObjectRef guidePrefab;

	// Token: 0x0400420E RID: 16910
	public Mesh guideMesh;

	// Token: 0x0400420F RID: 16911
	public Vector3 guideMeshScale = Vector3.one;

	// Token: 0x04004210 RID: 16912
	public bool overrideRotation;

	// Token: 0x04004211 RID: 16913
	public Vector3 guideMeshOrientation = Vector3.zero;

	// Token: 0x04004212 RID: 16914
	public Vector3 guideMeshPositionOffset = Vector3.zero;

	// Token: 0x04004213 RID: 16915
	[Tooltip("Moves the deploy guide towards the camera by 0.05 units, to avoid clipping. Sometimes you want that off to avoid that little offset in betweenthe deploy guide position and the actual position the deployable is going to spawn at.")]
	public bool moveGuideTowardsCamera = true;

	// Token: 0x04004214 RID: 16916
	public bool guideLights = true;

	// Token: 0x04004215 RID: 16917
	public bool wantsInstanceData;

	// Token: 0x04004216 RID: 16918
	public bool copyInventoryFromItem;

	// Token: 0x04004217 RID: 16919
	public bool setSocketParent;

	// Token: 0x04004218 RID: 16920
	public bool toSlot;

	// Token: 0x04004219 RID: 16921
	public global::BaseEntity.Slot slot;

	// Token: 0x0400421A RID: 16922
	public global::GameObjectRef placeEffect;

	// Token: 0x0400421B RID: 16923
	[Tooltip("Only required if the guideMesh is in a significantly different position or there are multiple meshes")]
	public Transform[] guideTargets;

	// Token: 0x0400421C RID: 16924
	[NonSerialized]
	public Bounds bounds;
}
