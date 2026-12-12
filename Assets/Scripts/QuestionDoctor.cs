using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

public class QuestionDoctor : MonoBehaviour
{
    private QuestionManager questionManager;

    private void Start()
    {
        List<string> problems = new List<string>();

        CheckTiles(problems);
        CheckManagers(problems);
        CheckUi(problems);

        if (problems.Count == 0)
        {
            Debug.Log("QuestionDoctor: all checks passed. Press Q or E to test the quiz.");
            return;
        }

        foreach (string problem in problems)
            Debug.LogWarning("QuestionDoctor: " + problem);

        Debug.LogError("QuestionDoctor found " + problems.Count +
            " problem(s). Read the yellow warnings above this line.");
    }

    private void Update()
    {
        if (questionManager == null || Keyboard.current == null) return;

        if (Keyboard.current.qKey.wasPressedThisFrame)
        {
            Debug.Log("QuestionDoctor: test key Q pressed.");
            questionManager.AskQuestion(QuestionDifficulty.Normal);
        }

        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            Debug.Log("QuestionDoctor: test key E pressed.");
            questionManager.AskQuestion(QuestionDifficulty.Challenge);
        }
    }

    private void CheckTiles(List<string> problems)
    {
        Tile[] tiles = FindObjectsByType<Tile>(FindObjectsSortMode.None);

        List<string> questionTiles = new List<string>();
        List<string> challengeTiles = new List<string>();

        foreach (Tile tile in tiles)
        {
            if (tile.Type == TileType.Question) questionTiles.Add(tile.name);
            if (tile.Type == TileType.Challenge) challengeTiles.Add(tile.name);
        }

        questionTiles.Sort(string.CompareOrdinal);
        challengeTiles.Sort(string.CompareOrdinal);

        Debug.Log("QuestionDoctor: Question tiles = [" + string.Join(", ", questionTiles) +
            "], Challenge tiles = [" + string.Join(", ", challengeTiles) + "].");

        if (questionTiles.Count + challengeTiles.Count == 0)
        {
            problems.Add("No tile has the Tile Type Question or Challenge. Set it on " +
                "the tiles while the game is NOT running, then save the scene. " +
                "(Changes made in Play mode are lost when you stop.)");
        }

        if (tiles.Length > 0 && questionTiles.Count == tiles.Length)
        {
            problems.Add("Every tile is a Question tile. The Tile Type was probably " +
                "changed on the tile prefab. Set it back to Normal on the prefab, " +
                "then set the types on individual tiles in the scene.");
        }
    }

    private void CheckManagers(List<string> problems)
    {
        questionManager = FindFirstObjectByType<QuestionManager>();

        if (questionManager == null)
        {
            problems.Add("There is no QuestionManager in the scene (Managers > " +
                "QuestionManager with the Question Manager component).");
        }
        else
        {
            if (!questionManager.HasDatabase)
                problems.Add("QuestionManager: the Database slot is empty.");
            else if (questionManager.QuestionCount == 0)
                problems.Add("The QuestionDatabase is empty. Select it, use the " +
                    "component menu > Load Sample Questions, then File > Save Project.");

            if (!questionManager.HasQuizUI)
                problems.Add("QuestionManager cannot find a Quiz UI component.");
        }

        TurnManager turnManager = FindFirstObjectByType<TurnManager>();
        if (turnManager == null)
            problems.Add("There is no TurnManager in the scene.");
        else if (!turnManager.HasQuestionManager)
            problems.Add("TurnManager has no QuestionManager.");
    }

    private void CheckUi(List<string> problems)
    {
        QuizUI quizUI = FindFirstObjectByType<QuizUI>(FindObjectsInactive.Include);

        if (quizUI == null)
        {
            problems.Add("No Quiz UI component exists. Add it to GameCanvas.");
        }
        else if (!quizUI.IsReady)
        {
            problems.Add("The Quiz UI setup is incomplete. Read the red 'QuizUI:' " +
                "message in the Console.");
        }
        else
        {
            Canvas canvas = quizUI.PanelRoot.GetComponentInParent<Canvas>(true);

            if (canvas == null)
            {
                problems.Add("QuizPanel is not inside a Canvas.");
            }
            else
            {
                if (canvas.renderMode != RenderMode.ScreenSpaceOverlay)
                    problems.Add("The Canvas Render Mode is " + canvas.renderMode +
                        ". Set it to Screen Space - Overlay.");

                if (canvas.GetComponent<GraphicRaycaster>() == null)
                    problems.Add("The Canvas has no Graphic Raycaster, so buttons " +
                        "cannot be clicked.");
            }

            Transform panel = quizUI.PanelRoot.transform;
            if (panel.parent != null &&
                panel.GetSiblingIndex() < panel.parent.childCount - 1)
            {
                problems.Add("QuizPanel is not the last child of its parent, so " +
                    "other UI may draw on top of it. Drag it to the bottom of the " +
                    "list under GameCanvas.");
            }
        }

        EventSystem eventSystem = FindFirstObjectByType<EventSystem>();
        if (eventSystem == null)
        {
            problems.Add("There is no EventSystem in the scene, so buttons cannot " +
                "be clicked.");
        }
        else
        {
            if (eventSystem.GetComponent<InputSystemUIInputModule>() == null)
                problems.Add("The EventSystem has no Input System UI Input Module. " +
                    "Select it and click 'Replace with InputSystemUIInputModule'.");

            if (eventSystem.GetComponent<StandaloneInputModule>() != null)
                problems.Add("The EventSystem still has the old Standalone Input " +
                    "Module. Click 'Replace with InputSystemUIInputModule'.");
        }
    }
}