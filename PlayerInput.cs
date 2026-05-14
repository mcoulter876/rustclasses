using System;
using Rust;

// Token: 0x020008EB RID: 2283
public class PlayerInput : global::EntityComponent<global::BasePlayer>
{
	// Token: 0x06004C92 RID: 19602 RVA: 0x001BDB20 File Offset: 0x001BBD20
	protected void OnDisable()
	{
		if (Application.isQuitting)
		{
			return;
		}
		this.state.Clear();
	}

	// Token: 0x04003956 RID: 14678
	public global::InputState state = new global::InputState();

	// Token: 0x04003957 RID: 14679
	[NonSerialized]
	public bool hadInputBuffer = true;
}
