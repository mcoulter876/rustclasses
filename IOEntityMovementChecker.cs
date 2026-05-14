using System;
using UnityEngine;

// Token: 0x02000A2E RID: 2606
[RequireComponent(typeof(global::IOEntity))]
public class IOEntityMovementChecker : FacepunchBehaviour
{
	// Token: 0x060052CD RID: 21197 RVA: 0x001DA118 File Offset: 0x001D8318
	protected void Awake()
	{
		this.ioEntity = base.GetComponent<global::IOEntity>();
	}

	// Token: 0x060052CE RID: 21198 RVA: 0x001DA128 File Offset: 0x001D8328
	protected void OnEnable()
	{
		base.InvokeRepeating(new Action(this.CheckPosition), UnityEngine.Random.Range(0f, 0.25f), 0.25f);
	}

	// Token: 0x060052CF RID: 21199 RVA: 0x001DA150 File Offset: 0x001D8350
	protected void OnDisable()
	{
		base.CancelInvoke(new Action(this.CheckPosition));
	}

	// Token: 0x060052D0 RID: 21200 RVA: 0x001DA164 File Offset: 0x001D8364
	private void CheckPosition()
	{
		if (this.ioEntity.isClient)
		{
			return;
		}
		if (Vector3.SqrMagnitude(base.transform.position - this.prevPos) > 0.0025000002f)
		{
			this.prevPos = base.transform.position;
			if (this.ioEntity.HasConnections())
			{
				this.ioEntity.SendChangedToRoot(true);
				this.ioEntity.ClearConnections();
			}
		}
	}

	// Token: 0x040040C7 RID: 16583
	private global::IOEntity ioEntity;

	// Token: 0x040040C8 RID: 16584
	private Vector3 prevPos;

	// Token: 0x040040C9 RID: 16585
	private const float MAX_MOVE = 0.05f;

	// Token: 0x040040CA RID: 16586
	private const float MAX_MOVE_SQR = 0.0025000002f;
}
