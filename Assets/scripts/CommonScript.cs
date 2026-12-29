using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CommonScript
{
    public static string Languagesstr = "hindi";
    public static TMP_FontAsset currentFont;
    public static issueType IssueType;
    public static Currentissue currentissue;
    public static bool isTraversal;
    public static Currentissue currentissue1;
    public static int NumberOfIssues;
    public static bool isLargeDemo;
    public static bool isBaseVoiceover;
    public static string issuename;
    public static bool CBStaticscenario;
    public static int Staticscenario;
    public static string URL = "https://api.arithmate.com/xperial/";

    public static string DismantleSelectPart;
    public static string DismantleFanCurrentAnimation;

    public static string blade3MeasurementRandomText;

}
public enum issueType
{
    Fan,
    CB,
    SPS
}

public enum Currentissue
{
    BURNT_MARKS,
    TRIPPED,
    OFF_POSITION_DUE_TO_OVERLOAD,
    BUZZING_SOUND,
    NO_ISSUES,

    Bent,
    Damage,
    Crack,
    Burn,
    BurnandCrack,
    BurnandBent,
    DamageandCrack,
    DamageandBent,
    CrackandBent,
    Default,

    FAN_SWITCH_NOT_WORKING,
    FAN_REGULATOR_NOT_WORKINNG,
    NO_POWER
}