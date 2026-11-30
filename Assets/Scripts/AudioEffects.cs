using UnityEngine;

public class AudioEffects : MonoBehaviour
{
    private static AudioEffects _instance;
    private AudioSource audioSource;

    //Este es un getter sirve para que desde otros scripts puedan acceder | 
    //pero NO modificar el valor de la instancia                          V
    public static AudioEffects Instance { get { return _instance; } }
    private void Awake()
    {
        if (_instance == null)
        {
           AudioEffects._instance = this;
            if (GetComponent<AudioSource>() != null)
            {
                audioSource = GetComponent<AudioSource>();
            }
            else
            {
                audioSource = gameObject.AddComponent<AudioSource>();
            }
        }
        else
        {
            Destroy(this);
        }
    }

    public void PlaySound()
    {
        audioSource.Play();
    }

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
