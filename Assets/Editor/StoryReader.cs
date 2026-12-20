using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class StoryReader
{
    public List<StoryRow> ReadRows(string path)
    {
        List<StoryRow> rows = new List<StoryRow>();
        string[] fileRows = File.ReadAllText(path).Split('\n');

        for (int i = 1; i < fileRows.Length; i++) // row 0 is the header
        {
            string raw = fileRows[i];//.TrimEnd('\r');
            if (raw.Trim() == "") continue;

            string[] cols = raw.Split('\t'); //tab seperation

            int number = i + 1; //sheets dont do 0 based indexing
            string scene = GetColumn(cols, 0);

            if (scene == "")
            {
                Debug.LogWarning($"Row {number}: no scene name, row skipped");
                continue;
            }
            
            string character = GetColumn(cols, 1);
            string expression = GetColumn(cols, 2);
            string text = GetColumn(cols, 3);
            string goesTo = GetColumn(cols, 4);

            rows.Add(new StoryRow(number, scene, character, expression, text, goesTo));
        }

        return rows;
    }

    private string GetColumn(string[] cols, int n)
    {
        //makes sure teh col asked exist so no index out of range error is thrown
        if (n < cols.Length) return cols[n].Trim();
        return "";
    }
}