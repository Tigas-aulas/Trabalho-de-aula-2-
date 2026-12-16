using UnityEngine;
using UnityEngine.InputSystem;

public class QuitVRApplication : MonoBehaviour
{
    public InputActionReference quitAction;

    private void OnEnable()
    {
        if (quitAction == null || quitAction.action == null)
        {
            Debug.LogWarning("Quit Action não configurada.");
            return;
        }

        quitAction.action.Enable();
        quitAction.action.performed += QuitApplication;
    }

    private void OnDisable()
    {
        if (quitAction != null && quitAction.action != null)
        {
            quitAction.action.performed -= QuitApplication;
        }
    }

    private void QuitApplication(InputAction.CallbackContext context)
    {
        Debug.Log("A encerrar a aplicação VR...");

#if UNITY_EDITOR

        UnityEditor.EditorApplication.isPlaying = false;

#elif UNITY_ANDROID

        using (AndroidJavaClass unityPlayer =
            new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
        {
            using (AndroidJavaObject activity =
                unityPlayer.GetStatic<AndroidJavaObject>("currentActivity"))
            {
                activity.Call("runOnUiThread",
                    new AndroidJavaRunnable(() =>
                    {
                        activity.Call("finishAndRemoveTask");
                    }));
            }
        }

#else

        Application.Quit();

#endif
    }
}