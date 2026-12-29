using UnityEngine;
using System.Collections;
using System;
using System.Collections.Generic;

public class Light_Appliance : MonoBehaviour
{
    [SerializeField]
    private GameObject lightObject;

    [SerializeField]
    private CircuitBreaker circuitBreaker;

    [SerializeField]
    private int lightMaterialNumber = 0;

    [SerializeField]
    private Material lightOnMaterial;

    [SerializeField]
    private Material lightOffMaterial;

    [SerializeField]
    private bool islightOn = false;

    [SerializeField]
    List<GameObject> allLightObjects;

    void OnEnable()
    {
        if (circuitBreaker != null)
            circuitBreaker.OnStateChanged += OnCircuitBreakerStateChanged;
    }

    void OnDisable()
    {
        if (circuitBreaker != null)
            circuitBreaker.OnStateChanged -= OnCircuitBreakerStateChanged;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Ensure initial state respects circuit breaker power
        if (islightOn && (circuitBreaker == null || circuitBreaker.IsPowered()))
        {
            Material[] materials = lightObject.GetComponent<MeshRenderer>().materials;
            materials[lightMaterialNumber] = lightOnMaterial;
            lightObject.GetComponent<MeshRenderer>().materials = materials;
            for (int i = 0; i < allLightObjects.Count; i++)
            {
                allLightObjects[i].SetActive(true);
            }
        }
        else
        {
            Material[] materials = lightObject.GetComponent<MeshRenderer>().materials;
            materials[lightMaterialNumber] = lightOffMaterial;
            lightObject.GetComponent<MeshRenderer>().materials = materials;
            for (int i = 0; i < allLightObjects.Count; i++)
            {
                allLightObjects[i].SetActive(false);
            }
        }

    }

    // Update is called once per frame
    void Update()
    {

    }

    public void ToggleLight()
    {
        if (islightOn)
        {
            islightOn = false;

            Material[] materials = lightObject.GetComponent<MeshRenderer>().materials;
            materials[lightMaterialNumber] = lightOffMaterial;
            lightObject.GetComponent<MeshRenderer>().materials = materials;
            for (int i = 0; i < allLightObjects.Count; i++)
            {
                allLightObjects[i].SetActive(false);
            }

        }
        else
        {
            islightOn = true;

            // Only allow turning on if the breaker (if assigned) is passing power
            if (circuitBreaker != null && !circuitBreaker.IsPowered())
            {
                // stay off
                Material[] materials1 = lightObject.GetComponent<MeshRenderer>().materials;
                materials1[lightMaterialNumber] = lightOffMaterial;
                lightObject.GetComponent<MeshRenderer>().materials = materials1;
                for (int i = 0; i < allLightObjects.Count; i++) allLightObjects[i].SetActive(false);
                return;
            }

            Material[] materials = lightObject.GetComponent<MeshRenderer>().materials;
            materials[lightMaterialNumber] = lightOnMaterial;
            lightObject.GetComponent<MeshRenderer>().materials = materials;
            for (int i = 0; i < allLightObjects.Count; i++)
            {
                allLightObjects[i].SetActive(true);
            }

        }
    }

    private void OnCircuitBreakerStateChanged(CircuitState state)
    {
        if (islightOn && (circuitBreaker == null || circuitBreaker.IsPowered()))
        {
            Material[] materials = lightObject.GetComponent<MeshRenderer>().materials;
            materials[lightMaterialNumber] = lightOnMaterial;
            lightObject.GetComponent<MeshRenderer>().materials = materials;
            for (int i = 0; i < allLightObjects.Count; i++)
                allLightObjects[i].SetActive(true);
        }
        else
        {
            Material[] materials = lightObject.GetComponent<MeshRenderer>().materials;
            materials[lightMaterialNumber] = lightOffMaterial;
            lightObject.GetComponent<MeshRenderer>().materials = materials;
            for (int i = 0; i < allLightObjects.Count; i++)
                allLightObjects[i].SetActive(false);
        }
    }
}
