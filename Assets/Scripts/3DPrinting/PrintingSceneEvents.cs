using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "PrintingSceneEvent", menuName = "3DPrinting/Event")]
public class PrintingSceneEvents : ScriptableObject
{
    public delegate void UpdateComponentDescription(PrinterComponentSO component, int currentIndex, int numOfComponents);
    public UpdateComponentDescription UpdateComponentDescriptionUI;

    public delegate void CloseComponentDescriptionCb();
    public CloseComponentDescriptionCb CloseComponentDescription;

    public delegate void EnterPrinterPartsStationCb();
    public EnterPrinterPartsStationCb EnterPrinterPartsStation;

    public delegate void LeavePrinterPartsStationCb();
    public LeavePrinterPartsStationCb LeavePrinterPartsStation;
}
