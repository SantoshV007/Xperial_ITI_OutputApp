using System;
using System.Collections;
using TMPro;
using UnityEngine;
/// <summary>
/// Handles animation events and sound/measurement logic for Level 2 fan blade bending scenario.
/// </summary>
public class Obj2_level2_AnimationEvents : MonoBehaviour
{
    private Obj2_Level2_PlayerController player;
    AudioSource soundEffectSource = null;
    AudioSource NoiseSoundEffectSource = null;
    AudioLibrary audioLibrary_S3;
    /// <summary>
    /// Initializes references to audio sources and player controller.
    /// </summary>
    private void Start()
    {

        FindCustom findCustom = new FindCustom();
        soundEffectSource = findCustom.findFirstGameObjectFromActiveScene("soundEffectAudiosource").GetComponent<AudioSource>();
        NoiseSoundEffectSource = findCustom.findFirstGameObjectFromActiveScene("NoiseSoundEffectSource").GetComponent<AudioSource>();
        audioLibrary_S3 = UnityEngine.Object.FindFirstObjectByType<AudioLibrary>();
        player = UnityEngine.Object.FindFirstObjectByType<Obj2_Level2_PlayerController>();

    }

    /// <summary>
    /// Plays the fan regulator sound effect.
    /// </summary>
    public void PlayRegulatorSound()
    {

        StartCoroutine(Regulatorsound());

    }
    /// <summary>
    /// Coroutine to play the regulator sound effect.
    /// </summary>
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
    /// <summary>
    /// Plays the old fan noise sound effect.
    /// </summary>
    public void NoiseSound()
    {
        StartCoroutine(playNoiseSound());
    }
    /// <summary>
    /// Coroutine to play the old fan noise sound effect.
    /// </summary>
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

    /// <summary>
    /// Plays the button click sound effect.
    /// </summary>
    public void ClickSound()
    {

        StartCoroutine(playClickSound());

    }
    /// <summary>
    /// Coroutine to play the button click sound effect.
    /// </summary>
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

    public void FanBladeCreakSound()
    {

        StartCoroutine(playFanBladeCreakSound());

    }

    private IEnumerator playFanBladeCreakSound()
    {
        AudioSource duplicateSoundEffectSource = null;
        AudioClip audioClip = null;
        float waitTime = 0f;
        foreach (AudioClip c in player.SoundEffectClips)
        {
            if (c.name == "FanBladeCreak")
            {
                audioClip = c;
            }
        }

        GameObject obj = GameObject.Instantiate(soundEffectSource.gameObject);
        obj.transform.parent = soundEffectSource.transform.parent;
        duplicateSoundEffectSource = obj.GetComponent<AudioSource>();
        duplicateSoundEffectSource.clip = audioClip;
        waitTime = duplicateSoundEffectSource.clip.length;
        duplicateSoundEffectSource.Play();
        
        yield return new WaitForSeconds(waitTime);

        if(duplicateSoundEffectSource != null)
        {
            Destroy(duplicateSoundEffectSource.gameObject);
        }
        //soundEffectSource.clip = null;
    }

    /// <summary>
    /// Plays the circuit breaker open sound effect.
    /// </summary>
    public void CBopenSound()
    {

        StartCoroutine(CBopenSounds());

    }
    /// <summary>
    /// Coroutine to play the circuit breaker open sound effect.
    /// </summary>
    private IEnumerator CBopenSounds()
    {
        soundEffectSource.clip = null;
        AudioClip audioClip = null;
        float waitTime = 0f;
        foreach (AudioClip c in player.SoundEffectClips)
        {
            if (c.name == "CBOpenSound")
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

    /// <summary>
    /// Plays the wrong answer sound effect.
    /// </summary>
    public void WrongAnswerSound()
    {
        StartCoroutine(playWrongAnswerSound());

    }
    /// <summary>
    /// Coroutine to play the wrong answer sound effect.
    /// </summary>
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
    /// <summary>
    /// Plays the fan switch sound effect.
    /// </summary>
    public void SwitchSound()
    {

        StartCoroutine(playSwitchSound());

    }
    /// <summary>
    /// Coroutine to play the fan switch sound effect.
    /// </summary>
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
    /// <summary>
    /// Decreases the displayed measurement value for Blade 3 by 2.
    /// </summary>
    public void reduceMeasurement()
    {
        FindCustom findCustom = new FindCustom();
        TextMeshProUGUI blade3MeasurementText = findCustom.findFirstGameObjectFromActiveScene("Blade 3 Measurement").GetComponent<TextMeshProUGUI>();
        blade3MeasurementText.text = (Convert.ToSingle(blade3MeasurementText.text) - 0.5).ToString();
        TextMeshProUGUI blade3MeasurementStaticText = findCustom.findFirstGameObjectFromActiveScene("blade3MeasurementStaticText").GetComponent<TextMeshProUGUI>();
        if (blade3MeasurementText.text == "20")
        {
            blade3MeasurementText.color = Color.black;
        }
        else
        {
            blade3MeasurementText.color = Color.red;
        }
        if (IsFloatOrInt(blade3MeasurementText.text))
        {
            blade3MeasurementStaticText.text = "Blade 3 =      cm";
        }
        else
        {
            blade3MeasurementStaticText.text = "Blade 3 =          cm";
        }
    }
    /// <summary>
    /// Increases the displayed measurement value for Blade 3 by 2.
    /// </summary>
    public void increaseMeasurement()
    {
        FindCustom findCustom = new FindCustom();
        TextMeshProUGUI blade3MeasurementText = findCustom.findFirstGameObjectFromActiveScene("Blade 3 Measurement").GetComponent<TextMeshProUGUI>();
        blade3MeasurementText.text = (Convert.ToSingle(blade3MeasurementText.text) + 0.5).ToString();
        TextMeshProUGUI blade3MeasurementStaticText = findCustom.findFirstGameObjectFromActiveScene("blade3MeasurementStaticText").GetComponent<TextMeshProUGUI>();
        if (blade3MeasurementText.text == "20")
        {
            blade3MeasurementText.color = Color.black;
        }
        else
        {
            blade3MeasurementText.color = Color.red;
        }
        if (IsFloatOrInt(blade3MeasurementText.text))
        {
            blade3MeasurementStaticText.text = "Blade 3 =      cm";
        }
        else
        {
            blade3MeasurementStaticText.text = "Blade 3 =          cm";
        }
    }
    /// <summary>
    /// Decreases the displayed measurement value for Blade 3 (question) by 2.
    /// </summary>
    public void reduceMeasurementQuestion()
    {
        FindCustom findCustom = new FindCustom();
        TextMeshProUGUI blade3MeasurementText = findCustom.findFirstGameObjectFromActiveScene("Blade 3 Measurement Question").GetComponent<TextMeshProUGUI>();
        blade3MeasurementText.text = (Convert.ToSingle(blade3MeasurementText.text) - 0.5).ToString();
        TextMeshProUGUI blade3MeasurementStaticText = findCustom.findFirstGameObjectFromActiveScene("blade3MeasurementStaticText").GetComponent<TextMeshProUGUI>();

        if (IsFloatOrInt(blade3MeasurementText.text))
        {
            blade3MeasurementStaticText.text = "Blade 3 =      cm";
        }
        else
        {
            blade3MeasurementStaticText.text = "Blade 3 =          cm";
        }
    }

    /// <summary>
    /// Increases the displayed measurement value for Blade 3 (question) by 2.
    /// </summary>
    public void increaseMeasurementQuestion()
    {
        FindCustom findCustom = new FindCustom();
        TextMeshProUGUI blade3MeasurementText = findCustom.findFirstGameObjectFromActiveScene("Blade 3 Measurement Question").GetComponent<TextMeshProUGUI>();
        blade3MeasurementText.text = (Convert.ToSingle(blade3MeasurementText.text) + 0.5).ToString();
        TextMeshProUGUI blade3MeasurementStaticText = findCustom.findFirstGameObjectFromActiveScene("blade3MeasurementStaticText").GetComponent<TextMeshProUGUI>();

        if (IsFloatOrInt(blade3MeasurementText.text))
        {
            blade3MeasurementStaticText.text = "Blade 3 =      cm";
        }
        else
        {
            blade3MeasurementStaticText.text = "Blade 3 =          cm";
        }
    }
    public bool IsFloatOrInt(string value)
    {
        int intValue;
        return Int32.TryParse(value, out intValue);
    }
    /// <summary>
    /// Resets the displayed measurement value for Blade 3 to 28.
    /// </summary>
    public void resetMeasurement()
    {
        FindCustom findCustom = new FindCustom();
        TextMeshProUGUI blade3MeasurementText = findCustom.findFirstGameObjectFromActiveScene("Blade 3 Measurement").GetComponent<TextMeshProUGUI>();
        blade3MeasurementText.text = "22";
    }
    /// <summary>
    /// Resets the displayed measurement value for Blade 3 (question) to 28.
    /// </summary>
    public void resetMeasurementQuestion()
    {
        FindCustom findCustom = new FindCustom();
        TextMeshProUGUI blade3MeasurementText = findCustom.findFirstGameObjectFromActiveScene("Blade 3 Measurement Question").GetComponent<TextMeshProUGUI>();
        blade3MeasurementText.text = "22";
        blade3MeasurementText.color = Color.red;
    }
    /// <summary>
    /// Sets the displayed measurement value for Blade 3 (question) to 20.
    /// </summary>
    public void fixedMeasurementQuestion()
    {
        FindCustom findCustom = new FindCustom();
        TextMeshProUGUI blade3MeasurementText = findCustom.findFirstGameObjectFromActiveScene("Blade 3 Measurement Question").GetComponent<TextMeshProUGUI>();
        blade3MeasurementText.text = "20";
        blade3MeasurementText.color = Color.black;
    }
    /// <summary>
    /// Animates the bent blade moving up.
    /// </summary>
    public void moveBlade()
    {
        StartCoroutine(moveBladeCoroutine());
    }
    /// <summary>
    /// Animates the bent blade moving down.
    /// </summary>
    public void moveBladeDown()
    {
        StartCoroutine(moveBladeDownCoroutine());
    }
    /// <summary>
    /// Animates the bent blade moving up (question context).
    /// </summary>
    public void moveBladeQuestion()
    {
        StartCoroutine(moveBladeQuestionCoroutine());
    }
    /// <summary>
    /// Animates the bent blade moving down (question context).
    /// </summary>
    public void moveBladeDownQuestion()
    {
        StartCoroutine(moveBladeDownQuestionCoroutine());
    }

    /// <summary>
    /// Resets the bent blade to its initial rotation.
    /// </summary>
    public void resetBlade()
    {
        GameObject BentBlade;
        FindCustom findCustom = new FindCustom();
        BentBlade = findCustom.findFirstGameObjectFromActiveScene("pakha_02_Bend_Main");
        BentBlade.transform.localEulerAngles = new Vector3(BentBlade.transform.localEulerAngles.x, BentBlade.transform.localEulerAngles.y, -16f);
    }
    /// <summary>
    /// Sets the bent blade to the fixed (straight) position.
    /// </summary>
    public void fixedBlade()
    {
        GameObject BentBlade;
        FindCustom findCustom = new FindCustom();
        BentBlade = findCustom.findFirstGameObjectFromActiveScene("pakha_02_Bend_Main");
        BentBlade.transform.localEulerAngles = new Vector3(BentBlade.transform.localEulerAngles.x, BentBlade.transform.localEulerAngles.y, 0f);
    }
    /// <summary>
    /// Enables the fixed blade visual and disables the bent blade visual.
    /// </summary>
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

    /// <summary>
    /// Enables the bent blade visual and disables the fixed blade visual.
    /// </summary>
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
    /// <summary>
    /// Coroutine to animate the bent blade moving up.
    /// </summary>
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
    /// <summary>
    /// Coroutine to animate the bent blade moving down.
    /// </summary>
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
    /// <summary>
    /// Coroutine to animate the bent blade moving up (question context).
    /// </summary>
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
    /// <summary>
    /// Coroutine to animate the bent blade moving down (question context).
    /// </summary>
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
    /// <summary>
    /// Enables interactive dirt visuals on all fan blades.
    /// </summary>
    public void EnableInteractiveDirtOnBentFan()
    {
        FindCustom findCustom = new FindCustom();

        GameObject blade1Dirt = findCustom.findFirstGameObjectFromActiveScene("DirtParent1_Interactive");
        GameObject blade2Dirt = findCustom.findFirstGameObjectFromActiveScene("DirtParent2_Interactive");
        GameObject blade3Dirt = findCustom.findFirstGameObjectFromActiveScene("DirtParent3_Interactives");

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

    /// <summary>
    /// Disables interactive dirt visuals on all fan blades.
    /// </summary>
    public void DisableInteractiveDirtOnBentFan()
    {
        FindCustom findCustom = new FindCustom();

        GameObject blade1Dirt = findCustom.findFirstGameObjectFromActiveScene("DirtParent1_Interactive");
        GameObject blade2Dirt = findCustom.findFirstGameObjectFromActiveScene("DirtParent2_Interactive");
        GameObject blade3Dirt = findCustom.findFirstGameObjectFromActiveScene("DirtParent3_Interactives");

        Color tmp = blade1Dirt.transform.GetChild(0).gameObject.GetComponent<SpriteRenderer>().color;
        tmp.a =0f;
        blade1Dirt.transform.GetChild(0).gameObject.GetComponent<SpriteRenderer>().color = tmp;

        tmp = blade1Dirt.transform.GetChild(1).gameObject.GetComponent<SpriteRenderer>().color;
        tmp.a = 0f;
        blade1Dirt.transform.GetChild(1).gameObject.GetComponent<SpriteRenderer>().color = tmp;


        tmp = blade2Dirt.transform.GetChild(0).gameObject.GetComponent<SpriteRenderer>().color;
        tmp.a = 0f;
        blade2Dirt.transform.GetChild(0).gameObject.GetComponent<SpriteRenderer>().color = tmp;

        tmp = blade2Dirt.transform.GetChild(1).gameObject.GetComponent<SpriteRenderer>().color;
        tmp.a = 0f;
        blade2Dirt.transform.GetChild(1).gameObject.GetComponent<SpriteRenderer>().color = tmp;


        tmp = blade3Dirt.transform.GetChild(0).gameObject.GetComponent<SpriteRenderer>().color;
        tmp.a = 0f;
        blade3Dirt.transform.GetChild(0).gameObject.GetComponent<SpriteRenderer>().color = tmp;

        tmp = blade3Dirt.transform.GetChild(1).gameObject.GetComponent<SpriteRenderer>().color;
        tmp.a = 0f;
        blade3Dirt.transform.GetChild(1).gameObject.GetComponent<SpriteRenderer>().color = tmp;

        blade1Dirt.SetActive(false);
        blade2Dirt.SetActive(false);
        blade3Dirt.SetActive(false);

    }
    /// <summary>
    /// Enables the interactive ruler tool.
    /// </summary>
    public void enableInteractiveRuler()
    {
        GameObject rulerInteractive;
        FindCustom findCustom = new FindCustom();
        rulerInteractive = findCustom.findFirstGameObjectFromActiveScene("Ruler Main ToolBox");
        rulerInteractive.SetActive(true);
    }
    /// <summary>
    /// Disables the interactive ruler tool.
    /// </summary>
    public void disbleInteractiveRuler()
    {
        GameObject rulerInteractive;
        FindCustom findCustom = new FindCustom();
        rulerInteractive = findCustom.findFirstGameObjectFromActiveScene("Ruler Main ToolBox");
        rulerInteractive.SetActive(false);

    }
}
