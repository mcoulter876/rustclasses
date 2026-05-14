using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using UnityEngine;

namespace Rust.UI
{
	// Token: 0x02001915 RID: 6421
	public class SteamInventoryNewItem : MonoBehaviour
	{
		// Token: 0x060093D3 RID: 37843 RVA: 0x003494F0 File Offset: 0x003476F0
		public Task Open(IPlayerItem item)
		{
			SteamInventoryNewItem.<Open>d__0 <Open>d__;
			<Open>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<Open>d__.<>4__this = this;
			<Open>d__.item = item;
			<Open>d__.<>1__state = -1;
			<Open>d__.<>t__builder.Start<SteamInventoryNewItem.<Open>d__0>(ref <Open>d__);
			return <Open>d__.<>t__builder.Task;
		}
	}
}
