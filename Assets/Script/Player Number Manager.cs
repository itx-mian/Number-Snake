using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerNumberManager : MonoBehaviour
{
    [Header("Display Settings")]
    public TextMeshPro numbersText;
    public int totalValue = 1;
    public int maxDisplayCount = 10;

    [Header("Snake Body")]
    public GameObject numbersPrefab;
    public float spacing = 0.5f;
    public float followSpeed = 10f;
    public float stackHeight = 0.4f;

    [Header("Scale Effect")]
    public float scaleMultiplier = 1.3f;
    public float scaleSpeed = 10f;

    [Header("Game Over")]
    public GameObject gameOverPanel;
    public float shrinkSpeed = 0.1f;

    private List<GameObject> numbers = new List<GameObject>();
    private List<Vector3> positionHistory = new List<Vector3>();
    private Vector3 orginalscale;
    private Vector3 tragetScale;
    private bool isGameOver = false;
    private bool isReducing = false;
    private void Start()
    {
        orginalscale = transform.localScale;
        tragetScale = orginalscale;
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }
        UpdateDisplay();
    }


    public void AddValue(int value)
    {
        if (isGameOver || isReducing) return;

        Debug.Log("Before: totalValue = " + totalValue + ", adding: " + value);

        int newValue = totalValue + value;

        if (newValue < 1)
        {
            PlayerMovement playerMovement = GetComponent<PlayerMovement>();
            if (playerMovement != null)
            {
                playerMovement.StopMovement();
            }
            StartCoroutine(ReduceToZero());
            return;
        }

        totalValue = newValue;

        Debug.Log("After: totalValue = " + totalValue);

        tragetScale = orginalscale * scaleMultiplier;
        StartCoroutine(ScaleEffect());

        UpdateDisplay();
    }

    private IEnumerator ReduceToZero()
    {
        isReducing = true;

        while (totalValue > 0)
        {
            totalValue--;

            numbersText.text = totalValue.ToString();

            if (numbers.Count > 0)
            {
                GameObject lastBody = numbers[numbers.Count - 1];
                numbers.RemoveAt(numbers.Count - 1);

                if (lastBody != null)
                {
                    StartCoroutine(ShrinkToHead(lastBody));
                }
            }

            yield return new WaitForSeconds(shrinkSpeed);
        }

        yield return new WaitForSeconds(0.3f);

        GameOver();
    }

    private IEnumerator ShrinkToHead(GameObject bodyPart)
    {
        float elapsed = 0f;
        float duration = shrinkSpeed;
        Vector3 startPos = bodyPart.transform.position;
        Vector3 startScale = bodyPart.transform.localScale;

        while (elapsed < duration)
        {
            if (bodyPart != null)
            {
                float t = elapsed / duration;
                bodyPart.transform.position = Vector3.Lerp(startPos, transform.position, t);
                bodyPart.transform.localScale = Vector3.Lerp(startScale, Vector3.zero, t);
            }

            elapsed += Time.deltaTime;
            yield return null;
        }

        if (bodyPart != null)
        {
            Destroy(bodyPart);
        }
    }

    private void GameOver()
    {
        isGameOver = true;
        totalValue = 0;

        Debug.Log("Game Over!");

        numbersText.text = "0";
        PlayerMovement playerMovement = GetComponent<PlayerMovement>();
        if (playerMovement != null)
        {
            playerMovement.StopMovement();
        }
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }

        Time.timeScale = 0f;
    }

    public void RetryGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    private IEnumerator ScaleEffect()
    {
        transform.localScale = tragetScale;

        float elapsed = 0f;
        while (elapsed < 0.2f)
        {
            transform.localScale = Vector3.Lerp(tragetScale, orginalscale, elapsed / 0.2f);
            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.localScale = orginalscale;
    }
    private void Update()
    {
        positionHistory.Insert(0, transform.position);

        int index = 0;
        foreach (GameObject body in numbers)
        {
            if (body != null)
            {
                int historyIndex;

                if (index == 0)
                {
                    historyIndex = Mathf.RoundToInt(spacing * 5);
                }
                else
                {
                    historyIndex = Mathf.RoundToInt((index + 1) * spacing * 10);
                }

                if (historyIndex < positionHistory.Count)
                {
                    Vector3 targetPosition = positionHistory[historyIndex];
                    body.transform.position = Vector3.Lerp(body.transform.position, targetPosition, followSpeed * Time.deltaTime);
                }

                index++;
            }
        }

        if (positionHistory.Count > 500)
        {
            positionHistory.RemoveAt(positionHistory.Count - 1);
        }
    }
    private void UpdateDisplay()
    {
        numbersText.text = totalValue.ToString();

        int targetCount = Mathf.Min(totalValue - 1, maxDisplayCount - 1);

        while (numbers.Count < targetCount)
        {
            GameObject newBody = Instantiate(numbersPrefab);
            newBody.transform.position = transform.position;
            numbers.Add(newBody);
        }

        while (numbers.Count > targetCount)
        {
            GameObject toRemove = numbers[numbers.Count - 1];
            numbers.RemoveAt(numbers.Count - 1);
            Destroy(toRemove);
        }

        for (int i = 0; i < numbers.Count; i++)
        {
            TextMeshPro tmp = numbers[i].GetComponent<TextMeshPro>();
            if (tmp != null)
            {
                tmp.text = (totalValue - i - 1).ToString();
            }
        }
    }
}
