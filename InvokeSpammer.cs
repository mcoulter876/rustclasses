using System;
using System.Threading;
using UnityEngine;

// Token: 0x020006C3 RID: 1731
public class InvokeSpammer : MonoBehaviour
{
	// Token: 0x060042A2 RID: 17058 RVA: 0x001913E4 File Offset: 0x0018F5E4
	private void Start()
	{
		SingletonComponent<InvokeHandler>.Instance.InvokeRepeating(new Action(this.TestInvoke), this.RepeatTime, this.RepeatTime);
	}

	// Token: 0x060042A3 RID: 17059 RVA: 0x00191408 File Offset: 0x0018F608
	private void TestInvoke()
	{
		Thread.Sleep(this.InvokeMilliseconds);
	}

	// Token: 0x04002F94 RID: 12180
	public int InvokeMilliseconds = 1;

	// Token: 0x04002F95 RID: 12181
	public float RepeatTime = 0.6f;
}
