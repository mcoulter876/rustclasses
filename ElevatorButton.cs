using System;
using UnityEngine;

// Token: 0x02000355 RID: 853
public class ElevatorButton : MonoBehaviour, IClientComponent
{
	// Token: 0x04001F3B RID: 7995
	public global::ElevatorButton.ElevatorOption AvailableActions;

	// Token: 0x04001F3C RID: 7996
	public Collider AttachedCollider;

	// Token: 0x02000356 RID: 854
	[Flags]
	public enum ElevatorOption
	{
		// Token: 0x04001F3E RID: 7998
		GoUp = 1,
		// Token: 0x04001F3F RID: 7999
		GoUpExpress = 2,
		// Token: 0x04001F40 RID: 8000
		GoDown = 4,
		// Token: 0x04001F41 RID: 8001
		GoDownExpress = 8
	}
}
