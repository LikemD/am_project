using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UIElements;

public class PrinterHoverInputSource : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    // Start is called before the first frame update
    private void Start()
    {

    }

    // Update is called once per frame
    private void Update()
    {

    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        // retrive ray based on mouse location
        Ray mouseRay = Camera.main.ScreenPointToRay(Input.mousePosition);
        Debug.Log($"mesh result: {mouseRay.origin.magnitude}");

        //  raycast to find what we have hit
        RaycastHit hitResult;
        if (Physics.Raycast(mouseRay, out hitResult))
        {

            // if (hitResult.collider.gameObject != gameObject)
            //     return false;

            // if (hitResult.collider.tag != "Printer Part")
            //     return false;

            Debug.Log($"mesh result: {hitResult.collider.name}");
            if (hitResult.collider.GetComponent<MeshFilter>() != null)
            {
                Debug.Log($"mesh result: {hitResult.collider.GetComponent<MeshFilter>().mesh.name}");
            }


            // if (hitResult.transform.GetComponent<MeshFilter>() != null)
            // {
            //     MeshFilter mesh = hitResult.collider.GetComponent<MeshFilter>();
            //     Debug.Log($"hovering over mesh: {mesh.sharedMesh.name}");
            // }

        }

    }

    public void OnPointerExit(PointerEventData eventData) { }
}
