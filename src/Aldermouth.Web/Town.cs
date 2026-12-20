using Aldermouth.Web.Data;

namespace Aldermouth.Web;

/// <summary>What the numbered map needs: every subject, and the ids of those whose buildings are lit.</summary>
public record Town(IReadOnlyList<Subject> Subjects, IReadOnlySet<string> Lit);
