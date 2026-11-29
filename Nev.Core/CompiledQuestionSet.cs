// SPDX-License-Identifier: MIT
namespace Nev.Core;

/// <summary>
/// A snapshot of questions preprocessed for a specific <see cref="DecisionModel"/>.
/// </summary>
public sealed class CompiledQuestionSet
{
    private readonly CompiledQuestion[] _questions;
    private readonly IReadOnlyList<string> _ids;

    internal CompiledQuestionSet(object modelIdentity, CompiledQuestion[] questions)
    {
        ModelIdentity = modelIdentity;
        _questions = questions;
        _ids = Array.AsReadOnly(questions.Select(question => question.Id).ToArray());
    }

    /// <summary>Gets the number of questions in this compiled set.</summary>
    public int Count => _questions.Length;

    /// <summary>Gets the question IDs in insertion order.</summary>
    public IReadOnlyList<string> Ids => _ids;

    internal object ModelIdentity { get; }

    internal IReadOnlyList<CompiledQuestion> Questions => _questions;
}

/// <param name="PrefixIds">Token IDs for the compiled question and options, before state tokens are appended.</param>
/// <param name="Markers">Sequence positions of the option mask tokens used to read the model's option logits.</param>
internal sealed record CompiledQuestion(string Id, Question Question, int[] PrefixIds, int[] Markers);
