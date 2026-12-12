using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

[CreateAssetMenu(fileName = "QuestionDatabase", menuName = "Brain Maze/Question Database")]
public class QuestionDatabase : ScriptableObject
{
    [SerializeField] private List<QuestionData> questions = new List<QuestionData>();

    public IReadOnlyList<QuestionData> Questions => questions;

    // Replaces the list with 24 sample questions. Use once, when setting up.
    [ContextMenu("Load Sample Questions")]
    private void LoadSampleQuestions()
    {
#if UNITY_EDITOR
        Undo.RecordObject(this, "Load Sample Questions");
#endif
        questions.Clear();

        // Mathematics
        Add(QuestionCategory.Mathematics, QuestionDifficulty.Normal,
            "What is 12 x 8?", "86", "96", "106", "88", 1);
        Add(QuestionCategory.Mathematics, QuestionDifficulty.Normal,
            "What is 3 squared plus 4 squared?", "7", "14", "25", "49", 2);
        Add(QuestionCategory.Mathematics, QuestionDifficulty.Challenge,
            "What is the sum of the interior angles of a hexagon?",
            "540 degrees", "720 degrees", "900 degrees", "360 degrees", 1);

        // Science
        Add(QuestionCategory.Science, QuestionDifficulty.Normal,
            "Which planet is known as the Red Planet?",
            "Venus", "Jupiter", "Mars", "Mercury", 2);
        Add(QuestionCategory.Science, QuestionDifficulty.Normal,
            "Which gas do plants absorb from the air for photosynthesis?",
            "Oxygen", "Carbon dioxide", "Nitrogen", "Hydrogen", 1);
        Add(QuestionCategory.Science, QuestionDifficulty.Challenge,
            "What is the approximate speed of light in a vacuum?",
            "3,000 km per second", "30,000 km per second",
            "300,000 km per second", "3,000,000 km per second", 2);

        // English
        Add(QuestionCategory.English, QuestionDifficulty.Normal,
            "Which word means the same as 'happy'?",
            "Sad", "Angry", "Tired", "Joyful", 3);
        Add(QuestionCategory.English, QuestionDifficulty.Normal,
            "Which sentence is correct?",
            "She go to school every day.", "She goes to school every day.",
            "She going to school every day.", "She gone to school every day.", 1);
        Add(QuestionCategory.English, QuestionDifficulty.Challenge,
            "What is the past participle of the verb 'write'?",
            "Wrote", "Writed", "Written", "Writing", 2);

        // Information Technology
        Add(QuestionCategory.InformationTechnology, QuestionDifficulty.Normal,
            "What does 'USB' stand for?",
            "Universal Serial Bus", "United System Board",
            "Unique Software Backup", "Universal Storage Block", 0);
        Add(QuestionCategory.InformationTechnology, QuestionDifficulty.Normal,
            "Which of these is an input device?",
            "Monitor", "Printer", "Speaker", "Keyboard", 3);
        Add(QuestionCategory.InformationTechnology, QuestionDifficulty.Challenge,
            "What does 'DNS' stand for?",
            "Digital Network Service", "Data Node Server",
            "Domain Name System", "Dynamic Name Security", 2);

        // Computer Science
        Add(QuestionCategory.ComputerScience, QuestionDifficulty.Normal,
            "How many bits are in one byte?", "4", "8", "16", "32", 1);
        Add(QuestionCategory.ComputerScience, QuestionDifficulty.Normal,
            "Which number system uses only the digits 0 and 1?",
            "Binary", "Decimal", "Octal", "Hexadecimal", 0);
        Add(QuestionCategory.ComputerScience, QuestionDifficulty.Challenge,
            "What is the binary number 1010 in decimal?", "8", "12", "14", "10", 3);

        // History
        Add(QuestionCategory.History, QuestionDifficulty.Normal,
            "Who was the first President of the United States?",
            "Abraham Lincoln", "Thomas Jefferson", "George Washington", "John Adams", 2);
        Add(QuestionCategory.History, QuestionDifficulty.Normal,
            "In which year did World War II end?",
            "1918", "1939", "1950", "1945", 3);
        Add(QuestionCategory.History, QuestionDifficulty.Challenge,
            "In which year did the Berlin Wall fall?",
            "1961", "1989", "1975", "1991", 1);

        // Geography
        Add(QuestionCategory.Geography, QuestionDifficulty.Normal,
            "What is the largest ocean on Earth?",
            "Pacific Ocean", "Atlantic Ocean", "Indian Ocean", "Arctic Ocean", 0);
        Add(QuestionCategory.Geography, QuestionDifficulty.Normal,
            "On which continent is the Sahara Desert?",
            "Asia", "Australia", "Africa", "South America", 2);
        Add(QuestionCategory.Geography, QuestionDifficulty.Challenge,
            "What is the capital city of Australia?",
            "Sydney", "Melbourne", "Perth", "Canberra", 3);

        // General Knowledge
        Add(QuestionCategory.GeneralKnowledge, QuestionDifficulty.Normal,
            "How many days are there in a leap year?",
            "365", "366", "364", "367", 1);
        Add(QuestionCategory.GeneralKnowledge, QuestionDifficulty.Normal,
            "Which animal is called the 'King of the Jungle'?",
            "Lion", "Tiger", "Elephant", "Gorilla", 0);
        Add(QuestionCategory.GeneralKnowledge, QuestionDifficulty.Challenge,
            "Who painted the Mona Lisa?",
            "Michelangelo", "Raphael", "Leonardo da Vinci", "Pablo Picasso", 2);

#if UNITY_EDITOR
        EditorUtility.SetDirty(this);
        AssetDatabase.SaveAssets();
#endif
        Debug.Log("QuestionDatabase: loaded " + questions.Count + " sample questions.");
    }

    private void Add(QuestionCategory category, QuestionDifficulty difficulty,
        string question, string a, string b, string c, string d, int correctIndex)
    {
        QuestionData data = new QuestionData();
        data.category = category;
        data.difficulty = difficulty;
        data.questionText = question;
        data.answers = new[] { a, b, c, d };
        data.correctAnswerIndex = correctIndex;
        questions.Add(data);
    }
}