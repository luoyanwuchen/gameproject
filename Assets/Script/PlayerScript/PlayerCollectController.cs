using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class PlayerCollectController : MonoBehaviour
{
    public Camera playerCamera;
    public LayerMask InteractObjerctLayer;
    private CollectbleItem currentItem;
    public float collectDIstance;

    public CollectbleItem CollectbleItem;

    public Transform holdpoint;

    public CollectbleItem heldItem;

    //public List<string> inventory = new List<string>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (playerCamera == null)
        {
            playerCamera = Camera.main;
        }
    }

    // Update is called once per frame
    void Update()
    {
        DetectItem();

        if (Keyboard.current.eKey.wasPressedThisFrame && currentItem != null)
        {
            CollectItem();

        }
        else if(Keyboard.current.eKey.wasPressedThisFrame && heldItem != null)
        {
            drop();
        }
    }

    void DetectItem()
    {
        CollectbleItem detectedItem = null;



        Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));

        if (Physics.Raycast(ray, out RaycastHit hit, collectDIstance, InteractObjerctLayer, QueryTriggerInteraction.Ignore))
        {
            detectedItem = hit.collider.GetComponent<CollectbleItem>();
        }

        if(detectedItem == currentItem)
        {
            return;
        }

        if (currentItem != null)
            currentItem.SetHighlight(enable: false);

        currentItem = detectedItem;

        if (currentItem != null)
            currentItem.SetHighlight(enable: true);
    }

   

    void CollectItem()
    {
            //inventory.Add(currentItem.ItemName);

            Debug.Log("collected:"+ currentItem.ItemName);

        currentItem.SetHighlight(false);
         
        //Destroy(currentItem.gameObject);
          

        heldItem = currentItem;
        currentItem = null;

        heldItem.transform.SetParent(holdpoint);
        heldItem.transform.localPosition = Vector3.zero;
        heldItem.transform.localRotation = Quaternion.identity;


        heldItem.GetComponent<Collider>().enabled = false;

        heldItem.pickup();

    }

    void drop()
    {
        heldItem.transform.SetParent(p: null);
        heldItem.transform.position = playerCamera.transform.position + playerCamera.transform.forward * 1f;

        heldItem.GetComponent<Collider>().enabled = true;
        heldItem = null;

    }
}
