using System;
using UnityEngine;

// Token: 0x02001056 RID: 4182
public class ConvarToggleChildren : MonoBehaviour
{
	// Token: 0x06006A9F RID: 27295 RVA: 0x0026A84C File Offset: 0x00268A4C
	protected void Awake()
	{
		this.Command = ConsoleSystem.Index.Client.Find(this.ConvarName);
		if (this.Command == null)
		{
			this.Command = ConsoleSystem.Index.Server.Find(this.ConvarName);
		}
		if (this.Command != null)
		{
			this.SetState(this.Command.String == this.ConvarEnabled);
		}
	}

	// Token: 0x06006AA0 RID: 27296 RVA: 0x0026A8A8 File Offset: 0x00268AA8
	protected void Update()
	{
		if (this.Command != null)
		{
			bool flag = this.Command.String == this.ConvarEnabled;
			if (this.state != flag)
			{
				this.SetState(flag);
			}
		}
	}

	// Token: 0x06006AA1 RID: 27297 RVA: 0x0026A8E4 File Offset: 0x00268AE4
	private void SetState(bool newState)
	{
		foreach (object obj in base.transform)
		{
			((Transform)obj).gameObject.SetActive(newState);
		}
		this.state = newState;
	}

	// Token: 0x04005C65 RID: 23653
	public string ConvarName;

	// Token: 0x04005C66 RID: 23654
	public string ConvarEnabled = "True";

	// Token: 0x04005C67 RID: 23655
	private bool state;

	// Token: 0x04005C68 RID: 23656
	private ConsoleSystem.Command Command;
}
