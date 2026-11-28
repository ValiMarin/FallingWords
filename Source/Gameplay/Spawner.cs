using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Spawner : MonoBehaviour
{
    [SerializeField] GameObject prefabLeft;
    [SerializeField] GameObject prefabRight;

    [SerializeField] GameObject finish;
    [SerializeField] TMP_Text waveMessager, TotalWaves;
    [SerializeField] float TotalTime;

    private GameObject objectSpawned;

    private float speedGame = 5;
    private float timerGame = 0, rateOfSpawnWords = 3;
    private int waveDuration = 0, waveEnemys = 0, stepSpecial = 3, totalDifficulties = 50, beforeSpecialWordPlus = 5;
    private int resetWaves=3, afterSpecialWordPlus = 1;
    public static int difficultyStep;

    void Start()
    {
        difficultyStep = 0;
        StartCoroutine(Spawn());
        StartCoroutine(startMessages());
        GameOver.waveFinish = 0;
        Ads.Instance.RequestBanner();
        if (LevelsGallery.levelGallery)
        {
            stepSpecial = LevelsGallery.specialWaveTime;
            totalDifficulties = LevelsGallery.totalWaves;
            beforeSpecialWordPlus = LevelsGallery.beforeSpecial;
            rateOfSpawnWords = LevelsGallery.rateOfSpawn;
            resetWaves = LevelsGallery.ResetWaves;
            afterSpecialWordPlus = LevelsGallery.afterSpecial;
            TotalWaves.text = "0/" + totalDifficulties;
        }
    }

    private void Update()
    {
        if (timerGame <= TotalTime) 
            timerGame += Time.deltaTime;
    }

    private IEnumerator Spawn()
    {
        float newPosition = Random.Range(0, Screen.width);
        if (newPosition >= Screen.width / 2) 
        {
            objectSpawned = prefabRight;
            
        }
        else
        {
            objectSpawned = prefabLeft;
        }

        Vector2 Pos = new Vector3(newPosition, transform.position.y + Screen.height / 10);
        GameObject word = Instantiate(objectSpawned, Pos, Quaternion.identity);
        word.transform.SetParent(finish.transform);
        word.transform.localScale = new Vector3(1.3f, 1.3f, 1.3f);
 
        yield return new WaitForSeconds(speedGame);

        if (speedGame > 3)
        {
            speedGame -= 0.2f;
            StartCoroutine(Spawn());
        }
        else
        {
            if (waveDuration > 0)
            {
                waveDuration--;
                if (waveDuration == 0)
                    StartCoroutine(AfterWave());
                else
                {
                    StartCoroutine(Spawn());
                }
            }
            else if (timerGame >= TotalTime) 
            {
                StartCoroutine(NoWords());
            }
            else
                StartCoroutine(Spawn());
        }
    }

    private IEnumerator ChangeDifficulty()
    {
        Debug.Log(AutoSelect.allWords.Count + "auto");
        if (difficultyStep < totalDifficulties)
        {
            Debug.Log("Next Wave");
            difficultyStep++;
            waveMessager.text = "Wave " + difficultyStep.ToString();
            yield return new WaitForSeconds(5);
            if (difficultyStep < stepSpecial)
            {
                timerGame = 0;
                speedGame = 1f;
                waveEnemys += beforeSpecialWordPlus;
                waveDuration = waveEnemys;
                StartCoroutine(Spawn());
                if (difficultyStep == stepSpecial - 1)  
                {
                    waveEnemys = resetWaves;
                }
            }
            else
            {
                timerGame = 0;
                speedGame = 1f;
                waveEnemys += afterSpecialWordPlus;
                waveDuration = waveEnemys;
                StartCoroutine(Spawn());
                SpecialSpawner.Instance.specializedWords(Random.Range(0, 3));
            }
            waveMessager.text = "";
            if (totalDifficulties == 50)
                TotalWaves.text = difficultyStep.ToString();
            else
                TotalWaves.text = difficultyStep + "/" + totalDifficulties;
            GameOver.waveFinish++;
            if (TotalTime < 90)
                TotalTime += 5;
            Debug.Log(waveDuration);
        }
        else
        {
            if (InfoPanel.lifes > 0)
                AutoSelect.Instance.GameOver();
        }
    }

    private IEnumerator AfterWave()
    {
        Debug.Log("After wave");
        if (!LevelsGallery.levelGallery)
            yield return new WaitForSeconds(8 + difficultyStep);
        else
            yield return new WaitForSeconds(10 + difficultyStep - LevelsGallery.ResetWaves/2);
        speedGame = rateOfSpawnWords;
        StartCoroutine(Spawn());
    }

    private IEnumerator startMessages()
    {
        int i = 5;
        while (i > 0)
        {
            if (i == 5)
            {
                waveMessager.text = "Ready!";
                yield return new WaitForSeconds(0.5f);
            }
            else if (i == 4)
            {
                waveMessager.text = "GO!";
                yield return new WaitForSeconds(0.5f);
            }
            else if (i == 3)
            {
                waveMessager.text = "";
                yield return new WaitForSeconds(2);
            }
            else if (i == 2)
            {
                waveMessager.text = "Warmup";
                yield return new WaitForSeconds(3);
            }
            else
            {
                waveMessager.text = "";
            }
            i--;
        }
    }

    IEnumerator NoWords()
    {
        yield return new WaitUntil(() => finish.transform.childCount == 0);
        StartCoroutine(ChangeDifficulty());
    }
}
