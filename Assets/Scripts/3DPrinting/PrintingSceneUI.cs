using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PrintingSceneUI : MonoBehaviour
{
    [Header("Printer Components Description")]
    [SerializeField] GameObject componentTutorialStartBtn;
    public GameObject ComponentTutorialStartBtn { get { return componentTutorialStartBtn; } }

    [SerializeField] GameObject descriptionCanvas;
    public GameObject DescriptionCanvas { get { return descriptionCanvas; } }

    [SerializeField] GameObject quizCanvas;
    public GameObject QuizCanvas { get { return quizCanvas; } }

    [SerializeField] GameObject componentScreenPrevBtn;
    public GameObject ComponentScreenPrevBtn { get { return componentScreenPrevBtn; } }

    [SerializeField] GameObject componentScreenNextBtn;
    public GameObject ComponentScreenNextBtn { get { return componentScreenNextBtn; } }

    [SerializeField] GameObject componentScreenQuizBtn;
    public GameObject ComponentScreenQuizBtn { get { return componentScreenQuizBtn; } }

    [SerializeField] Color componentScreenPrevBtnColor;
    public Color ComponentScreenPrevBtnColor { get { return componentScreenPrevBtnColor; } }

    [SerializeField] Color componentScreenNextBtnColor;
    public Color ComponentScreenNextBtnColor { get { return componentScreenNextBtnColor; } }

    [SerializeField] TextMeshProUGUI componentName;
    public TextMeshProUGUI ComponentName { get { return componentName; } }
    [SerializeField] TextMeshProUGUI componentFunction;
    public TextMeshProUGUI ComponentFunction { get { return componentFunction; } }
    [SerializeField] PrintingSceneEvents evnt = null;

    [SerializeField]
    AudioSource printStationAudio;

    [SerializeField]
    AudioClip[] printStationAudioClips;

    [SerializeField]
    Image PrinterPartImage;

    [SerializeField]
    Sprite[] PrinterPartImageOptions;

    void OnEnable()
    {
        evnt.UpdateComponentDescriptionUI += UpdateComponentDescription;
        evnt.EnterPrinterPartsStation += ShowStartComponentsTutorialButton;
        evnt.LeavePrinterPartsStation += HandlePrinterPartsStationExit;
    }

    void OnDisable()
    {
        evnt.UpdateComponentDescriptionUI -= UpdateComponentDescription;
        evnt.EnterPrinterPartsStation -= ShowStartComponentsTutorialButton;
        evnt.LeavePrinterPartsStation += HandlePrinterPartsStationExit;
    }

    void UpdateComponentDescription(PrinterComponentSO component, int currentIndex, int numOfComponents)
    {
        ComponentName.text = component.Name;
        ComponentFunction.text = component.Function;
        if (!DescriptionCanvas.activeInHierarchy) DescriptionCanvas.SetActive(true);
        // printerPartImage = 

        switch(component.Name)
        {
            case "Gantry":
                printStationAudio.clip = printStationAudioClips[0];
                PrinterPartImage.sprite = PrinterPartImageOptions[0];
                break;
            case "Control Panel":
                printStationAudio.clip = printStationAudioClips[1];
                PrinterPartImage.sprite = PrinterPartImageOptions[1];
                break;
            case "Extruder":
                printStationAudio.clip = printStationAudioClips[2];
                PrinterPartImage.sprite = PrinterPartImageOptions[2];
                break;
            case "Extruder Cable":
                printStationAudio.clip = printStationAudioClips[3];
                PrinterPartImage.sprite = PrinterPartImageOptions[3];
                break;
            case "Filament Guide":
                printStationAudio.clip = printStationAudioClips[4];
                PrinterPartImage.sprite = PrinterPartImageOptions[4];
                break;
            case "Build Plate":
                printStationAudio.clip = printStationAudioClips[5];
                PrinterPartImage.sprite = PrinterPartImageOptions[5];
                break;
            case "Build Platform":
                printStationAudio.clip = printStationAudioClips[6];
                PrinterPartImage.sprite = PrinterPartImageOptions[6];
                break;
            case "Z-Axis Rod":
                printStationAudio.clip = printStationAudioClips[7];
                PrinterPartImage.sprite = PrinterPartImageOptions[7];
                break;
            case "Power Switch":
                printStationAudio.clip = printStationAudioClips[8];
                PrinterPartImage.sprite = PrinterPartImageOptions[8];
                break;
            case "Filament Spool":
                printStationAudio.clip = printStationAudioClips[9];
                PrinterPartImage.sprite = PrinterPartImageOptions[9];
                break;
        }
        
        printStationAudio.Play();

        Button prevButton = ComponentScreenPrevBtn.GetComponent<Button>();
        Image prevImage = ComponentScreenPrevBtn.GetComponent<Image>();

        Button nextButton = ComponentScreenNextBtn.GetComponent<Button>();
        Image nextImage = ComponentScreenNextBtn.GetComponent<Image>();

        Button quizButton = ComponentScreenNextBtn.GetComponent<Button>();

        if (currentIndex == 0)
        {
            quizButton.gameObject.SetActive(false);
            prevButton.gameObject.SetActive(true);
            prevButton.interactable = false;
            prevImage.color = new Color(235, 235, 228);
            nextButton.gameObject.SetActive(true);
        }
        else if (currentIndex == numOfComponents - 1) {
            // nextButton.interactable = false;
            // nextImage.color = new Color(235, 235, 228);
            if (ComponentScreenNextBtn.activeInHierarchy) ComponentScreenNextBtn.SetActive(false);
            ComponentScreenQuizBtn.SetActive(true);
        }
        else
        {
            if (!prevButton.interactable)
            {
                prevButton.interactable = true;
                prevImage.color = ComponentScreenPrevBtnColor;
            }
            if (!nextButton.interactable)
            {
                nextButton.interactable = true;
                nextImage.color = ComponentScreenNextBtnColor;
            }
            if (!ComponentScreenNextBtn.activeInHierarchy)
            {
                ComponentScreenNextBtn.SetActive(true);
                ComponentScreenQuizBtn.SetActive(false);
            }
        }
    }

    public void ShowStartComponentsTutorialButton()
    {
        ComponentTutorialStartBtn.SetActive(true);
    }

    public void HideStartComponentsTutorialButton()
    {
        ComponentTutorialStartBtn.SetActive(false);
    }

    public void HandleTakeQuizButtonClick()
    {
        DescriptionCanvas.SetActive(false);
        QuizCanvas.SetActive(true);
    }

    public void HandleBackToLessonButtonClick()
    {
        QuizCanvas.SetActive(false);
        DescriptionCanvas.SetActive(true);
    }

    private void HandlePrinterPartsStationExit()
    {
        if (DescriptionCanvas.activeInHierarchy) DescriptionCanvas.SetActive(false);
        if (ComponentTutorialStartBtn.activeInHierarchy) ComponentTutorialStartBtn.SetActive(false);

    }
}
