using System;
using System.Collections.Generic;
using Facepunch;
using ProtoBuf;
using UnityEngine;

namespace CompanionServer.Handlers
{
	// Token: 0x0200140E RID: 5134
	public class Map : BasePlayerHandler<AppEmpty>
	{
		// Token: 0x1700095C RID: 2396
		// (get) Token: 0x06007590 RID: 30096 RVA: 0x00295E04 File Offset: 0x00294004
		public static byte[] ImageData
		{
			get
			{
				return Map._imageData;
			}
		}

		// Token: 0x1700095D RID: 2397
		// (get) Token: 0x06007591 RID: 30097 RVA: 0x00295E0C File Offset: 0x0029400C
		protected override double TokenCost
		{
			get
			{
				return 5.0;
			}
		}

		// Token: 0x06007592 RID: 30098 RVA: 0x00295E18 File Offset: 0x00294018
		public override void Execute()
		{
			if (Map._imageData == null)
			{
				base.SendError("no_map");
				return;
			}
			AppMap appMap = Pool.Get<AppMap>();
			appMap.width = (uint)Map._width;
			appMap.height = (uint)Map._height;
			appMap.oceanMargin = 500;
			appMap.jpgImage = Map._imageData;
			appMap.background = Map._background;
			appMap.monuments = Pool.Get<List<AppMap.Monument>>();
			if (global::TerrainMeta.Path != null && global::TerrainMeta.Path.Landmarks != null)
			{
				foreach (global::LandmarkInfo landmarkInfo in global::TerrainMeta.Path.Landmarks)
				{
					if (landmarkInfo.shouldDisplayOnMap)
					{
						Vector2 vector = Util.WorldToMap(landmarkInfo.transform.position);
						AppMap.Monument monument = Pool.Get<AppMap.Monument>();
						monument.token = (landmarkInfo.displayPhrase.IsValid() ? landmarkInfo.displayPhrase.token : landmarkInfo.transform.root.name);
						monument.x = vector.x;
						monument.y = vector.y;
						appMap.monuments.Add(monument);
					}
				}
			}
			AppResponse appResponse = Pool.Get<AppResponse>();
			appResponse.map = appMap;
			base.Send(appResponse);
		}

		// Token: 0x06007593 RID: 30099 RVA: 0x00295F78 File Offset: 0x00294178
		public static void PopulateCache()
		{
			Map.RenderToCache();
		}

		// Token: 0x06007594 RID: 30100 RVA: 0x00295F80 File Offset: 0x00294180
		private static void RenderToCache()
		{
			Map._imageData = null;
			Map._width = 0;
			Map._height = 0;
			try
			{
				Color color;
				Map._imageData = global::MapImageRenderer.Render(out Map._width, out Map._height, out color, 0.5f, true, false, 500);
				Map._background = "#" + ColorUtility.ToHtmlStringRGB(color);
			}
			catch (Exception arg)
			{
				Debug.LogError(string.Format("Exception thrown when rendering map for the app: {0}", arg));
			}
			if (Map._imageData == null)
			{
				Debug.LogError("Map image is null! App users will not be able to see the map.");
			}
		}

		// Token: 0x04006EC5 RID: 28357
		private static int _width;

		// Token: 0x04006EC6 RID: 28358
		private static int _height;

		// Token: 0x04006EC7 RID: 28359
		private static byte[] _imageData;

		// Token: 0x04006EC8 RID: 28360
		private static string _background;
	}
}
