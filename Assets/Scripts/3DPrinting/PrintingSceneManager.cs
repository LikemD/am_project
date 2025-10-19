using System.Collections;
using System.Collections.Generic;
using System;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using Newtonsoft.Json;
using UnityEngine.Scripting;

public enum ComponentActionType { Previous, Next }

public class PrintingSceneManager : MonoBehaviour
{
    [SerializeField] private GameObject printer;
    [SerializeField] float RaycastDistance = 1f;
    [SerializeField] PrintingSceneEvents evnt = null;

    private string _activeMeshName;
    private MeshRenderer _activeMeshRenderer;
    private Material _hoverShaderMaterial = null;
    private PrinterComponentSO[] _printerFunctions;
    private List<MeshFilter> _printerParts;

    [SerializeField] private Transform wand;

    private int _currentComponentIndex = 0;

    void Start()
    {
        _hoverShaderMaterial = Resources.Load<Material>("Materials/Shaders/Shader Graphs_Outline_LSG");
        LoadPrinterComponentDescriptions();

        _printerParts = printer.GetComponentsInChildren<MeshFilter>()
            .ToList()
            .Where(pt => _printerFunctions.Where(pf => pf.Mesh == pt.mesh.name).ToList().Count > 0)
            .ToList();
    }

    void OnEnable()
    {
        evnt.LeavePrinterPartsStation += ResetComponentTutorial;
    }

    void OnDisable()
    {
        evnt.LeavePrinterPartsStation -= ResetComponentTutorial;
    }

    // Update is called once per frame
    void Update()
    {
        // HandlePointerEvents();
    }

    private bool HandlePointerEvents()
    {
        // retrive ray based on mouse location
        Ray mouseRay = new Ray(wand.position, wand.forward);

        //  raycast to find what we have hit
        RaycastHit hitResult;
        if (Physics.Raycast(mouseRay, out hitResult, RaycastDistance))
        {
            if (hitResult.collider.tag == "Printer Part" && hitResult.collider.GetComponent<MeshFilter>() != null)
            {
                MeshFilter hoveredMesh = hitResult.collider.GetComponent<MeshFilter>();
                if (_activeMeshName == hoveredMesh.mesh.name) return false;

                removeHoverOutline();

                _activeMeshName = hoveredMesh.mesh.name;

                // set active mesh renderer to the hovered object's mesh renderer
                _activeMeshRenderer = hitResult.collider.GetComponent<MeshRenderer>();

                AddOutline(_activeMeshRenderer);

                UpdateActivePrinterComponent(_activeMeshName);
            }
            else
            {
                removeHoverOutline();
            }
        }

        return true;
    }

    private void LoadPrinterComponentDescriptions()
    {
        TextAsset jsonFile = Resources.Load<TextAsset>("printerComponents");
        if (jsonFile != null)
        {
            List<PrinterComponentSO> pcso = JsonConvert.DeserializeObject<List<PrinterComponentSO>>(jsonFile.text);
            _printerFunctions = new PrinterComponentSO[pcso.Count];

            for (int i = 0; i < pcso.Count; i++)
            {
                _printerFunctions[i] = pcso[i];
            }

        }
    }

    private void removeHoverOutline()
    {
        if (_activeMeshRenderer != null) {
            _activeMeshName = null;

            // remove outline from unhovered mesh
            List<Material> materials = new List<Material>(1);
            materials.Add(_activeMeshRenderer.materials.ElementAt(0)); // set original material of the component
            _activeMeshRenderer.SetMaterials(materials);
        }
    }

    private void RemoveOutline(MeshRenderer meshRenderer)
    {
        List<Material> materials = new List<Material>(1);
        materials.Add(meshRenderer.materials.ElementAt(0)); // set original material of the component
        meshRenderer.SetMaterials(materials);
    }

    private void AddOutline(MeshRenderer meshRenderer)
    {
        // add the hover outline to the list of materials to render on the hovered object
        Material[] materialsArr = meshRenderer.materials;
        List<Material> materials = new List<Material>();
        materials.AddRange(materialsArr);
        materials.Add(_hoverShaderMaterial);

        // set the list of materials to the active mesh renderer 
        meshRenderer.SetMaterials(materials);
    }

    private void UpdateActivePrinterComponent(string meshName)
    {
        PrinterComponentSO component = Array.Find(_printerFunctions, el => el.Mesh == meshName);
        if (component == default(PrinterComponentSO)) return;
        else 
        {
            if (evnt.UpdateComponentDescriptionUI != null)
            {
                evnt.UpdateComponentDescriptionUI(component, _currentComponentIndex, _printerParts.Count);
            }
        }
    }

    [Preserve]
    public void SetInitialComponent()
    {
        _currentComponentIndex = 0;
        MeshFilter filter = _printerParts[_currentComponentIndex];
        MeshRenderer renderer = _printerParts[_currentComponentIndex].gameObject.GetComponent<MeshRenderer>();
        AddOutline(renderer);
        UpdateActivePrinterComponent(filter.mesh.name);
    }

    public void viewNewComponent(int actionType)
    {
            // remove outline from previously selected component
            MeshRenderer renderer = _printerParts[_currentComponentIndex].gameObject.GetComponent<MeshRenderer>();
            RemoveOutline(renderer);

            // if actiontype is 0 reduce index by 1 else increase index
            _currentComponentIndex = actionType == 0 ? _currentComponentIndex - 1 : _currentComponentIndex + 1;

            // add outline to newly selected component
            renderer = _printerParts[_currentComponentIndex].gameObject.GetComponent<MeshRenderer>();
            AddOutline(renderer);

            // update active component
            MeshFilter filter = _printerParts[_currentComponentIndex];
            UpdateActivePrinterComponent(filter.mesh.name);

            // handle active and disabled button states

    }

    private void ResetComponentTutorial()
    {
        // remove outline from previously selected component
        MeshRenderer renderer = _printerParts[_currentComponentIndex].gameObject.GetComponent<MeshRenderer>();
        RemoveOutline(renderer);

        _currentComponentIndex = 0;
    }
}
