using UnityEngine;

public enum QuestionCategory
{
    Mathematics,
    Science,
    English,
    InformationTechnology,
    ComputerScience,
    History,
    Geography,
    GeneralKnowledge
}

public enum QuestionDifficulty
{
    Normal,
    Challenge
}

[System.Serializable]
public class QuestionData
{
    public QuestionCategory category;
    public QuestionDifficulty difficulty;

    [TextArea(2, 4)]
    public string questionText;

    // Always exactly 4 answers.
    public string[] answers = new string[4];

    // 0 = first answer, 1 = second, 2 = third, 3 = fourth.
    [Range(0, 3)]
    public int correctAnswerIndex;
}

public static class QuestionCategoryNames
{
    public static string GetName(QuestionCategory category)
    {
        switch (category)
        {
            case QuestionCategory.InformationTechnology: return "Information Technology";
            case QuestionCategory.ComputerScience: return "Computer Science";
            case QuestionCategory.GeneralKnowledge: return "General Knowledge";
            default: return category.ToString();
        }
    }
}