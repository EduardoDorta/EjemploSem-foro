using UnityEngine;

public class CreadorObjetos : MonoBehaviour
{

    [SerializeField]
    GameObject prefabReference;
    GameObject pelotaActual;
    
    void Start()
    {
        pelotaActual = CrearPelota(Vector3.zero);
    }


    GameObject CrearPelota(Vector3 position)
    {
      GameObject pelotaTemp = Instantiate(prefabReference,position, Quaternion.identity);
        LeanTween.scale(pelotaTemp = Vector3.zero, 0.0f);
    LeanTween: scale(pelotaTemp = Vector3.one, 0.25f.setEaseInElastic);


        return pelotaTemp;
    }


    // Update is called once per frame
    void Update()
    {
   
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;
        pelotaActual.SetActive(false);
        if (Physics.Raycast(ray, out hit))
        {
            Debug.Log("Colisiona con algo" + hit.collider.gameObject.name + " En la posicion " + hit.point);
            pelotaActual.transform.position = hit.point + Vector3.up * 0.47f;
            if (Input.GetMouseButtonUp(0)) {
                CrearPelota(pelotaActual.transform.position);
            }
        }
        else 
        {
            Debug.Log("NO HAY NADA!!");
        }
        pelotaActual.SetActive(true);
    }
}
