using TMPro;
using UnityEngine;

public class Logger : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI logText;
    [SerializeField] int maxLogLines = 10; // 최대 로그 라인 수

    void Awake()
    {
        logText.text = "";
    }

    public void SetVisibility(bool isVisible) => logText.gameObject.SetActive(isVisible);

    public void Show() => SetVisibility(true);
    public void Hide() => SetVisibility(false);

    public void SetDebugMode(bool isDebugMode)
    {
        logText.gameObject.SetActive(isDebugMode); // 디버그 모드에 따라 로그 텍스트 활성화/비활성화
    }

    public void Log(string message)
    {
        // 로그 라인 수가 최대치를 초과하면 가장 오래된 로그를 삭제합니다.
        if (logText.text.Split('\n').Length >= maxLogLines)
        {
            string[] lines = logText.text.Split('\n');
            logText.text = string.Join("\n", lines, 1, lines.Length - 1); // 첫 번째 라인을 삭제합니다.
        }

        logText.text += message + "\n"; // 새 로그 메시지를 추가합니다.

        Debug.Log(message); // Unity Console에도 로그를 출력합니다.
    }
}