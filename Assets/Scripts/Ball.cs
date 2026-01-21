using UnityEngine;
using TMPro;

public class Ball : MonoBehaviour
{
    public int number;
    public TextMeshPro numberText;
    private SpriteRenderer spriteRenderer;
    private bool isSelected = false;
    private Color originalColor;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
        }

        if (numberText == null)
        {
            numberText = GetComponentInChildren<TextMeshPro>();
        }

        UpdateNumberDisplay();
    }

    public void SetNumber(int num)
    {
        number = num;
        UpdateNumberDisplay();
        SetColorByNumber();
    }

    void UpdateNumberDisplay()
    {
        if (numberText != null)
        {
            numberText.text = number.ToString();

            numberText.fontSize = 8;
            numberText.fontStyle = FontStyles.Bold;

            Debug.Log("Број поставен на топче: " + number);
        }
        else
        {
            Debug.LogError(" ");
        }
    }

    void SetColorByNumber()
    {
        if (spriteRenderer == null) return;


        Color[] colors = new Color[]
        {
            new Color(1f, 0.2f, 0.3f),    
            new Color(0.2f, 0.8f, 0.3f),   
            new Color(0.3f, 0.6f, 1f),     
            new Color(1f, 0.85f, 0.1f),     
            new Color(1f, 0.3f, 0.7f),      
            new Color(0.2f, 0.9f, 0.9f),    
            new Color(1f, 0.5f, 0.1f),     
            new Color(0.6f, 0.2f, 1f),     
            new Color(0.4f, 1f, 0.4f)      
        };

        if (number >= 1 && number <= 9)
        {
            spriteRenderer.color = colors[number - 1];
            originalColor = colors[number - 1];

            
            if (numberText != null)
            {
                numberText.color = Color.white;
                numberText.fontStyle = FontStyles.Bold;

                
                numberText.fontSize = 8;
            }
        }
    }

    public void Select()
    {
        if (spriteRenderer == null) return;

        isSelected = true;

       
        spriteRenderer.color = Color.Lerp(originalColor, Color.white, 0.5f);

  
        StartCoroutine(SelectAnimation());

      
        if (numberText != null)
        {
            numberText.fontSize = 10;
            numberText.color = Color.black; 
        }
    }

    System.Collections.IEnumerator SelectAnimation()
    {
        Vector3 originalScale = transform.localScale; // Земи го тековниот scale
        Vector3 targetScale = originalScale * 1.2f; // Зголеми за 20%

        float duration = 0.2f;
        float elapsed = 0;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            transform.localScale = Vector3.Lerp(originalScale, targetScale, t);
            yield return null;
        }

        transform.localScale = targetScale;
    }

    public void Deselect()
    {
        if (spriteRenderer == null) return;

        isSelected = false;
        spriteRenderer.color = originalColor;

        // Врати го на нормална големина со анимација
        StartCoroutine(DeselectAnimation());

        // Врати го текстот на нормална големина
        if (numberText != null)
        {
            numberText.fontSize = 8;
            numberText.color = Color.white;
        }
    }

    System.Collections.IEnumerator DeselectAnimation()
    {
        Vector3 currentScale = transform.localScale;
        Vector3 originalScale = currentScale / 1.2f; // Врати на оригинална големина

        float duration = 0.2f;
        float elapsed = 0;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            transform.localScale = Vector3.Lerp(currentScale, originalScale, t);
            yield return null;
        }

        transform.localScale = originalScale;
    }

    public bool IsSelected()
    {
        return isSelected;
    }

    public void ToggleSelection()
    {
        if (isSelected)
        {
            Deselect();
            if (GameManager.instance != null)
            {
                GameManager.instance.DeselectBall(this);
            }
        }
        else
        {
            Select();
            if (GameManager.instance != null)
            {
                GameManager.instance.SelectBall(this);
            }
        }
    }
}