using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.UIElements;

public class UIScript : MonoBehaviour
{
    [Header("Referència a la graella")]
    public MatrixGameScript grid;

    [Header("Sliders")]
    public UnityEngine.UI.Slider rotationSlider;   // 0 - 360
    public UnityEngine.UI.Slider scaleSlider;      // 0.5 - 2
    public UnityEngine.UI.Slider sizeSlider;       // 5 - 10 (per exemple)

    public float rotationSlai;   // 0 - 360
    public float scaleSlai;      // 0.5 - 2
    public float sizeSlai;  

    [Header("Text (opcions)")]
    public TextMeshProUGUI rotationText;
    public TextMeshProUGUI scaleText;
    public TextMeshProUGUI sizeText;

    public GameObject panelUI;

    private void Start()
    {

        if (rotationSlider != null)
        {
            rotationSlider.minValue = 0f;
            rotationSlider.maxValue = 360f;
            rotationSlider.value = grid.transform.rotation.eulerAngles.y;
            rotationSlai=rotationSlider.value;
            OnRotationChanged(rotationSlider.value);
        }

        if (scaleSlider != null)
        {
            scaleSlider.minValue = 0.7f;
            scaleSlider.maxValue = 3f;
            scaleSlider.value = grid.transform.localScale.x;
            scaleSlai=scaleSlider.value;
            OnScaleChanged(scaleSlider.value);
        }

        if (sizeSlider != null)
        {
            sizeSlider.minValue = 5;
            sizeSlider.maxValue = 10;
            sizeSlider.wholeNumbers = true;
            sizeSlider.value = grid.rows;
            sizeSlai=sizeSlider.value;
            OnSizeChanged(sizeSlider.value);
        }
    }
    void Update()
    {
        if (rotationSlider.value != rotationSlai)
        {
            OnRotationChanged(rotationSlider.value);
        }

        if (scaleSlider.value != scaleSlai)
        {
            OnScaleChanged(scaleSlider.value);
        }

        if (sizeSlider.value != sizeSlai)
        {
            OnSizeChanged(sizeSlider.value);
        }
    }

    public void OnRotationChanged(float value)
    {
        grid.SetRotationY(Mathf.RoundToInt(value));

        rotationText.text = ""+Mathf.RoundToInt(value);
    }

    public void OnScaleChanged(float value)
    {
        grid.SetScale(value);

        scaleText.text = ""+value;
    }

    public void OnSizeChanged(float value)
    {
        int size = Mathf.RoundToInt(value);

        grid.SetGridSize(size);

        sizeText.text = size+" x "+size;
    }
    public void StartGame()
    {
        OnScaleChanged(scaleSlider.value);
        OnRotationChanged(rotationSlider.value);
        OnSizeChanged(sizeSlider.value);
        grid.Altura();
    }
}