using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;


public class CollisionHandler : MonoBehaviour
{
    [SerializeField] float delayTime = 2f;
    [SerializeField] AudioClip crashSFX;
    [SerializeField] AudioClip successSFX;
    [SerializeField] ParticleSystem crashParticles;
    [SerializeField] ParticleSystem successParticles;
    
    AudioSource audioSource;
    bool isControllable = true;
    bool isCollidable = true;
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }
     void Update()
    {
        RespondToDebugKeys();
    }
    void RespondToDebugKeys()
    {
       if(Keyboard.current.lKey.wasPressedThisFrame)
        {
           NextLevel(); 
        }
        else if(Keyboard.current.cKey.wasPressedThisFrame)
        {
            isCollidable = !isCollidable;
        }
        
        
    }
    void OnCollisionEnter(Collision other)
    {
        if(!isControllable|| !isCollidable){return;}
        switch(other.gameObject.tag)
        {
            case "Friendly":
             Debug.Log("Hellooooo");
            break;
            case "Finish":
           NextLevelSquence();
            break;
            default:
                Debug.Log("Stupid uu crashed ");
                StartCrashSquence();
                break;
        }
        
    }

     void StartCrashSquence()
    {
        isControllable  = false;
        audioSource.Stop();
        GetComponent<Movement>().enabled = false;
        Invoke("ReloadLevel",2f);
        crashParticles.Play();
        audioSource.PlayOneShot(crashSFX);
    }

    void ReloadLevel()
    {
        int currentscene = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentscene);
    }

    void NextLevelSquence()
    {
        isControllable = false;
        audioSource.Stop();
        GetComponent<Movement>().enabled = false;
        Invoke("NextLevel",delayTime);
        successParticles.Play();
        audioSource.PlayOneShot(successSFX);
    }

    void NextLevel()
    {
        int currentscene = SceneManager.GetActiveScene().buildIndex;
        int nextScene = currentscene + 1;
        if(nextScene == SceneManager.sceneCountInBuildSettings)
        {
            nextScene  = 0 ;
        }
        SceneManager.LoadScene(nextScene);
    }
}
