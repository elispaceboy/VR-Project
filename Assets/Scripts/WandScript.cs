using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

[RequireComponent(typeof(XRGrabInteractable))]
public class WandScript : MonoBehaviour
{
    public GameObject MagicOrb;
    [SerializeField] float OrbSpeed = 10.0f;

    private XRGrabInteractable grabInteractable;

    private void Awake()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();
    }

    private void OnEnable()
    {
        grabInteractable.activated.AddListener(OnTriggerPressed);
    }

    private void OnDisable()
    {
        grabInteractable.activated.RemoveListener(OnTriggerPressed);
    }

    private void OnTriggerPressed(ActivateEventArgs args)
    {
        Shoot();
    }


    public void Shoot()
    {
        GameObject _Temp = Instantiate(MagicOrb, transform.position, MagicOrb.transform.rotation);
        //_Temp.GetComponent<Rigidbody>().AddForce(GameObject.Find("Wand").transform.rotation.eulerAngles* OrbSpeed, ForceMode.Impulse);
    }
}
