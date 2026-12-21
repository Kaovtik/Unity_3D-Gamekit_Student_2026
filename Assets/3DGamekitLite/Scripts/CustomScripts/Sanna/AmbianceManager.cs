using System;
using UnityEngine;
using FMOD.Studio;
using FMODUnity;

public enum AmbianceType
{
    None, Jungle, Cave, Weather
}

public class AmbianceManager : MonoBehaviour
{
    public static AmbianceManager Instance { get; private set; }

    //[SerializeField]private AmbianceType currentAmbiance = AmbianceType.None;
    [Header("Ambiance Emitter")]
    [SerializeField] private StudioEventEmitter weatherEmitter;
    [SerializeField] private StudioEventEmitter jungleEmitter;
    [SerializeField] private StudioEventEmitter caveEmitter;
    [SerializeField] private StudioEventEmitter currentEmitter;
    
    private GameObject playerObject;
    
    private void Awake()
    {
        //Singleton pattern setup, makes sure that there are only one instance of this class
        if (Instance != null && Instance != this)
        {
            Destroy(this);
        }
        else
        {
            Instance = this;
        }
        DontDestroyOnLoad(this);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //Updates the ambiance manager position in relation to the player objects position
        transform.position = GameObject.FindWithTag("Player").transform.position;
    }

    public void GetEmitter(AmbianceType ambianceType)
    {
        //Compares the incoming AmbianceType and sets the currentEmitter to the corresponding AmbianceEmitter
        switch (ambianceType)
        {
            case AmbianceType.None:
                break;
            case AmbianceType.Jungle:
                currentEmitter = jungleEmitter;
                break;
            case AmbianceType.Cave:
                currentEmitter = caveEmitter;
                break;
            case AmbianceType.Weather:
                currentEmitter = weatherEmitter;
                break;
        }
    }

    public void PlayAmbiance(AmbianceType ambType)
    {
        GetEmitter(ambType);
        if (!currentEmitter.IsPlaying())
            currentEmitter.Play();
        //Debug.Log("Start: " + ambType);
    }

    public void StopAmbiance(AmbianceType ambType)
    {
        GetEmitter(ambType);
        currentEmitter.Stop();
        //Debug.Log("Stop: " + ambType);
    }

    public void SetParameter(AmbianceType ambType, string parameter, float value)
    {
        GetEmitter(ambType);
        currentEmitter.SetParameter(parameter, value);
        //Debug.Log("Parameter" + parameter + "set to" + value);
    }
}
