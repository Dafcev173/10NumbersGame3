using UnityEngine;
using UnityEngine.InputSystem;

public class ManualClickHandler : MonoBehaviour
{
    private Camera mainCamera;
    private Mouse mouse; 

    void Start()
    {
        mainCamera = Camera.main;
        mouse = Mouse.current; 
        Debug.Log("ManualClickHandler е активен со НОВ Input System!");
    }

    void Update()
    {
        // Провери дали мишот постои (на некои платформи може да не постои)
        if (mouse == null)
        {
            mouse = Mouse.current;
            return;
        }

        // Кога кликнеме со левото копче на мишот 
        if (mouse.leftButton.wasPressedThisFrame)
        {
            CheckBallClick();
        }
    }

    void CheckBallClick()
    {
        // Земи ја позицијата на мишот 
        Vector2 mousePosition = mouse.position.ReadValue();

        // Конвертирај ја позицијата на мишот во world координати
        Vector3 mousePos = mainCamera.ScreenToWorldPoint(new Vector3(mousePosition.x, mousePosition.y, 0));
        mousePos.z = 0; // Постави Z на 0 за 2D

        Debug.Log("Кликнато на позиција: " + mousePos);

        // Направи raycast за да најдеш што е кликнато
        RaycastHit2D hit = Physics2D.Raycast(mousePos, Vector2.zero);

        if (hit.collider != null)
        {
            Debug.Log("🎯 Raycast погоди објект: " + hit.collider.gameObject.name);

            // Провери дали е топче
            Ball ball = hit.collider.GetComponent<Ball>();
            if (ball != null)
            {
                Debug.Log("Кликнато на топче со број: " + ball.number);
                ball.ToggleSelection();

                // направи го топчето да "скокне"
                StartCoroutine(BallClickAnimation(ball.transform));
            }
            else
            {
                Debug.Log("Објектот нема Ball компонента");
            }
        }
        else
        {
            Debug.Log("❌ Raycast не погоди ништо на позиција: " + mousePos);
        }
    }

    // анимација кога топчето е кликнато
    System.Collections.IEnumerator BallClickAnimation(Transform ballTransform)
    {
        Vector3 originalScale = ballTransform.localScale;
        Vector3 bigScale = originalScale * 1.3f;

        // Зголеми
        float time = 0;
        while (time < 0.1f)
        {
            ballTransform.localScale = Vector3.Lerp(originalScale, bigScale, time / 0.1f);
            time += Time.deltaTime;
            yield return null;
        }

        // Врати назад
        time = 0;
        while (time < 0.1f)
        {
            ballTransform.localScale = Vector3.Lerp(bigScale, originalScale, time / 0.1f);
            time += Time.deltaTime;
            yield return null;
        }

        ballTransform.localScale = originalScale;
    }
}