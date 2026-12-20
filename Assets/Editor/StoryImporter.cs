using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

public class StoryImporter  //ai assisted in the helper functions and editor functions
{
    private const string StoryFolder = "Assets/Stories";
    private const string DialoguesFolder = "Assets/Dialogues/Imported";

    [MenuItem("VisualNovel/Import Story")]
    public static void Import()
    {
        string path = PickFile();
        if (path == null) return;

        List<StoryRow> rows = new StoryReader().ReadRows(path);
        if (rows.Count == 0)
        {
            Debug.LogError("Import stopped: no rows found.");
            return;
        }

        Dictionary<string, Character> characters = LoadCharacters();
        List<string> sceneOrder = new List<string>();
        Dictionary<string, List<StoryRow>> scenes = GroupByScene(rows, sceneOrder);
        Dictionary<string, Dialogue> dialogues = CreateEmptyDialogues(sceneOrder);

        foreach (string sceneName in sceneOrder)
        {
            FillDialogue(dialogues[sceneName], scenes[sceneName], dialogues, characters);
        }

        CreateStory(dialogues, sceneOrder);
        SaveAssets();

        Debug.Log($"Imported {sceneOrder.Count} scenes from {rows.Count} rows.");
    }


    //finding and choosing teh tsv
    private static string PickFile()
    {
        string path = EditorUtility.OpenFilePanel("Pick the exported story file", "Assets", "tsv,txt");
        if (string.IsNullOrEmpty(path)) return null;
        return path;
    }

    //finds teh path ti characters in the project to get the actual object
    private static Dictionary<string, Character> LoadCharacters()
    {
        Dictionary<string, Character> result =
            new Dictionary<string, Character>(StringComparer.OrdinalIgnoreCase);

        foreach (string guid in AssetDatabase.FindAssets("t:Character")) // gets teh gloabl unique identifier of objects of type character
        {
            string assetPath = AssetDatabase.GUIDToAssetPath(guid);
            Character character = AssetDatabase.LoadAssetAtPath<Character>(assetPath);
            result[character.name] = character; //connects every charcter to teh catual character object
        }

        return result;
    }

    // groups rows by scene name: every row with the same scene name goes into the same list,
    // and each list keeps the rows in sheet order.
    // sceneOrder records scene names in the order they first appear
    private static Dictionary<string, List<StoryRow>> GroupByScene(List<StoryRow> rows, List<string> sceneOrder)
    {
        // scene name -> all the rows of that scene (ignores capitalization: "Intro" == "intro")
        Dictionary<string, List<StoryRow>> scenes =
            new Dictionary<string, List<StoryRow>>(StringComparer.OrdinalIgnoreCase);

        foreach (StoryRow row in rows)
        {
            string scene = row.GetScene();

            // first time we see this scene name: make its list and remember its position in the order
            if (!scenes.ContainsKey(scene))
            {
                scenes[scene] = new List<StoryRow>();
                sceneOrder.Add(scene);
            }

            // add the row to its scene's list (rows are added top to bottom to keep the order)
            scenes[scene].Add(row);
        }

        return scenes;
    }


    // every scene gets an empty Dialogue first so goesto links have something to point at
    private static Dictionary<string, Dialogue> CreateEmptyDialogues(IEnumerable<string> sceneNames)
    {
        Directory.CreateDirectory(DialoguesFolder);

        Dictionary<string, Dialogue> dialogues =
            new Dictionary<string, Dialogue>(StringComparer.OrdinalIgnoreCase);

        foreach (string sceneName in sceneNames)
        {
            dialogues[sceneName] = GetOrCreate<Dialogue>($"{DialoguesFolder}/{sceneName}.asset");
        }

        return dialogues;
    }


    //fill out the scene
    private static void FillDialogue(Dialogue dialogue, List<StoryRow> sceneRows,
        Dictionary<string, Dialogue> dialogues, Dictionary<string, Character> characters)
    {
        List<DialogueLine> lines = new List<DialogueLine>();
        List<Choice> choices = new List<Choice>();

        foreach (StoryRow row in sceneRows)
        {
            if (IsChoice(row))
            {
                Choice choice = BuildChoice(row, dialogues);
                if (choice != null) choices.Add(choice);
            }
            else
            {
                lines.Add(BuildLine(row, characters));
            }
        }

        dialogue.SetLines(lines);
        dialogue.SetChoices(choices);
        dialogue.SetNextDialogue(FindNextDialogue(sceneRows, dialogues));
    }

    private static bool IsChoice(StoryRow row)
    {
        return row.GetCharacter().Equals("CHOICE", StringComparison.OrdinalIgnoreCase);
    }

    private static DialogueLine BuildLine(StoryRow row, Dictionary<string, Character> characters)
    {
        Character character = FindCharacter(row, characters);
        return new DialogueLine(character, row.GetExpression(), row.GetText());
    }

    private static Choice BuildChoice(StoryRow row, Dictionary<string, Dialogue> dialogues)
    {
        Dialogue target = FindDialogue(row, dialogues);
        if (target == null) return null;

        return new Choice(row.GetText(), target);
    }

    // The next dialogue comes from GoesTo on the scene's last row, unless the scene has choices
    private static Dialogue FindNextDialogue(List<StoryRow> sceneRows, Dictionary<string, Dialogue> dialogues)
    {
        StoryRow lastRow = sceneRows[sceneRows.Count - 1];

        if (IsChoice(lastRow) || lastRow.GetGoesTo() == "") return null;

        return FindDialogue(lastRow, dialogues);
    }

    // ai assited lookup functions

    private static Character FindCharacter(StoryRow row, Dictionary<string, Character> characters)
    {
        string name = row.GetCharacter();
        if (name == "") return null; // narrator line

        if (characters.TryGetValue(name, out Character character)) return character;

        Debug.LogWarning($"Row {row.GetNumber()}: no Character asset named '{name}'");
        return null;
    }

    private static Dialogue FindDialogue(StoryRow row, Dictionary<string, Dialogue> dialogues)
    {
        string name = row.GetGoesTo();

        if (dialogues.TryGetValue(name, out Dialogue dialogue)) return dialogue;

        Debug.LogWarning($"Row {row.GetNumber()}: no scene named '{name}'");
        return null;
    }

    // ai assisted editor functions

    private static void CreateStory(Dictionary<string, Dialogue> dialogues, List<string> sceneOrder)
    {
        Story story = GetOrCreate<Story>($"{StoryFolder}/Story.asset");

        List<Dialogue> ordered = new List<Dialogue>();
        foreach (string sceneName in sceneOrder)
        {
            ordered.Add(dialogues[sceneName]);
        }
        story.SetDialogues(ordered);
        EditorUtility.SetDirty(story);
    }

    private static void SaveAssets()
    {
        foreach (string guid in AssetDatabase.FindAssets("t:Dialogue", new[] { DialoguesFolder }))
        {
            string assetPath = AssetDatabase.GUIDToAssetPath(guid);
            EditorUtility.SetDirty(AssetDatabase.LoadAssetAtPath<Dialogue>(assetPath));
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
    }

    private static T GetOrCreate<T>(string assetPath) where T : ScriptableObject
    {
        T asset = AssetDatabase.LoadAssetAtPath<T>(assetPath);

        if (asset == null)
        {
            asset = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(asset, assetPath);
        }

        return asset;
    }
}