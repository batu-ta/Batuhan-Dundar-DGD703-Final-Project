using TMPro;
using UnityEngine;

[RequireComponent(typeof(TMP_Text))]
public class LocalizedText : MonoBehaviour
{
    [SerializeField] string english;
    [SerializeField] string turkish;

    TMP_Text label;

    void Awake()
    {
        label = GetComponent<TMP_Text>();
    }

    void OnEnable()
    {
        Language.Changed += Apply;
        Apply();
    }

    void OnDisable()
    {
        Language.Changed -= Apply;
    }

    void Apply()
    {
        label.text = Language.Current == Language.Turkish ? turkish : english;
    }
}
