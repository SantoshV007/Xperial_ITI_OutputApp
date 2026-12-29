using System;
using System.Collections.Generic;
using UnityEngine;

public class Test : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
}

public class Solution
{
    public int Reverse(int x)
    {

        if (x > int.MaxValue || x <= int.MinValue)
        {
            return 0;
        }

        bool isNegative = x < 0;

        string str;

        if (isNegative)
        {
            str = (-x).ToString();
        }
        else
        {
            str = x.ToString();
        }

        for (int i = 0; i < str.Length / 2; i++)
        {
            char temp = str[i];
            str = str.Remove(i, 1).Insert(i, str[str.Length - 1 - i].ToString());
            str = str.Remove(str.Length - 1 - i, 1).Insert(str.Length - 1 - i, temp.ToString());
        }

        if (isNegative)
        {
            str = "-" + str;
        }

        if (Int32.TryParse(str, out int result) == false)
        {
            return 0;
        }

        return result;

    }
}
