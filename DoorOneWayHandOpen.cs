using System;

// Token: 0x020007E6 RID: 2022
public class DoorOneWayHandOpen : global::Door
{
	// Token: 0x060047B8 RID: 18360 RVA: 0x001A7ABC File Offset: 0x001A5CBC
	protected override void OnPlayerOpenedDoor(global::BasePlayer p)
	{
		base.OnPlayerOpenedDoor(p);
		if (this.AutoCloseTime > 0f)
		{
			base.Invoke(new Action(base.CloseRequest), this.AutoCloseTime);
		}
	}

	// Token: 0x04003441 RID: 13377
	public float AutoCloseTime = 5f;
}
