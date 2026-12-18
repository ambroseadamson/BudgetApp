using Optional;
using System.Collections.Generic;

namespace BudgetMgrServiceLib.Models
{
    public record TransactionType(long Id, string TransType, string TypeName);

    public record TransactionName(long Id, string TransType, string Name);


    public record TransactionGroupCfg(long Id, string GroupName, string GroupType, IEnumerable<string> Names);

    public record UpdateTransactionName(long Id, string Name);

    public record GroupTypesCfgEx(
        IEnumerable<CreditTypeReference> CreditTypesOfInterest,
        IEnumerable<DebitTypeReference> DebitTypesOfInterest,
        IEnumerable<TransName> TransNames,
        IEnumerable<TransType> TransTypes,
        IEnumerable<TransGroupType> TransGroupTypes,
        IEnumerable<TransGroupReference> TransGroups,
        IEnumerable<TransNameReference> NameRefs
    );

    public record GroupUpdateSourceReferences(
        Option<IEnumerable<TransGroupReference>> TransGroupsToAdd,
        Option<IEnumerable<TransName>> TransNamesToAdd,
        Option<IEnumerable<long>> NameRefsToRemove,
        Option<IEnumerable<TransNameReference>> NameRefsToAdd
    );

    public record UpdatedGroupSources(
        IEnumerable<TransNameReference> UpdatedNameRefs,
        Option<IEnumerable<TransName>> UpdatedTransNames,
        IEnumerable<TransGroupReference> UpdatedTransGroups
    );

}