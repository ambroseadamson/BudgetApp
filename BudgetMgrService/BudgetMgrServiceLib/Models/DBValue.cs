using System;

namespace BudgetMgrServiceLib.Models
{
    public class CreditTypeReference
    {
        public CreditTypeReference() { }
        public CreditTypeReference(int Id, int TransTypeId) => (this.Id, this.TransTypeId) = (Id, TransTypeId);

        public int Id { get; set; }

        public int TransTypeId { get; set; }

        public TransType TransType { get; set; } = null;
    }

    public class DebitTypeReference
    {
        public DebitTypeReference() { }
        public DebitTypeReference(int Id, int TransTypeId) => (this.Id, this.TransTypeId) = (Id, TransTypeId);

        public int Id { get; set; }

        public int TransTypeId { get; set; }

        public TransType TransType { get; set; } = null;
    }

    public class TransName
    {
        public TransName() { }
        public TransName(int Id, string Name) => (this.Id, this.Name) = (Id, Name);

        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;
    }

    public class TransType
    {
        public TransType() { }
        public TransType(int Id, string Type) => (this.Id, this.Type) = (Id, Type);

        public int Id { get; set; }

        public string Type { get; set; } = string.Empty;
    }

    public class TransGroupType
    {
        public TransGroupType() { }
        public TransGroupType(int Id, string Type) => (this.Id, this.Type) = (Id, Type);
        
        public int Id { get; set; }

        public string Type { get; set; } = string.Empty;
    }

    public class TransGroupReference
    {
        public TransGroupReference() { }
        public TransGroupReference(int Id, string GroupName, int TransGroupTypeId) =>
            (this.Id, this.GroupName, this.TransGroupTypeId) = (Id, GroupName, TransGroupTypeId);

        public int Id { get; set; }

        public string GroupName { get; set; } = string.Empty;

        public int TransGroupTypeId { get; set; }

        public TransGroupType TransGroupType { get; set; } = null;
    }

    public class TransNameReference
    {
        public TransNameReference() { }
        public TransNameReference(int Id, int TransGroupTypeId, int TransNameId) =>
            (this.Id, this.TransGroupTypeId, this.TransNameId) = (Id, TransGroupTypeId, TransNameId);

        public int Id { get; set; }

        public int TransGroupTypeId { get; set; }

        public TransGroupType TransGroupType { get; set; } = null;

        public int TransNameId { get; set; }

        public TransName TransName { get; set; } = null;
    }

    public class Transaction
    {
        public Transaction() { }
        public Transaction(int Id, DateTime DateStamp, string TransType, string Description, decimal Amount) =>
            (this.Id, this.DateStamp, this.TransType, this.Description, this.Amount) =
            (Id, DateStamp, TransType, Description, Amount);

        public int Id { get; set; }
        public DateTime DateStamp { get; set; }
        public string TransType { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Amount { get; set; }
    }
}