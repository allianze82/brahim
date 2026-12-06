using DwgDenetci.Core.Model;
using DwgDenetci.Core.Norms;
using DwgDenetci.Core.Rules;

namespace DwgDenetci.Core;

public sealed class RuleEngine
{
    private readonly IReadOnlyList<IRule> _rules;
    private readonly NormSet _norms;

    public RuleEngine(NormSet norms, IEnumerable<IRule>? rules = null)
    {
        _norms = norms;
        _rules = (rules ?? DefaultRules()).ToList();
    }

    public static IEnumerable<IRule> DefaultRules() => new IRule[]
    {
        new LayerRule(),
        new ZeroLengthLineRule(),
        new RoomDimensionRule(),
    };

    public IReadOnlyList<Finding> Run(DrawingSnapshot drawing)
    {
        var all = new List<Finding>();
        foreach (var rule in _rules)
        {
            try
            {
                all.AddRange(rule.Check(drawing, _norms));
            }
            catch (Exception ex)
            {
                // Bir kuralın çökmesi tüm denetimi durdurmasın.
                all.Add(new Finding(rule.Id, Severity.Orta, $"Qayda icra olunmadı: {ex.Message}"));
            }
        }
        return all.OrderBy(f => f.Severity).ThenBy(f => f.RuleId).ToList();
    }
}
