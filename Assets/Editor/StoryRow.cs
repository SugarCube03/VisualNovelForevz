
public class StoryRow
{
    private int number;
    private string scene;
    private string character;
    private string expression;
    private string text;
    private string goesTo;

    public StoryRow(int number, string scene, string character, string expression, string text, string goesTo)
    {
        this.number = number;
        this.scene = scene;
        this.character = character;
        this.expression = expression;
        this.text = text;
        this.goesTo = goesTo;
    }

    public int GetNumber() { return number; }
    public string GetScene() { return scene; }
    public string GetCharacter() { return character; }
    public string GetExpression() { return expression; }
    public string GetText() { return text; }
    public string GetGoesTo() { return goesTo; }
}