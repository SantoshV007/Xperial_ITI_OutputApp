using System;

namespace DesignPatterns.Quiz
{
    public enum SelectionType
    {
        Single,
        Multiple
    }

    public enum LayoutType
    {
        Default,
        ImageLeft,
        ImageRight,
        ImageTop,
        ImageBottom
    }

    public enum ImagePosition
    {
        Left,
        Right,
        Top,
        Bottom
    }

    public enum OptionsPosition
    {
        BelowQuestion,
        RightOfImage,
        LeftOfImage,
        BelowImage
    }

    public enum QuizState
    {
        Idle,
        ShowingQuestion,
        Answering,
        ShowingHint,
        ShowingFeedback,
        ScoreBoard
    }

    public enum AnswerResult
    {
        Correct,
        Incorrect,
        PartialCorrect
    }
}