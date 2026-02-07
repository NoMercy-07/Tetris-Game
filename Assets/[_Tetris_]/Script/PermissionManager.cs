using UnityEngine;
#if UNITY_ANDROID && !UNITY_EDITOR
using UnityEngine.Android;
#endif


public class PermissionManager : MonoBehaviour
{
    public static PermissionManager instance;

    private void Awake()
    {
        instance = this;
    }

    void Start()
    {
        Invoke(nameof(RequestNotificationPermission), 1f);
    }

    void RequestNotificationPermission()
    {
        Debug.Log("Now it's asking permision!!");
#if UNITY_ANDROID && !UNITY_EDITOR
        if (AndroidVersion() >= 33)
        {
            if (!Permission.HasUserAuthorizedPermission("android.permission.POST_NOTIFICATIONS"))
            {
                Permission.RequestUserPermission("android.permission.POST_NOTIFICATIONS");
            }
        }
#endif
    }

#if UNITY_ANDROID && !UNITY_EDITOR
    int AndroidVersion()
    {
        using (var version = new AndroidJavaClass("android.os.Build$VERSION"))
        {  
            return version.GetStatic<int>("SDK_INT");
        }
    }
#endif
    public void Vibrate()
    {
#if UNITY_ANDROID
        if (GameManager.Instance.isVibrationOn)
            Vibration.Vibrate(10);
#elif UNITY_IOS
        // iOS light haptic feedback (vibration-like)
        StartCoroutine(TriggeriOSHaptic());
#else
        Debug.Log("Vibration not supported on this platform.");
#endif
    }

#if UNITY_IOS
    private IEnumerator TriggeriOSHaptic()
    {
        // Requires iPhone with haptics (Taptic Engine)
        Handheld.Vibrate(); // iOS doesn't support advanced haptics via Unity natively
        yield return null;
    }
#endif
}
