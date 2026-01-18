using System;
using System.Buffers;
using System.Data;
using System.Linq.Expressions;
using System.Reflection.Metadata.Ecma335;
using System.Security;
class AccountHolder
{
  public string FirstName {  get; set; }
  public string LastName { get; set; }
  public int CreditRates { get; set; }
  public DateTime FirstRegistrationDate { get; set; }


  public AccountHolder( string  firstName, string lastName, int creditRates, DateTime firstRegistrationDate ) {

    FirstName = firstName;
    LastName = lastName;
    CreditRates = creditRates;
    FirstRegistrationDate = firstRegistrationDate;

  }

}


class Acount
{
  public AccountHolder AccountOwner { get; set; }
  public DateTime Opened { get; set; }
  public DateTime Closed { get; set; }
  private decimal balance;
  private readonly object balanceLock = new object();
  public  List <string> Operations { get; set; } = new List<string>();

  public Acount(AccountHolder accountOwner, decimal Balance)
  {
    AccountOwner = accountOwner;
    Opened = DateTime.Now;
    balance = Balance;
    Operations.Add($"Рахунок {balance}");
}
  public void Deposit(decimal amount)
  {
    lock (balanceLock)
    {
      balance += amount;
      Operations.Add($"Поповнення: +{amount}, Баланс: {balance}");
  }
  }

  public bool TryWithdrawal(decimal amount) {

    lock (balanceLock) {

      if (balance >= amount)  
      {
        balance -= amount;
        Operations.Add($"Зняття: -{amount}, Баланс: {balance}");
        return true;          
      }
      return false;             
    }
  }
  public decimal GetBalance()
  {
    lock (balanceLock)
    {
      return balance;
    }
  }
  public void closed()
  {
    Closed = DateTime.Now;
    Operations.Add("Рахунок закрито");
  }


}
enum OperationsStatus
{
  InProgress,
  Complete,
  Canceled
}
class Operations
{
  public string TypeOperations { get; set; }
  public DateTime Created { get; set; }
  public OperationsStatus Status { get; set; }

  public Operations(string typeOperations)
  {
    TypeOperations = typeOperations;
    Created = DateTime.Now;
    Status = OperationsStatus.InProgress;
  }

}
class Transfer
{
  public static void TransferAcync(Acount from, Acount to, decimal amount, Operations operation)
  {
    Thread thread = new Thread (() =>
    {
      try
      {
        DateTime start = DateTime.Now;
        while (true)
        {
          if (from.TryWithdrawal(amount))
          {
            to.Deposit(amount);
            operation.Status = OperationsStatus.Complete;
            Console.WriteLine("виконано");
            break;
          }
          if((DateTime.Now - start).TotalSeconds >= 3)
          {
            throw new Exception("Недостатньо коштів");
          }
         
    }
      }

      catch
      {
        operation.Status = OperationsStatus.Canceled;
        Console.WriteLine("Переказ скасовано");
      }
    });
    thread.Start ();
  }

  static void Main()
  {
    var holder1 = new AccountHolder("Ivan", "Ivanov", 50000, DateTime.Now.AddYears(-3));
    var holder2 = new AccountHolder("Petro", "Petrov", 6650, DateTime.Now.AddYears(-2));

    var ac1 = new Acount(holder1, 5000);
    var ac2 = new Acount(holder2, 4000);

    var op1 = new Operations("Transfer A - > B");
    var op2 = new Operations("Transfer B -> A");
    
    Transfer.TransferAcync(ac1, ac2, 3000, op1);
    Transfer.TransferAcync(ac2, ac1, 4000, op2);
    Thread.Sleep(4000);

    Console.WriteLine($"Баланс А {ac1.GetBalance()}");
    Console.WriteLine($"Баланс В {ac2.GetBalance()}");
    
    Console.WriteLine($"Операція1 {op1.Status}");
    Console.WriteLine($"Операція2{op2.Status}");


  }
}
 
