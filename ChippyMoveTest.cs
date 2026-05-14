using System;
using UnityEngine;

// Token: 0x020003C1 RID: 961
public class ChippyMoveTest : MonoBehaviour
{
	// Token: 0x060035F0 RID: 13808 RVA: 0x00155A74 File Offset: 0x00153C74
	private void FixedUpdate()
	{
		float num = (Mathf.Abs(this.heading.magnitude) > 0f) ? 1f : 0f;
		this.speed = Mathf.MoveTowards(this.speed, this.maxSpeed * num, Time.fixedDeltaTime * ((num == 0f) ? 2f : 2f));
		Ray ray = new Ray(base.transform.position, new Vector3(this.heading.x, this.heading.y, 0f).normalized);
		if (!Physics.Raycast(ray, this.speed * Time.fixedDeltaTime, 16777216))
		{
			base.transform.position += ray.direction * Time.fixedDeltaTime * this.speed;
			if (Mathf.Abs(this.heading.magnitude) > 0f)
			{
				base.transform.rotation = UnityEngine.QuaternionEx.LookRotationForcedUp(base.transform.forward, new Vector3(this.heading.x, this.heading.y, 0f).normalized);
			}
		}
	}

	// Token: 0x04002161 RID: 8545
	public Vector3 heading = new Vector3(0f, 1f, 0f);

	// Token: 0x04002162 RID: 8546
	public float speed = 0.2f;

	// Token: 0x04002163 RID: 8547
	public float maxSpeed = 1f;
}
