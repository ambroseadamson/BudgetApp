using System;

namespace BudgetMgrServiceLib.Models
{
    public class CreditTypeReference
    {
        public CreditTypeReference() { }
        public CreditTypeReference(long Id, long CreditTransTypeFK) => (this.Id, this.CreditTransTypeFK) = (Id, CreditTransTypeFK);

        public long Id { get; set; }

        [System.ComponentModel.DataAnnotations.Schema.ForeignKey("CreditTransTypeFK")]
        public long CreditTransTypeFK { get; set; }
    }

    public class DebitTypeReference
    {
        public DebitTypeReference() { }
        public DebitTypeReference(long Id, long DebitTransTypeFK) => (this.Id, this.DebitTransTypeFK) = (Id, DebitTransTypeFK);

        public long Id { get; set; }

        [System.ComponentModel.DataAnnotations.Schema.ForeignKey("DebitTransTypeFK")]
        public long DebitTransTypeFK { get; set; }
    }

    public class TransName
    {
        public TransName() { }
        public TransName(long Id, string Name) => (this.Id, this.Name) = (Id, Name);

        public long Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }

    public class TransType
    {
        public TransType() { }
        public TransType(long Id, string Type) => (this.Id, this.Type) = (Id, Type);

        public long Id { get; set; }
        public string Type { get; set; } = string.Empty;
    }

    public class TransGroupType
    {
        public TransGroupType() { }
        public TransGroupType(long Id, string Type) => (this.Id, this.Type) = (Id, Type);

        public long Id { get; set; }
        public string Type { get; set; } = string.Empty;
    }

    public class TransGroupReference
    {
        public TransGroupReference() { }
        public TransGroupReference(long Id, string GroupName, long TransGroupRefTypeFK) =>
            (this.Id, this.GroupName, this.TransGroupRefTypeFK) = (Id, GroupName, TransGroupRefTypeFK);

        public long Id { get; set; }
        public string GroupName { get; set; } = string.Empty;

        [System.ComponentModel.DataAnnotations.Schema.ForeignKey("TransGroupRefTypeFK")]
        public long TransGroupRefTypeFK { get; set; }
    }

    public class TransNameReference
    {
        public TransNameReference() { }
        public TransNameReference(long Id, long TransNameRefGroupTypeFK, long TransNameRefTransNameFK) =>
            (this.Id, this.TransNameRefGroupTypeFK, this.TransNameRefTransNameFK) = (Id, TransNameRefGroupTypeFK, TransNameRefTransNameFK);

        public long Id { get; set; }
        [System.ComponentModel.DataAnnotations.Schema.ForeignKey("TransNameRefGroupTypeFK")]
        public long TransNameRefGroupTypeFK { get; set; }
        [System.ComponentModel.DataAnnotations.Schema.ForeignKey("TransNameRefTransNameFK")]
        public long TransNameRefTransNameFK { get; set; }
    }

    public class Transaction
    {
        public Transaction() { }
        public Transaction(long Id, DateTime DateStamp, string TransType, string Description, decimal Amount) =>
            (this.Id, this.DateStamp, this.TransType, this.Description, this.Amount) =
            (Id, DateStamp, TransType, Description, Amount);

        public long Id { get; set; }
        public DateTime DateStamp { get; set; }
        public string TransType { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "decimal(6, 2)")]
        public decimal Amount { get; set; }
    }
}