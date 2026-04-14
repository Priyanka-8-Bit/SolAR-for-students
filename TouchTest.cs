using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TouchTest : MonoBehaviour
{
    public GameObject marsPopup;
    public GameObject earthPopup;
    public GameObject mercPopup;
    public GameObject venusPopup;
    public GameObject jupiPopup;
    public GameObject satuPopup;
    public GameObject uranPopup;
    public GameObject neptPopup;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Debug.Log("Pressed Primary Button.");

            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, 1000))
            {
                Debug.Log("Hit");
                Debug.Log(hit.transform.name + " : " + hit.transform.tag);

                if (hit.transform.tag == "mars")
                {
                    Vector3 pos = hit.point;
                    pos.z += 0.25f;
                    pos.y += 0.25f;
                    Instantiate(marsPopup, pos, transform.rotation);
                }

                if (hit.transform.tag == "earth")
                {
                    Vector3 pos = hit.point;
                    pos.z += 0.25f;
                    pos.y += 0.25f;
                    Instantiate(earthPopup, pos, transform.rotation);
                }

                if (hit.transform.tag == "mercury")
                {
                    Vector3 pos = hit.point;
                    pos.z += 0.25f;
                    pos.y += 0.25f;
                    Instantiate(mercPopup, pos, transform.rotation);
                }

                if (hit.transform.tag == "venus")
                {
                    Vector3 pos = hit.point;
                    pos.z += 0.25f;
                    pos.y += 0.25f;
                    Instantiate(venusPopup, pos, transform.rotation);
                }

                if (hit.transform.tag == "jupiter")
                {
                    Vector3 pos = hit.point;
                    pos.z += 0.75f;
                    pos.y += 0.75f;
                    Instantiate(jupiPopup, pos, transform.rotation);
                }

                if (hit.transform.tag == "saturn")
                {
                    Vector3 pos = hit.point;
                    pos.z += 1f;
                    pos.y += 1f;
                    Instantiate(satuPopup, pos, transform.rotation);
                }

                if (hit.transform.tag == "uranus")
                {
                    Vector3 pos = hit.point;
                    pos.z += 0.5f;
                    pos.y += 0.5f;
                    Instantiate(uranPopup, pos, transform.rotation);
                }

                if (hit.transform.tag == "neptune")
                {
                    Vector3 pos = hit.point;
                    pos.z += 0.5f;
                    pos.y += 0.5f;
                    Instantiate(neptPopup, pos, transform.rotation);
                }
                
                if (hit.transform.tag == "Info")
                {
                    Destroy(hit.transform.gameObject);
                }
            }
        }
    }
}
