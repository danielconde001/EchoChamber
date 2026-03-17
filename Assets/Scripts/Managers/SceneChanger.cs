using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class SceneChanger : MonoBehaviour
{
    #region Singleton
    private static SceneChanger instance;
    public static SceneChanger Instance
    {
        get
        {
            if (FindObjectOfType<SceneChanger>() == null)
            {
                GameObject g = new GameObject();
                instance = g.AddComponent<SceneChanger>();
            }
            return instance;
        }
    }
    #endregion

    [SerializeField] string sceneToChange;
    [SerializeField] float fadeSpeed = 5;
    [SerializeField] AudioClip clip;

    AudioSource audioSource;

    private void Awake()
    {
        instance = this;
        audioSource = GetComponent<AudioSource>();
    }

    public void ChangeToNextScene()
    {
        StartCoroutine(FadeToNext());
    }

    public void RestartScene()
    {
        StartCoroutine(FadeToThis());
    }

    private IEnumerator FadeToNext()
    {
        audioSource.PlayOneShot(clip);
        while (Fader.Instance.Image.color != Color.black)
        {
           Fader.Instance.Image.color = Color.Lerp(Fader.Instance.Image.color, Color.black, fadeSpeed * Time.deltaTime);
           yield return new WaitForEndOfFrame();
        }
        
        UnityEngine.SceneManagement.SceneManager.LoadScene(sceneToChange);
    }

    private IEnumerator FadeToThis()
    {
        while (Fader.Instance.Image.color != Color.black)
        {
           Fader.Instance.Image.color = Color.Lerp(Fader.Instance.Image.color, Color.black, fadeSpeed * Time.deltaTime);
           yield return new WaitForEndOfFrame();
        }
        UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    }    
}
