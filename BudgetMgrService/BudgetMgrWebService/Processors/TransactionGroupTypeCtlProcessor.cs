using BudgetMgrServiceLib.Models;
using BudgetMgrServiceLib.Processors;
using BudgetMgrWebService.Data;
using Microsoft.AspNetCore.Mvc;
using Optional;

namespace BudgetMgrWebService.Processors
{
    public static class TransactionGroupTypeCtlProcessor
    {
        // TODO: expose the following group types via the web service API, so that the front end
        // can obtain the relevant transactions based upon those types from the back end.

        public static IEnumerable<string> ToMiscTransNamesOfInterest(
            this IEnumerable<Transaction> transactions,
            TransactionContent content) =>
            transactions.ExcludeIncomeTransactions(content.IncomeGroupNames)
                        .ToMiscNamesOfInterest(TransactionGroupTypeProcessor.ExpenseTransGroupType, content.GroupTypeCfg);

        public static IEnumerable<string> ToKnownTransNamesOfInterest(
            this IEnumerable<Transaction> transactions,
            TransactionContent content) =>
            transactions.ExcludeIncomeTransactions(content.IncomeGroupNames)
                        .ToKnownNamesOfInterest(TransactionGroupTypeProcessor.ExpenseTransGroupType, content.GroupTypeCfg);

        public static GroupTypesCfgEx ToGroupTypeCfgEx(this DataStoreContext dbContext)
        {
            var fnTransNameToUpper = (TransName transName) => new TransName(transName.Id, transName.Name.ToUpper());
            return new GroupTypesCfgEx(
                dbContext.CreditTypeReference.ToArray(),
                dbContext.DebitTypeReference.ToArray(),
                dbContext.TransName.Select(fnTransNameToUpper).ToArray(),
                dbContext.TransType.ToArray(),
                dbContext.TransGroupType.ToArray(),
                dbContext.TransGroupReference.ToArray(),
                dbContext.TransNameReference.ToArray()
            );
        }

        public static IEnumerable<TransactionGroupCfg> ToTransactionGroupCfgs(this DataStoreContext dataStore, bool addMiscGroupType = true)
        {
            var content = dataStore.CreateTransactionContnent();
            var groups = content.GroupTypeCfg.ToTransNamesEx();
            if (addMiscGroupType == false)
            {
                return groups;
            }

            var miscGroup = new TransactionGroupCfg(
                groups.GenerateUniqueId(cfg => (int)cfg.Id),
                TransactionGroupTypeProcessor.MiscTransGroupType,
                TransactionGroupTypeProcessor.ExpenseTransGroupType,
                content.Transactions.ToMiscTransNamesOfInterest(content)
            ).AsCollection();
            return groups.Concat(miscGroup);
        }

        public static Task<ActionResult<IEnumerable<TransactionGroupCfg>>> ToTransactionGroupCfgsAsync(this DataStoreContext dataStore)
        {
            var transactionGroupCfgs = dataStore.ToTransactionGroupCfgs().ToArray();

            return (transactionGroupCfgs.Count() == 1)
                ? Task.FromResult<ActionResult<IEnumerable<TransactionGroupCfg>>>(new NotFoundResult())
                : Task.FromResult<ActionResult<IEnumerable<TransactionGroupCfg>>>(transactionGroupCfgs);
        }

        public static void UpdateGroupDataSource(this Tuple<GroupUpdateSourceReferences, UpdatedGroupSources> updateSourceReferences,
                                                 DataStoreContext dataStore)
        {
            updateSourceReferences.Item1.TransGroupsToAdd.MatchSome(groupsToAdd => dataStore.TransGroupReference.AddRange(groupsToAdd));

            updateSourceReferences.Item1.TransNamesToAdd.MatchSome(namesToAdd => dataStore.TransName.AddRange(namesToAdd));

            updateSourceReferences.Item1.NameRefsToRemove.MatchSome(nameRefIds =>
            {
                nameRefIds.ForEach(nameRefId =>
                {
                    var nameRefToRemove = dataStore.TransNameReference.FirstOrDefault(_nameRef => _nameRef.Id == nameRefId);
                    // TODO: replace this with an optional match to avoid null reference exception
                    if (nameRefToRemove != null)
                    {
                        dataStore.TransNameReference.Remove(nameRefToRemove);
                    }
                });
            });

            updateSourceReferences.Item1.NameRefsToAdd.MatchSome(refsToAdd => dataStore.TransNameReference.AddRange(refsToAdd));
        }

        public static IEnumerable<TransactionGroupCfg> CollateAddedGroupCfgs(this IEnumerable<TransactionGroupCfg> updatedGroupCfgs)
        {
            // NOTE: Misc group type is not persisted to the database,
            //       as it used to reflect the transactions that are not part of the known group types,
            //       and is used to provide a summary of those transactions.
            // TODO: Also at the momment, you cannot remove a group type from the database,
            //       as this is not fully implemented at this time.

            if (updatedGroupCfgs.Any(g => g.GroupName == TransactionGroupTypeProcessor.MiscTransGroupType) == false)
            {
                return updatedGroupCfgs;
            }

            var addedTransGroupStartIndex = updatedGroupCfgs.Where(g => g.GroupName == TransactionGroupTypeProcessor.MiscTransGroupType).FirstOrDefault()?.Id - 1;
            var _updatedGroupCfgs = updatedGroupCfgs.Where(g => g.GroupName != TransactionGroupTypeProcessor.MiscTransGroupType).ToArray();

            return _updatedGroupCfgs.Select(g => {
                if (g.Id == TransactionGroupTypeProcessor.DefaultId && (addedTransGroupStartIndex != null))
                {
                    addedTransGroupStartIndex = addedTransGroupStartIndex + 1;
                    return g with { Id = addedTransGroupStartIndex.Value };
                }
                return g;
            }).ToArray();
        }

        public static GroupTypesCfgEx InitialiseTransactionGroupCfg(this DataStoreContext dataStore, IEnumerable<TransactionGroupCfg> updatedGroupCfgs)
        {
            dataStore.TransGroupType.AddRange(TransactionGroupTypeProcessor.DefaultTransGroupTypes);
            dataStore.CreditTypeReference.AddRange(TransactionGroupTypeProcessor.DefaultCreditTypeRefs);
            dataStore.DebitTypeReference.AddRange(TransactionGroupTypeProcessor.DefaultDebitTypeRefs);
            dataStore.TransType.AddRange(TransactionGroupTypeProcessor.DefaultTransTypes);
            dataStore.SaveChanges();
            return dataStore.ToGroupTypeCfgEx();
        }

        public static void UpdateTransactionGroupCfg(this DataStoreContext dataStore, IEnumerable<TransactionGroupCfg> updatedGroupCfgs)
        {
            // persist the groupCfg (which contains the COMPLETE updated data set) to the database, and update the relevant group data source with the new groupCfg data.
            // TODO: Also at the momment, you cannot remove a group type from the database,
            //       as this is not fully implemented at this time.
            var srcGroupTypesCfgs = dataStore.ToGroupTypeCfgEx();
            var collatedGroupCfgs = updatedGroupCfgs.CollateAddedGroupCfgs();
            if (srcGroupTypesCfgs.IsEmpty())
            {
                srcGroupTypesCfgs = dataStore.InitialiseTransactionGroupCfg(collatedGroupCfgs);
            }
            srcGroupTypesCfgs.SyncGroupData(collatedGroupCfgs).UpdateGroupDataSource(dataStore);
        }
    }
}
