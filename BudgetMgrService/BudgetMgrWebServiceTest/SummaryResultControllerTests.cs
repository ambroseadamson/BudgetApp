using BudgetMgrServiceLib.Generators;
using BudgetMgrServiceLib.Models;
using BudgetMgrServiceLib.Processors;
using BudgetMgrWebService.Controllers;
using BudgetMgrWebService.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BudgetMgrWebServiceTest
{

    public class SummaryResultControllerTests
    {
        public static Func<TestDataCfg, GroupTypesCfgEx, DateTime, Random, SrcData> genSrcData = StatementGenerator.GenStatementData;

        private DataStoreContext createDataStore()
        {
            var options = new DbContextOptionsBuilder<DataStoreContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            var dataStore = new DataStoreContext(options);
            dataStore.CreditTypeReference.AddRange(TestCfgDataSet.groupTypesCfg.CreditTypesOfInterest);
            dataStore.DebitTypeReference.AddRange(TestCfgDataSet.groupTypesCfg.DebitTypesOfInterest);
            dataStore.TransName.AddRange(TestCfgDataSet.groupTypesCfg.TransNames);
            dataStore.TransType.AddRange(TestCfgDataSet.groupTypesCfg.TransTypes);
            dataStore.TransGroupType.AddRange(TestCfgDataSet.groupTypesCfg.TransGroupTypes);
            dataStore.TransGroupReference.AddRange(TestCfgDataSet.groupTypesCfg.TransGroups);
            dataStore.TransNameReference.AddRange(TestCfgDataSet.groupTypesCfg.NameRefs);
            return dataStore;
        }

        [Fact]
        public async Task Test1_Get_Data_Store_Of_No_Transactions_Reports_Not_Found_Error()
        {
            // Arrange
            var dataStore = createDataStore();
            dataStore.SaveChanges();

            var controller = new SummaryResultController(dataStore);

            //// Act
            var result = await controller.GetSummaryResult();

            //// Assert
            var notFoundResult = Assert.IsType<NotFoundResult>(result.Result);
            Assert.Equal(StatusCodes.Status404NotFound, notFoundResult.StatusCode);
        }

        [Fact]
        public async Task Test2_Get_Data_Store_Of_Transactions_Reports_The_Transactions_Contained_In_The_Data_Store()
        {
            // Arrange
            var dataStore = createDataStore();
            dataStore.Transaction.AddRange(TestCfgDataSet.fixedTransactions);
            dataStore.SaveChanges();

            var controller = new SummaryResultController(dataStore);

            //// Act
            var result = await controller.GetSummaryResult();

            //// Assert
            var summaryResult = Assert.IsType<SummaryResult>(result.Value);
            Assert.NotNull(summaryResult);
            Assert.NotEmpty(summaryResult.SummaryData);
        }

        [Fact]
        public async Task Test3_Get_With_Date_Range_Outside_Of_Range_Reports_Not_Found_Error()
        {
            // Arrange
            var dataStore = createDataStore();
            dataStore.Transaction.AddRange(TestCfgDataSet.fixedTransactions);
            dataStore.SaveChanges();

            var controller = new SummaryResultController(dataStore);

            //// Act
            var startDate = TestCfgDataSet.fixedTransactions.Last().DateStamp.AddDays(10);
            var endDate = startDate.AddDays(10);
            var dateRage = new DateFilterBodyParams(startDate.ToDateStampString(), endDate.ToDateStampString());
            var result = await controller.GetSummaryResultByDateRange(dateRage);

            //// Assert
            var notFoundResult = Assert.IsType<NotFoundResult>(result.Result);
            Assert.Equal(StatusCodes.Status404NotFound, notFoundResult.StatusCode);
        }

        [Fact]
        public async Task Test4_Get_With_Date_Range_Within_Range_Reports_The_Transactions_Within_The_Data_Range()
        {
            // Arrange
            var dataStore = createDataStore();
            dataStore.Transaction.AddRange(TestCfgDataSet.fixedTransactions);
            dataStore.SaveChanges();

            var controller = new SummaryResultController(dataStore);

            //// Act
            var startDate = TestCfgDataSet.fixedTransactions.First().DateStamp;
            var endDate = TestCfgDataSet.fixedTransactions.Last().DateStamp;
            var dateRage = new DateFilterBodyParams(startDate.ToDateStampString(), endDate.ToDateStampString());
            var result = await controller.GetSummaryResultByDateRange(dateRage);

            //// Assert
            var summaryResult = Assert.IsType<SummaryResult>(result.Value);
            Assert.NotNull(summaryResult);
            Assert.NotEmpty(summaryResult.SummaryData);
        }

        [Fact]
        public async Task Test5_Get_With_Date_Range_Outside_Of_Range_And_Invalid_Transaction_Group_Type_Reports_Bad_Request_Error()
        {
            // Arrange
            var dataStore = createDataStore();
            dataStore.Transaction.AddRange(TestCfgDataSet.fixedTransactions);
            dataStore.SaveChanges();

            var controller = new SummaryResultController(dataStore);

            //// Act
            var startDate = TestCfgDataSet.fixedTransactions.Last().DateStamp.AddDays(10);
            var endDate = startDate.AddDays(10);
            var dateRangeAndGroup = new DateFilterAndGroupTypeBodyParams(startDate.ToDateStampString(), endDate.ToDateStampString(), "UNKNOWN");
            var result = await controller.GetSummaryResultByDateRangeAndGroupType(dateRangeAndGroup);

            //// Assert
            var badRequestResult = Assert.IsType<BadRequestResult>(result.Result);
            Assert.Equal(StatusCodes.Status400BadRequest, badRequestResult.StatusCode);
        }

        [Fact]
        public async Task Test6_Get_With_Date_Range_Outside_Of_Range_And_Valid_Transaction_Group_Type_Reports_Not_Found_Error()
        {
            // Arrange
            var dataStore = createDataStore();
            dataStore.Transaction.AddRange(TestCfgDataSet.fixedTransactions);
            dataStore.SaveChanges();

            var controller = new SummaryResultController(dataStore);

            //// Act
            var startDate = TestCfgDataSet.fixedTransactions.Last().DateStamp.AddDays(10);
            var endDate = startDate.AddDays(10);
            var dateRangeAndGroup = new DateFilterAndGroupTypeBodyParams(startDate.ToDateStampString(), endDate.ToDateStampString(), TransactionGroupTypeProcessor.ExpenseTransGroupType);
            var result = await controller.GetSummaryResultByDateRangeAndGroupType(dateRangeAndGroup);

            //// Assert
            var notFoundResult = Assert.IsType<NotFoundResult>(result.Result);
            Assert.Equal(StatusCodes.Status404NotFound, notFoundResult.StatusCode);
        }

        [Fact]
        public async Task Test7_Get_With_Date_Range_Within_Range_Reports_The_Transactions_Within_The_Data_Range()
        {
            // Arrange
            var dataStore = createDataStore();
            dataStore.Transaction.AddRange(TestCfgDataSet.fixedTransactions);
            dataStore.SaveChanges();

            var controller = new SummaryResultController(dataStore);

            //// Act
            var startDate = TestCfgDataSet.fixedTransactions.First().DateStamp;
            var endDate = TestCfgDataSet.fixedTransactions.Last().DateStamp;
            var dateRangeAndGroup = new DateFilterAndGroupTypeBodyParams(startDate.ToDateStampString(), endDate.ToDateStampString(), TransactionGroupTypeProcessor.ExpenseTransGroupType);
            var result = await controller.GetSummaryResultByDateRangeAndGroupType(dateRangeAndGroup);

            //// Assert
            var summaryResult = Assert.IsType<SummaryResult>(result.Value);
            Assert.NotNull(summaryResult);
            Assert.NotEmpty(summaryResult.SummaryData);
        }
    }
}
