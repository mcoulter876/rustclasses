using System;
using UnityEngine;

// Token: 0x0200127A RID: 4730
public class RunConsoleCommand : MonoBehaviour
{
	// Token: 0x06006EE3 RID: 28387 RVA: 0x00275AE8 File Offset: 0x00273CE8
	public void ClientRun(string command)
	{
		ConsoleSystem.Run(this.runQuiet ? ConsoleSystem.Option.Client.Quiet() : ConsoleSystem.Option.Client, command, Array.Empty<object>());
	}

	// Token: 0x04006849 RID: 26697
	[SerializeField]
	private bool runQuiet;
}
