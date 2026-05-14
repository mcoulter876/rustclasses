using System;
using UnityEngine;

// Token: 0x02001250 RID: 4688
public class ExecComponent : MonoBehaviour
{
	// Token: 0x06006E5A RID: 28250 RVA: 0x00274458 File Offset: 0x00272658
	public void Run()
	{
		ConsoleSystem.Run(ConsoleSystem.Option.Client, this.ExecToRun, Array.Empty<object>());
	}

	// Token: 0x040067C1 RID: 26561
	public string ExecToRun = string.Empty;
}
