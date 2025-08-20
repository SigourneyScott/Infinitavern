using TMPro;
using UnityEngine;

public class Clock : MonoBehaviour
{
    private float time = 0; //stored as number of minutes elapsed since midnight
    [SerializeField] float minPerSec;
    private TextMeshProUGUI timeText;

    void Start()
    {
        timeText = GetComponent<TextMeshProUGUI>();
    }

    void Update()
    {
        time += Time.deltaTime * minPerSec;
        if (time > 1440)
        {
            time -= 1440;
        }

        float hours = Mathf.FloorToInt(time / 60);
        float minutes = Mathf.FloorToInt(time % 60);

        timeText.text = string.Format("{0:00}:{1:00}", hours, minutes);
    }
}
