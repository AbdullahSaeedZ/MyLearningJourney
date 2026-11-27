/*
================================================================================
C# Interfaces Revision — Contracts, Polymorphism & Reference Implementation
================================================================================

1. THE PROBLEM (TIGHT COUPLING TO CONCRETE CLASSES):
- Imagine writing an `OrderProcessor` class that directly takes `EmailNotifier` 
  as a parameter (`void Process(EmailNotifier notifier)`).
- Tomorrow, if you need to notify via SMS or Push Notification, you must rewrite 
  `OrderProcessor` because it is locked to one concrete class.
- Worse, C# only allows **single class inheritance** (`class A : B`)—a class 
  cannot inherit from two base classes at once.


2. CORE IDEA (AN INTERFACE IS A BEHAVIOR CONTRACT):
- An **interface** (`interface INotifier`) defines **WHAT** a class must be able 
  to do (method/property signatures), without dictating **HOW** it does it.
- Any class or struct that implements the interface (`class SmsNotifier : INotifier`) 
  signs a binding compiler contract: it MUST provide concrete implementations 
  for every required member.
- **Multiple Implementation:** A single class can implement **many** interfaces 
  at once (`class SmartDevice : IConnectable, IChargeable, IDisposable`).
- **Cannot Be Instantiate Directly:** You cannot write `new INotifier()`, but you 
  CAN hold any implementing object inside an interface-typed variable:
  `INotifier notifier = new EmailNotifier();` (Runtime Polymorphism).

  Visual Mental Model (Decoupling via Interface):
  ┌───────────────────┐          ┌───────────────────┐
  │  OrderProcessor   │ depends  │  <<interface>>    │
  │                   ├─────────►│    INotifier      │
  └───────────────────┘    on    │  + Send(string)   │
                                 └─────────▲─────────┘
                                           │ implements
                         ┌─────────────────┴─────────────────┐
             ┌───────────┴───────────┐           ┌───────────┴───────────┐
             │     EmailNotifier     │           │      SmsNotifier      │
             │ + Send(string) {...}  │           │ + Send(string) {...}  │
             └───────────────────────┘           └───────────────────────┘


3. INTERFACE VS. ABSTRACT CLASS (QUICK COMPARISON):
┌───────────────────────────┬──────────────────────────┬──────────────────────────┐
│ Feature                   │ Interface (`interface`)  │ Abstract Class           │
├───────────────────────────┼──────────────────────────┼──────────────────────────┤
│ Purpose                   │ "Can-Do" capability      │ "Is-A" shared identity   │
│                           │ contract                 │ & base state             │
│ Multiple Inheritance      │ Yes (implement many)     │ No (inherit only one)    │
│ Instance Fields / State   │ No (only properties,     │ Yes (fields, state,      │
│                           │ methods, events, indexers)│ constructors)           │
│ Default Access Modifier   │ `public` by default      │ `private` by default     │
└───────────────────────────┴──────────────────────────┴──────────────────────────┘


4. MODERN INTERFACE FEATURES (C# 8.0+):
- **Default Interface Methods (DIM):** Interfaces can optionally provide a 
  default method body (`void Log(string msg) => Console.WriteLine(msg);`) so 
  adding a new helper method doesn't break existing implementing classes.
- **Explicit Interface Implementation:** If two interfaces declare the exact 
  same method signature (`IPrinter.Print()` and `IScanner.Print()`), a class 
  can implement both separately without collision (`void IPrinter.Print() { ... }`).
================================================================================
*/
using System;
using System.Collections.Generic;

namespace InterfacesRevisionPractice;

// =============================================================================
// TASK 1: DEFINE THE CONTRACT (`INotifier` INTERFACE)
// =============================================================================
// Goal: Declare a public interface named `INotifier` with:
//   - A read-only string property: `ChannelName`
//   - A void method: `Send(string recipient, string message)`

public interface INotifier
{
   public string ChannelName { get; }
   void Send(string recipient, string message);
}


// =============================================================================
// TASK 2: IMPLEMENT TWO CONCRETE CLASSES (`EmailNotifier` & `SmsNotifier`)
// =============================================================================
// Goal:
//   1. Create `public class EmailNotifier : INotifier` where `ChannelName` returns "Email"
//      and `Send` prints: $"[{ChannelName}] To: {recipient} | Body: {message}"
//   2. Create `public class SmsNotifier : INotifier` where `ChannelName` returns "SMS"
//      and `Send` prints: $"[{ChannelName}] To: {recipient} | Text: {message}"

public class EmailNotifier : INotifier
{
  public string ChannelName => "Email";
  
  public void Send(string recipient, string message)
  {
    Console.WriteLine($"[{ChannelName}] To: {recipient} | Body: {message}");
  }
}

public class SmsNotifier : INotifier
{
  public string ChannelName => "SMS";
  
  public void Send(string recipient, string message)
  {
    Console.WriteLine($"[{ChannelName}] To: {recipient} | Body: {message}");
  }
}



class Program
{
    // =========================================================================
    // TASK 3: WRITE A POLYMORPHIC HELPER METHOD (`BroadcastAlert`)
    // =========================================================================
    // Goal: Write `static void BroadcastAlert(List<INotifier> channels, string user, string alert)`
    //       that loops through every `INotifier` in `channels` and calls `.Send(user, alert)`.
    public static void BroadcastAlert(List<INotifier> channels, string user, string alert)
    {
      foreach (INotifier channel in channels)
      {
        channel.Send(user, alert);
      }
    }



    static void Main()
    {
        // =====================================================================
        // TASK 4: WIRE EVERYTHING TOGETHER & TEST POLYMORPHISM
        // =====================================================================
        // Goal: Create a `List<INotifier>` containing one `EmailNotifier` and one `SmsNotifier`,
        //       then call `BroadcastAlert` to send "Server backup completed." to "abufahad@example.com".
        // Expected Output:
        //   [Email] To: abufahad@example.com | Body: Server backup completed.
        //   [SMS] To: abufahad@example.com | Text: Server backup completed.

        List<INotifier> channels = new List<INotifier>()
        {
            new EmailNotifier(),
            new SmsNotifier()
        };

        BroadcastAlert(channels, "me@abdullahsz.com", "Server update completed");
    }
}