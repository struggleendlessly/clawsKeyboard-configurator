using System;
using System.Collections.Generic;

public class InternetBankingService
{
    public List<MoneyTransfer> TransfersHistory { get; set; }
    public List<BankAccount> BankAccounts { get; set; }

    public InternetBankingService()
    {
        TransfersHistory = new List<MoneyTransfer>();
        BankAccounts = new List<BankAccount>();
    }

    public void CreateTransfer(string clientAccountNo, string beneficiaryAccountNo, decimal amount, string title)
    {
        if (clientAccountNo.Length != 26 || beneficiaryAccountNo.Length != 26 ||
            !decimal.TryParse(amount.ToString(), out _) || amount < 0.01m || amount > 99999.99m ||
            title.Length < 3 || !BankAccounts.Exists(x => x.AccountNo == clientAccountNo))
        {
            throw new ArgumentException();
        }

        var clientAccount = BankAccounts.Find(x => x.AccountNo == clientAccountNo);
        if (clientAccount.AvailableAmount < amount)
        {
            throw new ArgumentOutOfRangeException();
        }

        var transfer = new MoneyTransfer(clientAccountNo, beneficiaryAccountNo, amount, title);
        TransfersHistory.Add(transfer);
        clientAccount.AvailableAmount -= amount;
    }

    public List<MoneyTransfer> SearchTransfer(string clientAccountNo, decimal? amount = null, string title = null, DateTime? startDate = null, DateTime? endDate = null)
    {
        if (clientAccountNo.Length != 26 || !BankAccounts.Exists(x => x.AccountNo == clientAccountNo))
        {
            throw new ArgumentException();
        }

        var transfers = TransfersHistory.FindAll(x => x.ClientAccountNo == clientAccountNo);

        if (amount.HasValue)
        {
            transfers = transfers.FindAll(x => x.Amount == amount.Value);
        }

        if (!string.IsNullOrEmpty(title))
        {
            transfers = transfers.FindAll(x => x.Title.Contains(title));
        }

        if (startDate.HasValue)
        {
            transfers = transfers.FindAll(x => x.Date >= startDate.Value);
        }

        if (endDate.HasValue)
        {
            transfers = transfers.FindAll(x => x.Date <= endDate.Value);
        }

        return transfers;
    }
}

public class BankAccount
{
    public string AccountNo { get; set; }
    public decimal AvailableAmount { get; set; }
}

public class MoneyTransfer
{
    public string ClientAccountNo { get; set; }
    public string BeneficiaryAccountNo { get; set; }
    public decimal Amount { get; set; }
    public string Title { get; set; }
    public DateTime Date { get; set; }

    public MoneyTransfer(string clientAccountNo, string beneficiaryAccountNo, decimal amount, string title)
    {
        ClientAccountNo = clientAccountNo;
        BeneficiaryAccountNo = beneficiaryAccountNo;
        Amount = amount;
        Title = title;
        Date = DateTime.Now;
    }
}
