using GoogleMobileAds.Ump.Api;
using UnityEngine;

// Согласие пользователя (UMP). Реклама запрашивается только после него.
public class Consent : MonoBehaviour
{
    [SerializeField] Ads ads;

    void Start()   // при каждом запуске, до любого запроса рекламы
    {
        ConsentInformation.Update(new ConsentRequestParameters(), (FormError updateError) =>
        {
            if (updateError != null) { Debug.LogWarning(updateError.Message); return; }   // в этот запуск без рекламы
            ConsentForm.LoadAndShowConsentFormIfRequired((FormError formError) => TryStartAds());
        });
    }

    void TryStartAds()
    {
        if (ConsentInformation.CanRequestAds() && ads != null) ads.Init();
    }
}