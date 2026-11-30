#if GESTURE_MANAGER
using System.Linq;

using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

using BlackStartX.GestureManager;

/*
 * Macchiato Utility
 * Contact : crestudioplus@gmail.com // Twitter : https://twitter.com/VRC_Macchiato
 */

namespace Macchiato.Utility {

	public class GestureManagerUtility : EditorWindow {

		const string GestureManagerMenuPath = "Tools/Gesture Manager Emulator";

		[MenuItem("Tools/Macchiato/Utility/Gesture Manager/Enter Play Mode", priority = 1000)]
		static void EnterGestureManagerPlayMode() {
			if (EditorApplication.isPlayingOrWillChangePlaymode) return;
			GestureManager TargetGestureManager = GetGestureManager();
			if (!TargetGestureManager) {
				EditorApplication.ExecuteMenuItem(GestureManagerMenuPath);
				TargetGestureManager = GetGestureManager();
			}
			if (!TargetGestureManager) return;
			Selection.activeGameObject = TargetGestureManager.gameObject;
			EditorApplication.EnterPlaymode();
		}

		static GestureManager GetGestureManager() {
			return EditorSceneManager.GetActiveScene().GetRootGameObjects()
				.SelectMany(Item => Item.GetComponentsInChildren<GestureManager>(true))
				.OrderByDescending(Item => Item.isActiveAndEnabled)
				.FirstOrDefault();
		}
	}
}
#endif