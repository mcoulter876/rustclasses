using System;

// Token: 0x02000996 RID: 2454
public class PlayerHorseInputProvider : global::IHorseInputProvider
{
	// Token: 0x06004FD9 RID: 20441 RVA: 0x001CE9CC File Offset: 0x001CCBCC
	public PlayerHorseInputProvider(global::BasePlayer player)
	{
		this.player = player;
	}

	// Token: 0x06004FDA RID: 20442 RVA: 0x001CE9DC File Offset: 0x001CCBDC
	public float GetMoveInput()
	{
		float result = 0f;
		if (this.player.serverInput.IsDown(global::BUTTON.FORWARD))
		{
			result = 1f;
		}
		else if (this.player.serverInput.IsDown(global::BUTTON.BACKWARD))
		{
			result = -1f;
		}
		return result;
	}

	// Token: 0x06004FDB RID: 20443 RVA: 0x001CEA24 File Offset: 0x001CCC24
	public float GetSteerInput()
	{
		float result = 0f;
		if (this.player.serverInput.IsDown(global::BUTTON.LEFT))
		{
			result = -1f;
		}
		else if (this.player.serverInput.IsDown(global::BUTTON.RIGHT))
		{
			result = 1f;
		}
		return result;
	}

	// Token: 0x04003DAE RID: 15790
	public global::BasePlayer player;
}
