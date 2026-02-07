using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RedirectionLinks : MonoBehaviour
{
    [Header("Redirection URLs")]
    public string TermsOfService_URL = "";
    public string PrivacyPolicy_URL = "";
    public string CustomerSupport_URL = "";
    public string FAQ_URL = "";

    // Redirect to Terms of Service
    public void OpenTermsOfService()
    {
        if (!string.IsNullOrEmpty(TermsOfService_URL))
            Application.OpenURL(TermsOfService_URL);
        else
            Debug.LogError("TermsOfService URL Not Found!!");
    }

    // Redirect to Privacy Policy
    public void OpenPrivacyPolicy()
    {
        if (!string.IsNullOrEmpty(PrivacyPolicy_URL))
            Application.OpenURL(PrivacyPolicy_URL);
        else
            Debug.LogError("PrivacyPolicy URL Not Found!!");
    }

    // Redirect to Customer Support
    public void OpenCustomerSupport()
    {
        if (!string.IsNullOrEmpty(CustomerSupport_URL))
            Application.OpenURL(CustomerSupport_URL);
        else
            Debug.LogError("CustomerSupport URL Not Found!!");
    }

    // Redirect to FAQ
    public void OpenFAQ()
    {
        if (!string.IsNullOrEmpty(FAQ_URL))
            Application.OpenURL(FAQ_URL);
        else
            Debug.LogError("FAQ URL Not Found!!");
    }
}
