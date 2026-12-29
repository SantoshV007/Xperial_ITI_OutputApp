using System;
using System.Collections;
using TMPro;
using UnityEngine;

[ExecuteInEditMode]
public class Obj3_AnimationEvents : MonoBehaviour
{
    private Obj3_Level1_PlayerController player;
    AudioSource soundEffectSource = null;
    AudioSource NoiseSoundEffectSource = null;
    AudioLibrary audioLibrary_S3;

    private void Start()
    {

        FindCustom findCustom = new FindCustom();
        soundEffectSource = findCustom.findFirstGameObjectFromActiveScene("soundEffectAudiosource").GetComponent<AudioSource>();
        NoiseSoundEffectSource = findCustom.findFirstGameObjectFromActiveScene("NoiseSoundEffectSource").GetComponent<AudioSource>();
        audioLibrary_S3 = UnityEngine.Object.FindFirstObjectByType<AudioLibrary>();
        player = UnityEngine.Object.FindFirstObjectByType<Obj3_Level1_PlayerController>();

    }


    public void PlayRegulatorSound()
    {

        StartCoroutine(Regulatorsound());

    }

    private IEnumerator Regulatorsound()
    {
        AudioClip audioClip = null;
        float waitTime = 0f;
        foreach (AudioClip c in player.SoundEffectClips)
        {
            if (c.name == "FanRegulatorSingle")
            {
                audioClip = c;
            }
        }
        soundEffectSource.clip = audioClip; /// Added time for showing fan moving with noise.
        waitTime = soundEffectSource.clip.length;
        soundEffectSource.Play();
        yield return new WaitForSeconds(waitTime);
        soundEffectSource.clip = null;
    }
    public void NoiseSound()
    {
        StartCoroutine(playNoiseSound());
    }
    private IEnumerator playNoiseSound()
    {
        AudioClip audioClip = null;
        float waitTime = 0f;
        foreach (AudioClip c in player.SoundEffectClips)
        {
            if (c.name == "old-fan-sound")
            {
                audioClip = c;
            }
        }
        NoiseSoundEffectSource.clip = audioClip; /// Added time for showing fan moving with noise.
        waitTime = NoiseSoundEffectSource.clip.length;
        NoiseSoundEffectSource.Play();
        yield return new WaitForSeconds(waitTime);
        NoiseSoundEffectSource.clip = null;
    }


    public void ClickSound()
    {

        StartCoroutine(playClickSound());

    }

    private IEnumerator playClickSound()
    {
        soundEffectSource.clip = null;
        AudioClip audioClip = null;
        float waitTime = 0f;
        foreach (AudioClip c in player.SoundEffectClips)
        {
            if (c.name == "button_click_bright")
            {
                audioClip = c;
            }
        }
        soundEffectSource.clip = audioClip; /// Added time for showing fan moving with noise.
        waitTime = soundEffectSource.clip.length;
        soundEffectSource.Play();
        yield return new WaitForSeconds(waitTime);
        //soundEffectSource.clip = null;
    }

    public void WrongAnswerSound()
    {

        StartCoroutine(playWrongAnswerSound());

    }

    private IEnumerator playWrongAnswerSound()
    {
        soundEffectSource.clip = null;
        AudioClip audioClip = null;
        float waitTime = 0f;
        foreach (AudioClip c in player.SoundEffectClips)
        {
            if (c.name == "WrongAnswer2")
            {
                audioClip = c;
            }
        }
        soundEffectSource.clip = audioClip; /// Added time for showing fan moving with noise.
        waitTime = soundEffectSource.clip.length;
        soundEffectSource.Play();
        yield return new WaitForSeconds(3f);
        //soundEffectSource.clip = null;
    }

    public void SwitchSound()
    {

        StartCoroutine(playSwitchSound());

    }

    private IEnumerator playSwitchSound()
    {
        AudioClip audioClip = null;
        float waitTime = 0f;
        foreach (AudioClip c in player.SoundEffectClips)
        {
            if (c.name == "FanSwitch-3")
            {
                audioClip = c;
            }
        }
        soundEffectSource.clip = audioClip; /// Added time for showing fan moving with noise.
        waitTime = soundEffectSource.clip.length;
        soundEffectSource.Play();
        yield return new WaitForSeconds(waitTime);
        soundEffectSource.clip = null;
    }

    public void reduceMeasurement()
    {
        FindCustom findCustom = new FindCustom();
        TextMeshProUGUI blade3MeasurementText = findCustom.findFirstGameObjectFromActiveScene("Blade 3 Measurement").GetComponent<TextMeshProUGUI>();
        blade3MeasurementText.text = (Convert.ToInt32(blade3MeasurementText.text) - 2).ToString();
    }

    public void increaseMeasurement()
    {
        FindCustom findCustom = new FindCustom();
        TextMeshProUGUI blade3MeasurementText = findCustom.findFirstGameObjectFromActiveScene("Blade 3 Measurement").GetComponent<TextMeshProUGUI>();
        blade3MeasurementText.text = (Convert.ToInt32(blade3MeasurementText.text) + 2).ToString();
    }

    public void reduceMeasurementQuestion()
    {
        FindCustom findCustom = new FindCustom();
        TextMeshProUGUI blade3MeasurementText = findCustom.findFirstGameObjectFromActiveScene("Blade 3 Measurement Question").GetComponent<TextMeshProUGUI>();
        blade3MeasurementText.text = (Convert.ToInt32(blade3MeasurementText.text) - 2).ToString();
    }

    public void increaseMeasurementQuestion()
    {
        FindCustom findCustom = new FindCustom();
        TextMeshProUGUI blade3MeasurementText = findCustom.findFirstGameObjectFromActiveScene("Blade 3 Measurement Question").GetComponent<TextMeshProUGUI>();
        blade3MeasurementText.text = (Convert.ToInt32(blade3MeasurementText.text) + 2).ToString();
    }

    public void resetMeasurement()
    {
        FindCustom findCustom = new FindCustom();
        TextMeshProUGUI blade3MeasurementText = findCustom.findFirstGameObjectFromActiveScene("Blade 3 Measurement").GetComponent<TextMeshProUGUI>();
        blade3MeasurementText.text = "28";
    }

    public void resetMeasurementQuestion()
    {
        FindCustom findCustom = new FindCustom();
        TextMeshProUGUI blade3MeasurementText = findCustom.findFirstGameObjectFromActiveScene("Blade 3 Measurement Question").GetComponent<TextMeshProUGUI>();
        blade3MeasurementText.text = "28";
    }

    public void fixedMeasurementQuestion()
    {
        FindCustom findCustom = new FindCustom();
        TextMeshProUGUI blade3MeasurementText = findCustom.findFirstGameObjectFromActiveScene("Blade 3 Measurement Question").GetComponent<TextMeshProUGUI>();
        blade3MeasurementText.text = "20";
    }

    public void moveBlade()
    {
        StartCoroutine(moveBladeCoroutine());
    }

    public void moveBladeDown()
    {
        StartCoroutine(moveBladeDownCoroutine());
    }

    public void moveBladeQuestion()
    {
        StartCoroutine(moveBladeQuestionCoroutine());
    }

    public void moveBladeDownQuestion()
    {
        StartCoroutine(moveBladeDownQuestionCoroutine());
    }

    public void resetBlade()
    {
        GameObject BentBlade;
        FindCustom findCustom = new FindCustom();
        BentBlade = findCustom.findFirstGameObjectFromActiveScene("pakha_02_Bend_Main");
        BentBlade.transform.localEulerAngles = new Vector3(BentBlade.transform.localEulerAngles.x, BentBlade.transform.localEulerAngles.y, -16f);
    }

    public void fixedBlade()
    {
        GameObject BentBlade;
        FindCustom findCustom = new FindCustom();
        BentBlade = findCustom.findFirstGameObjectFromActiveScene("pakha_02_Bend_Main");
        BentBlade.transform.localEulerAngles = new Vector3(BentBlade.transform.localEulerAngles.x, BentBlade.transform.localEulerAngles.y, 0f);
    }

    public void enableFixedBlade()
    {
        GameObject BentBlade;
        GameObject BentBladeObject;
        GameObject FixedBladeObject;
        FindCustom findCustom = new FindCustom();
        BentBlade = findCustom.findFirstGameObjectFromActiveScene("pakha_02_Bend_Main");
        BentBladeObject = findCustom.findFirstGameObjectFromActiveScene("pakha_02_Bend");
        FixedBladeObject = findCustom.findFirstGameObjectFromActiveScene("pakha_02 BladeBendFixedCorrect");
        BentBlade.transform.localEulerAngles = new Vector3(BentBlade.transform.localEulerAngles.x, BentBlade.transform.localEulerAngles.y, 0f);
        BentBladeObject.SetActive(false);
        FixedBladeObject.SetActive(true);

    }

    public void enableBentBlade()
    {
        GameObject BentBlade;
        GameObject BentBladeObject;
        GameObject FixedBladeObject;
        FindCustom findCustom = new FindCustom();
        BentBlade = findCustom.findFirstGameObjectFromActiveScene("pakha_02_Bend_Main");
        BentBladeObject = findCustom.findFirstGameObjectFromActiveScene("pakha_02_Bend");
        FixedBladeObject = findCustom.findFirstGameObjectFromActiveScene("pakha_02 BladeBendFixedCorrect");
        BentBlade.transform.localEulerAngles = new Vector3(BentBlade.transform.localEulerAngles.x, BentBlade.transform.localEulerAngles.y, -16f);
        BentBladeObject.SetActive(true);
        FixedBladeObject.SetActive(false);

    }

    IEnumerator moveBladeCoroutine()
    {
        GameObject BentBlade;
        GameObject BentBladeObject;
        GameObject FixedBlade;
        GameObject bendArrow;
        GameObject blade3MeasurementBG;

        FindCustom findCustom = new FindCustom();
        BentBlade = findCustom.findFirstGameObjectFromActiveScene("pakha_02_Bend_Main");
        BentBladeObject = findCustom.findFirstGameObjectFromActiveScene("pakha_02_Bend");
        FixedBlade = findCustom.findFirstGameObjectFromActiveScene("pakha_02 BladeBendFixedCorrect");
        bendArrow = findCustom.findFirstGameObjectFromActiveScene("Arrow BladeBendFixed");
        blade3MeasurementBG = findCustom.findFirstGameObjectFromActiveScene("Blade 3 MeasurementBG");

        float startRotation = BentBlade.transform.localEulerAngles.z;
        float endRotation = BentBlade.transform.localEulerAngles.z + 4f;
        float duration = 1f;
        float t = 0.0f;

        bendArrow.gameObject.SetActive(false);
        bendArrow.gameObject.SetActive(true);

        while (t < duration)
        {
            t += Time.deltaTime;
            float rotation = Mathf.Lerp(startRotation, endRotation, t / duration);
            BentBlade.transform.localEulerAngles = new Vector3(BentBlade.transform.localEulerAngles.x, BentBlade.transform.localEulerAngles.y, rotation);
            yield return null;
        }

        blade3MeasurementBG.SetActive(false);
        blade3MeasurementBG.SetActive(true);
        yield return new WaitForSeconds(0.2f);
        blade3MeasurementBG.SetActive(false);
        yield return new WaitForSeconds(0.1f);
        blade3MeasurementBG.SetActive(false);
        blade3MeasurementBG.SetActive(true);
        yield return new WaitForSeconds(0.2f);
        blade3MeasurementBG.SetActive(false);

    }

    IEnumerator moveBladeDownCoroutine()
    {
        GameObject BentBlade;
        GameObject BentBladeObject;
        GameObject FixedBlade;
        GameObject bendArrow;
        GameObject blade3MeasurementBG;

        FindCustom findCustom = new FindCustom();
        BentBlade = findCustom.findFirstGameObjectFromActiveScene("pakha_02_Bend_Main");
        BentBladeObject = findCustom.findFirstGameObjectFromActiveScene("pakha_02_Bend");
        FixedBlade = findCustom.findFirstGameObjectFromActiveScene("pakha_02 BladeBendFixedCorrect");
        bendArrow = findCustom.findFirstGameObjectFromActiveScene("ArrowDown BladeBendFixed");
        blade3MeasurementBG = findCustom.findFirstGameObjectFromActiveScene("Blade 3 MeasurementBG");

        float startRotation = BentBlade.transform.localEulerAngles.z;
        float endRotation = BentBlade.transform.localEulerAngles.z - 4f;
        float duration = 1f;
        float t = 0.0f;

        bendArrow.gameObject.SetActive(false);
        bendArrow.gameObject.SetActive(true);

        while (t < duration)
        {
            t += Time.deltaTime;
            float rotation = Mathf.Lerp(startRotation, endRotation, t / duration);
            BentBlade.transform.localEulerAngles = new Vector3(BentBlade.transform.localEulerAngles.x, BentBlade.transform.localEulerAngles.y, rotation);
            yield return null;
        }

        blade3MeasurementBG.SetActive(false);
        blade3MeasurementBG.SetActive(true);
        yield return new WaitForSeconds(0.2f);
        blade3MeasurementBG.SetActive(false);
        yield return new WaitForSeconds(0.1f);
        blade3MeasurementBG.SetActive(false);
        blade3MeasurementBG.SetActive(true);
        yield return new WaitForSeconds(0.2f);
        blade3MeasurementBG.SetActive(false);

    }

    IEnumerator moveBladeQuestionCoroutine()
    {
        GameObject BentBlade;
        GameObject BentBladeObject;
        GameObject FixedBlade;
        GameObject bendArrow;
        GameObject blade3MeasurementBG;

        FindCustom findCustom = new FindCustom();
        BentBlade = findCustom.findFirstGameObjectFromActiveScene("pakha_02_Bend_Main");
        BentBladeObject = findCustom.findFirstGameObjectFromActiveScene("pakha_02_Bend");
        FixedBlade = findCustom.findFirstGameObjectFromActiveScene("pakha_02 BladeBendFixedCorrect");
        bendArrow = findCustom.findFirstGameObjectFromActiveScene("Arrow BladeBendFixed");
        blade3MeasurementBG = findCustom.findFirstGameObjectFromActiveScene("Blade 3 MeasurementBG Question");

        float startRotation = BentBlade.transform.localEulerAngles.z;
        float endRotation = BentBlade.transform.localEulerAngles.z + 4f;
        float duration = 1f;
        float t = 0.0f;

        bendArrow.gameObject.SetActive(false);
        bendArrow.gameObject.SetActive(true);

        while (t < duration)
        {
            t += Time.deltaTime;
            float rotation = Mathf.Lerp(startRotation, endRotation, t / duration);
            BentBlade.transform.localEulerAngles = new Vector3(BentBlade.transform.localEulerAngles.x, BentBlade.transform.localEulerAngles.y, rotation);
            yield return null;
        }

        blade3MeasurementBG.SetActive(false);
        blade3MeasurementBG.SetActive(true);
        yield return new WaitForSeconds(0.2f);
        blade3MeasurementBG.SetActive(false);
        yield return new WaitForSeconds(0.1f);
        blade3MeasurementBG.SetActive(false);
        blade3MeasurementBG.SetActive(true);
        yield return new WaitForSeconds(0.2f);
        blade3MeasurementBG.SetActive(false);

    }

    IEnumerator moveBladeDownQuestionCoroutine()
    {
        GameObject BentBlade;
        GameObject BentBladeObject;
        GameObject FixedBlade;
        GameObject bendArrow;
        GameObject blade3MeasurementBG;

        FindCustom findCustom = new FindCustom();
        BentBlade = findCustom.findFirstGameObjectFromActiveScene("pakha_02_Bend_Main");
        BentBladeObject = findCustom.findFirstGameObjectFromActiveScene("pakha_02_Bend");
        FixedBlade = findCustom.findFirstGameObjectFromActiveScene("pakha_02 BladeBendFixedCorrect");
        bendArrow = findCustom.findFirstGameObjectFromActiveScene("ArrowDown BladeBendFixed");
        blade3MeasurementBG = findCustom.findFirstGameObjectFromActiveScene("Blade 3 MeasurementBG Question");

        float startRotation = BentBlade.transform.localEulerAngles.z;
        float endRotation = BentBlade.transform.localEulerAngles.z - 4f;
        float duration = 1f;
        float t = 0.0f;

        bendArrow.gameObject.SetActive(false);
        bendArrow.gameObject.SetActive(true);

        while (t < duration)
        {
            t += Time.deltaTime;
            float rotation = Mathf.Lerp(startRotation, endRotation, t / duration);
            BentBlade.transform.localEulerAngles = new Vector3(BentBlade.transform.localEulerAngles.x, BentBlade.transform.localEulerAngles.y, rotation);
            yield return null;
        }

        blade3MeasurementBG.SetActive(false);
        blade3MeasurementBG.SetActive(true);
        yield return new WaitForSeconds(0.2f);
        blade3MeasurementBG.SetActive(false);
        yield return new WaitForSeconds(0.1f);
        blade3MeasurementBG.SetActive(false);
        blade3MeasurementBG.SetActive(true);
        yield return new WaitForSeconds(0.2f);
        blade3MeasurementBG.SetActive(false);

    }

    public void EnableInteractiveDirtOnBentFan()
    {
        FindCustom findCustom = new FindCustom();

        GameObject blade1Dirt = findCustom.findFirstGameObjectFromActiveScene("DirtParent1_Interactive");
        GameObject blade2Dirt = findCustom.findFirstGameObjectFromActiveScene("DirtParent2_Interactive");
        GameObject blade3Dirt = findCustom.findFirstGameObjectFromActiveScene("DirtParent3_Interactive");

        Color tmp = blade1Dirt.transform.GetChild(0).gameObject.GetComponent<SpriteRenderer>().color;
        tmp.a = 1f;
        blade1Dirt.transform.GetChild(0).gameObject.GetComponent<SpriteRenderer>().color = tmp;

        tmp = blade1Dirt.transform.GetChild(1).gameObject.GetComponent<SpriteRenderer>().color;
        tmp.a = 1f;
        blade1Dirt.transform.GetChild(1).gameObject.GetComponent<SpriteRenderer>().color = tmp;


        tmp = blade2Dirt.transform.GetChild(0).gameObject.GetComponent<SpriteRenderer>().color;
        tmp.a = 1f;
        blade2Dirt.transform.GetChild(0).gameObject.GetComponent<SpriteRenderer>().color = tmp;

        tmp = blade2Dirt.transform.GetChild(1).gameObject.GetComponent<SpriteRenderer>().color;
        tmp.a = 1f;
        blade2Dirt.transform.GetChild(1).gameObject.GetComponent<SpriteRenderer>().color = tmp;


        tmp = blade3Dirt.transform.GetChild(0).gameObject.GetComponent<SpriteRenderer>().color;
        tmp.a = 1f;
        blade3Dirt.transform.GetChild(0).gameObject.GetComponent<SpriteRenderer>().color = tmp;

        tmp = blade3Dirt.transform.GetChild(1).gameObject.GetComponent<SpriteRenderer>().color;
        tmp.a = 1f;
        blade3Dirt.transform.GetChild(1).gameObject.GetComponent<SpriteRenderer>().color = tmp;

        blade1Dirt.SetActive(true);
        blade2Dirt.SetActive(true);
        blade3Dirt.SetActive(true);

    }

    public void enableInteractiveRuler()
    {
        GameObject rulerInteractive;
        FindCustom findCustom = new FindCustom();
        rulerInteractive = findCustom.findFirstGameObjectFromActiveScene("Ruler Main ToolBox");
        rulerInteractive.SetActive(true);
    }

    public void disbleInteractiveRuler()
    {
        GameObject rulerInteractive;
        FindCustom findCustom = new FindCustom();
        rulerInteractive = findCustom.findFirstGameObjectFromActiveScene("Ruler Main ToolBox");
        rulerInteractive.SetActive(false);

    }
}
