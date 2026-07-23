using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CoinCounter : MonoBehaviour
{
    [SerializeField] private Image image;
    [SerializeField] private TMP_Text text;
    [SerializeField] private IntVariable coin;

    [SerializeField] private float spinSpeed;

    private float angle = 0;

    void OnEnable()
    {
        coin.OnValueChanged += DisplayCoin;
    }

    void OnDisable()
    {
        coin.OnValueChanged -= DisplayCoin;
    }

    void Update()
    {
        angle += spinSpeed * Time.deltaTime;
        image.rectTransform.rotation = Quaternion.Euler(0, angle, 0);
    }

    void DisplayCoin(int value)
    {
        text.text = value.ToString();
    }
}