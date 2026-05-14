using System;
using UnityEngine;

// Token: 0x02000609 RID: 1545
public class AnimalFootIK : MonoBehaviour
{
	// Token: 0x06004026 RID: 16422 RVA: 0x00184C64 File Offset: 0x00182E64
	public bool GroundSample(Vector3 origin, out RaycastHit hit)
	{
		return Physics.Raycast(origin + Vector3.up * 0.5f, Vector3.down, out hit, 1f, 455155969);
	}

	// Token: 0x06004027 RID: 16423 RVA: 0x00184C98 File Offset: 0x00182E98
	public void Start()
	{
	}

	// Token: 0x06004028 RID: 16424 RVA: 0x00184C9C File Offset: 0x00182E9C
	public AvatarIKGoal GoalFromIndex(int index)
	{
		if (index == 0)
		{
			return AvatarIKGoal.LeftHand;
		}
		if (index == 1)
		{
			return AvatarIKGoal.RightHand;
		}
		if (index == 2)
		{
			return AvatarIKGoal.LeftFoot;
		}
		if (index == 3)
		{
			return AvatarIKGoal.RightFoot;
		}
		return AvatarIKGoal.LeftHand;
	}

	// Token: 0x06004029 RID: 16425 RVA: 0x00184CB8 File Offset: 0x00182EB8
	private void OnAnimatorIK(int layerIndex)
	{
		Debug.Log("animal ik!");
		for (int i = 0; i < 4; i++)
		{
			Transform transform = this.Feet[i];
			AvatarIKGoal goal = this.GoalFromIndex(i);
			Vector3 up = Vector3.up;
			Vector3 vector = transform.transform.position;
			float value = this.animator.GetIKPositionWeight(goal);
			RaycastHit raycastHit;
			if (this.GroundSample(transform.transform.position - Vector3.down * this.actualFootOffset, out raycastHit))
			{
				Vector3 normal = raycastHit.normal;
				vector = raycastHit.point;
				float value2 = Vector3.Distance(transform.transform.position - Vector3.down * this.actualFootOffset, vector);
				value = 1f - Mathf.InverseLerp(this.minWeightDistance, this.maxWeightDistance, value2);
				this.animator.SetIKPosition(goal, vector + Vector3.up * this.actualFootOffset);
			}
			else
			{
				value = 0f;
			}
			this.animator.SetIKPositionWeight(goal, value);
		}
	}

	// Token: 0x04002C96 RID: 11414
	public Transform[] Feet;

	// Token: 0x04002C97 RID: 11415
	public Animator animator;

	// Token: 0x04002C98 RID: 11416
	public float maxWeightDistance = 0.1f;

	// Token: 0x04002C99 RID: 11417
	public float minWeightDistance = 0.025f;

	// Token: 0x04002C9A RID: 11418
	public float actualFootOffset = 0.01f;
}
