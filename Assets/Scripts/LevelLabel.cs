using TMPro;
using UnityEngine;

[RequireComponent(typeof(TMP_Text))]
public class LevelLabel : MonoBehaviour
{
    [SerializeField] string english = "Level {0}";
    [SerializeField] string turkish = "Bölüm {0}";
    [SerializeField] bool followSavedLevel;

    TMP_Text label;
    int number = 1;

    void Awake()
    {
        label = GetComponent<TMP_Text>();
    }

    void OnEnable()
    {
        Language.Changed += Apply;

        if (followSavedLevel)
        {
            number = Progress.Level + 1;
        }

        Apply();
    }

    void OnDisable()
    {
        Language.Changed -= Apply;
    }

    public void Show(int levelNumber)
    {
        number = levelNumber;
        Apply();
    }

    void Apply()
    {
        label.text = string.Format(Language.Current == Language.Turkish ? turkish : english, number);
    }
}
